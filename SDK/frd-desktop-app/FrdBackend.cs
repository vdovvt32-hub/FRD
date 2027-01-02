using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using Microsoft.Win32;

namespace FrdApp
{
    public class FrdConfig
    {
        public string GameDir { get; set; }
        public string ActiveProfile { get; set; }
        public string ConsoleModel { get; set; }
        public string Resolution { get; set; }
        public string DlssPreset { get; set; }
        public string PrepareMode { get; set; }
        public int SubrenderWorkers { get; set; }
        public int ThinThreads { get; set; }
        public int DstorageCacheGb { get; set; }
        public int InflateCacheMb { get; set; }
        public bool SkipIntro { get; set; }
        public bool AutoMinimize { get; set; }
        public bool AutoDldsr { get; set; }
        public bool SmartCulling { get; set; }
        public bool Ultrawide { get; set; }
        public bool DisableMods { get; set; }
        public bool PerfOverlay { get; set; }
        public bool AsyncCompute { get; set; }
        public bool AllowTearing { get; set; }
        public bool Vsync { get; set; }
        public bool RainFix { get; set; }
        public bool WeatherFix { get; set; }
        public bool ResizableBar { get; set; }
        public string RendererMode { get; set; }
        public string ClarityTier { get; set; }
        public bool FourKUiPlane { get; set; }
        public bool ArabicRtlLayout { get; set; }
        public bool NoLetterbox { get; set; }
        public bool ShadowSmoothing { get; set; }
        public bool SharpFocusNoDof { get; set; }
        public bool FramePacing { get; set; }
        public bool UnlockAddons { get; set; }
        public string UiLanguage { get; set; }
        public string HardwareStamp { get; set; }
        public string PresetMode { get; set; }
        public string DsInput { get; set; }
        public string DsTriggerStrength { get; set; }
        public bool DsHaptics { get; set; }
        public Dictionary<string, string> Settings { get; set; }

        public FrdConfig()
        {
            GameDir = "";
            ActiveProfile = "FRD - سلس وبارد (120 FPS + إخفاء ذكي)";
            ConsoleModel = "series-s";
            Resolution = "2560x1440";
            DlssPreset = "K";
            PrepareMode = "full";
            SubrenderWorkers = 0;
            ThinThreads = 4;
            DstorageCacheGb = 8;
            InflateCacheMb = 1024;
            SkipIntro = true;
            AutoMinimize = true;
            AutoDldsr = true;
            SmartCulling = true;
            Ultrawide = false;
            DisableMods = false;
            PerfOverlay = false;
            AsyncCompute = false;
            AllowTearing = true;
            Vsync = false;
            RainFix = true;
            WeatherFix = true;
            ResizableBar = true;
            RendererMode = "compatibility";
            ClarityTier = "ultra-2k";
            FourKUiPlane = true;
            ArabicRtlLayout = true;
            NoLetterbox = true;
            ShadowSmoothing = true;
            SharpFocusNoDof = true;
            FramePacing = true;
            UnlockAddons = true;
            UiLanguage = "ar";
            HardwareStamp = "";
            PresetMode = "Smooth";
            DsInput = "auto";
            DsTriggerStrength = "strong";
            DsHaptics = true;
            Settings = CreateSmoothSettings();
        }

        public static Dictionary<string, string> CreateSmoothSettings()
        {
            Dictionary<string, string> s = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            s["display_mode"] = "borderless";
            s["hdr"] = "off";
            s["frame_rate"] = "60";
            s["frame_pacing"] = "on";
            s["upscaler"] = "dlss";
            s["upscaler_mode"] = "ultra quality";
            s["upscaler_sharpening"] = "0.35";
            s["upscaler_sharpener"] = "rcas";
            s["ray_reconstruction"] = "off";
            s["neural_rendering"] = "off";
            s["frame_generation"] = "2x";
            s["frame_generator"] = "dlss";
            s["reflex"] = "on";
            s["frame_warp"] = "off";
            s["texture_detail"] = "full";
            s["texture_sharpness"] = "sharp";
            s["anisotropic_filtering"] = "on";
            s["full_reflections"] = "off";
            s["color_filter"] = "50%";
            s["bvh_quality"] = "medium";
            s["small_cull_threshold"] = "0.5";
            s["lod_scale"] = "1";
            s["grass_lod"] = "1";
            s["draw_scale"] = "100%";
            s["local_shadow_quality"] = "medium";
            s["directional_shadow_quality"] = "medium";
            s["volumetrics_quality"] = "medium";
            s["crowd_density"] = "85%";
            s["traffic_density"] = "85%";
            s["motion_blur"] = "off";
            s["heat_haze"] = "off";
            s["depth_of_field"] = "off";
            s["vignette"] = "off";
            s["aim_vignette"] = "off";
            s["manual_mip_bias"] = "-0.5";
            s["tex_lod_scale_global"] = "2";
            s["tex_lod_scale_buildings"] = "2";
            s["tex_lod_scale_hd"] = "2";
            s["max_tex_upgrades_per_frame"] = "40";
            s["texture_streaming_quality"] = "ultra";
            s["ped_max_texture_quality"] = "ultra";
            s["weapon_max_texture_quality"] = "ultra";
            s["decal_quality"] = "ultra";
            s["pom_quality"] = "high";
            s["rain_fix"] = "on";
            s["async_compute_enabled"] = "off";
            s["perf_alerts"] = "auto";
            s["panel_scale"] = "100%";
            return s;
        }

        public void ApplyPreset(string presetKey)
        {
            if (Settings == null) Settings = CreateSmoothSettings();
            DeviceSpec spec = FrdHardware.ProbeSystem();
            FrdHardware.ApplySmartPreset(this, spec, presetKey);
        }
    }

    public enum GpuFamily
    {
        IntegratedOrEntry = 0,
        NvidiaGtx = 1,
        NvidiaRtx20_30 = 2,
        NvidiaRtx40 = 3,
        NvidiaRtx50 = 4,
        AmdRdna = 5,
        IntelArc = 6
    }

    public class DeviceSpec
    {
        public string CpuName;
        public int CpuThreads;
        public bool IsX3D;
        public string GpuName;
        public string GpuDriver;
        public string GpuSummary;
        public int VramGb;
        public GpuFamily Family;
        public bool HasDualGpu;
        public int RamGb;
        public int CommitGb;
        public uint DisplayWidth;
        public uint DisplayHeight;
        public uint RefreshHz;
        public bool HasDldsr1440;
        public bool IsUltrawide;
        public string TierKey; // Ultra, High, Mid, Entry

        public bool IsNvidia
        {
            get
            {
                return Family == GpuFamily.NvidiaRtx50
                    || Family == GpuFamily.NvidiaRtx40
                    || Family == GpuFamily.NvidiaRtx20_30
                    || Family == GpuFamily.NvidiaGtx;
            }
        }

        public string BuildStamp()
        {
            return string.Format("{0}|{1}GB|{2}T|{3}GB|{4}x{5}@{6}",
                GpuName ?? "GPU", VramGb, CpuThreads, RamGb, DisplayWidth, DisplayHeight, RefreshHz);
        }

        public string GetTierLabel(bool ar)
        {
            if (TierKey == "Ultra") return ar ? "فئة فائقة (Ultra)" : "Ultra Tier";
            if (TierKey == "High") return ar ? "فئة عالية (High)" : "High Tier";
            if (TierKey == "Mid") return ar ? "فئة متوسطة (Balanced)" : "Mid-Range Tier";
            return ar ? "فئة اقتصادية / محمولة (Entry)" : "Entry / Portable Tier";
        }
    }

    public class PresetPlan
    {
        public string ModeKey;
        public string ConsoleModel;
        public string Resolution;
        public bool AutoDldsr;
        public bool Ultrawide;
        public string Upscaler;
        public string UpscalerMode;
        public string DlssPreset;
        public string BaseFps;
        public string FrameGenerator;
        public string FrameGen;
        public int TargetFps;
        public string Reflex;
        public int SubrenderWorkers;
        public int ThinThreads;
        public int DstorageCacheGb;
        public int InflateCacheMb;
        public string TextureDetail;
        public string BvhQuality;
        public string SmallCull;
        public string LodScale;
        public string DrawScale;
        public string ShadowQuality;
        public string VolumetricsQuality;
        public string CrowdDensity;
        public string TrafficDensity;

        public string GetFormulaText(bool ar)
        {
            string upUpper = (Upscaler ?? "dlss").ToUpperInvariant();
            string modeTitle = (UpscalerMode == "native")
                ? (upUpper == "DLSS" ? "DLAA" : "Native")
                : CapitalizeWords(UpscalerMode ?? "quality");

            if (FrameGen == "off" || string.IsNullOrEmpty(FrameGen))
            {
                return ar
                    ? (BaseFps + " إطار صافي • " + upUpper + " " + modeTitle)
                    : (BaseFps + " Native • " + upUpper + " " + modeTitle);
            }
            string fgUpper = (FrameGenerator ?? Upscaler ?? "dlss").ToUpperInvariant();
            return ar
                ? (BaseFps + " أساسي × " + fgUpper + " " + FrameGen + " • " + modeTitle)
                : (BaseFps + " Base × " + fgUpper + " " + FrameGen + " • " + modeTitle);
        }

