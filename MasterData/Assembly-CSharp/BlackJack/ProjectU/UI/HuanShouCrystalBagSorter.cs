using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalBagSorter
{
	public HuanShouCrystalSortType value;

	public bool isAscending;

	public void Sort(List<SBSectHuanShouCrystalInstance> _1)
	{
		if (_1 != null && _1.Count > 1)
		{
			switch (value)
			{
			default:
				_1.Sort(DefaultSorter);
				break;
			case HuanShouCrystalSortType.GetSequence:
				_1.Sort(GetSequenceSorter);
				break;
			case HuanShouCrystalSortType.Level:
				_1.Sort(LevelSorter);
				break;
			case HuanShouCrystalSortType.EvolveStage:
				_1.Sort(EvolveStageSorter);
				break;
			case HuanShouCrystalSortType.CrystalType:
				_1.Sort(CrystalTypeSorter);
				break;
			case HuanShouCrystalSortType.EquipStatus:
				_1.Sort(EquipStatusSorter);
				break;
			}
			if (isAscending)
			{
				_1.Reverse();
			}
		}
	}

	private int DefaultSorter(SBSectHuanShouCrystalInstance _1, SBSectHuanShouCrystalInstance _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		if (_1 == null)
		{
			return 1;
		}
		int num = 0;
		num = _1._0024UFe() - _1._0024UFe();
		if (num != 0)
		{
			return num;
		}
		num = _1._0024vFe() - _1._0024vFe();
		if (num != 0)
		{
			return num;
		}
		if (_1._0024TFe() == null)
		{
			return -1;
		}
		if (_1._0024TFe() == null)
		{
			return 1;
		}
		num = _1._0024TFe().Type - _1._0024TFe().Type;
		if (num != 0)
		{
			return num;
		}
		num = CompareEquipStatus(_1, _1);
		if (num != 0)
		{
			return num;
		}
		return CompareId(_1, _1);
	}

	private int GetSequenceSorter(SBSectHuanShouCrystalInstance _1, SBSectHuanShouCrystalInstance _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		if (_1 == null)
		{
			return 1;
		}
		int num = 0;
		num = _1._0024UFe() - _1._0024UFe();
		if (num != 0)
		{
			return num;
		}
		num = _1._0024vFe() - _1._0024vFe();
		if (num != 0)
		{
			return num;
		}
		if (_1._0024TFe() == null)
		{
			return -1;
		}
		if (_1._0024TFe() == null)
		{
			return 1;
		}
		num = _1._0024TFe().Type - _1._0024TFe().Type;
		if (num != 0)
		{
			return num;
		}
		num = CompareEquipStatus(_1, _1);
		if (num != 0)
		{
			return num;
		}
		return CompareId(_1, _1);
	}

	private int LevelSorter(SBSectHuanShouCrystalInstance _1, SBSectHuanShouCrystalInstance _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		if (_1 == null)
		{
			return 1;
		}
		int num = 0;
		num = _1._0024UFe() - _1._0024UFe();
		if (num != 0)
		{
			return num;
		}
		num = _1._0024vFe() - _1._0024vFe();
		if (num != 0)
		{
			return num;
		}
		if (_1._0024TFe() == null)
		{
			return -1;
		}
		if (_1._0024TFe() == null)
		{
			return 1;
		}
		num = _1._0024TFe().Type - _1._0024TFe().Type;
		if (num != 0)
		{
			return num;
		}
		num = CompareEquipStatus(_1, _1);
		if (num != 0)
		{
			return num;
		}
		return CompareId(_1, _1);
	}

	private int EvolveStageSorter(SBSectHuanShouCrystalInstance _1, SBSectHuanShouCrystalInstance _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		if (_1 == null)
		{
			return 1;
		}
		int num = 0;
		num = _1._0024vFe() - _1._0024vFe();
		if (num != 0)
		{
			return num;
		}
		num = _1._0024UFe() - _1._0024UFe();
		if (num != 0)
		{
			return num;
		}
		num = _1._0024TFe().Type - _1._0024TFe().Type;
		if (num != 0)
		{
			return num;
		}
		num = CompareEquipStatus(_1, _1);
		if (num != 0)
		{
			return num;
		}
		return CompareId(_1, _1);
	}

	private int CrystalTypeSorter(SBSectHuanShouCrystalInstance _1, SBSectHuanShouCrystalInstance _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		if (_1 == null)
		{
			return 1;
		}
		if (_1._0024TFe() == null)
		{
			return -1;
		}
		if (_1._0024TFe() == null)
		{
			return 1;
		}
		int num = 0;
		num = _1._0024TFe().Type - _1._0024TFe().Type;
		if (num != 0)
		{
			return num;
		}
		num = _1._0024UFe() - _1._0024UFe();
		if (num != 0)
		{
			return num;
		}
		num = _1._0024vFe() - _1._0024vFe();
		if (num != 0)
		{
			return num;
		}
		num = CompareEquipStatus(_1, _1);
		if (num != 0)
		{
			return num;
		}
		return CompareId(_1, _1);
	}

	private int EquipStatusSorter(SBSectHuanShouCrystalInstance _1, SBSectHuanShouCrystalInstance _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		if (_1 == null)
		{
			return 1;
		}
		int num = 0;
		num = CompareEquipStatus(_1, _1);
		if (num != 0)
		{
			return num;
		}
		num = _1._0024UFe() - _1._0024UFe();
		if (num != 0)
		{
			return num;
		}
		num = _1._0024vFe() - _1._0024vFe();
		if (num != 0)
		{
			return num;
		}
		if (_1._0024TFe() == null)
		{
			return -1;
		}
		if (_1._0024TFe() == null)
		{
			return 1;
		}
		num = _1._0024TFe().Type - _1._0024TFe().Type;
		if (num != 0)
		{
			return num;
		}
		return CompareId(_1, _1);
	}

	private int CompareEquipStatus(SBSectHuanShouCrystalInstance _1, SBSectHuanShouCrystalInstance _1)
	{
		bool flag = HuanShouUtils.IsCrystalEquip(_1);
		bool flag2 = HuanShouUtils.IsCrystalEquip(_1);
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

	private int CompareId(SBSectHuanShouCrystalInstance _1, SBSectHuanShouCrystalInstance _1)
	{
		int num = 0;
		num = _1._0024TFe().ID - _1._0024TFe().ID;
		if (num != 0)
		{
			return num;
		}
		return (int)(_1._0024uFe() - _1._0024uFe());
	}
}
