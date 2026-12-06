using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_HP : SkillAuxConditionInstant
{
	private float _ratio;

	private string _op = "";

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 1)
		{
			return true;
		}
		if (_paramCount == 3)
		{
			_op = in_listConditionParam.get_Item(1);
			_ratio = in_listConditionParam.get_Item(2).ToInt().ToFloat10000();
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount == 1)
		{
			return true;
		}
		if (_paramCount == 3 && in_extraParamLong != null && in_extraParamLong.Length > 1)
		{
			long in_v = in_extraParamLong[0];
			long in_v2 = in_extraParamLong[1];
			long in_v3 = (long)(_ratio * (float)in_selfNotNull.MaxHp);
			if (!Misc.LongCompare(_op, in_v, in_v3))
			{
				return Misc.LongCompare(_op, in_v2, in_v3);
			}
			return false;
		}
		return false;
	}
}
