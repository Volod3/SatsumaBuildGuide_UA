using System.Collections.Generic;

namespace SatsumaBuildGuideMod;

internal static class StepsFaData
{
	private static Step Find(List<Step> l, string id)
	{
		for (int i = 0; i < l.Count; i++)
		{
			if (l[i].Id == id)
			{
				return l[i];
			}
		}
		return null;
	}

	private static void P(List<Step> l, string phaseId, string title, string intro)
	{
		for (int i = 0; i < l.Count; i++)
		{
			if (!(l[i].PhaseId != phaseId))
			{
				l[i].PhaseTitleFa = title;
				l[i].PhaseIntroFa = intro;
			}
		}
	}

	private static void S(List<Step> l, string id, string text, string where, string tip, string tool, string[] notes)
	{
		Step step = Find(l, id);
		if (step == null)
		{
			return;
		}
		step.TextFa = text;
		step.WhereFa = where;
		step.TipFa = tip;
		step.ToolFa = tool;
		if (notes != null && step.Bolts != null)
		{
			for (int i = 0; i < notes.Length && i < step.Bolts.Length; i++)
			{
				step.Bolts[i].NoteFa = notes[i];
			}
		}
	}

	public static void Apply(List<Step> l)
	{
		P(l, "front", "جلوبندی", "از جک ماشین استفاده کن. قطعه\u200cها رو بر اساس سمت جدا نگه دار: FR, FL, RR, RL. برای رسیدن به پیچ\u200cهای مخفی Q و بعد C رو بزن.");
		P(l, "rear", "عقب\u200cبندی", "سمت چپ و راست با RL و RR مشخص شدن. قبل از نصب علامتش رو چک کن.");
		P(l, "steering", "فرمان", "خود\u0650 فرمان (steering wheel) هنوز لازم نیست؛ بعدا\u064b همراه برق نصب می\u200cشه.");
		P(l, "engine", "موتور و گیربکس", "توی گاراژ روی پایه\u200cی کنار دیوار بسازش. اول یه فیلتر روغن نو و یه تسمه\u200cی دینام از فروشگاه بخر.");
		P(l, "install", "نصب موتور روی ماشین", "چهار قطعه\u200cی آماده\u200cسازی (fuel strainer، هر دو master cylinder و brake lining) رو قبل از پایین آوردن موتور نصب کن. به جرثقیل کوچیک آبی و آچار 10 نیاز داری.");
		P(l, "electrics", "باتری و برق", "یه باتری نو از فروشگاه بخر. همه\u200cی سیم\u200cکشی از رول «Wiring Mess» روی قفسه\u200cی گاراژ میاد. برای وصل کردن: سر سیم رو روی یه قطعه نگه دار تا اسمش بیاد، F رو بزن، بعد همین کار رو روی قطعه\u200cی دوم بکن. ترتیب مهم نیست و بازی فقط اتصال درست رو قبول می\u200cکنه.");
		P(l, "body", "بدنه و داخل ماشین", "ترتیب این قطعه\u200cها مهم نیست؛ پس از کلید پرش بین بخش\u200cها و مرحله\u200cها هر جور راحتی استفاده کن.");
		P(l, "start", "اولین روشن کردن موتور", "بعد از اینکه موتور روشن شد، برو سراغ بخش تنظیم موتور.");
		P(l, "tune", "تنظیم موتور", "وقتی موتور روشن شد این بخش رو انجام بده.");
		S(l, "FS01", "ساب\u200cفریم (sled) رو زیر جای موتور آینده ببند. اول پیچ\u200cهای جلو، بعد پیچ\u200cهای عقب.", "پیچ\u200cهای عقب زیر رویه\u200cی داخل کابین، نزدیک پدال\u200cها مخفی هستن.", null, null, null);
		S(l, "FS02", "هر دو wishbone رو نصب کن و سفت کن.", null, null, null, new string[1] { "منبع: دو پیچ، متقارن. توی بازی چک کن که این تعداد برای هر سمته یا نه." });
		S(l, "FS03", "هر spindle رو نزدیک wishbone خودش بذار و سفت کن.", null, null, null, null);
		S(l, "FS04", "هر strut رو عمودی بالای wishbone بذار و به شاسی وصل کن.", null, null, null, null);
		S(l, "FS05", "پیچ\u200cهای روی spindle رو ببند.", null, null, null, null);
		S(l, "FS06", "دیسک ترمزها رو نصب کن ولی هنوز سفت نکن.", null, null, null, null);
		S(l, "FS07", "half shaftها رو با سر تخت به سمت داخل توی steering knuckle بشون. پیچ مخفی پشت ترمز رو سفت کن.", null, null, null, null);
		S(l, "FS08", "هر دو چرخ جلو رو ببند و سفت کن.", null, null, null, null);
		S(l, "RS01", "trailing armها رو نصب و سفت کن.", "جلوی محفظه\u200cی عقب.", null, null, null);
		S(l, "RS02", "روی نوک مشکی هر trailing arm یکی عمودی بذار. پیچ نداره.", null, null, null, null);
		S(l, "RS03", "عمودی روی trailing armها نصب\u200cشون کن. چپ و راست یکی هستن.", null, null, null, new string[2] { "به بدنه، از داخل صندوق", "به trailing arm" });
		S(l, "RS04", "هر طرف که خواستی. به trailing arm وصل و سفت کن.", null, null, null, null);
		S(l, "RS05", "چرخ\u200cهای عقب رو آخر ببند.", null, "منبع تعداد و سایز پیچ چرخ\u200cهای عقب رو نگفته. توی بازی چک کن و اینجا اضافه کن.", null, null);
		S(l, "ST01", "steering rack رو به sled ببند.", null, null, null, null);
		S(l, "ST02", "هر طرف که خواستی. افقی بین میله\u200cی وسط و ستون تعلیق قرارشون بده.", null, "آچار رو تکون بده تا نشانگر سبز بیاد، بعد با چرخ موس تنظیم کن.", null, new string[1] { "نقطه\u200cی مخفی روی ستون" });
		S(l, "ST03", "از داخل کابین نصبش کن و به میله\u200cی وسط وصل کن.", null, null, null, null);
		S(l, "EN01", "بلوک موتور و میل\u200cلنگ رو به هم وصل کن. پیچ نداره.", null, null, null, null);
		S(l, "EN02", "سه تا main bearing رو جا بنداز.", null, null, null, new string[1] { "2 مهره برای هر bearing" });
		S(l, "EN03", "میل\u200cسوپاپ رو جا بنداز و محکمش کن. موقعیتش بعدا\u064b تنظیم می\u200cشه.", null, null, null, null);
		S(l, "EN04", "چهار تا پیستون رو کنار میل\u200cلنگ جا بنداز.", null, null, null, new string[1] { "2 مهره برای هر پیستون، از سمت میل\u200cلنگ" });
		S(l, "EN05", "head gasket رو روی بلوک بذار. پیچ نداره.", null, null, null, null);
		S(l, "EN06", "سرسیلندر رو جا بنداز و محکمش کن.", null, null, null, null);
		S(l, "EN07", "rocker shaft رو به سرسیلندر ببند.", null, null, null, null);
		S(l, "EN08", "rocker cover رو روی سوپاپ\u200cها بذار.", null, null, null, null);
		S(l, "EN09", "header رو نصب کن.", null, null, null, null);
		S(l, "EN10", "کاربراتور رو به exhaust manifold ببند.", null, null, null, null);
		S(l, "EN11", "موتور رو کج کن و camshaft gear رو نصب کن. بعد تایمینگ رو تنظیم کن: gear رو آروم بچرخون تا علامتش با علامت روی بلوک روی هم بیفته.", null, "علامت\u200cها تقریبا\u064b ساعت 10 روی هم می\u200cافتن.", "آچار 10 میلی\u200cمتر", null);
		S(l, "EN12", "timing chain رو جا بنداز. پیچ نداره.", null, null, null, null);
		S(l, "EN13", "timing cover رو نصب کن.", null, null, null, null);
		S(l, "EN14", "crankshaft pulley رو روی cover ببند.", null, null, null, null);
		S(l, "EN15", "water pump رو نصب کن.", null, null, null, null);
		S(l, "EN16", "water pump pulley رو ببند.", null, null, null, null);
		S(l, "EN17", "موتور رو بچرخون تا سمت پهن\u200cتر رو به روت باشه. distributor رو نصب و سفت کن. جرقه (ignition) بعدا\u064b تنظیم می\u200cشه.", null, null, "پیچ\u200cگوشتی", null);
		S(l, "EN18", "یه فیلتر روغن نو از فروشگاه نصب کن، نه اونی که توی گاراژه.", null, "ابزار نمی\u200cخواد. با چرخ موس سفتش کن.", null, null);
		S(l, "EN19", "fuel pump رو ببند.", null, null, null, null);
		S(l, "EN20", "شمع\u200cها رو یکی\u200cیکی با F از جعبه\u200cی شمع بردار، توی سوراخ\u200cهای سرسیلندر بذار و سفت کن.", null, null, "آچار شمع", null);
		S(l, "EN21", "alternator رو کنار water pump ببند. پیچ تنظیمش رو فعلا\u064b دست نزن.", null, null, null, null);
		S(l, "EN22", "تسمه رو جا بنداز. roller رو روی حداکثر بذار، دو کلیک چرخ موس برش گردون و پیچ تنظیم رو سفت کن. بعد roller رو کامل به راست ببر، دو کلیک برگردون و پیچ بالا رو سفت کن.", null, null, "پیچ\u200cگوشتی", null);
		S(l, "EN23", "oil pan رو ببند و کامل سفت کن.", null, null, null, new string[2] { null, "این یکی پیچ تخلیه\u200cی روغن هم هست" });
		S(l, "EN24", "بلوک رو روی سمت کوچیک\u200cترش بچرخون و engine plate رو ببند.", null, "منبع سایز و تعداد پیچ این مرحله رو نگفته. توی بازی چک کن و اینجا اضافه کن.", null, null);
		S(l, "EN25", "flywheel رو نصب کن.", null, null, null, null);
		S(l, "EN26", "clutch cover plate و clutch disc رو به هم بذار. پیچ نداره.", null, null, null, null);
		S(l, "EN27", "clutch assembly رو روی flywheel ببند.", null, null, null, null);
		S(l, "EN28", "starter رو ببند.", null, null, null, null);
		S(l, "EN29", "گیربکس رو به بلوک موتور ببند.", null, null, null, null);
		S(l, "EN30", "drive gear رو روی گیربکس ببند. موتور حالا آماده\u200cی رفتن توی ماشینه.", null, null, null, null);
		S(l, "IN01", "fuel strainer رو نصب کن.", "پشت دیواره\u200cی چپ موتورخونه.", null, null, null);
		S(l, "IN02", "brake master cylinder رو نصب کن.", "سمت راست\u0650 دیواره\u200cی عقب موتورخونه.", null, null, null);
		S(l, "IN03", "clutch master cylinder رو کنار brake master cylinder نصب کن.", null, null, null, null);
		S(l, "IN04", "brake lining رو روی دیواره\u200cی عقب موتورخونه نصب کن.", null, null, null, new string[1] { "منبع: یکی برای هر چرخ" });
		S(l, "IN05", "موتور رو روی زمین زیر گیره\u200cی جرثقیل بذار. گیره رو تا حدود نصف ارتفاع موتور بیار پایین و دو تا پیچ سبز رو سفت کن.", null, null, null, null);
		S(l, "IN06", "موتور رو بالا ببر، روی موتورخونه بیارش و آروم بذارش پایین. سه تا پیچ سبز رو سفت کن.", "دو تا گوشه\u200cهای جلوی sled، یکی وسط عقب.", "اگه فقط یه پیچ جلو دیده می\u200cشه، جرثقیل رو جابه\u200cجا کن یا ارتفاع رو تنظیم کن.", null, null);
		S(l, "IN07", "دو پیچ کنار گیره\u200cی جرثقیل رو باز کن و جرثقیل رو برگردون گاراژ.", null, null, null, null);
		S(l, "IN08", "قطعه\u200cی برق رو توی موتورخونه نصب کن.", null, null, null, null);
		S(l, "IN09", "air filter رو بالای موتور نصب کن.", null, null, null, null);
		S(l, "IN10", "exhaust pipe رو از گودال گاراژ بردار و از داخل کابین، نزدیک جک و دستی ترمز، جاش بنداز.", null, "توضیح منبع درباره\u200cی پیچ\u200cهای اگزوز مبهمه. تعدادشون رو توی بازی تأیید کن.", null, new string[4] { "به موتور", "عقب", "به exhaust manifold", "نزدیک muffler" });
		S(l, "IN11", "radiator رو جلوی موتورخونه نصب کن.", null, null, null, null);
		S(l, "IN12", "به ترتیب نصب\u200cشون کن، از radiator شروع کن. پیچ نداره.", null, null, null, null);
		S(l, "IN13", "از عقب، نزدیک سیلندر کنار flywheel و گیربکس نصب\u200cشون کن.", null, null, null, null);
		S(l, "IN14", "inspection cover رو روی کلاچ نصب کن.", null, null, null, null);
		S(l, "IN15", "ماشین رو روی گودال گاراژ هل بده (حالت هل دادن، کلید J). half shaftها رو به گیربکس ببند.", null, null, null, new string[1] { "3 تا از هر طرف" });
		S(l, "IN16", "gear linkageها رو روی گیربکس نصب کن (مهره\u200cهای سبز).", null, null, null, null);
		S(l, "IN17", "gear stick رو داخل کابین نصب کن.", null, null, null, null);
		S(l, "IN18", "handbrake رو نصب کن.", null, null, null, new string[2] { "داخل کابین", "زیر ماشین عقب، کنار چرخ چپ" });
		S(l, "IN19", "fuel tank رو زیر صندوق نصب کن.", null, null, null, null);
		S(l, "IN20", "muffler رو کنار fuel tank نصب کن.", null, null, null, null);
		S(l, "IN21", "لوله\u200cی باک رو به fuel filler وصل کن. پیچ نداره.", null, null, null, null);
		S(l, "EL01", "باتری نو رو نصب کن، نه اون دست\u200cدومی که توی گاراژه.", null, null, null, null);
		S(l, "EL02", "سیم رو وصل کن.", "Main Harness Connector بالا سمت چپ موتورخونه\u200cست، از جلو که نگاه کنی.", null, null, null);
		S(l, "EL03", "سیم رو وصل کن.", null, null, null, null);
		S(l, "EL04", "سیم رو وصل کن.", null, null, null, null);
		S(l, "EL05", "سیم رو وصل کن.", null, null, null, null);
		S(l, "EL06", "سیم رو وصل کن.", null, null, null, null);
		S(l, "EL07", "سیم رو وصل کن.", null, null, null, null);
		S(l, "EL08", "پیچ پایینی\u0650 starter رو شل کن. بعدا\u064b هر دو پیچ starter رو دربیار.", null, null, null, null);
		S(l, "EL09", "اول Headlight Left و بعد Headlight Right رو وصل کن. توی این مرحله لامپ\u200cها رو دربیار.", null, null, null, null);
		S(l, "EL10", "سیم رو وصل کن.", null, null, null, null);
		S(l, "EL11", "سیم رو وصل کن.", null, null, null, null);
		S(l, "EL12", "پیچ شل\u200cشده رو سفت کن، بعد اتصال جدید starter رو بزن.", null, null, null, new string[2] { null, "اتصال جدید starter" });
		S(l, "EL13", "سیم\u200cهایی که از fusebox میان رو به ignition switch وصل کن.", null, null, null, null);
		S(l, "EL14", "سیم رو وصل کن.", null, null, null, null);
		S(l, "EL15", "داشبورد رو نصب کن.", "پیچ سومش توی جاکیفیه.", null, null, null);
		S(l, "EL16", "سیم رو وصل کن، مجموعه رو برگردون و ساعت رو سفت کن.", null, null, null, null);
		S(l, "EL17", "metersها رو توی داشبورد نصب کن.", null, null, null, new string[1] { "از جاکیفی\u0650 باز" });
		S(l, "EL18", "اول Instrument Panel 1 و بعد Instrument Panel 2 رو وصل کن.", null, "سیم\u200cهای باقی\u200cمونده\u200cی fusebox رو بعد از نصب داشبورد وصل کن.", null, null);
		S(l, "EL19", "سیم رو وصل کن.", null, null, null, null);
		S(l, "EL20", "اول چراغ\u200cهای عقب رو نصب کن. پیچ نداره. چپ و راست رو چک کن.", null, null, null, null);
		S(l, "EL21", "سیم رو وصل کن.", "Rear Harness Connector سمت راسته.", null, null, null);
		S(l, "EL22", "اول Rearlight Left و بعد Rearlight Right رو وصل کن.", null, null, null, null);
		S(l, "EL23", "چراغ\u200cهای جلو رو سفت کن.", null, null, null, new string[1] { "برای هر چراغ" });
		S(l, "EL24", "درپوش کلمپ\u200cها رو بذار. اول ترمینال مثبت (بالایی) و بعد منفی (پایینی) رو سفت کن.", null, "همیشه مثبت قبل از منفی.", null, null);
		S(l, "EL25", "فرمان (steering wheel) رو نصب کن.", null, null, null, null);
		S(l, "EL26", "رادیو رو نصب کن. آچار نمی\u200cخواد.", null, null, null, null);
		S(l, "EL27", "وارد حالت رانندگی شو و یه بار استارت (ignition) رو بزن. موتور هنوز روشن نمی\u200cشه (سوخت و مایعات نداره) ولی عقربه\u200cها باید روشن بشن. چرخش دوم باید چراغ\u200cهای کوتاه رو روشن کنه. برف\u200cپاک\u200cکن و رادیو هم باید کار کنن.", null, null, null, null);
		S(l, "BO01", "صندلی عقب رو ببند.", "نزدیک ورودی گاراژ.", null, null, null);
		S(l, "BO02", "هر دو صندلی جلو رو ببند.", null, null, null, new string[1] { "برای هر صندلی، نزدیک گوشه\u200cها" });
		S(l, "BO03", "گلگیرها رو نصب کن.", "نزدیک چراغ جلو و در امتداد لبه\u200cی بالایی سمت موتور.", null, null, null);
		S(l, "BO04", "کاپوت رو نصب کن.", "از پایین نگاه کن، نزدیک جلوپنجره و چراغ\u200cها.", null, null, null);
		S(l, "BO05", "هر دو در رو نصب کن.", null, "پیچ\u200cهای لولا حتی وقتی در بسته\u200cست هایلایت می\u200cمونن.", null, new string[1] { "روی لولاها" });
		S(l, "BO06", "در\u0650 صندوق رو نصب کن.", "لولاهای در\u0650 صندوق، درست زیر شیشه\u200cی عقب.", "Q رو بزن و بین تکسچرهای ماشین بچرخ تا پیچ\u200cها رو پیدا کنی.", null, null);
		S(l, "BO07", "جلوپنجره (grille) رو نصب کن.", "کنار چراغ\u200cهای جلو.", null, null, null);
		S(l, "BO08", "هر دو سپر رو نصب کن.", null, null, null, new string[1] { "برای هر سپر" });
		S(l, "BO09", "پشت صندلی\u200cهای عقب جاش بنداز. پیچ نداره.", null, null, null, null);
		S(l, "BO10", "گلگیرهای لاستیکی (mudflap) رو جا بنداز. پیچ نداره. با علامت\u200cهای FR, FL, RR, RL جور کن.", null, null, null, null);
		S(l, "BO11", "اگه خواستی تاس\u200cها رو زیر آینه آویزون کن. روی میز اتاقت هستن.", null, null, null, null);
		S(l, "GO01", "یه قوطی بنزین (نه اون گازوئیلیه کنار تراکتور) از گاراژ ببر پمپ بنزین کنار فروشگاه، پرش کن و برگردون.", null, null, null, null);
		S(l, "GO02", "در\u0650 باک ماشین رو باز کن و قوطی رو کج کن تا بنزین بره توی باک. یه نوار پیشرفت زاویه\u200cی درست رو نشون می\u200cده.", null, null, null, null);
		S(l, "GO03", "دسته\u200cی قفل کاپوت رو بکش.", "زیر سمت چپ داشبورد.", null, null, null);
		S(l, "GO04", "در\u0650 رادیاتور، روغن و هر دو مخزن مایع ترمز رو باز کن.", null, null, null, null);
		S(l, "GO05", "مایع خنک\u200cکننده توی radiator 1، بعد روغن، بعد مایع ترمز توی هر دو مخزن.", null, "حداقل به 3 تا بطری مایع نیاز داری.", null, null);
		S(l, "GO06", "همه\u200cی درپوش\u200cها رو بذار سر جاش و کاپوت رو ببند.", null, null, null, null);
		S(l, "GO07", "چوک (choke) رو بکش (توی بازی «throttle (CHOKE)» نوشته می\u200cشه).", "زیر داشبورد.", null, null, null);
		S(l, "GO08", "سوئیچ رو بچرخون.", null, null, null, null);
		S(l, "TU01", "درب سوپاپ\u200cها (rocker cover) رو از روی موتور باز کن تا به پیچ\u200cهای تنظیم سوپاپ برسی.", "بالای موتور.", null, null, null);
		S(l, "TU02", "هر 8 پیچ تنظیم سوپاپ (پیچ\u200cهای شیاردار پایین بازوی سوپاپ\u200cها) رو با چرخ ماوس تا ته بیار پایین، یعنی تا وقتی که دیگه پایین نره. بعد هر کدوم رو 7 تا بالا ببر.", "زیر درب سوپاپ\u200cها، روی هر بازو.", "بازه\u200cی مجاز بازی برای اگزوز 3 تا 9 و برای ورودی 4 تا 10 هست، پس 7 تا داخل هر دو می\u200cافته.", null, null);
		S(l, "TU03", "درب سوپاپ\u200cها رو دوباره بذار و سفتش کن.", null, null, null, null);
		S(l, "TU07", "پیچ تنظیم دلکو (distributor) رو تا ته بیار پایین تا دیگه پایین نره، بعد 27 تا بالا ببرش. این تایمینگ جرقه رو تنظیم می\u200cکنه.", "روی موتور، سر دلکو.", null, null, null);
		S(l, "TU04", "هر چهار شمع رو چک کن و شمع فرسوده رو با شمع نو عوض کن.", null, "شمع فرسوده باعث می\u200cشه موتور بد کار کنه.", null, null);
		S(l, "TU05", "نشانگر مخلوط سوخت (Fuel Mixture Gauge) رو سفارش بده و نصب کن تا موقع تنظیم بتونی نسبت هوا به بنزین رو ببینی.", null, "تو کاتالوگ سفارش پستی هست.", null, null);
		S(l, "TU06", "موتور رو روشن کن و بذار گرم بشه، بعد چوک رو داخل بده. پیچ\u200cهای دور آرام کاربراتور رو کم\u200cکم بچرخون تا نسبت هوا به بنزین بالای 14.05 بشه.", null, "برای قبول شدن تو آلایندگی بازرسی باید بالای 14.05 باشه؛ حدود 14.7 هدف خوبیه.", null, null);
	}
}
