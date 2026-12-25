using System.Collections.Generic;
using System.Text;

namespace BlackJack.UtilityTools;

public class SensitiveWords
{
	private HashSet<char> m_determinedNoSensitiveCharCache = new HashSet<char>();

	private Dictionary<char, LinkedList<string>> m_initialChar2Word = new Dictionary<char, LinkedList<string>>();

	public void InitSensitiveWord(string p1)
	{
		if (p1 != null && p1.Length > 0)
		{
			char key = p1.get_Chars(0);
			if (!m_initialChar2Word.TryGetValue(key, out var value))
			{
				value = new LinkedList<string>();
				m_initialChar2Word.Add(key, value);
			}
			InsertWordByLength(value, p1);
		}
	}

	private void InsertWordByLength(LinkedList<string> p1, string p2)
	{
		LinkedListNode<string> linkedListNode = p1.First;
		while (linkedListNode != null && p2.Length < linkedListNode.Value.Length)
		{
			linkedListNode = linkedListNode.Next;
		}
		if (linkedListNode != null)
		{
			p1.AddBefore(linkedListNode, p2);
		}
		else
		{
			p1.AddLast(p2);
		}
	}

	public bool IsSensitiveWord(string p1)
	{
		if (p1 == null)
		{
			return true;
		}
		m_determinedNoSensitiveCharCache.Clear();
		for (int i = 0; i < p1.Length; i++)
		{
			char c = p1.get_Chars(i);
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
				if (p1.Contains(item))
				{
					return true;
				}
			}
			m_determinedNoSensitiveCharCache.Add(c);
		}
		return false;
	}

	public string ReplaceSensitiveWord(string p1, char p2 = '*')
	{
		if (p1 == null)
		{
			return p1;
		}
		m_determinedNoSensitiveCharCache.Clear();
		StringBuilder stringBuilder = new StringBuilder(p1);
		bool flag = false;
		int length = p1.Length;
		for (int i = 0; i < length; i++)
		{
			char c = stringBuilder.get_Chars(i);
			if (c == p2 || IsInDeterminedNoSensitiveCharCache(c))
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
				if (p1.Contains(item))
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
					string newValue = CombineReplaceChar(p2, length2);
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
			return p1;
		}
		return stringBuilder.ToString();
	}

	private bool IsInDeterminedNoSensitiveCharCache(char p1)
	{
		return m_determinedNoSensitiveCharCache.Contains(p1);
	}

	private string CombineReplaceChar(char p1, int p2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < p2; i++)
		{
			stringBuilder.Append(p1);
		}
		return stringBuilder.ToString();
	}
}
