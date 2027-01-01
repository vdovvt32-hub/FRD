/*
 * FRD Engine — Official Native Windows x64 Setup Installer (v1.7.0)
 * Bilingual (Arabic / English) Self-Extracting WPF Installer
 * Copyright (c) 2026 Forde_Reter (https://github.com/vdovvt32-hub)
 */
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shell;
using Microsoft.Win32;

[assembly: AssemblyTitle("FRD Engine Setup")]
[assembly: AssemblyDescription("FRD Engine — Vice Edition Official Windows x64 Installer")]
[assembly: AssemblyCompany("Forde_Reter")]
[assembly: AssemblyProduct("FRD Engine")]
[assembly: AssemblyCopyright("Copyright (c) 2026 Forde_Reter (vdovvt32-hub)")]
[assembly: AssemblyVersion("2.0.1.0")]
[assembly: AssemblyFileVersion("2.0.1.0")]

namespace FrdSetup
{
    public sealed class SliceReadStream : Stream
    {
        private readonly Stream _inner;
        private readonly long _offset;
        private readonly long _length;
        private long _pos;

        public SliceReadStream(Stream inner, long offset, long length)
        {
            _inner = inner;
            _offset = offset;
            _length = length;
            _pos = 0;
            _inner.Position = _offset;
        }

        public override bool CanRead { get { return true; } }
        public override bool CanSeek { get { return true; } }
        public override bool CanWrite { get { return false; } }
        public override long Length { get { return _length; } }

        public override long Position
        {
            get { return _pos; }
            set { Seek(value, SeekOrigin.Begin); }
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            long rem = _length - _pos;
            if (rem <= 0) return 0;
            if (count > rem) count = (int)rem;
            if (_inner.Position != _offset + _pos)
                _inner.Position = _offset + _pos;
            int read = _inner.Read(buffer, offset, count);
            _pos += read;
            return read;
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            long target = _pos;
            if (origin == SeekOrigin.Begin) target = offset;
            else if (origin == SeekOrigin.Current) target = _pos + offset;
            else if (origin == SeekOrigin.End) target = _length + offset;
            if (target < 0) target = 0;
            if (target > _length) target = _length;
            _pos = target;
            _inner.Position = _offset + _pos;
            return _pos;
        }

