using System;
using System.Collections.Generic;
using MSCLoader;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SatsumaBuildGuideMod;

public class SatsumaBuildGuide : Mod
{
	private SettingsKeybind kNext;

	private SettingsKeybind kBack;

	private SettingsKeybind kHide;

	private SettingsKeybind kNextPhase;

	private SettingsKeybind kPrevPhase;

	private SettingsKeybind kBolts;

	private SettingsKeybind kDump;

	private int boltMode = 1;

	private List<BoltMarker> marks = new List<BoltMarker>();

	private static readonly Color BoltColor = new Color(0.1f, 0.45f, 1f, 1f);

	private bool boltFailed;

	private const float BoltRadius = 3.5f;

	private GUIStyle sMark;

	private SettingsDropDownList langList;

	private SettingsDropDownList fontList;

	private static readonly string[] FaFonts = new string[4] { "Tahoma", "Arial", "Segoe UI", "Times New Roman" };

	private int fontIndex;

	private Font faFont;

	private string faFontName;

	private bool styleFa;

	private int styleFont = -1;

	private Progress progress;

	private bool inGame;

	private bool hidden;

	private bool failed;

	private Texture2D pixel;

	private GUIStyle sPhase;

	private GUIStyle sPart;

	private GUIStyle sBolt;

	private GUIStyle sBody;

	private GUIStyle sSmall;

	private GUIStyle sCount;

	private GUIStyle sFoot;

	private float styleScale = -1f;

	private static readonly Color cBg = new Color(0.08f, 0.09f, 0.11f, 0.88f);

	private static readonly Color cPanel = new Color(0.12f, 0.14f, 0.17f, 0.95f);

	private static readonly Color cAccent = new Color(0.95f, 0.69f, 0.2f, 1f);

	private static readonly Color cOk = new Color(0.3f, 0.76f, 0.54f, 1f);

	private static readonly Color cWrench = new Color(0.17f, 0.43f, 0.94f, 0.95f);

	private static readonly Color cText = new Color(0.91f, 0.92f, 0.93f, 1f);

	private static readonly Color cMuted = new Color(0.6f, 0.64f, 0.68f, 1f);

	public override string ID => "SatsumaBuildGuide";

	public override string Name => "Satsuma Build Guide";

	public override string Author => "MSC Together";

	public override string Version => "1.0";

	public override string Description => "Shows the next Satsuma assembly step, wrench size and bolt count in the top-right corner.";

	public override Game SupportedGames => (Game)1;

	public override void ModSetup()
	{
		((Mod)this).SetupFunction((Setup)12, (Action)Mod_Settings);
		((Mod)this).SetupFunction((Setup)1, (Action)Mod_OnMenuLoad);
		((Mod)this).SetupFunction((Setup)3, (Action)Mod_OnLoad);
		((Mod)this).SetupFunction((Setup)5, (Action)Mod_OnSave);
		((Mod)this).SetupFunction((Setup)7, (Action)Mod_Update);
		((Mod)this).SetupFunction((Setup)6, (Action)Mod_OnGUI);
	}

	private void Mod_Settings()
	{
		Settings.AddHeader("Language", false, true);
		langList = Settings.AddDropDownList("bg_lang", "Language", new string[3] { "English", "Persian (Farsi)", "Ukrainian (Українська)" }, 0, (Action)null, true);
		fontList = Settings.AddDropDownList("bg_font", "Persian font (try another one if letters look like boxes)", FaFonts, 0, (Action)null, true);
		Keybind.AddHeader("Build guide keys", false);
		kNext = Keybind.Add("bg_next", "Step done, show next step", (KeyCode)289);
		kBack = Keybind.Add("bg_back", "Go back one step", (KeyCode)288);
		kHide = Keybind.Add("bg_hide", "Hide / show the guide", (KeyCode)287);
		kNextPhase = Keybind.Add("bg_nextphase", "Jump to next section", (KeyCode)281);
		kPrevPhase = Keybind.Add("bg_prevphase", "Jump to previous section", (KeyCode)280);
		kBolts = Keybind.Add("bg_bolts", "Bolt highlight: off / this step / all", (KeyCode)278);
		kDump = Keybind.Add("bg_dump", "Write a bolt debug dump file", (KeyCode)277);
	}

	private void Mod_OnMenuLoad()
	{
		inGame = false;
		ClearBolts();
	}

