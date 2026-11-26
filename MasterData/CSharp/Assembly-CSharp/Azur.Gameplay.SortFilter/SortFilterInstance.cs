using System;
using System.Collections.Generic;

namespace Azur.Gameplay.SortFilter;

public class SortFilterInstance<T>
{
	private readonly int m_SystemId;

	private readonly int m_SystemFilterId;

	private readonly Func<T, SortFilterIdentity> m_Resolver;

	private readonly SortFilterManager m_Manager;

	private readonly Stack<SortFilterContext<T>> m_ContextPool = (Stack<SortFilterContext<T>>)(object)new Stack<SortFilterContext<SortFilterContext<T>>>();

	private readonly MultiFieldComparer<T> m_Comparer = new MultiFieldComparer<T>();

	public List<int> SortKeyList { get; private set; }

	public Dictionary<int, List<int>> FilterKeyDic { get; private set; }

	public bool IsSortReverse { get; private set; }

	public int SystemFilterId => m_SystemFilterId;

	public Action<List<int>, bool> SortCallback { get; }

	public Action<Dictionary<int, List<int>>> FilterCallback { get; }

	public SortFilterInstance(int systemId, Func<T, SortFilterIdentity> resolver, SortFilterManager manager, Action sortCallback = null, Action filterCallback = null)
	{
		SortFilterInstance<T> sortFilterInstance = this;
		m_SystemId = systemId;
		m_SystemFilterId = manager.GetSystemFilterId(systemId);
		m_Resolver = resolver;
		m_Manager = manager;
		SortKeyList = m_Manager.GetDefaultSortKeyList(m_SystemFilterId);
		FilterKeyDic = m_Manager.GetDefaultFilterKeyDic(m_SystemFilterId);
		IsSortReverse = false;
		SortCallback = (List<int> sortKeyList, bool isReverse) =>
		{
			sortFilterInstance.SortKeyList = sortKeyList;
			sortFilterInstance.IsSortReverse = isReverse;
			sortCallback?.Invoke();
		};
		FilterCallback = (Dictionary<int, List<int>> filterKeyDic) =>
		{
			sortFilterInstance.FilterKeyDic = filterKeyDic;
			filterCallback?.Invoke();
		};
	}

	public List<T> Execute(IReadOnlyList<T> sourceList)
	{
		List<SortFilterContext<T>> contexts = BuildContexts(sourceList);
		List<SortFilterContext<T>> list = ApplyFilters(contexts);
		ApplySort(list);
		List<T> list2 = new List<T>(list.Count);
		foreach (SortFilterContext<T> item in list)
		{
			list2.Add(item.OriginalItem);
		}
		ReturnContexts(contexts);
		return list2;
	}

	public List<T> ExecuteSort(IReadOnlyList<T> sourceList)
	{
		List<SortFilterContext<T>> list = BuildContexts(sourceList, sortOnly: true);
		ApplySort(list);
		List<T> list2 = new List<T>(list.Count);
		foreach (SortFilterContext<T> item in list)
		{
			list2.Add(item.OriginalItem);
		}
		ReturnContexts(list);
		return list2;
	}

	public List<T> ExecuteFilter(IReadOnlyList<T> sourceList)
	{
		List<SortFilterContext<T>> contexts = BuildContexts(sourceList, sortOnly: false, filterOnly: true);
		List<SortFilterContext<T>> list = ApplyFilters(contexts);
		List<T> list2 = new List<T>(list.Count);
		foreach (SortFilterContext<T> item in list)
		{
			list2.Add(item.OriginalItem);
		}
		ReturnContexts(contexts);
		return list2;
	}

	public void BindModule(IModuleSortFilter moduleUI)
	{
		moduleUI.SetData(this);
	}

	public void ResetSortFilter(IModuleSortFilter moduleUI)
	{
		SortKeyList = m_Manager.GetDefaultSortKeyList(m_SystemFilterId);
		FilterKeyDic = m_Manager.GetDefaultFilterKeyDic(m_SystemFilterId);
		IsSortReverse = false;
		moduleUI.SetData(this);
	}

