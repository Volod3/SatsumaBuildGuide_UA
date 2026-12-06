using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using HutongGames.PlayMaker;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SatsumaBuildGuideMod;

internal static class BoltFinder
{
	public const string BoltFsmName = "Screw";

	public const string PartFsmName = "BoltCheck";

	private static readonly List<BoltMarker> cache = new List<BoltMarker>();

	private static readonly Dictionary<int, bool> partCache = new Dictionary<int, bool>();

	private static float nextScan;

	private static bool lastFilter;

	public static int ScanVersion;

	private static readonly string[] excluded = new string[5] { "cap", "fuse", "valve", "gas", "lid" };

	public static Camera GetCamera()
	{
		Camera val = Camera.main;
		if ((Object)(object)val != (Object)null)
		{
			return val;
		}
		Camera[] allCameras = Camera.allCameras;
		float num = float.MinValue;
		for (int i = 0; i < allCameras.Length; i++)
		{
			if ((Object)(object)allCameras[i] != (Object)null && ((Behaviour)allCameras[i]).enabled && allCameras[i].depth > num)
			{
				num = allCameras[i].depth;
				val = allCameras[i];
			}
		}
		return val;
	}

	public static List<BoltMarker> Find(Vector3 origin, float radius, float interval, bool onlyCarParts)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		if (Time.time < nextScan && lastFilter == onlyCarParts)
		{
			return cache;
		}
		nextScan = Time.time + interval;
		lastFilter = onlyCarParts;
		ScanVersion++;
		cache.Clear();
		List<PlayMakerFSM> fsmList = PlayMakerFSM.FsmList;
		if (fsmList == null)
		{
			return cache;
		}
		float num = radius * radius;
		for (int i = 0; i < fsmList.Count; i++)
		{
			PlayMakerFSM val = fsmList[i];
			if ((Object)(object)val == (Object)null || val.FsmName != "Screw")
			{
				continue;
			}
			GameObject gameObject = ((Component)val).gameObject;
			if (!((Object)(object)gameObject == (Object)null) && gameObject.activeInHierarchy)
			{
				Vector3 position = gameObject.transform.position;
				Vector3 val2 = position - origin;
				float sqrMagnitude = val2.sqrMagnitude;
				if (!(sqrMagnitude > num) && (!onlyCarParts || (!IsExcludedName(((Object)gameObject).name) && BelongsToPart(gameObject))))
				{
					BoltMarker boltMarker = new BoltMarker();
					boltMarker.Obj = gameObject;
					boltMarker.Pos = position;
					boltMarker.Dist = Mathf.Sqrt(sqrMagnitude);
					boltMarker.Name = ((Object)gameObject).name;
					boltMarker.Size = ReadSize(val);
					cache.Add(boltMarker);
				}
			}
		}
		return cache;
	}

	private static bool BelongsToPart(GameObject bolt)
	{
		int instanceID = ((Object)bolt).GetInstanceID();
		if (partCache.TryGetValue(instanceID, out var value))
		{
			return value;
		}
		bool flag = false;
		Transform parent = bolt.transform.parent;
		int num = 0;
		while ((Object)(object)parent != (Object)null && num < 4 && !flag)
		{
			PlayMakerFSM[] components = ((Component)parent).GetComponents<PlayMakerFSM>();
			for (int i = 0; i < components.Length; i++)
			{
				if (components[i].FsmName == "BoltCheck")
				{
					flag = true;
					break;
				}
			}
			parent = parent.parent;
			num++;
		}
		partCache[instanceID] = flag;
		return flag;
	}

	private static bool IsExcludedName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		string text = name.ToLower();
		for (int i = 0; i < excluded.Length; i++)
		{
			if (text.Contains(excluded[i]))
			{
				return true;
			}
		}
		return false;
	}

	private static int ReadSize(PlayMakerFSM f)
	{
		FsmVariables fsmVariables = f.FsmVariables;
		if (fsmVariables == null)
		{
			return 0;
		}
		FsmInt[] intVariables = fsmVariables.IntVariables;
		for (int i = 0; i < intVariables.Length; i++)
		{
			if (((NamedVariable)intVariables[i]).Name != null && ((NamedVariable)intVariables[i]).Name.ToLower().Contains("size") && intVariables[i].Value >= 4 && intVariables[i].Value <= 16)
			{
				return intVariables[i].Value;
			}
		}
		FsmFloat[] floatVariables = fsmVariables.FloatVariables;
		for (int j = 0; j < floatVariables.Length; j++)
		{
			if (((NamedVariable)floatVariables[j]).Name != null && ((NamedVariable)floatVariables[j]).Name.ToLower().Contains("size"))
			{
				int num = Mathf.RoundToInt(floatVariables[j].Value);
				if (num >= 4 && num <= 16)
				{
					return num;
				}
			}
		}
		return 0;
	}

	public static string Dump(Vector3 origin, float radius)
	{
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		List<PlayMakerFSM> fsmList = PlayMakerFSM.FsmList;
		stringBuilder.AppendLine("Satsuma Build Guide dump  " + DateTime.Now);
		stringBuilder.AppendLine("Assumed bolt FSM name: Screw");
		stringBuilder.AppendLine("Total FSMs: " + (fsmList?.Count ?? 0));
		stringBuilder.AppendLine();
		if (fsmList == null)
		{
			return Write(stringBuilder);
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		for (int i = 0; i < fsmList.Count; i++)
		{
			if (!((Object)(object)fsmList[i] == (Object)null))
			{
				string key = fsmList[i].FsmName ?? "(null)";
				dictionary.TryGetValue(key, out var value);
				dictionary[key] = value + 1;
			}
		}
		List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>(dictionary);
		list.Sort((KeyValuePair<string, int> a, KeyValuePair<string, int> b) => b.Value.CompareTo(a.Value));
		stringBuilder.AppendLine("=== FSM names by count (top 80) ===");
		for (int num = 0; num < list.Count && num < 80; num++)
		{
			stringBuilder.AppendLine(list[num].Value + "\t" + list[num].Key);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("=== FSMs within " + radius + " m of the camera ===");
		float num2 = radius * radius;
		int num3 = 0;
		for (int num4 = 0; num4 < fsmList.Count; num4++)
		{
			if (num3 >= 250)
			{
				break;
			}
			PlayMakerFSM val = fsmList[num4];
			if ((Object)(object)val == (Object)null || (Object)(object)((Component)val).gameObject == (Object)null || !((Component)val).gameObject.activeInHierarchy)
			{
				continue;
			}
			Vector3 val2 = ((Component)val).transform.position - origin;
			if (!(val2.sqrMagnitude > num2))
			{
				num3++;
				string text = ((val.FsmName == "Screw") ? "  <<< treated as BOLT" : "");
				stringBuilder.AppendLine(PathOf(((Component)val).transform) + "   [FSM: " + val.FsmName + "]" + text);
				if (val.FsmName == "Screw")
				{
					val2 = ((Component)val).transform.position - origin;
					stringBuilder.AppendLine("      distance " + val2.magnitude.ToString("0.00") + " m, parent FSMs: " + ParentFsms(((Component)val).transform));
				}
				AppendVars(stringBuilder, val.FsmVariables);
			}
		}
		return Write(stringBuilder);
	}

	private static string ParentFsms(Transform t)
	{
		StringBuilder stringBuilder = new StringBuilder();
		t = t.parent;
		int num = 0;
		while ((Object)(object)t != (Object)null && num < 8)
		{
			stringBuilder.Append(((Object)t).name).Append("{");
			PlayMakerFSM[] components = ((Component)t).GetComponents<PlayMakerFSM>();
			for (int i = 0; i < components.Length; i++)
			{
				stringBuilder.Append((i > 0) ? "," : "").Append(components[i].FsmName);
			}
			stringBuilder.Append("} < ");
			t = t.parent;
			num++;
		}
		return stringBuilder.ToString();
	}

	private static void AppendVars(StringBuilder sb, FsmVariables v)
	{
		if (v != null)
		{
			FsmFloat[] floatVariables = v.FloatVariables;
			foreach (FsmFloat val in floatVariables)
			{
				sb.AppendLine("      float  " + ((NamedVariable)val).Name + " = " + val.Value);
			}
			FsmInt[] intVariables = v.IntVariables;
			foreach (FsmInt val2 in intVariables)
			{
				sb.AppendLine("      int    " + ((NamedVariable)val2).Name + " = " + val2.Value);
			}
			FsmBool[] boolVariables = v.BoolVariables;
			foreach (FsmBool val3 in boolVariables)
			{
				sb.AppendLine("      bool   " + ((NamedVariable)val3).Name + " = " + val3.Value);
			}
			FsmString[] stringVariables = v.StringVariables;
			foreach (FsmString val4 in stringVariables)
			{
				sb.AppendLine("      string " + ((NamedVariable)val4).Name + " = " + val4.Value);
			}
		}
	}

	private static string PathOf(Transform t)
	{
		string text = ((Object)t).name;
		int num = 0;
		while ((Object)(object)t.parent != (Object)null && num++ < 12)
		{
			t = t.parent;
			text = ((Object)t).name + "/" + text;
		}
		return text;
	}

	private static string Write(StringBuilder sb)
	{
		string text = null;
		for (int i = 1; i < 100; i++)
		{
			text = Path.Combine(Application.dataPath, "SatsumaBuildGuide_dump_" + i + ".txt");
			if (!File.Exists(text))
			{
				break;
			}
		}
		File.WriteAllText(text, sb.ToString());
		return text;
	}
}
