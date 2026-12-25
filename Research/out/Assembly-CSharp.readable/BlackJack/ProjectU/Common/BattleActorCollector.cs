using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public static class BattleActorCollector
{
	public static void _0024YCb(IBattleActorEnv p1, BattleActorChar p2, int p3, bool p4, ref List<BattleActorChar> p5)
	{
		BattleGrid p6 = p2._0024oGC();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(p3);
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			foreach (BattleActorChar item in p1._0024QVC())
			{
				if (item != null && p5 != null && (p4 || p2 != item) && !p5.Contains(item))
				{
					p5.Add(item);
				}
			}
			return;
		}
		ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024Dy(p1, p6, configDataBufRangeToForm.FormType, p2._0024hGC());
		foreach (BattleGrid item2 in listUsePool)
		{
			if (item2 != null)
			{
				BattleActorChar battleActorChar = item2._0024JH();
				if (battleActorChar != null && p5 != null && (p4 || p2 != battleActorChar) && !p5.Contains(battleActorChar))
				{
					p5.Add(battleActorChar);
				}
			}
		}
		listUsePool._0024if();
	}

	public static void _0024zCb(BattleActorBase p1, IBattleActorEnv p2, List<BattleActorBase> p3, int p4, int p5)
	{
		if (p3.Count == 0)
		{
			return;
		}
		ConfigDataActorBufTargetFilterInfo configDataActorBufTargetFilterInfo = ConfigDataLoader.Instance.GetConfigDataActorBufTargetFilterInfo(p4);
		if (p5 <= 0 || p5 >= p3.Count)
		{
			return;
		}
		int num = 0;
		int p6 = 0;
		if (configDataActorBufTargetFilterInfo != null)
		{
			num = configDataActorBufTargetFilterInfo.SortProp;
			p6 = configDataActorBufTargetFilterInfo.SortOrder;
		}
		if (num == 0)
		{
			for (int i = 0; i < p3.Count; i++)
			{
				int num2 = p2._0024Rgd(p3.Count);
				if (num2 != i)
				{
					BattleActorBase value = p3.get_Item(num2);
					p3.set_Item(num2, p3.get_Item(i));
					p3.set_Item(i, value);
				}
			}
		}
		else
		{
			_0024ZCb(p1, p3, num, p6);
		}
	}

	public static void _0024ZCb(BattleActorBase p1, List<BattleActorBase> p2, int p3, int p4)
	{
		switch (p3)
		{
		case 1:
			p2.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = (int)(long)(battleActorBase._0024ogC() - battleActorBase2._0024ogC());
				return (num != 0) ? ((p4 != 1) ? (-num) : num) : (battleActorBase._0024wgC() - battleActorBase2._0024wgC());
			});
			break;
		case 2:
			p2.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = (int)(long)(battleActorBase._0024pgC() - battleActorBase2._0024pgC());
				return (num != 0) ? ((p4 != 1) ? (-num) : num) : (battleActorBase._0024wgC() - battleActorBase2._0024wgC());
			});
			break;
		case 3:
			p2.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = (int)(long)(battleActorBase.GetAttack() - battleActorBase2.GetAttack());
				return (num != 0) ? ((p4 != 1) ? (-num) : num) : (battleActorBase._0024wgC() - battleActorBase2._0024wgC());
			});
			break;
		case 4:
			p2.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = (int)(long)(battleActorBase.GetSpirit() - battleActorBase2.GetSpirit());
				return (num != 0) ? ((p4 != 1) ? (-num) : num) : (battleActorBase._0024wgC() - battleActorBase2._0024wgC());
			});
			break;
		case 5:
			p2.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = battleActorBase.GetCurrHp() - battleActorBase2.GetCurrHp();
				if (num != 0)
				{
					if (p4 != 1)
					{
						return -num;
					}
					return num;
				}
				int num2 = battleActorBase.GetHpPercent() - battleActorBase2.GetHpPercent();
				return (num2 != 0) ? ((p4 != 1) ? (-num2) : num2) : (battleActorBase._0024wgC() - battleActorBase2._0024wgC());
			});
			break;
		case 6:
			p2.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = battleActorBase._0024UGC() - battleActorBase2._0024UGC();
				return (num != 0) ? ((p4 != 1) ? (-num) : num) : (battleActorBase._0024wgC() - battleActorBase2._0024wgC());
			});
			break;
		case 7:
			p2.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = battleActorBase.GetHpPercent() - battleActorBase2.GetHpPercent();
				if (num != 0)
				{
					if (p4 != 1)
					{
						return -num;
					}
					return num;
				}
				int num2 = battleActorBase.GetCurrHp() - battleActorBase2.GetCurrHp();
				return (num2 != 0) ? ((p4 != 1) ? (-num2) : num2) : (battleActorBase._0024wgC() - battleActorBase2._0024wgC());
			});
			break;
		case 8:
			p2.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = (int)(long)(battleActorBase._0024rgC() - battleActorBase2._0024rgC());
				return (num != 0) ? ((p4 != 1) ? (-num) : num) : (battleActorBase._0024wgC() - battleActorBase2._0024wgC());
			});
			break;
		case 9:
			p2.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = (int)(long)Fix64.Max(battleActorBase.GetAttack(), battleActorBase.GetSpirit());
				int num2 = (int)(long)Fix64.Max(battleActorBase2.GetAttack(), battleActorBase2.GetSpirit());
				int num3 = num - num2;
				return (num3 != 0) ? ((p4 != 1) ? (-num3) : num3) : (battleActorBase._0024wgC() - battleActorBase2._0024wgC());
			});
			break;
		case 10:
			p2.Sort((BattleActorBase battleActorBase, BattleActorBase battleActorBase2) =>
			{
				int num = 0;
				int num2 = 0;
				if (p1 != null)
				{
					num = battleActorBase._0024GGC()._0024cf(p1._0024GGC());
					num2 = battleActorBase2._0024GGC()._0024cf(p1._0024GGC());
				}
				int num3 = num - num2;
				return (num3 != 0) ? ((p4 != 1) ? (-num3) : num3) : (battleActorBase._0024wgC() - battleActorBase2._0024wgC());
			});
			break;
		}
	}
}
