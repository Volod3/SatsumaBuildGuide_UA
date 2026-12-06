using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SatsumaBuildGuideMod;

internal static class Rtl
{
	private const int N = 0;

	private const int R = 1;

	private const int L = 2;

	private const char Zwnj = '\u200c';

	private static readonly Dictionary<string, List<string>> cache;

	private static readonly Dictionary<char, char[]> Forms;

	private static readonly Dictionary<char, char> NormalizeMap;

	private static readonly Dictionary<char, char[]> LamAlef;

	private const char StripFirst = '\u064b';

	private const char StripLast = '\u0652';

	static Rtl()
	{
		cache = new Dictionary<string, List<string>>();
		Forms = new Dictionary<char, char[]>();
		NormalizeMap = new Dictionary<char, char>();
		LamAlef = new Dictionary<char, char[]>();
		InitTables();
	}

	public static void ClearCache()
	{
		cache.Clear();
	}

	private static bool JoinsToNext(char c)
	{
		if (Forms.TryGetValue(c, out var value))
		{
			return value.Length == 4;
		}
		return false;
	}

	private static bool JoinsToPrev(char c)
	{
		if (Forms.TryGetValue(c, out var value))
		{
			return value.Length >= 2;
		}
		return false;
	}

	public static string Shape(string text)
	{
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		foreach (char c in text)
		{
			if (c < '\u064b' || c > '\u0652')
			{
				stringBuilder.Append(NormalizeMap.TryGetValue(c, out var value) ? value : c);
			}
		}
		string text2 = stringBuilder.ToString();
		int length = text2.Length;
		StringBuilder stringBuilder2 = new StringBuilder(length);
		for (int j = 0; j < length; j++)
		{
			char c2 = text2[j];
			bool flag = j > 0 && JoinsToNext(text2[j - 1]);
			if (c2 == 'ل' && j + 1 < length && LamAlef.TryGetValue(text2[j + 1], out var value2))
			{
				stringBuilder2.Append(flag ? value2[1] : value2[0]);
				j++;
				continue;
			}
			if (!Forms.TryGetValue(c2, out var value3))
			{
				if (c2 != '\u200c')
				{
					stringBuilder2.Append(c2);
				}
				continue;
			}
			if (value3.Length == 1)
			{
				stringBuilder2.Append(value3[0]);
				continue;
			}
			if (value3.Length == 2)
			{
				stringBuilder2.Append(flag ? value3[1] : value3[0]);
				continue;
			}
			bool flag2 = j + 1 < length && JoinsToPrev(text2[j + 1]);
			if (flag)
			{
				stringBuilder2.Append(flag2 ? value3[3] : value3[1]);
			}
			else
			{
				stringBuilder2.Append(flag2 ? value3[2] : value3[0]);
			}
		}
		return stringBuilder2.ToString();
	}

	private static int Cls(char c)
	{
		if ((c >= '٠' && c <= '٩') || (c >= '۰' && c <= '۹'))
		{
			return 2;
		}
		if ((c >= '\u0600' && c <= 'ۿ') || (c >= 'ﭐ' && c <= '﷿') || (c >= 'ﹰ' && c <= '\ufeff'))
		{
			return 1;
		}
		if (char.IsLetterOrDigit(c))
		{
			return 2;
		}
		return 0;
	}

	public static bool HasRtl(string s)
	{
		for (int i = 0; i < s.Length; i++)
		{
			if (Cls(s[i]) == 1)
			{
				return true;
			}
		}
		return false;
	}

	private static char Mirror(char ch)
	{
		return ch switch
		{
			'(' => ')', 
			')' => '(', 
			'[' => ']', 
			']' => '[', 
			'{' => '}', 
			'}' => '{', 
			'<' => '>', 
			'>' => '<', 
			'«' => '»', 
			'»' => '«', 
			_ => ch, 
		};
	}

