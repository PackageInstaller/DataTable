using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;

namespace Azur.Gameplay.Filter;

[Serializable]
public class FilterRulesData<T> where T : BaseFilterData, new()
{
	public bool useTemplate = true;

	public List<T> filterDataList = new List<T>();

	private readonly bool m_IsTemplate;

	public virtual void Deserialize(string str)
	{
		filterDataList.Clear();
		int i = 0;
		if (!m_IsTemplate)
		{
			if (str.Length == 0)
			{
				useTemplate = true;
				return;
			}
			i = 1;
		}
		List<string> list = AzurCollectionPool<List<string>, string>.Get();
		list.Clear();
		str.ToListString(list, '$');
		int count = list.Count;
		if (count > 0)
		{
			if (!m_IsTemplate)
			{
				Converter.TryParseInt(list.get_Item(0), out var result);
				useTemplate = result > 0;
			}
			for (; i < count; i++)
			{
				T val = new T();
				val.Deserialize(list.get_Item(i));
				filterDataList.Add(val);
			}
		}
		list.Clear();
		AzurCollectionPool<List<string>, string>.Release(list);
	}

	public virtual string Serialize()
	{
		if (!m_IsTemplate && useTemplate)
		{
			return "";
		}
		string text = "";
		if (filterDataList.Count > 0)
		{
			List<string> list = AzurCollectionPool<List<string>, string>.Get();
			list.Clear();
			foreach (T filterData in filterDataList)
			{
				list.Add(filterData.Serialize());
			}
			text = ((list.Count != 1) ? string.Join("$", list) : list.get_Item(0));
			list.Clear();
			AzurCollectionPool<List<string>, string>.Release(list);
		}
		if (m_IsTemplate)
		{
			return text;
		}
		return $"{(useTemplate ? 1 : 0)}${text}";
	}

	public FilterRulesData()
	{
		if (typeof(T) == typeof(FilterTemplateData))
		{
			m_IsTemplate = true;
		}
		else
		{
			m_IsTemplate = false;
		}
	}
}