	private void Mod_OnLoad()
	{
		try
		{
			List<Step> list = StepsData.Build();
			StepsFaData.Apply(list);
			StepsUkData.Apply(list);
			progress = new Progress(list);
			List<string> done = null;
			string current = null;
			try
			{
				done = SaveLoad.ReadValueAsList<string>((Mod)(object)this, "done");
			}
			catch (Exception)
			{
			}
			try
			{
				current = SaveLoad.ReadValue<string>((Mod)(object)this, "current");
			}
			catch (Exception)
			{
			}
			progress.Restore(done, current);
			inGame = true;
			failed = false;
			ModConsole.Print("[Satsuma Build Guide] loaded " + progress.Steps.Count + " steps, " + progress.Done.Count + " already done.");
		}
		catch (Exception ex3)
		{
			failed = true;
			ModConsole.Error("[Satsuma Build Guide] load failed: " + ex3);
		}
	}

	private void Mod_OnSave()
	{
		if (progress == null)
		{
			return;
		}
		try
		{
			SaveLoad.WriteValue<string>((Mod)(object)this, "done", progress.Done.ToList());
			SaveLoad.WriteValue<string>((Mod)(object)this, "current", progress.Current.Id);
		}
		catch (Exception ex)
		{
			ModConsole.Error("[Satsuma Build Guide] save failed: " + ex);
		}
	}

	private void Mod_Update()
	{
		if (!inGame || progress == null || failed || kNext == null)
		{
			return;
		}
		ApplyLanguage();
		if (kHide.GetKeybindDown())
		{
			hidden = !hidden;
			if (hidden)
			{
				ClearBolts();
			}
		}
		if (!hidden)
		{
			if (kNext.GetKeybindDown())
			{
				progress.Next();
			}
			if (kBack.GetKeybindDown())
			{
				progress.Back();
			}
			if (kNextPhase.GetKeybindDown())
			{
				progress.MovePhase(1);
			}
			if (kPrevPhase.GetKeybindDown())
			{
				progress.MovePhase(-1);
			}
			if (kBolts != null && kBolts.GetKeybindDown())
			{
				boltMode = (boltMode + 1) % 3;
			}
			if (kDump != null && kDump.GetKeybindDown())
			{
				WriteDump();
			}
			RefreshBolts();
		}
	}

	private void ApplyLanguage()
	{
		try
		{
			int langIndex = ((langList != null) ? langList.GetSelectedItemIndex() : 0);
			bool flag = langIndex == 1;
			bool flagUk = langIndex == 2;
			int num = ((fontList != null) ? fontList.GetSelectedItemIndex() : 0);
			if (flag != Loc.Fa || flagUk != Loc.Uk || num != fontIndex)
			{
				Loc.Fa = flag;
				Loc.Uk = flagUk;
				fontIndex = num;
				Rtl.ClearCache();
			}
		}
		catch (Exception)
		{
		}
	}

	private Font GetFaFont()
	{
		string text = FaFonts[Mathf.Clamp(fontIndex, 0, FaFonts.Length - 1)];
		if ((Object)(object)faFont == (Object)null || faFontName != text)
		{
			faFontName = text;
			try
			{
				faFont = Font.CreateDynamicFontFromOSFont(text, 16);
			}
			catch (Exception ex)
			{
				faFont = null;
				ModConsole.Error("[Satsuma Build Guide] could not load font " + text + ": " + ex);
			}
		}
		return faFont;
	}

