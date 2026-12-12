# تقرير Assignment #02 – Combat System

**المشروع:** `Desktop\Assignment02_CombatSystem`
**نسخة Unity:** 6000.3.26f1 (Unity 6.3 LTS – نفس نسخة الصف)
**المشهد الرئيسي:** `Assets/_Project/Scenes/CombatScene.unity`
**الحالة:** اللعبة شغّالة وكل المتطلبات انفحصت تلقائياً وعدّت. **ضل تبديل الرسومات المؤقتة بأسِت من الـ Asset Store** (تفاصيل بالقسم 6).

---

## 1. ملخص سريع

- لعبة قتال 2D بين لاعب وعدو واحد.
- اللاعب بيمشي بـ **WASD** وبيضرب بـ **كليك يسار**.
- العدو بيلحق اللاعب، بيضرب كل ثانيتين، بيتألم لما ينضرب، وبيموت.
- عند بداية اللعبة بيظهر عدو عشوائي: **عادي** (ضرر 30) أو **قوي** (ضرر 60 ولونه أخضر).
- رسالة **You Won / You Lose** بنص الشاشة.
- البونس: العدو بعد ما يموت بيرمش ثانية وبيختفي.

---

## 2. شو بالضبط انعمل

### 2.1 تحليل الوظيفة
قرأنا ملف الوظيفة وكل المحاضرات (Coroutines, Prefab Variant, Animations, UI, Singleton/GameManager) وكود الصف (`Player.cs`, `UtilityFunctions.cs`)، وبنينا الحل **بس بالمواضيع اللي انشرحت بالصف** عشان شرط "ما تستعملوا أشياء ما أخذناها".

### 2.2 مشروع جديد
- مشروع 2D (URP) جديد بنفس الحزم تبع مشروع الصف، مع **Input System** و **TextMeshPro**.
- هيكل مجلدات مرتّب:

```
Assets/_Project/
  Animations/  Player/ (3 كليبات + Controller)   Enemy/ (5 كليبات + Controller)
  Art/Placeholder/  (سبرايتات مؤقتة – لازم تتبدل)
  Prefabs/     Enemy_Normal.prefab, Enemy_Strong.prefab (Variant)
  Scenes/      CombatScene.unity
  Scripts/     Combat/, Enemy/, Managers/, Player/, Utilities/
```

### 2.3 السكربتات (8 ملفات)

| ملف | الدور |
|---|---|
| `Scripts/Combat/Health.cs` | **سكربت صحة مشترك** للاعب والعدو. بيبدأ بـ 100، بيطبع القيمة الجديدة بالـ Console، ما بينزل تحت 0، وبيبعث `OnDamaged` / `OnDied` (SendMessage – من المحاضرة) |
| `Scripts/Combat/PunchHitbox.cs` | Collider اللكمة (Trigger). **مشترك** للاعب والعدو – الضرر والـ Tag من الـ Inspector. بيضرب مرة وحدة بكل لكمة |
| `Scripts/Player/Player.cs` | مبني على كود الصف: مشي WASD، لكمة بكليك يسار (Trigger `Punch`)، قلب الاتجاه، ضرر 50، وقف التحكم + "You Lose" لما يموت |
| `Scripts/Enemy/Enemy.cs` | لحاق اللاعب، هجوم بـ **Coroutine** كل 2 ثانية، Hurt بيلغي الهجوم وبيصفّر التايمر، موت، بونس الرمش والاختفاء |
| `Scripts/Enemy/EnemyAttackRange.cs` | ابن للعدو فيه Trigger – `OnTriggerEnter2D` / `OnTriggerExit2D` بيحكي للعدو إذا اللاعب بالمدى |
| `Scripts/Enemy/EnemySpawner.cs` | بيختار نوع عدو عشوائي (`Random.Range`) وبيعمل `Instantiate` بنقطة الظهور بالمشهد |
| `Scripts/Managers/GameManager.cs` | **Singleton** – بيعرض You Won / You Lose |
| `Scripts/Utilities/UtilityFunctions.cs` | `IsAnimationFinished` من الصف + `IsAnimationPlaying` |

**Good Practice المطبّق:**
- كل القيم مكشوفة بالـ Inspector (`[SerializeField]`): سرعة، ضرر، وقت بين الضربات، ألوان، أسماء الـ States، الرسائل.
- Null checks على كل الـ Components والـ References، وفحص قيم خارج المدى (ضرر سالب، سرعة سالبة...) مع تحذير بالـ Console.
- كود Modular: Health و PunchHitbox مشتركين، وكل مسؤولية بسكربت لحالها.

### 2.4 الأنيميشن
- **Player:** `PlayerIdle`, `PlayerWalk`, `PlayerPunch`
  - Parameters: `IsWalking` (Bool), `Punch` (Trigger)
  - Any State → Punch، و Punch → Idle بـ Exit Time.
