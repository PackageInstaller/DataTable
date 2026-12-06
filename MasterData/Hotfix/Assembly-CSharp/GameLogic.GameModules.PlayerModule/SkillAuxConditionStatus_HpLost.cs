using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_HpLost : SkillAuxConditionStatus
{
	private string _op = "";

	private float _value;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 1)
		{
			return true;
		}
		if (_paramCount == 3)
		{
			_op = in_listConditionParam.get_Item(1);
			_value = in_listConditionParam.get_Item(2).ToFloat();
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (in_extraParamLong != null && in_extraParamLong.Length == 2 && in_selfNotNull.MaxHp > 0)
		{
			long num = in_extraParamLong[0] - in_extraParamLong[1];
			if (num > 0)
			{
				if (_paramCount == 1)
				{
					return true;
				}
				if (_paramCount == 3)
				{
					float in_v = (float)num / (float)in_selfNotNull.MaxHp;
					return Misc.FloatCompare(_op, in_v, _value);
				}
			}
		}
		return false;
	}
}