	public static string Visual(string shaped)
	{
		int length = shaped.Length;
		int[] array = new int[length];
		for (int i = 0; i < length; i++)
		{
			array[i] = Cls(shaped[i]);
		}
		int num = 0;
		while (num < length)
		{
			if (array[num] != 0)
			{
				num++;
				continue;
			}
			int j;
			for (j = num; j < length && array[j] == 0; j++)
			{
			}
			int num2 = ((num <= 0) ? 1 : array[num - 1]);
			int num3 = ((j >= length) ? 1 : array[j]);
			int num4 = ((num2 != 2 || num3 != 2) ? 1 : 2);
			for (int k = num; k < j; k++)
			{
				array[k] = num4;
			}
			num = j;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		int num5 = 0;
		for (int l = 1; l <= length; l++)
		{
			if (l == length || array[l] != array[num5])
			{
				list.Add(num5);
				list2.Add(l);
				num5 = l;
			}
		}
		StringBuilder stringBuilder = new StringBuilder(length);
		for (int num6 = list.Count - 1; num6 >= 0; num6--)
		{
			int num7 = list[num6];
			int num8 = list2[num6];
			if (array[num7] == 1)
			{
				for (int num9 = num8 - 1; num9 >= num7; num9--)
				{
					stringBuilder.Append(Mirror(shaped[num9]));
				}
			}
			else
			{
				for (int m = num7; m < num8; m++)
				{
					stringBuilder.Append(shaped[m]);
				}
			}
		}
		return stringBuilder.ToString();
	}

	public static List<string> Layout(string text, GUIStyle style, float width)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected Obj, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		string key = text + "\u0001" + style.fontSize + "\u0001" + (int)width + "\u0001" + (((Object)(object)style.font != (Object)null) ? ((Object)style.font).name : "");
		if (cache.TryGetValue(key, out var value))
		{
			return value;
		}
		if (cache.Count > 500)
		{
			cache.Clear();
		}
		List<string> list = new List<string>();
		float num = style.CalcSize(new GUIContent(" ")).x;
		if (num < 1f)
		{
			num = (float)style.fontSize * 0.3f;
		}
		string[] array = text.Split(new char[1] { '\n' });
		for (int i = 0; i < array.Length; i++)
		{
			bool flag = HasRtl(array[i]);
			string[] array2 = array[i].Split(new char[1] { ' ' });
			string text2 = null;
			float num2 = 0f;
			for (int j = 0; j < array2.Length; j++)
			{
				if (array2[j].Length != 0)
				{
					string text3 = (flag ? Shape(array2[j]) : array2[j]);
					float x = style.CalcSize(new GUIContent(text3)).x;
					if (text2 == null)
					{
						text2 = text3;
						num2 = x;
					}
					else if (num2 + num + x <= width)
					{
						text2 = text2 + " " + text3;
						num2 += num + x;
					}
					else
					{
						list.Add(flag ? Visual(text2) : text2);
						text2 = text3;
						num2 = x;
					}
				}
			}
			List<string> list2 = list;
			string item;
			if (text2 == null)
			{
				item = "";
			}
			else
			{
				item = (flag ? Visual(text2) : text2);
			}
			list2.Add(item);
		}
		cache[key] = list;
		return list;
	}

