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

	public static int _0024Kf(int _1, BattleActorBase _1, List<int> _1 = null)
	{
		return _0024lf((CompareAttribute)_1, _1, _1);
	}

	public static int _0024lf(CompareAttribute _1, BattleActorBase _1, List<int> _1 = null)
	{
		switch (_1)
		{
		case CompareAttribute.AttrPhyDef:
			return (int)(long)_1._0024SfC();
		case CompareAttribute.AttrMagDef:
			return (int)(long)_1._0024TfC();
		case CompareAttribute.AttrAtt:
			return (int)(long)_1._0024qFC(PropertiesId.PropertiesId_Attack_F);
		case CompareAttribute.AttrMag:
			return (int)(long)_1._0024qFC(PropertiesId.PropertiesId_Spirit_F);
		case CompareAttribute.AttrCurHp:
			return _1.GetCurrHp();
		case CompareAttribute.AttrCurHpPercent:
			return _1.GetHpPercent();
		case CompareAttribute.AttrCritical:
			return (int)(long)_1._0024VfC();
		case CompareAttribute.MovePointMax:
			return (int)(long)_1._0024WfC();
		case CompareAttribute.BufCount:
			if (_1 == null || _1.Count == 0)
			{
				return 0;
			}
			return _1._0024DGC(_1.get_Item(0));
		default:
			return 0;
		}
	}

	public static int _0024Lf(CompareAttribute _1, BattleActorBase _1, ActorPropSnapShotInfoBeforeCaskSkill _1, List<int> _1 = null)
	{
		int num = _1._0024AFC();
		switch (_1)
		{
		case CompareAttribute.AttrPhyDef:
		case CompareAttribute.AttrMagDef:
		case CompareAttribute.AttrAtt:
		case CompareAttribute.AttrMag:
		case CompareAttribute.AttrCurHp:
		case CompareAttribute.AttrCurHpPercent:
		case CompareAttribute.AttrCritical:
		case CompareAttribute.MovePointMax:
			return (int)(long)_1._0024UyA(num, _1);
		case CompareAttribute.BufCount:
			if (_1 == null || _1.Count == 0)
			{
				return 0;
			}
			return _1._0024DGC(_1.get_Item(0));
		default:
			return 0;
		}
	}

	public static bool _0024mf(int _1, int _1, int _1)
	{
		return _0024Mf((CompareOperator)_1, _1, _1);
	}

	public static bool _0024Mf(CompareOperator _1, int _1, int _1)
	{
		return _1 switch
		{
			CompareOperator.OpGreaterEqual => _1 >= _1, 
			CompareOperator.OpGreater => _1 > _1, 
			CompareOperator.OpLessEqual => _1 <= _1, 
			CompareOperator.OpLess => _1 < _1, 
			CompareOperator.Equal => _1 == _1, 
			_ => false, 
		};
	}
}