	private void WriteDump()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Camera camera = BoltFinder.GetCamera();
			if ((Object)(object)camera == (Object)null)
			{
				ModConsole.Error("[Satsuma Build Guide] no camera found for the dump");
				return;
			}
			string text = BoltFinder.Dump(((Component)camera).transform.position, 3f);
			ModConsole.Print("[Satsuma Build Guide] dump written to " + text);
		}
		catch (Exception ex)
		{
			ModConsole.Error("[Satsuma Build Guide] dump failed: " + ex);
		}
	}

	private void EnsureStyles(float scale)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)pixel == (Object)null)
		{
			pixel = new Texture2D(1, 1);
			pixel.SetPixel(0, 0, Color.white);
			pixel.Apply();
		}
		if (sPart == null || !(Math.Abs(styleScale - scale) < 0.001f) || styleFa != Loc.Fa || styleFont != fontIndex)
		{
			styleScale = scale;
			styleFa = Loc.Fa;
			styleFont = fontIndex;
			sPhase = MakeStyle(Mathf.RoundToInt(13f * scale), (FontStyle)1, cAccent, wrap: false);
			sCount = MakeStyle(Mathf.RoundToInt(13f * scale), (FontStyle)0, cMuted, wrap: false);
			sPart = MakeStyle(Mathf.RoundToInt(20f * scale), (FontStyle)1, cText, wrap: true);
			sBolt = MakeStyle(Mathf.RoundToInt(17f * scale), (FontStyle)1, Color.white, wrap: true);
			sBody = MakeStyle(Mathf.RoundToInt(14f * scale), (FontStyle)0, cText, wrap: true);
			sSmall = MakeStyle(Mathf.RoundToInt(12f * scale), (FontStyle)2, cMuted, wrap: true);
			sFoot = MakeStyle(Mathf.RoundToInt(12f * scale), (FontStyle)0, cMuted, wrap: true);
			sMark = MakeStyle(Mathf.RoundToInt(13f * scale), (FontStyle)1, Color.white, wrap: false);
			sMark.alignment = (TextAnchor)4;
			sCount.alignment = (TextAnchor)0;
		}
	}

	private GUIStyle MakeStyle(int size, FontStyle fontStyle, Color color, bool wrap)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		GUIStyle val = new GUIStyle(GUI.skin.label);
		val.fontSize = size;
		val.fontStyle = (FontStyle)((!Loc.Fa || (int)fontStyle != 2) ? ((int)fontStyle) : 0);
		val.wordWrap = wrap && !Loc.Fa;
		val.alignment = (TextAnchor)(Loc.Fa ? 2 : 0);
		if (Loc.Fa)
		{
			Font val2 = GetFaFont();
			if ((Object)(object)val2 != (Object)null)
			{
				val.font = val2;
			}
		}
		val.normal.textColor = color;
		val.padding = new RectOffset(0, 0, 0, 0);
		val.margin = new RectOffset(0, 0, 0, 0);
		return val;
	}

	private void Fill(Rect r, Color c)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Color color = GUI.color;
		GUI.color = c;
		GUI.DrawTexture(r, (Texture)(object)pixel);
		GUI.color = color;
	}

	private static float TextHeight(GUIStyle style, string text, float width)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		return style.CalcHeight(new GUIContent(text), width);
	}

	private float TextH(GUIStyle style, string text, float width)
	{
		if (!Loc.Fa)
		{
			return TextHeight(style, text, width);
		}
		return (float)Rtl.Layout(text, style, width).Count * Rtl.LineHeight(style);
	}

	private void TextDraw(Rect r, string text, GUIStyle style)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (!Loc.Fa)
		{
			GUI.Label(r, text, style);
			return;
		}
		List<string> list = Rtl.Layout(text, style, r.width);
		float num = Rtl.LineHeight(style);
		for (int i = 0; i < list.Count; i++)
		{
			GUI.Label(new Rect(r.x, r.y + (float)i * num, r.width, num), list[i], style);
		}
	}

	private void Mod_OnGUI()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		if (!inGame || progress == null || failed || hidden || (int)Event.current.type != 7)
		{
			return;
		}
		try
		{
			Draw();
		}
		catch (Exception ex)
		{
			failed = true;
			ModConsole.Error("[Satsuma Build Guide] draw failed: " + ex);
		}
	}

	private void Draw()
	{
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Clamp((float)Screen.height / 1080f, 0.75f, 2.5f);
		EnsureStyles(num);
		Step current = progress.Current;
		int count = progress.Steps.Count;
		int count2 = progress.Done.Count;
		float num2 = 380f * num;
		float num3 = 12f * num;
		float num4 = num2 - 2f * num3;
		float num5 = (float)Screen.width - num2 - 16f * num;
		float num6 = 16f * num;
		float num7 = 28f * num;
		float num8 = 4f * num;
		float num9 = TextH(sPart, current.Part, num4);
		float num10 = 0f;
		string[] array = new string[(current.Bolts != null) ? current.Bolts.Length : 0];
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = current.Bolts[i].FormatLoc();
			array2[i] = TextH(sBolt, array[i], num4 - 16f * num) + 8f * num;
			num10 += array2[i] + 4f * num;
		}
		string text = (Loc.Uk ? "без болтів" : (Loc.Fa ? "بدون پیچ" : "no bolts"));
		if (array.Length == 0)
		{
			num10 = TextH(sBody, text, num4) + 4f * num;
		}
		string text2 = Loc.Pick(current.Text, current.TextFa, current.TextUk);
		float num11 = TextH(sBody, text2, num4);
		string text3 = BuildExtra(current);
		float num12 = ((text3.Length > 0) ? (TextH(sSmall, text3, num4) + 6f * num) : 0f);
		string text4 = (Loc.Uk ? ("F8 готово   F7 назад   F6 сховати   PgUp/PgDn розділ   (клавіші змінюються в налаштуваннях мода)\n" + BoltStatus() + "   Home: режим болтів   Insert: дамп для налагодження") : (Loc.Fa ? ("F8 تموم شد   F7 برگشت   F6 مخفی   PgUp/PgDn بخش   (کلیدها رو توی تنظیمات مود عوض کن)\n" + BoltStatus() + "   Home: حالت پیچ   Insert: دامپ دیباگ") : ("F8 done   F7 back   F6 hide   PgUp/PgDn section   (change keys in mod settings)\n" + BoltStatus() + "   Home: bolt mode   Insert: debug dump")));
		float num13 = TextH(sFoot, text4, num4);
		float num14 = num7 + num8 + 10f * num + num9 + 8f * num + num10 + 4f * num + num11 + 6f * num + num12 + 8f * num + num13 + 10f * num;
		Rect r = new Rect(num5, num6, num2, num14);
		Fill(r, cBg);
		Fill(new Rect(num5, num6, num2, num7), cPanel);
		if (Loc.Fa)
		{
			TextDraw(new Rect(num5 + num3 + 80f * num, num6 + 5f * num, num4 - 80f * num, num7), Loc.Pick(current.PhaseTitle, current.PhaseTitleFa), sPhase);
			GUI.Label(new Rect(num5 + num3, num6 + 5f * num, 70f * num, num7), count2 + " / " + count, sCount);
		}
		else
		{
			GUI.Label(new Rect(num5 + num3, num6 + 5f * num, num4 - 80f * num, num7), Loc.Pick(current.PhaseTitle, null, current.PhaseTitleUk).ToUpper(), sPhase);
			GUI.Label(new Rect(num5 + num2 - num3 - 70f * num, num6 + 5f * num, 70f * num, num7), count2 + " / " + count, sCount);
		}
		float num15 = num6 + num7;
		Fill(new Rect(num5, num15, num2, num8), cPanel);
		Fill(new Rect(num5, num15, num2 * (float)count2 / (float)count, num8), cOk);
		num15 += num8 + 10f * num;
		TextDraw(new Rect(num5 + num3, num15, num4, num9), current.Part, sPart);
		num15 += num9 + 8f * num;
		if (array.Length == 0)
		{
			TextDraw(new Rect(num5 + num3, num15, num4, num10), text, sBody);
			num15 += num10;
		}
		else
		{
			for (int j = 0; j < array.Length; j++)
			{
				Fill(new Rect(num5 + num3, num15, num4, array2[j]), cWrench);
				TextDraw(new Rect(num5 + num3 + 8f * num, num15 + 4f * num, num4 - 16f * num, array2[j]), array[j], sBolt);
				num15 += array2[j] + 4f * num;
			}
		}
		num15 += 4f * num;
		TextDraw(new Rect(num5 + num3, num15, num4, num11), text2, sBody);
		num15 += num11 + 6f * num;
		if (text3.Length > 0)
		{
			TextDraw(new Rect(num5 + num3, num15, num4, num12), text3, sSmall);
			num15 += num12;
		}
		num15 += 8f * num;
		TextDraw(new Rect(num5 + num3, num15, num4, num13), text4, sFoot);
	}

	private void ClearBolts()
	{
		marks = new List<BoltMarker>();
		try
		{
			BoltPainter.Clear();
		}
		catch (Exception)
		{
		}
	}

	private void RefreshBolts()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (boltFailed)
		{
			return;
		}
		try
		{
			if (boltMode == 0 || progress == null)
			{
				if (marks.Count > 0)
				{
					ClearBolts();
				}
				return;
			}
			Camera camera = BoltFinder.GetCamera();
			if ((Object)(object)camera == (Object)null)
			{
				return;
			}
			List<BoltMarker> list = BoltFinder.Find(((Component)camera).transform.position, 3.5f, 0.3f, onlyCarParts: true);
			Step current = progress.Current;
			Vector3 position = ((Component)camera).transform.position;
			Vector3 forward = ((Component)camera).transform.forward;
			List<BoltMarker> list2 = new List<BoltMarker>();
			for (int i = 0; i < list.Count; i++)
			{
				BoltMarker boltMarker = list[i];
				if ((Object)(object)boltMarker.Obj == (Object)null)
				{
					continue;
				}
				if (boltMode == 1)
				{
					if (!MatchesStep(current, boltMarker))
					{
						continue;
					}
					Vector3 val = boltMarker.Pos - position;
					if (val.sqrMagnitude > 0.01f && Vector3.Dot(forward, val.normalized) < 0.5f)
					{
						continue;
					}
				}
				list2.Add(boltMarker);
			}
			marks = list2;
			BoltPainter.Apply(marks, BoltColor);
		}
		catch (Exception ex)
		{
			boltFailed = true;
			ClearBolts();
			ModConsole.Error("[Satsuma Build Guide] bolt highlighting failed and was disabled: " + ex);
		}
	}

	private static bool MatchesStep(Step st, BoltMarker m)
	{
		if (st.Bolts == null || st.Bolts.Length == 0)
		{
			return false;
		}
		if (m.Size == 0)
		{
			return true;
		}
		for (int i = 0; i < st.Bolts.Length; i++)
		{
			if (st.Bolts[i].Wrench == m.Size)
			{
				return true;
			}
		}
		return false;
	}

	private string BoltStatus()
	{
		if (Loc.Uk)
		{
			if (boltFailed)
			{
				return LocUk.BoltError;
			}
			if (boltMode == 0)
			{
				return LocUk.BoltOff;
			}
			return LocUk.BoltStatusA + ((boltMode == 1) ? LocUk.BoltMode1 : LocUk.BoltMode2) + LocUk.BoltStatusB + marks.Count + LocUk.BoltStatusC;
		}
		if (Loc.Fa)
		{
			if (boltFailed)
			{
				return "هایلایت پیچ: خطا (کنسول رو ببین)";
			}
			if (boltMode == 0)
			{
				return "هایلایت پیچ: خاموش";
			}
			return "هایلایت پیچ (" + ((boltMode == 1) ? "این مرحله، جلوی دوربین" : "همه\u200cی پیچ\u200cهای نزدیک") + "): " + marks.Count + " پیچ";
		}
		if (boltFailed)
		{
			return "Bolt highlight: error (see console)";
		}
		if (boltMode == 0)
		{
			return "Bolt highlight: off";
		}
		string text = ((boltMode == 1) ? "this step, in front of you" : "all nearby");
		return "Bolt highlight (" + text + "): " + marks.Count + " bolts";
	}

	private string BuildExtra(Step st)
	{
		List<string> list = new List<string>();
		bool num = progress.Index == 0 || progress.Steps[progress.Index - 1].PhaseId != st.PhaseId;
		string text = Loc.Pick(st.PhaseIntro, st.PhaseIntroFa, st.PhaseIntroUk);
		string text2 = Loc.Pick(st.Tool, st.ToolFa, st.ToolUk);
		string text3 = Loc.Pick(st.Where, st.WhereFa, st.WhereUk);
		string text4 = Loc.Pick(st.Tip, st.TipFa, st.TipUk);
		if (num && !string.IsNullOrEmpty(text))
		{
			list.Add(text);
		}
		if (!string.IsNullOrEmpty(text2))
		{
			list.Add((Loc.Uk ? LocUk.Tool : (Loc.Fa ? "ابزار:" : "Tool:")) + " " + text2);
		}
		if (!string.IsNullOrEmpty(text3))
		{
			list.Add((Loc.Uk ? LocUk.Where : (Loc.Fa ? "جا:" : "Where:")) + " " + text3);
		}
		if (!string.IsNullOrEmpty(text4))
		{
			list.Add((Loc.Uk ? LocUk.Tip : (Loc.Fa ? "نکته:" : "Tip:")) + " " + text4);
		}
		return string.Join("\n", list.ToArray());
	}

	static SatsumaBuildGuide()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
	}
}
