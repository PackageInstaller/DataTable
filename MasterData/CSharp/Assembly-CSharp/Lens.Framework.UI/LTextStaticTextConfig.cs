using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.UI;

public class LTextStaticTextConfig : ScriptableObject
{
	public string version;

	public List<StaticTextKeyPair> list = new List<StaticTextKeyPair>();

	public bool ContainKey(string key, out int index)
	{
		index = list.FindIndex((StaticTextKeyPair pair) => pair.key == key);
		return index > -1;
	}

	public bool ContainKey(string key)
	{
		int index;
		return ContainKey(key, out index);
	}

	public bool ContainValue(string value, out int index)
	{
		index = list.FindIndex((StaticTextKeyPair pair) => pair.value == value);
		return index > -1;
	}

	public bool ContainValue(string value)
	{
		int index;
		return ContainValue(value, out index);
	}

	public void SortList()
	{
		list.Sort((StaticTextKeyPair a, StaticTextKeyPair b) => string.Compare(a.key, b.key, StringComparison.Ordinal));
	}

	public void AddSorted(StaticTextKeyPair pair)
	{
		int index = 0;
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (string.Compare(list.get_Item(num).key, pair.key, StringComparison.Ordinal) <= 0)
			{
				index = num + 1;
				break;
			}
		}
		list.Insert(index, pair);
	}
}