	private List<SortFilterContext<T>> BuildContexts(IReadOnlyList<T> sourceList, bool sortOnly = false, bool filterOnly = false)
	{
		List<SortFilterContext<T>> list = new List<SortFilterContext<T>>(sourceList.Count);
		bool flag = !filterOnly && SortKeyList != null && SortKeyList.Count > 0;
		bool flag2 = !sortOnly && FilterKeyDic != null && FilterKeyDic.Count > 0;
		for (int i = 0; i < sourceList.Count; i++)
		{
			T val = sourceList.get_Item(i);
			SortFilterContext<T> sortFilterContext = RentContext();
			sortFilterContext.OriginalItem = val;
			sortFilterContext.SetIdentity(m_Resolver(val));
			if (flag)
			{
				ISortValueProvider sortProvider = m_Manager.GetSortProvider(sortFilterContext.ItemType);
				if (sortProvider != null)
				{
					foreach (int sortKey in SortKeyList)
					{
						(int, int) sortPara = m_Manager.GetSortPara(sortKey);
						sortFilterContext.SortValues.set_Item(sortKey, sortProvider.GetSortValue(sortPara.Item1, sortPara.Item2, sortFilterContext.ItemId, sortFilterContext.Guid));
					}
				}
			}
			if (flag2)
			{
				IFilterMatcher filterMatcher = m_Manager.GetFilterMatcher(sortFilterContext.ItemType);
				if (filterMatcher != null)
				{
					foreach (KeyValuePair<int, List<int>> item in FilterKeyDic)
					{
						if (item.Key != 11 && !filterMatcher.Match(item.Key, item.Value, sortFilterContext.ItemId, sortFilterContext.Guid))
						{
							sortFilterContext.FilterFailCount++;
						}
					}
				}
			}
			list.Add(sortFilterContext);
		}
		return list;
	}

	private List<SortFilterContext<T>> ApplyFilters(List<SortFilterContext<T>> contexts)
	{
		if (FilterKeyDic == null || FilterKeyDic.Count == 0)
		{
			return contexts;
		}
		if (FilterKeyDic.ContainsKey(11))
		{
			return contexts;
		}
		List<SortFilterContext<T>> list = new List<SortFilterContext<T>>();
		foreach (SortFilterContext<T> context in contexts)
		{
			if (context.PassAllFilters())
			{
				list.Add(context);
			}
		}
		return list;
	}

	private void ApplySort(List<SortFilterContext<T>> contexts)
	{
		if (SortKeyList == null || SortKeyList.Count == 0)
		{
			return;
		}
		m_Comparer.Clear();
		HashSet<int> hashSet = (IsSortReverse ? m_Manager.GetConstSortKeySet(m_SystemFilterId) : null);
		foreach (int sortKey in SortKeyList)
		{
			bool flag = m_Manager.GetIsAscending(sortKey);
			if (IsSortReverse && hashSet != null && !hashSet.Contains(sortKey))
			{
				flag = !flag;
			}
			m_Comparer.AddField(sortKey, flag);
		}
		contexts.Sort(m_Comparer);
	}

	private SortFilterContext<T> RentContext()
	{
		if (((Stack<SortFilterContext<SortFilterContext<T>>>)(object)m_ContextPool).Count > 0)
		{
			SortFilterContext<SortFilterContext<T>> sortFilterContext = ((Stack<SortFilterContext<SortFilterContext<T>>>)(object)m_ContextPool).Pop();
			((SortFilterContext<T>)(object)sortFilterContext).Reset();
			return (SortFilterContext<T>)(object)sortFilterContext;
		}
		return new SortFilterContext<T>
		{
			SortValues = new Dictionary<int, SortValue>()
		};
	}

	private void ReturnContexts(List<SortFilterContext<T>> contexts)
	{
		foreach (SortFilterContext<T> context in contexts)
		{
			context.OriginalItem = default;
			((Stack<SortFilterContext<SortFilterContext<T>>>)(object)m_ContextPool).Push((SortFilterContext<SortFilterContext<T>>)(object)context);
		}
	}
}
