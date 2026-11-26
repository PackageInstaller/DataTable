using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.WorldAbility.Ecology;

namespace Lens.Gameplay.Modules.Azur;

public class RangeFilterAction : IEcologyAction
{
	private Dictionary<int, FindFilter> m_FilterList = new Dictionary<int, FindFilter>();

	public bool Init()
	{
		return true;
	}

	public bool StartGroupAction(IEcologyData data)
	{
		if (data is RangeFilterActionData data2)
		{
			FindFilter findFilter = new FindFilter();
			m_FilterList.Add(data.GetEcologyId(), findFilter);
			findFilter.Init();
			findFilter.StartAction(data2);
			return true;
		}
		return false;
	}

	public bool StopGroupAction(int ecologyId)
	{
		if (!m_FilterList.TryGetValue(ecologyId, out var value))
		{
			return false;
		}
		value.StopAction(ecologyId);
		m_FilterList.Remove(ecologyId);
		return true;
	}

	public bool Update(float deltaTime)
	{
		List<FindFilter> list = AzurCollectionPool<List<FindFilter>, FindFilter>.Get();
		foreach (KeyValuePair<int, FindFilter> filter in m_FilterList)
		{
			list.Add(filter.Value);
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			list.get_Item(num).Update(deltaTime);
		}
		list.Clear();
		AzurCollectionPool<List<FindFilter>, FindFilter>.Release(list);
		return true;
	}

	public bool Dispose()
	{
		List<FindFilter> list = AzurCollectionPool<List<FindFilter>, FindFilter>.Get();
		foreach (KeyValuePair<int, FindFilter> filter in m_FilterList)
		{
			list.Add(filter.Value);
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			list.get_Item(num).Dispose();
		}
		list.Clear();
		AzurCollectionPool<List<FindFilter>, FindFilter>.Release(list);
		m_FilterList.Clear();
		return true;
	}
}
