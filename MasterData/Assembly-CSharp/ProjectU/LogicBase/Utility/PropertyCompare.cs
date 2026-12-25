using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace ProjectU.LogicBase.Utility;

public static class PropertyCompare
{
	public enum CompareOperator
	{
		OpGreaterEqual,
		OpGreater,
		OpLessEqual,
		OpLess,
		Equal
	}

	public static int _0024Kf(int p1, BattleActorBase p2, List<int> p3 = null)
	{
		return _0024lf((CompareAttribute)p1, p2, p3);
	}

	public static int _0024lf(CompareAttribute p1, BattleActorBase p2, List<int> p3 = null)
	{
		switch (p1)
		{
		case CompareAttribute.AttrPhyDef:
			return (int)(long)p2._0024ogC();
		case CompareAttribute.AttrMagDef:
			return (int)(long)p2._0024pgC();
		case CompareAttribute.AttrAtt:
			return (int)(long)p2._0024LGC(PropertiesId.PropertiesId_Attack_F);
		case CompareAttribute.AttrMag:
			return (int)(long)p2._0024LGC(PropertiesId.PropertiesId_Spirit_F);
		case CompareAttribute.AttrCurHp:
			return p2.GetCurrHp();
		case CompareAttribute.AttrCurHpPercent:
			return p2.GetHpPercent();
		case CompareAttribute.AttrCritical:
			return (int)(long)p2._0024rgC();
		case CompareAttribute.MovePointMax:
			return (int)(long)p2._0024sgC();
		case CompareAttribute.BufCount:
			if (p3 == null || p3.Count == 0)
			{
				return 0;
			}
			return p2._0024ZhC(p3.get_Item(0));
		default:
			return 0;
		}
	}

	public static int _0024Lf(CompareAttribute p1, BattleActorBase p2, ActorPropSnapShotInfoBeforeCaskSkill p3, List<int> p4 = null)
	{
		int p5 = p2._0024wgC();
		switch (p1)
		{
		case CompareAttribute.AttrPhyDef:
		case CompareAttribute.AttrMagDef:
		case CompareAttribute.AttrAtt:
		case CompareAttribute.AttrMag:
		case CompareAttribute.AttrCurHp:
		case CompareAttribute.AttrCurHpPercent:
		case CompareAttribute.AttrCritical:
		case CompareAttribute.MovePointMax:
			return (int)(long)p3._0024OYA(p5, p1);
		case CompareAttribute.BufCount:
			if (p4 == null || p4.Count == 0)
			{
				return 0;
			}
			return p2._0024ZhC(p4.get_Item(0));
		default:
			return 0;
		}
	}

	public static bool _0024mf(int p1, int p2, int p3)
	{
		return _0024Mf((CompareOperator)p1, p2, p3);
	}

	public static bool _0024Mf(CompareOperator p1, int p2, int p3)
	{
		return p1 switch
		{
			CompareOperator.OpGreaterEqual => p2 >= p3, 
			CompareOperator.OpGreater => p2 > p3, 
			CompareOperator.OpLessEqual => p2 <= p3, 
			CompareOperator.OpLess => p2 < p3, 
			CompareOperator.Equal => p2 == p3, 
			_ => false, 
		};
	}
}
