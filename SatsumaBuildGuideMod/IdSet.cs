using System.Collections.Generic;

namespace SatsumaBuildGuideMod;

internal class IdSet
{
	private readonly Dictionary<string, bool> d = new Dictionary<string, bool>();

	public int Count => d.Count;

	public bool Contains(string id)
	{
		return d.ContainsKey(id);
	}

	public void Add(string id)
	{
		d[id] = true;
	}

	public void Remove(string id)
	{
		d.Remove(id);
	}

	public void Clear()
	{
		d.Clear();
	}

	public List<string> ToList()
	{
		return new List<string>(d.Keys);
	}
}