- **Enemy:** `EnemyIdle`, `EnemyWalk`, `EnemyPunch`, `EnemyHurt`, `EnemyDie`
  - Punch/Hurt/Die بتشتغل بـ `animator.Play(...)` (من المحاضرة).
  - Punch → Idle و Hurt → Idle بـ Exit Time، و **Die بدون أي خروج** → بيضل على الأرض.
- **الـ Collider جوّا أنيميشن اللكمة:** كليبات `PlayerPunch` و `EnemyPunch` فيها Property `PunchHitbox → Is Active` بتشغّل الـ hitbox بفريمات الضربة بس وبتطفيه بعدها.

### 2.5 Prefabs و Prefab Variant
- `Enemy_Normal` – الأساسي: Tag = Enemy، Health 100، Attack Damage = 30، Tint = أبيض، فيه `PunchHitbox` و `AttackRange`.
- `Enemy_Strong` – **Prefab Variant** من الأساسي، بيغيّر بس: Attack Damage = 60، Tint = أخضر.

### 2.6 المشهد
- Main Camera (Orthographic)، أرضية، `Player` (Tag Player)، `EnemySpawnPoint`، `EnemySpawner` (فيه الـ 2 Prefabs)، `GameManager`.
- **Canvas** مع Canvas Scaler = Scale With Screen Size (1920×1080)، و `ResultText` (TextMeshPro) مع Anchor/Pivot بالنص → بيضل بالنص على كل أحجام الشاشة.
- نص صغير فوق على الشمال: "WASD - Move / Left Click - Punch".

### 2.7 فحص تلقائي
عملنا سكربت فحص مؤقت شغّل اللعبة بـ Play Mode (بالخلفية) وجرّب 4 جولات: خسارة وفوز ضد كل نوع عدو. بعد الفحص **انحذف** السكربت مع سكربت البناء المؤقت، فالمشروع فيه بس ملفات الوظيفة.

### 2.8 مشكلة انلقت وانصلحت
- الـ Tag `Enemy` ما كان معرّف بالمشروع → لكمة اللاعب كانت رح تمرق بدون ضرر. **انصلح** (انضاف الـ Tag وانحط على الـ Prefab).
- مدى هجوم العدو كان أكبر من مدى لكمة اللاعب بشوي → صغّرناه (Radius 0.5) عشان الطرفين يقدروا يصيبوا بعض.

---

## 3. نتائج الفحص (0 فشل)

| المتطلب | النتيجة |
|---|---|
| اختيار عشوائي لنوع العدو | ✔ طلع Normal (أبيض) و Strong (أخضر) |
| ضرر العدو العادي 30 | ✔ صحة اللاعب 100 → 70 → 40 → 10 → 0 |
| ضرر العدو القوي 60 + لون أخضر | ✔ 100 → 40 → 0 (ما نزلت تحت الصفر) |
| ثانيتين بين ضربات العدو | ✔ ~2.75 ثانية بين كل ضربة (2 انتظار + وقت أنيميشن اللكمة) |
| العدو بيلحق اللاعب وبيوقف بالمدى | ✔ |
| لكمة اللاعب 50 عن طريق Collider بالأنيميشن | ✔ صحة العدو 100 → 50 → 0 |
| Hurt بيلغي الهجوم وبيصفّر التايمر | ✔ الضربة التالية إجت 2.5 ثانية بعد الـ Hurt |
| ما بيضرب وهو Hurt / ميت | ✔ |
| أنيميشن Hurt و Die، والميت بيضل على الأرض | ✔ (الفيزياء بتنطفى) |
| You Lose لما صحة اللاعب 0 | ✔ |
| You Won لما صحة العدو 0 | ✔ |
| الرسالة بنص الشاشة | ✔ Anchors/Pivot = 0.5 |
| العدو بيوقف يضرب بعد موت اللاعب | ✔ |
| **بونس:** بيرمش ثانية وبيختفي | ✔ رمش 5 مرات واختفى بعد 0.97 ثانية |
| Log للصحة كل ما تتغير | ✔ مثلاً `Player health = 70` |

> الفحص التلقائي شغّل اللكمة مباشرة عن طريق الـ Animator (نفس اللي بيعمله الكليك). **الكيبورد والماوس نفسهم لازم تجرّبوهم بإيدكم** – بالقسم 5.

---

## 4. ملاحظات مهمة

- **تعارض بالوظيفة:** المتطلب بيقول "العدو الميت بيضل على الأرض"، والبونس بيقول "بيرمش وبيختفي". الخيار `Blink And Disappear` بسكربت `Enemy` مفعّل عشان البونس. لو بدكم تبينوا المتطلب الأساسي لحاله → شيلوا الصح عنه بالـ Prefab `Enemy_Normal`.
- **اتجاه السبرايت:** الشخصيات المؤقتة بتطلّع يمين. لو الأسِت الجديد بيطلّع شمال → شيلوا `Sprite Faces Right` بالعدو.
- **أسماء الـ States** بالـ Animator لازم تطابق اللي بالـ Inspector (`PlayerPunch`, `EnemyPunch`, `EnemyHurt`, `EnemyDie`).

