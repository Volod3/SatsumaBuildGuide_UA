using System.Collections.Generic;
using UnityEngine;

namespace SatsumaBuildGuideMod;

internal static class BoltPainter
{
	private static readonly Dictionary<int, Renderer[]> painted = new Dictionary<int, Renderer[]>();

	private static MaterialPropertyBlock blue;

	private static MaterialPropertyBlock empty;

	public static void Apply(List<BoltMarker> marks, Color color)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		if (blue == null)
		{
			blue = new MaterialPropertyBlock();
			empty = new MaterialPropertyBlock();
		}
		blue.SetColor("_Color", color);
		blue.SetColor("_EmissionColor", color);
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		for (int i = 0; i < marks.Count; i++)
		{
			GameObject obj = marks[i].Obj;
			if ((Object)(object)obj == (Object)null)
			{
				continue;
			}
			int instanceID = ((Object)obj).GetInstanceID();
			dictionary[instanceID] = true;
			if (!painted.ContainsKey(instanceID))
			{
				Renderer[] componentsInChildren = obj.GetComponentsInChildren<Renderer>(true);
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					componentsInChildren[j].SetPropertyBlock(blue);
				}
				painted[instanceID] = componentsInChildren;
			}
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, Renderer[]> item in painted)
		{
			if (!dictionary.ContainsKey(item.Key))
			{
				list.Add(item.Key);
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			Restore(list[k]);
		}
	}

	private static void Restore(int id)
	{
		if (painted.TryGetValue(id, out var value))
		{
			for (int i = 0; i < value.Length; i++)
			{
				if ((Object)(object)value[i] != (Object)null)
				{
					value[i].SetPropertyBlock(empty);
				}
			}
		}
		painted.Remove(id);
	}

	public static void Clear()
	{
		List<int> list = new List<int>(painted.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			Restore(list[i]);
		}
	}
}
