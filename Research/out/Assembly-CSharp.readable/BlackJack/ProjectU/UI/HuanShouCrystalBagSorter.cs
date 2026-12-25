using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalBagSorter
{
	public HuanShouCrystalSortType value;

	public bool isAscending;

	public void Sort(List<SBSectHuanShouCrystalInstance> p1)
	{
		if (p1 != null && p1.Count > 1)
		{
			switch (value)
			{
			default:
				p1.Sort(DefaultSorter);
				break;
			case HuanShouCrystalSortType.GetSequence:
				p1.Sort(GetSequenceSorter);
				break;
			case HuanShouCrystalSortType.Level:
				p1.Sort(LevelSorter);
				break;
			case HuanShouCrystalSortType.EvolveStage:
				p1.Sort(EvolveStageSorter);
				break;
			case HuanShouCrystalSortType.CrystalType:
				p1.Sort(CrystalTypeSorter);
				break;
			case HuanShouCrystalSortType.EquipStatus:
				p1.Sort(EquipStatusSorter);
				break;
			}
			if (isAscending)
			{
				p1.Reverse();
			}
		}
	}

	private int DefaultSorter(SBSectHuanShouCrystalInstance p1, SBSectHuanShouCrystalInstance p2)
	{
		if (p2 == null)
		{
			return -1;
		}
		if (p1 == null)
		{
			return 1;
		}
		int num = 0;
		num = p2._0024Vne() - p1._0024Vne();
		if (num != 0)
		{
			return num;
		}
		num = p2._0024wne() - p1._0024wne();
		if (num != 0)
		{
			return num;
		}
		if (p2._0024Une() == null)
		{
			return -1;
		}
		if (p1._0024Une() == null)
		{
			return 1;
		}
		num = p2._0024Une().Type - p1._0024Une().Type;
		if (num != 0)
		{
			return num;
		}
		num = CompareEquipStatus(p1, p2);
		if (num != 0)
		{
			return num;
		}
		return CompareId(p1, p2);
	}

	private int GetSequenceSorter(SBSectHuanShouCrystalInstance p1, SBSectHuanShouCrystalInstance p2)
	{
		if (p2 == null)
		{
			return -1;
		}
		if (p1 == null)
		{
			return 1;
		}
		int num = 0;
		num = p2._0024Vne() - p1._0024Vne();
		if (num != 0)
		{
			return num;
		}
		num = p2._0024wne() - p1._0024wne();
		if (num != 0)
		{
			return num;
		}
		if (p2._0024Une() == null)
		{
			return -1;
		}
		if (p1._0024Une() == null)
		{
			return 1;
		}
		num = p2._0024Une().Type - p1._0024Une().Type;
		if (num != 0)
		{
			return num;
		}
		num = CompareEquipStatus(p1, p2);
		if (num != 0)
		{
			return num;
		}
		return CompareId(p1, p2);
	}

	private int LevelSorter(SBSectHuanShouCrystalInstance p1, SBSectHuanShouCrystalInstance p2)
	{
		if (p2 == null)
		{
			return -1;
		}
		if (p1 == null)
		{
			return 1;
		}
		int num = 0;
		num = p2._0024Vne() - p1._0024Vne();
		if (num != 0)
		{
			return num;
		}
		num = p2._0024wne() - p1._0024wne();
		if (num != 0)
		{
			return num;
		}
		if (p2._0024Une() == null)
		{
			return -1;
		}
		if (p1._0024Une() == null)
		{
			return 1;
		}
		num = p2._0024Une().Type - p1._0024Une().Type;
		if (num != 0)
		{
			return num;
		}
		num = CompareEquipStatus(p1, p2);
		if (num != 0)
		{
			return num;
		}
		return CompareId(p1, p2);
	}

	private int EvolveStageSorter(SBSectHuanShouCrystalInstance p1, SBSectHuanShouCrystalInstance p2)
	{
		if (p2 == null)
		{
			return -1;
		}
		if (p1 == null)
		{
			return 1;
		}
		int num = 0;
		num = p2._0024wne() - p1._0024wne();
		if (num != 0)
		{
			return num;
		}
		num = p2._0024Vne() - p1._0024Vne();
		if (num != 0)
		{
			return num;
		}
		num = p2._0024Une().Type - p1._0024Une().Type;
		if (num != 0)
		{
			return num;
		}
		num = CompareEquipStatus(p1, p2);
		if (num != 0)
		{
			return num;
		}
		return CompareId(p1, p2);
	}

	private int CrystalTypeSorter(SBSectHuanShouCrystalInstance p1, SBSectHuanShouCrystalInstance p2)
	{
		if (p2 == null)
		{
			return -1;
		}
		if (p1 == null)
		{
			return 1;
		}
		if (p2._0024Une() == null)
		{
			return -1;
		}
		if (p1._0024Une() == null)
		{
			return 1;
		}
		int num = 0;
		num = p2._0024Une().Type - p1._0024Une().Type;
		if (num != 0)
		{
			return num;
		}
		num = p2._0024Vne() - p1._0024Vne();
		if (num != 0)
		{
			return num;
		}
		num = p2._0024wne() - p1._0024wne();
		if (num != 0)
		{
			return num;
		}
		num = CompareEquipStatus(p1, p2);
		if (num != 0)
		{
			return num;
		}
		return CompareId(p1, p2);
	}

	private int EquipStatusSorter(SBSectHuanShouCrystalInstance p1, SBSectHuanShouCrystalInstance p2)
	{
		if (p2 == null)
		{
			return -1;
		}
		if (p1 == null)
		{
			return 1;
		}
		int num = 0;
		num = CompareEquipStatus(p1, p2);
		if (num != 0)
		{
			return num;
		}
		num = p2._0024Vne() - p1._0024Vne();
		if (num != 0)
		{
			return num;
		}
		num = p2._0024wne() - p1._0024wne();
		if (num != 0)
		{
			return num;
		}
		if (p2._0024Une() == null)
		{
			return -1;
		}
		if (p1._0024Une() == null)
		{
			return 1;
		}
		num = p2._0024Une().Type - p1._0024Une().Type;
		if (num != 0)
		{
			return num;
		}
		return CompareId(p1, p2);
	}

	private int CompareEquipStatus(SBSectHuanShouCrystalInstance p1, SBSectHuanShouCrystalInstance p2)
	{
		bool flag = HuanShouUtils.IsCrystalEquip(p1);
		bool flag2 = HuanShouUtils.IsCrystalEquip(p2);
		if (flag == flag2)
		{
			return 0;
		}
		if (flag)
		{
			return -1;
		}
		return 1;
	}

	private int CompareId(SBSectHuanShouCrystalInstance p1, SBSectHuanShouCrystalInstance p2)
	{
		int num = 0;
		num = p2._0024Une().ID - p1._0024Une().ID;
		if (num != 0)
		{
			return num;
		}
		return (int)(p2._0024vne() - p1._0024vne());
	}
}
