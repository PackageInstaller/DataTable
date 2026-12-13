using System.Collections.Generic;
using System.Text;

namespace BlackJack.UtilityTools;

public class SensitiveWords
{
	private HashSet<char> m_determinedNoSensitiveCharCache = new HashSet<char>();

	private Dictionary<char, LinkedList<string>> m_initialChar2Word = new Dictionary<char, LinkedList<string>>();

	public void InitSensitiveWord(string _1)
	{
		if (_1 != null && _1.Length > 0)
		{
			char key = _1.get_Chars(0);
			if (!m_initialChar2Word.TryGetValue(key, out var value))
			{
				value = new LinkedList<string>();
				m_initialChar2Word.Add(key, value);
			}
			InsertWordByLength(value, _1);
		}
	}

	private void InsertWordByLength(LinkedList<string> _1, string _1)
	{
		LinkedListNode<string> linkedListNode = _1.First;
		while (linkedListNode != null && _1.Length < linkedListNode.Value.Length)
		{
			linkedListNode = linkedListNode.Next;
		}
		if (linkedListNode != null)
		{
			_1.AddBefore(linkedListNode, _1);
		}
		else
		{
			_1.AddLast(_1);
		}
	}

	public bool IsSensitiveWord(string _1)
	{
		if (_1 == null)
		{
			return true;
		}
		m_determinedNoSensitiveCharCache.Clear();
		for (int i = 0; i < _1.Length; i++)
		{
			char c = _1.get_Chars(i);
			if (IsInDeterminedNoSensitiveCharCache(c))
			{
				continue;
			}
			if (!m_initialChar2Word.TryGetValue(c, out var value))
			{
				m_determinedNoSensitiveCharCache.Add(c);
				continue;
			}
			foreach (string item in value)
			{
				if (_1.Contains(item))
				{
					return true;
				}
			}
			m_determinedNoSensitiveCharCache.Add(c);
		}
		return false;
	}

	public string ReplaceSensitiveWord(string _1, char _1 = '*')
	{
		if (_1 == null)
		{
			return _1;
		}
		m_determinedNoSensitiveCharCache.Clear();
		StringBuilder stringBuilder = new StringBuilder(_1);
		bool flag = false;
		int length = _1.Length;
		for (int i = 0; i < length; i++)
		{
			char c = stringBuilder.get_Chars(i);
			if (c == _1 || IsInDeterminedNoSensitiveCharCache(c))
			{
				continue;
			}
			if (!m_initialChar2Word.TryGetValue(c, out var value))
			{
				m_determinedNoSensitiveCharCache.Add(c);
				continue;
			}
			int num = 0;
			bool flag2 = false;
			foreach (string item in value)
			{
				if (_1.Contains(item))
				{
					int length2 = item.Length;
					if (!flag2)
					{
						num = length2 - 1;
						flag2 = true;
					}
					else if (num < length2 - 1)
					{
						num = length2 - 1;
					}
					flag = true;
					string newValue = CombineReplaceChar(_1, length2);
					stringBuilder.Replace(item, newValue, i, length - i);
				}
			}
			m_determinedNoSensitiveCharCache.Add(c);
			if (flag2)
			{
				i += num;
			}
		}
		if (!flag)
		{
			return _1;
		}
		return stringBuilder.ToString();
	}

	private bool IsInDeterminedNoSensitiveCharCache(char _1)
	{
		return m_determinedNoSensitiveCharCache.Contains(_1);
	}

	private string CombineReplaceChar(char _1, int _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < _1; i++)
		{
			stringBuilder.Append(_1);
		}
		return stringBuilder.ToString();
	}
}