        public override void Flush() { }
        public override void SetLength(long value) { throw new NotSupportedException(); }
        public override void Write(byte[] buffer, int offset, int count) { throw new NotSupportedException(); }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _inner.Dispose();
            base.Dispose(disposing);
        }
    }

    public static class SetupPayload
    {
        public const string Magic = "FRDSET01";
        public const string Version = "2.0.1";
        public const string UninstallRegKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\FRDEngine";

        [DllImport("shell32.dll")]
        private static extern void SHChangeNotify(int wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);

        public static SliceReadStream OpenEmbeddedZip(out long zipBytes)
        {
            string exePath = Assembly.GetExecutingAssembly().Location;
            FileStream fs = new FileStream(exePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            try
            {
                if (fs.Length < 32)
                    throw new InvalidDataException("Setup executable is missing embedded payload.");
                fs.Position = fs.Length - 8;
                byte[] magicBuf = new byte[8];
                if (fs.Read(magicBuf, 0, 8) != 8 || Encoding.ASCII.GetString(magicBuf) != Magic)
                    throw new InvalidDataException("Embedded setup payload trailer (FRDSET01) not found.");

                fs.Position = fs.Length - 16;
                byte[] lenBuf = new byte[8];
                if (fs.Read(lenBuf, 0, 8) != 8)
                    throw new InvalidDataException("Cannot read payload length.");
                long len = BitConverter.ToInt64(lenBuf, 0);
                long offset = fs.Length - 16 - len;
                if (len <= 1024 || offset < 1024)
                    throw new InvalidDataException("Invalid embedded payload bounds.");

                zipBytes = len;
                return new SliceReadStream(fs, offset, len);
            }
            catch
            {
                fs.Dispose();
                throw;
            }
        }

        public static string ResolveDefaultInstallDir()
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(UninstallRegKey))
                {
                    if (rk != null)
                    {
                        string existing = rk.GetValue("InstallLocation") as string;
                        if (!string.IsNullOrWhiteSpace(existing))
                            return existing.Trim();
                    }
                }
            }
            catch { }
            string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(localApp, @"Programs\FRD Engine");
        }

        public static void CreateShortcut(string lnkPath, string targetExe, string workDir, string iconPath, string desc)
        {
            string dir = Path.GetDirectoryName(lnkPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) return;
            object shell = Activator.CreateInstance(shellType);
            object sc = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnkPath });
            Type scType = sc.GetType();
            scType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[] { targetExe });
            scType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, sc, new object[] { workDir });
            scType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, sc, new object[] { iconPath + ",0" });
            scType.InvokeMember("Description", BindingFlags.SetProperty, null, sc, new object[] { desc });
            scType.InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
        }

        public static void NotifyDesktopRefresh()
        {
            try { SHChangeNotify(0x08000000, 0x0000, IntPtr.Zero, IntPtr.Zero); } catch { }
        }

        public static void PerformInstall(
            string installDir,
            bool desktopShortcut,
            bool startMenuShortcut,
            bool registerUninstall,
            Action<int, string, string> onProgress)
        {
            string fullRoot = Path.GetFullPath(installDir).TrimEnd('\\', '/');
            Directory.CreateDirectory(fullRoot);
            string fullRootSlash = fullRoot + "\\";

            // Stop running FRD.exe from target folder if upgrading
            try
            {
                string targetFrd = Path.Combine(fullRoot, "FRD.exe");
                foreach (Process p in Process.GetProcessesByName("FRD"))
                {
                    try
                    {
                        if (File.Exists(targetFrd))
                            p.Kill();
                    }
                    catch { }
                    finally { p.Dispose(); }
                }
            }
            catch { }

            long zipBytes;
            long totalExpandedBytes = 0;
            using (SliceReadStream slice = OpenEmbeddedZip(out zipBytes))
            using (ZipArchive zip = new ZipArchive(slice, ZipArchiveMode.Read))
            {
                int total = Math.Max(1, zip.Entries.Count);
                int idx = 0;
                foreach (ZipArchiveEntry entry in zip.Entries)
                {
                    idx++;
                    string norm = entry.FullName.Replace('/', '\\').TrimStart('\\');
                    if (norm.Length == 0 || norm.Contains("..")) continue;

                    string dst = Path.GetFullPath(Path.Combine(fullRoot, norm));
                    if (!dst.StartsWith(fullRootSlash, StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (string.IsNullOrEmpty(entry.Name))
                    {
                        Directory.CreateDirectory(dst);
                        continue;
                    }

                    string parent = Path.GetDirectoryName(dst);
                    if (!string.IsNullOrEmpty(parent)) Directory.CreateDirectory(parent);

                    if (onProgress != null && (idx == 1 || idx == total || idx % 8 == 0))
                    {
                        int pct = Math.Min(94, (idx * 92) / total);
                        onProgress(pct, "جاري تثبيت: " + entry.Name, "Installing: " + entry.Name);
                    }

                    if (File.Exists(dst))
                    {
                        try { File.SetAttributes(dst, FileAttributes.Normal); } catch { }
                    }
                    entry.ExtractToFile(dst, true);
                    totalExpandedBytes += entry.Length;
                }
            }

            // Ensure runtime/data directories exist while preserving existing user saves/settings/mods
            string savesRoot = Path.Combine(fullRoot, @"Engine\data\7952987A\saves");
            Directory.CreateDirectory(savesRoot);
            Directory.CreateDirectory(Path.Combine(fullRoot, @"Engine\cache\shaders"));
            Directory.CreateDirectory(Path.Combine(fullRoot, @"Engine\mods\disabled"));
            Directory.CreateDirectory(Path.Combine(fullRoot, @"Engine\save-backups"));
            Directory.CreateDirectory(Path.Combine(fullRoot, @"Profiles"));
            Directory.CreateDirectory(Path.Combine(fullRoot, @"Reports"));

            // Auto-inject bundled starter saves on fresh installations if user has no SARC story slots yet
            string starterZip = Path.Combine(fullRoot, @"Engine\starter-saves\starter-saves.zip");
            if (File.Exists(starterZip))
            {
                bool hasSarc = false;
                try
                {
                    foreach (string d in Directory.GetDirectories(savesRoot, "SARC*", SearchOption.AllDirectories))
                    {
                        hasSarc = true;
                        break;
                    }
                }
                catch { }
                if (!hasSarc)
                {
                    try { ZipFile.ExtractToDirectory(starterZip, savesRoot); } catch { }
                }
            }

            // Write standalone FRD.ico into Engine\FRD.ico for crisp Windows shortcut icons
            string iconFile = Path.Combine(fullRoot, @"Engine\FRD.ico");
            using (Stream icoRes = Assembly.GetExecutingAssembly().GetManifestResourceStream("FrdSetup.FRD.ico"))
            {
                if (icoRes != null)
                {
                    using (FileStream outIco = File.Create(iconFile))
                    {
                        icoRes.CopyTo(outIco);
                    }
                }
            }

            string frdExe = Path.Combine(fullRoot, "FRD.exe");
            string iconSource = File.Exists(iconFile) ? iconFile : frdExe;

            if (onProgress != null)
                onProgress(96, "جاري إنشاء الاختصارات وتسجيل النظام...", "Creating shortcuts & Windows registration...");

            if (desktopShortcut)
            {
                string deskLnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "FRD Engine.lnk");
                CreateShortcut(deskLnk, frdExe, fullRoot, iconSource, "FRD Engine — Vice Edition Control Center");
            }

            if (startMenuShortcut)
            {
                string programsDir = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
                string smLnk = Path.Combine(programsDir, "FRD Engine.lnk");
                CreateShortcut(smLnk, frdExe, fullRoot, iconSource, "FRD Engine — Vice Edition Control Center");
            }

            if (registerUninstall)
                WriteUninstallerAndRegistry(fullRoot, frdExe, iconSource, totalExpandedBytes);
            NotifyDesktopRefresh();

            if (onProgress != null)
                onProgress(100, "اكتمل التثبيت بنجاح!", "Installation completed successfully!");
        }

        private static void WriteUninstallerAndRegistry(string installDir, string frdExe, string iconSource, long sizeBytes)
        {
            string uninsCmd = Path.Combine(installDir, "Uninstall-FRD.cmd");
            StringBuilder cmd = new StringBuilder();
            cmd.AppendLine("@echo off");
            cmd.AppendLine("title Uninstall FRD Engine");
            cmd.AppendLine("taskkill /F /IM FRD.exe >nul 2>&1");
            cmd.AppendLine("del /F /Q \"%USERPROFILE%\\Desktop\\FRD Engine.lnk\" >nul 2>&1");
            cmd.AppendLine("del /F /Q \"%APPDATA%\\Microsoft\\Windows\\Start Menu\\Programs\\FRD Engine.lnk\" >nul 2>&1");
            cmd.AppendLine("reg delete \"HKCU\\" + UninstallRegKey + "\" /f >nul 2>&1");
            cmd.AppendLine("echo FRD Engine shortcuts and registry entries removed.");
            cmd.AppendLine("echo User saves in \"" + Path.Combine(installDir, @"Engine\data") + "\" were preserved for safety.");
            File.WriteAllText(uninsCmd, cmd.ToString(), new UTF8Encoding(false));

            try
            {
                using (RegistryKey rk = Registry.CurrentUser.CreateSubKey(UninstallRegKey))
                {
                    if (rk != null)
                    {
                        rk.SetValue("DisplayName", "FRD Engine — Vice Edition");
                        rk.SetValue("DisplayVersion", Version);
                        rk.SetValue("Publisher", "Forde_Reter");
                        rk.SetValue("DisplayIcon", iconSource);
                        rk.SetValue("InstallLocation", installDir);
                        rk.SetValue("UninstallString", "\"" + uninsCmd + "\"");
                        rk.SetValue("URLInfoAbout", "https://frd-update-server.orde-eter-ot.workers.dev");
                        rk.SetValue("NoModify", 1, RegistryValueKind.DWord);
                        rk.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                        rk.SetValue("EstimatedSize", (int)Math.Max(1024, sizeBytes / 1024), RegistryValueKind.DWord);
                    }
                }
            }
            catch { }
        }
    }

    public class SetupWindow : Window
    {
        private bool _isAr = true;
        private bool _installing;
        private bool _finished;
        private string _installPath;

        private Button _btnLang;
        private TextBlock _lblHeaderSub;
        private TextBlock _lblHeroTitle;
        private TextBlock _lblHeroDesc;
        private TextBlock _lblPathCaption;
        private TextBox _txtPath;
        private Button _btnBrowse;
        private CheckBox _chkDesktop;
        private CheckBox _chkStartMenu;
        private CheckBox _chkLaunch;
        private ProgressBar _progress;
        private TextBlock _lblStatus;
        private Button _btnInstall;
        private Button _btnCancel;

        private static SolidColorBrush B(string hex)
        {
            SolidColorBrush b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            b.Freeze();
            return b;
        }

        private string T(string ar, string en) { return _isAr ? ar : en; }

        public SetupWindow()
        {
            _installPath = SetupPayload.ResolveDefaultInstallDir();

            Title = "FRD Engine Setup — v" + SetupPayload.Version;
            Width = 650;
            Height = 520;
            ResizeMode = ResizeMode.CanMinimize;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = B("#060913");
            Foreground = B("#F1F5F9");
            FontFamily = new FontFamily("Segoe UI Variable Text, Segoe UI, Tahoma");
            UseLayoutRounding = true;
            SnapsToDevicePixels = true;

            WindowChrome chrome = new WindowChrome();
            chrome.CaptionHeight = 46;
            chrome.ResizeBorderThickness = new Thickness(4);
            chrome.GlassFrameThickness = new Thickness(0);
            chrome.CornerRadius = new CornerRadius(0);
            chrome.UseAeroCaptionButtons = false;
            WindowChrome.SetWindowChrome(this, chrome);

            try
            {
                using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("FrdSetup.FRD.ico"))
                {
                    if (s != null)
                        Icon = BitmapFrame.Create(s, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
                }
            }
            catch { }

            RebuildUi();
        }

        private void RebuildUi()
        {
            bool desk = _chkDesktop == null || _chkDesktop.IsChecked == true;
            bool sm = _chkStartMenu == null || _chkStartMenu.IsChecked == true;
            bool launch = _chkLaunch == null || _chkLaunch.IsChecked == true;
            if (_txtPath != null && !string.IsNullOrWhiteSpace(_txtPath.Text))
                _installPath = _txtPath.Text.Trim();

            FlowDirection = _isAr ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

            Border outer = new Border
            {
                Background = B("#060913"),
                BorderBrush = B("#1E2C4F"),
                BorderThickness = new Thickness(1)
            };

            Grid root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(3) });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(48) });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(68) });

            // Top Vice Neon Stripe
            LinearGradientBrush topGrad = new LinearGradientBrush(
                (Color)ColorConverter.ConvertFromString("#FF2E93"),
                (Color)ColorConverter.ConvertFromString("#00E5FF"),
                new Point(0, 0), new Point(1, 0));
            Border stripe = new Border { Background = topGrad };
            Grid.SetRow(stripe, 0);
            root.Children.Add(stripe);

            // Titlebar
            Border bar = new Border { Background = B("#090E1D"), BorderBrush = B("#18233F"), BorderThickness = new Thickness(0, 0, 0, 1), Padding = new Thickness(16, 0, 12, 0) };
            Grid barGrid = new Grid();
            barGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            barGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel brand = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, FlowDirection = FlowDirection.LeftToRight };
            Border badge = new Border
            {
                Width = 28, Height = 28, CornerRadius = new CornerRadius(7),
                Background = new LinearGradientBrush((Color)ColorConverter.ConvertFromString("#FF2E93"), (Color)ColorConverter.ConvertFromString("#FF7A45"), 90),
                Margin = new Thickness(0, 0, 10, 0)
            };
            badge.Child = new TextBlock
            {
                Text = "F", FontWeight = FontWeights.Black, FontStyle = FontStyles.Italic,
                FontSize = 16, Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
            };
            brand.Children.Add(badge);
            brand.Children.Add(new TextBlock { Text = "FRD ENGINE", FontWeight = FontWeights.ExtraBold, FontSize = 13.5, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center });
            _lblHeaderSub = new TextBlock { Text = "  SETUP v" + SetupPayload.Version, FontWeight = FontWeights.Bold, FontSize = 11.5, Foreground = B("#38BDF8"), VerticalAlignment = VerticalAlignment.Center };
            brand.Children.Add(_lblHeaderSub);
            barGrid.Children.Add(brand);

            StackPanel winBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            WindowChrome.SetIsHitTestVisibleInChrome(winBtns, true);
            _btnLang = MakeButton(_isAr ? "English" : "العربية", "#131D36", "#2A3B68", 74, 28);
            _btnLang.FontSize = 12;
            _btnLang.Margin = new Thickness(0, 0, 8, 0);
            _btnLang.Click += delegate { if (!_installing) { _isAr = !_isAr; RebuildUi(); } };
            winBtns.Children.Add(_btnLang);

            Button btnClose = MakeButton("✕", "#131D36", "#2A3B68", 30, 28);
            btnClose.Click += delegate { if (!_installing) Close(); };
            winBtns.Children.Add(btnClose);
            Grid.SetColumn(winBtns, 1);
            barGrid.Children.Add(winBtns);
            bar.Child = barGrid;
            Grid.SetRow(bar, 1);
            root.Children.Add(bar);

            // Body
            StackPanel body = new StackPanel { Margin = new Thickness(26, 20, 26, 12) };

            Border hero = new Border
            {
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(20, 16, 20, 16),
                Margin = new Thickness(0, 0, 0, 16),
                BorderBrush = B("#2E2654"),
                BorderThickness = new Thickness(1),
                Background = new LinearGradientBrush((Color)ColorConverter.ConvertFromString("#0E1834"), (Color)ColorConverter.ConvertFromString("#261233"), new Point(0, 0), new Point(1, 1))
            };
            StackPanel heroSp = new StackPanel();
            _lblHeroTitle = new TextBlock
            {
                Text = T("تثبيت بورت FRD Engine الكامل — إصدار فاي ستي", "Install FRD Engine Complete Port — Vice Edition"),
                FontSize = 19, FontWeight = FontWeights.Bold, Foreground = Brushes.White
            };
            _lblHeroDesc = new TextBlock
            {
                Text = T(
                    "يثبّت المحرك الأساسي FRD-Core x64، المظللات الـ 183، مكتبة Direct3D 12 Agility SDK، ومركز التحكم مع حفظ التقدم والمودات وأيقونة سطح المكتب.",
                    "Installs FRD-Core x64 runtime, all 183 replacement shaders, Direct3D 12 Agility SDK, Save & Mod Manager, and Desktop shortcut."),
                FontSize = 12.8, Foreground = B("#CBD5E1"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 0)
            };
            heroSp.Children.Add(_lblHeroTitle);
            heroSp.Children.Add(_lblHeroDesc);
            hero.Child = heroSp;
            body.Children.Add(hero);

            // Path Box
            _lblPathCaption = new TextBlock
            {
                Text = T("مسار التثبيت على الجهاز:", "Destination Install Folder:"),
                FontSize = 12.8, FontWeight = FontWeights.SemiBold, Foreground = B("#94A3B8"), Margin = new Thickness(0, 0, 0, 6)
            };
            body.Children.Add(_lblPathCaption);

            Grid pathGrid = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            pathGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            pathGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _txtPath = new TextBox
            {
                Text = _installPath,
                Height = 36,
                VerticalContentAlignment = VerticalAlignment.Center,
                Padding = new Thickness(10, 0, 10, 0),
                Background = B("#0B1120"),
                Foreground = B("#F1F5F9"),
                BorderBrush = B("#24345C"),
                BorderThickness = new Thickness(1),
                FlowDirection = FlowDirection.LeftToRight,
                FontSize = 12.5
            };
            pathGrid.Children.Add(_txtPath);

            _btnBrowse = MakeButton(T("تغيير المسار...", "Browse..."), "#131F3A", "#2C4175", 118, 36);
            _btnBrowse.Margin = new Thickness(8, 0, 0, 0);
            _btnBrowse.Click += OnBrowseClicked;
            Grid.SetColumn(_btnBrowse, 1);
            pathGrid.Children.Add(_btnBrowse);
            body.Children.Add(pathGrid);

            // Checkboxes card
            Border optCard = new Border
            {
                Background = B("#0B1120"),
                BorderBrush = B("#1B2847"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(14, 12, 14, 10),
                Margin = new Thickness(0, 0, 0, 16)
            };
            StackPanel optSp = new StackPanel();
            _chkDesktop = MakeCheck(T("إنشاء أيقونة التطبيق على سطح المكتب (FRD Engine)", "Create FRD Engine icon on Windows Desktop"), desk);
            _chkStartMenu = MakeCheck(T("إضافة اختصار في قائمة ابدأ (Start Menu)", "Add FRD Engine to Windows Start Menu"), sm);
            _chkLaunch = MakeCheck(T("تشغيل FRD Engine تلقائياً بعد اكتمال التثبيت", "Launch FRD Engine automatically after installation"), launch);
            optSp.Children.Add(_chkDesktop);
            optSp.Children.Add(_chkStartMenu);
            optSp.Children.Add(_chkLaunch);
            optCard.Child = optSp;
            body.Children.Add(optCard);

            // Progress
            _progress = new ProgressBar
            {
                Height = 10,
                Minimum = 0,
                Maximum = 100,
                Value = _finished ? 100 : 0,
                Background = B("#0D1528"),
                BorderBrush = B("#1E2E54"),
                Foreground = B("#FF2E93")
            };
            body.Children.Add(_progress);

            _lblStatus = new TextBlock
            {
                Text = _finished
                    ? T("تم تثبيت البورت وإنشاء أيقونة سطح المكتب بنجاح!", "FRD Engine installed and Desktop shortcut created!")
                    : T("جاهز للتثبيت — لا يتطلب صلاحيات معقدة ويحافظ على ملفات الحفظ.", "Ready to install — preserves any existing savegames & mods."),
                FontSize = 12.5,
                Foreground = _finished ? B("#22C55E") : B("#94A3B8"),
                Margin = new Thickness(0, 8, 0, 0)
            };
            body.Children.Add(_lblStatus);

            Grid.SetRow(body, 2);
            root.Children.Add(body);

            // Footer
            Border footer = new Border
            {
                Background = B("#090E1D"),
                BorderBrush = B("#18233F"),
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(26, 0, 26, 0)
            };
            Grid fg = new Grid();
            fg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            fg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock copy = new TextBlock
            {
                Text = "Forde_Reter • Vice Edition x64",
                FontSize = 12,
                Foreground = B("#64748B"),
                VerticalAlignment = VerticalAlignment.Center,
                FlowDirection = FlowDirection.LeftToRight
            };
            fg.Children.Add(copy);

            StackPanel fBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            _btnCancel = MakeButton(T("إغلاق", "Close"), "#121B31", "#26365E", 96, 40);
            _btnCancel.Margin = new Thickness(0, 0, 10, 0);
            _btnCancel.Click += delegate { if (!_installing) Close(); };
            fBtns.Children.Add(_btnCancel);

            _btnInstall = MakeButton(_finished ? T("تشغيل الآن", "Launch Now") : T("تثبيت الآن", "Install Now"), "#E11D74", "#FB7185", 168, 40);
            _btnInstall.FontSize = 14;
            _btnInstall.Effect = new DropShadowEffect { Color = (Color)ColorConverter.ConvertFromString("#E11D74"), BlurRadius = 16, ShadowDepth = 0, Opacity = 0.4 };
            _btnInstall.Click += OnInstallClicked;
            fBtns.Children.Add(_btnInstall);

            Grid.SetColumn(fBtns, 1);
            fg.Children.Add(fBtns);
            footer.Child = fg;
            Grid.SetRow(footer, 3);
            root.Children.Add(footer);

            outer.Child = root;
            Content = outer;
        }

        private static Button MakeButton(string text, string bgHex, string borderHex, double width, double height)
        {
            Button btn = new Button
            {
                Content = text,
                Width = width,
                Height = height,
                Background = B(bgHex),
                Foreground = Brushes.White,
                BorderBrush = B(borderHex),
                BorderThickness = new Thickness(1),
                FontWeight = FontWeights.Bold,
                Cursor = Cursors.Hand
            };
            return btn;
        }

        private static CheckBox MakeCheck(string text, bool isChecked)
        {
            return new CheckBox
            {
                Content = new TextBlock { Text = text, Foreground = B("#E2E8F0"), FontSize = 13, Margin = new Thickness(6, -1, 0, 0) },
                IsChecked = isChecked,
                Margin = new Thickness(0, 3, 0, 5),
                Cursor = Cursors.Hand
            };
        }

        private void OnBrowseClicked(object sender, RoutedEventArgs e)
        {
            if (_installing) return;
            using (System.Windows.Forms.FolderBrowserDialog dlg = new System.Windows.Forms.FolderBrowserDialog())
            {
                dlg.Description = T("اختر مجلد تثبيت FRD Engine", "Select destination folder for FRD Engine");
                dlg.SelectedPath = _txtPath.Text;
                if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK && !string.IsNullOrWhiteSpace(dlg.SelectedPath))
                {
                    string picked = dlg.SelectedPath.Trim();
                    if (!picked.EndsWith("FRD Engine", StringComparison.OrdinalIgnoreCase) && !File.Exists(Path.Combine(picked, "FRD.exe")))
                        picked = Path.Combine(picked, "FRD Engine");
                    _txtPath.Text = picked;
                }
            }
        }

        private void OnInstallClicked(object sender, RoutedEventArgs e)
        {
            if (_installing) return;
            if (_finished)
            {
                LaunchInstalledApp();
                Close();
                return;
            }

            string targetDir = (_txtPath.Text ?? "").Trim();
            if (string.IsNullOrEmpty(targetDir))
            {
                MessageBox.Show(T("يرجى تحديد مجلد التثبيت.", "Please choose an install folder."), "FRD Setup", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool makeDesk = _chkDesktop.IsChecked == true;
            bool makeSm = _chkStartMenu.IsChecked == true;
            bool autoLaunch = _chkLaunch.IsChecked == true;

            _installing = true;
            _installPath = targetDir;
            _txtPath.IsEnabled = false;
            _btnBrowse.IsEnabled = false;
            _chkDesktop.IsEnabled = false;
            _chkStartMenu.IsEnabled = false;
            _btnInstall.IsEnabled = false;
            _btnCancel.IsEnabled = false;

            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    SetupPayload.PerformInstall(targetDir, makeDesk, makeSm, true, delegate(int pct, string arMsg, string enMsg)
                    {
                        Dispatcher.BeginInvoke(new Action(delegate
                        {
                            _progress.Value = pct;
                            _lblStatus.Text = _isAr ? arMsg : enMsg;
                        }));
                    });

                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        _installing = false;
                        _finished = true;
                        _progress.Value = 100;
                        _lblStatus.Foreground = B("#22C55E");
                        _lblStatus.Text = T("تم التثبيت بنجاح! ظهرت أيقونة FRD Engine على سطح المكتب.", "Installed successfully! FRD Engine shortcut is ready on your Desktop.");
                        _btnCancel.IsEnabled = true;
                        _btnInstall.IsEnabled = true;
                        _btnInstall.Content = T("تشغيل الآن", "Launch Now");
                        if (autoLaunch)
                        {
                            LaunchInstalledApp();
                            Close();
                        }
                    }));
                }
                catch (Exception ex)
                {
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        _installing = false;
                        _txtPath.IsEnabled = true;
                        _btnBrowse.IsEnabled = true;
                        _chkDesktop.IsEnabled = true;
                        _chkStartMenu.IsEnabled = true;
                        _btnInstall.IsEnabled = true;
                        _btnCancel.IsEnabled = true;
                        _lblStatus.Foreground = B("#EF4444");
                        _lblStatus.Text = T("فشل التثبيت: ", "Install failed: ") + ex.Message;
                        MessageBox.Show(ex.Message, "FRD Engine Setup", MessageBoxButton.OK, MessageBoxImage.Error);
                    }));
                }
            });
        }

        private void LaunchInstalledApp()
        {
            try
            {
                string exe = Path.Combine(_installPath, "FRD.exe");
                if (File.Exists(exe))
                {
                    ProcessStartInfo psi = new ProcessStartInfo(exe);
                    psi.WorkingDirectory = _installPath;
                    psi.UseShellExecute = true;
                    Process.Start(psi);
                }
            }
            catch { }
        }
    }

    public static class Program
    {
        [STAThread]
        public static int Main(string[] args)
        {
            try
            {
                for (int i = 0; i < args.Length; i++)
                {
                    if (string.Equals(args[i], "--selftest", StringComparison.OrdinalIgnoreCase))
                    {
                        long zipLen;
                        int entries = 0;
                        bool hasFrd = false, hasCore = false, hasD3d12 = false;
                        int shaders = 0;
                        using (SliceReadStream s = SetupPayload.OpenEmbeddedZip(out zipLen))
                        using (ZipArchive z = new ZipArchive(s, ZipArchiveMode.Read))
                        {
                            entries = z.Entries.Count;
                            foreach (ZipArchiveEntry e in z.Entries)
                            {
                                string n = e.FullName.Replace('\\', '/');
                                if (string.Equals(n, "FRD.exe", StringComparison.OrdinalIgnoreCase)) hasFrd = true;
                                else if (string.Equals(n, "Engine/FRD-Core.exe", StringComparison.OrdinalIgnoreCase)) hasCore = true;
                                else if (string.Equals(n, "Engine/D3D12/D3D12Core.dll", StringComparison.OrdinalIgnoreCase)) hasD3d12 = true;
                                else if (n.StartsWith("Engine/shader-replace/", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(e.Name)) shaders++;
                            }
                        }
                        if (!hasFrd || !hasCore || !hasD3d12 || shaders < 150)
                            return 2;
                        return 0;
                    }

                    if (string.Equals(args[i], "--silent", StringComparison.OrdinalIgnoreCase) || string.Equals(args[i], "/S", StringComparison.OrdinalIgnoreCase))
                    {
                        string dir = SetupPayload.ResolveDefaultInstallDir();
                        bool shortcuts = true;
                        for (int j = 0; j < args.Length; j++)
                        {
                            if (string.Equals(args[j], "--dir", StringComparison.OrdinalIgnoreCase) && j + 1 < args.Length)
                                dir = args[j + 1];
                            if (string.Equals(args[j], "--no-shortcuts", StringComparison.OrdinalIgnoreCase))
                                shortcuts = false;
                        }
                        SetupPayload.PerformInstall(dir, shortcuts, shortcuts, shortcuts, null);
                        return 0;
                    }
                }

                Application app = new Application();
                app.Run(new SetupWindow());
                return 0;
            }
            catch (Exception ex)
            {
                try { MessageBox.Show("FRD Setup Error:\n" + ex.Message, "FRD Engine Setup", MessageBoxButton.OK, MessageBoxImage.Error); } catch { }
                return 1;
            }
        }
    }
}
