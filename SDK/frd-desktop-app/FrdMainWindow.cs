using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shell;
using System.Windows.Threading;

[assembly: AssemblyTitle("FRD Engine")]
[assembly: AssemblyDescription("FRD Engine — GTA VI Vice Edition Control Center, Live Tuner, Save & Mod Manager")]
[assembly: AssemblyCompany("Forde_Reter")]
[assembly: AssemblyProduct("FRD Engine")]
[assembly: AssemblyCopyright("Copyright (c) 2026 Forde_Reter (vdovvt32-hub)")]
[assembly: AssemblyVersion("2.3.0.0")]
[assembly: AssemblyFileVersion("2.3.0.0")]

namespace FrdApp
{
    public static class FrdTheme
    {
        private static ResourceDictionary _dict;

        public static ResourceDictionary Load()
        {
            if (_dict == null)
            {
                using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("FrdApp.FrdTheme.xaml"))
                {
                    if (s == null) throw new InvalidOperationException("FRD theme resource is missing from FRD.exe.");
                    _dict = (ResourceDictionary)XamlReader.Load(s);
                }
            }
            return _dict;
        }
    }

    public class FrdMainWindow : Window
    {
        public const string AppVersion = "2.3.0";
        private const string OfficialSiteUrl = "https://frd-update-server.orde-eter-ot.workers.dev";
        private const string OfficialRepoUrl = "https://github.com/vdovvt32-hub/FRD";
        private const string IconFont = "Segoe MDL2 Assets";

        private FrdConfig _cfg;
        private DeviceSpec _device;
        private Process _activeProcess;
        private DateTime _processStartUtc;
        private bool _stoppingSafely;
        private FileSystemWatcher _iniWatcher;
        private bool _displaySwitched;
        private FrdNative.DEVMODEW _originalDisplay;
        private bool _loading;
        private bool[] _runtimeOk;
        private bool? _lastUpdateAvail;
        private UpdateManifest _pendingUpdate;
        private int _selectedTabIndex;
        private bool _screenshotMode;
        private string _consoleHistory = "";

        // Shell
        private Border _outer;
        private Button _btnMax;
        private Button _btnLang;
        private TextBlock _pageTitle;
        private Border _runtimePill;
        private TextBlock _runtimePillText;
        private System.Windows.Shapes.Ellipse _runtimePillDot;
        private Border _updatePill;
        private TextBlock _updatePillText;
        private System.Windows.Shapes.Ellipse _updatePillDot;
        private TextBlock _footerStatus;
        private System.Windows.Shapes.Ellipse _engineDot;
        private TextBlock _engineText;
        private readonly List<RadioButton> _navItems = new List<RadioButton>();
        private readonly List<UIElement> _pages = new List<UIElement>();
        private readonly List<string> _pageNames = new List<string>();

        // Home
        private TextBlock _heroTitle;
        private TextBlock _heroSub;
        private TextBlock _heroProfileChip;
        private TextBox _txtGameDir;
        private TextBlock _lblGameStatus;
        private TextBlock _lblGameIcon;
        private RadioButton _rbSmooth;
        private RadioButton _rbSilent;
        private RadioButton _rbPeak;
        private ComboBox _cmbRenderer;
        private ComboBox _cmbConsole;
        private ComboBox _cmbResolution;
        private ComboBox _cmbDisplayMode;
        private CheckBox _chkSkipIntro;
        private CheckBox _chkAutoMin;
        private CheckBox _chkAutoDldsr;
        private CheckBox _chkSmartCulling;
        private CheckBox _chkUnlockAddons;
        private Button _btnPlay;
        private Button _btnPrepare;
        private TextBlock _tileCpuValue, _tileCpuSub, _tileGpuValue, _tileGpuSub, _tileDispValue, _tileDispSub, _tileRtValue, _tileRtSub;

        // Graphics & Clarity + Arabic Localization
        private ComboBox _cmbClarityTier, _cmbTextureSharpness, _cmbMipBias, _cmbTexLodDist;
        private CheckBox _chkFourKUiPlane, _chkArabicRtl, _chkNoLetterbox, _chkSharpNoDof;
        private TextBlock _lblArabicEngineSummary;
        private ComboBox _cmbUpscaler, _cmbUpscalerMode, _cmbSharpening, _cmbSharpener, _cmbDlssPreset, _cmbFrameRate, _cmbFrameGen, _cmbFrameGenerator, _cmbReflex;
        private CheckBox _chkFrameWarp, _chkRayRecon, _chkNeuralRender, _chkVsync;
        private ComboBox _cmbTextureDetail, _cmbColorFilter, _cmbBvh, _cmbShadowQuality, _cmbVolumetrics, _cmbSmallCull, _cmbLodScale, _cmbDrawScale, _cmbCrowd, _cmbTraffic;
        private CheckBox _chkAniso16, _chkFullReflections;
        private ComboBox _cmbSubrender, _cmbInflateMb;
        private CheckBox _chkMotionBlur, _chkHeatHaze, _chkPerfOverlay, _chkFramePacing, _chkRainFix, _chkAsyncCompute;

        // Controls (locked structured presets — no raw text editing)
        private ComboBox _cmbDsInput, _cmbDsTriggers, _cmbMouseSens;
        private CheckBox _chkDsHaptics, _chkMenuMouse, _chkKeyboardDriving;

        // Saves, Mods & Other pages
        private StackPanel _savesListPanel;
        private TextBlock _lblSavesSummary;
        private StackPanel _modsListPanel;
        private StackPanel _modLibPanel;
        private CheckBox _chkDisableAllMods;
        private StackPanel _runtimesPanel;
        private StackPanel _pcSetupPanel;
        private TextBox _txtReOutput;
        private TextBox _txtConsole;

        // Updates & About (strictly locked — no editable URLs)
        private TextBlock _lblUpdateStatus;
        private TextBlock _lblUpdateNotes;
        private Button _btnInstallUpdate;

        // Palette — Midnight Studio + Vice City Dusk Accents
        private static readonly SolidColorBrush BgMain = B("#060913");
        private static readonly SolidColorBrush BgSidebar = B("#090E1D");
        private static readonly SolidColorBrush BgCard = B("#0D1426");
        private static readonly SolidColorBrush BgRow = B("#090F1E");
        private static readonly SolidColorBrush BorderSubtle = B("#1B2847");
        private static readonly SolidColorBrush AccentCyan = B("#0EA5E9");
        private static readonly SolidColorBrush AccentBright = B("#38BDF8");
        private static readonly SolidColorBrush VicePink = B("#FF2E93");
        private static readonly SolidColorBrush ViceCoral = B("#FF7A45");
        private static readonly SolidColorBrush AccentViolet = B("#818CF8");
        private static readonly SolidColorBrush TextPrimary = B("#F1F5F9");
        private static readonly SolidColorBrush TextMuted = B("#94A3B8");
        private static readonly SolidColorBrush TextDim = B("#64748B");
        private static readonly SolidColorBrush OkGreen = B("#22C55E");
        private static readonly SolidColorBrush WarnAmber = B("#F59E0B");
        private static readonly SolidColorBrush DangerRed = B("#EF4444");

        private bool IsAr
        {
            get { return _cfg == null || !string.Equals(_cfg.UiLanguage, "en", StringComparison.OrdinalIgnoreCase); }
        }

        private string T(string ar, string en)
        {
            return IsAr ? ar : en;
        }

        private static SolidColorBrush B(string hex)
        {
            SolidColorBrush b = new SolidColorBrush(C(hex));
            b.Freeze();
            return b;
        }

        private static Color C(string hex)
        {
            return (Color)ColorConverter.ConvertFromString(hex);
        }

        private static SolidColorBrush Tint(SolidColorBrush b, double opacity)
        {
            SolidColorBrush t = new SolidColorBrush(b.Color);
            t.Opacity = opacity;
            t.Freeze();
            return t;
        }

        public int PageCount { get { return _pages.Count; } }

        public FrdMainWindow()
        {
            Resources.MergedDictionaries.Add(FrdTheme.Load());
            _device = FrdHardware.ProbeSystem();
            _cfg = FrdStorage.Load();
            FrdNative.PinHighPerfGpu();

            Title = "FRD Engine";
            Width = 1220;
            Height = 810;
            MinWidth = 1040;
            MinHeight = 690;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowStyle = WindowStyle.SingleBorderWindow;
            ResizeMode = ResizeMode.CanResize;
            Background = BgMain;
            Foreground = TextPrimary;
            FontFamily = new FontFamily("Segoe UI Variable Text, Segoe UI");
            UseLayoutRounding = true;
            SnapsToDevicePixels = true;
            NumberSubstitution.SetSubstitution(this, NumberSubstitutionMethod.European);

            WindowChrome chrome = new WindowChrome();
            chrome.CaptionHeight = 52;
            chrome.ResizeBorderThickness = new Thickness(6);
            chrome.GlassFrameThickness = new Thickness(0);
            chrome.CornerRadius = new CornerRadius(0);
            chrome.UseAeroCaptionButtons = false;
            WindowChrome.SetWindowChrome(this, chrome);

            LoadWindowIcon();
            RebuildAllUi(0);
            StartLiveSettingsWatcher();

            Closing += OnWindowClosing;
            StateChanged += delegate
            {
                bool max = WindowState == WindowState.Maximized;
                if (_outer != null) _outer.Padding = max ? new Thickness(7) : new Thickness(0);
                if (_btnMax != null) _btnMax.Content = max ? "\uE923" : "\uE922";
            };
        }

        public void SetLanguage(string lang)
        {
            string normalized = string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase) ? "en" : "ar";
            if (_cfg != null) _cfg.UiLanguage = normalized;
            int keepTab = _selectedTabIndex;
            if (_txtConsole != null) _consoleHistory = _txtConsole.Text ?? "";
            try { SaveControlsToConfig(); } catch { }
            RebuildAllUi(keepTab);
        }

        private void ToggleLanguage()
        {
            SetLanguage(IsAr ? "en" : "ar");
        }

        private void RebuildAllUi(int tabIndex)
        {
            FlowDirection = IsAr ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            _navItems.Clear();
            _pages.Clear();
            _pageNames.Clear();

            BuildLayout();

            _loading = true;
            LoadConfigToControls();
            _loading = false;

            RefreshSavesList();
            RefreshModsList();
            RefreshPcSetupPanel();
            RefreshDashboard();

            if (_runtimeOk != null) RenderRuntimes();
            ApplyUpdateVisualState();
            SelectTab(tabIndex);
        }

        private void LoadWindowIcon()
        {
            try
            {
                string exePath = Process.GetCurrentProcess().MainModule.FileName;
                System.Drawing.Icon ico = System.Drawing.Icon.ExtractAssociatedIcon(exePath);
                if (ico == null) return;
                using (MemoryStream ms = new MemoryStream())
                {
                    ico.Save(ms);
                    ms.Position = 0;
                    BitmapDecoder dec = BitmapDecoder.Create(ms, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
                    if (dec.Frames.Count > 0) Icon = dec.Frames[0];
                }
            }
            catch { }
        }

        // =====================================================================
        //  VICE CITY VECTOR ARTWORK (Native WPF Paths — Sharp at any DPI)
        // =====================================================================

        private static UIElement CreateVicePalmBadge(double size)
        {
            Border badge = new Border
            {
                Width = size,
                Height = size,
                CornerRadius = new CornerRadius(size * 0.26),
                ClipToBounds = true,
                FlowDirection = FlowDirection.LeftToRight,
                BorderBrush = new LinearGradientBrush(C("#FF2E93"), C("#0EA5E9"), new Point(0, 0), new Point(1, 1)),
                BorderThickness = new Thickness(1.3),
                Background = new LinearGradientBrush(C("#0E152D"), C("#220C2C"), new Point(0, 0), new Point(1, 1))
            };
            Viewbox vb = new Viewbox { Stretch = Stretch.Uniform };
            Canvas cv = new Canvas { Width = 40, Height = 40 };

            // Sliced Vice sunset orb
            System.Windows.Shapes.Ellipse sun = new System.Windows.Shapes.Ellipse
            {
                Width = 22,
                Height = 22,
                Fill = new LinearGradientBrush(C("#FFD166"), C("#FF2E93"), new Point(0.5, 0), new Point(0.5, 1))
            };
            Canvas.SetLeft(sun, 11);
            Canvas.SetTop(sun, 6);
            cv.Children.Add(sun);

            double[] cuts = new double[] { 20.5, 23.2, 25.8 };
            for (int i = 0; i < cuts.Length; i++)
            {
                System.Windows.Shapes.Rectangle cut = new System.Windows.Shapes.Rectangle { Width = 26, Height = 1.2, Fill = B("#180E2A") };
                Canvas.SetLeft(cut, 9);
                Canvas.SetTop(cut, cuts[i]);
                cv.Children.Add(cut);
            }

            // Right palm silhouette accent
            System.Windows.Shapes.Path palm = new System.Windows.Shapes.Path
            {
                Fill = B("#070A17"),
                Opacity = 0.9,
                Data = Geometry.Parse(
                    "M 28.5,32 C 29,27 30,22.5 31.6,18.8 L 32.8,19.1 C 31.4,23 30.6,27.2 30.2,32 Z " +
                    "M 32,19 C 29,16.5 25.5,17 23.5,19 C 26,18.3 29,18.5 31.6,19.8 Z " +
                    "M 32.2,18.8 C 33,15.2 35.8,14.2 38.4,15.4 C 36,15.8 33.8,17 32.5,19.2 Z")
            };
            cv.Children.Add(palm);

            // Neon coastal horizon bar
            System.Windows.Shapes.Rectangle horizon = new System.Windows.Shapes.Rectangle
            {
                Width = 34,
                Height = 1.6,
                Fill = new LinearGradientBrush(C("#00E5FF"), C("#FF2E93"), new Point(0, 0), new Point(1, 0))
            };
            Canvas.SetLeft(horizon, 3);
            Canvas.SetTop(horizon, 31.5);
            cv.Children.Add(horizon);

            // Bold Aerodynamic Italic 'F' Monogram (matches FRD.ico & In-Game F10 Side Menu [F] emblem!)
            System.Windows.Shapes.Path fMark = new System.Windows.Shapes.Path
            {
                Fill = Brushes.White,
                Stroke = B("#38BDF8"),
                StrokeThickness = 0.7,
                Data = Geometry.Parse("M 13,9.5 L 30.5,9.5 L 28.2,15.2 L 17.6,15.2 L 16,19.6 L 25.6,19.6 L 23.6,24.6 L 14.2,24.6 L 11.4,33 L 5.8,33 Z")
            };
            cv.Children.Add(fMark);

            vb.Child = cv;
            badge.Child = vb;
            return badge;
        }

        private UIElement CreateViceHeroPanorama()
        {
            // GTA VI / Vice City Leonida Key-Art Vector Composition (crisp at 4K DPI)
            Viewbox vb = new Viewbox
            {
                Width = 455,
                Height = 195,
                Stretch = Stretch.Uniform,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(40, -16, 0, -24),
                Opacity = 0.82,
                IsHitTestVisible = false,
                FlowDirection = FlowDirection.LeftToRight
            };

            Canvas cv = new Canvas { Width = 470, Height = 195, ClipToBounds = true };

            // 1. Ambient Leonida Dusk Glow
            System.Windows.Shapes.Ellipse sunGlow = new System.Windows.Shapes.Ellipse
            {
                Width = 230,
                Height = 200,
                Opacity = 0.34,
                Fill = new RadialGradientBrush(C("#FF2E93"), Colors.Transparent)
            };
            Canvas.SetLeft(sunGlow, 120);
            Canvas.SetTop(sunGlow, -18);
            cv.Children.Add(sunGlow);

            // 2. Sliced Miami Sunset Orb
            LinearGradientBrush sunFill = new LinearGradientBrush { StartPoint = new Point(0.5, 0), EndPoint = new Point(0.5, 1) };
            sunFill.GradientStops.Add(new GradientStop(C("#FFE066"), 0.0));
            sunFill.GradientStops.Add(new GradientStop(C("#FF7A45"), 0.48));
            sunFill.GradientStops.Add(new GradientStop(C("#FF2E93"), 0.85));
            sunFill.GradientStops.Add(new GradientStop(C("#7C3AED"), 1.0));

            System.Windows.Shapes.Ellipse sun = new System.Windows.Shapes.Ellipse
            {
                Width = 136,
                Height = 136,
                Fill = sunFill,
                Opacity = 0.88
            };
            Canvas.SetLeft(sun, 167);
            Canvas.SetTop(sun, 14);
            cv.Children.Add(sun);

            double[] sliceY = new double[] { 92, 102, 111, 119, 127, 134 };
            double[] sliceH = new double[] { 2.2, 3.0, 3.8, 4.6, 5.4, 6.2 };
            for (int i = 0; i < sliceY.Length; i++)
            {
                System.Windows.Shapes.Rectangle band = new System.Windows.Shapes.Rectangle { Width = 154, Height = sliceH[i], Fill = B("#141230") };
                Canvas.SetLeft(band, 158);
                Canvas.SetTop(band, sliceY[i]);
                cv.Children.Add(band);
            }

            // 3. Monumental GTA "VI" Roman Numeral Crest in Center Sky
            LinearGradientBrush viFill = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(0, 1) };
            viFill.GradientStops.Add(new GradientStop(C("#FFF3B0"), 0.0));
            viFill.GradientStops.Add(new GradientStop(C("#FF7A45"), 0.42));
            viFill.GradientStops.Add(new GradientStop(C("#FF2E93"), 0.82));
            viFill.GradientStops.Add(new GradientStop(C("#38BDF8"), 1.0));

            System.Windows.Shapes.Path viMonument = new System.Windows.Shapes.Path
            {
                Fill = viFill,
                Stroke = B("#FFFFFF"),
                StrokeThickness = 1.3,
                Opacity = 0.92,
                Effect = new DropShadowEffect { Color = C("#FF2E93"), BlurRadius = 18, ShadowDepth = 0, Opacity = 0.65 },
                Data = Geometry.Parse(
                    // Sculpted 'V'
                    "M 164,34 L 186,34 L 205,98 L 224,34 L 245,34 L 216,124 L 194,124 Z " +
                    // Sculpted 'I'
                    "M 253,34 L 275,34 L 275,124 L 253,124 Z")
            };
            cv.Children.Add(viMonument);

            // Inner palm-frond cutout across the "VI" numerals (classic GTA VI motif!)
            System.Windows.Shapes.Path viPalmCut = new System.Windows.Shapes.Path
            {
                Fill = B("#13112D"),
                Opacity = 0.72,
                Data = Geometry.Parse(
                    "M 176,104 C 196,88 228,84 278,94 C 244,92 210,96 182,112 Z " +
                    "M 188,82 C 212,68 242,66 278,74 C 246,74 216,78 194,90 Z")
            };
            cv.Children.Add(viPalmCut);

            // 4. Ocean Drive Art-Deco Hotel Skyline & Lit Neon Windows
            System.Windows.Shapes.Path skyline = new System.Windows.Shapes.Path
            {
                Fill = B("#090D1E"),
                Data = Geometry.Parse(
                    "M 0,148 L 24,148 L 24,120 L 46,120 L 46,134 L 62,134 L 62,98 L 88,98 L 88,148 " +
                    "L 104,148 L 104,112 L 126,112 L 126,148 L 146,148 L 146,126 L 166,126 L 166,148 " +
                    "L 296,148 L 296,120 L 318,120 L 318,92 L 344,92 L 344,128 L 360,128 L 360,106 " +
                    "L 386,106 L 386,148 L 404,148 L 404,122 L 430,122 L 430,148 L 470,148 L 470,195 L 0,195 Z")
            };
            cv.Children.Add(skyline);

            // Art-Deco Neon Hotel Spire Strips
            double[,] neonWindows = new double[,] { { 66, 103, 16, 2 }, { 66, 109, 16, 1.5 }, { 322, 97, 18, 2 }, { 322, 103, 18, 1.5 }, { 364, 111, 18, 2 } };
            for (int i = 0; i < 5; i++)
            {
                System.Windows.Shapes.Rectangle nw = new System.Windows.Shapes.Rectangle
                {
                    Width = neonWindows[i, 2],
                    Height = neonWindows[i, 3],
                    Fill = (i % 2 == 0) ? B("#00E5FF") : B("#FF2E93"),
                    Opacity = 0.85
                };
                Canvas.SetLeft(nw, neonWindows[i, 0]);
                Canvas.SetTop(nw, neonWindows[i, 1]);
                cv.Children.Add(nw);
            }

            // 5. Twin Framing Miami Palm Silhouettes
            System.Windows.Shapes.Path palmLeft = new System.Windows.Shapes.Path
            {
                Fill = B("#060915"),
                Data = Geometry.Parse(
                    "M 110,152 C 113,116 123,82 139,52 L 144,53.5 C 129,83 121,117 119,152 Z " +
                    "M 141,53 C 118,38 92,40 74,53 C 94,47 118,48 139,56 Z " +
                    "M 142,52 C 126,28 102,21 82,28 C 103,29 123,38 140,54 Z " +
                    "M 143,51 C 143,26 162,15 185,20 C 165,24 151,35 144,53 Z " +
                    "M 144,53 C 166,37 192,40 207,55 C 188,48 165,49 143,57 Z " +
                    "M 139,56 C 120,56 101,66 90,82 C 106,71 122,63 140,59 Z")
            };
            cv.Children.Add(palmLeft);

            System.Windows.Shapes.Path palmRight = new System.Windows.Shapes.Path
            {
                Fill = B("#060915"),
                Data = Geometry.Parse(
                    "M 356,152 C 351,122 340,94 326,70 L 322,71.5 C 335,95 343,123 347,152 Z " +
                    "M 324,71 C 306,58 285,60 271,71 C 287,66 306,67 323,74 Z " +
                    "M 324,70 C 313,50 294,45 278,51 C 295,52 310,59 323,72 Z " +
                    "M 325,70 C 327,49 343,41 361,46 C 345,49 333,58 326,72 Z " +
                    "M 326,72 C 344,60 365,63 377,75 C 361,69 343,70 326,75 Z")
            };
            cv.Children.Add(palmRight);

            // 6. Vice City Sports Coupe Silhouette on Coastal Causeway + Taillight Glow
            System.Windows.Shapes.Path coupe = new System.Windows.Shapes.Path
            {
                Fill = B("#050711"),
                Stroke = B("#38BDF8"),
                StrokeThickness = 0.8,
                Data = Geometry.Parse(
                    "M 192,147 L 196,140 L 212,138 L 226,131 L 250,131 L 264,138 L 278,141 L 280,147 Z")
            };
            cv.Children.Add(coupe);
            System.Windows.Shapes.Rectangle tailLight = new System.Windows.Shapes.Rectangle { Width = 7, Height = 2.2, Fill = B("#FF2E93") };
            Canvas.SetLeft(tailLight, 193);
            Canvas.SetTop(tailLight, 141);
            cv.Children.Add(tailLight);
            System.Windows.Shapes.Rectangle headLight = new System.Windows.Shapes.Rectangle { Width = 6, Height = 2.0, Fill = B("#00E5FF") };
            Canvas.SetLeft(headLight, 273);
            Canvas.SetTop(headLight, 142);
            cv.Children.Add(headLight);

            // 7. Neon Causeway Horizon & Bay Reflections
            System.Windows.Shapes.Rectangle horizonLine = new System.Windows.Shapes.Rectangle
            {
                Width = 470,
                Height = 2.0,
                Fill = new LinearGradientBrush(C("#00E5FF"), C("#FF2E93"), new Point(0, 0), new Point(1, 0)),
                Opacity = 0.9
            };
            Canvas.SetLeft(horizonLine, 0);
            Canvas.SetTop(horizonLine, 148);
            cv.Children.Add(horizonLine);

            double[] refW = new double[] { 146, 110, 78, 46 };
            double[] refY = new double[] { 155, 162, 169, 176 };
            for (int i = 0; i < refW.Length; i++)
            {
                System.Windows.Shapes.Rectangle r = new System.Windows.Shapes.Rectangle
                {
                    Width = refW[i],
                    Height = 2.0,
                    RadiusX = 1,
                    RadiusY = 1,
                    Fill = (i % 2 == 0) ? B("#FF2E93") : B("#00E5FF"),
                    Opacity = 0.72 - (i * 0.14)
                };
                Canvas.SetLeft(r, 235 - (refW[i] / 2.0));
                Canvas.SetTop(r, refY[i]);
                cv.Children.Add(r);
            }

            vb.Child = cv;
            return vb;
        }

        // =====================================================================
        //  SHELL
        // =====================================================================

        private void BuildLayout()
        {
            _outer = new Border
            {
                Background = BgMain,
                BorderBrush = B("#1A2542"),
                BorderThickness = new Thickness(1),
                Padding = (WindowState == WindowState.Maximized) ? new Thickness(7) : new Thickness(0)
            };

            Grid root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(52) });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(34) });
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(256) });
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // ---- Title bar ----
            Border titleBar = new Border { Background = BgSidebar, BorderBrush = BorderSubtle, BorderThickness = new Thickness(0, 0, 0, 1) };
            Grid.SetColumnSpan(titleBar, 2);
            Grid tg = new Grid();
            tg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(256) });
            tg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            tg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            tg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            tg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            tg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel brand = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 0, 16, 0) };
            UIElement viceLogo = CreateVicePalmBadge(30);
            brand.Children.Add(viceLogo);

            StackPanel brandTitles = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 10, 0), FlowDirection = FlowDirection.LeftToRight };
            StackPanel nameRow = new StackPanel { Orientation = Orientation.Horizontal };
            nameRow.Children.Add(new TextBlock { Text = "FRD ENGINE", FontWeight = FontWeights.Black, FontSize = 13.5, Foreground = TextPrimary });
            nameRow.Children.Add(new TextBlock { Text = "v" + AppVersion, FontSize = 11, Foreground = TextDim, Margin = new Thickness(6, 2, 0, 0) });
            brandTitles.Children.Add(nameRow);
            brandTitles.Children.Add(new TextBlock { Text = "VICE EDITION", FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = VicePink, Opacity = 0.9 });
            brand.Children.Add(brandTitles);
            Grid.SetColumn(brand, 0);
            tg.Children.Add(brand);

            _pageTitle = new TextBlock { FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = TextMuted, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(24, 0, 24, 0) };
            Grid.SetColumn(_pageTitle, 1);
            tg.Children.Add(_pageTitle);

            // Language switcher button (AR <-> EN)
            _btnLang = new Button
            {
                Height = 30,
                MinHeight = 30,
                Padding = new Thickness(12, 3, 12, 3),
                Margin = new Thickness(4, 0, 4, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Background = B("#121B33"),
                BorderBrush = B("#2C3E6B"),
                Content = IsAr ? "EN  •  English" : "AR  •  العربية",
                ToolTip = T("التبديل إلى الواجهة الإنجليزية", "Switch interface to Arabic")
            };
            _btnLang.SetResourceReference(StyleProperty, "FrdSecondaryButton");
            _btnLang.FontSize = 11.5;
            _btnLang.Click += delegate { ToggleLanguage(); };
            WindowChrome.SetIsHitTestVisibleInChrome(_btnLang, true);
            Grid.SetColumn(_btnLang, 2);
            tg.Children.Add(_btnLang);

            // Update status pill
            _updatePill = new Border { CornerRadius = new CornerRadius(14), Padding = new Thickness(12, 5, 12, 5), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(5, 0, 5, 0), BorderThickness = new Thickness(1) };
            StackPanel updSp = new StackPanel { Orientation = Orientation.Horizontal };
            _updatePillDot = new System.Windows.Shapes.Ellipse { Width = 7, Height = 7, Margin = new Thickness(0, 0, 7, 0), VerticalAlignment = VerticalAlignment.Center };
            _updatePillText = new TextBlock { FontSize = 11.5, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center };
            updSp.Children.Add(_updatePillDot);
            updSp.Children.Add(_updatePillText);
            _updatePill.Child = updSp;
            _updatePill.Cursor = Cursors.Hand;
            _updatePill.MouseLeftButtonUp += delegate { SelectTab(9); };
            WindowChrome.SetIsHitTestVisibleInChrome(_updatePill, true);
            Grid.SetColumn(_updatePill, 3);
            tg.Children.Add(_updatePill);

            // Runtime verification pill
            _runtimePill = new Border { CornerRadius = new CornerRadius(14), Padding = new Thickness(12, 5, 12, 5), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(5, 0, 12, 0), BorderThickness = new Thickness(1) };
            StackPanel pillSp = new StackPanel { Orientation = Orientation.Horizontal };
            _runtimePillDot = new System.Windows.Shapes.Ellipse { Width = 7, Height = 7, Margin = new Thickness(0, 0, 7, 0), VerticalAlignment = VerticalAlignment.Center };
            _runtimePillText = new TextBlock { FontSize = 11.5, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center };
            pillSp.Children.Add(_runtimePillDot);
            pillSp.Children.Add(_runtimePillText);
            _runtimePill.Child = pillSp;
            _runtimePill.Cursor = Cursors.Hand;
            _runtimePill.MouseLeftButtonUp += delegate { SelectTab(5); };
            WindowChrome.SetIsHitTestVisibleInChrome(_runtimePill, true);
            Grid.SetColumn(_runtimePill, 4);
            tg.Children.Add(_runtimePill);

            // Window buttons
            StackPanel winBtns = new StackPanel { Orientation = Orientation.Horizontal, FlowDirection = FlowDirection.LeftToRight };
            Button btnMin = new Button { Content = "\uE921" };
            btnMin.SetResourceReference(StyleProperty, "FrdChromeButton");
            btnMin.Click += delegate { WindowState = WindowState.Minimized; };
            _btnMax = new Button { Content = (WindowState == WindowState.Maximized) ? "\uE923" : "\uE922" };
            _btnMax.SetResourceReference(StyleProperty, "FrdChromeButton");
            _btnMax.Click += delegate { WindowState = (WindowState == WindowState.Maximized) ? WindowState.Normal : WindowState.Maximized; };
            Button btnClose = new Button { Content = "\uE8BB" };
            btnClose.SetResourceReference(StyleProperty, "FrdChromeCloseButton");
            btnClose.Click += delegate { Close(); };
            foreach (Button b in new Button[] { btnMin, _btnMax, btnClose })
            {
                WindowChrome.SetIsHitTestVisibleInChrome(b, true);
                winBtns.Children.Add(b);
            }
            Grid.SetColumn(winBtns, 5);
            tg.Children.Add(winBtns);

            titleBar.Child = tg;
            Grid.SetRow(titleBar, 0);
            root.Children.Add(titleBar);

            // ---- Sidebar ----
            Border sidebar = new Border
            {
                Background = BgSidebar,
                BorderBrush = BorderSubtle,
                BorderThickness = IsAr ? new Thickness(0, 0, 1, 0) : new Thickness(0, 0, 1, 0),
                Padding = new Thickness(14, 16, 14, 14)
            };
            DockPanel sideDock = new DockPanel { LastChildFill = false };

            StackPanel navStack = new StackPanel();
            navStack.Children.Add(new TextBlock { Text = T("القائمة الرئيسية", "MAIN MENU"), FontSize = 11, Foreground = TextDim, FontWeight = FontWeights.Bold, Margin = new Thickness(10, 0, 10, 8) });
            DockPanel.SetDock(navStack, Dock.Top);

            Grid pagesHost = new Grid { Margin = new Thickness(28, 22, 28, 16) };

            AddNavPage(navStack, pagesHost, "\uE80F", T("الرئيسية واللعب", "Home & Play"), BuildPlayPage());
            AddNavPage(navStack, pagesHost, "\uE790", T("الرسوميات والأداء", "Graphics & Performance"), BuildGraphicsPage());
            AddNavPage(navStack, pagesHost, "\uE7FC", T("التحكم والأزرار", "Controls & Input"), BuildControlsPage());
            AddNavPage(navStack, pagesHost, "\uE74E", T("ملفات الحفظ والتقدم", "Saves & Progress"), BuildSavesPage());
            AddNavPage(navStack, pagesHost, "\uEA86", T("الإضافات والمودات", "Mods Manager"), BuildModsPage());
            AddNavPage(navStack, pagesHost, "\uE7B8", T("مكتبات التشغيل", "Runtime Libraries"), BuildRuntimesPage());
            AddNavPage(navStack, pagesHost, "\uE713", T("إعداد الجهاز", "PC Diagnostics"), BuildPcSetupPage());
            navStack.Children.Add(new TextBlock { Text = T("أدوات متقدمة", "ADVANCED"), FontSize = 11, Foreground = TextDim, FontWeight = FontWeights.Bold, Margin = new Thickness(10, 10, 10, 6) });
            AddNavPage(navStack, pagesHost, "\uEBE8", T("الهندسة العكسية", "RE Studio"), BuildReStudioPage());
            AddNavPage(navStack, pagesHost, "\uE756", T("سجل المحرك", "Engine Log"), BuildConsolePage());
            AddNavPage(navStack, pagesHost, "\uE895", T("التحديثات وحول FRD", "Updates & About"), BuildAboutPage());
            sideDock.Children.Add(navStack);

            StackPanel sideBottom = new StackPanel();
            DockPanel.SetDock(sideBottom, Dock.Bottom);
            Border sysCard = new Border { Background = BgCard, BorderBrush = BorderSubtle, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(13, 10, 13, 10), Margin = new Thickness(0, 0, 0, 10) };
            StackPanel sysSp = new StackPanel();
            if (_device == null) _device = FrdHardware.ProbeSystem();
            sysSp.Children.Add(new TextBlock { Text = _device.GetTierLabel(IsAr), FontSize = 10.5, Foreground = VicePink, FontWeight = FontWeights.Bold });
            sysSp.Children.Add(new TextBlock { Text = ShortCpu(_device.CpuName), FontSize = 12, Foreground = TextPrimary, Margin = new Thickness(0, 5, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis, FlowDirection = FlowDirection.LeftToRight, TextAlignment = IsAr ? TextAlignment.Right : TextAlignment.Left });
            string gpuShort = SplitFirst(_device.GpuSummary) + (_device.VramGb > 0 ? (" • " + _device.VramGb + "GB") : "");
            sysSp.Children.Add(new TextBlock { Text = gpuShort, FontSize = 11.5, Foreground = TextMuted, Margin = new Thickness(0, 2, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis, FlowDirection = FlowDirection.LeftToRight, TextAlignment = IsAr ? TextAlignment.Right : TextAlignment.Left });
            sysCard.Child = sysSp;
            sideBottom.Children.Add(sysCard);

            Button btnSaveAll = CreateButton(T("حفظ الإعدادات", "Save Settings"), "FrdSecondaryButton", "\uE74E");
            btnSaveAll.Height = 38;
            btnSaveAll.Click += delegate { SaveControlsToConfig(); RefreshDashboard(); SetStatus(T("تم حفظ الإعدادات بنجاح.", "Settings saved.")); };
            sideBottom.Children.Add(btnSaveAll);
            sideDock.Children.Add(sideBottom);

            sidebar.Child = sideDock;
            Grid.SetRow(sidebar, 1);
            Grid.SetColumn(sidebar, 0);
            root.Children.Add(sidebar);

            Grid.SetRow(pagesHost, 1);
            Grid.SetColumn(pagesHost, 1);
            root.Children.Add(pagesHost);

            // ---- Footer ----
            Border footer = new Border { Background = BgSidebar, BorderBrush = BorderSubtle, BorderThickness = new Thickness(0, 1, 0, 0), Padding = new Thickness(18, 0, 18, 0) };
            Grid.SetRow(footer, 2);
            Grid.SetColumnSpan(footer, 2);
            Grid fg = new Grid();
            fg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            fg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _footerStatus = new TextBlock { Text = T("جاهز.", "Ready."), FontSize = 12, Foreground = TextMuted, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
            fg.Children.Add(_footerStatus);

            StackPanel engSp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            _engineDot = new System.Windows.Shapes.Ellipse { Width = 8, Height = 8, Fill = (_activeProcess != null && !_activeProcess.HasExited) ? OkGreen : TextDim, Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };
            _engineText = new TextBlock
            {
                Text = (_activeProcess != null && !_activeProcess.HasExited) ? T("المحرك يعمل", "Engine Running") : T("المحرك متوقف", "Engine Idle"),
                FontSize = 12,
                Foreground = TextMuted,
                VerticalAlignment = VerticalAlignment.Center
            };
            engSp.Children.Add(_engineDot);
            engSp.Children.Add(_engineText);
            engSp.Children.Add(new TextBlock { Text = "  •  FRD " + AppVersion + "  •  FRD-Core x64  ", FontSize = 11.5, Foreground = TextDim, VerticalAlignment = VerticalAlignment.Center, FlowDirection = FlowDirection.LeftToRight });
            Grid.SetColumn(engSp, 1);
            fg.Children.Add(engSp);
            footer.Child = fg;
            root.Children.Add(footer);

            _outer.Child = root;
            Content = _outer;

            SetRuntimePill(null);
            SetUpdatePill(null, null);
        }

        private void AddNavPage(StackPanel navStack, Grid pagesHost, string glyph, string title, UIElement page)
        {
            int idx = _pages.Count;
            RadioButton rb = new RadioButton { GroupName = "frd-nav" };
            rb.SetResourceReference(StyleProperty, "FrdNavItem");
            StackPanel c = new StackPanel { Orientation = Orientation.Horizontal };
            c.Children.Add(new TextBlock { Text = glyph, FontFamily = new FontFamily(IconFont), FontSize = 15.5, Width = 28, VerticalAlignment = VerticalAlignment.Center });
            c.Children.Add(new TextBlock { Text = title, VerticalAlignment = VerticalAlignment.Center });
            rb.Content = c;
            rb.Checked += delegate { ShowPage(idx); };
            _navItems.Add(rb);
            navStack.Children.Add(rb);

            page.Visibility = Visibility.Collapsed;
            _pages.Add(page);
            _pageNames.Add(title);
            pagesHost.Children.Add(page);
        }

        public void SelectTab(int index)
        {
            if (index < 0 || index >= _navItems.Count) return;
            _selectedTabIndex = index;
            if (_navItems[index].IsChecked == true) ShowPage(index);
            else _navItems[index].IsChecked = true;
        }

        private void ShowPage(int index)
        {
            _selectedTabIndex = index;
            for (int i = 0; i < _pages.Count; i++)
                _pages[i].Visibility = (i == index) ? Visibility.Visible : Visibility.Collapsed;
            if (_pageTitle != null) _pageTitle.Text = _pageNames[index];
        }

        // =====================================================================
        //  PAGES
        // =====================================================================

        private UIElement BuildPlayPage()
        {
            ScrollViewer sv = CreateScroll();
            StackPanel sp = new StackPanel();

            // ---- Vice City Hero Banner ----
            LinearGradientBrush heroGrad = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 1) };
            heroGrad.GradientStops.Add(new GradientStop(C("#0C1834"), 0.0));
            heroGrad.GradientStops.Add(new GradientStop(C("#191338"), 0.58));
            heroGrad.GradientStops.Add(new GradientStop(C("#2A1233"), 1.0));

            Border hero = new Border
            {
                CornerRadius = new CornerRadius(18),
                Padding = new Thickness(28, 24, 28, 24),
                Margin = new Thickness(0, 0, 0, 14),
                BorderThickness = new Thickness(1),
                BorderBrush = B("#2E2856"),
                ClipToBounds = true,
                Background = heroGrad
            };

            Grid hg = new Grid();
            hg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Top thin Vice neon horizon rule
            Border topNeon = new Border
            {
                Height = 2,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(-28, -24, -28, 0),
                Background = new LinearGradientBrush(C("#00E5FF"), C("#FF2E93"), new Point(0, 0), new Point(1, 0)),
                Opacity = 0.85
            };
            Grid.SetColumnSpan(topNeon, 2);
            hg.Children.Add(topNeon);

            // Vice City Palm & Sunset Vector Artwork
            UIElement viceScene = CreateViceHeroPanorama();
            Grid.SetColumnSpan(viceScene, 2);
            hg.Children.Add(viceScene);

            StackPanel heroText = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            Border kicker = new Border
            {
                CornerRadius = new CornerRadius(7),
                Padding = new Thickness(10, 3, 10, 4),
                Background = Tint(VicePink, 0.16),
                BorderBrush = Tint(VicePink, 0.40),
                BorderThickness = new Thickness(1),
                HorizontalAlignment = HorizontalAlignment.Left
            };
            _heroProfileChip = new TextBlock { FontSize = 11.5, FontWeight = FontWeights.SemiBold, Foreground = B("#F9A8D4") };
            kicker.Child = _heroProfileChip;
            heroText.Children.Add(kicker);

            _heroTitle = new TextBlock { Text = T("جاهز للانطلاق", "Ready to Launch"), FontSize = 29, FontWeight = FontWeights.Bold, Foreground = Brushes.White, Margin = new Thickness(0, 10, 0, 0) };
            heroText.Children.Add(_heroTitle);
            _heroSub = new TextBlock { FontSize = 13.5, Foreground = B("#C3CFE4"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 20, 0) };
            heroText.Children.Add(_heroSub);
            Grid.SetColumn(heroText, 0);
            hg.Children.Add(heroText);

            StackPanel heroBtns = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Width = 246 };
            _btnPlay = CreateButton(T("تشغيل اللعبة", "PLAY GAME"), "FrdVicePlayButton", "\uE768");
            _btnPlay.Height = 56;
            _btnPlay.FontSize = 16;
            _btnPlay.Effect = new DropShadowEffect { Color = C("#E11D74"), BlurRadius = 22, ShadowDepth = 0, Opacity = 0.45 };
            _btnPlay.Click += OnPlayClicked;
            heroBtns.Children.Add(_btnPlay);

            _btnPrepare = CreateButton(T("تحضير المظللات مسبقاً", "Pre-warm Shader Cache"), "FrdSecondaryButton", "\uE945");
            _btnPrepare.Height = 40;
            _btnPrepare.Margin = new Thickness(0, 10, 0, 0);
            _btnPrepare.Background = Tint(B("#090E1D"), 0.72);
            _btnPrepare.BorderBrush = Tint(B("#FFFFFF"), 0.18);
            _btnPrepare.Click += OnPrepareShadersClicked;
            heroBtns.Children.Add(_btnPrepare);
            Grid.SetColumn(heroBtns, 1);
            hg.Children.Add(heroBtns);
            hero.Child = hg;
            sp.Children.Add(hero);

            // ---- Stat tiles ----
            UniformGrid tiles = new UniformGrid { Columns = 4, Margin = new Thickness(-6, 0, -6, 8) };
            tiles.Children.Add(CreateStatTile("\uE950", T("المعالج", "Processor"), AccentCyan, out _tileCpuValue, out _tileCpuSub));
            tiles.Children.Add(CreateStatTile("\uE7F4", T("كرت الشاشة", "Graphics Card"), VicePink, out _tileGpuValue, out _tileGpuSub));
            tiles.Children.Add(CreateStatTile("\uE7F8", T("الشاشة", "Display"), ViceCoral, out _tileDispValue, out _tileDispSub));
            tiles.Children.Add(CreateStatTile("\uE7B8", T("مكتبات التشغيل", "Runtimes"), OkGreen, out _tileRtValue, out _tileRtSub));
            sp.Children.Add(tiles);

            // ---- Game folder (LOCKED read-only display — changed only via Browse button) ----
            Border gameCard = CreateCard();
            StackPanel gs = new StackPanel();
            gs.Children.Add(CreateSectionTitle("\uE8B7", T("مجلد اللعبة", "Game Directory"),
                T("اختر المجلد الذي يضم game_scarlett_master.exe عبر زر الاستعراض.", "Select the folder containing game_scarlett_master.exe using Browse.")));
            Grid folderGrid = new Grid();
            folderGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            folderGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _txtGameDir = CreateTextBox();
            _txtGameDir.IsReadOnly = true;
            _txtGameDir.Focusable = false;
            _txtGameDir.Cursor = Cursors.Arrow;
            folderGrid.Children.Add(_txtGameDir);

            Button btnBrowse = CreateButton(T("استعراض...", "Browse..."), "FrdPrimaryButton", "\uE838");
            btnBrowse.Margin = new Thickness(10, 0, 0, 0);
            btnBrowse.Height = 38;
            btnBrowse.Click += BrowseGameFolder;
            Grid.SetColumn(btnBrowse, 1);
            folderGrid.Children.Add(btnBrowse);
            gs.Children.Add(folderGrid);

            StackPanel statusRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(2, 10, 0, 0) };
            _lblGameIcon = new TextBlock { FontFamily = new FontFamily(IconFont), FontSize = 13, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
            _lblGameStatus = new TextBlock { FontSize = 12.5, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
            statusRow.Children.Add(_lblGameIcon);
            statusRow.Children.Add(_lblGameStatus);
            gs.Children.Add(statusRow);
            gameCard.Child = gs;
            sp.Children.Add(gameCard);

            // ---- Smart Hardware Auto-Tuner & Profiles ----
            if (_device == null) _device = FrdHardware.ProbeSystem();
            PresetPlan planSmooth = FrdHardware.ComputePlan(_device, "Smooth");
            PresetPlan planSilent = FrdHardware.ComputePlan(_device, "Silent");
            PresetPlan planPeak = FrdHardware.ComputePlan(_device, "Peak");

            Border profCard = CreateCard();
            StackPanel ps = new StackPanel();
            Grid profHeader = new Grid();
            profHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            profHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            string tierPure = IsAr
                ? (_device.TierKey == "Ultra" ? "فئة فائقة" : (_device.TierKey == "High" ? "فئة عالية" : (_device.TierKey == "Mid" ? "فئة متوسطة" : "فئة اقتصادية")))
                : _device.GetTierLabel(false);
            UIElement profSecTitle = CreateSectionTitle("\uE945",
                T("التعرّف الذكي وبروفايلات الأداء", "Smart Device Tuner & Performance Profiles"),
                T("تم التعرّف على جهازك (" + tierPure + " • ذاكرة " + _device.VramGb + "GB • شاشة " + _device.RefreshHz + "Hz) وضبط أفضل سلاسة ودقة.",
                  "Auto-detected " + tierPure + " (" + _device.VramGb + "GB VRAM • " + _device.RefreshHz + "Hz) — tailored for optimal smoothness & resolution."));
            profHeader.Children.Add(profSecTitle);

            Button btnAutoTune = CreateButton(T("ضبط تلقائي لجهازي", "Auto-Tune My PC"), "FrdPrimaryButton", "\uE945");
            btnAutoTune.Height = 38;
            btnAutoTune.VerticalAlignment = VerticalAlignment.Top;
            btnAutoTune.Margin = new Thickness(10, 0, 0, 12);
            btnAutoTune.Click += OnAutoTuneDeviceClicked;
            Grid.SetColumn(btnAutoTune, 1);
            profHeader.Children.Add(btnAutoTune);
            ps.Children.Add(profHeader);

            UniformGrid pg = new UniformGrid { Columns = 3, Margin = new Thickness(-6, 0, -6, 0) };
            _rbSmooth = CreateProfileCard(
                T("متوازن", "Balanced Smooth"),
                planSmooth.TargetFps.ToString(),
                planSmooth.GetFormulaText(IsAr) + " • " + planSmooth.Resolution,
                T("أفضل توازن بين صفاء الصورة وثبات السلاسة وحرارة الجهاز. الخيار الموصى به لجهازك.",
                  "Best balance of image clarity, consistent frametimes, and cool thermals for your PC."),
                T("موصى به", "Recommended"));
            _rbSilent = CreateProfileCard(
                T("هادئ وبارد", "Silent & Cool"),
                planSilent.TargetFps.ToString(),
                planSilent.GetFormulaText(IsAr) + " • " + planSilent.Resolution,
                T("أقل استهلاك للطاقة والذاكرة ومراوح هادئة مع إخفاء ذكي أعلى للمجسمات البعيدة.",
                  "Lowest GPU/VRAM load and quietest acoustics with aggressive distant culling."),
                null);
            _rbPeak = CreateProfileCard(
                T("أقصى سلاسة", "Max Fluidity"),
                planPeak.TargetFps.ToString(),
                planPeak.GetFormulaText(IsAr) + " • " + planPeak.Resolution,
                T("أعلى معدل إطارات متاح لكرت الشاشة وتردد شاشتك (" + _device.RefreshHz + "Hz) بأقل زمن استجابة.",
                  "Maximum motion fluidity matched to your GPU architecture and " + _device.RefreshHz + "Hz display."),
                null);
            _rbSmooth.Checked += delegate { OnProfileChosen("Smooth"); };
            _rbSilent.Checked += delegate { OnProfileChosen("Silent"); };
            _rbPeak.Checked += delegate { OnProfileChosen("Peak"); };
            pg.Children.Add(_rbSmooth);
            pg.Children.Add(_rbSilent);
            pg.Children.Add(_rbPeak);
            ps.Children.Add(pg);
            profCard.Child = ps;
            sp.Children.Add(profCard);

            // ---- Quick settings (Instant Live Apply) ----
            Border qCard = CreateCard();
            StackPanel qs = new StackPanel();
            qs.Children.Add(CreateSectionTitle("\uE9E9",
                T("إعدادات سريعة (تطبيق فوري وتلقائي)", "Quick Settings (Instant Live Apply)"),
                T("أي تغيير هنا يُحفظ ويُطبّق فوراً في المحرك بدون الحاجة لإعادة الضبط.", "Every change saves & hot-reloads immediately into the engine.")));
            UniformGrid combos = new UniformGrid { Columns = 4, Margin = new Thickness(-8, 0, -8, 6) };
            _cmbRenderer = CreateCombo(new string[] { "compatibility", "native" });
            combos.Children.Add(CreateStackedField(T("وضع المحرك (1.1.6)", "Engine Renderer"), T("compatibility للمودات والتعريب • native لأداء معالج مباشر", "compatibility for Mods/Arabic • native direct D3D12"), _cmbRenderer));
            _cmbConsole = CreateCombo(new string[] { "series-s", "series-x" });
            combos.Children.Add(CreateStackedField(T("نموذج الكونسول", "Console Profile"), T("Series S للكرت 6-10GB • Series X لـ 12GB+", "Series S for 6-10GB • Series X for 12GB+"), _cmbConsole));
            _cmbResolution = CreateCombo(new string[] { "3840x2400", "3840x2160", "3440x1440", "2560x1600", "2560x1440", "1920x1200", "1920x1080", "1680x1050", "1664x936", "1280x800", "1280x720" });
            combos.Children.Add(CreateStackedField(T("دقة العرض الفعلية", "Render Output Resolution"), T("تُرسل فعلياً للمحرك بدون تقييد", "Applied directly to engine backbuffers"), _cmbResolution));
            _cmbDisplayMode = CreateCombo(new string[] { "borderless", "windowed" });
            combos.Children.Add(CreateStackedField(T("وضع النافذة", "Window Mode"), T("Borderless لملء الشاشة السلس (Alt+Enter)", "Borderless fullscreen or movable window"), _cmbDisplayMode));
            qs.Children.Add(combos);

            UniformGrid toggles = new UniformGrid { Columns = 2 };
            _chkSmartCulling = CreateCheck(T("الإخفاء الذكي وكاش الكاميرا", "Smart Frustum Culling"), T("فلترة رسم مبكرة خارج زاوية الكاميرا", "Early draw filtering and bounded inflate cache"));
            _chkUnlockAddons = CreateCheck(T("تفعيل حزم Ultimate & Vice City", "Unlock Ultimate & Vice City Packs"), T("تفعيل محتويات وحزم الإضافات داخل اللعبة", "Enables owned Ultimate & Vice City content packs"));
            _chkAutoDldsr = CreateCheck(T("تبديل DLDSR تلقائياً", "Auto-switch DLDSR"), T("ينقل الشاشة لـ 1440p أثناء اللعب ويعيدها بأمان عند الخروج", "Switches display to 1440p on launch and restores safely"));
            _chkSkipIntro = CreateCheck(T("تخطي المقدمة", "Skip Intro Videos"), T("دخول مباشر وسريع للقائمة الرئيسية", "Jump straight to main menu on startup"));
            _chkAutoMin = CreateCheck(T("تصغير النافذة أثناء اللعب", "Minimize While Playing"), T("تصغير FRD تلقائياً عند إقلاع المحرك", "Minimize FRD window automatically once gameplay begins"));
            toggles.Children.Add(_chkSmartCulling);
            toggles.Children.Add(_chkUnlockAddons);
            toggles.Children.Add(_chkAutoDldsr);
            toggles.Children.Add(_chkSkipIntro);
            toggles.Children.Add(_chkAutoMin);
            qs.Children.Add(toggles);
            qCard.Child = qs;
            sp.Children.Add(qCard);

            // ---- Real Super-Resolution & Complete File Localization Center ----
            Border arResCard = CreateCard();
            StackPanel ars = new StackPanel();
            int arModsActive = FrdLocalization.CountActiveArabicModules();
            ars.Children.Add(CreateSectionTitle("\uE774",
                T("محرك الدقة الفائقة الحقيقية وتعريب الملفات الشامل (4K UI + RTL)", "True Super-Resolution & Complete Arabic Localization Engine"),
                T("يرفع دقة الرندر الفعلي ومسافة الخامات ومستوى Mip-Bias داخل المحرك فعلياً، مع تعريب كامل للقصة والراديو والمحلات والسيارات والأسلحة بدقة خط 4K.",
                  "Applies real internal 2K/4K super-sampling, negative mip-bias & double texture LOD distance, plus 7-layer 4K Arabic localization.")));

            _lblArabicEngineSummary = new TextBlock
            {
                Text = T("✔ منظومة التعريب الفعلي نشطة (" + arModsActive + "/7 وحدات): 458,600 نص قصة وحوارات + الراديو + المحلات + الحلبة + السيارات + الأسلحة + VISE RTL",
                         "✔ File Localization Active (" + arModsActive + "/7 layers): 458,600 dialogue entries + Radio + Shops + Arena + Cars + Weapons + VISE RTL"),
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = OkGreen,
                Margin = new Thickness(0, 0, 0, 12)
            };
            ars.Children.Add(_lblArabicEngineSummary);

            Grid clarityRow = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            clarityRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            clarityRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _cmbClarityTier = CreateCombo(new string[] { "ultra-2k", "ultra-4k", "crisp-hd", "performance" });
            _cmbClarityTier.SelectionChanged += delegate
            {
                if (_loading) return;
                string picked = GetCombo(_cmbClarityTier, "ultra-2k");
                FrdHardware.ApplyRealClarityTier(_cfg, _device ?? FrdHardware.ProbeSystem(), picked, true);
                _loading = true;
                try { LoadConfigToControls(); }
                finally { _loading = false; }
                FrdStorage.Save(_cfg);
                RefreshDashboard();
                SetStatus(T("✔ تم تطبيق مستوى الدقة الحقيقية وتحديث الخامات فوراً: " + picked.ToUpperInvariant(), "✔ Applied real super-resolution & texture clarity tier: " + picked.ToUpperInvariant()));
            };
            clarityRow.Children.Add(CreateFieldRow(
                T("مستوى الدقة الفعلية والوضوح البصري", "True Render Resolution & Clarity Tier"),
                T("ultra-2k يرسم بدقة 2560x1440 حقيقية مع خامات Ultra الكاملة وإلغاء الضبابية • ultra-4k لدقة 3840x2160", "ultra-2k renders real 2560x1440 + full Ultra textures & negative mip-bias • ultra-4k renders 3840x2160"),
                _cmbClarityTier));

            Button btnRepairAr = CreateButton(T("تحديث وتفعيل كل ملفات التعريب", "Verify & Activate All Arabic Files"), "FrdPrimaryButton", "\uE896");
            btnRepairAr.Height = 38;
            btnRepairAr.Margin = new Thickness(12, 0, 0, 0);
            btnRepairAr.VerticalAlignment = VerticalAlignment.Center;
            btnRepairAr.Click += delegate
            {
                int n = FrdLocalization.RepairAllArabicLocalizationPacks();
                int activeNow = FrdLocalization.CountActiveArabicModules();
                if (_lblArabicEngineSummary != null)
                {
                    _lblArabicEngineSummary.Text = T(
                        "✔ تم تحديث وحقن جميع ملفات التعريب (" + activeNow + "/7 وحدات • " + n + " ملف معرّب نشط + خط 4K RTL)!",
                        "✔ Verified & injected all Arabic localization files (" + activeNow + "/7 layers • " + n + " files + 4K RTL font)!");
                }
                RefreshModsList();
                SetStatus(T("✔ تم ترقية وتفعيل كافة ملفات التعريب والخطوط العربية بنجاح.", "✔ All Arabic translation files & fonts activated."));
            };
            Grid.SetColumn(btnRepairAr, 1);
            clarityRow.Children.Add(btnRepairAr);
            ars.Children.Add(clarityRow);

            UniformGrid arToggles = new UniformGrid { Columns = 2 };
            _chkFourKUiPlane = CreateCheck(T("لوحة نصوص وترجمة عربية بدقة 4K حقيقية", "True 4K Arabic Subtitles & HUD Plane"), T("يرسم الخط العربي والترجمة والخريطة بدقة 3840x2160 فائقة الحدة", "Renders Arabic fonts, subtitles & HUD on a crisp 3840x2160 plane"));
            _chkSharpNoDof = CreateCheck(T("إلغاء ضبابية العمق والعدسة (وضوح كامل للأفق)", "Remove Console Depth-of-Field & Edge Blur"), T("يزيل غباش الخلفية وتعتيم الأطراف لتظهر المدينة بأقصى نقاء", "Disables background DoF blur and dark vignette corners"));
            _chkArabicRtl = CreateCheck(T("تخطيط السطور العربية الأصلي (RTL + التفاف ذكي)", "Native RTL Arabic Dialogue & Smart Word-Wrap"), T("ضبط اتجاه المحادثات وعرض الحروف العربية من الخط المثبّت", "True right-to-left subtitle layout with font-measured widths"));
            _chkNoLetterbox = CreateCheck(T("إزالة الحواف السوداء وتنعيم ظلال المصابيح", "Remove Black Letterbox & Smooth Shadows"), T("ملء الشاشة بالكامل في المشاهد مع تنعيم حواف الظلال", "Full-bleed cutscenes with hardware lamp shadow smoothing"));
            arToggles.Children.Add(_chkFourKUiPlane);
            arToggles.Children.Add(_chkSharpNoDof);
            arToggles.Children.Add(_chkArabicRtl);
            arToggles.Children.Add(_chkNoLetterbox);
            ars.Children.Add(arToggles);
            arResCard.Child = ars;
            sp.Children.Add(arResCard);

            sv.Content = sp;
            return sv;
        }

        private UIElement BuildGraphicsPage()
        {
            ScrollViewer sv = CreateScroll();
            StackPanel sp = new StackPanel();
            sp.Children.Add(CreatePageHeader(
                T("الرسوميات والأداء (تطبيق حي ومباشر)", "Graphics & Performance (Live Hot-Reload)"),
                T("كل خيار هنا يُطبّق فعلياً وفوراً في ملف المحرك settings.ini ويتزامن بالاتجاهين مع قائمة FRD الجانبية (F10) حتى أثناء اللعب.",
                  "Every control writes atomically to settings.ini for instant live hot-reload and two-way sync with the in-game FRD Side Menu (F10).")));

            Border c1 = CreateCard();
            StackPanel s1 = new StackPanel();
            s1.Children.Add(CreateSectionTitle("\uE7B3", T("رفع الدقة وتوليد الإطارات", "Upscaling & Frame Generation"), T("دعم كامل لـ DLSS 4 / 5 و FSR و XeSS و Reflex مع تطبيق فوري.", "Live DLSS 4/5 Transformer, FSR, XeSS, Multi-Frame Generation, and Reflex.")));
            _cmbUpscaler = CreateCombo(new string[] { "dlss", "fsr", "xess", "off" });
            s1.Children.Add(CreateFieldRow(T("محرك رفع الدقة", "Upscaler Backend"), null, _cmbUpscaler));
            _cmbUpscalerMode = CreateCombo(new string[] { "quality", "balanced", "performance", "ultra quality", "native", "ultra performance" });
            s1.Children.Add(CreateFieldRow(T("جودة رفع الدقة", "Upscaler Quality Mode"), T("Quality أصفى صورة، Native لتفعيل DLAA الكامل", "Quality for sharp image; Native enables full-res DLAA"), _cmbUpscalerMode));
            _cmbSharpening = CreateCombo(new string[] { "off", "0.1", "0.2", "0.3", "0.4", "0.5", "0.7", "1" });
            s1.Children.Add(CreateFieldRow(T("حدة الصورة (Sharpening)", "Upscaler Sharpening"), T("0.2 متوازنة ونقية، ارفعها لتفاصيل أكثر حدة", "0.2 is clean & natural; raise for extra crispness"), _cmbSharpening));
            _cmbSharpener = CreateCombo(new string[] { "rcas", "nis", "cas" });
            s1.Children.Add(CreateFieldRow(T("فلتر التوضيح", "Sharpening Filter"), T("RCAS افتراضي مضاد للهالات، أو NIS / CAS", "RCAS anti-ringing (default), NIS, or CAS"), _cmbSharpener));
            _cmbDlssPreset = CreateCombo(new string[] { "K", "M", "J", "L", "E", "default" });
            s1.Children.Add(CreateFieldRow(T("نموذج DLSS", "DLSS Model Preset"), T("K و M أحدث نماذج Transformer عالية الدقة", "Presets K & M select the latest Transformer models"), _cmbDlssPreset));
            _cmbFrameRate = CreateCombo(new string[] { "120", "60", "40", "30", "20" });
            s1.Children.Add(CreateFieldRow(T("سقف الإطارات الأساسية", "Native Base FPS Cap"), T("يُطبق لحظياً داخل اللعبة", "Updates live while playing"), _cmbFrameRate));
            _cmbFrameGenerator = CreateCombo(new string[] { "dlss", "fsr", "xess" });
            s1.Children.Add(CreateFieldRow(T("مولّد الإطارات", "Frame Generator"), null, _cmbFrameGenerator));
            _cmbFrameGen = CreateCombo(new string[] { "off", "2x", "3x", "4x" });
            s1.Children.Add(CreateFieldRow(T("مضاعف التوليد", "Frame Generation Multiplier"), T("2x لجميع الكروت، وحتى 4x على RTX 50 / Arc", "2x universal; up to 4x on RTX 50 & Intel Arc"), _cmbFrameGen));
            _cmbReflex = CreateCombo(new string[] { "on", "boost", "off" });
            s1.Children.Add(CreateFieldRow(T("استجابة NVIDIA Reflex", "NVIDIA Reflex Low Latency"), T("يقلل زمن استجابة الماوس واليد فوراً", "Minimizes render queue latency live"), _cmbReflex));
            UniformGrid t1 = new UniformGrid { Columns = 2 };
            _chkVsync = CreateCheck(T("مزامنة عمودية (V-Sync)", "Vertical Sync (V-Sync)"), T("إيقافها يقلل التأخير على شاشات G-Sync / FreeSync", "Leave off for lowest latency on VRR displays"));
            _chkRayRecon = CreateCheck("DLSS Ray Reconstruction", T("تجريبي — أوقفه مع توليد الإطارات لمنع كراش 0x887A0006", "Experimental — keep OFF with Frame Gen to prevent 0x887A0006 crash"));
            _chkNeuralRender = CreateCheck("DLSS 5 Neural Rendering", T("ثقيل جداً — يُنصح بإيقافه على كروت 8–12GB لمنع اللاك والدروبات", "Very heavy — leave OFF on 8–12GB GPUs to prevent frame drops"));
            _chkFrameWarp = CreateCheck("Reflex 2 Frame Warp", T("تجريبي — يسبب تعليق الكرت إذا فُعّل مع توليد الإطارات 2x/4x", "Experimental — causes GPU hang if combined with 2x/4x Frame Gen"));
            t1.Children.Add(_chkVsync);
            t1.Children.Add(_chkRayRecon);
            t1.Children.Add(_chkNeuralRender);
            t1.Children.Add(_chkFrameWarp);
            s1.Children.Add(t1);
            c1.Child = s1;
            sp.Children.Add(c1);

            Border c2 = CreateCard();
            StackPanel s2 = new StackPanel();
            s2.Children.Add(CreateSectionTitle("\uE7B5", T("جودة العالم، الإضاءة وكثافة المدينة", "World Quality, Lighting & City Density"), T("جميع إعدادات الظلال والخامات وكثافة المشاة والمركبات تعمل فعلياً وبشكل حي.", "Real engine lighting, texture, shadow, and live population density controls.")));
            _cmbTextureDetail = CreateCombo(new string[] { "full", "1 level down", "2 levels down" });
            s2.Children.Add(CreateFieldRow(T("تفاصيل الخامات (استهلاك VRAM)", "Texture Streaming Detail"), T("full لأعلى دقة خامات حقيقية، وتخفيض مستوى للكروت 6–8GB", "full for maximum real texture resolution; 1–2 levels down for 4–8GB cards"), _cmbTextureDetail));
            _cmbTextureSharpness = CreateCombo(new string[] { "sharp", "soft" });
            s2.Children.Add(CreateFieldRow(T("حدة نسيج الخامات (Texture Sharpness)", "Hardware Texture Sharpness"), T("sharp يفعّل أصفى قراءة لتفاصيل الأسطح والوجوه والملابس", "sharp enables crisp high-frequency surface sampling"), _cmbTextureSharpness));
            _cmbMipBias = CreateCombo(new string[] { "-2", "-1", "-0.5", "0", "0.5" });
            s2.Children.Add(CreateFieldRow(T("انحياز دقة الخامات (Negative Mip-Bias)", "Texture Mip-Level Bias"), T("القيم السالبة (-0.5 و -1) تفرض تحميل خامات أعلى دقة على البعد", "Negative values (-0.5 / -1) force higher-resolution mipmaps at distance"), _cmbMipBias));
            _cmbTexLodDist = CreateCombo(new string[] { "1", "1.5", "2", "4" });
            s2.Children.Add(CreateFieldRow(T("مضاعف مسافة الخامات عالية الدقة (HD Texture LOD)", "HD Texture Distance Multiplier"), T("2 يضاعف مسافة ظهور خامات Ultra على المباني والسيارات", "2x doubles the distance at which full HD building & car textures load"), _cmbTexLodDist));
            _cmbColorFilter = CreateCombo(new string[] { "0%", "25%", "50%", "75%", "100%" });
            s2.Children.Add(CreateFieldRow(T("صفاء ألوان فاي ستي (إزالة الاصفرار)", "Vice Color Clarity Filter"), T("يخفف الطبقة الصفراء لإبراز ألوان ميامي الحقيقية فوراً", "Reduces yellow tint live for vibrant Miami colors"), _cmbColorFilter));
            _cmbBvh = CreateCombo(new string[] { "low", "medium", "high", "ultra" });
            s2.Children.Add(CreateFieldRow(T("جودة هياكل تتبع الأشعة (BVH)", "Ray Tracing BVH Quality"), null, _cmbBvh));
            _cmbShadowQuality = CreateCombo(new string[] { "low", "medium", "high", "ultra" });
            s2.Children.Add(CreateFieldRow(T("جودة الظلال والشمس", "Sun & Local Shadow Quality"), null, _cmbShadowQuality));
            _cmbVolumetrics = CreateCombo(new string[] { "low", "medium", "high", "ultra" });
            s2.Children.Add(CreateFieldRow(T("جودة الضباب وأشعة الضوء", "Volumetric Fog & Light Shafts"), null, _cmbVolumetrics));
            _cmbSmallCull = CreateCombo(new string[] { "0", "0.5", "1", "2", "4" });
            s2.Children.Add(CreateFieldRow(T("إخفاء المجسمات الصغيرة", "Small Object Cull Threshold"), T("قيمة أعلى = إخفاء أسرع للتفاصيل الدقيقة البعيدة", "Higher value culls tiny distant props earlier"), _cmbSmallCull));
            _cmbLodScale = CreateCombo(new string[] { "0.5", "0.75", "1", "1.5" });
            s2.Children.Add(CreateFieldRow(T("مدى تفاصيل المجسمات والعشب", "Geometry & Foliage LOD Scale"), null, _cmbLodScale));
            _cmbDrawScale = CreateCombo(new string[] { "50%", "60%", "70%", "80%", "90%", "100%", "125%", "150%" });
            s2.Children.Add(CreateFieldRow(T("مقياس مسافة الرسم الكلي", "Draw Distance Scale"), null, _cmbDrawScale));
            _cmbCrowd = CreateCombo(new string[] { "25%", "50%", "65%", "75%", "85%", "100%", "125%", "150%" });
            s2.Children.Add(CreateFieldRow(T("كثافة المشاة (تطبيق حي)", "Pedestrian Density (Live)"), null, _cmbCrowd));
            _cmbTraffic = CreateCombo(new string[] { "25%", "50%", "65%", "75%", "85%", "100%", "125%", "150%" });
            s2.Children.Add(CreateFieldRow(T("كثافة المركبات (تطبيق حي)", "Traffic Density (Live)"), null, _cmbTraffic));
            UniformGrid t2 = new UniformGrid { Columns = 2 };
            _chkAniso16 = CreateCheck(T("تنعيم الطرق والأسطح 16x AF", "16x Anisotropic Road Filtering"), T("يحافظ على حدة الإسفلت والأرضيات من الزوايا البعيدة", "Keeps roads and surfaces razor-sharp at oblique angles"));
            _chkFullReflections = CreateCheck(T("انعكاسات تتبع أشعة كاملة الدقة", "Full-Detail Ray-Traced Reflections"), T("للكروت 16GB+ فقط — إيقافه يمنع امتلاء VRAM والتقطيع", "For 16GB+ GPUs — leave OFF on 12GB cards to prevent VRAM stutters"));
            t2.Children.Add(_chkAniso16);
            t2.Children.Add(_chkFullReflections);
            s2.Children.Add(t2);
            c2.Child = s2;
            sp.Children.Add(c2);

            Border c3 = CreateCard();
            StackPanel s3 = new StackPanel();
            s3.Children.Add(CreateSectionTitle("\uE950", T("المعالج والتوقيت والمؤثرات", "CPU Threading, Pacing & FX"), null));
            _cmbSubrender = CreateCombo(new string[] { "0", "5", "6", "7", "8" });
            s3.Children.Add(CreateFieldRow(T("خيوط تسجيل الرسم (Subrender)", "Subrender Worker Threads"), T("0 = توازن تلقائي ذكي، أو 5 إلى 8 خيوط", "0 = automatic optimal scaling, or 5 to 8 threads"), _cmbSubrender));
            _cmbInflateMb = CreateCombo(new string[] { "512", "1024", "1536", "2048" });
            s3.Children.Add(CreateFieldRow(T("كاش فك ضغط البيانات السريع (MB)", "DirectStorage Inflate Cache (MB)"), T("يسرّع تدفق ملفات المدينة أثناء القيادة السريعة", "Accelerates world streaming while driving fast"), _cmbInflateMb));
            UniformGrid t3 = new UniformGrid { Columns = 3 };
            _chkFramePacing = CreateCheck(T("تنظيم الإطارات السلس", "Smooth Frame Pacing"), T("يمنع تذبذب وقت الإطار لنعومة ثابتة", "Adaptive frame pacer for consistent frametimes"));
            _chkRainFix = CreateCheck(T("إصلاح المطر والسماء", "Rain & Sky Weather Fix"), T("مطابقة إضاءة السماء أثناء المطر", "Matches sky lighting to rain"));
            _chkAsyncCompute = CreateCheck(T("الحوسبة غير المتزامنة (Async)", "Asynchronous Compute"), T("إيقافه يمنع تعارض طوابير DX12 وكراش 0x887A0006 مع DLSS 4x", "Leave OFF with DLSS 3x/4x to prevent DX12 relay-fence GPU hangs"));
            _chkMotionBlur = CreateCheck(T("ضبابية الحركة", "Motion Blur"), null);
            _chkHeatHaze = CreateCheck(T("سراب الحرارة", "Heat Haze"), null);
            _chkPerfOverlay = CreateCheck(T("لوحة أداء FRD (F9)", "FRD Performance HUD (F9)"), null);
            t3.Children.Add(_chkFramePacing);
            t3.Children.Add(_chkRainFix);
            t3.Children.Add(_chkAsyncCompute);
            t3.Children.Add(_chkMotionBlur);
            t3.Children.Add(_chkHeatHaze);
            t3.Children.Add(_chkPerfOverlay);
            s3.Children.Add(t3);
            c3.Child = s3;
            sp.Children.Add(c3);

            sv.Content = sp;
            return sv;
        }

        private UIElement BuildControlsPage()
        {
            ScrollViewer sv = CreateScroll();
            StackPanel sp = new StackPanel();
            sp.Children.Add(CreatePageHeader(
                T("التحكم والأزرار", "Controls & Input"),
                T("إعدادات يد DualSense، حساسية الماوس والكيبورد، واختصارات التحكم داخل اللعبة.", "DualSense controller tuning, safe Mouse & Keyboard presets, and in-game hotkeys.")));

            Border c1 = CreateCard();
            StackPanel s1 = new StackPanel();
            s1.Children.Add(CreateSectionTitle("\uE7FC", T("يد التحكم (DualSense / Gamepad)", "Controller & DualSense"), null));
            _cmbDsInput = CreateCombo(new string[] { "auto", "native", "sdl" });
            s1.Children.Add(CreateFieldRow(T("وضع قراءة اليد", "PlayStation Input Backend"), T("اختر sdl في حال عدم استجابة يد DualSense", "Switch to sdl if wireless DualSense input is not detected"), _cmbDsInput));
            _cmbDsTriggers = CreateCombo(new string[] { "strong", "medium", "weak", "off" });
            s1.Children.Add(CreateFieldRow(T("مقاومة أزرار L2 / R2 التكيفية", "Adaptive Trigger Resistance"), null, _cmbDsTriggers));
            _chkDsHaptics = CreateCheck(T("الاهتزاز التفاعلي الدقيق (Haptics)", "DualSense Haptic Feedback"), null);
            s1.Children.Add(_chkDsHaptics);
            c1.Child = s1;
            sp.Children.Add(c1);

            // Structured safe M&K options (replaces raw editable text editor so user cannot corrupt bindings)
            Border cMk = CreateCard();
            StackPanel sMk = new StackPanel();
            sMk.Children.Add(CreateSectionTitle("\uE962", T("الماوس والكيبورد", "Mouse & Keyboard Presets"),
                T("ضبط آمن ومباشر بدون تعديل نصي يدوي على ملفات النظام.", "Safe structured presets — protects configuration files from manual syntax errors.")));
            _cmbMouseSens = CreateCombo(new string[] { "0.100", "0.135", "0.180", "0.240" });
            sMk.Children.Add(CreateFieldRow(T("حساسية حركة الكاميرا بالماوس", "Mouse Look Sensitivity"), T("0.135 هي القيمة القياسية المتوازنة", "0.135 is the balanced default"), _cmbMouseSens));
            UniformGrid mkToggles = new UniformGrid { Columns = 2 };
            _chkMenuMouse = CreateCheck(T("مؤشر الماوس داخل القوائم", "Menu Mouse Cursor"), T("تفعيل تحريك المؤشر داخل القوائم والخريطة", "Enable native cursor control in pause menus"));
            _chkKeyboardDriving = CreateCheck(T("تحسين قيادة المركبات بالكيبورد", "Enhanced Keyboard Driving"), T("توجيه سلس وتوسيط تلقائي للكاميرا", "Smooth steering curve and auto-centering"));
            mkToggles.Children.Add(_chkMenuMouse);
            mkToggles.Children.Add(_chkKeyboardDriving);
            sMk.Children.Add(mkToggles);

            StackPanel mkBtns = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 12, 0, 0) };
            Button btnApplyMk = CreateButton(T("تطبيق ضبط الماوس والكيبورد", "Apply Mouse & Keyboard Preset"), "FrdPrimaryButton", "\uE73E");
            btnApplyMk.Click += delegate
            {
                ApplyStructuredBindingsPreset(false);
                SetStatus(T("تم تحديث ضبط الماوس والكيبورد بأمان.", "Mouse & Keyboard preset applied."));
            };
            Button btnResetMk = CreateButton(T("استعادة الأزرار الافتراضية", "Restore Default Bindings"), "FrdSecondaryButton", "\uE777");
            btnResetMk.Margin = new Thickness(10, 0, 0, 0);
            btnResetMk.Click += delegate
            {
                ApplyStructuredBindingsPreset(true);
                LoadBindingsPresetToControls();
                SetStatus(T("تمت استعادة الأزرار الافتراضية.", "Default bindings restored."));
            };
            mkBtns.Children.Add(btnApplyMk);
            mkBtns.Children.Add(btnResetMk);
            sMk.Children.Add(mkBtns);
            cMk.Child = sMk;
            sp.Children.Add(cMk);

            Border c2 = CreateCard();
            StackPanel s2 = new StackPanel();
            s2.Children.Add(CreateSectionTitle("\uE765", T("اختصارات داخل اللعبة", "In-Game Hotkeys Reference"), null));
            WrapPanel keys = new WrapPanel();
            string[][] shortcuts = IsAr
                ? new string[][]
                {
                    new string[] { "F5", "تبديل المشي" }, new string[] { "F6", "قفل الماوس" }, new string[] { "F7", "منظور الشخص الأول" },
                    new string[] { "F8", "توسيط كاميرا المركبة" }, new string[] { "F9", "لوحة أداء FRD" }, new string[] { "F10", "قائمة FRD الجانبية" },
                    new string[] { "F11", "إخفاء التنبيهات" }, new string[] { "Alt+Enter", "ملء الشاشة" },
                    new string[] { "WASD", "الحركة والقيادة" }, new string[] { "Space", "فرامل يد / قفز" }, new string[] { "Tab", "عجلة الأسلحة" }
                }
                : new string[][]
                {
                    new string[] { "F5", "Toggle Walk" }, new string[] { "F6", "Lock Mouse" }, new string[] { "F7", "First-Person View" },
                    new string[] { "F8", "Center Vehicle Cam" }, new string[] { "F9", "FRD Performance HUD" }, new string[] { "F10", "FRD Live Side Menu" },
                    new string[] { "F11", "Hide Alerts" }, new string[] { "Alt+Enter", "Fullscreen" },
                    new string[] { "WASD", "Move & Drive" }, new string[] { "Space", "Handbrake / Jump" }, new string[] { "Tab", "Weapon Wheel" }
                };
            foreach (string[] s in shortcuts) keys.Children.Add(CreateKeyChip(s[0], s[1]));
            s2.Children.Add(keys);
            c2.Child = s2;
            sp.Children.Add(c2);

            sv.Content = sp;
            return sv;
        }

        private UIElement BuildSavesPage()
        {
            ScrollViewer sv = CreateScroll();
            StackPanel sp = new StackPanel();
            sp.Children.Add(CreatePageHeader(
                T("ملفات الحفظ وتقدم اللعبة", "Savegames & Story Progress"),
                T("حفظ تلقائي مستمر لتقدمك داخل Engine\\data\\7952987A\\saves، مع إمكانية استيراد ملفات حفظ خارجية (.zip أو مجلد) والنسخ الاحتياطي الآمن.",
                  "Automatic persistent progress saving in Engine\\data\\7952987A\\saves with one-click savegame import (.zip or folder) and safety backups.")));

            Border cTop = CreateCard();
            StackPanel sTop = new StackPanel();
            sTop.Children.Add(CreateSectionTitle("\uE74E",
                T("إدارة واستيراد التخزينات", "Manage & Import Save Files"),
                T("يأخذ FRD نسخة احتياطية تلقائية من تقدمك الحالي قبل استيراد أي تخزينة جديدة ويزيل قفل القراءة لضمان استمرار الحفظ داخل اللعبة.",
                  "FRD automatically backs up your existing progress before importing and unlocks write permissions so in-game saving always works.")));

            _lblSavesSummary = new TextBlock { FontSize = 13, Foreground = OkGreen, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 12) };
            sTop.Children.Add(_lblSavesSummary);

            WrapPanel actions = new WrapPanel { Margin = new Thickness(0, 0, 0, 14) };
            Button btnImpZip = CreateButton(T("إضافة ملف حفظ (.zip / ملف)", "Import Save (.zip / File)"), "FrdPrimaryButton", "\uE8B5");
            btnImpZip.Margin = new Thickness(0, 0, 8, 8);
            btnImpZip.Click += OnImportSaveFileClicked;

            Button btnStarter = CreateButton(T("حقن التخزينات المدمجة (16 تخزينة)", "Inject Bundled Saves (16 Slots)"), "FrdSecondaryButton", "\uE896");
            btnStarter.Margin = new Thickness(0, 0, 8, 8);
            btnStarter.Click += OnInjectStarterSavesClicked;

            Button btnImpDir = CreateButton(T("استيراد مجلد حفظ", "Import Save Folder"), "FrdSecondaryButton", "\uE8B7");
            btnImpDir.Margin = new Thickness(0, 0, 8, 8);
            btnImpDir.Click += OnImportSaveFolderClicked;

            Button btnBackup = CreateButton(T("نسخ احتياطي الآن", "Backup Progress Now"), "FrdSecondaryButton", "\uE74E");
            btnBackup.Margin = new Thickness(0, 0, 8, 8);
            btnBackup.Click += OnBackupSavesClicked;

            Button btnOpenDir = CreateButton(T("فتح مجلد الحفظ", "Open Saves Folder"), "FrdSecondaryButton", "\uE838");
            btnOpenDir.Margin = new Thickness(0, 0, 8, 8);
            btnOpenDir.Click += delegate
            {
                FrdPaths.EnsureDirectories();
                try { Process.Start("explorer.exe", "\"" + FrdPaths.SavesDir + "\""); } catch { }
            };

            Button btnRefreshSaves = CreateButton(T("تحديث", "Refresh"), "FrdSecondaryButton", "\uE72C");
            btnRefreshSaves.Margin = new Thickness(0, 0, 0, 8);
            btnRefreshSaves.Click += delegate { RefreshSavesList(); };

            actions.Children.Add(btnImpZip);
            actions.Children.Add(btnStarter);
            actions.Children.Add(btnImpDir);
            actions.Children.Add(btnBackup);
            actions.Children.Add(btnOpenDir);
            actions.Children.Add(btnRefreshSaves);
            sTop.Children.Add(actions);

            _savesListPanel = new StackPanel();
            sTop.Children.Add(_savesListPanel);
            cTop.Child = sTop;
            sp.Children.Add(cTop);

            sv.Content = sp;
            return sv;
        }

        private UIElement BuildModsPage()
        {
            ScrollViewer sv = CreateScroll();
            StackPanel sp = new StackPanel();
            sp.Children.Add(CreatePageHeader(
                T("إدارة الإضافات وإزالة المودات الجذرية (Mods & Deep Uninstaller)", "Mods Manager & Deep Uninstaller"),
                T("إدارة شاملة لمودات .dll و .asi وسكربتات VISE (.luau) مع إزالة جذرية تنظف المجلدات المرافقة والملفات الجانبية بدون أي بقايا.",
                  "Unified manager for .dll, .asi, root proxies, and VISE .luau scripts with surgical deep-removal of companion folders & logs.")));

            Border c = CreateCard();
            StackPanel s = new StackPanel();
            Grid bar = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            _chkDisableAllMods = CreateCheck(
                T("تعطيل كل المودات مؤقتاً (شاملة VISE و Proxy DLLs)", "Disable All Mods Temporarily (incl. VISE & Proxy DLLs)"),
                T("تشغيل خام مؤقت لاختبار الاستقرار بدون حذف أي ملفات", "Clean unmodded launch for troubleshooting without deleting files"));
            _chkDisableAllMods.Margin = new Thickness(0);
            bar.Children.Add(_chkDisableAllMods);

            StackPanel btns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button btnAdd = CreateButton(T("إضافة مود (.dll / .asi / .luau / .zip)", "Add Mod (.dll / .asi / .luau / .zip)"), "FrdPrimaryButton", "\uE710");
            btnAdd.Click += OnAddModClicked;
            Button btnOpenMods = CreateButton(T("فتح المجلد", "Open Folder"), "FrdSecondaryButton", "\uE838");
            btnOpenMods.Margin = new Thickness(8, 0, 0, 0);
            btnOpenMods.Click += delegate
            {
                FrdPaths.EnsureDirectories();
                try { Process.Start("explorer.exe", "\"" + FrdPaths.ModsDir + "\""); } catch { }
            };
            Button btnRefresh = CreateButton(T("تحديث", "Refresh"), "FrdSecondaryButton", "\uE72C");
            btnRefresh.Margin = new Thickness(8, 0, 0, 0);
            btnRefresh.Click += delegate { RefreshModsList(); };
            btns.Children.Add(btnAdd);
            btns.Children.Add(btnOpenMods);
            btns.Children.Add(btnRefresh);
            Grid.SetColumn(btns, 1);
            bar.Children.Add(btns);
            s.Children.Add(bar);

            // ---- Smart Bulk Removal & Orphan Cleanup Bar ----
            WrapPanel cleanBar = new WrapPanel { Margin = new Thickness(0, 0, 0, 14) };
            Button btnRemoveAddons = CreateButton(
                T("إزالة المودات الإضافية (بقاء التعريب)", "Remove Add-ons (Keep Arabic)"),
                "FrdSecondaryButton", "\uE74D");
            btnRemoveAddons.Margin = new Thickness(0, 0, 8, 8);
            btnRemoveAddons.Click += OnRemoveAddonModsKeepArabicClicked;

            Button btnCleanOrphans = CreateButton(
                T("تنظيف مخلفات وسجلات المودات", "Clean Orphan Folders & Logs"),
                "FrdSecondaryButton", "\uEA99");
            btnCleanOrphans.Margin = new Thickness(0, 0, 8, 8);
            btnCleanOrphans.Click += OnCleanModOrphansClicked;

            Button btnPureVanilla = CreateButton(
                T("إزالة كل المودات نهائياً (وضع خام 100%)", "Remove ALL Mods (100% Pure Vanilla)"),
                "FrdDangerButton", "\uE74D");
            btnPureVanilla.Margin = new Thickness(0, 0, 0, 8);
            btnPureVanilla.Click += OnRemoveAllModsVanillaClicked;

            cleanBar.Children.Add(btnRemoveAddons);
            cleanBar.Children.Add(btnCleanOrphans);
            cleanBar.Children.Add(btnPureVanilla);
            s.Children.Add(cleanBar);

            _modsListPanel = new StackPanel();
            s.Children.Add(_modsListPanel);
            c.Child = s;
            sp.Children.Add(c);

            Border cLib = CreateCard();
            StackPanel sLib = new StackPanel();
            Grid libHdr = new Grid();
            libHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            libHdr.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            libHdr.Children.Add(CreateSectionTitle("\uE8F1",
                T("مكتبة المودات والتعريب المدمجة (حقن ذكي أو إزالة فورية لكل حزمة)", "Built-in Arabic & VISE 1.2 Mod Library (One-Click Inject or Uninstall)"),
                T("تحكّم كامل بكل حزمة على حدة: حقن بضغطة واحدة أو إزالة جذرية تنظف جميع ملفات الحزمة ومجلداتها فوراً.",
                  "Full per-pack control: inject in one click or cleanly uninstall every file and folder belonging to any pack.")));
            Button btnInjAll = CreateButton(T("حقن كل الحزم (11)", "Inject All (11)"), "FrdPrimaryButton", "\uE896");
            btnInjAll.Height = 38;
            btnInjAll.VerticalAlignment = VerticalAlignment.Top;
            btnInjAll.Margin = new Thickness(10, 0, 0, 12);
            btnInjAll.Click += delegate
            {
                if (GuardEngineStoppedForModChange()) return;
                try
                {
                    int totalFiles = FrdMods.InjectAllLibraryPacks();
                    RefreshModsList();
                    SetStatus(T("✔ تم حقن وتفعيل جميع حزم المودات والتعريب الـ 11 (" + totalFiles + " ملف) بنجاح!", "✔ Injected all 11 mod & localization packs (" + totalFiles + " files)!"));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            };
            Grid.SetColumn(btnInjAll, 1);
            libHdr.Children.Add(btnInjAll);
            sLib.Children.Add(libHdr);
            _modLibPanel = new StackPanel();
            sLib.Children.Add(_modLibPanel);
            cLib.Child = sLib;
            sp.Children.Add(cLib);

            sv.Content = sp;
            return sv;
        }

        private UIElement BuildRuntimesPage()
        {
            ScrollViewer sv = CreateScroll();
            StackPanel sp = new StackPanel();
            sp.Children.Add(CreatePageHeader(
                T("مكتبات التشغيل الموثقة", "Verified Runtime Libraries"),
                T("فحص بصمة SHA-256 لمكتبات Microsoft و NVIDIA الرسمية قبل تشغيل المحرك.", "Cryptographic SHA-256 verification of official Microsoft & NVIDIA runtime binaries.")));
            Border c = CreateCard();
            StackPanel s = new StackPanel();
            _runtimesPanel = new StackPanel();
            _runtimesPanel.Children.Add(new TextBlock { Text = T("جاري الفحص...", "Checking runtimes..."), Foreground = TextMuted, Margin = new Thickness(0, 4, 0, 4) });
            s.Children.Add(_runtimesPanel);
            StackPanel actions = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 14, 0, 0) };
            Button btnRepair = CreateButton(T("فحص وتحميل المكتبات الناقصة", "Verify & Repair Missing Libraries"), "FrdPrimaryButton", "\uE90F");
            btnRepair.Height = 42;
            btnRepair.Click += OnRepairRuntimesClicked;
            Button btnRecheck = CreateButton(T("إعادة الفحص", "Re-check"), "FrdSecondaryButton", "\uE72C");
            btnRecheck.Height = 42;
            btnRecheck.Margin = new Thickness(10, 0, 0, 0);
            btnRecheck.Click += delegate { RefreshRuntimeStatus(true); };
            actions.Children.Add(btnRepair);
            actions.Children.Add(btnRecheck);
            s.Children.Add(actions);
            c.Child = s;
            sp.Children.Add(c);
            sv.Content = sp;
            return sv;
        }

        private UIElement BuildPcSetupPage()
        {
            ScrollViewer sv = CreateScroll();
            StackPanel sp = new StackPanel();
            sp.Children.Add(CreatePageHeader(
                T("إعداد وفحص الجهاز", "PC Setup & Diagnostics"),
                T("تحقق من جاهزية الكرت، جدولة العتاد HAGS، الذاكرة، ودقة DLDSR.", "Automatic checks for GPU pinning, HAGS scheduling, virtual memory, and DLDSR.")));
            Border c = CreateCard();
            StackPanel s = new StackPanel();
            _pcSetupPanel = new StackPanel();
            s.Children.Add(_pcSetupPanel);
            StackPanel actions = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 14, 0, 0) };
            bool isNv = (_device ?? FrdHardware.ProbeSystem()).IsNvidia;
            Button btnApply = CreateButton(
                isNv
                    ? T("تثبيت المحرك على كرت الشاشة الرئيسي وتحديث بروفايل NVIDIA", "Pin High-Performance GPU & Apply NVIDIA Profile")
                    : T("تثبيت المحرك على كرت الشاشة عالي الأداء", "Pin High-Performance Discrete GPU"),
                "FrdPrimaryButton", "\uE945");
            btnApply.Height = 42;
            btnApply.Click += OnApplyPcSetupClicked;
            Button btnRecheck = CreateButton(T("إعادة الفحص", "Re-check"), "FrdSecondaryButton", "\uE72C");
            btnRecheck.Height = 42;
            btnRecheck.Margin = new Thickness(10, 0, 0, 0);
            btnRecheck.Click += delegate { RefreshPcSetupPanel(); };
            actions.Children.Add(btnApply);
            actions.Children.Add(btnRecheck);
            s.Children.Add(actions);
            c.Child = s;
            sp.Children.Add(c);
            sv.Content = sp;
            return sv;
        }

        private UIElement BuildReStudioPage()
        {
            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            UIElement header = CreatePageHeader(
                T("استوديو الهندسة العكسية", "Reverse Engineering Studio"),
                T("فحص ملفات PE64 التنفيذية، إنتروبيا الأقسام، وحاويات المظللات (للقراءة فقط).", "Read-only inspection of PE64 headers, section Shannon entropy, and DXIL/SGD5 shader containers."));
            g.Children.Add(header);

            UniformGrid actions = new UniformGrid { Columns = 3, Margin = new Thickness(-6, 0, -6, 10) };
            actions.Children.Add(CreateActionTile("\uE7C3", T("فحص ملف تنفيذي", "Inspect PE64 Binary"), ".exe / .dll", OnReInspectFile));
            actions.Children.Add(CreateActionTile("\uE943", T("فحص حاوية مظللات", "Inspect Shader Pack"), ".dxil / .sgd5", OnReInspectShader));
            actions.Children.Add(CreateActionTile("\uE9D9", T("تغطية دوال اللعبة", "Game Import Census"), "Import Census", OnReCensus));
            Grid.SetRow(actions, 1);
            g.Children.Add(actions);

            _txtReOutput = CreateCodeBox(true);
            _txtReOutput.Text = T("جاهز — اختر أداة الفحص من الأعلى.", "Ready — select an inspection tool above.");
            Grid.SetRow(_txtReOutput, 2);
            g.Children.Add(_txtReOutput);
            return g;
        }

        private UIElement BuildConsolePage()
        {
            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid head = new Grid();
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            head.Children.Add(CreatePageHeader(
                T("سجل المحرك المباشر", "Live Engine Output"),
                T("مخرجات FRD-Core الحية أثناء اللعب أو تحضير المظللات.", "Real-time stdout/stderr stream from FRD-Core.")));
            StackPanel bar = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 4, 0, 0) };
            Button bCopy = CreateButton(T("نسخ", "Copy"), "FrdSecondaryButton", "\uE8C8");
            bCopy.Click += delegate { try { Clipboard.SetText(_txtConsole.Text ?? ""); SetStatus(T("تم نسخ السجل.", "Log copied.")); } catch { } };
            Button bClear = CreateButton(T("مسح", "Clear"), "FrdSecondaryButton", "\uE74D");
            bClear.Margin = new Thickness(8, 0, 0, 0);
            bClear.Click += delegate { _txtConsole.Clear(); _consoleHistory = ""; };
            bar.Children.Add(bCopy);
            bar.Children.Add(bClear);
            Grid.SetColumn(bar, 1);
            head.Children.Add(bar);
            g.Children.Add(head);

            _txtConsole = CreateCodeBox(true);
            _txtConsole.Foreground = B("#7DD3FC");
            _txtConsole.Text = _consoleHistory.Length > 0
                ? _consoleHistory
                : "[FRD Engine " + AppVersion + "] " + T("جاهز.", "Ready.") + "\r\n";
            Grid.SetRow(_txtConsole, 1);
            g.Children.Add(_txtConsole);
            return g;
        }

        private UIElement BuildAboutPage()
        {
            ScrollViewer sv = CreateScroll();
            StackPanel sp = new StackPanel();
            sp.Children.Add(CreatePageHeader(
                T("التحديثات وحول FRD", "Updates & About FRD"),
                T("تحديثات رسمية موقّعة رقمياً (RSA-3072 + SHA-256) ومعلومات حقوق الملكية.", "Cryptographically signed updates (RSA-3072 + SHA-256) and licensing information.")));

            // Strictly locked update card — ONLY Check & Install buttons, ZERO editable URLs or links
            Border cUpd = CreateCard();
            StackPanel sUpd = new StackPanel();
            sUpd.Children.Add(CreateSectionTitle("\uE895",
                T("التحديثات الرسمية المحمية", "Protected Official Updates"),
                T("يتصل التطبيق تلقائياً بالسيرفر الرسمي المدمج ويتحقق من التوقيع الرقمي RSA-3072 وبصمة SHA-256 قبل التثبيت.",
                  "Connected to the built-in official update server with mandatory RSA-3072 signature and SHA-256 verification.")));

            _lblUpdateStatus = CreateParagraph(
                T("الإصدار الحالي: " + AppVersion + " — اضغط «التحقق من التحديثات» لفحص وجود إصدار أحدث.",
                  "Current Version: " + AppVersion + " — click 'Check for Updates' to query the official release channel."));
            sUpd.Children.Add(_lblUpdateStatus);

            _lblUpdateNotes = new TextBlock { FontSize = 12.5, Foreground = TextMuted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 10), Visibility = Visibility.Collapsed };
            sUpd.Children.Add(_lblUpdateNotes);

            StackPanel ub = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 6, 0, 0) };
            Button bCheckUpd = CreateButton(T("التحقق من التحديثات", "Check for Updates"), "FrdPrimaryButton", "\uE72C");
            bCheckUpd.Height = 42;
            bCheckUpd.Click += OnCheckUpdatesClicked;

            _btnInstallUpdate = CreateButton(T("تثبيت التحديث الآن", "Install Update Now"), "FrdVicePlayButton", "\uE896");
            _btnInstallUpdate.Height = 42;
            _btnInstallUpdate.Margin = new Thickness(10, 0, 0, 0);
            _btnInstallUpdate.IsEnabled = (_pendingUpdate != null);
            _btnInstallUpdate.Click += OnInstallUpdateClicked;
            ub.Children.Add(bCheckUpd);
            ub.Children.Add(_btnInstallUpdate);
            sUpd.Children.Add(ub);
            cUpd.Child = sUpd;
            sp.Children.Add(cUpd);

            // Brand & Copyright Card with Vice emblem
            Border c1 = CreateCard();
            StackPanel s1 = new StackPanel();
            Grid brandHead = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            brandHead.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            brandHead.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            brandHead.Children.Add(CreateVicePalmBadge(42));
            StackPanel bt = new StackPanel { Margin = new Thickness(12, 0, 12, 0), VerticalAlignment = VerticalAlignment.Center };
            bt.Children.Add(new TextBlock { Text = "FRD Engine " + AppVersion + " — Vice Edition", FontSize = 16, FontWeight = FontWeights.Bold, Foreground = TextPrimary, FlowDirection = FlowDirection.LeftToRight, HorizontalAlignment = HorizontalAlignment.Left });
            bt.Children.Add(new TextBlock { Text = "Copyright © 2026 Forde_Reter (vdovvt32-hub)", FontSize = 12, Foreground = VicePink, FlowDirection = FlowDirection.LeftToRight, HorizontalAlignment = HorizontalAlignment.Left });
            Grid.SetColumn(bt, 1);
            brandHead.Children.Add(bt);
            s1.Children.Add(brandHead);

            s1.Children.Add(CreateParagraph(
                T("مركز تحكم وتشغيل ثنائي اللغة (عربي / إنجليزي) مصمم لأعلى سلاسة واستقرار مع بروفايلات أداء، تبديل DLDSR تلقائي، إدارة المكتبات والإضافات، وتحديثات موقّعة رقمياً.",
                  "Bilingual (Arabic / English) Windows x64 control center engineered for high-framerate stability, automatic DLDSR switching, SHA-256 runtime management, and RSA-3072 signed updates.")));
            s1.Children.Add(CreateParagraph(
                T("جميع الحقوق لتعديلات وإضافات FRD محفوظة لـ Forde_Reter.",
                  "All rights to original FRD Engine contributions reserved by Forde_Reter.")));

            StackPanel linksRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 6, 0, 0) };
            Button bSite = CreateButton(T("الموقع الرسمي", "Official Website"), "FrdSecondaryButton", "\uE774");
            bSite.Click += delegate { try { Process.Start(OfficialSiteUrl); } catch { } };
            Button bRepo = CreateButton("GitHub", "FrdSecondaryButton", "\uE943");
            bRepo.Margin = new Thickness(10, 0, 0, 0);
            bRepo.Click += delegate { try { Process.Start(OfficialRepoUrl); } catch { } };
            linksRow.Children.Add(bSite);
            linksRow.Children.Add(bRepo);
            s1.Children.Add(linksRow);
            c1.Child = s1;
            sp.Children.Add(c1);

            Border c2 = CreateCard();
            StackPanel s2 = new StackPanel();
            s2.Children.Add(CreateSectionTitle("\uE8A5", T("التراخيص والمصادر المفتوحة", "Open-Source Licenses"), null));
            s2.Children.Add(CreateParagraph(
                T("نواة التوافق Engine\\FRD-Core.exe مبنية على برمجيات حرة مفتوحة المصدر (مشتقة من مشروع larp) ومرخّصة بموجب GPL-3.0-or-later.",
                  "The compatibility core Engine\\FRD-Core.exe is built on open-source software (derived from larp) and licensed under GPL-3.0-or-later.")));
            s2.Children.Add(CreateParagraph(
                T("مكتبات Direct3D 12 Agility SDK و NVIDIA DLSS و Streamline مملوكة لشركاتها ويتم التحقق منها محلياً ببصمة SHA-256.",
                  "Direct3D 12 Agility SDK, NVIDIA DLSS, and Streamline belong to their respective owners and are verified locally via SHA-256.")));
            Button bLic = CreateButton(T("عرض نص ترخيص GPL-3.0", "View GPL-3.0 License"), "FrdSecondaryButton", "\uE8A5");
            bLic.HorizontalAlignment = HorizontalAlignment.Left;
            bLic.Margin = new Thickness(0, 6, 0, 0);
            bLic.Click += delegate
            {
                string lic = Path.Combine(FrdPaths.EngineRoot, "LICENSE");
                if (File.Exists(lic)) Process.Start("notepad.exe", "\"" + lic + "\"");
            };
            s2.Children.Add(bLic);
            c2.Child = s2;
            sp.Children.Add(c2);

            sv.Content = sp;
            return sv;
        }

        // =====================================================================
        //  UPDATES
        // =====================================================================

        private void ApplyUpdateVisualState()
        {
            if (_lastUpdateAvail == null)
            {
                SetUpdatePill(null, T("فحص التحديثات", "Update Check"));
                return;
            }
            if (_lastUpdateAvail.Value && _pendingUpdate != null)
            {
                SetUpdatePill(true, T("تحديث v" + _pendingUpdate.version, "Update v" + _pendingUpdate.version));
                if (_btnInstallUpdate != null) _btnInstallUpdate.IsEnabled = true;
                if (_lblUpdateStatus != null)
                {
                    _lblUpdateStatus.Foreground = OkGreen;
                    _lblUpdateStatus.Text = T(
                        "يتوفر تحديث رسمي موثق بتوقيع RSA-3072: الإصدار " + _pendingUpdate.version + " (الحالي " + AppVersion + ").",
                        "Verified RSA-3072 signed update available: v" + _pendingUpdate.version + " (current v" + AppVersion + ").");
                }
                if (_lblUpdateNotes != null && !string.IsNullOrWhiteSpace(_pendingUpdate.notes))
                {
                    _lblUpdateNotes.Text = T("ملاحظات الإصدار: ", "Release notes: ") + _pendingUpdate.notes;
                    _lblUpdateNotes.Visibility = Visibility.Visible;
                }
            }
            else
            {
                SetUpdatePill(false, T("محدّث v" + AppVersion, "Up to date v" + AppVersion));
                if (_lblUpdateStatus != null)
                {
                    _lblUpdateStatus.Foreground = OkGreen;
                    _lblUpdateStatus.Text = T(
                        "أنت تستخدم أحدث إصدار رسمي (" + AppVersion + ") — التوقيع الرقمي سليم.",
                        "You are running the latest official release (v" + AppVersion + ") — signature verified.");
                }
            }
        }

        public void SetUpdatePill(bool? available, string label)
        {
            if (_updatePill == null) return;
            if (available == null)
            {
                _updatePill.Background = Tint(TextMuted, 0.10);
                _updatePill.BorderBrush = Tint(TextMuted, 0.28);
                _updatePillDot.Fill = TextMuted;
                _updatePillText.Foreground = TextMuted;
                _updatePillText.Text = string.IsNullOrEmpty(label) ? T("فحص التحديثات...", "Checking updates...") : label;
                return;
            }
            SolidColorBrush col = available.Value ? VicePink : OkGreen;
            _updatePill.Background = Tint(col, available.Value ? 0.18 : 0.12);
            _updatePill.BorderBrush = Tint(col, available.Value ? 0.65 : 0.45);
            _updatePillDot.Fill = col;
            _updatePillText.Foreground = available.Value ? B("#FBCFE8") : B("#86EFAC");
            _updatePillText.Text = label;
        }

        public void CheckUpdatesSilently()
        {
            SetUpdatePill(null, T("فحص التحديثات...", "Checking updates..."));
            ThreadPool.QueueUserWorkItem(delegate
            {
                UpdateCheckResult r = FrdUpdater.CheckForUpdates(null, AppVersion);
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    if (!r.Ok)
                    {
                        SetUpdatePill(null, r.SignatureValid ? T("السيرفر غير متصل", "Offline") : T("توقيع مرفوض", "Bad Signature"));
                        if (_lblUpdateStatus != null)
                        {
                            _lblUpdateStatus.Foreground = r.SignatureValid ? WarnAmber : DangerRed;
                            _lblUpdateStatus.Text = IsAr ? r.Error : (r.ErrorEn ?? r.Error);
                        }
                        return;
                    }
                    _lastUpdateAvail = r.UpdateAvailable;
                    _pendingUpdate = r.UpdateAvailable ? r.Manifest : null;
                    ApplyUpdateVisualState();
                    if (r.UpdateAvailable)
                        SetStatus(T("يتوفر تحديث جديد موثق: v" + r.Manifest.version, "Verified update available: v" + r.Manifest.version));
                }));
            });
        }

        private void OnCheckUpdatesClicked(object sender, RoutedEventArgs e)
        {
            _pendingUpdate = null;
            _lastUpdateAvail = null;
            if (_btnInstallUpdate != null) _btnInstallUpdate.IsEnabled = false;
            if (_lblUpdateNotes != null) _lblUpdateNotes.Visibility = Visibility.Collapsed;
            _lblUpdateStatus.Foreground = TextMuted;
            _lblUpdateStatus.Text = T("جاري الاتصال بالسيرفر الرسمي والتحقق من التوقيع الرقمي...", "Contacting official update server and verifying RSA-3072 signature...");
            SetUpdatePill(null, T("فحص التحديثات...", "Checking updates..."));
            SetStatus(T("جاري التحقق من التحديثات...", "Checking for updates..."));

            ThreadPool.QueueUserWorkItem(delegate
            {
                UpdateCheckResult r = FrdUpdater.CheckForUpdates(null, AppVersion);
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    if (!r.Ok)
                    {
                        _lblUpdateStatus.Foreground = r.SignatureValid ? WarnAmber : DangerRed;
                        _lblUpdateStatus.Text = IsAr ? r.Error : (r.ErrorEn ?? r.Error);
                        SetUpdatePill(null, r.SignatureValid ? T("تعذّر الاتصال", "Connection failed") : T("توقيع مرفوض", "Bad Signature"));
                        SetStatus(T("تعذّر إكمال فحص التحديثات.", "Update check failed."));
                        return;
                    }
                    _lastUpdateAvail = r.UpdateAvailable;
                    _pendingUpdate = r.UpdateAvailable ? r.Manifest : null;
                    ApplyUpdateVisualState();
                    SetStatus(r.UpdateAvailable
                        ? T("يتوفر تحديث جديد موثق: v" + r.Manifest.version, "Verified update available: v" + r.Manifest.version)
                        : T("التطبيق محدّث لأحدث إصدار.", "FRD Engine is up to date."));
                }));
            });
        }

        private void OnInstallUpdateClicked(object sender, RoutedEventArgs e)
        {
            if (_pendingUpdate == null) return;
            UpdateManifest target = _pendingUpdate;
            _btnInstallUpdate.IsEnabled = false;
            _lblUpdateStatus.Foreground = TextMuted;
            _lblUpdateStatus.Text = T("جاري تنزيل التحديث الموثق والتحقق من بصمة SHA-256...", "Downloading signed update and verifying SHA-256 checksum...");

            ThreadPool.QueueUserWorkItem(delegate
            {
                bool restart = false;
                string err = null;
                try { FrdUpdater.DownloadAndStageUpdate(target, AppendLog, out restart); }
                catch (Exception ex) { err = ex.Message; AppendLog("[Update Error] " + ex.Message); }

                Dispatcher.BeginInvoke(new Action(delegate
                {
                    if (err != null)
                    {
                        _lblUpdateStatus.Foreground = DangerRed;
                        _lblUpdateStatus.Text = T("فشل التحديث (تم الحفاظ على النسخة الحالية): ", "Update failed (current version preserved): ") + err;
                        _btnInstallUpdate.IsEnabled = true;
                        SetStatus(T("فشل تثبيت التحديث.", "Update installation failed."));
                        return;
                    }
                    _lblUpdateStatus.Foreground = OkGreen;
                    _lblUpdateStatus.Text = restart
                        ? T("تم توثيق التحديث بنجاح! جاري إعادة تشغيل FRD...", "Update verified! Restarting FRD Engine...")
                        : T("تم تثبيت التحديث بنجاح.", "Update installed successfully.");
                    if (restart) Close();
                }));
            });
        }

        // =====================================================================
        //  DATA & BINDINGS PRESETS
        // =====================================================================

        private void LoadBindingsPresetToControls()
        {
            if (_cmbMouseSens == null) return;
            string sens = "0.135";
            bool menuMouse = true;
            bool kbDrive = true;
            if (File.Exists(FrdPaths.BindingsIni))
            {
                try
                {
                    string[] lines = File.ReadAllLines(FrdPaths.BindingsIni, Encoding.UTF8);
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string line = lines[i].Trim();
                        int eq = line.IndexOf('=');
                        if (eq <= 0) continue;
                        string k = line.Substring(0, eq).Trim();
                        string v = line.Substring(eq + 1).Trim();
                        if (k.Equals("Sensitivity", StringComparison.OrdinalIgnoreCase)) sens = v;
                        else if (k.Equals("MenuMouse", StringComparison.OrdinalIgnoreCase)) menuMouse = (v != "0");
                        else if (k.Equals("KeyboardDriving", StringComparison.OrdinalIgnoreCase)) kbDrive = (v != "0");
                    }
                }
                catch { }
            }
            SelectCombo(_cmbMouseSens, sens);
            if (_chkMenuMouse != null) _chkMenuMouse.IsChecked = menuMouse;
            if (_chkKeyboardDriving != null) _chkKeyboardDriving.IsChecked = kbDrive;
        }

        private void ApplyStructuredBindingsPreset(bool resetDefault)
        {
            if (resetDefault && File.Exists(FrdPaths.BindingsIni))
            {
                try { File.Delete(FrdPaths.BindingsIni); } catch { }
                FrdStorage.Load();
                return;
            }
            string sens = GetCombo(_cmbMouseSens, "0.135");
            string mm = (_chkMenuMouse != null && _chkMenuMouse.IsChecked == true) ? "1" : "0";
            string kd = (_chkKeyboardDriving != null && _chkKeyboardDriving.IsChecked == true) ? "1" : "0";

            if (!File.Exists(FrdPaths.BindingsIni)) FrdStorage.Load();
            try
            {
                string[] lines = File.ReadAllLines(FrdPaths.BindingsIni, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    int eq = lines[i].IndexOf('=');
                    if (eq <= 0) continue;
                    string k = lines[i].Substring(0, eq).Trim();
                    if (k.Equals("Sensitivity", StringComparison.OrdinalIgnoreCase)) lines[i] = "Sensitivity = " + sens;
                    else if (k.Equals("MenuMouse", StringComparison.OrdinalIgnoreCase)) lines[i] = "MenuMouse = " + mm;
                    else if (k.Equals("KeyboardDriving", StringComparison.OrdinalIgnoreCase)) lines[i] = "KeyboardDriving = " + kd;
                }
                File.WriteAllLines(FrdPaths.BindingsIni, lines, new UTF8Encoding(false));
            }
            catch { }
        }

        private void StartLiveSettingsWatcher()
        {
            try
            {
                FrdPaths.EnsureDirectories();
                _iniWatcher = new FileSystemWatcher(FrdPaths.TitleDataDir, "settings.ini");
                _iniWatcher.NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.Size;
                FileSystemEventHandler onChanged = delegate
                {
                    long elapsedTicks = DateTime.UtcNow.Ticks - Interlocked.Read(ref FrdStorage.LastSelfWriteUtcTicks);
                    if (elapsedTicks < TimeSpan.FromMilliseconds(950).Ticks) return;
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        if (_screenshotMode) return;
                        if (FrdStorage.SyncFromEngineIni(_cfg))
                        {
                            _loading = true;
                            try { LoadConfigToControls(); }
                            finally { _loading = false; }
                            RefreshDashboard();
                            SetStatus(T("تمت مزامنة الإعدادات تلقائياً من قائمة FRD الجانبية (F10).", "Synced live settings from in-game FRD Side Menu (F10)."));
                        }
                    }));
                };
                _iniWatcher.Changed += onChanged;
                _iniWatcher.Created += onChanged;
                _iniWatcher.Renamed += delegate { onChanged(null, null); };
                _iniWatcher.EnableRaisingEvents = true;
            }
            catch { }
        }

        private void OnAnyControlLiveChanged(object sender, EventArgs e)
        {
            if (_loading || _screenshotMode) return;
            try
            {
                SaveControlsToConfig();
                RefreshDashboard();
                bool live = (_activeProcess != null && !_activeProcess.HasExited);
                SetStatus(live
                    ? T("⚡ تم تطبيق الإعداد فوراً داخل اللعبة وحفظه.", "⚡ Setting applied live in-game & saved.")
                    : T("✓ تم تطبيق وحفظ الإعداد فورياً.", "✓ Setting applied & saved immediately."));
            }
            catch { }
        }

        private void LoadConfigToControls()
        {
            _txtGameDir.Text = _cfg.GameDir ?? "";
            ValidateGameDir();

            string mode = _cfg.PresetMode ?? "";
            string ap = _cfg.ActiveProfile ?? "";
            if (string.Equals(mode, "Silent", StringComparison.OrdinalIgnoreCase) || ap.IndexOf("Silent", StringComparison.OrdinalIgnoreCase) >= 0)
                _rbSilent.IsChecked = true;
            else if (string.Equals(mode, "Peak", StringComparison.OrdinalIgnoreCase) || ap.IndexOf("Peak", StringComparison.OrdinalIgnoreCase) >= 0 || ap.IndexOf("160", StringComparison.OrdinalIgnoreCase) >= 0)
                _rbPeak.IsChecked = true;
            else
                _rbSmooth.IsChecked = true;

            if (_cmbRenderer != null) SelectCombo(_cmbRenderer, string.IsNullOrWhiteSpace(_cfg.RendererMode) ? "compatibility" : _cfg.RendererMode);
            if (_cmbClarityTier != null) SelectCombo(_cmbClarityTier, string.IsNullOrWhiteSpace(_cfg.ClarityTier) ? "ultra-2k" : _cfg.ClarityTier);
            if (_chkFourKUiPlane != null) _chkFourKUiPlane.IsChecked = _cfg.FourKUiPlane;
            if (_chkArabicRtl != null) _chkArabicRtl.IsChecked = _cfg.ArabicRtlLayout;
            if (_chkNoLetterbox != null) _chkNoLetterbox.IsChecked = _cfg.NoLetterbox;
            if (_chkSharpNoDof != null) _chkSharpNoDof.IsChecked = _cfg.SharpFocusNoDof;
            SelectCombo(_cmbConsole, _cfg.ConsoleModel);
            SelectCombo(_cmbResolution, _cfg.Resolution);
            SelectCombo(_cmbDisplayMode, GetSetting("display_mode", "borderless"));
            SelectCombo(_cmbDlssPreset, _cfg.DlssPreset);
            _chkSmartCulling.IsChecked = _cfg.SmartCulling;
            if (_chkUnlockAddons != null) _chkUnlockAddons.IsChecked = _cfg.UnlockAddons;
            _chkAutoDldsr.IsChecked = _cfg.AutoDldsr;
            _chkSkipIntro.IsChecked = _cfg.SkipIntro;
            _chkAutoMin.IsChecked = _cfg.AutoMinimize;
            _chkDisableAllMods.IsChecked = _cfg.DisableMods;
            _chkPerfOverlay.IsChecked = _cfg.PerfOverlay;
            _chkFramePacing.IsChecked = _cfg.FramePacing;
            _chkRainFix.IsChecked = _cfg.RainFix;
            if (_chkAsyncCompute != null) _chkAsyncCompute.IsChecked = _cfg.AsyncCompute;
            if (_chkVsync != null) _chkVsync.IsChecked = _cfg.Vsync;

            SelectCombo(_cmbSubrender, _cfg.SubrenderWorkers.ToString());
            SelectCombo(_cmbInflateMb, _cfg.InflateCacheMb.ToString());
            SelectCombo(_cmbDsInput, _cfg.DsInput);
            SelectCombo(_cmbDsTriggers, _cfg.DsTriggerStrength);
            _chkDsHaptics.IsChecked = _cfg.DsHaptics;
            LoadBindingsPresetToControls();

            SelectCombo(_cmbUpscaler, GetSetting("upscaler", "dlss"));
            SelectCombo(_cmbUpscalerMode, GetSetting("upscaler_mode", "quality"));
            SelectCombo(_cmbSharpening, GetSetting("upscaler_sharpening", "0.2"));
            SelectCombo(_cmbSharpener, GetSetting("upscaler_sharpener", "rcas"));
            SelectCombo(_cmbFrameRate, GetSetting("frame_rate", "60"));
            SelectCombo(_cmbFrameGenerator, GetSetting("frame_generator", "dlss"));
            SelectCombo(_cmbFrameGen, GetSetting("frame_generation", "2x"));
            SelectCombo(_cmbReflex, GetSetting("reflex", "on"));
            _chkFrameWarp.IsChecked = GetSetting("frame_warp", "off") == "on";
            _chkRayRecon.IsChecked = GetSetting("ray_reconstruction", "off") == "on";
            if (_chkNeuralRender != null) _chkNeuralRender.IsChecked = GetSetting("neural_rendering", "off") == "on";
            SelectCombo(_cmbTextureDetail, GetSetting("texture_detail", "full"));
            if (_cmbTextureSharpness != null) SelectCombo(_cmbTextureSharpness, GetSetting("texture_sharpness", "sharp"));
            if (_cmbMipBias != null) SelectCombo(_cmbMipBias, GetSetting("manual_mip_bias", "-0.5"));
            if (_cmbTexLodDist != null) SelectCombo(_cmbTexLodDist, GetSetting("tex_lod_scale_global", "2"));
            SelectCombo(_cmbColorFilter, GetSetting("color_filter", "50%"));
            SelectCombo(_cmbBvh, GetSetting("bvh_quality", "medium"));
            SelectCombo(_cmbShadowQuality, GetSetting("local_shadow_quality", "medium"));
            SelectCombo(_cmbVolumetrics, GetSetting("volumetrics_quality", "medium"));
            SelectCombo(_cmbSmallCull, GetSetting("small_cull_threshold", "1"));
            SelectCombo(_cmbLodScale, GetSetting("lod_scale", "0.75"));
            SelectCombo(_cmbDrawScale, GetSetting("draw_scale", "90%"));
            SelectCombo(_cmbCrowd, GetSetting("crowd_density", "85%"));
            SelectCombo(_cmbTraffic, GetSetting("traffic_density", "85%"));
            if (_chkAniso16 != null) _chkAniso16.IsChecked = GetSetting("anisotropic_filtering", "on") != "off";
            if (_chkFullReflections != null) _chkFullReflections.IsChecked = GetSetting("full_reflections", "off") == "on";
            _chkMotionBlur.IsChecked = GetSetting("motion_blur", "off") == "on";
            _chkHeatHaze.IsChecked = GetSetting("heat_haze", "off") == "on";
        }

        private string GetSetting(string key, string fallback)
        {
            string v;
            if (_cfg.Settings != null && _cfg.Settings.TryGetValue(key, out v) && !string.IsNullOrEmpty(v)) return v;
            return fallback;
        }

        private void OnAutoTuneDeviceClicked(object sender, RoutedEventArgs e)
        {
            _device = FrdHardware.ProbeSystem();
            if (_txtGameDir != null) _cfg.GameDir = (_txtGameDir.Text ?? "").Trim();
            FrdHardware.ApplySmartPreset(_cfg, _device, "Smooth");
            FrdStorage.Save(_cfg);
            RebuildAllUi(_selectedTabIndex);
            SetStatus(T(
                "تم التعرّف على جهازك (" + _device.GetTierLabel(true) + ") وتطبيق أفضل إعدادات السلاسة والدقة: " + _cfg.ActiveProfile,
                "Auto-tuned optimal smoothness & resolution for " + _device.GetTierLabel(false) + ": " + _cfg.ActiveProfile));
        }

        private void OnProfileChosen(string key)
        {
            if (_loading) return;
            _cfg.GameDir = (_txtGameDir.Text ?? "").Trim();
            _cfg.ApplyPreset(key);
            _loading = true;
            try { LoadConfigToControls(); }
            finally { _loading = false; }
            FrdStorage.Save(_cfg);
            RefreshDashboard();
            SetStatus(T("تم تفعيل البروفايل: ", "Activated profile: ") + _cfg.ActiveProfile);
        }

        public void SaveControlsToConfig()
        {
            _cfg.GameDir = (_txtGameDir.Text ?? "").Trim();
            if (_cmbRenderer != null) _cfg.RendererMode = GetCombo(_cmbRenderer, "compatibility");
            if (_cmbClarityTier != null) _cfg.ClarityTier = GetCombo(_cmbClarityTier, "ultra-2k");
            if (_chkFourKUiPlane != null) _cfg.FourKUiPlane = _chkFourKUiPlane.IsChecked == true;
            if (_chkArabicRtl != null)
            {
                _cfg.ArabicRtlLayout = _chkArabicRtl.IsChecked == true;
                FrdLocalization.SyncArabicFilesAndRtl(_cfg.ArabicRtlLayout);
            }
            if (_chkNoLetterbox != null)
            {
                _cfg.NoLetterbox = _chkNoLetterbox.IsChecked == true;
                _cfg.ShadowSmoothing = _cfg.NoLetterbox;
            }
            if (_chkSharpNoDof != null) _cfg.SharpFocusNoDof = _chkSharpNoDof.IsChecked == true;
            _cfg.ConsoleModel = GetCombo(_cmbConsole, "series-s");
            _cfg.Resolution = GetCombo(_cmbResolution, "1920x1080");
            string[] resParts = (_cfg.Resolution ?? "").Split('x');
            uint rw, rh;
            if (resParts.Length == 2 && uint.TryParse(resParts[0], out rw) && uint.TryParse(resParts[1], out rh) && rh > 0)
                _cfg.Ultrawide = ((double)rw / (double)rh) >= 2.05;
            _cfg.DlssPreset = GetCombo(_cmbDlssPreset, "K");
            _cfg.SmartCulling = _chkSmartCulling.IsChecked == true;
            if (_chkUnlockAddons != null) _cfg.UnlockAddons = _chkUnlockAddons.IsChecked == true;
            _cfg.AutoDldsr = _chkAutoDldsr.IsChecked == true;
            _cfg.SkipIntro = _chkSkipIntro.IsChecked == true;
            _cfg.AutoMinimize = _chkAutoMin.IsChecked == true;
            _cfg.DisableMods = _chkDisableAllMods.IsChecked == true;
            if (!FrdMods.IsEngineRunning())
                FrdMods.SyncGlobalModsState(_cfg.DisableMods);
            _cfg.PerfOverlay = _chkPerfOverlay.IsChecked == true;
            _cfg.FramePacing = _chkFramePacing.IsChecked == true;
            _cfg.RainFix = _chkRainFix.IsChecked == true;
            if (_chkAsyncCompute != null) _cfg.AsyncCompute = _chkAsyncCompute.IsChecked == true;
            if (_chkVsync != null)
            {
                _cfg.Vsync = _chkVsync.IsChecked == true;
                _cfg.AllowTearing = !_cfg.Vsync;
            }

            int n;
            if (int.TryParse(GetCombo(_cmbSubrender, "6"), out n)) _cfg.SubrenderWorkers = n;
            if (int.TryParse(GetCombo(_cmbInflateMb, "1024"), out n)) _cfg.InflateCacheMb = n;

            _cfg.DsInput = GetCombo(_cmbDsInput, "auto");
            _cfg.DsTriggerStrength = GetCombo(_cmbDsTriggers, "strong");
            _cfg.DsHaptics = _chkDsHaptics.IsChecked == true;
            ApplyStructuredBindingsPreset(false);

            _cfg.Settings["display_mode"] = GetCombo(_cmbDisplayMode, "borderless");
            _cfg.Settings["upscaler"] = GetCombo(_cmbUpscaler, "dlss");
            _cfg.Settings["upscaler_mode"] = GetCombo(_cmbUpscalerMode, "quality");
            _cfg.Settings["upscaler_sharpening"] = GetCombo(_cmbSharpening, "0.2");
            _cfg.Settings["upscaler_sharpener"] = GetCombo(_cmbSharpener, "rcas");
            _cfg.Settings["frame_rate"] = GetCombo(_cmbFrameRate, "60");
            _cfg.Settings["frame_pacing"] = _cfg.FramePacing ? "on" : "off";
            _cfg.Settings["frame_generator"] = GetCombo(_cmbFrameGenerator, "dlss");
            _cfg.Settings["frame_generation"] = GetCombo(_cmbFrameGen, "2x");
            _cfg.Settings["reflex"] = GetCombo(_cmbReflex, "on");
            _cfg.Settings["frame_warp"] = (_chkFrameWarp.IsChecked == true) ? "on" : "off";
            _cfg.Settings["ray_reconstruction"] = (_chkRayRecon.IsChecked == true) ? "on" : "off";
            if (_chkNeuralRender != null) _cfg.Settings["neural_rendering"] = (_chkNeuralRender.IsChecked == true) ? "on" : "off";
            if (_cmbTextureDetail != null) _cfg.Settings["texture_detail"] = GetCombo(_cmbTextureDetail, "full");
            if (_cmbTextureSharpness != null) _cfg.Settings["texture_sharpness"] = GetCombo(_cmbTextureSharpness, "sharp");
            if (_cmbMipBias != null) _cfg.Settings["manual_mip_bias"] = GetCombo(_cmbMipBias, "-0.5");
            if (_cmbTexLodDist != null)
            {
                string tld = GetCombo(_cmbTexLodDist, "2");
                _cfg.Settings["tex_lod_scale_global"] = tld;
                _cfg.Settings["tex_lod_scale_buildings"] = tld;
                _cfg.Settings["tex_lod_scale_hd"] = tld;
            }
            _cfg.Settings["depth_of_field"] = _cfg.SharpFocusNoDof ? "off" : "on";
            _cfg.Settings["vignette"] = _cfg.SharpFocusNoDof ? "off" : "on";
            _cfg.Settings["aim_vignette"] = _cfg.SharpFocusNoDof ? "off" : "on";
            if (_cmbColorFilter != null) _cfg.Settings["color_filter"] = GetCombo(_cmbColorFilter, "50%");
            _cfg.Settings["bvh_quality"] = GetCombo(_cmbBvh, "medium");
            string sh = GetCombo(_cmbShadowQuality, "medium");
            _cfg.Settings["local_shadow_quality"] = sh;
            _cfg.Settings["directional_shadow_quality"] = sh;
            _cfg.Settings["volumetrics_quality"] = GetCombo(_cmbVolumetrics, "medium");
            _cfg.Settings["small_cull_threshold"] = GetCombo(_cmbSmallCull, "1");
            string lod = GetCombo(_cmbLodScale, "0.75");
            _cfg.Settings["lod_scale"] = lod;
            _cfg.Settings["grass_lod"] = lod;
            _cfg.Settings["draw_scale"] = GetCombo(_cmbDrawScale, "90%");
            _cfg.Settings["crowd_density"] = GetCombo(_cmbCrowd, "85%");
            _cfg.Settings["traffic_density"] = GetCombo(_cmbTraffic, "85%");
            if (_chkAniso16 != null) _cfg.Settings["anisotropic_filtering"] = (_chkAniso16.IsChecked == true) ? "on" : "off";
            if (_chkFullReflections != null) _cfg.Settings["full_reflections"] = (_chkFullReflections.IsChecked == true) ? "on" : "off";
            _cfg.Settings["motion_blur"] = (_chkMotionBlur.IsChecked == true) ? "on" : "off";
            _cfg.Settings["heat_haze"] = (_chkHeatHaze.IsChecked == true) ? "on" : "off";
            _cfg.Settings["rain_fix"] = _cfg.RainFix ? "on" : "off";
            _cfg.Settings["async_compute_enabled"] = _cfg.AsyncCompute ? "on" : "off";

            FrdStorage.Save(_cfg);
        }

        public void PrepareCleanScreenshotState()
        {
            _screenshotMode = true;
            if (_txtGameDir != null)
            {
                _txtGameDir.Text = "";
                ValidateGameDir();
                RefreshDashboard();
            }
        }

        private void RefreshDashboard()
        {
            if (_tileCpuValue == null) return;
            _device = FrdHardware.ProbeSystem();
            string cpu = ShortCpu(_device.CpuName);
            _tileCpuValue.Text = Regex.Replace(cpu, @"^(AMD|Intel\(R\) Core\(TM\)|Intel)\s+", "", RegexOptions.IgnoreCase);
            _tileCpuValue.FlowDirection = FlowDirection.LeftToRight;
            _tileCpuValue.TextAlignment = IsAr ? TextAlignment.Right : TextAlignment.Left;
            _tileCpuSub.Text = IsAr
                ? (_device.CpuThreads + " خيط" + (_device.IsX3D ? " • X3D" : ""))
                : (_device.CpuThreads + " Threads" + (_device.IsX3D ? " • 3D V-Cache" : ""));

            string gpuName = SplitFirst(_device.GpuSummary);
            _tileGpuValue.Text = Regex.Replace(gpuName, @"^(NVIDIA\s+GeForce|NVIDIA|AMD Radeon\(TM\)|AMD|Intel\(R\))\s+", "", RegexOptions.IgnoreCase);
            _tileGpuValue.FlowDirection = FlowDirection.LeftToRight;
            _tileGpuValue.TextAlignment = IsAr ? TextAlignment.Right : TextAlignment.Left;
            _tileGpuSub.Text = IsAr
                ? ("ذاكرة " + _device.VramGb + "GB" + (_device.GpuDriver.Length > 0 ? (" • " + _device.GpuDriver) : ""))
                : (_device.VramGb + " GB VRAM" + (_device.GpuDriver.Length > 0 ? (" • Drv " + _device.GpuDriver) : ""));

            string tierShortAr = _device.TierKey == "Ultra" ? "فئة فائقة"
                : (_device.TierKey == "High" ? "فئة عالية" : (_device.TierKey == "Mid" ? "فئة متوسطة" : "فئة اقتصادية"));
            _tileDispValue.FlowDirection = FlowDirection.LeftToRight;
            _tileDispValue.TextAlignment = IsAr ? TextAlignment.Right : TextAlignment.Left;
            _tileDispValue.Text = _device.DisplayWidth + " × " + _device.DisplayHeight;
            _tileDispSub.Text = _device.HasDldsr1440
                ? T(_device.RefreshHz + "Hz • 1440p DLDSR", _device.RefreshHz + "Hz • 1440p DLDSR")
                : T("تردد " + _device.RefreshHz + "Hz • " + tierShortAr, _device.RefreshHz + "Hz • " + _device.GetTierLabel(false));

            string profileName = _rbSilent.IsChecked == true
                ? T("هادئ وبارد", "Silent & Cool")
                : (_rbPeak.IsChecked == true ? T("أقصى سلاسة", "Max Fluidity") : T("متوازن", "Balanced"));
            string upUpper = GetSetting("upscaler", "dlss").ToUpperInvariant();
            string fgVal = GetSetting("frame_generation", "2x");
            string fgUpper = GetSetting("frame_generator", "dlss").ToUpperInvariant();
            string formulaChip = (fgVal == "off")
                ? T(GetSetting("frame_rate", "60") + " إطار صافي • " + upUpper, GetSetting("frame_rate", "60") + " Native • " + upUpper)
                : T(GetSetting("frame_rate", "60") + " أساسي × " + fgUpper + " " + fgVal, GetSetting("frame_rate", "60") + " Base × " + fgUpper + " " + fgVal);

            _heroProfileChip.Text = T(
                "البروفايل: " + profileName + "  •  " + formulaChip,
                "Profile: " + profileName + "  •  " + formulaChip);

            bool gameOk = IsGameDirValid();
            if (_activeProcess != null && !_activeProcess.HasExited)
            {
                _heroTitle.Text = T("اللعبة قيد التشغيل", "Game Session Active");
                _heroSub.Text = T("اضغط F10 داخل اللعبة لفتح قائمة FRD الجانبية، أو تابع سجل المحرك المباشر.", "Press F10 in-game for the FRD Side Menu, or monitor live telemetry in Engine Log.");
            }
            else if (gameOk)
            {
                _heroTitle.Text = T("جاهز للانطلاق", "Ready to Launch");
                _heroSub.Text = T(
                    "الدقة " + GetCombo(_cmbResolution, _cfg.Resolution) + " • " + GetCombo(_cmbConsole, _cfg.ConsoleModel) + " • " + upUpper + " " + GetSetting("upscaler_mode", "quality"),
                    "Output " + GetCombo(_cmbResolution, _cfg.Resolution) + " • " + GetCombo(_cmbConsole, _cfg.ConsoleModel) + " • " + upUpper + " " + GetSetting("upscaler_mode", "quality"));
            }
            else
            {
                _heroTitle.Text = T("خطوة واحدة وتبدأ", "One Step to Launch");
                _heroSub.Text = T("تم ضبط أفضل إعدادات لجهازك تلقائياً — اضغط «استعراض» لاختيار مجلد اللعبة ثم ابدأ اللعب.", "Optimal settings auto-tuned for your PC — click 'Browse' below to select your game folder.");
            }
        }

        // =====================================================================
        //  GAME / ENGINE
        // =====================================================================

        private void BrowseGameFolder(object sender, RoutedEventArgs e)
        {
            System.Windows.Forms.OpenFileDialog dlg = new System.Windows.Forms.OpenFileDialog();
            dlg.Title = T("اختر ملف اللعبة game_scarlett_master.exe", "Select game_scarlett_master.exe");
            dlg.Filter = "game_scarlett_master.exe|game_scarlett_master.exe|Executables (*.exe)|*.exe";
            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                _txtGameDir.Text = System.IO.Path.GetDirectoryName(dlg.FileName);
                SaveControlsToConfig();
                ValidateGameDir();
                RefreshDashboard();
            }
        }

        private bool IsGameDirValid()
        {
            string dir = (_txtGameDir.Text ?? "").Trim();
            return dir.Length > 0 && File.Exists(System.IO.Path.Combine(dir, "game_scarlett_master.exe"));
        }

        private bool ValidateGameDir()
        {
            if (_lblGameStatus == null) return false;
            string dir = (_txtGameDir.Text ?? "").Trim();
            if (dir.Length == 0)
            {
                SetGameStatus("\uE7BA", T("لم يتم اختيار مجلد اللعبة بعد.", "No game directory selected yet."), WarnAmber);
                return false;
            }
            if (IsGameDirValid())
            {
                bool auth;
                string buildMsg = FrdLocalization.VerifyTitleExeIntegrity(dir, IsAr, out auth);
                SetGameStatus("\uE73E", buildMsg.Length > 0 ? buildMsg : T("تم التحقق من وجود game_scarlett_master.exe", "Verified game_scarlett_master.exe"), auth ? OkGreen : WarnAmber);
                return true;
            }
            SetGameStatus("\uE711", T("الملف game_scarlett_master.exe غير موجود في هذا المجلد.", "game_scarlett_master.exe was not found in this folder."), DangerRed);
            return false;
        }

        private void SetGameStatus(string glyph, string text, Brush color)
        {
            _lblGameIcon.Text = glyph;
            _lblGameIcon.Foreground = color;
            _lblGameStatus.Text = text;
            _lblGameStatus.Foreground = color;
        }

        private void ConfigureEngineEnvironment(ProcessStartInfo psi, bool isPlay, bool trueKeysWindowMouse)
        {
            // Clear any stale inherited LARP_* variables from parent environment first
            List<string> staleKeys = new List<string>();
            foreach (System.Collections.DictionaryEntry de in psi.EnvironmentVariables)
            {
                string k = de.Key != null ? de.Key.ToString() : "";
                if (k.StartsWith("LARP_", StringComparison.OrdinalIgnoreCase))
                    staleKeys.Add(k);
            }
            foreach (string sk in staleKeys) psi.EnvironmentVariables.Remove(sk);

            psi.EnvironmentVariables["LARP_LOG"] = "info";
            psi.EnvironmentVariables["NO_COLOR"] = "1";
            psi.EnvironmentVariables["LARP_OVERLAY_THEME"] = "bg=#060913;bg-elevated=#090E1D;surface=#0D1426;surface-hover=#15203B;border=#1B2847;border-strong=#2E3F6E;fg=#F1F5F9;fg-muted=#94A3B8;fg-subtle=#64748B;accent=#FF2E93;ok=#2EE6C5;warn=#F59E0B;danger=#EF4444";
            psi.EnvironmentVariables["LARP_GAME_DIR"] = _cfg.GameDir;
            psi.EnvironmentVariables["LARP_DATA_DIR"] = FrdPaths.DataDir;
            psi.EnvironmentVariables["LARP_CACHE_DIR"] = FrdPaths.CacheDir;
            psi.EnvironmentVariables["LARP_SHADER_REPLACE"] = FrdPaths.ShaderReplaceDir;
            psi.EnvironmentVariables["LARP_DLSS_PATH"] = System.IO.Path.Combine(FrdPaths.EngineRoot, "dlss");
            psi.EnvironmentVariables["LARP_FSR_PATH"] = System.IO.Path.Combine(FrdPaths.EngineRoot, "fsr");
            psi.EnvironmentVariables["LARP_XESS_PATH"] = System.IO.Path.Combine(FrdPaths.EngineRoot, "xess");
            string slDir = System.IO.Path.Combine(FrdPaths.EngineRoot, "streamline");
            if (File.Exists(System.IO.Path.Combine(slDir, "sl.interposer.dll")))
                psi.EnvironmentVariables["LARP_STREAMLINE_DIR"] = slDir;

            if (isPlay)
            {
                psi.EnvironmentVariables["LARP_MNK_BINDINGS"] = FrdPaths.BindingsIni;
                if (trueKeysWindowMouse)
                    psi.EnvironmentVariables["LARP_MOUSE_RAW_THREAD"] = "0";
            }

            // Pass exact requested resolution directly (never clamp 1440p/4K supersampling!)
            if (!string.IsNullOrWhiteSpace(_cfg.Resolution) && !string.Equals(_cfg.Resolution, "default", StringComparison.OrdinalIgnoreCase))
                psi.EnvironmentVariables["LARP_RESOLUTION"] = _cfg.Resolution.Trim();

            psi.EnvironmentVariables["LARP_RT"] = "hardware";
            psi.EnvironmentVariables["LARP_ULTRAWIDE"] = _cfg.Ultrawide ? "1" : "0";

            bool isNv = (_device ?? FrdHardware.ProbeSystem()).IsNvidia;
            if (isNv && !string.IsNullOrEmpty(_cfg.DlssPreset) && _cfg.DlssPreset != "default")
            {
                psi.EnvironmentVariables["LARP_DLSS_PRESET"] = _cfg.DlssPreset;
            }

            // XeSS Frame Generation multiplier support
            if (isPlay && string.Equals(GetSetting("frame_generator", ""), "xess", StringComparison.OrdinalIgnoreCase))
            {
                string fgm = GetSetting("frame_generation", "off");
                if (fgm == "2x") psi.EnvironmentVariables["LARP_XESS_FG"] = "2";
                else if (fgm == "3x") psi.EnvironmentVariables["LARP_XESS_FG"] = "3";
                else if (fgm == "4x") psi.EnvironmentVariables["LARP_XESS_FG"] = "4";
            }

            if (_cfg.UnlockAddons)
                psi.EnvironmentVariables["LARP_OWNED"] = "9PN4LLBR8RCH,9PLVSSH8849X";
            if (_cfg.ResizableBar)
                psi.EnvironmentVariables["LARP_REBAR"] = "1";
            if (_cfg.WeatherFix)
                psi.EnvironmentVariables["LARP_WEATHER_FIX"] = "1";
            if (_cfg.FourKUiPlane)
                psi.EnvironmentVariables["LARP_4K_UI_PLANE"] = "1";
            if (_cfg.NoLetterbox)
                psi.EnvironmentVariables["LARP_NO_LETTERBOX"] = "1";
            if (_cfg.ShadowSmoothing)
                psi.EnvironmentVariables["LARP_SHADOW_SMOOTHING"] = "1";
            if (GetSetting("anisotropic_filtering", "on") != "off")
                psi.EnvironmentVariables["LARP_ANISO_16"] = "1";
            string mipBiasVal = GetSetting("manual_mip_bias", "-0.5");
            if (mipBiasVal != "0" && mipBiasVal != "default")
                psi.EnvironmentVariables["LARP_MIP_BIAS"] = mipBiasVal;
            // Smart 12GB VRAM guard that keeps 100% full Ultra textures sharp while capping idle background mips
            if ((_device ?? FrdHardware.ProbeSystem()).VramGb <= 12 && string.Equals(GetSetting("texture_detail", "full"), "full", StringComparison.OrdinalIgnoreCase))
                psi.EnvironmentVariables["LARP_KEPT_MIPS_MB"] = "512";
            psi.EnvironmentVariables["LARP_AUDIO_MMCSS"] = "1";
            psi.EnvironmentVariables["LARP_DS_LIGHTBAR"] = "dynamic";

            if (_cfg.SubrenderWorkers >= 5 && _cfg.SubrenderWorkers <= 8)
                psi.EnvironmentVariables["LARP_SUBRENDER_WORKERS"] = _cfg.SubrenderWorkers.ToString();

            psi.EnvironmentVariables["LARP_PERF_OVERLAY"] = _cfg.PerfOverlay ? "1" : "0";
            psi.EnvironmentVariables["LARP_FRAME_WARP_WITH_FG"] = "0";
            // Anti-0x887A0006 GPU Hang Shield: prevent unbuilt-BVH ray hangs, 37-flight relay-fence floods, and rrraw faults
            psi.EnvironmentVariables["LARP_DROP_UNBUILT_RT"] = "1";
            psi.EnvironmentVariables["LARP_SEND_AS_PREPARED"] = "0";
            if (!string.Equals(GetSetting("ray_reconstruction", "off"), "on", StringComparison.OrdinalIgnoreCase))
            {
                psi.EnvironmentVariables["LARP_RR"] = "0";
                psi.EnvironmentVariables["LARP_RR_RAW"] = "0";
            }
            if (_cfg.Vsync) psi.EnvironmentVariables["LARP_VSYNC"] = "1";
            if (!_cfg.AllowTearing) psi.EnvironmentVariables["LARP_NO_TEARING"] = "1";
            string activeFg = GetSetting("frame_generation", "off");
            bool isMfg = string.Equals(activeFg, "3x", StringComparison.OrdinalIgnoreCase) || string.Equals(activeFg, "4x", StringComparison.OrdinalIgnoreCase);
            if (!_cfg.AsyncCompute || isMfg)
            {
                psi.EnvironmentVariables["LARP_ASYNC_COMPUTE"] = "0";
                psi.EnvironmentVariables["LARP_ONE_QUEUE"] = "1";
            }

            if (_cfg.DisableMods)
                psi.EnvironmentVariables["LARP_NO_MODS"] = "1";
            else
                psi.EnvironmentVariables["LARP_MODS_DIR"] = FrdPaths.ModsDir;

            if (isPlay)
            {
                if (_cfg.DsInput == "native")
                {
                    psi.EnvironmentVariables["LARP_DUALSENSE"] = "native";
                    psi.EnvironmentVariables["LARP_DS_SDL"] = "0";
                }
                else if (_cfg.DsInput == "sdl")
                {
                    psi.EnvironmentVariables["LARP_DUALSENSE"] = "auto";
                    psi.EnvironmentVariables["LARP_DS_SDL"] = "1";
                }
                if (_cfg.DsTriggerStrength == "off")
                    psi.EnvironmentVariables["LARP_DS_TRIGGERS"] = "0";
                psi.EnvironmentVariables["LARP_DS_TRIGGER_STRENGTH"] = _cfg.DsTriggerStrength;
                if (!_cfg.DsHaptics)
                    psi.EnvironmentVariables["LARP_DS_HAPTICS"] = "0";
            }
        }

        private void SafeStopEngineAsync()
        {
            Process proc = _activeProcess;
            if (proc == null || _stoppingSafely) return;
            _stoppingSafely = true;
            if (_btnPlay != null) _btnPlay.IsEnabled = false;
            SetButtonContent(_btnPlay, "\uE74E", T("جاري حفظ التقدم والإغلاق...", "SAVING & CLOSING..."));
            SetStatus(T("جاري حفظ تقدم اللعبة وإغلاق المحرك بأمان...", "Flushing savegames & closing game safely..."));
            AppendLog("[FRD] Sending graceful WM_CLOSE to save progress & shader pipelines...");

            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    if (!proc.HasExited)
                    {
                        int pid = 0;
                        try { pid = proc.Id; } catch { }
                        try { proc.CloseMainWindow(); } catch { }
                        if (pid > 0) FrdNative.CloseProcessWindowsGracefully(pid);

                        // Wait up to 4.5 seconds for clean xgamesave + pipeline flush
                        if (!proc.WaitForExit(4500))
                        {
                            if (pid > 0) FrdNative.CloseProcessWindowsGracefully(pid);
                            if (!proc.WaitForExit(1500))
                            {
                                try { proc.Kill(); proc.WaitForExit(1500); } catch { }
                            }
                        }
                    }
                }
                catch { }
                finally
                {
                    try { FrdSaves.CreateRollingAutoBackup(); } catch { }
                    Dispatcher.BeginInvoke(new Action(delegate
                    {
                        _stoppingSafely = false;
                        if (_btnPlay != null) _btnPlay.IsEnabled = true;
                    }));
                }
            });
        }

        private void OnPlayClicked(object sender, RoutedEventArgs e)
        {
            if (_activeProcess != null && !_activeProcess.HasExited)
            {
                SafeStopEngineAsync();
                return;
            }
            SaveControlsToConfig();
            if (!ValidateGameDir())
            {
                MessageBox.Show(this,
                    T("اختر مجلد اللعبة الذي يحتوي على game_scarlett_master.exe أولاً.", "Please select your game directory containing game_scarlett_master.exe first."),
                    "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!File.Exists(FrdPaths.CoreExe))
            {
                MessageBox.Show(this,
                    T("لم يتم العثور على Engine\\FRD-Core.exe.", "Engine\\FRD-Core.exe is missing."),
                    "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (_device == null) _device = FrdHardware.ProbeSystem();
            if (!FrdRuntimes.RequiredRuntimesReady(_cfg, _device.IsNvidia))
            {
                if (MessageBox.Show(this,
                    T("بعض مكتبات التشغيل الأساسية ناقصة. هل تريد تحميلها وتوثيقها تلقائياً الآن؟", "Required runtime libraries are missing. Download and verify them automatically now?"),
                    "FRD Engine", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    SelectTab(5);
                    OnRepairRuntimesClicked(null, null);
                }
                return;
            }

            bool trueKeysCompat;
            if (!FrdLaunchGuard.PreLaunchHeal(_cfg, _device, AppendLog, out trueKeysCompat))
            {
                MessageBox.Show(this,
                    T("مجلد المظللات Engine\\shader-replace غير موجود.", "Engine\\shader-replace directory is missing."),
                    "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            FrdNative.PinHighPerfGpu();
            _displaySwitched = false;
            if (_cfg.AutoDldsr && _cfg.Resolution == "2560x1440")
            {
                _originalDisplay = FrdNative.GetCurrentDisplay();
                if (_originalDisplay.dmPelsWidth != 2560 || _originalDisplay.dmPelsHeight != 1440)
                {
                    FrdNative.DEVMODEW target;
                    uint prefHz = _originalDisplay.dmDisplayFrequency >= 50 ? _originalDisplay.dmDisplayFrequency : 60u;
                    if (FrdNative.FindDisplayMode(2560, 1440, prefHz, out target) && FrdNative.ApplyDisplayMode(target))
                    {
                        _displaySwitched = true;
                        AppendLog(string.Format("[FRD] Switched display to DLDSR 2560x1440 @ {0}Hz.", target.dmDisplayFrequency));
                    }
                }
            }

            string gameExe = System.IO.Path.Combine(_cfg.GameDir, "game_scarlett_master.exe");
            bool useNative = string.Equals(_cfg.RendererMode, "native", StringComparison.OrdinalIgnoreCase)
                && File.Exists(System.IO.Path.Combine(FrdPaths.NativeDir, "vodka-native.exe"));
            StringBuilder args = new StringBuilder();
            if (useNative)
            {
                string natRes = string.IsNullOrWhiteSpace(_cfg.Resolution) ? "auto" : _cfg.Resolution.Trim();
                args.Append("--native play \"").Append(_cfg.GameDir).Append("\" --resolution ").Append(natRes);
            }
            else
            {
                args.Append("run \"").Append(gameExe).Append("\" --execute --console ").Append(_cfg.ConsoleModel);
                args.Append(" --");
                if (_cfg.SkipIntro) args.Append(" -skipToIIS");
            }
            StartEngineProcess(args.ToString(), true, trueKeysCompat);
            if (_cfg.AutoMinimize) WindowState = WindowState.Minimized;
        }

        private void OnPrepareShadersClicked(object sender, RoutedEventArgs e)
        {
            if (_activeProcess != null && !_activeProcess.HasExited) return;
            SaveControlsToConfig();
            if (!ValidateGameDir())
            {
                MessageBox.Show(this, T("اختر مجلد اللعبة أولاً.", "Select your game folder first."), "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            bool tk;
            FrdLaunchGuard.PreLaunchHeal(_cfg, _device ?? FrdHardware.ProbeSystem(), AppendLog, out tk);
            SelectTab(8);
            bool useNativePrep = string.Equals(_cfg.RendererMode, "native", StringComparison.OrdinalIgnoreCase)
                && File.Exists(System.IO.Path.Combine(FrdPaths.NativeDir, "vodka-native.exe"));
            string prepArgs = useNativePrep
                ? ("--native prepare \"" + _cfg.GameDir + "\" --fetch")
                : ("prepare-shaders \"" + _cfg.GameDir + "\" --pipelines");
            StartEngineProcess(prepArgs, false, false);
        }

        private void StartEngineProcess(string args, bool isPlay, bool trueKeysWindowMouse)
        {
            ProcessStartInfo psi = new ProcessStartInfo(FrdPaths.CoreExe, args);
            psi.WorkingDirectory = FrdPaths.EngineRoot;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.StandardOutputEncoding = Encoding.UTF8;
            psi.StandardErrorEncoding = Encoding.UTF8;
            ConfigureEngineEnvironment(psi, isPlay, trueKeysWindowMouse);

            AppendLog("[FRD] FRD-Core.exe " + args);
            _processStartUtc = DateTime.UtcNow;
            Process p = new Process();
            p.StartInfo = psi;
            p.EnableRaisingEvents = true;
            p.OutputDataReceived += delegate(object s, DataReceivedEventArgs ev) { if (!string.IsNullOrEmpty(ev.Data)) AppendLog(FrdReEngine.SanitizeLog(ev.Data)); };
            p.ErrorDataReceived += delegate(object s, DataReceivedEventArgs ev) { if (!string.IsNullOrEmpty(ev.Data)) AppendLog(FrdReEngine.SanitizeLog(ev.Data)); };
            p.Exited += delegate
            {
                TimeSpan runDuration = DateTime.UtcNow - _processStartUtc;
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    RestoreDisplayIfNeeded();
                    _stoppingSafely = false;
                    if (_btnPlay != null) _btnPlay.IsEnabled = true;
                    SetButtonContent(_btnPlay, "\uE768", T("تشغيل اللعبة", "PLAY GAME"));
                    _btnPlay.SetResourceReference(StyleProperty, "FrdVicePlayButton");
                    _btnPrepare.IsEnabled = true;
                    if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
                    int code = 0;
                    try { code = p.ExitCode; } catch { }
                    _activeProcess = null;
                    SetEngineState(false);

                    // Two-way sync any F10 changes & refresh newly saved progress slots
                    if (FrdStorage.SyncFromEngineIni(_cfg))
                    {
                        _loading = true;
                        try { LoadConfigToControls(); }
                        finally { _loading = false; }
                    }
                    RefreshSavesList();
                    RefreshDashboard();

                    if (isPlay && code != 0 && runDuration.TotalSeconds < 10.0)
                    {
                        string crashTail = FrdLaunchGuard.ReadCrashTail(6);
                        if (crashTail.Length > 0) AppendLog("[FRD Crash Log]\r\n" + crashTail);
                        SetStatus(T("تعذّر إقلاع الجلسة (رمز " + code + ") — راجع تبويب سجل المحرك للتفاصيل.", "Launch exited early (code " + code + ") — check Engine Log tab."));
                    }
                    else
                    {
                        SetStatus(T("تم إغلاق اللعبة وحفظ التقدم بأمان.", "Game closed safely & progress saved."));
                    }
                }));
            };
            p.Start();
            p.BeginOutputReadLine();
            p.BeginErrorReadLine();
            _activeProcess = p;

            if (isPlay)
            {
                SetButtonContent(_btnPlay, "\uE71A", T("إغلاق اللعبة بأمان", "SAFE CLOSE GAME"));
                _btnPlay.SetResourceReference(StyleProperty, "FrdDangerButton");
            }
            _btnPrepare.IsEnabled = false;
            SetEngineState(true);
            RefreshDashboard();
            SetStatus(isPlay
                ? T("اللعبة تعمل الآن — التقدم يُحفظ تلقائياً ويمكنك تعديل الإعدادات فورياً.", "Game running — progress auto-saves & live settings hot-reload is active.")
                : T("جاري تحضير المظللات...", "Pre-warming shader cache..."));
        }

        private void RestoreDisplayIfNeeded()
        {
            if (!_displaySwitched) return;
            FrdNative.ApplyDisplayMode(_originalDisplay);
            _displaySwitched = false;
            AppendLog(string.Format("[FRD] Restored desktop display {0}x{1} @ {2}Hz.", _originalDisplay.dmPelsWidth, _originalDisplay.dmPelsHeight, _originalDisplay.dmDisplayFrequency));
        }

        private void OnWindowClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try { if (_iniWatcher != null) { _iniWatcher.EnableRaisingEvents = false; _iniWatcher.Dispose(); } } catch { }
            if (_activeProcess != null && !_activeProcess.HasExited)
            {
                try
                {
                    int pid = _activeProcess.Id;
                    try { _activeProcess.CloseMainWindow(); } catch { }
                    FrdNative.CloseProcessWindowsGracefully(pid);
                    _activeProcess.WaitForExit(3500);
                }
                catch { }
            }
            RestoreDisplayIfNeeded();
            if (_screenshotMode) return;
            try
            {
                FrdStorage.SyncFromEngineIni(_cfg);
                FrdStorage.Save(_cfg);
            }
            catch { }
        }

        private void SetEngineState(bool running)
        {
            if (_engineDot != null) _engineDot.Fill = running ? OkGreen : TextDim;
            if (_engineText != null)
            {
                _engineText.Text = running ? T("المحرك يعمل", "Engine Running") : T("المحرك متوقف", "Engine Idle");
                _engineText.Foreground = running ? B("#86EFAC") : TextMuted;
            }
        }

        // =====================================================================
        //  SAVES / MODS / RUNTIMES / PC SETUP / RE
        // =====================================================================

        private void RefreshSavesList()
        {
            if (_savesListPanel == null) return;
            _savesListPanel.Children.Clear();
            List<SaveSlotInfo> slots = FrdSaves.ScanSlots();
            int storyCount = 0;
            for (int i = 0; i < slots.Count; i++) if (slots[i].IsStorySlot) storyCount++;

            if (_lblSavesSummary != null)
            {
                _lblSavesSummary.Foreground = slots.Count > 0 ? OkGreen : TextMuted;
                _lblSavesSummary.Text = slots.Count > 0
                    ? T("✔ الحفظ التلقائي مفعّل — تم العثور على " + storyCount + " تخزينة قصة (" + slots.Count + " حاوية حفظ نشطة).",
                        "✔ Auto-Save Active — found " + storyCount + " story save slot(s) (" + slots.Count + " active containers).")
                    : T("✔ مجلد الحفظ جاهز ومؤمّن — ابدأ اللعب لحفظ تقدمك تلقائياً أو استورد ملف حفظ خارجي.",
                        "✔ Save folder ready & writable — play to auto-save progress or import an external save file.");
            }

            if (slots.Count == 0)
            {
                _savesListPanel.Children.Add(CreateEmptyState("\uE74E",
                    T("لا توجد ملفات حفظ حالياً", "No Save Slots Yet"),
                    T("تقدمك يُحفظ هنا تلقائياً أثناء اللعب، أو اضغط «إضافة ملف حفظ» لاستيراد تخزينة جاهزة.",
                      "Gameplay progress saves here automatically, or click 'Import Save' to add an existing savegame.")));
                return;
            }

            foreach (SaveSlotInfo slot in slots)
            {
                Border row = CreateRow();
                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.Children.Add(CreateIconBadge(slot.IsStorySlot ? "\uE74E" : "\uE77B", slot.IsStorySlot ? VicePink : AccentCyan));

                StackPanel info = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 12, 0) };
                string title = slot.IsStorySlot
                    ? (T("تخزينة القصة ", "Story Slot ") + slot.SlotId + (string.IsNullOrWhiteSpace(slot.DisplayLabel) ? "" : (" — " + slot.DisplayLabel)))
                    : (T("بيانات اللاعب والإعدادات (", "Player Profile (") + slot.SlotId + ")");
                info.Children.Add(new TextBlock { Text = title, FontWeight = FontWeights.SemiBold, Foreground = TextPrimary });

                int kb = (int)Math.Max(1L, slot.SizeBytes / 1024L);
                string verTag = slot.VersionNumber > 0 ? ("v" + slot.VersionNumber + " • ") : "";
                string sub = string.Format("{0}{1} KB • {2:yyyy-MM-dd HH:mm}", verTag, kb, slot.LastModifiedLocal);
                info.Children.Add(new TextBlock { Text = sub, FontSize = 11.5, Foreground = TextMuted, FlowDirection = FlowDirection.LeftToRight, HorizontalAlignment = HorizontalAlignment.Left });
                Grid.SetColumn(info, 1);
                g.Children.Add(info);

                UIElement badge = CreateStatusChip(slot.IsStorySlot ? T("محفوظة", "Saved") : T("ملف شخصي", "Profile"), OkGreen);
                Grid.SetColumn(badge, 2);
                g.Children.Add(badge);
                row.Child = g;
                _savesListPanel.Children.Add(row);
            }
        }

        private void OnImportSaveFileClicked(object sender, RoutedEventArgs e)
        {
            if (_activeProcess != null && !_activeProcess.HasExited)
            {
                MessageBox.Show(this, T("أغلق اللعبة بأمان أولاً قبل استيراد ملفات الحفظ.", "Please close the game safely before importing save files."), "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            System.Windows.Forms.OpenFileDialog dlg = new System.Windows.Forms.OpenFileDialog();
            dlg.Title = T("اختر أرشيف حفظ (.zip) أو ملف تخزينة", "Select Save Archive (.zip) or Save Blob");
            dlg.Filter = "Save Archives & Files (*.zip;*.*)|*.zip;*.*";
            if (dlg.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;

            try
            {
                int count;
                string bak = FrdSaves.ImportSaves(dlg.FileName, out count);
                RefreshSavesList();
                SetStatus(T("✔ تم استيراد " + count + " ملف/حاوية حفظ بنجاح" + (bak.Length > 0 ? " (تم أخذ نسخة احتياطية لتقدمك السابق)." : "."),
                            "✔ Imported " + count + " save container(s) successfully" + (bak.Length > 0 ? " (previous saves backed up)." : ".")));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, T("تعذّر استيراد ملف الحفظ:\n", "Could not import save file:\n") + ex.Message, "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnImportSaveFolderClicked(object sender, RoutedEventArgs e)
        {
            if (_activeProcess != null && !_activeProcess.HasExited)
            {
                MessageBox.Show(this, T("أغلق اللعبة بأمان أولاً قبل استيراد مجلد الحفظ.", "Please close the game safely before importing saves."), "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            System.Windows.Forms.FolderBrowserDialog fbd = new System.Windows.Forms.FolderBrowserDialog();
            fbd.Description = T("اختر مجلد الحفظ (saves أو 7952987A أو SARC0001)", "Select save folder (saves, 7952987A, or SARC slot folder)");
            if (fbd.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;

            try
            {
                int count;
                string bak = FrdSaves.ImportSaves(fbd.SelectedPath, out count);
                RefreshSavesList();
                SetStatus(T("✔ تم استيراد " + count + " حاوية حفظ من المجلد بنجاح.", "✔ Imported " + count + " save container(s) from folder."));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, T("تعذّر استيراد مجلد الحفظ:\n", "Could not import save folder:\n") + ex.Message, "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnBackupSavesClicked(object sender, RoutedEventArgs e)
        {
            try
            {
                string zip = FrdSaves.CreateManualBackup();
                SetStatus(T("✔ تم حفظ نسخة احتياطية كاملة في: ", "✔ Full save backup created: ") + zip);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnInjectStarterSavesClicked(object sender, RoutedEventArgs e)
        {
            if (_activeProcess != null && !_activeProcess.HasExited)
            {
                MessageBox.Show(this, T("أغلق اللعبة بأمان أولاً قبل حقن التخزينات.", "Close the game safely before injecting save slots."), "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                int injected = FrdSaves.InjectStarterSaves(false);
                RefreshSavesList();
                if (injected > 0)
                    SetStatus(T("✔ تم حقن ودمج " + injected + " تخزينة قصة جاهزة داخل البورت بنجاح!", "✔ Smart-injected " + injected + " bundled story save slot(s) into FRD Engine!"));
                else
                    SetStatus(T("جميع التخزينات المدمجة موجودة ومحدثة بالفعل في البورت.", "All bundled story save slots are already present and up to date."));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private bool GuardEngineStoppedForModChange()
        {
            if ((_activeProcess != null && !_activeProcess.HasExited) || FrdMods.IsEngineRunning())
            {
                MessageBox.Show(this,
                    T("أغلق اللعبة بأمان أولاً قبل حذف أو تعطيل المودات حتى لا تمنع ويندوز إزالة ملفات الـ DLL المحمّلة.",
                      "Please close the game safely first before removing or toggling mods so Windows releases loaded DLL handles."),
                    "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Warning);
                return true;
            }
            return false;
        }

        private void UpdateArabicSummaryBanner()
        {
            if (_lblArabicEngineSummary == null) return;
            int arModsActive = FrdLocalization.CountActiveArabicModules();
            _lblArabicEngineSummary.Foreground = arModsActive > 0 ? OkGreen : TextMuted;
            _lblArabicEngineSummary.Text = arModsActive > 0
                ? T("✔ منظومة التعريب الفعلي نشطة (" + arModsActive + "/7 وحدات): 458,600 نص قصة وحوارات + الراديو + المحلات + الحلبة + السيارات + الأسلحة + VISE RTL",
                    "✔ File Localization Active (" + arModsActive + "/7 layers): 458,600 dialogue entries + Radio + Shops + Arena + Cars + Weapons + VISE RTL")
                : T("وضع خام بدون تعريب نشط (0/7 وحدات) — اضغط «تحديث وتفعيل كل ملفات التعريب» لاستعادتها في أي وقت.",
                    "Pure Vanilla Mode (0/7 Arabic layers active) — click 'Repair & Activate All Arabic Packs' anytime to restore.");
        }

        private static string FormatModSize(long bytes)
        {
            if (bytes >= 1048576L)
                return Math.Round(bytes / 1048576.0, 2) + " MB";
            return Math.Max(1L, bytes / 1024L) + " KB";
        }

        private void OnRemoveAddonModsKeepArabicClicked(object sender, RoutedEventArgs e)
        {
            if (GuardEngineStoppedForModChange()) return;
            if (MessageBox.Show(this,
                T("هل تريد إزالة جميع المودات الإضافية (قوائم الغش، الشرطة، السيارات الحقيقية، سبايدر، سانديفستان، عداد السرعة، والمخلفات) مع الإبقاء الكامل على تعريب اللعبة والتخزينات؟",
                  "Remove all add-on gameplay, car, trainer, and HUD mods + leftover folders while keeping core Arabic localization and your savegames intact?"),
                "FRD Engine", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            int removed = FrdMods.RemoveBulkMods(true);
            RefreshModsList();
            SetStatus(T("✔ تمت إزالة المودات الإضافية ومخلفاتها (" + removed + " ملف) مع الحفاظ الكامل على تعريب اللعبة!",
                        "✔ Removed all add-on mods & leftovers (" + removed + " files) while preserving Arabic localization!"));
        }

        private void OnCleanModOrphansClicked(object sender, RoutedEventArgs e)
        {
            if (GuardEngineStoppedForModChange()) return;
            int cleaned = FrdMods.CleanOrphanModFiles();
            RefreshModsList();
            SetStatus(cleaned > 0
                ? T("✔ تم تنظيف " + cleaned + " من مجلدات وسجلات مخلفات المودات بنجاح.", "✔ Cleaned " + cleaned + " orphan mod leftover files & logs.")
                : T("✔ مجلدات المودات نظيفة تماماً ولا توجد أي مخلفات أو سجلات زائدة.", "✔ Mod directories are completely clean — no orphan files found."));
        }

        private void OnRemoveAllModsVanillaClicked(object sender, RoutedEventArgs e)
        {
            if (GuardEngineStoppedForModChange()) return;
            if (MessageBox.Show(this,
                T("سيتم إزالة كافة المودات والإضافات وسكربتات VISE وملفات التحميل الجانبي بالكامل لتشغيل اللعبة بالوضع الخام الأصلي 100%.\n\n(ملاحظة: تخزينات التقدم وحزم المكتبة محفوظة بأمان ويمكنك إعادة حقن التعريب أو أي مود بضغطة زر لاحقاً).\nهل تريد المتابعة؟",
                  "This will completely remove ALL mods, VISE plugins/scripts, and sideloaded proxy DLLs for a 100% Pure Vanilla game.\n\n(Your savegames and Mod Library backups remain safe so you can re-inject Arabic or mods anytime).\nProceed?"),
                "FRD Engine", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            int removed = FrdMods.RemoveBulkMods(false);
            RefreshModsList();
            SetStatus(T("✔ تمت إزالة كافة المودات بالكامل (" + removed + " ملف) — البورت الآن في الوضع الخام 100%!",
                        "✔ Completely removed all mods (" + removed + " files) — Engine is now 100% Pure Vanilla!"));
        }

        private void OnAddModClicked(object sender, RoutedEventArgs e)
        {
            if (GuardEngineStoppedForModChange()) return;
            System.Windows.Forms.OpenFileDialog dlg = new System.Windows.Forms.OpenFileDialog();
            dlg.Title = T("اختر مود (.dll أو .asi أو .luau أو حزمة .zip)", "Select Mod (.dll, .asi, .luau, or .zip package)");
            dlg.Filter = "Mods, Scripts & Archives (*.dll;*.asi;*.luau;*.zip)|*.dll;*.asi;*.luau;*.zip";
            dlg.Multiselect = true;
            if (dlg.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;

            int total = 0;
            try
            {
                foreach (string f in dlg.FileNames)
                    total += FrdMods.InstallModPackage(f);
                RefreshModsList();
                SetStatus(T("✔ تم تثبيت " + total + " مود بنجاح.", "✔ Installed " + total + " mod plugin(s) successfully."));
            }
            catch (Exception ex)
            {
                RefreshModsList();
                MessageBox.Show(this, T("تنبيه أثناء تثبيت المود:\n", "Mod install notice:\n") + ex.Message, "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RefreshModsList()
        {
            UpdateArabicSummaryBanner();
            if (_modsListPanel == null) return;
            _modsListPanel.Children.Clear();
            RefreshModLibraryPanel();
            List<ModItemInfo> items = FrdMods.ScanMods();

            if (items.Count == 0)
            {
                _modsListPanel.Children.Add(CreateEmptyState("\uEA86",
                    T("لا توجد أي مودات نشطة — البورت بالوضع الخام النظيف 100%", "No Active Mods — 100% Clean Vanilla Mode"),
                    T("اضغط «إضافة مود» أو احقن أي حزمة تعريب أو مود من المكتبة بالأسفل بضغطة واحدة.", "Click 'Add Mod' or inject any Arabic/gameplay pack from the library below in one click.")));
                return;
            }

            foreach (ModItemInfo item in items)
            {
                ModItemInfo captured = item;
                bool isOrphan = captured.SourceCategory == "Orphan";
                Border row = CreateRow();
                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                SolidColorBrush badgeColor = isOrphan ? VicePink : (captured.Enabled ? AccentCyan : TextDim);
                g.Children.Add(CreateIconBadge(isOrphan ? "\uEA99" : "\uEA86", badgeColor));

                StackPanel info = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 12, 0) };
                string titleLabel = captured.DisplayName + (captured.IsArabicCore ? T("  [تعريب أساسي]", "  [Arabic Core]") : "");
                info.Children.Add(new TextBlock { Text = titleLabel, FontWeight = FontWeights.SemiBold, Foreground = captured.Enabled ? TextPrimary : (isOrphan ? VicePink : TextMuted), FlowDirection = FlowDirection.LeftToRight, HorizontalAlignment = HorizontalAlignment.Left });

                string hookNote = captured.ViaViceHook ? " • ViceHook ASI" : (" • " + captured.Kind);
                string compNote = captured.CompanionCount > 0
                    ? T(" • شاملة " + captured.CompanionCount + " ملف مرافق", " • incl. " + captured.CompanionCount + " companion files")
                    : "";
                string statusWord = isOrphan
                    ? T("مجلد مخلفات متبقّي (بدون ملف تشغيل)", "Leftover Orphan Mod Folder")
                    : (captured.Enabled ? T("مفعّل", "Enabled") : T("معطّل", "Disabled"));
                string stateText = statusWord + hookNote + compNote + " • " + FormatModSize(captured.SizeBytes);
                info.Children.Add(new TextBlock { Text = stateText, FontSize = 11.5, Foreground = isOrphan ? VicePink : (captured.Enabled ? OkGreen : TextDim) });
                Grid.SetColumn(info, 1);
                g.Children.Add(info);

                StackPanel act = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                if (!isOrphan)
                {
                    Button toggle = CreateButton(captured.Enabled ? T("تعطيل", "Disable") : T("تفعيل", "Enable"), captured.Enabled ? "FrdSecondaryButton" : "FrdPrimaryButton", null);
                    toggle.Click += delegate
                    {
                        if (GuardEngineStoppedForModChange()) return;
                        FrdMods.ToggleMod(captured);
                        RefreshModsList();
                        SetStatus(T("تم تحديث حالة المود: ", "Updated mod state: ") + captured.DisplayName);
                    };
                    act.Children.Add(toggle);
                }

                Button del = CreateButton(T("إزالة جذرية", "Deep Remove"), "FrdDangerButton", "\uE74D");
                del.Margin = new Thickness(isOrphan ? 0 : 8, 0, 0, 0);
                del.Click += delegate
                {
                    if (GuardEngineStoppedForModChange()) return;
                    if (captured.CompanionCount > 5 || captured.IsArabicCore)
                    {
                        string warnMsg = captured.IsArabicCore
                            ? T("هذا الملف جزء من منظومة التعريب («" + captured.DisplayName + "»).\nهل تريد إزالته مع ملفاته المرافقة؟ (يمكنك استعادته لاحقاً من زر إصلاح التعريب).",
                                "'" + captured.DisplayName + "' is part of the Arabic localization suite.\nRemove it and its companion files? (Can be restored anytime via Repair Arabic).")
                            : T("سيتم حذف «" + captured.DisplayName + "» إزالة جذرية مع كافة ملفاته ومجلده المرافق (" + (captured.CompanionCount + captured.TogglePaths.Count) + " ملف • " + FormatModSize(captured.SizeBytes) + ").\nهل تريد المتابعة؟",
                                "Deep-remove '" + captured.DisplayName + "' along with all companion files & folders (" + (captured.CompanionCount + captured.TogglePaths.Count) + " files • " + FormatModSize(captured.SizeBytes) + ")?");
                        if (MessageBox.Show(this, warnMsg, "FRD Engine", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                            return;
                    }
                    int removedCount = FrdMods.DeleteMod(captured);
                    RefreshModsList();
                    SetStatus(T("✔ تمت الإزالة الجذرية لمود «" + captured.DisplayName + "» وحذف " + removedCount + " ملف بنجاح!",
                                "✔ Deep-removed '" + captured.DisplayName + "' (" + removedCount + " files deleted)!"));
                };
                act.Children.Add(del);
                Grid.SetColumn(act, 2);
                g.Children.Add(act);
                row.Child = g;
                _modsListPanel.Children.Add(row);
            }
        }

        private void RefreshModLibraryPanel()
        {
            if (_modLibPanel == null) return;
            _modLibPanel.Children.Clear();
            List<ModPackInfo> packs = FrdMods.ScanModLibrary();
            if (packs.Count == 0)
            {
                _modLibPanel.Children.Add(new TextBlock
                {
                    Text = T("ضع أي حزم مودات (.zip) في Engine\\mod-library لتظهر هنا جاهزة للحقن أو الإزالة بضغطة واحدة.", "Place mod packs (.zip) in Engine\\mod-library for one-click injection or removal."),
                    FontSize = 12.5,
                    Foreground = TextMuted
                });
                return;
            }
            foreach (ModPackInfo pack in packs)
            {
                ModPackInfo cap = pack;
                bool isInst = FrdMods.IsLibraryPackInstalled(cap);
                Border row = CreateRow();
                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.Children.Add(CreateIconBadge("\uE8F1", isInst ? OkGreen : VicePink));

                StackPanel info = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 12, 0) };
                info.Children.Add(new TextBlock { Text = IsAr ? cap.TitleAr : cap.TitleEn, FontWeight = FontWeights.SemiBold, Foreground = TextPrimary });
                string statusChip = isInst ? T("مفعّل في البورت • ", "Installed • ") : T("غير مثبت • ", "Not Installed • ");
                info.Children.Add(new TextBlock { Text = statusChip + (IsAr ? cap.DescAr : cap.DescEn) + " • " + FormatModSize(cap.SizeBytes), FontSize = 11.5, Foreground = isInst ? OkGreen : TextMuted });
                Grid.SetColumn(info, 1);
                g.Children.Add(info);

                StackPanel act = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                Button btnInj = CreateButton(isInst ? T("إعادة حقن", "Re-Inject") : T("حقن وتثبيت", "Inject Mod"), isInst ? "FrdSecondaryButton" : "FrdPrimaryButton", isInst ? "\uE72C" : "\uE896");
                btnInj.Click += delegate
                {
                    if (GuardEngineStoppedForModChange()) return;
                    try
                    {
                        int n = FrdMods.InstallLibraryPack(cap);
                        RefreshModsList();
                        SetStatus(T("✔ تم حقن وتفعيل مود «" + cap.TitleAr + "» (" + n + " ملف) بنجاح!", "✔ Injected '" + cap.TitleEn + "' (" + n + " files) successfully!"));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, ex.Message, "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                };
                act.Children.Add(btnInj);

                if (isInst)
                {
                    Button btnUninst = CreateButton(T("إزالة المود", "Uninstall"), "FrdDangerButton", "\uE74D");
                    btnUninst.Margin = new Thickness(8, 0, 0, 0);
                    btnUninst.Click += delegate
                    {
                        if (GuardEngineStoppedForModChange()) return;
                        int removed = FrdMods.UninstallLibraryPack(cap);
                        RefreshModsList();
                        SetStatus(T("✔ تمت إزالة مود «" + cap.TitleAr + "» وجميع ملفاته (" + removed + " ملف) من البورت بنجاح!",
                                    "✔ Uninstalled '" + cap.TitleEn + "' (" + removed + " files removed) cleanly!"));
                    };
                    act.Children.Add(btnUninst);
                }

                Grid.SetColumn(act, 2);
                g.Children.Add(act);
                row.Child = g;
                _modLibPanel.Children.Add(row);
            }
        }

        public void RefreshRuntimeStatus(bool async)
        {
            SetRuntimePill(null);
            WaitCallback work = delegate
            {
                bool[] ok = new bool[FrdRuntimes.Components.Length];
                for (int i = 0; i < ok.Length; i++) ok[i] = FrdRuntimes.IsComponentVerified(FrdRuntimes.Components[i]);
                Action apply = delegate { _runtimeOk = ok; RenderRuntimes(); };
                if (async) Dispatcher.BeginInvoke(apply); else apply();
            };
            if (async) ThreadPool.QueueUserWorkItem(work); else work(null);
        }

        private void RenderRuntimes()
        {
            if (_runtimesPanel == null) return;
            int okCount = 0;
            _runtimesPanel.Children.Clear();
            for (int i = 0; i < FrdRuntimes.Components.Length; i++)
            {
                RuntimeComponentInfo c = FrdRuntimes.Components[i];
                bool ok = _runtimeOk != null && _runtimeOk[i];
                if (ok) okCount++;
                Border row = CreateRow();
                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.Children.Add(CreateIconBadge("\uE7B8", ok ? OkGreen : WarnAmber));
                StackPanel left = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 12, 0) };
                left.Children.Add(new TextBlock { Text = c.Title, FontWeight = FontWeights.SemiBold, Foreground = TextPrimary, FlowDirection = FlowDirection.LeftToRight, HorizontalAlignment = IsAr ? HorizontalAlignment.Right : HorizontalAlignment.Left });
                left.Children.Add(new TextBlock { Text = "Engine\\" + c.RelativeFile + "   SHA-256 " + c.ExpectedSha256.Substring(0, 12) + "…", FontSize = 11, Foreground = TextDim, FlowDirection = FlowDirection.LeftToRight, HorizontalAlignment = IsAr ? HorizontalAlignment.Right : HorizontalAlignment.Left });
                Grid.SetColumn(left, 1);
                g.Children.Add(left);
                Border chip = CreateStatusChip(ok ? T("موثقة", "Verified") : T("ناقصة", "Missing"), ok ? OkGreen : WarnAmber);
                Grid.SetColumn(chip, 2);
                g.Children.Add(chip);
                row.Child = g;
                _runtimesPanel.Children.Add(row);
            }
            int total = FrdRuntimes.Components.Length;
            SetRuntimePill(okCount == total);
            if (_tileRtValue != null)
            {
                _tileRtValue.Text = okCount + " / " + total + T(" موثقة", " Verified");
                _tileRtSub.Text = okCount == total ? T("كل المكتبات جاهزة", "All SHA-256 OK") : T("افتح المكتبات للإصلاح", "Open Runtimes to repair");
            }
        }

        private void SetRuntimePill(bool? ok)
        {
            if (_runtimePill == null) return;
            if (ok == null)
            {
                _runtimePill.Background = Tint(TextMuted, 0.10);
                _runtimePill.BorderBrush = Tint(TextMuted, 0.30);
                _runtimePillDot.Fill = TextMuted;
                _runtimePillText.Foreground = TextMuted;
                _runtimePillText.Text = T("فحص المكتبات...", "Checking Runtimes...");
                if (_tileRtValue != null) { _tileRtValue.Text = T("جاري الفحص...", "Checking..."); _tileRtSub.Text = "SHA-256"; }
                return;
            }
            SolidColorBrush col = ok.Value ? OkGreen : WarnAmber;
            _runtimePill.Background = Tint(col, 0.12);
            _runtimePill.BorderBrush = Tint(col, 0.45);
            _runtimePillDot.Fill = col;
            _runtimePillText.Foreground = ok.Value ? B("#86EFAC") : B("#FCD34D");
            _runtimePillText.Text = ok.Value ? T("المكتبات موثقة", "Runtimes Verified") : T("مكتبات ناقصة", "Runtimes Missing");
        }

        private void OnRepairRuntimesClicked(object sender, RoutedEventArgs e)
        {
            SetStatus(T("جاري فحص وتحميل المكتبات الرسمية...", "Downloading and verifying runtimes..."));
            SetRuntimePill(null);
            ThreadPool.QueueUserWorkItem(delegate
            {
                string err = null;
                try { FrdRuntimes.RepairMissingRuntimes(delegate(string msg) { AppendLog(msg); }); }
                catch (Exception ex) { err = ex.Message; AppendLog("[Error] " + ex.Message); }
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    RefreshRuntimeStatus(true);
                    SetStatus(err == null ? T("اكتمل توثيق المكتبات.", "All runtimes verified.") : T("تعذّر تحميل مكتبة: ", "Failed: ") + err);
                }));
            });
        }

        private void RefreshPcSetupPanel()
        {
            if (_pcSetupPanel == null) return;
            _pcSetupPanel.Children.Clear();

            _device = FrdHardware.ProbeSystem();
            PresetPlan rec = FrdHardware.ComputePlan(_device, "Smooth");
            bool pinned = FrdNative.IsHighPerfGpuPinned();
            bool hags = FrdNative.IsHagsEnabled();

            AddCheckRow("\uE945",
                T("التعرّف الذكي والتوصية المثالية", "Smart Device Tier & Optimal Plan"),
                string.Format("{0}  •  {1}  •  {2} ({3} FPS)", _device.GetTierLabel(IsAr), rec.Resolution, rec.GetFormulaText(IsAr), rec.TargetFps),
                true, T("مُهيّأ تلقائياً", "Auto-Tuned"));
            AddCheckRow("\uE950", T("المعالج", "Processor"),
                ShortCpu(_device.CpuName) + " • " + _device.CpuThreads + T(" خيط", " Threads"), true, T("متوافق", "Ready"));
            AddCheckRow("\uE7F4", T("كرت الشاشة والذاكرة", "Graphics Adapter & VRAM"), _device.GpuSummary,
                _device.VramGb >= 6, _device.VramGb >= 8 ? (_device.VramGb + " GB VRAM") : T("ذاكرة محدودة", "Low VRAM"));
            AddCheckRow("\uE7B3", T("تثبيت الكرت المنفصل عالي الأداء", "High-Performance GPU Preference"),
                _device.HasDualGpu ? T("تم اكتشاف كرت مدمج + منفصل (تم اختيار المنفصل)", "Hybrid iGPU + dGPU detected (discrete selected)") : T("كرت منفصل أساسي", "Primary discrete GPU"),
                pinned, pinned ? T("مثبّت", "Pinned") : T("يحتاج تثبيت", "Pin Recommended"));
            AddCheckRow("\uE9F5", T("جدولة الكرت بالعتاد (HAGS)", "Hardware-Accelerated GPU Scheduling"),
                T("ضرورية لتوليد الإطارات", "Recommended for Frame Generation"),
                hags || !_device.IsNvidia, hags ? T("مفعّلة", "Enabled") : T("غير مفعّلة", "Disabled"));
            AddCheckRow("\uE964", T("الذاكرة وملف Pagefile", "System RAM & Pagefile Commit"),
                string.Format("RAM {0} GB  •  Commit {1} GB", _device.RamGb, _device.CommitGb),
                _device.CommitGb >= 24, _device.CommitGb >= 24 ? T("ممتازة", "Sufficient") : T("يُفضّل زيادتها", "Increase Pagefile"));
            AddCheckRow("\uE7F8", T("الشاشة وتردد التحديث", "Display Resolution & Refresh Rate"),
                string.Format("{0}×{1} @ {2}Hz", _device.DisplayWidth, _device.DisplayHeight, _device.RefreshHz),
                true, _device.HasDldsr1440 ? T("1440p DLDSR جاهزة", "DLDSR Ready") : (_device.RefreshHz + "Hz"));
        }

        private void AddCheckRow(string glyph, string title, string detail, bool ok, string badge)
        {
            Border row = CreateRow();
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.Children.Add(CreateIconBadge(glyph, ok ? AccentCyan : WarnAmber));
            StackPanel left = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 12, 0) };
            left.Children.Add(new TextBlock { Text = title, FontWeight = FontWeights.SemiBold, Foreground = TextPrimary });
            left.Children.Add(new TextBlock { Text = detail, FontSize = 11.5, Foreground = TextMuted, TextTrimming = TextTrimming.CharacterEllipsis });
            Grid.SetColumn(left, 1);
            g.Children.Add(left);
            UIElement chip = CreateStatusChip(badge, ok ? OkGreen : WarnAmber);
            Grid.SetColumn(chip, 2);
            g.Children.Add(chip);
            row.Child = g;
            _pcSetupPanel.Children.Add(row);
        }

        private void OnApplyPcSetupClicked(object sender, RoutedEventArgs e)
        {
            FrdNative.PinHighPerfGpu();
            if (File.Exists(FrdPaths.CoreExe))
            {
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo(FrdPaths.CoreExe, "nvprofile");
                    psi.WorkingDirectory = FrdPaths.EngineRoot;
                    psi.UseShellExecute = false;
                    psi.CreateNoWindow = true;
                    using (Process p = Process.Start(psi)) { p.WaitForExit(5000); }
                }
                catch { }
            }
            RefreshPcSetupPanel();
            SetStatus(T("تم تثبيت الكرت الرئيسي وتحديث بروفايل NVIDIA.", "High-performance GPU pinned & NVIDIA profile configured."));
        }

        private void OnReInspectFile(object sender, RoutedEventArgs e)
        {
            System.Windows.Forms.OpenFileDialog dlg = new System.Windows.Forms.OpenFileDialog();
            dlg.InitialDirectory = FrdPaths.EngineRoot;
            dlg.Filter = "PE64 (*.exe;*.dll)|*.exe;*.dll|All Files (*.*)|*.*";
            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK) RunReAsync(dlg.FileName, false);
        }

        private void OnReInspectShader(object sender, RoutedEventArgs e)
        {
            System.Windows.Forms.OpenFileDialog dlg = new System.Windows.Forms.OpenFileDialog();
            dlg.InitialDirectory = FrdPaths.ShaderReplaceDir;
            dlg.Filter = "Shader Containers (*.dxil;*.sgd5;*.bin)|*.dxil;*.sgd5;*.bin|All Files (*.*)|*.*";
            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK) RunReAsync(dlg.FileName, false);
        }

        private void OnReCensus(object sender, RoutedEventArgs e)
        {
            string target = (_txtGameDir.Text ?? "").Trim();
            if (target.Length == 0 || !Directory.Exists(target))
            {
                System.Windows.Forms.FolderBrowserDialog fbd = new System.Windows.Forms.FolderBrowserDialog();
                fbd.Description = T("اختر مجلد اللعبة", "Select game directory");
                if (fbd.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;
                target = fbd.SelectedPath;
            }
            RunReAsync(target, true);
        }

        private void RunReAsync(string target, bool isFolder)
        {
            _txtReOutput.Text = T("جاري التحليل: ", "Analyzing: ") + target + " ...";
            ThreadPool.QueueUserWorkItem(delegate
            {
                string res;
                try { res = isFolder ? FrdReEngine.AnalyzeFolderCensus(target, AppendLog) : FrdReEngine.AnalyzeFile(target, AppendLog); }
                catch (Exception ex) { res = "Error: " + ex.Message; }
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    _txtReOutput.Text = res;
                    SetStatus(T("اكتمل الفحص وحُفظ التقرير في Reports.", "Analysis complete; report saved to Reports."));
                }));
            });
        }

        private void AppendLog(string line)
        {
            Dispatcher.BeginInvoke(new Action(delegate
            {
                _consoleHistory += line + "\r\n";
                if (_txtConsole == null) return;
                _txtConsole.AppendText(line + "\r\n");
                _txtConsole.ScrollToEnd();
            }));
        }

        private void SetStatus(string text)
        {
            if (_footerStatus != null) _footerStatus.Text = text;
        }

        // =====================================================================
        //  UI FACTORY
        // =====================================================================

        private static ScrollViewer CreateScroll()
        {
            return new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(0, 0, 8, 0) };
        }

        private static Border CreateCard()
        {
            return new Border
            {
                Background = BgCard,
                BorderBrush = BorderSubtle,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(15),
                Padding = new Thickness(22, 18, 22, 18),
                Margin = new Thickness(0, 0, 0, 14)
            };
        }

        private static Border CreateRow()
        {
            return new Border
            {
                Background = BgRow,
                BorderBrush = BorderSubtle,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(11),
                Padding = new Thickness(12, 10, 14, 10),
                Margin = new Thickness(0, 0, 0, 8)
            };
        }

        private static UIElement CreatePageHeader(string title, string subtitle)
        {
            StackPanel sp = new StackPanel { Margin = new Thickness(0, 0, 0, 18) };
            sp.Children.Add(new TextBlock { Text = title, FontSize = 24, FontWeight = FontWeights.Bold, Foreground = TextPrimary });
            if (subtitle != null)
                sp.Children.Add(new TextBlock { Text = subtitle, FontSize = 13, Foreground = TextMuted, Margin = new Thickness(0, 4, 0, 0), TextWrapping = TextWrapping.Wrap });
            return sp;
        }

        private static UIElement CreateSectionTitle(string glyph, string text, string hint)
        {
            Grid g = new Grid { Margin = new Thickness(0, 0, 0, 15) };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border ic = new Border
            {
                Width = 34,
                Height = 34,
                CornerRadius = new CornerRadius(10),
                Background = Tint(VicePink, 0.14),
                BorderBrush = Tint(VicePink, 0.30),
                BorderThickness = new Thickness(1),
                VerticalAlignment = VerticalAlignment.Top
            };
            ic.Child = new TextBlock { Text = glyph, FontFamily = new FontFamily(IconFont), FontSize = 15, Foreground = B("#F472B6"), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            g.Children.Add(ic);
            StackPanel t = new StackPanel { Margin = new Thickness(12, 0, 12, 0), VerticalAlignment = VerticalAlignment.Center };
            t.Children.Add(new TextBlock { Text = text, FontSize = 15, FontWeight = FontWeights.SemiBold, Foreground = TextPrimary });
            if (hint != null) t.Children.Add(new TextBlock { Text = hint, FontSize = 12, Foreground = TextMuted, Margin = new Thickness(0, 2, 0, 0), TextWrapping = TextWrapping.Wrap });
            Grid.SetColumn(t, 1);
            g.Children.Add(t);
            return g;
        }

        private static TextBlock CreateParagraph(string text)
        {
            return new TextBlock { Text = text, FontSize = 13, Foreground = B("#C6D2E3"), TextWrapping = TextWrapping.Wrap, LineHeight = 21, Margin = new Thickness(0, 0, 0, 8) };
        }

        private static Grid CreateFieldRow(string label, string hint, FrameworkElement control)
        {
            Grid g = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(270) });
            StackPanel l = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 16, 0) };
            l.Children.Add(new TextBlock { Text = label, FontSize = 13.5, Foreground = TextPrimary, TextWrapping = TextWrapping.Wrap });
            if (hint != null) l.Children.Add(new TextBlock { Text = hint, FontSize = 11.5, Foreground = TextDim, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
            g.Children.Add(l);
            Grid.SetColumn(control, 1);
            control.VerticalAlignment = VerticalAlignment.Center;
            g.Children.Add(control);
            return g;
        }

        private static UIElement CreateStackedField(string label, string hint, FrameworkElement control)
        {
            StackPanel sp = new StackPanel { Margin = new Thickness(8, 0, 8, 10) };
            sp.Children.Add(new TextBlock { Text = label, FontSize = 13, Foreground = TextPrimary });
            if (hint != null) sp.Children.Add(new TextBlock { Text = hint, FontSize = 11.5, Foreground = TextDim, Margin = new Thickness(0, 2, 0, 6), TextTrimming = TextTrimming.CharacterEllipsis });
            sp.Children.Add(control);
            return sp;
        }

        private CheckBox CreateCheck(string text, string hint)
        {
            CheckBox cb = new CheckBox();
            StackPanel c = new StackPanel();
            c.Children.Add(new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 13 });
            if (hint != null) c.Children.Add(new TextBlock { Text = hint, TextWrapping = TextWrapping.Wrap, FontSize = 11.5, Foreground = TextDim, Margin = new Thickness(0, 2, 12, 0) });
            cb.Content = c;
            cb.Click += OnAnyControlLiveChanged;
            return cb;
        }

        private ComboBox CreateCombo(string[] items)
        {
            ComboBox cb = new ComboBox { FlowDirection = FlowDirection.LeftToRight };
            foreach (string it in items) cb.Items.Add(it);
            if (items.Length > 0) cb.SelectedIndex = 0;
            cb.SelectionChanged += OnAnyControlLiveChanged;
            return cb;
        }

        private static TextBox CreateTextBox()
        {
            return new TextBox { Height = 38, VerticalContentAlignment = VerticalAlignment.Center, FontSize = 13, FlowDirection = FlowDirection.LeftToRight };
        }

        private static TextBox CreateCodeBox(bool readOnly)
        {
            return new TextBox
            {
                IsReadOnly = readOnly,
                AcceptsReturn = true,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = B("#050811"),
                Foreground = B("#D6DEEA"),
                FontFamily = new FontFamily("Cascadia Mono, Consolas"),
                FontSize = 12.5,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Thickness(14, 12, 14, 12),
                TextWrapping = TextWrapping.NoWrap
            };
        }

        private static Button CreateButton(string text, string styleKey, string glyph)
        {
            Button b = new Button();
            b.SetResourceReference(StyleProperty, styleKey);
            SetButtonContent(b, glyph, text);
            return b;
        }

        private static void SetButtonContent(Button b, string glyph, string text)
        {
            if (glyph == null)
            {
                b.Content = text;
                return;
            }
            StackPanel c = new StackPanel { Orientation = Orientation.Horizontal };
            c.Children.Add(new TextBlock { Text = glyph, FontFamily = new FontFamily(IconFont), FontSize = 14, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });
            c.Children.Add(new TextBlock { Text = text, VerticalAlignment = VerticalAlignment.Center });
            b.Content = c;
        }

        private static Border CreateIconBadge(string glyph, SolidColorBrush color)
        {
            Border ic = new Border { Width = 36, Height = 36, CornerRadius = new CornerRadius(10), Background = Tint(color, 0.14), BorderBrush = Tint(color, 0.28), BorderThickness = new Thickness(1), VerticalAlignment = VerticalAlignment.Center };
            ic.Child = new TextBlock { Text = glyph, FontFamily = new FontFamily(IconFont), FontSize = 15, Foreground = color, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            return ic;
        }

        private static Border CreateStatusChip(string text, SolidColorBrush color)
        {
            Border chip = new Border { CornerRadius = new CornerRadius(8), Padding = new Thickness(10, 4, 10, 4), Background = Tint(color, 0.12), BorderBrush = Tint(color, 0.35), BorderThickness = new Thickness(1), VerticalAlignment = VerticalAlignment.Center };
            chip.Child = new TextBlock { Text = text, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = color };
            return chip;
        }

        private static UIElement CreateEmptyState(string glyph, string title, string hint)
        {
            StackPanel sp = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 26, 0, 26) };
            sp.Children.Add(new TextBlock { Text = glyph, FontFamily = new FontFamily(IconFont), FontSize = 32, Foreground = TextDim, HorizontalAlignment = HorizontalAlignment.Center });
            sp.Children.Add(new TextBlock { Text = title, FontSize = 14, FontWeight = FontWeights.SemiBold, Foreground = TextMuted, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 10, 0, 0) });
            sp.Children.Add(new TextBlock { Text = hint, FontSize = 12, Foreground = TextDim, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 0) });
            return sp;
        }

        private static Border CreateStatTile(string glyph, string label, SolidColorBrush accent, out TextBlock value, out TextBlock sub)
        {
            Border tile = new Border { Background = BgCard, BorderBrush = BorderSubtle, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(15), Padding = new Thickness(15, 13, 15, 13), Margin = new Thickness(6) };
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Border ic = new Border { Width = 40, Height = 40, CornerRadius = new CornerRadius(11), Background = Tint(accent, 0.15), BorderBrush = Tint(accent, 0.30), BorderThickness = new Thickness(1), VerticalAlignment = VerticalAlignment.Center };
            ic.Child = new TextBlock { Text = glyph, FontFamily = new FontFamily(IconFont), FontSize = 17, Foreground = accent, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            g.Children.Add(ic);
            StackPanel t = new StackPanel { Margin = new Thickness(11, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            t.Children.Add(new TextBlock { Text = label, FontSize = 11.5, Foreground = TextMuted });
            value = new TextBlock { FontSize = 14, FontWeight = FontWeights.Bold, Foreground = TextPrimary, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 2, 0, 0) };
            sub = new TextBlock { FontSize = 11.5, Foreground = TextDim, TextTrimming = TextTrimming.CharacterEllipsis };
            t.Children.Add(value);
            t.Children.Add(sub);
            Grid.SetColumn(t, 1);
            g.Children.Add(t);
            tile.Child = g;
            return tile;
        }

        private RadioButton CreateProfileCard(string title, string fps, string formula, string desc, string badge)
        {
            RadioButton rb = new RadioButton { GroupName = "frd-profile", Margin = new Thickness(6) };
            rb.SetResourceReference(StyleProperty, "FrdProfileCard");
            StackPanel sp = new StackPanel();
            Grid top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.Children.Add(new TextBlock { Text = title, FontSize = 14.5, FontWeight = FontWeights.Bold, Foreground = TextPrimary, VerticalAlignment = VerticalAlignment.Center });
            if (badge != null)
            {
                Border b = new Border { CornerRadius = new CornerRadius(6), Padding = new Thickness(8, 2, 8, 3), Background = Tint(VicePink, 0.20), BorderBrush = Tint(VicePink, 0.45), BorderThickness = new Thickness(1) };
                b.Child = new TextBlock { Text = badge, FontSize = 11, FontWeight = FontWeights.SemiBold, Foreground = B("#F9A8D4") };
                Grid.SetColumn(b, 1);
                top.Children.Add(b);
            }
            sp.Children.Add(top);
            StackPanel fpsRow = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 10, 0, 2),
                FlowDirection = FlowDirection.LeftToRight,
                HorizontalAlignment = IsAr ? HorizontalAlignment.Right : HorizontalAlignment.Left
            };
            fpsRow.Children.Add(new TextBlock { Text = fps, FontSize = 33, FontWeight = FontWeights.Black, Foreground = Brushes.White });
            fpsRow.Children.Add(new TextBlock { Text = "FPS", FontSize = 12.5, FontWeight = FontWeights.Bold, Foreground = AccentBright, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(6, 0, 0, 7) });
            sp.Children.Add(fpsRow);
            sp.Children.Add(new TextBlock { Text = formula, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = B("#F472B6") });
            sp.Children.Add(new TextBlock { Text = desc, FontSize = 12, Foreground = TextMuted, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 0), LineHeight = 18 });
            rb.Content = sp;
            return rb;
        }

        private UIElement CreateActionTile(string glyph, string title, string sub, RoutedEventHandler onClick)
        {
            Button b = new Button { Margin = new Thickness(6), Padding = new Thickness(16, 13, 16, 13), HorizontalContentAlignment = HorizontalAlignment.Stretch };
            b.SetResourceReference(StyleProperty, "FrdSecondaryButton");
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.Children.Add(CreateIconBadge(glyph, VicePink));
            StackPanel t = new StackPanel { Margin = new Thickness(12, 0, 12, 0), VerticalAlignment = VerticalAlignment.Center };
            t.Children.Add(new TextBlock { Text = title, FontSize = 13.5, FontWeight = FontWeights.SemiBold });
            t.Children.Add(new TextBlock { Text = sub, FontSize = 11.5, Foreground = TextMuted, FontWeight = FontWeights.Normal, FlowDirection = FlowDirection.LeftToRight, HorizontalAlignment = IsAr ? HorizontalAlignment.Right : HorizontalAlignment.Left });
            Grid.SetColumn(t, 1);
            g.Children.Add(t);
            b.Content = g;
            b.Click += onClick;
            return b;
        }

        private static UIElement CreateKeyChip(string key, string desc)
        {
            Border chip = new Border { Background = BgRow, BorderBrush = BorderSubtle, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(8, 6, 12, 6), Margin = new Thickness(0, 0, 8, 8) };
            StackPanel sp = new StackPanel { Orientation = Orientation.Horizontal };
            Border k = new Border { Background = B("#17203B"), BorderBrush = B("#2E3F6E"), BorderThickness = new Thickness(1, 1, 1, 2), CornerRadius = new CornerRadius(6), Padding = new Thickness(8, 2, 8, 2), Margin = new Thickness(0, 0, 10, 0) };
            k.Child = new TextBlock { Text = key, FontSize = 12, FontWeight = FontWeights.Bold, Foreground = AccentBright, FlowDirection = FlowDirection.LeftToRight };
            sp.Children.Add(k);
            sp.Children.Add(new TextBlock { Text = desc, FontSize = 12.5, Foreground = TextPrimary, VerticalAlignment = VerticalAlignment.Center });
            chip.Child = sp;
            return chip;
        }

        private static void SelectCombo(ComboBox cb, string val)
        {
            if (cb == null || val == null) return;
            for (int i = 0; i < cb.Items.Count; i++)
            {
                if (string.Equals(cb.Items[i].ToString(), val, StringComparison.OrdinalIgnoreCase))
                {
                    cb.SelectedIndex = i;
                    return;
                }
            }
        }

        private static string GetCombo(ComboBox cb, string fallback)
        {
            if (cb != null && cb.SelectedItem != null) return cb.SelectedItem.ToString();
            return fallback;
        }

        private static string ShortCpu(string cpu)
        {
            string s = Regex.Replace(cpu ?? "", @"\s+\d+-Core Processor\s*$", "", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"\s+Processor\s*$", "", RegexOptions.IgnoreCase);
            return s.Trim();
        }

        private static string SplitFirst(string s)
        {
            int i = (s ?? "").IndexOf(" • ", StringComparison.Ordinal);
            return i >= 0 ? s.Substring(0, i) : (s ?? "");
        }

        private static string SplitRest(string s)
        {
            int i = (s ?? "").IndexOf(" • ", StringComparison.Ordinal);
            return i >= 0 ? s.Substring(i + 3) : "";
        }

        // =====================================================================
        //  Verification helpers
        // =====================================================================

        public void RenderPage(int index, string pngPath)
        {
            SelectTab(index);
            UpdateLayout();
            Dispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(delegate { }));
            UpdateLayout();
            int w = (int)Math.Ceiling(_outer.ActualWidth);
            int h = (int)Math.Ceiling(_outer.ActualHeight);
            RenderTargetBitmap rtb = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
            DrawingVisual dv = new DrawingVisual();
            using (DrawingContext dc = dv.RenderOpen())
            {
                if (FlowDirection == FlowDirection.RightToLeft)
                    dc.PushTransform(new ScaleTransform(-1, 1, w / 2.0, h / 2.0));
                VisualBrush vb = new VisualBrush(_outer);
                dc.DrawRectangle(vb, null, new Rect(0, 0, w, h));
                if (FlowDirection == FlowDirection.RightToLeft)
                    dc.Pop();
            }
            rtb.Render(dv);
            PngBitmapEncoder enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(rtb));
            using (FileStream fs = File.Create(pngPath)) enc.Save(fs);
        }
    }

    public static class Program
    {
        private static string VerifySmartHardwareMatrix()
        {
            DeviceSpec[] cases = new DeviceSpec[]
            {
                new DeviceSpec { GpuName = "NVIDIA GeForce RTX 5070", VramGb = 12, Family = GpuFamily.NvidiaRtx50, CpuThreads = 16, IsX3D = true, RamGb = 32, DisplayWidth = 1920, DisplayHeight = 1080, RefreshHz = 165, HasDldsr1440 = true, TierKey = "Ultra" },
                new DeviceSpec { GpuName = "NVIDIA GeForce RTX 5080", VramGb = 16, Family = GpuFamily.NvidiaRtx50, CpuThreads = 24, RamGb = 64, DisplayWidth = 2560, DisplayHeight = 1440, RefreshHz = 240, HasDldsr1440 = false, TierKey = "Ultra" },
                new DeviceSpec { GpuName = "NVIDIA GeForce RTX 4060", VramGb = 8, Family = GpuFamily.NvidiaRtx40, CpuThreads = 12, RamGb = 16, DisplayWidth = 1920, DisplayHeight = 1080, RefreshHz = 144, TierKey = "High" },
                new DeviceSpec { GpuName = "NVIDIA GeForce RTX 3060", VramGb = 12, Family = GpuFamily.NvidiaRtx20_30, CpuThreads = 12, RamGb = 16, DisplayWidth = 1920, DisplayHeight = 1080, RefreshHz = 60, TierKey = "High" },
                new DeviceSpec { GpuName = "AMD Radeon RX 7800 XT", VramGb = 16, Family = GpuFamily.AmdRdna, CpuThreads = 16, RamGb = 32, DisplayWidth = 3440, DisplayHeight = 1440, RefreshHz = 165, IsUltrawide = true, TierKey = "Ultra" },
                new DeviceSpec { GpuName = "NVIDIA GeForce GTX 1660 SUPER", VramGb = 6, Family = GpuFamily.NvidiaGtx, CpuThreads = 12, RamGb = 16, DisplayWidth = 1920, DisplayHeight = 1080, RefreshHz = 75, TierKey = "Entry" },
                new DeviceSpec { GpuName = "AMD Radeon 780M Graphics", VramGb = 4, Family = GpuFamily.IntegratedOrEntry, CpuThreads = 16, RamGb = 16, DisplayWidth = 1920, DisplayHeight = 1080, RefreshHz = 120, TierKey = "Entry" }
            };

            PresetPlan p0Smooth = FrdHardware.ComputePlan(cases[0], "Smooth");
            PresetPlan p0Peak = FrdHardware.ComputePlan(cases[0], "Peak");
            if (p0Smooth.Resolution != "2560x1440" || p0Smooth.Upscaler != "dlss" || p0Smooth.TargetFps != 120 || p0Peak.TargetFps != 160)
                throw new InvalidOperationException("RTX 5070 auto-tune mismatch");

            PresetPlan p1Peak = FrdHardware.ComputePlan(cases[1], "Peak");
            if (p1Peak.TargetFps != 180 || p1Peak.FrameGen != "3x")
                throw new InvalidOperationException("RTX 5080 240Hz auto-tune mismatch");

            PresetPlan p2Smooth = FrdHardware.ComputePlan(cases[2], "Smooth");
            if (p2Smooth.ConsoleModel != "series-s" || p2Smooth.TextureDetail != "1 level down" || p2Smooth.TargetFps != 120)
                throw new InvalidOperationException("RTX 4060 8GB auto-tune mismatch");

            PresetPlan p3Smooth = FrdHardware.ComputePlan(cases[3], "Smooth");
            if (p3Smooth.FrameGen != "off" || p3Smooth.TargetFps != 60)
                throw new InvalidOperationException("RTX 3060 60Hz auto-tune mismatch");

            PresetPlan p4Smooth = FrdHardware.ComputePlan(cases[4], "Smooth");
            if (!p4Smooth.Ultrawide || p4Smooth.Resolution != "3440x1440" || p4Smooth.Upscaler != "fsr" || p4Smooth.TargetFps != 120)
                throw new InvalidOperationException("RX 7800 XT Ultrawide auto-tune mismatch");

            PresetPlan p5Smooth = FrdHardware.ComputePlan(cases[5], "Smooth");
            if (p5Smooth.ConsoleModel != "series-s" || p5Smooth.Upscaler != "fsr" || p5Smooth.TextureDetail != "2 levels down" || p5Smooth.TargetFps != 60)
                throw new InvalidOperationException("GTX 1660 6GB auto-tune mismatch");

            PresetPlan p6Smooth = FrdHardware.ComputePlan(cases[6], "Smooth");
            if (p6Smooth.Resolution != "1280x720" || p6Smooth.TextureDetail != "2 levels down" || p6Smooth.TargetFps != 40)
                throw new InvalidOperationException("Handheld 4GB auto-tune mismatch");

            return cases.Length + "/" + cases.Length + "_PASS";
        }

        private static void WriteCrash(Exception ex)
        {
            try
            {
                FrdPaths.EnsureDirectories();
                File.WriteAllText(System.IO.Path.Combine(FrdPaths.EngineRoot, "frd-error.log"), DateTime.Now.ToString("o") + "\r\n" + ex, new UTF8Encoding(false));
            }
            catch { }
        }

        [STAThread]
        public static int Main(string[] args)
        {
            bool headless = false;
            try
            {
                for (int i = 0; i < args.Length; i++)
                {
                    if (string.Equals(args[i], "--selftest", StringComparison.OrdinalIgnoreCase))
                    {
                        headless = true;
                        string matrix = VerifySmartHardwareMatrix();
                        DeviceSpec host = FrdHardware.ProbeSystem();
                        FrdMainWindow win = new FrdMainWindow();
                        win.RefreshRuntimeStatus(false);
                        win.SetLanguage("en");
                        win.SetLanguage("ar");
                        win.SaveControlsToConfig();
                        bool rtOk = FrdRuntimes.AllCoreRuntimesVerified();
                        bool coreOk = File.Exists(FrdPaths.CoreExe);
                        int saveSlots = FrdSaves.ScanSlots().Count;
                        string fnvCheck = FrdSaves.BuildVersionedContainerName("SARC0000");
                        if (fnvCheck != "SARC0000~f3a9b4e1a0576c96")
                            throw new InvalidOperationException("Save FNV-1a container hash mismatch: " + fnvCheck);
                        string line = "FRD_SELFTEST_OK | Version=" + FrdMainWindow.AppVersion + " | Core=" + coreOk + " | Runtimes=" + rtOk + " | Pages=" + win.PageCount + " | Saves=" + saveSlots + " | Bilingual=True | AutoTuner=" + matrix + " | Host=" + host.BuildStamp() + " | Tier=" + host.TierKey;
                        File.WriteAllText(System.IO.Path.Combine(FrdPaths.EngineRoot, "frd-selftest.log"), line + "\r\n", new UTF8Encoding(false));
                        return (coreOk && rtOk) ? 0 : 2;
                    }
                    if (string.Equals(args[i], "--screenshot", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                    {
                        headless = true;
                        string dir = args[i + 1];
                        string lang = (i + 2 < args.Length) ? args[i + 2] : "ar";
                        Directory.CreateDirectory(dir);
                        FrdMainWindow win = new FrdMainWindow();
                        win.SetLanguage(lang);
                        win.PrepareCleanScreenshotState();
                        win.WindowStartupLocation = WindowStartupLocation.Manual;
                        win.Left = -12000;
                        win.Top = -12000;
                        win.ShowActivated = false;
                        win.ShowInTaskbar = false;
                        win.Show();
                        win.RefreshRuntimeStatus(false);
                        win.SetUpdatePill(false, lang == "en" ? ("Up to date v" + FrdMainWindow.AppVersion) : ("محدّث v" + FrdMainWindow.AppVersion));
                        for (int p = 0; p < win.PageCount; p++)
                            win.RenderPage(p, System.IO.Path.Combine(dir, "page" + p + ".png"));
                        win.Close();
                        return 0;
                    }
                }

                bool createdNew;
                using (Mutex mutex = new Mutex(true, @"Local\FRD_Engine_SingleInstance_Mutex", out createdNew))
                {
                    if (!createdNew)
                        return 0;

                    Application app = new Application();
                    app.ShutdownMode = ShutdownMode.OnMainWindowClose;
                    app.DispatcherUnhandledException += delegate(object s, DispatcherUnhandledExceptionEventArgs e)
                    {
                        WriteCrash(e.Exception);
                        MessageBox.Show("Unexpected error:\n" + e.Exception.Message + "\n\nSaved to Engine\\frd-error.log", "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Error);
                        e.Handled = true;
                    };
                    FrdMainWindow main = new FrdMainWindow();
                    main.Loaded += delegate { main.RefreshRuntimeStatus(true); main.CheckUpdatesSilently(); };
                    app.Run(main);
                    return 0;
                }
            }
            catch (Exception ex)
            {
                WriteCrash(ex);
                if (!headless)
                {
                    try { MessageBox.Show("Failed to start FRD Engine:\n" + ex.Message, "FRD Engine", MessageBoxButton.OK, MessageBoxImage.Error); } catch { }
                }
                return 3;
            }
        }
    }
}
