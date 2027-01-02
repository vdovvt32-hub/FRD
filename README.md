<div align="center">

<img src="docs/assets/icon.png" alt="FRD Engine" width="92" />

# FRD Engine — Ultimate Vice Edition (`v2.3.0`)

**بورت ومثبّت رسمي متكامل لنظام ويندوز 64-بت ثنائي اللغة (عربي / إنجليزي) مع تطبيق حي للإعدادات، حفظ واستيراد التقدم والمودات، إغلاق آمن، وقائمة FRD جانبية داخل اللعبة**  
**Complete Bilingual (Arabic / English) Windows x64 Port & Setup Installer with Live Settings Hot-Reload, Savegame & Mod Manager, Safe Shutdown & Signed Updates**

[![Version](https://img.shields.io/badge/release-v2.3.0-FF2E93?style=flat-square)](https://frd-update-server.orde-eter-ot.workers.dev)
[![Setup](https://img.shields.io/badge/installer-FRD--Setup.exe-0EA5E9?style=flat-square)](https://frd-update-server.orde-eter-ot.workers.dev/v1/download/v2.3.0/FRD-Setup.exe)
[![Signature](https://img.shields.io/badge/signed-RSA--3072%20%2B%20SHA--256-22C55E?style=flat-square)](#أمن-التحديثات-وحماية-التطبيق)
[![License](https://img.shields.io/badge/license-GPL--3.0-64748B?style=flat-square)](LICENSE)

[**الموقع الرسمي / Official Site**](https://frd-update-server.orde-eter-ot.workers.dev) · [**تحميل المثبّت الكامل FRD-Setup.exe**](https://frd-update-server.orde-eter-ot.workers.dev/v1/download/v2.3.0/FRD-Setup.exe) · [**بيان التوقيع / Manifest**](https://frd-update-server.orde-eter-ot.workers.dev/v1/manifest.json)

**Copyright © 2026 Forde_Reter ([vdovvt32-hub](https://github.com/vdovvt32-hub))**

</div>

---

## واجهة التطبيق / Application Screenshots

| الواجهة العربية (RTL) | English Interface (LTR) |
| :---: | :---: |
| ![Home Arabic](docs/assets/home.png) | ![Home English](docs/assets/home-en.png) |

| الرسوميات والتطبيق الحي | إدارة واستيراد ملفات الحفظ |
| :---: | :---: |
| ![Graphics](docs/assets/graphics.png) | ![Saves](docs/assets/saves.png) |

---

## أبرز مزايا الإصدار `v2.3.0` / Key Capabilities

- **محرك الإزالة الجذرية الشاملة للمودات (`Surgical Deep Mod Uninstaller & Vanilla Reset`):** فحص وإدارة موحّدة لمودات `.dll` و`.asi` وملفات التحميل الجانبي (`Proxy DLLs` مثل `hid.dll`) وإضافات وسكربتات `VISE 1.2` (`.asi` / `.luau`) ومجلدات المخلفات، مع إزالة جذرية تحذف المجلدات المرافقة بالكامل، وإزالة فردية لأي حزمة من الحزم الـ `11`، وأزرار فورية لـ **إزالة المودات الإضافية مع بقاء التعريب** أو **الوضع الخام `100%` بدون أي مودات** مع نسخ احتياطي تلقائي لملفات التعريب لاستعادتها بأي وقت.

- **محرك الدقة الفائقة الحقيقية (`True 2K/4K Super-Resolution & Mip-Bias Engine`):** يرفع دقة الرندر الفعلي للـ Backbuffer إلى `2560x1440` (`ultra-2k`) أو `3840x2160` (`ultra-4k`) مع `DLSS 4 Ultra Quality`، انحياز خامات سالب (`manual_mip_bias = -0.5 / -1`)، مضاعفة مسافة تحميل خامات `Ultra` على المباني والمركبات (`tex_lod_scale = 2x` و`40` ترقية/إطار)، وإلغاء ضبابية العمق (`depth_of_field = off`) وتعتيم الأطراف.
- **تعريب شامل لملفات اللعبة بـ 7 طبقات ولوحة خط `4K` (`458,600` نص + `VISE 1.2`):** تعريب كامل للقصة والحوارات بتخطيط `RTL` أصلي، مع دمج مسبق لترجمة الراديو والمحادثات (`ar-SA.tsv`)، المحلات والمتاجر (`ar.po`)، الحلبة القتالية (4 حلبات)، أسماء ولوحات السيارات، عجلة الأسلحة، عداد السرعة `DriveHUD`، ومحرك سكربتات `VISE 1.2` بلوحة واجهة وترجمة `3840x2160` (`LARP_4K_UI_PLANE=1`).

- **ترقية النواة المزدوجة (`FRD-Core 1.1.6` + `Direct Native D3D12 Renderer`):** اختيار فوري بين الوضع القياسي المتوافق مع جميع المودات والتعريب والوضع الأصلي المباشر (`Native D3D12`) الأقل حملاً على المعالج مع **`184` مظللاً** محدثاً ومكتبة `SDL 3.4.20`.
- **حقن ذكي للتخزينات والمودات والتعريب:** دمج تلقائي لـ **`16` تخزينة قصة جاهزة (`starter-saves.zip`)** تُحقن تلقائياً عند التثبيت أو بضغطة زر، مع دعم كامل لتعريب `Meerab 1.0.36` ومكتبة مودات مدمجة (`11` حزمة جاهزة للحقن بضغطة واحدة) و`ViceHook`.
- **حماية مضاعفة ضد كراش الكرت (`0x887A0006`) وامتلاء `12GB VRAM`:** منع تعارض طوابير `DX12 Relay Fences` تلقائياً مع `DLSS 3x/4x` وإيقاف `Frame Warp` / `Ray Reconstruction` المتعارضة، وحماية الكروت `8–12GB` مع حزم السيارات الثقيلة.

- **مثبّت رسمي متكامل (`FRD-Setup.exe`):** يثبّت البورت كاملاً (`FRD.exe` + `Engine\FRD-Core.exe` + `Direct3D 12 Agility SDK 1.620.2` + `183` مظللاً) في حزمة واحدة، وينشئ تلقائياً **أيقونة `FRD Engine` على سطح المكتب** وفي قائمة ابدأ مع الحفاظ التام على تخزيناتك عند الترقية.
- **تطبيق فعلي وفوري للإعدادات (`Live Atomic Hot-Reload`):** أي تغيير في الدقة أو `DLSS / FSR / XeSS` أو الظلال أو كثافة المشاة والمركبات يُكتب ذرياً فوراً إلى `settings.ini` ويتزامن بالاتجاهين مع **قائمة `FRD` الجانبية داخل اللعبة (`F10`)** بدون إعادة تشغيل وبدون أي تقييد للدقة (`1080p` حتى `4K`).
- **شعار وهوية `FRD` الأصلية بالكامل:** شعار `[F]` متجهي مدمج داخل قائمة `F10` الجانبية ولوحة `F9` وأيقونة التطبيق ولوحة `GTA VI / Vice City` الفنية في الواجهة الرئيسية.
- **حفظ مستمر للتقدم واستيراد التخزينات (`Saves & Progress`):** حفظ تلقائي مستمر في `Engine\data\7952987A\saves`، نسخ احتياطي تلقائي قبل التشغيل وعند الإغلاق، واستيراد فوري لملفات الحفظ الخارجية (`.zip` أو مجلد أو ملف `SARC`) مع فك أقفال القراءة تلقائياً.
- **إدارة وتثبيت المودات (`Mods Manager`):** إضافة وتفعيل وتعطيل مودات `.dll` و`.asi` وحزم `.zip` (بما يشمل المجلدات المرفقة وملفات `.ini` ودعم `ViceHook.dll`) مع حماية مكتبات المحرك الأساسية.
- **حماية الإقلاع والإغلاق الآمن (`Self-Healing & Safe Shutdown`):** تنظيف أقفال الجلسات التالفة والعمليات العالقة قبل التشغيل، وإغلاق اللعبة بأمان عبر `WM_CLOSE` لحفظ التقدم والمظللات قبل الإنهاء.
- **تحديثات رسمية مقفلة وموقّعة (`RSA-3072`):** رابط التحديث مدمج ومقفل ضد العبث مع تحقق رقمي مزدوج وبصمة `SHA-256` ورجوع تلقائي عند الطوارئ.

---

## هيكل ملفات البورت المنظّم / Clean Directory Structure

```text
FRD/
├── FRD.exe                 # مركز التحكم الرسمي (عربي / English)
├── Engine/
│   ├── FRD-Core.exe        # المحرك الأساسي x64 بشعار وقائمة FRD (F10 / F9)
│   ├── D3D12/              # Direct3D 12 Agility SDK 1.620.2
│   ├── shader-replace/     # 183 مظللاً محسّناً
│   ├── data/7952987A/      # ملفات الحفظ (saves) والإعدادات الحية (settings.ini)
│   ├── mods/               # إضافات ومودات .dll / .asi (مع مجلد disabled)
│   └── save-backups/       # النسخ الاحتياطية التلقائية واليدوية للتخزينات
├── Profiles/               # قوالب بروفايلات الأداء
├── SDK/                    # الكود المصدري الكامل للتطبيق والمثبّت والمحرك
├── scripts/                # أدوات البناء وتجميع المثبّت والتوقيع الرقمي
└── update-server/          # الموقع الرسمي وسيرفر التحديثات (Cloudflare Workers + KV)
```

---

## البناء المحلي وتجميع المثبّت / Local Build & Packaging

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\build-frd.ps1
.\FRD.exe --selftest
powershell -ExecutionPolicy Bypass -File .\scripts\build-installer.ps1
```

---

## الحقوق والتراخيص / Copyright & Licensing

- **FRD Engine UI, Installer, Updater & Tooling:** Copyright © 2026 **Forde_Reter** ([vdovvt32-hub](https://github.com/vdovvt32-hub)).
- **Compatibility Runtime (`SDK/`):** Derived from upstream open-source compatibility layer under **GPL-3.0-or-later**. See [`LICENSE`](LICENSE) and [`NOTICE`](NOTICE).
