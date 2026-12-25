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
	private bool _0024kX;

	private static Dictionary<char, int> _0024KX = new Dictionary<char, int>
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

	private const string _0024lX = "***";

	private SensitiveWordMap _0024LX = new SensitiveWordMap();

	private Dictionary<int, SensitiveWordMap> _0024mX = new Dictionary<int, SensitiveWordMap>();

	private Dictionary<string, SensitiveWordMap> _0024MX = new Dictionary<string, SensitiveWordMap>();

	public bool InitWordMap
	{
		[CompilerGenerated]
		get
		{
			return _0024kX;
		}
		[CompilerGenerated]
		set
		{
			_0024kX = value;
		}
	}

	public void _0024pDb(string[] p1, int p2)
	{
		if (p1 != null && p1.Length != 0)
		{
			if (p2 == 0)
			{
				_0024LX = _0024PDb(p1);
				return;
			}
			SensitiveWordMap value = _0024PDb(p1);
			_0024mX.set_Item(p2, value);
		}
	}

	private SensitiveWordMap _0024PDb(string[] p1)
	{
		SensitiveWordMap sensitiveWordMap = new SensitiveWordMap();
		sensitiveWordMap.sensitiveWordMap = new Dictionary<char, SensitiveWordNode>(p1.Length);
		Dictionary<char, SensitiveWordNode> dictionary = null;
		SensitiveWordNode sensitiveWordNode = null;
		foreach (string obj in p1)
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

	public void _0024qDb(string p1, int p2)
	{
		if (p1 != null && p2 > 0)
		{
			p1 = p1.ToLower().Trim();
			if (!(p1 == "") && _0024mX.TryGetValue(p2, out var value))
			{
				_0024MX.set_Item(p1, value);
			}
		}
	}

	public bool _0024QDb(string p1, string p2)
	{
		if (!InitWordMap)
		{
			return false;
		}
		List<SensitiveWordMap> list = _0024sDb(p1);
		bool result = false;
		foreach (SensitiveWordMap item in list)
		{
			for (int i = 0; i < p2.Length; i++)
			{
				if (_0024SDb(item, p2, i) > 0)
				{
					result = true;
				}
			}
		}
		return result;
	}

	public string _0024rDb(string p1, string p2, E_Match_Type p3 = E_Match_Type.E_MATCH_MAX)
	{
		if (!InitWordMap)
		{
			return p2;
		}
		List<SensitiveWordMap> list = _0024sDb(p1);
		List<string> list2 = new List<string>();
		foreach (SensitiveWordMap item in list)
		{
			foreach (string item2 in _0024tDb(item, p2, p3))
			{
				if (!list2.Contains(item2))
				{
					list2.Add(item2);
				}
			}
		}
		list2.Sort((string text3, string text2) => text2.Length - text3.Length);
		string text = p2;
		foreach (string item3 in list2)
		{
			text = text.Replace(item3, _0024TDb());
		}
		return text;
	}

	public bool _0024RDb(SensitiveWordMap p1, string p2, E_Match_Type p3 = E_Match_Type.E_MATCH_MIN)
	{
		if (!InitWordMap || p1 == null)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < p2.Length; i++)
		{
			if (_0024SDb(p1, p2, i, p3) > 0)
			{
				result = true;
			}
		}
		return result;
	}

	private List<SensitiveWordMap> _0024sDb(string p1)
	{
		List<SensitiveWordMap> list = new List<SensitiveWordMap>();
		if (_0024LX != null)
		{
			list.Add(_0024LX);
		}
		if (p1 != null)
		{
			p1 = p1.ToLower().Trim();
			if (p1 != "" && _0024MX.TryGetValue(p1, out var value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	private int _0024SDb(SensitiveWordMap p1, string p2, int p3, E_Match_Type p4 = E_Match_Type.E_MATCH_MIN)
	{
		if (p1 == null)
		{
			return 0;
		}
		Dictionary<char, SensitiveWordNode> dictionary = p1.sensitiveWordMap;
		bool flag = false;
		int num = 0;
		p2 = p2.ToLower();
		char[] array = p2.ToCharArray();
		char c = array[0];
		for (int i = p3; i < p2.Length; i++)
		{
			c = array[i];
			if (dictionary.ContainsKey(c))
			{
				if (dictionary.get_Item(c).end)
				{
					flag = true;
					num++;
					if (p4 == E_Match_Type.E_MATCH_MIN)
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
				if (num <= 0 || !_0024KX.ContainsKey(c))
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

	public HashSet<string> _0024tDb(SensitiveWordMap p1, string p2, E_Match_Type p3 = E_Match_Type.E_MATCH_MIN)
	{
		if (!InitWordMap || p1 == null)
		{
			return new HashSet<string>();
		}
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 0; i < p2.Length; i++)
		{
			int num = _0024SDb(p1, p2, i, p3);
			if (num > 0)
			{
				hashSet.Add(p2.Substring(i, num));
				i = i + num - 1;
			}
		}
		return hashSet;
	}

	private string _0024TDb()
	{
		return "***";
	}
}
