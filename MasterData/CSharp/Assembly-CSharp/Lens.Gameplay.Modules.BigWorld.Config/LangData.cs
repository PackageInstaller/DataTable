using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class LangData
{
	private string[] m_array;

	private Dictionary<string, TLangData> allTables = new Dictionary<string, TLangData>();

	public string[] GetTableIndex()
	{
		return m_array;
	}

	public void SetIndex(string[] indexes)
	{
		m_array = indexes;
	}

	public void Init()
	{
	}

	public void SetLangData(string group, TLangData data)
	{
		allTables.set_Item(group, data);
	}

	public string GetValue(string group, string langKey)
	{
		if (string.IsNullOrEmpty(group))
		{
			return langKey;
		}
		string value = string.Empty;
		if (allTables.TryGetValue(group, out var value2))
		{
			value2.Value.TryGetValue(langKey, out value);
			return value;
		}
		return value;
	}
}
