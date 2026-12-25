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

	public EquipSeparatorData(EquipSeparatorType p1)
	{
		EquipType = p1;
		SortType = CharacterSortType.Power;
		PvpTeamData = null;
		SelectCharId = 0;
		OnlyShowCharIds = null;
		OrderFirstCharIds = null;
		ForbidCharIds = null;
	}

	public void SetPvpTeamData(EquipSeparatorMainUITask.PvpTeamData p1)
	{
		PvpTeamData = p1;
		if (p1 != null)
		{
			if (OrderFirstCharIds == null)
			{
				OrderFirstCharIds = new List<int>();
			}
			if (p1.m_myTeamList != null)
			{
				OrderFirstCharIds.AddRange(p1.m_myTeamList);
			}
			if (p1.m_spareTeamList != null)
			{
				OrderFirstCharIds.AddRange(p1.m_spareTeamList);
			}
		}
	}

	public bool IsShowTeamFlag(int p1)
	{
		if (OrderFirstCharIds != null && OrderFirstCharIds.Contains(p1))
		{
			return true;
		}
		if (OnlyShowCharIds != null && OnlyShowCharIds.Contains(p1))
		{
			return true;
		}
		return false;
	}

	public bool IsForbid(int p1)
	{
		if (ForbidCharIds != null && ForbidCharIds.Contains(p1))
		{
			return true;
		}
		return false;
	}
}