	public static float LineHeight(GUIStyle style)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		return style.CalcHeight(new GUIContent("Ag"), 100000f);
	}

	private static void InitTables()
	{
		Forms['ء'] = new char[1] { 'ﺀ' };
		Forms['آ'] = new char[2] { 'ﺁ', 'ﺂ' };
		Forms['أ'] = new char[2] { 'ﺃ', 'ﺄ' };
		Forms['ؤ'] = new char[2] { 'ﺅ', 'ﺆ' };
		Forms['إ'] = new char[2] { 'ﺇ', 'ﺈ' };
		Forms['ئ'] = new char[4] { 'ﺉ', 'ﺊ', 'ﺋ', 'ﺌ' };
		Forms['ا'] = new char[2] { 'ﺍ', 'ﺎ' };
		Forms['ب'] = new char[4] { 'ﺏ', 'ﺐ', 'ﺑ', 'ﺒ' };
		Forms['ة'] = new char[2] { 'ﺓ', 'ﺔ' };
		Forms['ت'] = new char[4] { 'ﺕ', 'ﺖ', 'ﺗ', 'ﺘ' };
		Forms['ث'] = new char[4] { 'ﺙ', 'ﺚ', 'ﺛ', 'ﺜ' };
		Forms['ج'] = new char[4] { 'ﺝ', 'ﺞ', 'ﺟ', 'ﺠ' };
		Forms['ح'] = new char[4] { 'ﺡ', 'ﺢ', 'ﺣ', 'ﺤ' };
		Forms['خ'] = new char[4] { 'ﺥ', 'ﺦ', 'ﺧ', 'ﺨ' };
		Forms['د'] = new char[2] { 'ﺩ', 'ﺪ' };
		Forms['ذ'] = new char[2] { 'ﺫ', 'ﺬ' };
		Forms['ر'] = new char[2] { 'ﺭ', 'ﺮ' };
		Forms['ز'] = new char[2] { 'ﺯ', 'ﺰ' };
		Forms['س'] = new char[4] { 'ﺱ', 'ﺲ', 'ﺳ', 'ﺴ' };
		Forms['ش'] = new char[4] { 'ﺵ', 'ﺶ', 'ﺷ', 'ﺸ' };
		Forms['ص'] = new char[4] { 'ﺹ', 'ﺺ', 'ﺻ', 'ﺼ' };
		Forms['ض'] = new char[4] { 'ﺽ', 'ﺾ', 'ﺿ', 'ﻀ' };
		Forms['ط'] = new char[4] { 'ﻁ', 'ﻂ', 'ﻃ', 'ﻄ' };
		Forms['ظ'] = new char[4] { 'ﻅ', 'ﻆ', 'ﻇ', 'ﻈ' };
		Forms['ع'] = new char[4] { 'ﻉ', 'ﻊ', 'ﻋ', 'ﻌ' };
		Forms['غ'] = new char[4] { 'ﻍ', 'ﻎ', 'ﻏ', 'ﻐ' };
		Forms['ف'] = new char[4] { 'ﻑ', 'ﻒ', 'ﻓ', 'ﻔ' };
		Forms['ق'] = new char[4] { 'ﻕ', 'ﻖ', 'ﻗ', 'ﻘ' };
		Forms['ل'] = new char[4] { 'ﻝ', 'ﻞ', 'ﻟ', 'ﻠ' };
		Forms['م'] = new char[4] { 'ﻡ', 'ﻢ', 'ﻣ', 'ﻤ' };
		Forms['ن'] = new char[4] { 'ﻥ', 'ﻦ', 'ﻧ', 'ﻨ' };
		Forms['ه'] = new char[4] { 'ﻩ', 'ﻪ', 'ﻫ', 'ﻬ' };
		Forms['و'] = new char[2] { 'ﻭ', 'ﻮ' };
		Forms['پ'] = new char[4] { 'ﭖ', 'ﭗ', 'ﭘ', 'ﭙ' };
		Forms['چ'] = new char[4] { 'ﭺ', 'ﭻ', 'ﭼ', 'ﭽ' };
		Forms['ژ'] = new char[2] { 'ﮊ', 'ﮋ' };
		Forms['ک'] = new char[4] { 'ﮎ', 'ﮏ', 'ﮐ', 'ﮑ' };
		Forms['گ'] = new char[4] { 'ﮒ', 'ﮓ', 'ﮔ', 'ﮕ' };
		Forms['ی'] = new char[4] { 'ﯼ', 'ﯽ', 'ﯾ', 'ﯿ' };
		NormalizeMap['ك'] = 'ک';
		NormalizeMap['ى'] = 'ی';
		NormalizeMap['ي'] = 'ی';
		LamAlef['آ'] = new char[2] { 'ﻵ', 'ﻶ' };
		LamAlef['أ'] = new char[2] { 'ﻷ', 'ﻸ' };
		LamAlef['إ'] = new char[2] { 'ﻹ', 'ﻺ' };
		LamAlef['ا'] = new char[2] { 'ﻻ', 'ﻼ' };
	}
}
