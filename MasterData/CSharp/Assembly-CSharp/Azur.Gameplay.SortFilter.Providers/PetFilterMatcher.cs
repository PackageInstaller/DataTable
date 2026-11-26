using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.SortFilter.Providers;

public class PetFilterMatcher : IFilterMatcher
{
	private PetStore m_PetStore => StoreManager.GetStore<PetStore>();

	private SortFilterManager m_Manager => SortFilterManager.Instance;

	public bool Match(int filterType, List<int> selectedIds, int itemId, long guid)
	{
		PetData petData = null;
		if (guid != 0L)
		{
			petData = m_PetStore.GetPet((ulong)guid);
		}
		switch (filterType)
		{
		case 2:
		{
			List<int> selectedIds4 = m_Manager.ConvertIdListIfNeeded(filterType, selectedIds);
			return MatchMultiValue(TDBaseTable<TDPetTable, TDPet, int>.GetData(itemId).element, selectedIds4);
		}
		case 12:
		{
			List<int> selectedIds2 = m_Manager.ConvertIdListIfNeeded(filterType, selectedIds);
			return MatchMultiValue(TDBaseTable<TDMountTable, TDMount, int>.GetData(itemId).moveType, selectedIds2);
		}
		case 13:
			return m_Manager.ConvertIdListIfNeeded(filterType, selectedIds).Contains(m_PetStore.GetPetGradeNew((ulong)guid).Item2);
		case 15:
		{
			int item2 = ((petData != null && petData.GetIsSpecialPet()) ? 11 : 12);
			return selectedIds.Contains(item2);
		}
		case 14:
		{
			int item4 = 10;
			return selectedIds.Contains(item4);
		}
		case 32:
		{
			int item3 = ((selectedIds.Count > 0) ? selectedIds.get_Item(0) : 0);
			return selectedIds.Contains(item3);
		}
		case 33:
		{
			List<int> list = new List<int>();
			if (petData != null)
			{
				if (petData.GetIsSpecialPet())
				{
					int filterContentTargetTDIdByIndex = m_Manager.GetFilterContentTargetTDIdByIndex(filterType, 0);
					int filterOptionValue = m_Manager.GetFilterOptionValue(filterType, filterContentTargetTDIdByIndex);
					if (filterOptionValue != 0)
					{
						list.Add(filterOptionValue);
					}
				}
				if (petData.colorMatId != 0)
				{
					int filterContentTargetTDIdByIndex2 = m_Manager.GetFilterContentTargetTDIdByIndex(filterType, 1);
					int filterOptionValue2 = m_Manager.GetFilterOptionValue(filterType, filterContentTargetTDIdByIndex2);
					if (filterOptionValue2 != 0)
					{
						list.Add(filterOptionValue2);
					}
				}
				if (petData.HasFlashGene())
				{
					int filterContentTargetTDIdByIndex3 = m_Manager.GetFilterContentTargetTDIdByIndex(filterType, 2);
					int filterOptionValue3 = m_Manager.GetFilterOptionValue(filterType, filterContentTargetTDIdByIndex3);
					if (filterOptionValue3 != 0)
					{
						list.Add(filterOptionValue3);
					}
				}
			}
			return MatchMultiValue(list, selectedIds);
		}
		case 34:
		{
			List<int> selectedIds3 = m_Manager.ConvertIdListIfNeeded(filterType, selectedIds);
			return MatchMultiValue(TDBaseTable<TDPetTable, TDPet, int>.GetData(itemId).battleTag, selectedIds3);
		}
		case 16:
		{
			int item = ((petData != null && petData.isLock) ? 13 : 14);
			return selectedIds.Contains(item);
		}
		default:
			MJLog.LogError("筛选主题{0}在宠物代码未补充，优先找策划确认是否配置正确并找程序接入了", filterType, ELogModule.SortFilter);
			return false;
		}
	}

	private static bool MatchMultiValue(List<int> itemValues, List<int> selectedIds)
	{
		if (itemValues == null)
		{
			return false;
		}
		foreach (int selectedId in selectedIds)
		{
			if (itemValues.Contains(selectedId))
			{
				return true;
			}
		}
		return false;
	}
}
