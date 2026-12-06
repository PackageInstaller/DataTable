using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[Serializable]
public class SerializableDictionary<T> where T : SerializableDictionaryKeyValue
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public string key;

		public _003C_003Ec__DisplayClass13_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool _003CRemove_003Eb__0(T x)
		{
			return x.Key.CompareTo(key) == 0;
		}
	}

	[SerializeField]
	private List<T> list;

	protected Dictionary<string, T> dictionary = new Dictionary<string, T>();

	public List<T> List => list ?? (list = new List<T>());

	public int Count
	{
		get
		{
			InitDic();
			return dictionary.Count;
		}
	}

	public Dictionary<string, T>.KeyCollection Keys
	{
		get
		{
			InitDic();
			return dictionary.Keys;
		}
	}

	public Dictionary<string, T>.ValueCollection Values
	{
		get
		{
			InitDic();
			return dictionary.Values;
		}
	}

	public void Add(T val)
	{
		if (dictionary.ContainsKey(val.Key))
		{
			Debug.LogError("<color=red>" + val.Key + "</color>  is already contains");
		}
		InitDic();
		dictionary.Add(val.Key, val);
		List.Add(val);
	}

	public T GetValue(string key)
	{
		InitDic();
		if (!dictionary.ContainsKey(key))
		{
			Debug.LogError("<color=red>" + key + "</color>  cannot be found !");
			return null;
		}
		return dictionary.get_Item(key);
	}

	public bool TryGetValue(string key, out T val)
	{
		InitDic();
		return dictionary.TryGetValue(key, out val);
	}

	public bool Remove(string key)
	{
		_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass13_0();
		CS_0024_003C_003E8__locals3.key = key;
		InitDic();
		bool flag = dictionary.Remove(CS_0024_003C_003E8__locals3.key);
		if (flag)
		{
			List.RemoveAll((T x) => x.Key.CompareTo(CS_0024_003C_003E8__locals3.key) == 0);
		}
		return flag;
	}

	public void Clear()
	{
		dictionary.Clear();
		List.Clear();
	}

	public bool ContainsKey(string key)
	{
		InitDic();
		return dictionary.ContainsKey(key);
	}

	public bool ContainsValue(T val)
	{
		InitDic();
		return dictionary.ContainsValue(val);
	}

	private void InitDic()
	{
		if (dictionary.Count == 0)
		{
			RefreshDictionary();
		}
	}

	public void RefreshDictionary()
	{
		dictionary.Clear();
		foreach (T item in List)
		{
			dictionary.Add(item.Key, item);
		}
	}

	public void Swap(int index0, int index1)
	{
		if (index0 >= 0 && Count > index0 && index1 >= 0 && Count > index1)
		{
			T value = List.get_Item(index0);
			List.set_Item(index0, List.get_Item(index1));
			List.set_Item(index1, value);
			RefreshDictionary();
		}
	}
}
