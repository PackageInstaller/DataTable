using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public static class BattleActorCollector
{
	public static void _0024scb(IBattleActorEnv _1, BattleActorChar _1, int _1, bool _1, ref List<BattleActorChar> _1)
	{
		BattleGrid battleGrid = _1._0024WbC();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_1);
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			foreach (BattleActorChar item in _1._0024NqC())
			{
				if (item != null && _1 != null && (_1 || _1 != item) && !_1.Contains(item))
				{
					_1.Add(item);
				}
			}
			return;
		}
		ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024By(_1, battleGrid, configDataBufRangeToForm.FormType, _1._0024PbC());
		foreach (BattleGrid item2 in listUsePool)
		{
			if (item2 != null)
			{
				BattleActorChar battleActorChar = item2._0024jH();
				if (battleActorChar != null && _1 != null && (_1 || _1 != battleActorChar) && !_1.Contains(battleActorChar))
				{
					_1.Add(battleActorChar);
				}
			}
		}
		listUsePool._0024Hf();
	}

	public static void _0024Scb(BattleActorBase _1, IBattleActorEnv _1, List<BattleActorBase> _1, int _1, int _1)
	{
		if (_1.Count == 0)
		{
			return;
		}
		ConfigDataActorBufTargetFilterInfo configDataActorBufTargetFilterInfo = ConfigDataLoader.Instance.GetConfigDataActorBufTargetFilterInfo(_1);
		if (_1 <= 0 || _1 >= _1.Count)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		if (configDataActorBufTargetFilterInfo != null)
		{
			num = configDataActorBufTargetFilterInfo.SortProp;
			num2 = configDataActorBufTargetFilterInfo.SortOrder;
		}
		if (num == 0)
		{
			for (int i = 0; i < _1.Count; i++)
			{
				int num3 = _1._0024NAd(_1.Count);
				if (num3 != i)
				{
					BattleActorBase value = _1.get_Item(num3);
					_1.set_Item(num3, _1.get_Item(i));
					_1.set_Item(i, value);
				}
			}
		}
		else
		{
			_0024tcb(_1, _1, num, num2);
		}
	}

	public static void _0024tcb(BattleActorBase _1, List<BattleActorBase> _1, int _1, int _1)
	{
		switch (_1)
		{
		case 1:
			_1.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = (int)(long)(battleActorBase._0024WAC() - battleActorBase2._0024WAC());
				return (num != 0) ? ((_1 != 1) ? (-num) : num) : (battleActorBase._0024EbC() - battleActorBase2._0024EbC());
			});
			break;
		case 2:
			_1.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = (int)(long)(battleActorBase._0024XAC() - battleActorBase2._0024XAC());
				return (num != 0) ? ((_1 != 1) ? (-num) : num) : (battleActorBase._0024EbC() - battleActorBase2._0024EbC());
			});
			break;
		case 3:
			_1.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = (int)(long)(battleActorBase.GetAttack() - battleActorBase2.GetAttack());
				return (num != 0) ? ((_1 != 1) ? (-num) : num) : (battleActorBase._0024EbC() - battleActorBase2._0024EbC());
			});
			break;
		case 4:
			_1.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = (int)(long)(battleActorBase.GetSpirit() - battleActorBase2.GetSpirit());
				return (num != 0) ? ((_1 != 1) ? (-num) : num) : (battleActorBase._0024EbC() - battleActorBase2._0024EbC());
			});
			break;
		case 5:
			_1.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = battleActorBase.GetCurrHp() - battleActorBase2.GetCurrHp();
				if (num != 0)
				{
					if (_1 != 1)
					{
						return -num;
					}
					return num;
				}
				int num2 = battleActorBase.GetHpPercent() - battleActorBase2.GetHpPercent();
				return (num2 != 0) ? ((_1 != 1) ? (-num2) : num2) : (battleActorBase._0024EbC() - battleActorBase2._0024EbC());
			});
			break;
		case 6:
			_1.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = battleActorBase._0024dBC() - battleActorBase2._0024dBC();
				return (num != 0) ? ((_1 != 1) ? (-num) : num) : (battleActorBase._0024EbC() - battleActorBase2._0024EbC());
			});
			break;
		case 7:
			_1.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = battleActorBase.GetHpPercent() - battleActorBase2.GetHpPercent();
				if (num != 0)
				{
					if (_1 != 1)
					{
						return -num;
					}
					return num;
				}
				int num2 = battleActorBase.GetCurrHp() - battleActorBase2.GetCurrHp();
				return (num2 != 0) ? ((_1 != 1) ? (-num2) : num2) : (battleActorBase._0024EbC() - battleActorBase2._0024EbC());
			});
			break;
		case 8:
			_1.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = (int)(long)(battleActorBase._0024ZAC() - battleActorBase2._0024ZAC());
				return (num != 0) ? ((_1 != 1) ? (-num) : num) : (battleActorBase._0024EbC() - battleActorBase2._0024EbC());
			});
			break;
		case 9:
			_1.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = (int)(long)Fix64.Max(battleActorBase.GetAttack(), battleActorBase.GetSpirit());
				int num2 = (int)(long)Fix64.Max(battleActorBase2.GetAttack(), battleActorBase2.GetSpirit());
				int num3 = num - num2;
				return (num3 != 0) ? ((_1 != 1) ? (-num3) : num3) : (battleActorBase._0024EbC() - battleActorBase2._0024EbC());
			});
			break;
		case 10:
			_1.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = 0;
				int num2 = 0;
				if (_1 != null)
				{
					num = battleActorBase._0024pbC()._0024Bf(_1._0024pbC());
					num2 = battleActorBase2._0024pbC()._0024Bf(_1._0024pbC());
				}
				int num3 = num - num2;
				return (num3 != 0) ? ((_1 != 1) ? (-num3) : num3) : (battleActorBase._0024EbC() - battleActorBase2._0024EbC());
			});
			break;
		}
	}
}
