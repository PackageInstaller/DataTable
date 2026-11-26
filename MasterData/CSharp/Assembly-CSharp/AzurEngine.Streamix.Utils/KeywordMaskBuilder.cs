using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace AzurEngine.Streamix.Utils;

public class KeywordMaskBuilder
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("KeywordMaskBuilder");

	private readonly HashSet<string> m_ValidNames = new HashSet<string>();

	private readonly List<string> m_IndexToName = new List<string>();

	private readonly Dictionary<string, int> m_NameToIndex = new Dictionary<string, int>();

	public readonly long DefaultMask;

	public int Count => m_IndexToName.Count;

	public KeywordMaskBuilder(Material[] materials)
	{
		DefaultMask = 0L;
		foreach (Material material in materials)
		{
			if (!material)
			{
				continue;
			}
			LocalKeyword[] enabledKeywords = material.enabledKeywords;
			for (int j = 0; j < enabledKeywords.Length; j++)
			{
				LocalKeyword localKeyword = enabledKeywords[j];
				if (!m_NameToIndex.ContainsKey(localKeyword.name))
				{
					m_NameToIndex.set_Item(localKeyword.name, Count);
					m_IndexToName.Add(localKeyword.name);
					DefaultMask |= 1L << m_NameToIndex.get_Item(localKeyword.name);
				}
			}
			if ((bool)material.shader)
			{
				string[] keywordNames = material.shader.keywordSpace.keywordNames;
				foreach (string item in keywordNames)
				{
					m_ValidNames.Add(item);
				}
			}
		}
	}

	public bool IsValidName(string name)
	{
		return m_ValidNames.Contains(name);
	}

	public int GetOrAllocIndex(string name)
	{
		if (m_NameToIndex.TryGetValue(name, out var value))
		{
			return value;
		}
		if (!m_ValidNames.Contains(name))
		{
			return -1;
		}
		if (Count >= 64)
		{
			sLog.Error("keyword 数量已达 64 上限，无法为 '{0}' 分配有效 Mask bit 位，当前 Count = {1}", name, Count);
			return -1;
		}
		value = Count;
		m_IndexToName.Add(name);
		m_NameToIndex.set_Item(name, value);
		return value;
	}

	public string GetName(int index)
	{
		if (index < 0 || index >= m_IndexToName.Count)
		{
			return null;
		}
		return m_IndexToName.get_Item(index);
	}

	public long BuildKeywordMask(Dictionary<string, bool> keywords)
	{
		if (keywords == null || keywords.Count == 0)
		{
			return DefaultMask;
		}
		long num = DefaultMask;
		foreach (KeyValuePair<string, bool> keyword in keywords)
		{
			int orAllocIndex = GetOrAllocIndex(keyword.Key);
			if (0 <= orAllocIndex && orAllocIndex < 64)
			{
				num = ((!keyword.Value) ? (num & ~(1L << orAllocIndex)) : (num | (1L << orAllocIndex)));
			}
		}
		return num;
	}

	public void Clear()
	{
		m_ValidNames.Clear();
		m_IndexToName.Clear();
		m_NameToIndex.Clear();
	}
}
