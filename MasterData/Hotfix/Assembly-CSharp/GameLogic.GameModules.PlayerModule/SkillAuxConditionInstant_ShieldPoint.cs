using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_ShieldPoint : SkillAuxConditionInstant
{
	private float _ratio;

	private string _op = "";

	public override bool Init(List<string> in_listConditionParam)
	{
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
		if (_paramCount == 3 && in_extraParamLong != null && in_extraParamLong.Length > 1)
		{
			int in_v = (int)in_extraParamLong[0];
			int in_v2 = (int)in_extraParamLong[1];
			int in_v3 = (int)(_ratio * (float)in_selfNotNull.MaxShieldPoint);
			if (!Misc.IntCompare(_op, in_v, in_v3))
			{
				return Misc.IntCompare(_op, in_v2, in_v3);
			}
			return false;
		}
		return false;
	}
}
