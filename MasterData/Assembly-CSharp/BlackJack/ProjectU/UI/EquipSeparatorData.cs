using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorData
{
	public EquipSeparatorType EquipType;

	public CharacterSortType SortType;

	public EquipSeparatorMainUITask.PvpTeamData PvpTeamData;

	public int SelectCharId;

	public List<int> OnlyShowCharIds;

	public List<int> OrderFirstCharIds;

	public List<int> ForbidCharIds;

	public EquipSeparatorData(EquipSeparatorType _1)
	{
		EquipType = _1;
		SortType = CharacterSortType.Power;
		PvpTeamData = null;
		SelectCharId = 0;
		OnlyShowCharIds = null;
		OrderFirstCharIds = null;
		ForbidCharIds = null;
	}

	public void SetPvpTeamData(EquipSeparatorMainUITask.PvpTeamData _1)
	{
		PvpTeamData = _1;
		if (_1 != null)
		{
			if (OrderFirstCharIds == null)
			{
				OrderFirstCharIds = new List<int>();
			}
			if (_1.m_myTeamList != null)
			{
				OrderFirstCharIds.AddRange(_1.m_myTeamList);
			}
			if (_1.m_spareTeamList != null)
			{
				OrderFirstCharIds.AddRange(_1.m_spareTeamList);
			}
		}
	}

	public bool IsShowTeamFlag(int _1)
	{
		if (OrderFirstCharIds != null && OrderFirstCharIds.Contains(_1))
		{
			return true;
		}
		if (OnlyShowCharIds != null && OnlyShowCharIds.Contains(_1))
		{
			return true;
		}
		return false;
	}

	public bool IsForbid(int _1)
	{
		if (ForbidCharIds != null && ForbidCharIds.Contains(_1))
		{
			return true;
		}
		return false;
	}
}
