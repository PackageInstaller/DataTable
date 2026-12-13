using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SensitiveWordManager : Singleton<SensitiveWordManager>
{
	public enum E_Match_Type
	{
		E_MATCH_MIN,
		E_MATCH_MAX
	}

	[CompilerGenerated]
	private bool _0024Qx;

	private static Dictionary<char, int> _0024rx = new Dictionary<char, int>
	{
		{ '!', 0 },
		{ '@', 0 },
		{ '#', 0 },
		{ '$', 0 },
		{ '%', 0 },
		{ '^', 0 },
		{ '&', 0 },
		{ '*', 0 },
		{ '(', 0 },
		{ ')', 0 },
		{ '_', 0 },
		{ '-', 0 },
		{ '+', 0 },
		{ '=', 0 },
		{ '{', 0 },
		{ '}', 0 },
		{ '[', 0 },
		{ ']', 0 },
		{ '|', 0 },
		{ '\\', 0 },
		{ ',', 0 },
		{ '.', 0 },
		{ '<', 0 },
		{ '>', 0 },
		{ '/', 0 },
		{ '?', 0 },
		{ ';', 0 },
		{ ':', 0 },
		{ '\'', 0 },
		{ '"', 0 },
		{ ' ', 0 },
		{ '~', 0 }
	};

	private const string _0024Rx = "***";

	private SensitiveWordMap _0024sx = new SensitiveWordMap();

	private Dictionary<int, SensitiveWordMap> _0024Sx = new Dictionary<int, SensitiveWordMap>();

	private Dictionary<string, SensitiveWordMap> _0024tx = new Dictionary<string, SensitiveWordMap>();

	public bool InitWordMap
	{
		[CompilerGenerated]
		get
		{
			return _0024Qx;
		}
		[CompilerGenerated]
		set
		{
			_0024Qx = value;
		}
	}

	public void _0024idb(string[] _1, int _1)
	{
		if (_1 != null && _1.Length != 0)
		{
			if (_1 == 0)
			{
				_0024sx = _0024Idb(_1);
				return;
			}
			SensitiveWordMap value = _0024Idb(_1);
			_0024Sx.set_Item(_1, value);
		}
	}

	private SensitiveWordMap _0024Idb(string[] _1)
	{
		SensitiveWordMap sensitiveWordMap = new SensitiveWordMap();
		sensitiveWordMap.sensitiveWordMap = new Dictionary<char, SensitiveWordNode>(_1.Length);
		Dictionary<char, SensitiveWordNode> dictionary = null;
		SensitiveWordNode sensitiveWordNode = null;
		foreach (string obj in _1)
		{
			dictionary = sensitiveWordMap.sensitiveWordMap;
			char[] array = obj.ToCharArray();
			for (int j = 0; j < array.Length; j++)
			{
				char c = array[j];
				if (dictionary.ContainsKey(c))
				{
					if (j == array.Length - 1)
					{
						dictionary.get_Item(c).end = true;
						break;
					}
					dictionary = dictionary.get_Item(c).nodes;
					continue;
				}
				sensitiveWordNode = new SensitiveWordNode();
				sensitiveWordNode.name = c;
				if (!sensitiveWordNode.end)
				{
					sensitiveWordNode.end = ((j == array.Length - 1) ? true : false);
				}
				sensitiveWordNode.nodes = new Dictionary<char, SensitiveWordNode>(4);
				dictionary.Add(c, sensitiveWordNode);
				dictionary = sensitiveWordNode.nodes;
			}
		}
		return sensitiveWordMap;
	}

	public void _0024jdb(string _1, int _1)
	{
		if (_1 != null && _1 > 0)
		{
			_1 = _1.ToLower().Trim();
			if (!(_1 == "") && _0024Sx.TryGetValue(_1, out var value))
			{
				_0024tx.set_Item(_1, value);
			}
		}
	}

	public bool _0024Jdb(string _1, string _1)
	{
		if (!InitWordMap)
		{
			return false;
		}
		List<SensitiveWordMap> list = _0024ldb(_1);
		bool result = false;
		foreach (SensitiveWordMap item in list)
		{
			for (int i = 0; i < _1.Length; i++)
			{
				if (_0024Ldb(item, _1, i) > 0)
				{
					result = true;
				}
			}
		}
		return result;
	}

	public string _0024kdb(string _1, string _1, E_Match_Type _1 = E_Match_Type.E_MATCH_MAX)
	{
		if (!InitWordMap)
		{
			return _1;
		}
		List<SensitiveWordMap> list = _0024ldb(_1);
		List<string> list2 = new List<string>();
		foreach (SensitiveWordMap item in list)
		{
			foreach (string item2 in _0024mdb(item, _1, _1))
			{
				if (!list2.Contains(item2))
				{
					list2.Add(item2);
				}
			}
		}
		list2.Sort((string text3, string text2) => text2.Length - text3.Length);
		string text = _1;
		foreach (string item3 in list2)
		{
			text = text.Replace(item3, _0024Mdb());
		}
		return text;
	}

	public bool _0024Kdb(SensitiveWordMap _1, string _1, E_Match_Type _1 = E_Match_Type.E_MATCH_MIN)
	{
		if (!InitWordMap || _1 == null)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < _1.Length; i++)
		{
			if (_0024Ldb(_1, _1, i, _1) > 0)
			{
				result = true;
			}
		}
		return result;
	}

	private List<SensitiveWordMap> _0024ldb(string _1)
	{
		List<SensitiveWordMap> list = new List<SensitiveWordMap>();
		if (_0024sx != null)
		{
			list.Add(_0024sx);
		}
		if (_1 != null)
		{
			_1 = _1.ToLower().Trim();
			if (_1 != "" && _0024tx.TryGetValue(_1, out var value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	private int _0024Ldb(SensitiveWordMap _1, string _1, int _1, E_Match_Type _1 = E_Match_Type.E_MATCH_MIN)
	{
		if (_1 == null)
		{
			return 0;
		}
		Dictionary<char, SensitiveWordNode> dictionary = _1.sensitiveWordMap;
		bool flag = false;
		int num = 0;
		_1 = _1.ToLower();
		char[] array = _1.ToCharArray();
		char c = array[0];
		for (int i = _1; i < _1.Length; i++)
		{
			c = array[i];
			if (dictionary.ContainsKey(c))
			{
				if (dictionary.get_Item(c).end)
				{
					flag = true;
					num++;
					if (_1 == E_Match_Type.E_MATCH_MIN)
					{
						break;
					}
					dictionary = dictionary.get_Item(c).nodes;
				}
				else
				{
					dictionary = dictionary.get_Item(c).nodes;
					num++;
				}
			}
			else
			{
				if (num <= 0 || !_0024rx.ContainsKey(c))
				{
					break;
				}
				num++;
			}
		}
		if (num < 1 || !flag)
		{
			num = 0;
		}
		return num;
	}

	public HashSet<string> _0024mdb(SensitiveWordMap _1, string _1, E_Match_Type _1 = E_Match_Type.E_MATCH_MIN)
	{
		if (!InitWordMap || _1 == null)
		{
			return new HashSet<string>();
		}
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 0; i < _1.Length; i++)
		{
			int num = _0024Ldb(_1, _1, i, _1);
			if (num > 0)
			{
				hashSet.Add(_1.Substring(i, num));
				i = i + num - 1;
			}
		}
		return hashSet;
	}

	private string _0024Mdb()
	{
		return "***";
	}
}
