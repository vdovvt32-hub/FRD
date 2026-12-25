<div align="center">

<img src="docs/assets/icon.png" alt="FRD Engine" width="88" />

# FRD Engine — Vice Edition (`v1.6.0`)

**مركز تحكم وتشغيل ثنائي اللغة (عربي / إنجليزي) مع تعرّف ذكي على الأجهزة وقائمة FRD جانبية داخل اللعبة وتحديثات موقّعة رقمياً**  
**Bilingual (Arabic / English) Windows x64 Control Center with Smart Hardware Auto-Tuning & Signed Updates**

[![Version](https://img.shields.io/badge/release-v1.6.0-E11D74?style=flat-square)](https://frd-update-server.orde-eter-ot.workers.dev)
[![AutoTuner](https://img.shields.io/badge/auto--tuner-GPU%20%7C%20VRAM%20%7C%20Hz-0EA5E9?style=flat-square)](https://github.com/vdovvt32-hub/FRD)
[![Signature](https://img.shields.io/badge/signed-RSA--3072%20%2B%20SHA--256-22C55E?style=flat-square)](#أمن-التحديثات-وحماية-التطبيق)
[![License](https://img.shields.io/badge/license-GPL--3.0-64748B?style=flat-square)](LICENSE)

[**الموقع الرسمي / Official Site**](https://frd-update-server.orde-eter-ot.workers.dev) · [**تحميل FRD.exe / Download**](https://frd-update-server.orde-eter-ot.workers.dev/v1/download/v1.6.0/FRD.exe) · [**بيان التوقيع / Manifest**](https://frd-update-server.orde-eter-ot.workers.dev/v1/manifest.json)

**Copyright © 2026 Forde_Reter ([vdovvt32-hub](https://github.com/vdovvt32-hub))**

</div>

---

## واجهة التطبيق / Application Screenshots

| الواجهة العربية (RTL) | English Interface (LTR) |
| :---: | :---: |
| ![Home Arabic](docs/assets/home.png) | ![Home English](docs/assets/home-en.png) |

| الرسوميات والأداء (DLSS 4 / FSR / XeSS) | نظام التحديث المغلق والموقّع |
| :---: | :---: |
| ![Graphics](docs/assets/graphics.png) | ![Locked Updater](docs/assets/updates.png) |

---

## أبرز المزايا / Key Capabilities

- **تعرّف ذكي تلقائي على الأجهزة (`Smart Hardware Auto-Tuner`):** يكتشف كرت الشاشة (`NVIDIA RTX 50/40/30/20`، `GTX`، `AMD Radeon RX`، `Intel Arc`، والكروت المدمجة)، حجم `VRAM` الفعلي، خيوط المعالج (`X3D`)، الذاكرة `RAM`، ودقة وتردد الشاشة (`60Hz` حتى `240Hz+` و`Ultrawide` و`4K`) ليضبط أفضل دقة وسلاسة لكل جهاز تلقائياً.
- **قائمة `FRD` الجانبية داخل اللعبة (`F10` / `F9`):** قائمة إعدادات جانبية حية ولوحة أداء مدمجة بهوية `FRD` بالكامل.
- **ثنائي اللغة بالكامل (`العربية` / `English`):** تبديل لحظي لاتجاه الواجهة (`RTL` / `LTR`) وجميع القوائم والأدوات من الشريط العلوي بدون إعادة تشغيل.
- **هوية بصرية مستوحاة من فاي ستي (Vice Edition):** رسوميات متجهية أصلية (`WPF Vector Paths`) لأفق الغروب ونخيل ميامي بدقة كاملة على جميع الشاشات.
- **واجهة مقفلة ومحمية ضد العبث:** لا توجد حقول روابط قابلة للتعديل أو الحذف ولا محررات نصية خام؛ رابط التحديث الرسمي مدمج ومقفل داخلياً، ومسار اللعبة والأزرار تُضبط عبر قوائم وأزرار آمنة فقط.
- **تنظيم الإطارات والمؤثرات (`FRD-Core x64`):** تنظيم الإطارات السلس (`LARP_FRAME_PACING`)، مؤقت إطارات عالي الدقة (`LARP_FRAME_WAITABLE_TIMER`)، وإصلاح المطر والسماء (`LARP_RAIN_FIX`).
- **فحص وتوثيق المكتبات (`SHA-256`):** تحقق تلقائي من `Direct3D 12 Agility SDK 1.620.2` و`DLSS 310.9.16` و`Streamline 2.14.16` و`Reflex 2`.

---

## أمن التحديثات وحماية التطبيق

- **رابط رسمي مقفل (`Hard-Pinned HTTPS`):** مدمج كقيمة ثابتة داخل [`FrdUpdater.cs`](SDK/frd-desktop-app/FrdUpdater.cs) ولا يقرأ أي رابط خارجي من ملفات الإعدادات.
- **توقيع رقمي `RSA-3072` (`SHA-256`):** يرفض `FRD.exe` أي تحديث لا يطابق المفتاح العام المدمج؛ والمفتاح الخاص محفوظ خارج المستودع تماماً.
- **تحقق مزدوج + رجوع تلقائي (`Rollback`):** فحص حجم الملف وبصمة `SHA-256` قبل النسخ وبعده مع حفظ نسخة احتياطية في `Engine\backups`.

---

## البناء المحلي / Local Build

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\build-frd.ps1
.\FRD.exe --selftest
```

---

## الحقوق والتراخيص / Copyright & Licensing

- **FRD Engine UI, Updater & Tooling:** Copyright © 2026 **Forde_Reter** ([vdovvt32-hub](https://github.com/vdovvt32-hub)).
- **Compatibility Runtime (`SDK/`):** Derived from upstream `larp` / open-source compatibility layer under **GPL-3.0-or-later**. See [`LICENSE`](LICENSE) and [`NOTICE`](NOTICE).