        private static string CapitalizeWords(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            string[] parts = s.Split(' ');
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length > 0)
                    parts[i] = char.ToUpperInvariant(parts[i][0]) + parts[i].Substring(1);
            }
            return string.Join(" ", parts);
        }
    }

    public static class FrdHardware
    {
        public static bool IsNvidiaAdapter()
        {
            return ProbeSystem().IsNvidia;
        }

        public static bool IsBuiltInProfile(string profile)
        {
            string name = profile ?? "";
            return name.Length == 0
                || name.StartsWith("FRD -", StringComparison.OrdinalIgnoreCase)
                || name.StartsWith("FRD •", StringComparison.OrdinalIgnoreCase);
        }

        public static GpuFamily ClassifyGpu(string gpuName, int vramGb)
        {
            string u = (gpuName ?? "").ToUpperInvariant();
            if (u.Contains("RTX 50") || u.Contains("RTX PRO 50") || u.Contains("RTX PRO 60") || u.Contains("BLACKWELL"))
                return GpuFamily.NvidiaRtx50;
            if (u.Contains("RTX 40") || u.Contains("RTX 4500") || u.Contains("RTX 5000 ADA") || u.Contains("RTX 6000 ADA") || u.Contains("ADA GENERATION"))
                return GpuFamily.NvidiaRtx40;
            if (u.Contains("RTX 30") || u.Contains("RTX 20") || u.Contains("RTX A2") || u.Contains("RTX A3") || u.Contains("RTX A4") || u.Contains("RTX A5") || u.Contains("RTX A6"))
                return GpuFamily.NvidiaRtx20_30;
            if (u.Contains("GTX ") || u.Contains("GEFORCE") || u.Contains("NVIDIA") || u.Contains("QUADRO") || u.Contains("TITAN"))
                return vramGb >= 6 ? GpuFamily.NvidiaGtx : GpuFamily.IntegratedOrEntry;

            if (u.Contains("RADEON RX ") || u.Contains("RADEON PRO W6") || u.Contains("RADEON PRO W7"))
                return vramGb >= 6 ? GpuFamily.AmdRdna : GpuFamily.IntegratedOrEntry;

            if (u.Contains("ARC A") || u.Contains("ARC B") || (u.Contains("INTEL") && u.Contains("ARC") && vramGb >= 6))
                return GpuFamily.IntelArc;

            if (vramGb >= 8 && u.Contains("RADEON"))
                return GpuFamily.AmdRdna;

            return GpuFamily.IntegratedOrEntry;
        }

        public static int InferFallbackVramGb(string gpuName)
        {
            string u = (gpuName ?? "").ToUpperInvariant();
            if (u.Contains("5090") || u.Contains("RTX PRO 6000")) return 32;
            if (u.Contains("4090") || u.Contains("3090") || u.Contains("7900 XTX")) return 24;
            if (u.Contains("7900 XT")) return 20;
            if (u.Contains("5080") || u.Contains("5070 TI") || u.Contains("4080") || u.Contains("4070 TI SUPER") || u.Contains("4060 TI 16") || u.Contains("5060 TI 16")
                || u.Contains("9070") || u.Contains("7800 XT") || u.Contains("7900 GRE") || u.Contains("6800") || u.Contains("6900") || u.Contains("6950") || u.Contains("A770"))
                return 16;
            if (u.Contains("5070") || u.Contains("4070") || u.Contains("3080 12") || u.Contains("3080 TI") || u.Contains("3060 12") || u.Contains("7700 XT") || u.Contains("6700 XT") || u.Contains("6750 XT") || u.Contains("B580"))
                return 12;
            if (u.Contains("3080") || u.Contains("6700") || u.Contains("B570")) return 10;
            if (u.Contains("RTX ") || u.Contains("RX 7600") || u.Contains("RX 6600") || u.Contains("RX 6650") || u.Contains("A750") || u.Contains("A580")) return 8;
            if (u.Contains("1660") || u.Contains("2060") || u.Contains("5600 XT")) return 6;
            return 4;
        }

        public static string ClassifyTier(DeviceSpec s)
        {
            if ((s.Family == GpuFamily.NvidiaRtx50 && s.VramGb >= 12)
                || (s.Family == GpuFamily.NvidiaRtx40 && s.VramGb >= 16)
                || (s.Family == GpuFamily.AmdRdna && s.VramGb >= 16 && s.CpuThreads >= 12))
                return "Ultra";

            if ((s.Family != GpuFamily.IntegratedOrEntry && s.VramGb >= 12)
                || ((s.Family == GpuFamily.NvidiaRtx50 || s.Family == GpuFamily.NvidiaRtx40) && s.VramGb >= 8))
                return "High";

            if (s.Family != GpuFamily.IntegratedOrEntry && s.VramGb >= 8)
                return "Mid";

            return "Entry";
        }

        public static DeviceSpec ProbeSystem()
        {
            DeviceSpec s = new DeviceSpec();
            s.CpuName = FrdNative.GetCpuName();
            s.CpuThreads = Math.Max(2, Environment.ProcessorCount);
            s.IsX3D = (s.CpuName ?? "").IndexOf("X3D", StringComparison.OrdinalIgnoreCase) >= 0;

            bool dual;
            int vramGb;
            string gpuName, gpuDriver, gpuSummary;
            FrdNative.ProbePrimaryGpu(out gpuName, out gpuDriver, out gpuSummary, out vramGb, out dual);
            s.GpuName = gpuName;
            s.GpuDriver = gpuDriver;
            s.GpuSummary = gpuSummary;
            s.HasDualGpu = dual;
            s.VramGb = vramGb > 0 ? vramGb : InferFallbackVramGb(gpuName);
            s.Family = ClassifyGpu(s.GpuName, s.VramGb);

            FrdNative.MEMORYSTATUSEX mem = new FrdNative.MEMORYSTATUSEX();
            FrdNative.GlobalMemoryStatusEx(mem);
            s.RamGb = Math.Max(4, (int)Math.Round(mem.ullTotalPhys / (1024.0 * 1024.0 * 1024.0)));
            s.CommitGb = Math.Max(s.RamGb, (int)Math.Round(mem.ullTotalPageFile / (1024.0 * 1024.0 * 1024.0)));

            FrdNative.DEVMODEW cur = FrdNative.GetCurrentDisplay();
            s.DisplayWidth = cur.dmPelsWidth >= 1024 ? cur.dmPelsWidth : 1920;
            s.DisplayHeight = cur.dmPelsHeight >= 720 ? cur.dmPelsHeight : 1080;
            s.RefreshHz = cur.dmDisplayFrequency >= 50 ? cur.dmDisplayFrequency : 60;
            s.IsUltrawide = ((double)s.DisplayWidth / (double)Math.Max(1u, s.DisplayHeight)) >= 2.05;

            FrdNative.DEVMODEW dldsrMode;
            s.HasDldsr1440 = s.IsNvidia
                && (s.DisplayWidth < 2560 || s.DisplayHeight < 1440)
                && FrdNative.FindDisplayMode(2560, 1440, s.RefreshHz, out dldsrMode);

            s.TierKey = ClassifyTier(s);
            return s;
        }

        public static PresetPlan ComputePlan(DeviceSpec s, string modeKey)
        {
            string mode = string.Equals(modeKey, "Silent", StringComparison.OrdinalIgnoreCase) ? "Silent"
                : (string.Equals(modeKey, "Peak", StringComparison.OrdinalIgnoreCase) ? "Peak" : "Smooth");

            PresetPlan p = new PresetPlan();
            p.ModeKey = mode;

            // 1. Upscaler vendor selection
            if (s.Family == GpuFamily.NvidiaRtx50 || s.Family == GpuFamily.NvidiaRtx40 || s.Family == GpuFamily.NvidiaRtx20_30)
            {
                p.Upscaler = "dlss";
                p.DlssPreset = "K";
                p.Reflex = "on";
            }
            else if (s.Family == GpuFamily.IntelArc
                && File.Exists(Path.Combine(FrdPaths.EngineRoot, @"xess\libxess.dll")))
            {
                p.Upscaler = "xess";
                p.DlssPreset = "default";
                p.Reflex = "off";
            }
            else
            {
                p.Upscaler = "fsr";
                p.DlssPreset = "default";
                p.Reflex = "off";
            }

            // 2. Output Resolution & DLDSR / Ultrawide pairing (snapped to engine-supported modes)
            uint outW = s.DisplayWidth;
            uint outH = s.DisplayHeight;
            p.AutoDldsr = false;

            if (s.VramGb < 8 && (outW > 1920 || outH > 1200))
            {
                if (s.Family == GpuFamily.IntegratedOrEntry && s.VramGb <= 4)
                {
                    outW = 1280; outH = (s.DisplayHeight * 16 == s.DisplayWidth * 10) ? 800u : 720u;
                }
                else
                {
                    outW = 1920; outH = (s.DisplayHeight * 16 == s.DisplayWidth * 10) ? 1200u : 1080u;
                }
            }
            else if (s.Family == GpuFamily.IntegratedOrEntry && s.VramGb <= 4 && outW > 1280)
            {
                outW = 1280; outH = (s.DisplayHeight * 16 == s.DisplayWidth * 10) ? 800u : 720u;
            }
            else if (s.HasDldsr1440 && s.VramGb >= 12 && mode != "Silent"
                && (s.Family == GpuFamily.NvidiaRtx50 || s.Family == GpuFamily.NvidiaRtx40))
            {
                outW = 2560;
                outH = 1440;
                p.AutoDldsr = true;
            }
            MatchSupportedResolution(ref outW, ref outH);
            p.Ultrawide = ((double)outW / (double)Math.Max(1u, outH)) >= 2.05;
            p.Resolution = outW + "x" + outH;

            // 3. Console model (Series X requires >=12GB discrete VRAM; Series S protects 6-10GB GPUs from VRAM stutter)
            bool canSeriesX = s.VramGb >= 12 && s.Family != GpuFamily.IntegratedOrEntry && s.Family != GpuFamily.NvidiaGtx;
            if (outW >= 3840 && s.VramGb < 16) canSeriesX = false; // 4K on 12GB stays smoother on Series S budget
            p.ConsoleModel = (canSeriesX && mode != "Silent") ? "series-x" : "series-s";

            // 4. Upscaler quality mode matched to pixel count + VRAM + preset mode
            long pixels = (long)outW * (long)outH;
            bool is4K = pixels >= (3200L * 1800L);
            bool isQhdOrUw = !is4K && pixels > (1920L * 1200L);

            if (s.Family == GpuFamily.IntegratedOrEntry)
            {
                p.UpscalerMode = (mode == "Smooth" && pixels <= 1280L * 800L) ? "balanced" : "performance";
            }
            else if (is4K)
            {
                if (s.VramGb >= 16)
                    p.UpscalerMode = (mode == "Smooth") ? "balanced" : "performance";
                else if (s.VramGb >= 12)
                    p.UpscalerMode = "performance";
                else
                    p.UpscalerMode = "ultra performance";
            }
            else if (isQhdOrUw)
            {
                if (s.VramGb >= 12)
                    p.UpscalerMode = (mode == "Silent") ? "balanced" : "quality";
                else
                    p.UpscalerMode = (mode == "Peak" || mode == "Silent") ? "performance" : "balanced";
            }
            else
            {
                // 1080p / 1200p: only >=16GB unmodded Ultra GPUs use native DLAA; 12GB GPUs use crisp DLSS/FSR Quality to prevent VRAM target pool exhaustion
                bool ultra16 = s.VramGb >= 16 && (s.Family == GpuFamily.NvidiaRtx50 || s.Family == GpuFamily.NvidiaRtx40 || s.Family == GpuFamily.AmdRdna) && !FrdMods.HasHeavyAssetMods();
                if (ultra16 && mode == "Smooth" && p.Upscaler == "dlss")
                    p.UpscalerMode = "native";
                else if (s.VramGb >= 8)
                    p.UpscalerMode = (mode == "Silent") ? "balanced" : "quality";
                else
                    p.UpscalerMode = "balanced";
            }

            // 5. Base FPS Cap + Frame Generation matched to Monitor Refresh Rate & GPU Architecture
            uint hz = s.RefreshHz;
            bool hasXessFg = File.Exists(Path.Combine(FrdPaths.EngineRoot, @"xess\libxess_fg.dll"));
            p.FrameGenerator = (p.Upscaler == "dlss") ? "dlss" : ((p.Upscaler == "xess" && hasXessFg) ? "xess" : "fsr");

            if (s.Family == GpuFamily.IntegratedOrEntry)
            {
                p.FrameGenerator = "fsr";
                if (mode == "Silent") { p.BaseFps = "30"; p.FrameGen = "off"; p.TargetFps = 30; }
                else if (mode == "Peak" && hz >= 60) { p.BaseFps = "30"; p.FrameGen = "2x"; p.TargetFps = 60; }
                else { p.BaseFps = "40"; p.FrameGen = "off"; p.TargetFps = 40; }
            }
            else if (hz < 90)
            {
                // 60Hz - 75Hz displays: target locked, tear-free 60 FPS without wasting GPU power above refresh rate
                if (mode == "Silent" && (s.Family == GpuFamily.NvidiaRtx50 || s.Family == GpuFamily.NvidiaRtx40))
                {
                    p.BaseFps = "30"; p.FrameGen = "2x"; p.TargetFps = 60;
                }
                else if (s.VramGb < 8 || (is4K && s.VramGb < 16))
                {
                    p.FrameGenerator = (s.Family == GpuFamily.NvidiaRtx50 || s.Family == GpuFamily.NvidiaRtx40) ? "dlss" : "fsr";
                    p.BaseFps = "30"; p.FrameGen = "2x"; p.TargetFps = 60;
                }
                else
                {
                    p.BaseFps = "60"; p.FrameGen = "off"; p.TargetFps = 60;
                }
            }
            else if (s.Family == GpuFamily.NvidiaRtx50)
            {
                // Blackwell RTX 50: Native DLSS 4 Multi-Frame Generation (2x / 3x / 4x)
                p.FrameGenerator = "dlss";
                if (mode == "Silent")
                {
                    p.BaseFps = "40";
                    p.FrameGen = (s.VramGb >= 10) ? "3x" : "2x";
                    p.TargetFps = (s.VramGb >= 10) ? 120 : 80;
                }
                else if (mode == "Peak")
                {
                    if (hz >= 175 && s.VramGb >= 16 && !is4K)
                    {
                        p.BaseFps = "60"; p.FrameGen = "3x"; p.TargetFps = 180;
                    }
                    else if (hz >= 155 && s.VramGb >= 10)
                    {
                        p.BaseFps = "40"; p.FrameGen = "4x"; p.TargetFps = 160;
                    }
                    else
                    {
                        p.BaseFps = "60"; p.FrameGen = "2x"; p.TargetFps = 120;
                    }
                }
                else
                {
                    // Smooth Balanced
                    if (is4K && s.VramGb <= 12) { p.BaseFps = "40"; p.FrameGen = "3x"; p.TargetFps = 120; }
                    else { p.BaseFps = "60"; p.FrameGen = "2x"; p.TargetFps = 120; }
                }
            }
            else if (s.Family == GpuFamily.NvidiaRtx40)
            {
                // Ada RTX 40: Native DLSS Frame Generation (2x)
                p.FrameGenerator = "dlss";
                if (mode == "Silent")
                {
                    p.BaseFps = "40"; p.FrameGen = "2x"; p.TargetFps = 80;
                }
                else if (mode == "Peak")
                {
                    p.BaseFps = (s.VramGb >= 10 || !isQhdOrUw) ? "60" : "40";
                    p.FrameGen = "2x";
                    p.TargetFps = int.Parse(p.BaseFps) * 2;
                }
                else
                {
                    p.BaseFps = (s.VramGb == 8 && (isQhdOrUw || is4K)) ? "40" : "60";
                    p.FrameGen = "2x";
                    p.TargetFps = int.Parse(p.BaseFps) * 2;
                }
            }
            else
            {
                // RTX 20/30, AMD Radeon RX 6000/7000/9000, Intel Arc, GTX
                p.FrameGenerator = (s.Family == GpuFamily.IntelArc && hasXessFg) ? "xess" : "fsr";
                bool vramAllowsFg = s.VramGb >= 10 || (!isQhdOrUw && !is4K && s.VramGb >= 8);

                if (mode == "Silent")
                {
                    if (s.VramGb >= 12) { p.BaseFps = "40"; p.FrameGen = "2x"; p.TargetFps = 80; }
                    else { p.BaseFps = "40"; p.FrameGen = "off"; p.TargetFps = 40; }
                }
                else if (mode == "Peak")
                {
                    if (vramAllowsFg)
                    {
                        p.BaseFps = (s.VramGb >= 12) ? "60" : "40";
                        p.FrameGen = "2x";
                        p.TargetFps = int.Parse(p.BaseFps) * 2;
                    }
                    else
                    {
                        p.BaseFps = "60"; p.FrameGen = "off"; p.TargetFps = 60;
                    }
                }
                else
                {
                    // Smooth: on >=12GB high-refresh use 60x2=120; on 8-10GB prefer pure low-latency 60 FPS without FG VRAM pressure
                    if (s.VramGb >= 12 && hz >= 110 && !is4K)
                    {
                        p.BaseFps = "60"; p.FrameGen = "2x"; p.TargetFps = 120;
                    }
                    else
                    {
                        p.BaseFps = "60"; p.FrameGen = "off"; p.TargetFps = 60;
                    }
                }
            }

            // 6. CPU worker & D3D12 translator thread scaling (0 = native 0.9.0 engine scheduler without extra thread contention)
            p.SubrenderWorkers = 0;
            p.ThinThreads = (s.CpuThreads >= 16) ? 4 : 2;

            // 7. System RAM & DirectStorage cache budgets
            if (s.RamGb >= 40) { p.DstorageCacheGb = 24; p.InflateCacheMb = 1536; }
            else if (s.RamGb >= 24) { p.DstorageCacheGb = 16; p.InflateCacheMb = 1024; }
            else { p.DstorageCacheGb = 8; p.InflateCacheMb = 512; }

            // 8. World detail, BVH, shadows, and city density tuned to VRAM + CPU + mode
            bool lowCpu = s.CpuThreads <= 8;
            bool heavyMods12Gb = s.VramGb <= 12 && FrdMods.HasHeavyAssetMods();
            if (s.TierKey == "Entry" || s.VramGb < 8)
            {
                p.TextureDetail = "2 levels down";
                p.BvhQuality = "low";
                p.SmallCull = "2";
                p.LodScale = "0.5";
                p.DrawScale = "70%";
                p.ShadowQuality = "low";
                p.VolumetricsQuality = "low";
                p.CrowdDensity = "50%";
                p.TrafficDensity = "50%";
            }
            else if (mode == "Silent" || s.VramGb <= 8)
            {
                p.TextureDetail = (s.VramGb >= 10 && !heavyMods12Gb) ? "full" : "1 level down";
                p.BvhQuality = "low";
                p.SmallCull = "2";
                p.LodScale = (mode == "Silent") ? "0.5" : "0.75";
                p.DrawScale = "80%";
                p.ShadowQuality = "low";
                p.VolumetricsQuality = "low";
                p.CrowdDensity = lowCpu ? "50%" : "65%";
                p.TrafficDensity = lowCpu ? "50%" : "65%";
            }
            else if (s.TierKey == "Ultra" && mode == "Peak" && !is4K)
            {
                p.TextureDetail = heavyMods12Gb ? "1 level down" : "full";
                p.BvhQuality = (s.VramGb >= 16) ? "high" : "medium";
                p.SmallCull = heavyMods12Gb ? "1" : "0.5";
                p.LodScale = heavyMods12Gb ? "0.75" : "1";
                p.DrawScale = heavyMods12Gb ? "90%" : "100%";
                p.ShadowQuality = "medium";
                p.VolumetricsQuality = "medium";
                p.CrowdDensity = lowCpu ? "75%" : (heavyMods12Gb ? "75%" : "90%");
                p.TrafficDensity = lowCpu ? "75%" : (heavyMods12Gb ? "75%" : "85%");
            }
            else
            {
                p.TextureDetail = heavyMods12Gb ? "1 level down" : "full";
                p.BvhQuality = "medium";
                p.SmallCull = "1";
                p.LodScale = "0.75";
                p.DrawScale = "90%";
                p.ShadowQuality = "low";
                p.VolumetricsQuality = "medium";
                p.CrowdDensity = lowCpu ? "65%" : "75%";
                p.TrafficDensity = lowCpu ? "65%" : "75%";
            }

            return p;
        }

        public static void ApplySmartPreset(FrdConfig cfg, DeviceSpec spec, string modeKey)
        {
            if (cfg == null) return;
            if (cfg.Settings == null) cfg.Settings = FrdConfig.CreateSmoothSettings();

            PresetPlan plan = ComputePlan(spec, modeKey);
            cfg.PresetMode = plan.ModeKey;
            cfg.HardwareStamp = spec.BuildStamp();

            string shortGpu = ShortGpuTag(spec.GpuName);
            string modeLabel = plan.ModeKey == "Silent" ? "Silent"
                : (plan.ModeKey == "Peak" ? "Peak" : "Smooth");
            cfg.ActiveProfile = string.Format("FRD • {0} ({1} {2} FPS)", shortGpu, modeLabel, plan.TargetFps);

            cfg.ConsoleModel = plan.ConsoleModel;
            cfg.Resolution = plan.Resolution;
            cfg.AutoDldsr = plan.AutoDldsr;
            cfg.Ultrawide = plan.Ultrawide;
            cfg.DlssPreset = plan.DlssPreset;
            cfg.SubrenderWorkers = plan.SubrenderWorkers;
            cfg.ThinThreads = plan.ThinThreads;
            cfg.DstorageCacheGb = plan.DstorageCacheGb;
            cfg.InflateCacheMb = plan.InflateCacheMb;
            bool usesMfg = plan.FrameGen == "3x" || plan.FrameGen == "4x" || spec.Family == GpuFamily.NvidiaRtx50;
            cfg.SmartCulling = true;
            cfg.AsyncCompute = !usesMfg;
            cfg.Vsync = false;
            cfg.AllowTearing = true;
            cfg.FramePacing = true;

            cfg.Settings["upscaler"] = plan.Upscaler;
            cfg.Settings["upscaler_mode"] = plan.UpscalerMode;
            cfg.Settings["upscaler_sharpening"] = "0.2";
            cfg.Settings["upscaler_sharpener"] = "rcas";
            cfg.Settings["frame_rate"] = plan.BaseFps;
            cfg.Settings["frame_pacing"] = "on";
            cfg.Settings["frame_generator"] = plan.FrameGenerator;
            cfg.Settings["frame_generation"] = plan.FrameGen;
            cfg.Settings["reflex"] = plan.Reflex;
            cfg.Settings["ray_reconstruction"] = "off";
            cfg.Settings["neural_rendering"] = "off";
            cfg.Settings["frame_warp"] = "off";
            cfg.Settings["texture_detail"] = plan.TextureDetail;
            cfg.Settings["anisotropic_filtering"] = (spec.TierKey == "Entry") ? "off" : "on";
            cfg.Settings["full_reflections"] = (spec.TierKey == "Ultra" && plan.ModeKey == "Peak" && spec.VramGb >= 16) ? "on" : "off";
            cfg.Settings["bvh_quality"] = plan.BvhQuality;
            cfg.Settings["small_cull_threshold"] = plan.SmallCull;
            cfg.Settings["lod_scale"] = plan.LodScale;
            cfg.Settings["grass_lod"] = plan.LodScale;
            cfg.Settings["draw_scale"] = plan.DrawScale;
            cfg.Settings["local_shadow_quality"] = plan.ShadowQuality;
            cfg.Settings["directional_shadow_quality"] = plan.ShadowQuality;
            cfg.Settings["volumetrics_quality"] = plan.VolumetricsQuality;
            cfg.Settings["crowd_density"] = plan.CrowdDensity;
            cfg.Settings["traffic_density"] = plan.TrafficDensity;
            cfg.Settings["motion_blur"] = "off";
            cfg.Settings["heat_haze"] = "off";
            cfg.Settings["rain_fix"] = cfg.RainFix ? "on" : "off";
            cfg.Settings["async_compute_enabled"] = cfg.AsyncCompute ? "on" : "off";
            string autoTier = (spec.VramGb >= 16 && spec.DisplayHeight >= 1440) ? "ultra-4k"
                : (spec.VramGb >= 10 ? "ultra-2k" : (spec.VramGb >= 8 ? "crisp-hd" : "performance"));
            ApplyRealClarityTier(cfg, spec, autoTier, false);
        }

        public static void ApplyRealClarityTier(FrdConfig cfg, DeviceSpec spec, string tier, bool overrideResolution)
        {
            if (cfg == null) return;
            if (cfg.Settings == null) cfg.Settings = FrdConfig.CreateSmoothSettings();
            string t = string.IsNullOrWhiteSpace(tier) ? "ultra-2k" : tier.Trim().ToLowerInvariant();
            cfg.ClarityTier = t;
            cfg.FourKUiPlane = true;
            cfg.NoLetterbox = true;
            cfg.ShadowSmoothing = true;

            if (t == "ultra-4k")
            {
                if (overrideResolution) cfg.Resolution = "3840x2160";
                cfg.SharpFocusNoDof = true;
                cfg.Settings["upscaler_mode"] = (spec != null && spec.VramGb >= 16) ? "quality" : "balanced";
                cfg.Settings["upscaler_sharpening"] = "0.4";
                cfg.Settings["upscaler_sharpener"] = "rcas";
                cfg.Settings["texture_detail"] = "full";
                cfg.Settings["texture_sharpness"] = "sharp";
                cfg.Settings["manual_mip_bias"] = "-1";
                cfg.Settings["tex_lod_scale_global"] = "2";
                cfg.Settings["tex_lod_scale_buildings"] = "2";
                cfg.Settings["tex_lod_scale_hd"] = "2";
                cfg.Settings["max_tex_upgrades_per_frame"] = "40";
                cfg.Settings["texture_streaming_quality"] = "ultra";
                cfg.Settings["ped_max_texture_quality"] = "ultra";
                cfg.Settings["weapon_max_texture_quality"] = "ultra";
                cfg.Settings["decal_quality"] = "ultra";
                cfg.Settings["pom_quality"] = "ultra";
                cfg.Settings["draw_scale"] = "100%";
                cfg.Settings["lod_scale"] = "1";
                cfg.Settings["grass_lod"] = "1";
                cfg.Settings["color_filter"] = "50%";
            }
            else if (t == "ultra-2k")
            {
                if (overrideResolution || (spec != null && spec.VramGb >= 10 && cfg.Resolution == "1920x1080"))
                    cfg.Resolution = (spec != null && spec.IsUltrawide) ? "3440x1440" : "2560x1440";
                cfg.SharpFocusNoDof = true;
                cfg.Settings["upscaler_mode"] = "ultra quality";
                cfg.Settings["upscaler_sharpening"] = "0.35";
                cfg.Settings["upscaler_sharpener"] = "rcas";
                cfg.Settings["texture_detail"] = "full";
                cfg.Settings["texture_sharpness"] = "sharp";
                cfg.Settings["manual_mip_bias"] = "-0.5";
                cfg.Settings["tex_lod_scale_global"] = "2";
                cfg.Settings["tex_lod_scale_buildings"] = "2";
                cfg.Settings["tex_lod_scale_hd"] = "2";
                cfg.Settings["max_tex_upgrades_per_frame"] = "40";
                cfg.Settings["texture_streaming_quality"] = "ultra";
                cfg.Settings["ped_max_texture_quality"] = "ultra";
                cfg.Settings["weapon_max_texture_quality"] = "ultra";
                cfg.Settings["decal_quality"] = "ultra";
                cfg.Settings["pom_quality"] = "high";
                cfg.Settings["draw_scale"] = "100%";
                cfg.Settings["lod_scale"] = "1";
                cfg.Settings["grass_lod"] = "1";
                cfg.Settings["color_filter"] = "50%";
            }
            else if (t == "crisp-hd")
            {
                if (overrideResolution && spec != null && spec.DisplayWidth >= 1280)
                {
                    uint mw = spec.DisplayWidth, mh = spec.DisplayHeight;
                    MatchSupportedResolution(ref mw, ref mh);
                    cfg.Resolution = mw + "x" + mh;
                }
                cfg.SharpFocusNoDof = true;
                cfg.Settings["upscaler_mode"] = "ultra quality";
                cfg.Settings["upscaler_sharpening"] = "0.3";
                cfg.Settings["upscaler_sharpener"] = "rcas";
                cfg.Settings["texture_detail"] = (spec == null || spec.VramGb >= 8) ? "full" : "1 level down";
                cfg.Settings["texture_sharpness"] = "sharp";
                cfg.Settings["manual_mip_bias"] = "-0.5";
                cfg.Settings["tex_lod_scale_global"] = "1.5";
                cfg.Settings["tex_lod_scale_buildings"] = "1.5";
                cfg.Settings["tex_lod_scale_hd"] = "1.5";
                cfg.Settings["max_tex_upgrades_per_frame"] = "20";
                cfg.Settings["texture_streaming_quality"] = "high";
                cfg.Settings["color_filter"] = "50%";
            }
            else
            {
                cfg.SharpFocusNoDof = false;
                cfg.Settings["upscaler_mode"] = "balanced";
                cfg.Settings["upscaler_sharpening"] = "0.2";
                cfg.Settings["manual_mip_bias"] = "0";
                cfg.Settings["tex_lod_scale_global"] = "1";
                cfg.Settings["max_tex_upgrades_per_frame"] = "10";
            }

            cfg.Settings["depth_of_field"] = cfg.SharpFocusNoDof ? "off" : "on";
            cfg.Settings["vignette"] = cfg.SharpFocusNoDof ? "off" : "on";
            cfg.Settings["aim_vignette"] = cfg.SharpFocusNoDof ? "off" : "on";
            cfg.Settings["anisotropic_filtering"] = "on";
            cfg.Settings["motion_blur"] = "off";
            cfg.Settings["heat_haze"] = "off";
        }

        public static readonly uint[][] SupportedResolutions = new uint[][]
        {
            new uint[] { 3840, 2400 },
            new uint[] { 3840, 2160 },
            new uint[] { 3440, 1440 },
            new uint[] { 2560, 1600 },
            new uint[] { 2560, 1440 },
            new uint[] { 1920, 1200 },
            new uint[] { 1920, 1080 },
            new uint[] { 1680, 1050 },
            new uint[] { 1664, 936 },
            new uint[] { 1280, 800 },
            new uint[] { 1280, 720 }
        };

        public static void MatchSupportedResolution(ref uint w, ref uint h)
        {
            for (int i = 0; i < SupportedResolutions.Length; i++)
            {
                if (SupportedResolutions[i][0] == w && SupportedResolutions[i][1] == h)
                    return;
            }
            double targetAspect = (double)w / (double)Math.Max(1u, h);
            uint bestW = 1920, bestH = 1080;
            double bestScore = double.MaxValue;
            for (int i = 0; i < SupportedResolutions.Length; i++)
            {
                uint cw = SupportedResolutions[i][0];
                uint ch = SupportedResolutions[i][1];
                if (cw > w + 64 || ch > h + 64) continue;
                double aspect = (double)cw / (double)ch;
                double aspectDiff = Math.Abs(aspect - targetAspect);
                double sizeDiff = Math.Abs((double)(w * h) - (double)(cw * ch)) / Math.Max(1.0, (double)(w * h));
                double score = (aspectDiff * 4.0) + sizeDiff;
                if (score < bestScore)
                {
                    bestScore = score;
                    bestW = cw;
                    bestH = ch;
                }
            }
            w = bestW;
            h = bestH;
        }

        private static string ShortGpuTag(string gpu)
        {
            string s = (gpu ?? "GPU").Trim();
            s = s.Replace("NVIDIA GeForce ", "").Replace("AMD Radeon(TM) ", "Radeon ").Replace("AMD Radeon ", "Radeon ").Replace("Intel(R) ", "Intel ");
            return s;
        }
    }

    public static class FrdPaths
    {
        public static readonly string AppRoot = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\', '/');
        public static readonly string EngineRoot = Path.Combine(AppRoot, "Engine");
        public static readonly string CoreExe = Path.Combine(EngineRoot, "FRD-Core.exe");
        public static readonly string ConfigJson = Path.Combine(EngineRoot, "frd-config.json");
        public static readonly string DataDir = Path.Combine(EngineRoot, "data");
        public static readonly string TitleDataDir = Path.Combine(DataDir, "7952987A");
        public static readonly string SettingsIni = Path.Combine(TitleDataDir, "settings.ini");
        public static readonly string SavesDir = Path.Combine(TitleDataDir, "saves");
        public static readonly string StorageDir = Path.Combine(TitleDataDir, "storage");
        public static readonly string TempDir = Path.Combine(TitleDataDir, "temp");
        public static readonly string CrashesLog = Path.Combine(TitleDataDir, "crashes.log");
        public static readonly string SaveBackupsDir = Path.Combine(EngineRoot, "save-backups");
        public static readonly string BindingsIni = Path.Combine(DataDir, "bindings.ini");
        public static readonly string CacheDir = Path.Combine(EngineRoot, "cache");
        public static readonly string ShaderReplaceDir = Path.Combine(EngineRoot, "shader-replace");
        public static readonly string ModsDir = Path.Combine(EngineRoot, "mods");
        public static readonly string DisabledModsDir = Path.Combine(ModsDir, "disabled");
        public static readonly string ModLibraryDir = Path.Combine(EngineRoot, "mod-library");
        public static readonly string CoreModBackupDir = Path.Combine(ModLibraryDir, ".core-backup");
        public static readonly string PluginsDir = Path.Combine(EngineRoot, "plugins");
        public static readonly string DisabledPluginsDir = Path.Combine(PluginsDir, "disabled");
        public static readonly string ProfilesJsonDir = Path.Combine(EngineRoot, "profiles");
        public static readonly string NativeDir = Path.Combine(EngineRoot, "native");
        public static readonly string ScriptsDir = Path.Combine(EngineRoot, "scripts");
        public static readonly string DisabledScriptsDir = Path.Combine(ScriptsDir, "disabled");
        public static readonly string StarterSavesZip = Path.Combine(EngineRoot, @"starter-saves\starter-saves.zip");
        public static readonly string ProfilesDir = Path.Combine(AppRoot, "Profiles");
        public static readonly string ReportsDir = Path.Combine(AppRoot, "Reports");

        public static void EnsureDirectories()
        {
            Directory.CreateDirectory(EngineRoot);
            Directory.CreateDirectory(TitleDataDir);
            Directory.CreateDirectory(SavesDir);
            Directory.CreateDirectory(StorageDir);
            Directory.CreateDirectory(TempDir);
            Directory.CreateDirectory(SaveBackupsDir);
            Directory.CreateDirectory(Path.Combine(CacheDir, "shaders"));
            Directory.CreateDirectory(Path.Combine(CacheDir, "images"));
            Directory.CreateDirectory(Path.Combine(CacheDir, "dstorage"));
            Directory.CreateDirectory(ModsDir);
            Directory.CreateDirectory(DisabledModsDir);
            Directory.CreateDirectory(ModLibraryDir);
            Directory.CreateDirectory(CoreModBackupDir);
            Directory.CreateDirectory(PluginsDir);
            Directory.CreateDirectory(DisabledPluginsDir);
            Directory.CreateDirectory(ScriptsDir);
            Directory.CreateDirectory(DisabledScriptsDir);
            Directory.CreateDirectory(ProfilesDir);
            Directory.CreateDirectory(ReportsDir);
        }
    }

    public static class FrdStorage
    {
        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);
        private static readonly object SaveLock = new object();
        public static long LastSelfWriteUtcTicks;

        public static void WriteFileAtomic(string path, string content)
        {
            string clean = (content ?? "").Replace("\0", "");
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            try
            {
                if (File.Exists(path))
                {
                    FileAttributes attr = File.GetAttributes(path);
                    if ((attr & FileAttributes.ReadOnly) != 0)
                        File.SetAttributes(path, attr & ~FileAttributes.ReadOnly);
                }
            }
            catch { }

            string tmp = path + ".frd-" + Guid.NewGuid().ToString("N").Substring(0, 8) + ".tmp";
            File.WriteAllText(tmp, clean, Utf8NoBom);
            for (int attempt = 0; attempt < 6; attempt++)
            {
                try
                {
                    File.Copy(tmp, path, true);
                    try { File.Delete(tmp); } catch { }
                    return;
                }
                catch
                {
                    if (attempt == 5)
                    {
                        try { File.Delete(tmp); } catch { }
                        throw;
                    }
                    Thread.Sleep(45);
                }
            }
        }

        public static bool SyncFromEngineIni(FrdConfig cfg)
        {
            if (cfg == null || !File.Exists(FrdPaths.SettingsIni)) return false;
            if (cfg.Settings == null) cfg.Settings = FrdConfig.CreateSmoothSettings();
            bool changed = false;
            try
            {
                string rawText = File.ReadAllText(FrdPaths.SettingsIni, Encoding.UTF8).Replace("\0", "");
                string[] lines = rawText.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None);
                foreach (string raw in lines)
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith(";") || line.StartsWith("#") || line.StartsWith("["))
                        continue;
                    int eq = line.IndexOf('=');
                    if (eq > 0)
                    {
                        string k = line.Substring(0, eq).Trim();
                        string v = line.Substring(eq + 1).Trim();
                        int comment = v.IndexOf(';');
                        if (comment >= 0) v = v.Substring(0, comment).Trim();
                        if (k.Length > 0 && v.Length > 0)
                        {
                            string oldVal;
                            if (!cfg.Settings.TryGetValue(k, out oldVal) || !string.Equals(oldVal, v, StringComparison.OrdinalIgnoreCase))
                            {
                                cfg.Settings[k] = v;
                                changed = true;
                            }
                        }
                    }
                }
                string fp;
                if (cfg.Settings.TryGetValue("frame_pacing", out fp))
                    cfg.FramePacing = !string.Equals(fp, "off", StringComparison.OrdinalIgnoreCase);
                string rf;
                if (cfg.Settings.TryGetValue("rain_fix", out rf) && !string.Equals(rf, "default", StringComparison.OrdinalIgnoreCase))
                    cfg.RainFix = !string.Equals(rf, "off", StringComparison.OrdinalIgnoreCase);
                string ac;
                if (cfg.Settings.TryGetValue("async_compute_enabled", out ac))
                    cfg.AsyncCompute = !string.Equals(ac, "off", StringComparison.OrdinalIgnoreCase);
            }
            catch { }
            return changed;
        }

        public static FrdConfig Load()
        {
            FrdPaths.EnsureDirectories();
            FrdConfig cfg = new FrdConfig();
            if (File.Exists(FrdPaths.ConfigJson))
            {
                try
                {
                    string json = File.ReadAllText(FrdPaths.ConfigJson, Encoding.UTF8);
                    JavaScriptSerializer ser = new JavaScriptSerializer();
                    FrdConfig loaded = ser.Deserialize<FrdConfig>(json);
                    if (loaded != null)
                    {
                        if (loaded.Settings == null || loaded.Settings.Count == 0)
                            loaded.Settings = FrdConfig.CreateSmoothSettings();
                        if (json.IndexOf("\"FramePacing\"", StringComparison.OrdinalIgnoreCase) < 0)
                            loaded.FramePacing = true;
                        if (json.IndexOf("\"UnlockAddons\"", StringComparison.OrdinalIgnoreCase) < 0)
                            loaded.UnlockAddons = true;
                        if (json.IndexOf("\"WeatherFix\"", StringComparison.OrdinalIgnoreCase) < 0)
                            loaded.WeatherFix = true;
                        if (json.IndexOf("\"ResizableBar\"", StringComparison.OrdinalIgnoreCase) < 0)
                            loaded.ResizableBar = true;
                        if (json.IndexOf("\"FourKUiPlane\"", StringComparison.OrdinalIgnoreCase) < 0)
                            loaded.FourKUiPlane = true;
                        if (json.IndexOf("\"ArabicRtlLayout\"", StringComparison.OrdinalIgnoreCase) < 0)
                            loaded.ArabicRtlLayout = true;
                        if (json.IndexOf("\"NoLetterbox\"", StringComparison.OrdinalIgnoreCase) < 0)
                            loaded.NoLetterbox = true;
                        if (json.IndexOf("\"ShadowSmoothing\"", StringComparison.OrdinalIgnoreCase) < 0)
                            loaded.ShadowSmoothing = true;
                        if (json.IndexOf("\"SharpFocusNoDof\"", StringComparison.OrdinalIgnoreCase) < 0)
                            loaded.SharpFocusNoDof = true;
                        if (string.IsNullOrWhiteSpace(loaded.ClarityTier))
                            loaded.ClarityTier = "ultra-2k";
                        if (string.IsNullOrWhiteSpace(loaded.RendererMode))
                            loaded.RendererMode = "compatibility";
                        if (string.IsNullOrWhiteSpace(loaded.UiLanguage))
                            loaded.UiLanguage = "ar";
                        else
                            loaded.UiLanguage = loaded.UiLanguage.Trim().ToLowerInvariant() == "en" ? "en" : "ar";
                        cfg = loaded;
                    }
                }
                catch { }
            }
            if (File.Exists(FrdPaths.SettingsIni))
            {
                SyncFromEngineIni(cfg);
            }
            else
            {
                Save(cfg);
            }
            DeviceSpec currentSpec = FrdHardware.ProbeSystem();
            string currentStamp = currentSpec.BuildStamp();
            if (string.IsNullOrWhiteSpace(cfg.PresetMode))
            {
                string ap = cfg.ActiveProfile ?? "";
                cfg.PresetMode = ap.IndexOf("Silent", StringComparison.OrdinalIgnoreCase) >= 0 ? "Silent"
                    : ((ap.IndexOf("Peak", StringComparison.OrdinalIgnoreCase) >= 0 || ap.IndexOf("160", StringComparison.OrdinalIgnoreCase) >= 0) ? "Peak" : "Smooth");
            }
            if (!string.Equals(cfg.HardwareStamp, currentStamp, StringComparison.OrdinalIgnoreCase))
            {
                FrdHardware.ApplySmartPreset(cfg, currentSpec, cfg.PresetMode);
                Save(cfg);
            }
            EnsureDefaultBindings();
            try { FrdSaves.InjectStarterSaves(true); } catch { }
            return cfg;
        }

        public static void Save(FrdConfig cfg)
        {
            if (cfg == null) return;
            lock (SaveLock)
            {
                FrdPaths.EnsureDirectories();
                if (cfg.Settings == null) cfg.Settings = FrdConfig.CreateSmoothSettings();
                cfg.Settings["frame_pacing"] = cfg.FramePacing ? "on" : "off";
                cfg.Settings["rain_fix"] = cfg.RainFix ? "on" : "off";
                cfg.Settings["async_compute_enabled"] = cfg.AsyncCompute ? "on" : "off";

                LastSelfWriteUtcTicks = DateTime.UtcNow.Ticks;

                JavaScriptSerializer ser = new JavaScriptSerializer();
                string json = ser.Serialize(cfg);
                WriteFileAtomic(FrdPaths.ConfigJson, FormatJson(json) + "\r\n");

                StringBuilder ini = new StringBuilder();
                ini.AppendLine("; ===================================================================");
                ini.AppendLine("; FRD Engine Live Settings — Hot-Reloaded by FRD-Core.exe 1.1.6");
                ini.AppendLine("; Active Profile: " + cfg.ActiveProfile);
                ini.AppendLine("; ===================================================================");
                ini.AppendLine("[picture]");

                HashSet<string> untestedSectionKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "bvh_quality", "small_cull_threshold", "lod_scale", "grass_lod",
                    "local_shadow_quality", "directional_shadow_quality", "volumetrics_quality",
                    "async_compute_enabled", "manual_mip_bias", "tex_lod_scale_global",
                    "tex_lod_scale_buildings", "tex_lod_scale_hd", "max_tex_upgrades_per_frame",
                    "texture_streaming_quality", "ped_max_texture_quality", "weapon_max_texture_quality",
                    "decal_quality", "pom_quality"
                };

                foreach (KeyValuePair<string, string> kv in cfg.Settings)
                {
                    if (!string.Equals(kv.Key, "resolution", StringComparison.OrdinalIgnoreCase)
                        && !untestedSectionKeys.Contains(kv.Key)
                        && !string.IsNullOrWhiteSpace(kv.Key)
                        && !string.IsNullOrWhiteSpace(kv.Value))
                    {
                        ini.AppendLine(kv.Key.Trim() + " = " + kv.Value.Trim());
                    }
                }
                ini.AppendLine();
                ini.AppendLine("[untested]");
                foreach (KeyValuePair<string, string> kv in cfg.Settings)
                {
                    if (untestedSectionKeys.Contains(kv.Key)
                        && !string.IsNullOrWhiteSpace(kv.Key)
                        && !string.IsNullOrWhiteSpace(kv.Value))
                    {
                        ini.AppendLine(kv.Key.Trim() + " = " + kv.Value.Trim());
                    }
                }
                LastSelfWriteUtcTicks = DateTime.UtcNow.Ticks;
                WriteFileAtomic(FrdPaths.SettingsIni, ini.ToString());
                LastSelfWriteUtcTicks = DateTime.UtcNow.Ticks;
            }
        }

        private static void EnsureDefaultBindings()
        {
            if (File.Exists(FrdPaths.BindingsIni))
            {
                try
                {
                    string text = File.ReadAllText(FrdPaths.BindingsIni, Encoding.UTF8);
                    if (text.IndexOf("; FRD Mouse & Keyboard Controls Configuration", StringComparison.OrdinalIgnoreCase) < 0)
                        return;
                    string[] lines = text.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None);
                    bool changed = false;
                    for (int i = 0; i < lines.Length; i++)
                    {
                        int equals = lines[i].IndexOf('=');
                        if (equals <= 0 || !lines[i].Substring(0, equals).Trim().Equals("AimSensitivity", StringComparison.OrdinalIgnoreCase))
                            continue;
                        if (lines[i].Substring(equals + 1).Trim().Equals("1.0", StringComparison.Ordinal))
                        {
                            lines[i] = "AimSensitivity = 0.0015";
                            changed = true;
                        }
                    }
                    if (changed)
                        File.WriteAllText(FrdPaths.BindingsIni, string.Join(Environment.NewLine, lines), Utf8NoBom);
                }
                catch { }
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("# FRD keyboard and mouse controls. Save to reload while playing.");
            sb.AppendLine("# Restart to change Enabled, NativeAim, MenuMouse or prompt icons.");
            sb.AppendLine("Sensitivity = 0.135");
            sb.AppendLine("NativeAim = 1");
            sb.AppendLine("AimSensitivity = 0.0015");
            sb.AppendLine("InvertY = 0");
            sb.AppendLine("MenuMouse = 1");
            sb.AppendLine("Prompts = auto");
            sb.AppendLine("AutoPadLayout = 1");
            sb.AppendLine("KeyboardDriving = 1");
            sb.AppendLine("VehicleAutoCenter = auto");
            sb.AppendLine("NativeActions = 1");
            sb.AppendLine("WheelWeaponSwitch = 1");
            sb.AppendLine("Headlights = H");
            sb.AppendLine("QuickThrow = G");
            sb.AppendLine("SwitchShoulder = X");
            sb.AppendLine("Dive = Ctrl");
            sb.AppendLine("VehicleAim = Mouse2");
            sb.AppendLine("Horn = N");
            sb.AppendLine("Handbrake = Space");
            sb.AppendLine("AircraftYawLeft = Q");
            sb.AppendLine("AircraftYawRight = E");
            sb.AppendLine("AircraftPitchForward = Shift");
            sb.AppendLine("AircraftPitchBack = Ctrl");
            sb.AppendLine("AircraftGear = G");
            sb.AppendLine("Focus = CapsLock, Mouse4");
            sb.AppendLine("RightStickMouse = Alt");
            sb.AppendLine("MoveUp = W");
            sb.AppendLine("MoveDown = S");
            sb.AppendLine("MoveLeft = A");
            sb.AppendLine("MoveRight = D");
            sb.AppendLine("Sprint = none");
            sb.AppendLine("SprintMode = tap");
            sb.AppendLine("RT = Mouse1");
            sb.AppendLine("LT = Mouse2");
            sb.AppendLine("A = Shift, Enter");
            sb.AppendLine("B = R, Backspace");
            sb.AppendLine("X = Space, X");
            sb.AppendLine("Y = F");
            sb.AppendLine("LB = Tab");
            sb.AppendLine("RB = Q, Mouse5");
            sb.AppendLine("LS = Ctrl");
            sb.AppendLine("RS = C, Mouse3");
            sb.AppendLine("Menu = Esc");
            sb.AppendLine("View = V");
            sb.AppendLine("DpadUp = Up");
            sb.AppendLine("DpadDown = Down");
            sb.AppendLine("DpadLeft = Left");
            sb.AppendLine("DpadRight = E, Right");
            sb.AppendLine("LookUp = I");
            sb.AppendLine("LookDown = K");
            sb.AppendLine("LookLeft = J");
            sb.AppendLine("LookRight = L");
            File.WriteAllText(FrdPaths.BindingsIni, sb.ToString(), Utf8NoBom);
        }

        private static string FormatJson(string json)
        {
            StringBuilder sb = new StringBuilder();
            int indent = 0;
            bool inQuotes = false;
            for (int i = 0; i < json.Length; i++)
            {
                char ch = json[i];
                if (ch == '"' && (i == 0 || json[i - 1] != '\\'))
                {
                    inQuotes = !inQuotes;
                    sb.Append(ch);
                }
                else if (!inQuotes)
                {
                    if (ch == '{' || ch == '[')
                    {
                        sb.Append(ch);
                        sb.Append("\r\n");
                        indent++;
                        sb.Append(new string(' ', indent * 2));
                    }
                    else if (ch == '}' || ch == ']')
                    {
                        sb.Append("\r\n");
                        indent = Math.Max(0, indent - 1);
                        sb.Append(new string(' ', indent * 2));
                        sb.Append(ch);
                    }
                    else if (ch == ',')
                    {
                        sb.Append(ch);
                        sb.Append("\r\n");
                        sb.Append(new string(' ', indent * 2));
                    }
                    else if (ch == ':')
                    {
                        sb.Append(": ");
                    }
                    else
                    {
                        sb.Append(ch);
                    }
                }
                else
                {
                    sb.Append(ch);
                }
            }
            return sb.ToString();
        }
    }

    public static class FrdNative
    {
        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern bool PostMessageW(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        private const uint WM_CLOSE = 0x0010;

        public static int CloseProcessWindowsGracefully(int targetPid)
        {
            if (targetPid <= 0) return 0;
            int count = 0;
            try
            {
                EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
                {
                    uint wndPid;
                    GetWindowThreadProcessId(hWnd, out wndPid);
                    if ((int)wndPid == targetPid)
                    {
                        PostMessageW(hWnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                        count++;
                    }
                    return true;
                }, IntPtr.Zero);
            }
            catch { }
            return count;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct DEVMODEW
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmDeviceName;
            public ushort dmSpecVersion;
            public ushort dmDriverVersion;
            public ushort dmSize;
            public ushort dmDriverExtra;
            public uint dmFields;
            public int dmPositionX;
            public int dmPositionY;
            public uint dmDisplayOrientation;
            public uint dmDisplayFixedOutput;
            public short dmColor;
            public short dmDuplex;
            public short dmYResolution;
            public short dmTTOption;
            public short dmCollate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmFormName;
            public ushort dmLogPixels;
            public uint dmBitsPerPel;
            public uint dmPelsWidth;
            public uint dmPelsHeight;
            public uint dmDisplayFlags;
            public uint dmDisplayFrequency;
            public uint dmICMMethod;
            public uint dmICMIntent;
            public uint dmMediaType;
            public uint dmDitherType;
            public uint dmReserved1;
            public uint dmReserved2;
            public uint dmPanningWidth;
            public uint dmPanningHeight;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public class MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
            public MEMORYSTATUSEX()
            {
                this.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            }
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern bool EnumDisplaySettingsW(string lpszDeviceName, int iModeNum, ref DEVMODEW lpDevMode);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int ChangeDisplaySettingsExW(string lpszDeviceName, ref DEVMODEW lpDevMode, IntPtr hwnd, uint dwflags, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        public const int ENUM_CURRENT_SETTINGS = -1;
        public const uint DM_PELSWIDTH = 0x00080000;
        public const uint DM_PELSHEIGHT = 0x00100000;
        public const uint DM_DISPLAYFREQUENCY = 0x00400000;
        public const uint CDS_FULLSCREEN = 0x00000004;

        public static DEVMODEW GetCurrentDisplay()
        {
            DEVMODEW dm = new DEVMODEW();
            dm.dmSize = (ushort)Marshal.SizeOf(typeof(DEVMODEW));
            EnumDisplaySettingsW(null, ENUM_CURRENT_SETTINGS, ref dm);
            return dm;
        }

        public static bool FindDisplayMode(uint width, uint height, uint preferredHz, out DEVMODEW best)
        {
            best = new DEVMODEW();
            best.dmSize = (ushort)Marshal.SizeOf(typeof(DEVMODEW));
            DEVMODEW probe = new DEVMODEW();
            probe.dmSize = (ushort)Marshal.SizeOf(typeof(DEVMODEW));
            bool found = false;
            int idx = 0;
            while (EnumDisplaySettingsW(null, idx++, ref probe))
            {
                if (probe.dmPelsWidth == width && probe.dmPelsHeight == height && probe.dmBitsPerPel >= 32)
                {
                    if (!found ||
                        (probe.dmDisplayFrequency == preferredHz && best.dmDisplayFrequency != preferredHz) ||
                        (best.dmDisplayFrequency != preferredHz && probe.dmDisplayFrequency > best.dmDisplayFrequency))
                    {
                        best = probe;
                        found = true;
                    }
                }
            }
            return found;
        }

        public static bool ApplyDisplayMode(DEVMODEW mode)
        {
            mode.dmFields = DM_PELSWIDTH | DM_PELSHEIGHT | DM_DISPLAYFREQUENCY;
            return ChangeDisplaySettingsExW(null, ref mode, IntPtr.Zero, CDS_FULLSCREEN, IntPtr.Zero) == 0;
        }

        public static string GetCpuName()
        {
            try
            {
                using (RegistryKey k = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0"))
                {
                    if (k != null)
                    {
                        object v = k.GetValue("ProcessorNameString");
                        if (v != null) return v.ToString().Trim();
                    }
                }
            }
            catch { }
            return "x86-64 Processor (" + Environment.ProcessorCount + " Threads)";
        }

        public static string GetGpuSummary(out bool hasDualGpu)
        {
            string name, drv, summary;
            int vram;
            ProbePrimaryGpu(out name, out drv, out summary, out vram, out hasDualGpu);
            return summary;
        }

        private static long ReadRegistryVramBytes(RegistryKey gk)
        {
            if (gk == null) return 0;
            string[] keys = new string[] { "HardwareInformation.qwMemorySize", "HardwareInformation.MemorySize" };
            for (int i = 0; i < keys.Length; i++)
            {
                try
                {
                    object val = gk.GetValue(keys[i]);
                    if (val == null) continue;
                    if (val is long) return (long)val;
                    if (val is int) return (uint)(int)val;
                    byte[] bytes = val as byte[];
                    if (bytes != null)
                    {
                        if (bytes.Length >= 8) return BitConverter.ToInt64(bytes, 0);
                        if (bytes.Length >= 4) return BitConverter.ToUInt32(bytes, 0);
                    }
                }
                catch { }
            }
            return 0;
        }

        private static int ScoreGpuAdapter(string desc, long vramBytes)
        {
            string u = (desc ?? "").ToUpperInvariant();
            if (u.Contains("BASIC DISPLAY") || u.Contains("BASIC RENDER") || u.Contains("PARSEC") || u.Contains("VIRTUAL") || u.Contains("REMOTE"))
                return -100;

            int vramMb = (int)(vramBytes / (1024L * 1024L));
            int score = Math.Min(64000, Math.Max(0, vramMb));
            if (u.Contains("RTX 50") || u.Contains("RTX 40") || u.Contains("RTX 30") || u.Contains("RTX 20") || u.Contains("RTX "))
                score += 100000;
            else if (u.Contains("RADEON RX ") || u.Contains("RADEON PRO "))
                score += 95000;
            else if (u.Contains("ARC A") || u.Contains("ARC B"))
                score += 90000;
            else if (u.Contains("GTX ") || u.Contains("GEFORCE"))
                score += 80000;
            return score;
        }

        public static void ProbePrimaryGpu(out string gpuName, out string driverFormatted, out string summary, out int vramGb, out bool hasDualGpu)
        {
            gpuName = "Direct3D 12 GPU";
            driverFormatted = "";
            summary = "Direct3D 12 GPU";
            vramGb = 0;
            hasDualGpu = false;

            int validAdapters = 0;
            int bestScore = int.MinValue;

            try
            {
                using (RegistryKey cls = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}"))
                {
                    if (cls != null)
                    {
                        foreach (string sub in cls.GetSubKeyNames())
                        {
                            if (sub.Length != 4 || !char.IsDigit(sub[0])) continue;
                            using (RegistryKey gk = cls.OpenSubKey(sub))
                            {
                                if (gk == null) continue;
                                object descObj = gk.GetValue("DriverDesc");
                                if (descObj == null) continue;
                                string desc = descObj.ToString().Trim();
                                if (desc.Length == 0) continue;

                                long vramBytes = ReadRegistryVramBytes(gk);
                                int score = ScoreGpuAdapter(desc, vramBytes);
                                if (score < 0) continue;

                                validAdapters++;
                                if (score > bestScore)
                                {
                                    bestScore = score;
                                    gpuName = desc;
                                    object verObj = gk.GetValue("DriverVersion");
                                    string rawVer = verObj != null ? verObj.ToString().Trim() : "";
                                    bool isNv = desc.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0
                                        || desc.IndexOf("RTX", StringComparison.OrdinalIgnoreCase) >= 0
                                        || desc.IndexOf("GTX", StringComparison.OrdinalIgnoreCase) >= 0;
                                    driverFormatted = (rawVer.Length > 0) ? (isNv ? FormatNvidiaVersion(rawVer) : rawVer) : "";
                                    vramGb = vramBytes > 0
                                        ? Math.Max(1, (int)Math.Round(vramBytes / (1024.0 * 1024.0 * 1024.0)))
                                        : 0;
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            hasDualGpu = validAdapters > 1;
            string vramTag = vramGb > 0 ? (vramGb + " GB VRAM") : "";
            string drvTag = driverFormatted.Length > 0 ? ("Driver " + driverFormatted) : "";
            if (vramTag.Length > 0 && drvTag.Length > 0)
                summary = gpuName + " • " + vramTag + " • " + drvTag;
            else if (vramTag.Length > 0)
                summary = gpuName + " • " + vramTag;
            else if (drvTag.Length > 0)
                summary = gpuName + " • " + drvTag;
            else
                summary = gpuName;
        }

        private static string FormatNvidiaVersion(string wddm)
        {
            string[] parts = wddm.Split('.');
            if (parts.Length == 4 && parts[2].Length >= 1 && parts[3].Length == 4)
            {
                string tail = parts[2].Substring(parts[2].Length - 1) + parts[3];
                if (tail.Length == 5)
                    return tail.Substring(0, 3) + "." + tail.Substring(3, 2);
            }
            return wddm;
        }

        public static bool IsHighPerfGpuPinned()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\DirectX\UserGpuPreferences"))
                {
                    if (k != null)
                    {
                        object v = k.GetValue(FrdPaths.CoreExe);
                        if (v != null && v.ToString().IndexOf("GpuPreference=2", StringComparison.OrdinalIgnoreCase) >= 0)
                            return true;
                    }
                }
            }
            catch { }
            return false;
        }

        public static bool PinHighPerfGpu()
        {
            try
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\DirectX\UserGpuPreferences"))
                {
                    if (k != null)
                    {
                        k.SetValue(FrdPaths.CoreExe, "GpuPreference=2;", RegistryValueKind.String);
                        return true;
                    }
                }
            }
            catch { }
            return false;
        }

        public static bool IsHagsEnabled()
        {
            try
            {
                using (RegistryKey k = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\GraphicsDrivers"))
                {
                    if (k != null)
                    {
                        object v = k.GetValue("HwSchMode");
                        if (v != null && Convert.ToInt32(v) == 2) return true;
                    }
                }
            }
            catch { }
            return false;
        }
    }

    public class RuntimeComponentInfo
    {
        public string Id;
        public string Title;
        public string RelativeFile;
        public string ExpectedSha256;
        public string DownloadUrl;
        public string ArchiveEntry;

        public RuntimeComponentInfo(string id, string title, string relFile, string sha256, string url, string entry)
        {
            Id = id;
            Title = title;
            RelativeFile = relFile;
            ExpectedSha256 = sha256;
            DownloadUrl = url;
            ArchiveEntry = entry;
        }
    }

    public static class FrdRuntimes
    {
        public static readonly RuntimeComponentInfo[] Components = new RuntimeComponentInfo[]
        {
            new RuntimeComponentInfo(
                "D3D12",
                "Microsoft Direct3D 12 Agility SDK 1.620.2",
                @"D3D12\D3D12Core.dll",
                "70A6D47D335B4A15180544C01A35B84474522A369DC582D85FE057313A3AEAA0",
                "https://api.nuget.org/v3-flatcontainer/microsoft.direct3d.d3d12/1.620.2/microsoft.direct3d.d3d12.1.620.2.nupkg",
                "build/native/bin/x64/D3D12Core.dll"),
            new RuntimeComponentInfo(
                "DLSS",
                "NVIDIA DLSS Super Resolution 310.9.16",
                @"dlss\nvngx_dlss.dll",
                "D00B5B0AB29C3CA101B70C3A5ECB3A01B7EF33766A3383A28A18623083E6123E",
                "https://github.com/NVIDIA/DLSS/raw/9981c6350dc58c0ce21f024fd65e31e851c31689/lib/Windows_x86_64/rel/nvngx_dlss.dll",
                null),
            new RuntimeComponentInfo(
                "DLSSRR",
                "NVIDIA DLSS Ray Reconstruction 310.9.16",
                @"dlss\nvngx_dlssd.dll",
                "B49435AE346F227FEAFE7BBE937D88277EA0EE7323975EC06488F377FDB46CEE",
                "https://github.com/NVIDIA/DLSS/raw/9981c6350dc58c0ce21f024fd65e31e851c31689/lib/Windows_x86_64/rel/nvngx_dlssd.dll",
                null),
            new RuntimeComponentInfo(
                "LATEWARP",
                "NVIDIA Reflex 2 Frame Warp 310.7",
                @"dlss\nvngx_latewarp.dll",
                "4CD075C1602458F731480DB39C8C84965FB15C36E77C5ECC3304A6C199A893D2",
                "https://github.com/skuza-oss/vodka-runtimes/releases/download/latewarp-310.7/nvngx_latewarp.dll",
                null),
            new RuntimeComponentInfo(
                "STREAMLINE",
                "NVIDIA Streamline Frame Generation 2.14.16",
                @"streamline\sl.interposer.dll",
                "B1D7395AEBD7B9722841D64DCF7433680020B6A8E421F851C16D5BA0C2182EDF",
                "https://github.com/NVIDIA-RTX/Streamline/releases/download/v2.14.16/streamline-sdk-v2.14.16.zip",
                "bin/x64/sl.interposer.dll")
        };

        public static string ComputeSha256(string path)
        {
            using (FileStream fs = File.OpenRead(path))
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(fs);
                return BitConverter.ToString(hash).Replace("-", "").ToUpperInvariant();
            }
        }

        public static bool IsComponentVerified(RuntimeComponentInfo c)
        {
            string full = Path.Combine(FrdPaths.EngineRoot, c.RelativeFile);
            if (!File.Exists(full)) return false;
            try
            {
                return string.Equals(ComputeSha256(full), c.ExpectedSha256, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public static bool RequiredRuntimesReady(FrdConfig cfg, bool isNvidia)
        {
            // D3D12 Agility SDK is always required on every GPU
            if (!IsComponentVerified(Components[0])) return false;
            if (!isNvidia) return true;

            string up = (cfg != null && cfg.Settings != null && cfg.Settings.ContainsKey("upscaler")) ? cfg.Settings["upscaler"] : "dlss";
            string fg = (cfg != null && cfg.Settings != null && cfg.Settings.ContainsKey("frame_generator")) ? cfg.Settings["frame_generator"] : "dlss";
            string fgMult = (cfg != null && cfg.Settings != null && cfg.Settings.ContainsKey("frame_generation")) ? cfg.Settings["frame_generation"] : "off";

            if (string.Equals(up, "dlss", StringComparison.OrdinalIgnoreCase) && !IsComponentVerified(Components[1]))
                return false;
            if (string.Equals(fg, "dlss", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(fgMult, "off", StringComparison.OrdinalIgnoreCase)
                && !IsComponentVerified(Components[4]))
                return false;
            return true;
        }

        public static bool AllCoreRuntimesVerified()
        {
            for (int i = 0; i < Components.Length; i++)
            {
                if (!IsComponentVerified(Components[i])) return false;
            }
            return true;
        }

        public static void RepairMissingRuntimes(Action<string> log)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            foreach (RuntimeComponentInfo c in Components)
            {
                if (IsComponentVerified(c))
                {
                    log("[✔] المكتبة موثقة وسليمة: " + c.Title);
                    continue;
                }
                log("[↓] جاري تحميل وتوثيق: " + c.Title + " ...");
                string targetPath = Path.Combine(FrdPaths.EngineRoot, c.RelativeFile);
                Directory.CreateDirectory(Path.GetDirectoryName(targetPath));
                string tempFile = Path.Combine(Path.GetTempPath(), "frd-rt-" + Guid.NewGuid().ToString("N"));
                try
                {
                    using (WebClient wc = new WebClient())
                    {
                        wc.DownloadFile(c.DownloadUrl, tempFile);
                    }
                    if (c.ArchiveEntry != null)
                    {
                        using (ZipArchive zip = ZipFile.OpenRead(tempFile))
                        {
                            if (c.Id == "STREAMLINE")
                            {
                                string[] slFiles = new string[] {
                                    "sl.interposer.dll", "sl.common.dll", "sl.dlss_g.dll",
                                    "sl.reflex.dll", "sl.pcl.dll", "nvngx_dlssg.dll"
                                };
                                foreach (string sf in slFiles)
                                {
                                    ZipArchiveEntry entry = zip.GetEntry("bin/x64/" + sf);
                                    if (entry != null)
                                    {
                                        string dst = Path.Combine(FrdPaths.EngineRoot, "streamline", sf);
                                        entry.ExtractToFile(dst, true);
                                    }
                                }
                            }
                            else
                            {
                                ZipArchiveEntry entry = zip.GetEntry(c.ArchiveEntry);
                                if (entry == null) throw new InvalidOperationException("Archive entry missing: " + c.ArchiveEntry);
                                entry.ExtractToFile(targetPath, true);
                            }
                        }
                    }
                    else
                    {
                        if (File.Exists(targetPath)) File.Delete(targetPath);
                        File.Move(tempFile, targetPath);
                    }

                    if (!IsComponentVerified(c))
                        throw new InvalidOperationException("فشل التحقق من بصمة SHA-256 للمكتبة: " + c.Title);

                    log("[✔] تم تثبيت وتوثيق: " + c.Title);
                }
                finally
                {
                    if (File.Exists(tempFile)) { try { File.Delete(tempFile); } catch { } }
                }
            }
        }
    }

    public static class FrdReEngine
    {
        public static string AnalyzeFile(string filePath, Action<string> log)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("======================================================================");
            sb.AppendLine("  FRD REVERSE-ENGINEERING & BINARY DECODER STUDIO — v1.0");
            sb.AppendLine("======================================================================");
            sb.AppendLine("الهدف     : " + filePath);
            FileInfo fi = new FileInfo(filePath);
            sb.AppendLine("الحجم     : " + fi.Length.ToString("N0") + " بايت");
            string sha256 = FrdRuntimes.ComputeSha256(filePath);
            sb.AppendLine("SHA-256   : " + sha256);

            string ext = fi.Extension.ToLowerInvariant();
            if (ext == ".dxil" || ext == ".sgd5" || ext == ".bin")
            {
                sb.AppendLine("\n--- فحص وفك حاوية المظللات (FRD Shader Container Unpacker) ---");
                sb.AppendLine(RunCoreCapture("shader-info \"" + filePath + "\""));
                return SaveReport("Shader", fi.Name, sb.ToString(), log);
            }

            byte[] bytes = File.ReadAllBytes(filePath);
            if (bytes.Length > 0x100 && bytes[0] == 0x4D && bytes[1] == 0x5A)
            {
                int peOff = BitConverter.ToInt32(bytes, 0x3C);
                if (peOff > 0 && peOff + 24 < bytes.Length)
                {
                    ushort machine = BitConverter.ToUInt16(bytes, peOff + 4);
                    ushort numSec = BitConverter.ToUInt16(bytes, peOff + 6);
                    uint ts = BitConverter.ToUInt32(bytes, peOff + 8);
                    ushort optSize = BitConverter.ToUInt16(bytes, peOff + 20);
                    int optOff = peOff + 24;
                    ushort magic = BitConverter.ToUInt16(bytes, optOff);
                    int pdataFuncs = 0;
                    if (magic == 0x20B && optOff + 144 <= bytes.Length)
                    {
                        uint excSize = BitConverter.ToUInt32(bytes, optOff + 112 + 24 + 4);
                        pdataFuncs = (int)(excSize / 12);
                    }
                    DateTime compileUtc = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(ts);
                    sb.AppendLine(string.Format("المعمارية : 0x{0:X4}  |  تاريخ البناء: {1:yyyy-MM-dd HH:mm:ss} UTC", machine, compileUtc));
                    sb.AppendLine("دوال x64  : " + pdataFuncs.ToString("N0") + " دالة مكتشفة في جدول .pdata");
                    sb.AppendLine("\n--- تحليل الأقسام وإنتروبيا التشفير/الضغط (Shannon Entropy) ---");
                    sb.AppendLine(string.Format("{0,-10} {1,-12} {2,12} {3,12} {4,-10} {5,8}  {6}",
                        "Section", "RVA", "VirtSize", "RawSize", "Perm", "Entropy", "Assessment"));
                    sb.AppendLine(new string('-', 82));

                    int secTable = optOff + optSize;
                    int clzero = 0, rdpru = 0, monitorx = 0, mwaitx = 0, clwb = 0;

                    for (int s = 0; s < numSec; s++)
                    {
                        int off = secTable + (s * 40);
                        if (off + 40 > bytes.Length) break;
                        string name = Encoding.ASCII.GetString(bytes, off, 8).TrimEnd('\0');
                        uint vSize = BitConverter.ToUInt32(bytes, off + 8);
                        uint rva = BitConverter.ToUInt32(bytes, off + 12);
                        uint rawSize = BitConverter.ToUInt32(bytes, off + 16);
                        uint rawPtr = BitConverter.ToUInt32(bytes, off + 20);
                        uint chars = BitConverter.ToUInt32(bytes, off + 36);

                        bool isExec = (chars & 0x20000000) != 0;
                        bool isRead = (chars & 0x40000000) != 0;
                        bool isWrite = (chars & 0x80000000) != 0;
                        string perm = (isRead ? "R" : "-") + (isWrite ? "W" : "-") + (isExec ? "X" : "-") + ((isExec && isWrite) ? "!" : "");

                        double ent = ComputeEntropy(bytes, (int)rawPtr, (int)rawSize);
                        string state = ent >= 7.20 ? "Packed/Encrypted" : (ent >= 6.0 ? "Native Code/Dense" : "Standard Data");
                        sb.AppendLine(string.Format("{0,-10} 0x{1:X8}   {2,12:N0} {3,12:N0} {4,-10} {5,8:F2}  {6}",
                            name, rva, vSize, rawSize, perm, ent, state));

                        if (isExec && rawSize >= 4 && rawPtr + rawSize <= bytes.Length)
                        {
                            int end = (int)(rawPtr + rawSize - 3);
                            for (int k = (int)rawPtr; k <= end; k++)
                            {
                                if (bytes[k] == 0x0F && bytes[k + 1] == 0x01)
                                {
                                    byte op = bytes[k + 2];
                                    if (op == 0xFC) clzero++;
                                    else if (op == 0xFD) rdpru++;
                                    else if (op == 0xFA) monitorx++;
                                    else if (op == 0xFB) mwaitx++;
                                }
                                else if (bytes[k] == 0x66 && bytes[k + 1] == 0x0F && bytes[k + 2] == 0xAE && k + 3 < rawPtr + rawSize)
                                {
                                    if (((bytes[k + 3] >> 3) & 7) == 6) clwb++;
                                }
                            }
                        }
                    }

                    sb.AppendLine("\n--- مسح تعليمات معالج الكونسول Zen 2 الخاصة ---");
                    sb.AppendLine(string.Format("clzero={0}  |  clwb={1}  |  rdpru={2}  |  monitorx={3}  |  mwaitx={4}",
                        clzero, clwb, rdpru, monitorx, mwaitx));
                }
            }

            sb.AppendLine("\n--- تفاصيل الاستيراد والتصدير والرموز (FRD-Core Binary Inspect) ---");
            sb.AppendLine(RunCoreCapture("inspect \"" + filePath + "\""));
            return SaveReport("Inspect", fi.Name, sb.ToString(), log);
        }

        public static string AnalyzeFolderCensus(string folderPath, Action<string> log)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("======================================================================");
            sb.AppendLine("  FRD IMPORT COVERAGE CENSUS — فحص تغطية دوال النظام للمجلد");
            sb.AppendLine("======================================================================");
            sb.AppendLine("المجلد : " + folderPath);
            sb.AppendLine();
            sb.AppendLine(RunCoreCapture("census \"" + folderPath + "\" --missing"));
            return SaveReport("Census", Path.GetFileName(folderPath.TrimEnd('\\', '/')), sb.ToString(), log);
        }

        private static string SaveReport(string kind, string targetName, string content, Action<string> log)
        {
            FrdPaths.EnsureDirectories();
            string clean = SanitizeLog(content);
            string safe = "";
            foreach (char c in targetName)
            {
                safe += (char.IsLetterOrDigit(c) || c == '.' || c == '-') ? c : '_';
            }
            string reportFile = Path.Combine(FrdPaths.ReportsDir, string.Format("FRD-{0}-{1}-{2:yyyyMMdd-HHmmss}.txt", kind, safe, DateTime.Now));
            File.WriteAllText(reportFile, clean, new UTF8Encoding(false));
            if (log != null) log("[✔] تم حفظ تقرير الهندسة العكسية: " + reportFile);
            return clean;
        }

        public static string SanitizeLog(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            return raw
                .Replace("INFO vodka: vodka build", "INFO frd-core: FRD Engine runtime")
                .Replace("VODKA-BUILD-ID:", "FRD-CORE-ID:")
                .Replace("vodka.exe", "FRD-Core.exe")
                .Replace("INFO vodka", "INFO frd-core")
                .Replace("WARN vodka", "WARN frd-core")
                .Replace("ERROR vodka", "ERROR frd-core")
                .Replace("DEBUG vodka", "DEBUG frd-core")
                .Replace("vodka::", "frd_core::")
                .Replace(" | VODKA ", " | FRD ")
                .Replace("VODKA", "FRD");
        }

        private static string RunCoreCapture(string args)
        {
            if (!File.Exists(FrdPaths.CoreExe)) return "FRD-Core.exe غير موجود في Engine\\";
            ProcessStartInfo psi = new ProcessStartInfo(FrdPaths.CoreExe, args);
            psi.WorkingDirectory = FrdPaths.EngineRoot;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.StandardOutputEncoding = Encoding.UTF8;
            psi.StandardErrorEncoding = Encoding.UTF8;

            using (Process p = Process.Start(psi))
            {
                string stdout = p.StandardOutput.ReadToEnd();
                string stderr = p.StandardError.ReadToEnd();
                p.WaitForExit();
                return SanitizeLog((stdout + "\r\n" + stderr).Trim());
            }
        }

        private static double ComputeEntropy(byte[] data, int offset, int length)
        {
            if (length <= 0 || offset < 0 || offset + length > data.Length) return 0.0;
            long[] counts = new long[256];
            int step = Math.Max(1, length / 524288);
            long sampled = 0;
            for (int i = offset; i < offset + length; i += step)
            {
                counts[data[i]]++;
                sampled++;
            }
            double ent = 0.0;
            for (int b = 0; b < 256; b++)
            {
                if (counts[b] > 0)
                {
                    double p = (double)counts[b] / (double)sampled;
                    ent -= p * (Math.Log(p) / Math.Log(2.0));
                }
            }
            return ent;
        }
    }

    // =====================================================================
    //  PRE-LAUNCH SELF-HEALING & CRASH DIAGNOSTICS
    // =====================================================================

    public static class FrdLaunchGuard
    {
        public static bool PreLaunchHeal(FrdConfig cfg, DeviceSpec device, Action<string> log, out bool trueKeysWindowMouse)
        {
            trueKeysWindowMouse = false;
            FrdPaths.EnsureDirectories();

            // 1. Terminate any zombie FRD-Core processes holding file/save/cache locks
            try
            {
                Process[] stale = Process.GetProcessesByName("FRD-Core");
                if (stale != null && stale.Length > 0)
                {
                    if (log != null) log("[FRD Guard] Closing " + stale.Length + " hung FRD-Core background instance(s)...");
                    foreach (Process sp in stale)
                    {
                        try { sp.Kill(); sp.WaitForExit(2000); } catch { }
                    }
                    Thread.Sleep(250);
                }
            }
            catch { }

            // 2. Clean stale neural-rendering lock files left by abnormal exits
            string[] locks = new string[]
            {
                Path.Combine(FrdPaths.TitleDataDir, "nr-session.lock"),
                Path.Combine(FrdPaths.TitleDataDir, "nr-session.owner")
            };
            foreach (string lf in locks)
            {
                try
                {
                    if (File.Exists(lf))
                    {
                        FileInfo fi = new FileInfo(lf);
                        if (fi.Length == 0) File.Delete(lf);
                    }
                }
                catch { }
            }

            // 3. Clear ReadOnly attributes on savegames & storage so progress ALWAYS saves, sync Arabic RTL & global mod disable state
            FrdSaves.ClearReadOnlyRecursive(FrdPaths.SavesDir);
            FrdSaves.ClearReadOnlyRecursive(FrdPaths.StorageDir);
            FrdLocalization.SyncArabicFilesAndRtl(cfg != null ? cfg.ArabicRtlLayout : true);
            FrdMods.SyncGlobalModsState(cfg != null && cfg.DisableMods);

            // 4. Sanitize settings.ini & bindings.ini against NUL bytes and force fresh atomic flush
            if (File.Exists(FrdPaths.BindingsIni))
            {
                try
                {
                    string bText = File.ReadAllText(FrdPaths.BindingsIni, Encoding.UTF8);
                    if (bText.IndexOf('\0') >= 0)
                        FrdStorage.WriteFileAtomic(FrdPaths.BindingsIni, bText.Replace("\0", ""));
                }
                catch { }
            }

            // 5. Auto-fallback upscaler/frame_generator on non-NVIDIA GPUs if config had 'dlss'
            if (device != null && !device.IsNvidia && cfg != null && cfg.Settings != null)
            {
                bool healedVendor = false;
                string up;
                if (cfg.Settings.TryGetValue("upscaler", out up) && string.Equals(up, "dlss", StringComparison.OrdinalIgnoreCase))
                {
                    cfg.Settings["upscaler"] = "fsr";
                    healedVendor = true;
                }
                string fg;
                if (cfg.Settings.TryGetValue("frame_generator", out fg) && string.Equals(fg, "dlss", StringComparison.OrdinalIgnoreCase))
                {
                    cfg.Settings["frame_generator"] = "fsr";
                    healedVendor = true;
                }
                if (healedVendor && log != null)
                    log("[FRD Guard] Adjusted upscaler/FG from DLSS to FSR for non-NVIDIA GPU.");
            }

            // 5b. 12GB VRAM Anti-Stutter Guard: prevent D3D12 targets pool exhaustion & >100ms DLSS FG timer resets when heavy car/asset mods are installed
            if (device != null && device.VramGb > 0 && device.VramGb <= 12 && cfg != null && cfg.Settings != null)
            {
                bool heavyMods = FrdMods.HasHeavyAssetMods();
                string nr, fr, um, td;
                cfg.Settings.TryGetValue("neural_rendering", out nr);
                cfg.Settings.TryGetValue("full_reflections", out fr);
                cfg.Settings.TryGetValue("upscaler_mode", out um);
                cfg.Settings.TryGetValue("texture_detail", out td);

                bool overloaded = string.Equals(nr, "on", StringComparison.OrdinalIgnoreCase)
                    && (string.Equals(fr, "on", StringComparison.OrdinalIgnoreCase) || string.Equals(um, "native", StringComparison.OrdinalIgnoreCase));

                if (overloaded || (heavyMods && string.Equals(td, "full", StringComparison.OrdinalIgnoreCase) && string.Equals(um, "native", StringComparison.OrdinalIgnoreCase)))
                {
                    cfg.Settings["neural_rendering"] = "off";
                    cfg.Settings["full_reflections"] = "off";
                    if (string.Equals(um, "native", StringComparison.OrdinalIgnoreCase))
                        cfg.Settings["upscaler_mode"] = "quality";
                    if (heavyMods && string.Equals(td, "full", StringComparison.OrdinalIgnoreCase))
                        cfg.Settings["texture_detail"] = "1 level down";
                    if (log != null)
                        log("[FRD Anti-Stutter Guard] Protected 12GB VRAM from pool exhaustion & DLSS FrameGen >100ms resets.");
                }
            }

            // 5c. DX12 Relay-Fence Hang Guard (0x887A0006): prevent multi-queue deadlock when DLSS Frame Generation (especially 3x/4x MFG) is active with Frame Warp / Ray Reconstruction / Async Compute
            if (cfg != null && cfg.Settings != null)
            {
                string fgen, fwarp, rr;
                cfg.Settings.TryGetValue("frame_generation", out fgen);
                cfg.Settings.TryGetValue("frame_warp", out fwarp);
                cfg.Settings.TryGetValue("ray_reconstruction", out rr);
                bool fgOn = !string.IsNullOrEmpty(fgen) && !string.Equals(fgen, "off", StringComparison.OrdinalIgnoreCase) && !string.Equals(fgen, "default", StringComparison.OrdinalIgnoreCase);
                bool mfg34 = string.Equals(fgen, "3x", StringComparison.OrdinalIgnoreCase) || string.Equals(fgen, "4x", StringComparison.OrdinalIgnoreCase);

                if (fgOn && string.Equals(fwarp, "on", StringComparison.OrdinalIgnoreCase))
                {
                    cfg.Settings["frame_warp"] = "off";
                    if (log != null) log("[FRD DX12 Guard] Disabled experimental Reflex 2 Frame Warp while Frame Generation is active to prevent 0x887A0006 GPU hang.");
                }
                if (fgOn && string.Equals(rr, "on", StringComparison.OrdinalIgnoreCase))
                {
                    cfg.Settings["ray_reconstruction"] = "off";
                    if (log != null) log("[FRD DX12 Guard] Disabled experimental Ray Reconstruction (rrraw) while Frame Generation is active to prevent D3D12 device removal.");
                }
                if (mfg34 && cfg.AsyncCompute)
                {
                    cfg.AsyncCompute = false;
                    cfg.Settings["async_compute_enabled"] = "off";
                    if (log != null) log("[FRD DX12 Guard] Disabled parallel Async Compute queue under 3x/4x MFG to prevent cross-queue relay fence deadlock (0x887A0006).");
                }
            }

            FrdStorage.Save(cfg);

            // 6. Detect TrueKeys loader conflict in GameDir (requires LARP_MOUSE_RAW_THREAD=0)
            if (cfg != null && !string.IsNullOrEmpty(cfg.GameDir))
            {
                try
                {
                    string tkIni = Path.Combine(cfg.GameDir, "truekeys.ini");
                    string ffxOrig = Path.Combine(cfg.GameDir, "amd_fidelityfx_loader_xbox_original.dll");
                    string ffxAct = Path.Combine(cfg.GameDir, "amd_fidelityfx_loader_xbox.dll");
                    if (File.Exists(tkIni) && File.Exists(ffxOrig) && File.Exists(ffxAct))
                    {
                        FileInfo a = new FileInfo(ffxOrig);
                        FileInfo b = new FileInfo(ffxAct);
                        if (a.Length > 0 && b.Length > 0 && a.Length != b.Length)
                        {
                            trueKeysWindowMouse = true;
                            if (log != null) log("[FRD Guard] TrueKeys detected — enabled window mouse compatibility (LARP_MOUSE_RAW_THREAD=0).");
                        }
                    }
                }
                catch { }
            }

            // 7. Rolling automatic savegame backup (at most once every 20 minutes when saves exist)
            try
            {
                FrdSaves.CreateRollingAutoBackup();
            }
            catch { }

            return Directory.Exists(FrdPaths.ShaderReplaceDir);
        }

        public static string ReadCrashTail(int maxLines)
        {
            if (!File.Exists(FrdPaths.CrashesLog)) return "";
            try
            {
                string[] lines = File.ReadAllLines(FrdPaths.CrashesLog, Encoding.UTF8);
                if (lines.Length == 0) return "";
                int start = Math.Max(0, lines.Length - maxLines);
                StringBuilder sb = new StringBuilder();
                for (int i = start; i < lines.Length; i++)
                {
                    string t = lines[i].Trim();
                    if (t.Length > 0) sb.AppendLine(FrdReEngine.SanitizeLog(t));
                }
                return sb.ToString().Trim();
            }
            catch { return ""; }
        }
    }

    // =====================================================================
    //  SAVEGAME PROGRESS & IMPORT / BACKUP MANAGER
    // =====================================================================

    public class SaveSlotInfo
    {
        public string SlotId;
        public string DisplayLabel;
        public string ContainerPath;
        public int VersionNumber;
        public long SizeBytes;
        public DateTime LastModifiedLocal;
        public bool IsStorySlot;
    }

    public static class FrdSaves
    {
        public const string DefaultProfileDir = "0009000000000001";
        public const string DefaultTitleGuidDir = "00000000-0000-0000-0000-00007952987a";

        public static void ClearReadOnlyRecursive(string dir)
        {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
            try
            {
                foreach (string f in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
                {
                    try
                    {
                        FileAttributes a = File.GetAttributes(f);
                        if ((a & FileAttributes.ReadOnly) != 0)
                            File.SetAttributes(f, a & ~FileAttributes.ReadOnly);
                    }
                    catch { }
                }
            }
            catch { }
        }

        public static string ResolveActiveTitleContainerRoot()
        {
            FrdPaths.EnsureDirectories();
            try
            {
                foreach (string prof in Directory.GetDirectories(FrdPaths.SavesDir))
                {
                    foreach (string title in Directory.GetDirectories(prof))
                    {
                        foreach (string entry in Directory.GetDirectories(title))
                        {
                            string nm = Path.GetFileName(entry);
                            if (nm.StartsWith("SARC", StringComparison.OrdinalIgnoreCase) || nm.StartsWith("Player", StringComparison.OrdinalIgnoreCase))
                                return title;
                        }
                    }
                }
            }
            catch { }
            string def = Path.Combine(FrdPaths.SavesDir, Path.Combine(DefaultProfileDir, DefaultTitleGuidDir));
            Directory.CreateDirectory(def);
            return def;
        }

        public static List<SaveSlotInfo> ScanSlots()
        {
            List<SaveSlotInfo> list = new List<SaveSlotInfo>();
            if (!Directory.Exists(FrdPaths.SavesDir)) return list;

            try
            {
                foreach (string prof in Directory.GetDirectories(FrdPaths.SavesDir))
                {
                    foreach (string title in Directory.GetDirectories(prof))
                    {
                        foreach (string container in Directory.GetDirectories(title))
                        {
                            SaveSlotInfo slot = ParseContainer(container);
                            if (slot != null) list.Add(slot);
                        }
                    }
                }
            }
            catch { }

            list.Sort(delegate(SaveSlotInfo a, SaveSlotInfo b)
            {
                if (a.IsStorySlot != b.IsStorySlot) return a.IsStorySlot ? -1 : 1;
                return b.LastModifiedLocal.CompareTo(a.LastModifiedLocal);
            });
            return list;
        }

        private static SaveSlotInfo ParseContainer(string containerDir)
        {
            string folder = Path.GetFileName(containerDir);
            if (string.IsNullOrEmpty(folder) || folder.EndsWith(".gone", StringComparison.OrdinalIgnoreCase))
                return null;

            int tilde = folder.LastIndexOf('~');
            if (tilde > 0 && folder.Length - tilde - 1 == 16)
            {
                int bestVer = -1;
                string bestVerDir = null;
                foreach (string sub in Directory.GetDirectories(containerDir))
                {
                    string vn = Path.GetFileName(sub);
                    if (vn.Length >= 2 && (vn[0] == 'v' || vn[0] == 'V') && vn.IndexOf('.') < 0)
                    {
                        int num;
                        if (int.TryParse(vn.Substring(1), out num) && num > bestVer)
                        {
                            string mf = Path.Combine(sub, "manifest");
                            string b0 = Path.Combine(sub, "0");
                            if (File.Exists(mf) && File.Exists(b0) && new FileInfo(b0).Length > 0)
                            {
                                bestVer = num;
                                bestVerDir = sub;
                            }
                        }
                    }
                }
                if (bestVerDir == null) return null;

                string slotName = folder.Substring(0, tilde);
                string disp = "";
                ParseBinaryManifest(Path.Combine(bestVerDir, "manifest"), ref slotName, ref disp);

                long totalBytes = 0;
                DateTime newest = Directory.GetLastWriteTime(bestVerDir);
                foreach (string f in Directory.GetFiles(bestVerDir))
                {
                    FileInfo fi = new FileInfo(f);
                    totalBytes += fi.Length;
                    if (fi.LastWriteTime > newest) newest = fi.LastWriteTime;
                }

                return new SaveSlotInfo
                {
                    SlotId = slotName,
                    DisplayLabel = disp,
                    ContainerPath = containerDir,
                    VersionNumber = bestVer,
                    SizeBytes = totalBytes,
                    LastModifiedLocal = newest,
                    IsStorySlot = slotName.StartsWith("SARC", StringComparison.OrdinalIgnoreCase)
                };
            }

            if (folder.StartsWith("SARC", StringComparison.OrdinalIgnoreCase) || string.Equals(folder, "Player", StringComparison.OrdinalIgnoreCase))
            {
                string[] files = Directory.GetFiles(containerDir);
                if (files.Length == 0) return null;
                long total = 0;
                DateTime newest = Directory.GetLastWriteTime(containerDir);
                foreach (string f in files)
                {
                    FileInfo fi = new FileInfo(f);
                    total += fi.Length;
                    if (fi.LastWriteTime > newest) newest = fi.LastWriteTime;
                }
                if (total == 0) return null;
                string disp = "";
                string dispFile = Path.Combine(containerDir, ".display");
                if (File.Exists(dispFile)) { try { disp = File.ReadAllText(dispFile, Encoding.UTF8).Trim(); } catch { } }
                return new SaveSlotInfo
                {
                    SlotId = folder,
                    DisplayLabel = disp,
                    ContainerPath = containerDir,
                    VersionNumber = 0,
                    SizeBytes = total,
                    LastModifiedLocal = newest,
                    IsStorySlot = folder.StartsWith("SARC", StringComparison.OrdinalIgnoreCase)
                };
            }
            return null;
        }

        private static void ParseBinaryManifest(string manifestPath, ref string name, ref string display)
        {
            try
            {
                byte[] b = File.ReadAllBytes(manifestPath);
                int pos = 0;
                List<string> fields = new List<string>();
                while (pos + 4 <= b.Length && fields.Count < 4)
                {
                    int len = (int)BitConverter.ToUInt32(b, pos);
                    pos += 4;
                    if (len < 0 || pos + len > b.Length) break;
                    fields.Add(Encoding.UTF8.GetString(b, pos, len));
                    pos += len;
                }
                if (fields.Count >= 1 && fields[0].Length > 0) name = fields[0];
                if (fields.Count >= 2) display = fields[1];
            }
            catch { }
        }

        public static string BuildVersionedContainerName(string slotName)
        {
            ulong hash = 0xcbf29ce484222325UL;
            byte[] bytes = Encoding.UTF8.GetBytes(slotName);
            for (int i = 0; i < bytes.Length; i++)
            {
                hash ^= bytes[i];
                hash *= 0x100000001b3UL;
            }
            StringBuilder safe = new StringBuilder();
            for (int i = 0; i < bytes.Length && safe.Length < 100; i++)
            {
                byte c = bytes[i];
                bool ok = (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '-' || c == '_';
                if (ok) safe.Append((char)c);
                else safe.AppendFormat("%{0:X2}", c);
            }
            return string.Format("{0}~{1:x16}", safe.ToString(), hash);
        }

        private static byte[] BuildBinaryManifest(string slotName, string display, string blobName)
        {
            string[] parts = new string[] { slotName, display ?? "", blobName ?? "save" };
            using (MemoryStream ms = new MemoryStream())
            using (BinaryWriter bw = new BinaryWriter(ms))
            {
                for (int i = 0; i < parts.Length; i++)
                {
                    byte[] utf8 = Encoding.UTF8.GetBytes(parts[i]);
                    bw.Write((uint)utf8.Length);
                    bw.Write(utf8);
                }
                bw.Flush();
                return ms.ToArray();
            }
        }

        public static int InjectStarterSaves(bool onlyIfEmpty)
        {
            if (!File.Exists(FrdPaths.StarterSavesZip)) return 0;
            FrdPaths.EnsureDirectories();
            List<SaveSlotInfo> existing = ScanSlots();
            int existingStory = 0;
            for (int i = 0; i < existing.Count; i++) if (existing[i].IsStorySlot) existingStory++;
            if (onlyIfEmpty && existingStory > 0) return 0;

            int injected = 0;
            string savesFull = Path.GetFullPath(FrdPaths.SavesDir).TrimEnd('\\') + "\\";
            using (ZipArchive zip = ZipFile.OpenRead(FrdPaths.StarterSavesZip))
            {
                foreach (ZipArchiveEntry e in zip.Entries)
                {
                    if (string.IsNullOrEmpty(e.Name)) continue;
                    string rel = e.FullName.Replace('/', '\\').TrimStart('\\');
                    if (rel.Length == 0 || rel.Contains("..")) continue;
                    string dst = Path.GetFullPath(Path.Combine(FrdPaths.SavesDir, rel));
                    if (!dst.StartsWith(savesFull, StringComparison.OrdinalIgnoreCase)) continue;
                    if (!File.Exists(dst))
                    {
                        string dDir = Path.GetDirectoryName(dst);
                        if (!string.IsNullOrEmpty(dDir)) Directory.CreateDirectory(dDir);
                        e.ExtractToFile(dst, false);
                        try { File.SetAttributes(dst, FileAttributes.Normal); } catch { }
                        if (string.Equals(e.Name, "0", StringComparison.OrdinalIgnoreCase))
                            injected++;
                    }
                }
            }
            ClearReadOnlyRecursive(FrdPaths.SavesDir);
            return injected;
        }

        public static void CreateRollingAutoBackup()
        {
            List<SaveSlotInfo> slots = ScanSlots();
            if (slots.Count == 0) return;
            FrdPaths.EnsureDirectories();
            string autoZip = Path.Combine(FrdPaths.SaveBackupsDir, "FRD-AutoBackup-Latest.zip");
            if (File.Exists(autoZip))
            {
                TimeSpan age = DateTime.UtcNow - File.GetLastWriteTimeUtc(autoZip);
                if (age.TotalMinutes < 20.0) return;
                try { File.Delete(autoZip); } catch { return; }
            }
            CreateBackupArchiveTo(autoZip);
        }

        public static string CreateManualBackup()
        {
            FrdPaths.EnsureDirectories();
            string zipPath = Path.Combine(FrdPaths.SaveBackupsDir, string.Format("FRD-Saves-{0:yyyyMMdd-HHmmss}.zip", DateTime.Now));
            if (File.Exists(zipPath)) File.Delete(zipPath);
            CreateBackupArchiveTo(zipPath);
            return zipPath;
        }

        private static void CreateBackupArchiveTo(string zipPath)
        {
            using (FileStream fs = File.Create(zipPath))
            using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                if (!Directory.Exists(FrdPaths.SavesDir)) return;
                string root = FrdPaths.SavesDir.TrimEnd('\\', '/') + "\\";
                foreach (string f in Directory.GetFiles(FrdPaths.SavesDir, "*", SearchOption.AllDirectories))
                {
                    if (f.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) continue;
                    string rel = f.StartsWith(root, StringComparison.OrdinalIgnoreCase) ? f.Substring(root.Length) : Path.GetFileName(f);
                    zip.CreateEntryFromFile(f, rel.Replace('\\', '/'), CompressionLevel.Fastest);
                }
            }
        }

        public static string ImportSaves(string sourcePath, out int importedContainers)
        {
            importedContainers = 0;
            if (string.IsNullOrEmpty(sourcePath)) throw new ArgumentException("Source path is empty.");
            FrdPaths.EnsureDirectories();

            string backupPath = "";
            if (ScanSlots().Count > 0)
            {
                try { backupPath = CreateManualBackup(); } catch { }
            }

            string tempExtract = null;
            try
            {
                string scanRoot = sourcePath;
                if (File.Exists(sourcePath))
                {
                    string ext = Path.GetExtension(sourcePath).ToLowerInvariant();
                    if (ext == ".zip")
                    {
                        tempExtract = Path.Combine(Path.GetTempPath(), "frd-save-imp-" + Guid.NewGuid().ToString("N"));
                        Directory.CreateDirectory(tempExtract);
                        ZipFile.ExtractToDirectory(sourcePath, tempExtract);
                        scanRoot = tempExtract;
                    }
                    else
                    {
                        importedContainers = ImportSingleRawBlob(sourcePath);
                        ClearReadOnlyRecursive(FrdPaths.SavesDir);
                        return backupPath;
                    }
                }

                if (!Directory.Exists(scanRoot))
                    throw new DirectoryNotFoundException("Save source not found: " + sourcePath);

                List<string> foundContainers = new List<string>();
                FindSaveContainersRecursive(scanRoot, foundContainers);

                if (foundContainers.Count == 0)
                {
                    foreach (string f in Directory.GetFiles(scanRoot, "*", SearchOption.AllDirectories))
                    {
                        string fn = Path.GetFileNameWithoutExtension(f);
                        if (fn.StartsWith("SARC", StringComparison.OrdinalIgnoreCase))
                        {
                            importedContainers += ImportSingleRawBlob(f);
                        }
                    }
                }
                else
                {
                    string targetTitleRoot = ResolveActiveTitleContainerRoot();
                    foreach (string cDir in foundContainers)
                    {
                        string name = Path.GetFileName(cDir);
                        string dst = Path.Combine(targetTitleRoot, name);
                        if (Directory.Exists(dst)) Directory.Delete(dst, true);
                        CopyDirectoryWritable(cDir, dst);
                        importedContainers++;
                    }
                }

                if (importedContainers == 0)
                    throw new InvalidOperationException("No valid SARC / Player save containers found in selected file or folder.");

                ClearReadOnlyRecursive(FrdPaths.SavesDir);
                return backupPath;
            }
            finally
            {
                if (tempExtract != null && Directory.Exists(tempExtract))
                {
                    try { Directory.Delete(tempExtract, true); } catch { }
                }
            }
        }

        private static int ImportSingleRawBlob(string filePath)
        {
            FileInfo fi = new FileInfo(filePath);
            if (!fi.Exists || fi.Length == 0) return 0;
            string stem = Path.GetFileNameWithoutExtension(fi.Name).ToUpperInvariant();
            string slotName = stem.StartsWith("SARC") && stem.Length >= 8 ? stem.Substring(0, 8) : "SARC0001";
            string targetTitle = ResolveActiveTitleContainerRoot();
            string containerName = BuildVersionedContainerName(slotName);
            string containerDir = Path.Combine(targetTitle, containerName);
            int nextVer = 1;
            if (Directory.Exists(containerDir))
            {
                foreach (string sub in Directory.GetDirectories(containerDir))
                {
                    string vn = Path.GetFileName(sub);
                    int n;
                    if (vn.Length > 1 && (vn[0] == 'v' || vn[0] == 'V') && int.TryParse(vn.Substring(1), out n) && n >= nextVer)
                        nextVer = n + 1;
                }
            }
            string verDir = Path.Combine(containerDir, "v" + nextVer);
            Directory.CreateDirectory(verDir);
            File.Copy(filePath, Path.Combine(verDir, "0"), true);
            File.WriteAllBytes(Path.Combine(verDir, "blobs"), BitConverter.GetBytes((uint)1));
            File.WriteAllBytes(Path.Combine(verDir, "manifest"), BuildBinaryManifest(slotName, "Imported Save", "save"));
            return 1;
        }

        private static void FindSaveContainersRecursive(string dir, List<string> results)
        {
            string name = Path.GetFileName(dir.TrimEnd('\\', '/'));
            if (IsSaveContainerFolderName(name))
            {
                results.Add(dir);
                return;
            }
            foreach (string sub in Directory.GetDirectories(dir))
                FindSaveContainersRecursive(sub, results);
        }

        private static bool IsSaveContainerFolderName(string name)
        {
            if (string.IsNullOrEmpty(name) || name.EndsWith(".gone", StringComparison.OrdinalIgnoreCase)) return false;
            int tilde = name.LastIndexOf('~');
            if (tilde > 0 && name.Length - tilde - 1 == 16)
            {
                string prefix = name.Substring(0, tilde);
                return prefix.StartsWith("SARC", StringComparison.OrdinalIgnoreCase)
                    || prefix.StartsWith("Player", StringComparison.OrdinalIgnoreCase)
                    || prefix.StartsWith("Settings", StringComparison.OrdinalIgnoreCase);
            }
            if ((name.StartsWith("SARC", StringComparison.OrdinalIgnoreCase) && name.Length == 8)
                || string.Equals(name, "Player", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            return false;
        }

        private static void CopyDirectoryWritable(string src, string dst)
        {
            Directory.CreateDirectory(dst);
            foreach (string f in Directory.GetFiles(src))
            {
                string target = Path.Combine(dst, Path.GetFileName(f));
                File.Copy(f, target, true);
                try
                {
                    File.SetAttributes(target, FileAttributes.Normal);
                    File.SetLastWriteTimeUtc(target, File.GetLastWriteTimeUtc(f));
                }
                catch { }
            }
            foreach (string sub in Directory.GetDirectories(src))
            {
                CopyDirectoryWritable(sub, Path.Combine(dst, Path.GetFileName(sub)));
            }
        }
    }

    // =====================================================================
    //  MODS INSTALLER & MANAGER (.dll, .asi, .zip + ViceHook support)
    // =====================================================================

    public class ModItemInfo
    {
        public string DisplayName;
        public string FullPath;
        public string Kind;
        public string SourceCategory;
        public bool Enabled;
        public bool ViaViceHook;
        public bool IsArabicCore;
        public long SizeBytes;
        public int CompanionCount;
        public List<string> TogglePaths;
        public List<string> CompanionPaths;

        public ModItemInfo()
        {
            TogglePaths = new List<string>();
            CompanionPaths = new List<string>();
        }
    }

    public static class FrdMods
    {
        private static readonly string[] BlockedRuntimePrefixes = new string[]
        {
            "nvngx_dlss", "libxess", "sl.", "amd_fidelityfx_"
        };

        private static readonly HashSet<string> BlockedExactNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "d3d12core.dll", "sdl3.dll", "vise_core.dll", "xinput1_4.dll",
            "mfgunlocker.dll", "kernel32.dll", "ntdll.dll", "user32.dll"
        };

        private static readonly HashSet<string> CoreViseRuntimePlugins = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "vise-luau.asi", "vise-vfs.asi", "vise-textures.asi"
        };

        private static readonly HashSet<string> ArabicCoreNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "meerabarabic.dll", "meerabnative-room.dll", "vicehook.dll",
            "meerab_plates.asi", "meerab_room.asi", "meerab_log.asi",
            "radio_subtitles.asi", "radio_subtitles.luau", "meerab_cars.luau"
        };

        public static bool IsBlockedRuntimeBinary(string fileName)
        {
            string lower = (fileName ?? "").Trim().ToLowerInvariant();
            if (lower.Length == 0 || lower.EndsWith(".exe")) return true;
            if (BlockedExactNames.Contains(lower)) return true;
            for (int i = 0; i < BlockedRuntimePrefixes.Length; i++)
            {
                if (lower.StartsWith(BlockedRuntimePrefixes[i]) && lower.EndsWith(".dll"))
                    return true;
            }
            return false;
        }

        public static bool IsCoreVisePlugin(string fileName)
        {
            return CoreViseRuntimePlugins.Contains((fileName ?? "").Trim());
        }

        public static bool IsArabicCoreBinary(string fileName)
        {
            return ArabicCoreNames.Contains((fileName ?? "").Trim());
        }

        private static bool IsProtectedViseScriptLib(string fileName)
        {
            string fn = (fileName ?? "").Trim().ToLowerInvariant();
            if (fn.StartsWith("ui_kit")) return true;
            if (fn == "body_prop.luau" || fn == "game_ui.luau" || fn == "game_ui_native.luau"
                || fn == "list_menu_helpers.luau" || fn == "meerab_ar.luau" || fn == "meerab_ar_forms.luau"
                || fn == "menu_bridge.luau" || fn == "prompt_helpers.luau" || fn == "spawn_hooks.luau")
                return true;
            return false;
        }

        public static bool IsEngineRunning()
        {
            try
            {
                Process[] p1 = Process.GetProcessesByName("FRD-Core");
                if (p1 != null && p1.Length > 0) return true;
                Process[] p2 = Process.GetProcessesByName("vodka-native");
                if (p2 != null && p2.Length > 0) return true;
            }
            catch { }
            return false;
        }

        public static bool HasHeavyAssetMods()
        {
            try
            {
                if (File.Exists(Path.Combine(FrdPaths.EngineRoot, "hid.dll"))) return true;
                if (File.Exists(Path.Combine(FrdPaths.ModsDir, "hid.dll"))) return true;
                if (File.Exists(Path.Combine(FrdPaths.ModsDir, "Kerosene.asi"))) return true;
            }
            catch { }
            return false;
        }

        private static void SafeDeleteFile(string path, ref int deletedCount)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            try
            {
                File.SetAttributes(path, FileAttributes.Normal);
                File.Delete(path);
                deletedCount++;
            }
            catch { }
        }

        private static void SafeDeleteDir(string dir, ref int deletedCount)
        {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
            try
            {
                foreach (string f in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
                {
                    try { File.SetAttributes(f, FileAttributes.Normal); deletedCount++; } catch { }
                }
                Directory.Delete(dir, true);
            }
            catch { }
        }

        private static void PruneEmptyDirectories(string rootDir)
        {
            if (string.IsNullOrEmpty(rootDir) || !Directory.Exists(rootDir)) return;
            try
            {
                foreach (string sub in Directory.GetDirectories(rootDir))
                {
                    string name = Path.GetFileName(sub);
                    if (string.Equals(name, "disabled", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(name, ".core-backup", StringComparison.OrdinalIgnoreCase))
                        continue;
                    PruneEmptyDirectories(sub);
                    if (Directory.GetFiles(sub).Length == 0 && Directory.GetDirectories(sub).Length == 0)
                    {
                        try { Directory.Delete(sub, false); } catch { }
                    }
                }
            }
            catch { }
        }

        private static void MeasureTarget(string path, ref long totalBytes, ref int fileCount)
        {
            if (string.IsNullOrEmpty(path)) return;
            try
            {
                if (File.Exists(path))
                {
                    totalBytes += new FileInfo(path).Length;
                    fileCount++;
                }
                else if (Directory.Exists(path))
                {
                    foreach (string f in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
                    {
                        try { totalBytes += new FileInfo(f).Length; fileCount++; } catch { }
                    }
                }
            }
            catch { }
        }

        private static void AddIfExists(List<string> list, HashSet<string> seen, string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            string full;
            try { full = Path.GetFullPath(path); } catch { return; }
            if ((File.Exists(full) || Directory.Exists(full)) && seen.Add(full))
                list.Add(full);
        }

        public static void BackupCoreArabicAndViseIfPresent()
        {
            FrdPaths.EnsureDirectories();
            try
            {
                CopyToBackupIfFound(Path.Combine(FrdPaths.EngineRoot, "xinput1_4.dll"), "xinput1_4.dll");
                CopyToBackupIfFound(Path.Combine(FrdPaths.PluginsDir, "vise-luau.asi"), "vise-luau.asi");
                CopyToBackupIfFound(Path.Combine(FrdPaths.PluginsDir, "vise-vfs.asi"), "vise-vfs.asi");
                CopyToBackupIfFound(Path.Combine(FrdPaths.DisabledPluginsDir, "vise-luau.asi"), "vise-luau.asi");
                CopyToBackupIfFound(Path.Combine(FrdPaths.DisabledPluginsDir, "vise-vfs.asi"), "vise-vfs.asi");

                string[] coreMods = new string[] { "MeerabArabic.dll", "MeerabNative-room.dll", "ViceHook.dll", "ViceHook.ini" };
                for (int i = 0; i < coreMods.Length; i++)
                {
                    CopyToBackupIfFound(Path.Combine(FrdPaths.ModsDir, coreMods[i]), coreMods[i]);
                    CopyToBackupIfFound(Path.Combine(FrdPaths.DisabledModsDir, coreMods[i]), coreMods[i]);
                }

                string libDir = Path.Combine(FrdPaths.ScriptsDir, "lib");
                if (Directory.Exists(libDir))
                {
                    string bkLib = Path.Combine(FrdPaths.CoreModBackupDir, "lib");
                    Directory.CreateDirectory(bkLib);
                    foreach (string f in Directory.GetFiles(libDir))
                    {
                        string fn = Path.GetFileName(f);
                        if (IsProtectedViseScriptLib(fn))
                        {
                            string dst = Path.Combine(bkLib, fn);
                            if (!File.Exists(dst)) File.Copy(f, dst, true);
                        }
                    }
                }
            }
            catch { }
        }

        private static void CopyToBackupIfFound(string src, string backupName)
        {
            try
            {
                if (!File.Exists(src)) return;
                string dst = Path.Combine(FrdPaths.CoreModBackupDir, backupName);
                File.Copy(src, dst, true);
                File.SetAttributes(dst, FileAttributes.Normal);
            }
            catch { }
        }

        public static void EnsureViseRuntimeActive()
        {
            FrdPaths.EnsureDirectories();
            try
            {
                // Clean accidental duplicate xinput1_4.dll or vise/ inside Engine\mods
                int dummy = 0;
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, "xinput1_4.dll"), ref dummy);
                SafeDeleteDir(Path.Combine(FrdPaths.ModsDir, "vise"), ref dummy);

                string rootXinput = Path.Combine(FrdPaths.EngineRoot, "xinput1_4.dll");
                string pausedXinput = Path.Combine(FrdPaths.CoreModBackupDir, "paused_xinput1_4.dll");
                string bkXinput = Path.Combine(FrdPaths.CoreModBackupDir, "xinput1_4.dll");
                if (!File.Exists(rootXinput))
                {
                    if (File.Exists(pausedXinput)) File.Copy(pausedXinput, rootXinput, true);
                    else if (File.Exists(bkXinput)) File.Copy(bkXinput, rootXinput, true);
                }
                if (File.Exists(pausedXinput)) { try { File.Delete(pausedXinput); } catch { } }

                string[] corePlugs = new string[] { "vise-luau.asi", "vise-vfs.asi" };
                for (int i = 0; i < corePlugs.Length; i++)
                {
                    string act = Path.Combine(FrdPaths.PluginsDir, corePlugs[i]);
                    string dis = Path.Combine(FrdPaths.DisabledPluginsDir, corePlugs[i]);
                    string bk = Path.Combine(FrdPaths.CoreModBackupDir, corePlugs[i]);
                    if (!File.Exists(act))
                    {
                        if (File.Exists(dis)) File.Move(dis, act);
                        else if (File.Exists(bk)) File.Copy(bk, act, true);
                    }
                }

                string bkLib = Path.Combine(FrdPaths.CoreModBackupDir, "lib");
                if (Directory.Exists(bkLib))
                {
                    string dstLib = Path.Combine(FrdPaths.ScriptsDir, "lib");
                    Directory.CreateDirectory(dstLib);
                    foreach (string f in Directory.GetFiles(bkLib))
                    {
                        string dst = Path.Combine(dstLib, Path.GetFileName(f));
                        if (!File.Exists(dst)) File.Copy(f, dst, true);
                    }
                }
            }
            catch { }
        }

        public static void SyncGlobalModsState(bool disableAllMods)
        {
            FrdPaths.EnsureDirectories();
            try
            {
                string rootXinput = Path.Combine(FrdPaths.EngineRoot, "xinput1_4.dll");
                string pausedXinput = Path.Combine(FrdPaths.CoreModBackupDir, "paused_xinput1_4.dll");
                string rootHid = Path.Combine(FrdPaths.EngineRoot, "hid.dll");
                string pausedHid = Path.Combine(FrdPaths.CoreModBackupDir, "paused_hid.dll");

                if (disableAllMods)
                {
                    if (File.Exists(rootXinput))
                    {
                        CopyToBackupIfFound(rootXinput, "xinput1_4.dll");
                        if (File.Exists(pausedXinput)) File.Delete(pausedXinput);
                        File.Move(rootXinput, pausedXinput);
                    }
                    if (File.Exists(rootHid))
                    {
                        if (File.Exists(pausedHid)) File.Delete(pausedHid);
                        File.Move(rootHid, pausedHid);
                    }
                }
                else
                {
                    if (!File.Exists(rootXinput) && File.Exists(pausedXinput))
                        File.Move(pausedXinput, rootXinput);
                    if (!File.Exists(rootHid) && File.Exists(pausedHid))
                        File.Move(pausedHid, rootHid);
                }
            }
            catch { }
        }

        private static void PopulateCompanions(ModItemInfo item, HashSet<string> claimedModFolders)
        {
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < item.TogglePaths.Count; i++)
                seen.Add(Path.GetFullPath(item.TogglePaths[i]));

            string lower = (item.DisplayName ?? "").ToLowerInvariant();
            string stem = Path.GetFileNameWithoutExtension(item.DisplayName ?? "");

            if (lower == "hid.dll")
            {
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, "hid.dll"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.DisabledModsDir, "hid.dll"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.CoreModBackupDir, "paused_hid.dll"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, "CHANGES.txt"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, "LICENSE.txt"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, "Meerab"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.EngineRoot, "realcars-loader.log"));
                claimedModFolders.Add("Meerab");
            }
            else if (lower == "meerabfightclub.dll")
            {
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, "FightClub"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, "MeerabFightClub.log"));
                claimedModFolders.Add("FightClub");
            }
            else if (lower == "drivehud.dll")
            {
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, "drivehud"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, "drivehud-meerab.ini"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, "DriveHUD.log"));
                claimedModFolders.Add("drivehud");
            }
            else if (lower == "vicehook.dll")
            {
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, "ViceHook.ini"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, "ViceHook.log"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, "ViceHookLoader.log"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, "ViceConsole.log"));
            }
            else if (lower == "meerabarabic.dll")
            {
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.EngineRoot, "gtavi_ar.log"));
            }
            else if (lower == "meerabnative-room.dll")
            {
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, "MeerabNative-room.log"));
            }
            else if (lower == "radio_subtitles.asi" || lower == "radio_subtitles.luau")
            {
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.PluginsDir, "radio_subtitles.ini"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.PluginsDir, "radio_subtitles_asi.log"));
                if (lower == "radio_subtitles.asi")
                {
                    AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.PluginsDir, "lang"));
                    AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ScriptsDir, @"fonts\subtitle_bold.ttf"));
                    AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\fonts\subtitle_bold.ttf"));
                }
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\radio_subtitles.luau"));
            }
            else if (lower == "meerab_cars.luau")
            {
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ScriptsDir, @"lib\meerab_cars_ar.luau"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ScriptsDir, @"lib\meerab_cars_ar_30.png"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ScriptsDir, @"lib\meerab_cars_ar_40.png"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ScriptsDir, @"lib\meerab_cars_text.luau"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\meerab_cars.luau"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\lib\meerab_cars_ar.luau"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\lib\meerab_cars_ar_30.png"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\lib\meerab_cars_ar_40.png"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\lib\meerab_cars_text.luau"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, "packs.json"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.EngineRoot, "MeerabCars.log"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.EngineRoot, "MeerabCars.crash"));
            }
            else if (lower == "open_carry.luau")
            {
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ScriptsDir, "open_carry.png"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ScriptsDir, @"lib\meerab_carry_ar.luau"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ScriptsDir, @"lib\meerab_carry_ar_29.png"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ScriptsDir, @"lib\meerab_carry_text.luau"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ScriptsDir, @".data\open_carry.json"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\open_carry.luau"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\open_carry.png"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\lib\meerab_carry_ar.luau"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\lib\meerab_carry_ar_29.png"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\lib\meerab_carry_text.luau"));
            }
            else if (lower == "sandevistan.luau")
            {
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ScriptsDir, "sandevistan"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ScriptsDir, @"lib\sandevistan"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\sandevistan.luau"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\sandevistan"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\lib\sandevistan"));
            }
            else if (lower == "spidervi.luau")
            {
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ScriptsDir, "spidervi"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\spidervi.luau"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\spidervi"));
                string sLib = Path.Combine(FrdPaths.ScriptsDir, "lib");
                if (Directory.Exists(sLib))
                {
                    foreach (string f in Directory.GetFiles(sLib, "spidervi_*"))
                        AddIfExists(item.CompanionPaths, seen, f);
                }
                string mLib = Path.Combine(FrdPaths.ModsDir, @"scripts\lib");
                if (Directory.Exists(mLib))
                {
                    foreach (string f in Directory.GetFiles(mLib, "spidervi_*"))
                        AddIfExists(item.CompanionPaths, seen, f);
                }
            }
            else if (lower == "leonida_dispatch.luau")
            {
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ScriptsDir, "leonida_dispatch"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\leonida_dispatch.luau"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\leonida_dispatch"));
            }
            else if (lower == "drug_*.luau (vice hustling)")
            {
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ScriptsDir, "drug_sounds"));
                AddIfExists(item.CompanionPaths, seen, Path.Combine(FrdPaths.ModsDir, @"scripts\drug_sounds"));
                if (Directory.Exists(FrdPaths.ScriptsDir))
                {
                    foreach (string f in Directory.GetFiles(FrdPaths.ScriptsDir, "drug_*"))
                        AddIfExists(item.CompanionPaths, seen, f);
                }
                string dataDir = Path.Combine(FrdPaths.ScriptsDir, ".data");
                if (Directory.Exists(dataDir))
                {
                    foreach (string f in Directory.GetFiles(dataDir, "drug_*"))
                        AddIfExists(item.CompanionPaths, seen, f);
                }
                string mScripts = Path.Combine(FrdPaths.ModsDir, "scripts");
                if (Directory.Exists(mScripts))
                {
                    foreach (string f in Directory.GetFiles(mScripts, "drug_*"))
                        AddIfExists(item.CompanionPaths, seen, f);
                }
            }

            // Generic stem matching for companion folder & config/log files (e.g. Kerosene.asi -> mods\Kerosene\)
            if (!string.IsNullOrEmpty(stem) && item.SourceCategory != "Orphan" && !stem.Contains("*"))
            {
                string[] searchRoots = new string[] { FrdPaths.ModsDir, FrdPaths.PluginsDir, FrdPaths.ScriptsDir, FrdPaths.EngineRoot };
                string[] exts = new string[] { ".ini", "-meerab.ini", ".toml", ".json", ".log", "_asi.log", ".crash" };
                for (int r = 0; r < searchRoots.Length; r++)
                {
                    string root = searchRoots[r];
                    if (!Directory.Exists(root)) continue;
                    if (root != FrdPaths.EngineRoot)
                    {
                        string compDir = Path.Combine(root, stem);
                        if (Directory.Exists(compDir))
                        {
                            AddIfExists(item.CompanionPaths, seen, compDir);
                            if (root == FrdPaths.ModsDir) claimedModFolders.Add(stem);
                        }
                    }
                    for (int e = 0; e < exts.Length; e++)
                    {
                        string cf = Path.Combine(root, stem + exts[e]);
                        if (File.Exists(cf)) AddIfExists(item.CompanionPaths, seen, cf);
                    }
                }
                string scriptData = Path.Combine(FrdPaths.ScriptsDir, @".data\" + stem + ".json");
                if (File.Exists(scriptData)) AddIfExists(item.CompanionPaths, seen, scriptData);
            }

            long bytes = 0;
            int files = 0;
            for (int i = 0; i < item.TogglePaths.Count; i++)
                MeasureTarget(item.TogglePaths[i], ref bytes, ref files);
            int compFiles = 0;
            for (int i = 0; i < item.CompanionPaths.Count; i++)
                MeasureTarget(item.CompanionPaths[i], ref bytes, ref compFiles);
            item.SizeBytes = bytes;
            item.CompanionCount = compFiles;
        }

        public static List<ModItemInfo> ScanMods()
        {
            FrdPaths.EnsureDirectories();
            List<ModItemInfo> items = new List<ModItemInfo>();
            HashSet<string> claimedModFolders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            bool hasViceHook = false;
            bool seenHid = false;

            // 1. Engine Root Proxy DLLs (e.g. Engine\hid.dll for RealCars)
            string rootHid = Path.Combine(FrdPaths.EngineRoot, "hid.dll");
            string disProxyHid = Path.Combine(FrdPaths.DisabledModsDir, "_proxy_hid.dll");
            if (File.Exists(rootHid) || File.Exists(disProxyHid))
            {
                bool en = File.Exists(rootHid);
                string p = en ? rootHid : disProxyHid;
                ModItemInfo m = new ModItemInfo
                {
                    DisplayName = "hid.dll",
                    FullPath = p,
                    Kind = "PROXY DLL",
                    SourceCategory = "RootProxy",
                    Enabled = en,
                    IsArabicCore = false
                };
                m.TogglePaths.Add(p);
                PopulateCompanions(m, claimedModFolders);
                items.Add(m);
                seenHid = true;
            }

            // 2. Engine\mods & Engine\mods\disabled (.dll, .asi)
            string[] modDirs = new string[] { FrdPaths.ModsDir, FrdPaths.DisabledModsDir };
            for (int d = 0; d < modDirs.Length; d++)
            {
                string dir = modDirs[d];
                if (!Directory.Exists(dir)) continue;
                bool dirActive = (d == 0);
                foreach (string f in Directory.GetFiles(dir))
                {
                    string fn = Path.GetFileName(f);
                    if (!dirActive && fn.StartsWith("_proxy_", StringComparison.OrdinalIgnoreCase)) continue;
                    bool enabled = dirActive;
                    string baseName = fn;
                    if (fn.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase))
                    {
                        baseName = fn.Substring(0, fn.Length - 9);
                        enabled = false;
                    }
                    else if (fn.EndsWith(".off", StringComparison.OrdinalIgnoreCase))
                    {
                        baseName = fn.Substring(0, fn.Length - 4);
                        enabled = false;
                    }
                    string ext = Path.GetExtension(baseName).ToLowerInvariant();
                    if (ext != ".dll" && ext != ".asi") continue;
                    if (IsBlockedRuntimeBinary(baseName)) continue;
                    if (seenHid && string.Equals(baseName, "hid.dll", StringComparison.OrdinalIgnoreCase)) continue;
                    if (string.Equals(baseName, "hid.dll", StringComparison.OrdinalIgnoreCase)) seenHid = true;

                    if (enabled && string.Equals(baseName, "vicehook.dll", StringComparison.OrdinalIgnoreCase))
                        hasViceHook = true;

                    ModItemInfo m = new ModItemInfo
                    {
                        DisplayName = baseName,
                        FullPath = f,
                        Kind = ext == ".asi" ? "ASI" : "DLL",
                        SourceCategory = "Mods",
                        Enabled = enabled,
                        IsArabicCore = IsArabicCoreBinary(baseName)
                    };
                    m.TogglePaths.Add(f);
                    PopulateCompanions(m, claimedModFolders);
                    items.Add(m);
                }
            }

            // 3. Engine\plugins & Engine\plugins\disabled (VISE 1.2 ASI plugins, excluding core vise-luau/vise-vfs)
            string[] plugDirs = new string[] { FrdPaths.PluginsDir, FrdPaths.DisabledPluginsDir };
            for (int d = 0; d < plugDirs.Length; d++)
            {
                string dir = plugDirs[d];
                if (!Directory.Exists(dir)) continue;
                bool enabled = (d == 0);
                foreach (string f in Directory.GetFiles(dir))
                {
                    string fn = Path.GetFileName(f);
                    string ext = Path.GetExtension(fn).ToLowerInvariant();
                    if (ext != ".asi" && ext != ".dll") continue;
                    if (IsCoreVisePlugin(fn) || IsBlockedRuntimeBinary(fn)) continue;

                    ModItemInfo m = new ModItemInfo
                    {
                        DisplayName = fn,
                        FullPath = f,
                        Kind = "VISE ASI",
                        SourceCategory = "Plugins",
                        Enabled = enabled,
                        IsArabicCore = IsArabicCoreBinary(fn)
                    };
                    m.TogglePaths.Add(f);
                    PopulateCompanions(m, claimedModFolders);
                    items.Add(m);
                }
            }

            // 4. Engine\scripts & Engine\scripts\disabled (Top-level VISE Luau gameplay scripts)
            List<string> activeDrugs = new List<string>();
            List<string> disabledDrugs = new List<string>();
            string[] scriptDirs = new string[] { FrdPaths.ScriptsDir, FrdPaths.DisabledScriptsDir };
            for (int d = 0; d < scriptDirs.Length; d++)
            {
                string dir = scriptDirs[d];
                if (!Directory.Exists(dir)) continue;
                bool enabled = (d == 0);
                foreach (string f in Directory.GetFiles(dir, "*.luau"))
                {
                    string fn = Path.GetFileName(f);
                    if (fn.StartsWith("drug_", StringComparison.OrdinalIgnoreCase))
                    {
                        if (enabled) activeDrugs.Add(f); else disabledDrugs.Add(f);
                        continue;
                    }
                    ModItemInfo m = new ModItemInfo
                    {
                        DisplayName = fn,
                        FullPath = f,
                        Kind = "VISE LUAU",
                        SourceCategory = "Scripts",
                        Enabled = enabled,
                        IsArabicCore = IsArabicCoreBinary(fn)
                    };
                    m.TogglePaths.Add(f);
                    PopulateCompanions(m, claimedModFolders);
                    items.Add(m);
                }
            }
            if (activeDrugs.Count > 0 || disabledDrugs.Count > 0)
            {
                bool drugsEn = activeDrugs.Count > 0;
                List<string> drugPrimary = drugsEn ? activeDrugs : disabledDrugs;
                ModItemInfo dm = new ModItemInfo
                {
                    DisplayName = "drug_*.luau (Vice Hustling)",
                    FullPath = drugPrimary[0],
                    Kind = "VISE LUAU",
                    SourceCategory = "Scripts",
                    Enabled = drugsEn,
                    IsArabicCore = false
                };
                for (int i = 0; i < drugPrimary.Count; i++) dm.TogglePaths.Add(drugPrimary[i]);
                PopulateCompanions(dm, claimedModFolders);
                items.Add(dm);
            }

            // 5. Orphan Mod Directories left behind in Engine\mods (whose .dll/.asi no longer exists)
            if (Directory.Exists(FrdPaths.ModsDir))
            {
                foreach (string sub in Directory.GetDirectories(FrdPaths.ModsDir))
                {
                    string dirName = Path.GetFileName(sub);
                    if (string.Equals(dirName, "disabled", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(dirName, "scripts", StringComparison.OrdinalIgnoreCase))
                        continue;
                    if (claimedModFolders.Contains(dirName)) continue;

                    long oBytes = 0;
                    int oFiles = 0;
                    MeasureTarget(sub, ref oBytes, ref oFiles);
                    if (oFiles == 0) continue;

                    ModItemInfo orphan = new ModItemInfo
                    {
                        DisplayName = dirName + "\\",
                        FullPath = sub,
                        Kind = "ORPHAN DIR",
                        SourceCategory = "Orphan",
                        Enabled = false,
                        IsArabicCore = false,
                        SizeBytes = oBytes,
                        CompanionCount = oFiles
                    };
                    orphan.CompanionPaths.Add(sub);
                    items.Add(orphan);
                }
            }

            for (int i = 0; i < items.Count; i++)
            {
                if (hasViceHook && items[i].SourceCategory == "Mods" && items[i].Kind == "ASI")
                    items[i].ViaViceHook = true;
            }

            items.Sort(delegate(ModItemInfo a, ModItemInfo b)
            {
                if (a.Enabled != b.Enabled) return a.Enabled ? -1 : 1;
                if (a.IsArabicCore != b.IsArabicCore) return a.IsArabicCore ? -1 : 1;
                return string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase);
            });
            return items;
        }

        public static int InstallModPackage(string sourceFile)
        {
            FrdPaths.EnsureDirectories();
            string ext = Path.GetExtension(sourceFile).ToLowerInvariant();
            if (ext == ".dll" || ext == ".asi" || ext == ".luau")
            {
                string fn = Path.GetFileName(sourceFile);
                if (IsBlockedRuntimeBinary(fn))
                    throw new InvalidOperationException("Cannot install core engine runtime DLL as a mod: " + fn);
                string dstDir = (ext == ".luau") ? FrdPaths.ScriptsDir : FrdPaths.ModsDir;
                if (ext == ".luau") EnsureViseRuntimeActive();
                string dst = Path.Combine(dstDir, fn);
                File.Copy(sourceFile, dst, true);
                try { File.SetAttributes(dst, FileAttributes.Normal); } catch { }
                return 1;
            }
            if (ext == ".zip")
            {
                int installed = 0;
                using (ZipArchive zip = ZipFile.OpenRead(sourceFile))
                {
                    string modRootPrefix = null;
                    foreach (ZipArchiveEntry e in zip.Entries)
                    {
                        if (string.IsNullOrEmpty(e.Name)) continue;
                        string entryExt = Path.GetExtension(e.Name).ToLowerInvariant();
                        if ((entryExt == ".dll" || entryExt == ".asi" || entryExt == ".luau") && !IsBlockedRuntimeBinary(e.Name))
                        {
                            string norm = e.FullName.Replace('\\', '/');
                            int slash = norm.LastIndexOf('/');
                            string dirPrefix = slash >= 0 ? norm.Substring(0, slash + 1) : "";
                            if (modRootPrefix == null || dirPrefix.Length < modRootPrefix.Length)
                                modRootPrefix = dirPrefix;
                        }
                    }
                    if (modRootPrefix == null)
                        throw new InvalidOperationException("ZIP archive does not contain any .dll, .asi, or .luau mod files.");

                    string modsRootFull = Path.GetFullPath(FrdPaths.ModsDir).TrimEnd('\\') + "\\";
                    foreach (ZipArchiveEntry e in zip.Entries)
                    {
                        if (string.IsNullOrEmpty(e.Name)) continue;
                        string norm = e.FullName.Replace('\\', '/');
                        if (modRootPrefix.Length > 0 && !norm.StartsWith(modRootPrefix, StringComparison.OrdinalIgnoreCase))
                            continue;
                        string rel = norm.Substring(modRootPrefix.Length).TrimStart('/');
                        if (rel.Length == 0 || rel.Contains("..")) continue;

                        string entryExt = Path.GetExtension(e.Name).ToLowerInvariant();
                        if (entryExt == ".exe" || entryExt == ".bat" || entryExt == ".cmd" || entryExt == ".ps1" || entryExt == ".vbs")
                            continue;
                        if (IsBlockedRuntimeBinary(e.Name)) continue;

                        string dst = Path.GetFullPath(Path.Combine(FrdPaths.ModsDir, rel.Replace('/', '\\')));
                        if (!dst.StartsWith(modsRootFull, StringComparison.OrdinalIgnoreCase))
                            continue;

                        string dstDir = Path.GetDirectoryName(dst);
                        if (!string.IsNullOrEmpty(dstDir)) Directory.CreateDirectory(dstDir);
                        e.ExtractToFile(dst, true);
                        try { File.SetAttributes(dst, FileAttributes.Normal); } catch { }
                        if (entryExt == ".dll" || entryExt == ".asi" || entryExt == ".luau")
                            installed++;
                    }
                }
                if (installed == 0)
                    throw new InvalidOperationException("ZIP archive does not contain any .dll, .asi, or .luau mod files.");
                return installed;
            }
            throw new InvalidOperationException("Unsupported mod package format: " + ext);
        }

        public static void ToggleMod(ModItemInfo item)
        {
            if (item == null || item.SourceCategory == "Orphan") return;
            FrdPaths.EnsureDirectories();

            if (item.SourceCategory == "RootProxy")
            {
                string rootPath = Path.Combine(FrdPaths.EngineRoot, item.DisplayName);
                string disPath = Path.Combine(FrdPaths.DisabledModsDir, "_proxy_" + item.DisplayName);
                string dupModPath = Path.Combine(FrdPaths.ModsDir, item.DisplayName);
                string dupDisPath = Path.Combine(FrdPaths.DisabledModsDir, item.DisplayName);
                int dummy = 0;
                SafeDeleteFile(dupModPath, ref dummy);
                SafeDeleteFile(dupDisPath, ref dummy);

                if (item.Enabled && File.Exists(rootPath))
                {
                    if (File.Exists(disPath)) File.Delete(disPath);
                    File.Move(rootPath, disPath);
                }
                else if (!item.Enabled && File.Exists(disPath))
                {
                    if (File.Exists(rootPath)) File.Delete(rootPath);
                    File.Move(disPath, rootPath);
                }
                return;
            }

            string activeDir = FrdPaths.ModsDir;
            string disabledDir = FrdPaths.DisabledModsDir;
            if (item.SourceCategory == "Plugins")
            {
                activeDir = FrdPaths.PluginsDir;
                disabledDir = FrdPaths.DisabledPluginsDir;
                if (!item.Enabled) EnsureViseRuntimeActive();
            }
            else if (item.SourceCategory == "Scripts")
            {
                activeDir = FrdPaths.ScriptsDir;
                disabledDir = FrdPaths.DisabledScriptsDir;
                if (!item.Enabled) EnsureViseRuntimeActive();
            }

            string targetDir = item.Enabled ? disabledDir : activeDir;
            for (int i = 0; i < item.TogglePaths.Count; i++)
            {
                string src = item.TogglePaths[i];
                if (!File.Exists(src)) continue;
                string fn = Path.GetFileName(src);
                if (fn.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase))
                    fn = fn.Substring(0, fn.Length - 9);
                else if (fn.EndsWith(".off", StringComparison.OrdinalIgnoreCase))
                    fn = fn.Substring(0, fn.Length - 4);

                string dst = Path.Combine(targetDir, fn);
                if (File.Exists(dst)) File.Delete(dst);
                File.Move(src, dst);

                if (item.SourceCategory == "Scripts")
                {
                    int dummy = 0;
                    SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, @"scripts\" + fn), ref dummy);
                }
            }
        }

        public static int DeleteMod(ModItemInfo item)
        {
            if (item == null) return 0;
            if (item.IsArabicCore) BackupCoreArabicAndViseIfPresent();

            int deleted = 0;
            for (int i = 0; i < item.TogglePaths.Count; i++)
                SafeDeleteFile(item.TogglePaths[i], ref deleted);

            for (int i = 0; i < item.CompanionPaths.Count; i++)
            {
                string cp = item.CompanionPaths[i];
                if (Directory.Exists(cp)) SafeDeleteDir(cp, ref deleted);
                else if (File.Exists(cp)) SafeDeleteFile(cp, ref deleted);
            }

            if (!string.IsNullOrEmpty(item.FullPath))
            {
                if (Directory.Exists(item.FullPath)) SafeDeleteDir(item.FullPath, ref deleted);
                else if (File.Exists(item.FullPath)) SafeDeleteFile(item.FullPath, ref deleted);
            }

            PruneEmptyDirectories(FrdPaths.ModsDir);
            PruneEmptyDirectories(FrdPaths.PluginsDir);
            PruneEmptyDirectories(FrdPaths.ScriptsDir);
            return deleted;
        }

        public static List<ModPackInfo> ScanModLibrary()
        {
            FrdPaths.EnsureDirectories();
            List<ModPackInfo> list = new List<ModPackInfo>();
            if (!Directory.Exists(FrdPaths.ModLibraryDir)) return list;

            foreach (string f in Directory.GetFiles(FrdPaths.ModLibraryDir, "*.zip"))
            {
                string fn = Path.GetFileName(f);
                string lower = fn.ToLowerInvariant();
                ModPackInfo p = new ModPackInfo();
                p.FileName = fn;
                p.ZipPath = f;
                p.SizeBytes = new FileInfo(f).Length;

                if (lower.Contains("police")) { p.PackKey = "police"; p.TitleAr = "مود الشرطة بالعربي (Leonida Dispatch)"; p.TitleEn = "Leonida Police Dispatch (Arabic)"; p.DescAr = "مهام ودوريات الشرطة مع واجهة مترجمة للعربية"; p.DescEn = "Full police patrols & dispatch missions"; }
                else if (lower.Contains("sande")) { p.PackKey = "sande"; p.TitleAr = "مود سانديفستان (Sandevistan)"; p.TitleEn = "Sandevistan Slow-Mo Cyberware"; p.DescAr = "قدرة إبطاء الزمن مع تأثيرات صوتية وترجمة عربية"; p.DescEn = "Time-dilation ability with custom SFX & Arabic"; }
                else if (lower.Contains("fightar")) { p.PackKey = "fightar"; p.TitleAr = "الحلبة القتالية بالعربي (4 حلبات)"; p.TitleEn = "Fight Club Arena (Arabic + 4th Ring)"; p.DescAr = "تعريب كامل لبطولات الحلبة مع حلبة قتال رابعة"; p.DescEn = "Localized Fight Club arenas + 4th ring"; }
                else if (lower.Contains("subs")) { p.PackKey = "subs"; p.TitleAr = "ترجمة كلام الراديو والمحادثات"; p.TitleEn = "Arabic Radio & Dialogue Subtitles"; p.DescAr = "ترجمة فورية لبث الراديو والحوارات الجانبية"; p.DescEn = "Live Arabic subtitles for radio broadcasts"; }
                else if (lower.Contains("realcars")) { p.PackKey = "realcars"; p.TitleAr = "السيارات الحقيقية (RealCars Loader)"; p.TitleEn = "RealCars Vehicle Pack Loader"; p.DescAr = "تفعيل حزم وموديلات السيارات الحقيقية"; p.DescEn = "Loader for real-world vehicle model packs"; }
                else if (lower.Contains("cars")) { p.PackKey = "cars"; p.TitleAr = "شعارات ولوحات السيارات الأصلية"; p.TitleEn = "Authentic Car Badges & Plates"; p.DescAr = "شعارات الشركات ولوحات المركبات مع تعريب الأسماء"; p.DescEn = "Real manufacturer emblems, plates & localized names"; }
                else if (lower.Contains("hustle")) { p.PackKey = "hustle"; p.TitleAr = "مود التجارة والعصابات (Vice Hustling)"; p.TitleEn = "Vice Hustling Street Economy"; p.DescAr = "نظام مهام وتجارة الشوارع مترجم للعربية"; p.DescEn = "Street economy & missions localized in Arabic"; }
                else if (lower.Contains("spider")) { p.PackKey = "spider"; p.TitleAr = "مود سبايدر فاي (SpiderVI)"; p.TitleEn = "SpiderVI Web-Swinging Mod"; p.DescAr = "التأرجح بين مباني فاي ستي والقتال الهوائي"; p.DescEn = "Web-swinging and aerial combat across Vice City"; }
                else if (lower.Contains("carry")) { p.PackKey = "carry"; p.TitleAr = "توسيع عجلة وحمل الأسلحة (Open Carry)"; p.TitleEn = "Open Carry & Weapon Wheel"; p.DescAr = "حمل الأسلحة وتخصيص عجلة السلاح بالعربية"; p.DescEn = "Expanded weapon carry & localized wheel"; }
                else if (lower.Contains("shopsar")) { p.PackKey = "shopsar"; p.TitleAr = "محلات ومتاجر إضافية بالعربي"; p.TitleEn = "Extended Shops (Arabic)"; p.DescAr = "فتح وتوسيع المتاجر الداخلية مع ترجمة عربية"; p.DescEn = "Additional enterable shops with Arabic localization"; }
                else if (lower.Contains("vise")) { p.PackKey = "vise"; p.TitleAr = "مكتبة وخطوط سكربتات VISE العربية"; p.TitleEn = "VISE Script Runtime Helpers & Fonts"; p.DescAr = "الخطوط والمكتبات الأساسية لتشغيل سكربتات المودات"; p.DescEn = "Core Arabic fonts & UI helpers for Luau scripts"; }
                else { p.PackKey = Path.GetFileNameWithoutExtension(fn); p.TitleAr = p.PackKey; p.TitleEn = p.PackKey; p.DescAr = "حزمة مود جاهزة للحقن"; p.DescEn = "Ready-to-inject mod package"; }

                list.Add(p);
            }
            return list;
        }

        public static int InstallLibraryPack(ModPackInfo pack)
        {
            if (pack == null || !File.Exists(pack.ZipPath))
                throw new FileNotFoundException("Mod package not found.");
            FrdPaths.EnsureDirectories();
            EnsureViseRuntimeActive();

            int count = 0;
            string modsFull = Path.GetFullPath(FrdPaths.ModsDir).TrimEnd('\\') + "\\";
            string scriptsFull = Path.GetFullPath(FrdPaths.ScriptsDir).TrimEnd('\\') + "\\";
            string pluginsFull = Path.GetFullPath(FrdPaths.PluginsDir).TrimEnd('\\') + "\\";

            using (ZipArchive zip = ZipFile.OpenRead(pack.ZipPath))
            {
                foreach (ZipArchiveEntry e in zip.Entries)
                {
                    if (string.IsNullOrEmpty(e.Name)) continue;
                    string norm = e.FullName.Replace('\\', '/').TrimStart('/');
                    if (norm.Contains("..")) continue;

                    int slash1 = norm.IndexOf('/');
                    string sub = slash1 >= 0 ? norm.Substring(slash1 + 1) : norm;
                    if (sub.StartsWith("files/", StringComparison.OrdinalIgnoreCase))
                        sub = sub.Substring(6);

                    if (sub.StartsWith("licenses/", StringComparison.OrdinalIgnoreCase)
                        || sub.StartsWith("vise/", StringComparison.OrdinalIgnoreCase))
                        continue;

                    string ext = Path.GetExtension(e.Name).ToLowerInvariant();
                    if (ext == ".exe" || IsBlockedRuntimeBinary(e.Name)) continue;

                    // Remove any disabled counterpart when re-injecting
                    int dummy = 0;
                    SafeDeleteFile(Path.Combine(FrdPaths.DisabledPluginsDir, e.Name), ref dummy);
                    SafeDeleteFile(Path.Combine(FrdPaths.DisabledScriptsDir, e.Name), ref dummy);
                    SafeDeleteFile(Path.Combine(FrdPaths.DisabledModsDir, e.Name), ref dummy);

                    string dst;
                    if (string.Equals(e.Name, "hid.dll", StringComparison.OrdinalIgnoreCase))
                    {
                        SafeDeleteFile(Path.Combine(FrdPaths.DisabledModsDir, "_proxy_hid.dll"), ref dummy);
                        dst = Path.Combine(FrdPaths.EngineRoot, "hid.dll");
                    }
                    else if (sub.StartsWith("scripts/", StringComparison.OrdinalIgnoreCase))
                    {
                        string rel = sub.Substring(8).Replace('/', '\\');
                        dst = Path.GetFullPath(Path.Combine(FrdPaths.ScriptsDir, rel));
                        if (!dst.StartsWith(scriptsFull, StringComparison.OrdinalIgnoreCase)) continue;
                    }
                    else if (sub.StartsWith("plugins/", StringComparison.OrdinalIgnoreCase))
                    {
                        string rel = sub.Substring(8).Replace('/', '\\');
                        dst = Path.GetFullPath(Path.Combine(FrdPaths.PluginsDir, rel));
                        if (!dst.StartsWith(pluginsFull, StringComparison.OrdinalIgnoreCase)) continue;
                    }
                    else
                    {
                        dst = Path.GetFullPath(Path.Combine(FrdPaths.ModsDir, sub.Replace('/', '\\')));
                        if (!dst.StartsWith(modsFull, StringComparison.OrdinalIgnoreCase)) continue;
                    }

                    string dDir = Path.GetDirectoryName(dst);
                    if (!string.IsNullOrEmpty(dDir)) Directory.CreateDirectory(dDir);
                    e.ExtractToFile(dst, true);
                    try { File.SetAttributes(dst, FileAttributes.Normal); } catch { }
                    count++;
                }
            }
            return count;
        }

        public static int UninstallLibraryPack(ModPackInfo pack)
        {
            if (pack == null) return 0;
            return UninstallLibraryPackByKey(pack.PackKey, pack.ZipPath);
        }

        public static int UninstallLibraryPackByKey(string packKey, string zipPath)
        {
            FrdPaths.EnsureDirectories();
            string k = (packKey ?? "").Trim().ToLowerInvariant();
            if (k == "vise") BackupCoreArabicAndViseIfPresent();

            int deleted = 0;

            // 1. Exact archive entry removal across active, disabled, and legacy mirror folders
            if (!string.IsNullOrEmpty(zipPath) && File.Exists(zipPath))
            {
                try
                {
                    string modsFull = Path.GetFullPath(FrdPaths.ModsDir).TrimEnd('\\') + "\\";
                    string scriptsFull = Path.GetFullPath(FrdPaths.ScriptsDir).TrimEnd('\\') + "\\";
                    string pluginsFull = Path.GetFullPath(FrdPaths.PluginsDir).TrimEnd('\\') + "\\";

                    using (ZipArchive zip = ZipFile.OpenRead(zipPath))
                    {
                        foreach (ZipArchiveEntry e in zip.Entries)
                        {
                            if (string.IsNullOrEmpty(e.Name)) continue;
                            string norm = e.FullName.Replace('\\', '/').TrimStart('/');
                            if (norm.Contains("..")) continue;

                            int slash1 = norm.IndexOf('/');
                            string sub = slash1 >= 0 ? norm.Substring(slash1 + 1) : norm;
                            if (sub.StartsWith("files/", StringComparison.OrdinalIgnoreCase))
                                sub = sub.Substring(6);

                            if (sub.StartsWith("licenses/", StringComparison.OrdinalIgnoreCase)
                                || sub.StartsWith("vise/", StringComparison.OrdinalIgnoreCase))
                                continue;

                            if (IsBlockedRuntimeBinary(e.Name) || IsCoreVisePlugin(e.Name)) continue;
                            if (k != "vise" && IsProtectedViseScriptLib(e.Name)) continue;

                            if (string.Equals(e.Name, "hid.dll", StringComparison.OrdinalIgnoreCase))
                            {
                                SafeDeleteFile(Path.Combine(FrdPaths.EngineRoot, "hid.dll"), ref deleted);
                                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, "hid.dll"), ref deleted);
                                SafeDeleteFile(Path.Combine(FrdPaths.DisabledModsDir, "hid.dll"), ref deleted);
                                SafeDeleteFile(Path.Combine(FrdPaths.DisabledModsDir, "_proxy_hid.dll"), ref deleted);
                                continue;
                            }

                            if (sub.StartsWith("scripts/", StringComparison.OrdinalIgnoreCase))
                            {
                                string rel = sub.Substring(8).Replace('/', '\\');
                                string dst = Path.GetFullPath(Path.Combine(FrdPaths.ScriptsDir, rel));
                                if (dst.StartsWith(scriptsFull, StringComparison.OrdinalIgnoreCase))
                                    SafeDeleteFile(dst, ref deleted);
                                SafeDeleteFile(Path.Combine(FrdPaths.DisabledScriptsDir, e.Name), ref deleted);
                                SafeDeleteFile(Path.Combine(Path.Combine(FrdPaths.ModsDir, "scripts"), rel), ref deleted);
                            }
                            else if (sub.StartsWith("plugins/", StringComparison.OrdinalIgnoreCase))
                            {
                                string rel = sub.Substring(8).Replace('/', '\\');
                                string dst = Path.GetFullPath(Path.Combine(FrdPaths.PluginsDir, rel));
                                if (dst.StartsWith(pluginsFull, StringComparison.OrdinalIgnoreCase))
                                    SafeDeleteFile(dst, ref deleted);
                                SafeDeleteFile(Path.Combine(FrdPaths.DisabledPluginsDir, e.Name), ref deleted);
                            }
                            else
                            {
                                string dst = Path.GetFullPath(Path.Combine(FrdPaths.ModsDir, sub.Replace('/', '\\')));
                                if (dst.StartsWith(modsFull, StringComparison.OrdinalIgnoreCase))
                                    SafeDeleteFile(dst, ref deleted);
                                SafeDeleteFile(Path.Combine(FrdPaths.DisabledModsDir, e.Name), ref deleted);
                            }
                        }
                    }
                }
                catch { }
            }

            // 2. Deterministic deep clean of companion folders, runtime data, and logs per PackKey
            if (k == "police")
            {
                foreach (string dir in new string[] { FrdPaths.PluginsDir, FrdPaths.DisabledPluginsDir })
                    if (Directory.Exists(dir)) foreach (string f in Directory.GetFiles(dir, "leonida_*")) SafeDeleteFile(f, ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ScriptsDir, "leonida_dispatch.luau"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.DisabledScriptsDir, "leonida_dispatch.luau"), ref deleted);
                SafeDeleteDir(Path.Combine(FrdPaths.ScriptsDir, "leonida_dispatch"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, @"scripts\leonida_dispatch.luau"), ref deleted);
                SafeDeleteDir(Path.Combine(FrdPaths.ModsDir, @"scripts\leonida_dispatch"), ref deleted);
            }
            else if (k == "sande")
            {
                SafeDeleteFile(Path.Combine(FrdPaths.ScriptsDir, "sandevistan.luau"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.DisabledScriptsDir, "sandevistan.luau"), ref deleted);
                SafeDeleteDir(Path.Combine(FrdPaths.ScriptsDir, "sandevistan"), ref deleted);
                SafeDeleteDir(Path.Combine(FrdPaths.ScriptsDir, @"lib\sandevistan"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, @"scripts\sandevistan.luau"), ref deleted);
                SafeDeleteDir(Path.Combine(FrdPaths.ModsDir, @"scripts\sandevistan"), ref deleted);
                SafeDeleteDir(Path.Combine(FrdPaths.ModsDir, @"scripts\lib\sandevistan"), ref deleted);
            }
            else if (k == "spider")
            {
                SafeDeleteFile(Path.Combine(FrdPaths.ScriptsDir, "spidervi.luau"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.DisabledScriptsDir, "spidervi.luau"), ref deleted);
                SafeDeleteDir(Path.Combine(FrdPaths.ScriptsDir, "spidervi"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, @"scripts\spidervi.luau"), ref deleted);
                SafeDeleteDir(Path.Combine(FrdPaths.ModsDir, @"scripts\spidervi"), ref deleted);
                string sLib = Path.Combine(FrdPaths.ScriptsDir, "lib");
                if (Directory.Exists(sLib)) foreach (string f in Directory.GetFiles(sLib, "spidervi_*")) SafeDeleteFile(f, ref deleted);
                string mLib = Path.Combine(FrdPaths.ModsDir, @"scripts\lib");
                if (Directory.Exists(mLib)) foreach (string f in Directory.GetFiles(mLib, "spidervi_*")) SafeDeleteFile(f, ref deleted);
            }
            else if (k == "hustle")
            {
                SafeDeleteFile(Path.Combine(FrdPaths.PluginsDir, "drug-inv.asi"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.DisabledPluginsDir, "drug-inv.asi"), ref deleted);
                SafeDeleteDir(Path.Combine(FrdPaths.ScriptsDir, "drug_sounds"), ref deleted);
                SafeDeleteDir(Path.Combine(FrdPaths.ModsDir, @"scripts\drug_sounds"), ref deleted);
                foreach (string dir in new string[] { FrdPaths.ScriptsDir, FrdPaths.DisabledScriptsDir, Path.Combine(FrdPaths.ScriptsDir, ".data"), Path.Combine(FrdPaths.ModsDir, "scripts") })
                    if (Directory.Exists(dir)) foreach (string f in Directory.GetFiles(dir, "drug_*")) SafeDeleteFile(f, ref deleted);
            }
            else if (k == "carry")
            {
                SafeDeleteFile(Path.Combine(FrdPaths.ScriptsDir, "open_carry.luau"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.DisabledScriptsDir, "open_carry.luau"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ScriptsDir, "open_carry.png"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ScriptsDir, @".data\open_carry.json"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, @"scripts\open_carry.luau"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, @"scripts\open_carry.png"), ref deleted);
                foreach (string dir in new string[] { Path.Combine(FrdPaths.ScriptsDir, "lib"), Path.Combine(FrdPaths.ModsDir, @"scripts\lib") })
                    if (Directory.Exists(dir)) foreach (string f in Directory.GetFiles(dir, "meerab_carry_*")) SafeDeleteFile(f, ref deleted);
            }
            else if (k == "cars")
            {
                foreach (string fn in new string[] { "meerab_plates.asi", "meerab_room.asi", "meerab_log.asi" })
                {
                    SafeDeleteFile(Path.Combine(FrdPaths.PluginsDir, fn), ref deleted);
                    SafeDeleteFile(Path.Combine(FrdPaths.DisabledPluginsDir, fn), ref deleted);
                }
                SafeDeleteFile(Path.Combine(FrdPaths.ScriptsDir, "meerab_cars.luau"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.DisabledScriptsDir, "meerab_cars.luau"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, @"scripts\meerab_cars.luau"), ref deleted);
                foreach (string dir in new string[] { Path.Combine(FrdPaths.ScriptsDir, "lib"), Path.Combine(FrdPaths.ModsDir, @"scripts\lib") })
                    if (Directory.Exists(dir)) foreach (string f in Directory.GetFiles(dir, "meerab_cars_*")) SafeDeleteFile(f, ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, "packs.json"), ref deleted);
                SafeDeleteDir(Path.Combine(FrdPaths.ModsDir, "vise"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.EngineRoot, "MeerabCars.log"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.EngineRoot, "MeerabCars.crash"), ref deleted);
            }
            else if (k == "realcars")
            {
                SafeDeleteFile(Path.Combine(FrdPaths.EngineRoot, "hid.dll"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, "hid.dll"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.DisabledModsDir, "hid.dll"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.DisabledModsDir, "_proxy_hid.dll"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.CoreModBackupDir, "paused_hid.dll"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, "CHANGES.txt"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, "LICENSE.txt"), ref deleted);
                SafeDeleteDir(Path.Combine(FrdPaths.ModsDir, "Meerab"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.EngineRoot, "realcars-loader.log"), ref deleted);
            }
            else if (k == "fightar")
            {
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, "MeerabFightClub.dll"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.DisabledModsDir, "MeerabFightClub.dll"), ref deleted);
                SafeDeleteDir(Path.Combine(FrdPaths.ModsDir, "FightClub"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, "MeerabFightClub.log"), ref deleted);
            }
            else if (k == "shopsar")
            {
                SafeDeleteDir(Path.Combine(FrdPaths.PluginsDir, "ExtendedShops"), ref deleted);
            }
            else if (k == "subs")
            {
                SafeDeleteFile(Path.Combine(FrdPaths.PluginsDir, "radio_subtitles.asi"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.DisabledPluginsDir, "radio_subtitles.asi"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.PluginsDir, "radio_subtitles.ini"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.PluginsDir, "radio_subtitles_asi.log"), ref deleted);
                SafeDeleteDir(Path.Combine(FrdPaths.PluginsDir, "lang"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ScriptsDir, "radio_subtitles.luau"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.DisabledScriptsDir, "radio_subtitles.luau"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, @"scripts\radio_subtitles.luau"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ScriptsDir, @"fonts\subtitle_bold.ttf"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, @"scripts\fonts\subtitle_bold.ttf"), ref deleted);
            }
            else if (k == "vise")
            {
                SafeDeleteFile(Path.Combine(FrdPaths.ScriptsDir, @"fonts\meerab_ar.ttf"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ScriptsDir, @"fonts\meerab_la.ttf"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, @"scripts\fonts\meerab_ar.ttf"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, @"scripts\fonts\meerab_la.ttf"), ref deleted);
            }

            PruneEmptyDirectories(FrdPaths.ModsDir);
            PruneEmptyDirectories(FrdPaths.PluginsDir);
            PruneEmptyDirectories(FrdPaths.ScriptsDir);
            return deleted;
        }

        public static bool IsLibraryPackInstalled(ModPackInfo pack)
        {
            if (pack == null) return false;
            string k = (pack.PackKey ?? "").ToLowerInvariant();
            if (k == "subs") return File.Exists(Path.Combine(FrdPaths.PluginsDir, @"lang\ar-SA.tsv")) && (File.Exists(Path.Combine(FrdPaths.PluginsDir, "radio_subtitles.asi")) || File.Exists(Path.Combine(FrdPaths.DisabledPluginsDir, "radio_subtitles.asi")));
            if (k == "shopsar") return File.Exists(Path.Combine(FrdPaths.PluginsDir, @"ExtendedShops\languages\ar.po"));
            if (k == "fightar") return Directory.Exists(Path.Combine(FrdPaths.ModsDir, @"FightClub\ui\meerab"));
            if (k == "cars") return File.Exists(Path.Combine(FrdPaths.PluginsDir, "meerab_plates.asi")) || File.Exists(Path.Combine(FrdPaths.DisabledPluginsDir, "meerab_plates.asi"));
            if (k == "carry") return File.Exists(Path.Combine(FrdPaths.ScriptsDir, "open_carry.luau")) || File.Exists(Path.Combine(FrdPaths.DisabledScriptsDir, "open_carry.luau"));
            if (k == "vise") return File.Exists(Path.Combine(FrdPaths.ScriptsDir, @"fonts\meerab_ar.ttf"));
            if (k == "police") return File.Exists(Path.Combine(FrdPaths.ScriptsDir, "leonida_dispatch.luau")) || File.Exists(Path.Combine(FrdPaths.DisabledScriptsDir, "leonida_dispatch.luau"));
            if (k == "sande") return File.Exists(Path.Combine(FrdPaths.ScriptsDir, "sandevistan.luau")) || File.Exists(Path.Combine(FrdPaths.DisabledScriptsDir, "sandevistan.luau"));
            if (k == "spider") return File.Exists(Path.Combine(FrdPaths.ScriptsDir, "spidervi.luau")) || File.Exists(Path.Combine(FrdPaths.DisabledScriptsDir, "spidervi.luau")) || File.Exists(Path.Combine(FrdPaths.ScriptsDir, @"lib\spidervi_core.luau"));
            if (k == "hustle") return File.Exists(Path.Combine(FrdPaths.PluginsDir, "drug-inv.asi")) || File.Exists(Path.Combine(FrdPaths.DisabledPluginsDir, "drug-inv.asi")) || File.Exists(Path.Combine(FrdPaths.ScriptsDir, "drug_menu.luau"));
            if (k == "realcars") return File.Exists(Path.Combine(FrdPaths.EngineRoot, "hid.dll")) || File.Exists(Path.Combine(FrdPaths.ModsDir, "hid.dll")) || File.Exists(Path.Combine(FrdPaths.DisabledModsDir, "_proxy_hid.dll"));
            return false;
        }

        public static int CleanOrphanModFiles()
        {
            FrdPaths.EnsureDirectories();
            int cleaned = 0;

            // Remove legacy duplicate mirrors & stray proxy copies inside Engine\mods
            SafeDeleteDir(Path.Combine(FrdPaths.ModsDir, "scripts"), ref cleaned);
            SafeDeleteDir(Path.Combine(FrdPaths.ModsDir, "vise"), ref cleaned);
            SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, "xinput1_4.dll"), ref cleaned);
            SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, "vise.ini"), ref cleaned);
            SafeDeleteFile(Path.Combine(FrdPaths.ModsDir, "vise-bundle.json"), ref cleaned);

            // Remove any orphan mod folders detected by ScanMods
            List<ModItemInfo> scanned = ScanMods();
            for (int i = 0; i < scanned.Count; i++)
            {
                if (scanned[i].SourceCategory == "Orphan")
                    SafeDeleteDir(scanned[i].FullPath, ref cleaned);
            }

            // Sweep mod .log and .crash clutter across Engine, mods, and plugins
            string[] logRoots = new string[] { FrdPaths.ModsDir, FrdPaths.PluginsDir };
            for (int r = 0; r < logRoots.Length; r++)
            {
                if (!Directory.Exists(logRoots[r])) continue;
                foreach (string f in Directory.GetFiles(logRoots[r], "*.log")) SafeDeleteFile(f, ref cleaned);
                foreach (string f in Directory.GetFiles(logRoots[r], "*.crash")) SafeDeleteFile(f, ref cleaned);
            }
            string[] rootLogs = new string[] { "MeerabCars.crash", "MeerabCars.log", "realcars-loader.log", "vise.log", "gtavi_ar.log" };
            for (int i = 0; i < rootLogs.Length; i++)
                SafeDeleteFile(Path.Combine(FrdPaths.EngineRoot, rootLogs[i]), ref cleaned);

            PruneEmptyDirectories(FrdPaths.ModsDir);
            PruneEmptyDirectories(FrdPaths.PluginsDir);
            PruneEmptyDirectories(FrdPaths.ScriptsDir);
            return cleaned;
        }

        public static int RemoveBulkMods(bool keepArabicCore)
        {
            FrdPaths.EnsureDirectories();
            BackupCoreArabicAndViseIfPresent();
            int deleted = 0;

            if (keepArabicCore)
            {
                // 1. Uninstall all non-Arabic gameplay/car/menu packs cleanly
                string[] addonKeys = new string[] { "police", "sande", "spider", "hustle", "realcars", "carry", "fightar" };
                List<ModPackInfo> lib = ScanModLibrary();
                for (int k = 0; k < addonKeys.Length; k++)
                {
                    string zip = null;
                    for (int i = 0; i < lib.Count; i++)
                        if (string.Equals(lib[i].PackKey, addonKeys[k], StringComparison.OrdinalIgnoreCase)) zip = lib[i].ZipPath;
                    deleted += UninstallLibraryPackByKey(addonKeys[k], zip);
                }

                // 2. Delete all non-Arabic items (Kerosene, DriveHUD, custom DLL/ASI/LUAU, and orphans)
                List<ModItemInfo> items = ScanMods();
                for (int i = 0; i < items.Count; i++)
                {
                    if (!items[i].IsArabicCore)
                        deleted += DeleteMod(items[i]);
                }

                // 3. Re-enable any disabled core Arabic modules so story/world translation works cleanly
                string[] arMods = new string[] { "MeerabArabic.dll", "MeerabNative-room.dll", "ViceHook.dll" };
                for (int i = 0; i < arMods.Length; i++)
                {
                    string dis = Path.Combine(FrdPaths.DisabledModsDir, arMods[i]);
                    string act = Path.Combine(FrdPaths.ModsDir, arMods[i]);
                    string bk = Path.Combine(FrdPaths.CoreModBackupDir, arMods[i]);
                    if (!File.Exists(act))
                    {
                        if (File.Exists(dis)) File.Move(dis, act);
                        else if (File.Exists(bk)) File.Copy(bk, act, true);
                    }
                }
                EnsureViseRuntimeActive();
                deleted += CleanOrphanModFiles();
            }
            else
            {
                // 100% Pure Vanilla Mode: remove all mods, plugins, scripts, and sideloaded proxy DLLs
                SafeDeleteFile(Path.Combine(FrdPaths.EngineRoot, "hid.dll"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.EngineRoot, "xinput1_4.dll"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.CoreModBackupDir, "paused_xinput1_4.dll"), ref deleted);
                SafeDeleteFile(Path.Combine(FrdPaths.CoreModBackupDir, "paused_hid.dll"), ref deleted);

                string[] wipeDirs = new string[] { FrdPaths.ModsDir, FrdPaths.PluginsDir, FrdPaths.ScriptsDir };
                for (int d = 0; d < wipeDirs.Length; d++)
                {
                    if (!Directory.Exists(wipeDirs[d])) continue;
                    foreach (string f in Directory.GetFiles(wipeDirs[d]))
                        SafeDeleteFile(f, ref deleted);
                    foreach (string sub in Directory.GetDirectories(wipeDirs[d]))
                        SafeDeleteDir(sub, ref deleted);
                }

                FrdPaths.EnsureDirectories();
                deleted += CleanOrphanModFiles();
            }

            return deleted;
        }

        public static int InjectAllLibraryPacks()
        {
            EnsureViseRuntimeActive();
            List<ModPackInfo> packs = ScanModLibrary();
            int total = 0;
            for (int i = 0; i < packs.Count; i++)
                total += InstallLibraryPack(packs[i]);
            return total;
        }
    }

    public static class FrdLocalization
    {
        public static void SyncArabicFilesAndRtl(bool enableRtl)
        {
            try
            {
                // Remove obsolete winmm.dll old Arabic proxy if present so MeerabArabic.dll v9.0.13 (458,600 entries + RTL) runs cleanly
                string winmm = Path.Combine(FrdPaths.EngineRoot, "winmm.dll");
                if (File.Exists(winmm))
                {
                    byte[] wb = File.ReadAllBytes(winmm);
                    if (Encoding.ASCII.GetString(wb).IndexOf("gtavi_ar", StringComparison.OrdinalIgnoreCase) >= 0)
                        File.Delete(winmm);
                }

                string rtlOff = Path.Combine(FrdPaths.EngineRoot, "gtavi_ar_rtl_off.txt");
                if (enableRtl)
                {
                    if (File.Exists(rtlOff)) File.Delete(rtlOff);
                }
                else
                {
                    if (!File.Exists(rtlOff)) File.WriteAllText(rtlOff, "1");
                }
            }
            catch { }
        }

        public static string VerifyTitleExeIntegrity(string gameDir, bool isAr, out bool isOfficial1021)
        {
            isOfficial1021 = false;
            if (string.IsNullOrWhiteSpace(gameDir)) return "";
            string exe = Path.Combine(gameDir, "game_scarlett_master.exe");
            if (!File.Exists(exe)) return "";
            try
            {
                FileInfo fi = new FileInfo(exe);
                using (FileStream fs = File.OpenRead(exe))
                {
                    byte[] hdr = new byte[1024];
                    if (fs.Read(hdr, 0, hdr.Length) >= 512)
                    {
                        int pe = BitConverter.ToInt32(hdr, 0x3C);
                        if (pe > 0 && pe + 12 < hdr.Length)
                        {
                            uint ts = BitConverter.ToUInt32(hdr, pe + 8);
                            if (fi.Length == 120181760L && ts == 0x6AF783D4u)
                            {
                                isOfficial1021 = true;
                                return isAr
                                    ? "تم التحقق: نسخة أصلية نظيفة ومعتمدة (Series X 1.0.2.1 • سليمة 100%)"
                                    : "Verified Clean Retail Build (Series X 1.0.2.1 • 100% Authentic)";
                            }
                        }
                    }
                }
                return isAr
                    ? "تنبيه: ملف game_scarlett_master.exe معدّل أو من بناء مختلف (يفضّل النسخة الخام 120,181,760 بايت)"
                    : "Notice: game_scarlett_master.exe is modified or non-standard build (expected 120,181,760 bytes)";
            }
            catch { return ""; }
        }

        public static int CountActiveArabicModules()
        {
            int n = 0;
            if (File.Exists(Path.Combine(FrdPaths.ModsDir, "MeerabArabic.dll")) && File.Exists(Path.Combine(FrdPaths.EngineRoot, "gtavi_ar_dict.bin"))) n++;
            if (File.Exists(Path.Combine(FrdPaths.EngineRoot, "gtavi_ar_font.cfx"))) n++;
            if (File.Exists(Path.Combine(FrdPaths.PluginsDir, @"lang\ar-SA.tsv")) && File.Exists(Path.Combine(FrdPaths.PluginsDir, "radio_subtitles.asi"))) n++;
            if (File.Exists(Path.Combine(FrdPaths.PluginsDir, @"ExtendedShops\languages\ar.po"))) n++;
            if (Directory.Exists(Path.Combine(FrdPaths.ModsDir, @"FightClub\ui\meerab"))) n++;
            if (File.Exists(Path.Combine(FrdPaths.PluginsDir, "meerab_plates.asi"))) n++;
            if (File.Exists(Path.Combine(FrdPaths.ScriptsDir, @"fonts\meerab_ar.ttf")) && File.Exists(Path.Combine(FrdPaths.EngineRoot, "vise_core.dll")) && File.Exists(Path.Combine(FrdPaths.EngineRoot, "xinput1_4.dll"))) n++;
            return n;
        }

        public static int RepairAllArabicLocalizationPacks()
        {
            SyncArabicFilesAndRtl(true);
            FrdMods.EnsureViseRuntimeActive();

            int total = 0;
            string[] coreAr = new string[] { "MeerabArabic.dll", "MeerabNative-room.dll", "ViceHook.dll", "ViceHook.ini" };
            for (int i = 0; i < coreAr.Length; i++)
            {
                string act = Path.Combine(FrdPaths.ModsDir, coreAr[i]);
                string dis = Path.Combine(FrdPaths.DisabledModsDir, coreAr[i]);
                string bk = Path.Combine(FrdPaths.CoreModBackupDir, coreAr[i]);
                try
                {
                    if (!File.Exists(act))
                    {
                        if (File.Exists(dis)) { File.Move(dis, act); total++; }
                        else if (File.Exists(bk)) { File.Copy(bk, act, true); total++; }
                    }
                }
                catch { }
            }

            List<ModPackInfo> packs = FrdMods.ScanModLibrary();
            string[] arKeys = new string[] { "vise", "subs", "shopsar", "fightar", "cars", "carry" };
            for (int k = 0; k < arKeys.Length; k++)
            {
                for (int i = 0; i < packs.Count; i++)
                {
                    if (string.Equals(packs[i].PackKey, arKeys[k], StringComparison.OrdinalIgnoreCase))
                        total += FrdMods.InstallLibraryPack(packs[i]);
                }
            }
            return total;
        }
    }

    public class ModPackInfo
    {
        public string FileName;
        public string PackKey;
        public string TitleAr;
        public string TitleEn;
        public string DescAr;
        public string DescEn;
        public string ZipPath;
        public long SizeBytes;
    }
}