---

## 5. قائمة شغلات لازم تنعمل / تتغير / تنفحص

### لازم تنعمل قبل التسليم
- [ ] **تنزيل باك شخصيات 2D من الـ Asset Store** (مجاني) فيه: idle, walk, punch, hurt, die. (الوظيفة بتطلب أسِت من الـ Asset Store.)
- [ ] **تبديل الرسومات المؤقتة** (التفاصيل بالقسم 6).
- [ ] حذف مجلد `Assets/_Project/Art/Placeholder` بعد التبديل.
- [ ] فتح المشروع مرة بـ Unity والتأكد إنه **ما في أي Error أحمر** بالـ Console.
- [ ] التأكد إنه **ما في مجلد `Editor` أو `AutoTest`** جوّا `_Project` (انحذفوا – بس تأكدوا).
- [ ] تسليم بدون مجلدات `Library`, `Temp`, `Logs`, `UserSettings`.
- [ ] كتابة أسماءكم (أنت وشريكك) وين ما بيطلب المحاضر.

### لازم تتغير (حسب الأسِت الجديد)
- [ ] الـ Sprite تبع اللاعب والعدو بالـ SpriteRenderer.
- [ ] الكليبات بـ `Animations/Player` و `Animations/Enemy` – فريمات جديدة.
- [ ] **إعادة إضافة `PunchHitbox → Is Active`** بكليب اللكمة الجديد (Active بفريم الضربة بس).
- [ ] مكان وحجم الـ `PunchHitbox` (قدّام الإيد) و الـ `CapsuleCollider2D` (الجسم) و الـ `AttackRange` حسب حجم الشخصية الجديدة.
- [ ] إعدادات السبرايت: Filter Mode = Point (لو Pixel Art)، Compression = None، Pivot = Bottom.
- [ ] `Sprite Faces Right` بالعدو حسب اتجاه الرسمة.
- [ ] (اختياري) لون الـ Tint الأخضر للعدو القوي لو ما بيبيّن منيح على الرسمة الجديدة.

### لازم تنفحص بإيدكم (Play)
- [ ] WASD بيحرّك اللاعب بكل الاتجاهات، والأنيميشن بيتبدل Idle ↔ Walk، والشخصية بتلف يمين/شمال.
- [ ] كليك يسار = لكمة، ولكمة وحدة بكل كليك.
- [ ] لكمة من بعيد (مش لازقة بالعدو) **ما** بتعمل ضرر.
- [ ] Console: صحة العدو 100 → 50 → 0 بلكمتين.
- [ ] Play كم مرة: مرة عادي ومرة أخضر (عشوائي).
- [ ] العدو بيلحقك، بيوقف قدامك، بيضرب كل ~2 ثانية.
- [ ] تبعد عنه → بيرجع يلحقك.
- [ ] تضربه قبل ما يضرب → بيلعب Hurt وبيستنى ثانيتين كاملين من جديد.
- [ ] عادي: 100 → 70 → 40 → 10 → 0 | قوي: 100 → 40 → 0.
- [ ] موت العدو → Die → بيرمش ثانية → بيختفي → **You Won** بالنص.
- [ ] موت اللاعب → **You Lose** بالنص، اللاعب بيوقف، العدو بيوقف يضرب.
- [ ] بالـ Game view جرّبوا أحجام (16:9, 4:3, Free Aspect) – الرسالة بتضل بالنص.

---

## 6. كيف تبدّلوا الرسومات بأسِت من الـ Asset Store

1. Asset Store → دوّروا على باك 2D مجاني لشخصية فيها punch/hurt/die → **Add to My Assets**.
2. Unity → `Window → Package Manager → My Assets` → Download → Import.
3. حطّوا السبرايتات بـ `Assets/_Project/Art/<اسم الباك>` (أو خلّوها بمجلد الباك).
4. لكل كليب بـ `Animations` (مثلاً `PlayerPunch`): افتحوا نافذة **Animation**، احذفوا مفاتيح الـ Sprite القديمة واسحبوا الفريمات الجديدة. **ما تحذفوا** خط `PunchHitbox : Is Active` – بس زبّطوا التوقيت على فريم الضربة.
5. بالـ Prefab `Enemy_Normal` وباللاعب بالمشهد: غيّروا الـ Sprite، وزبّطوا مكان/حجم الـ Colliders.
6. `Enemy_Strong` بياخد التغييرات أوتوماتيك (Variant) – بس تأكدوا إنه لسا ضرر 60 ولون أخضر.
7. اعملوا قائمة الفحص بالقسم 5 من جديد.
