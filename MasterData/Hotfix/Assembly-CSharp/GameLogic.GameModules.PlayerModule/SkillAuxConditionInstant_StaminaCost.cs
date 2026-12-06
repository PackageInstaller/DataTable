using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_StaminaCost : SkillAuxConditionInstant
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
		if (in_extraParamVector3.HasValue && in_invoker != null)
		{
			float x = in_extraParamVector3.Value.x;
			if (_paramCount == 1)
			{
				return x == in_invoker.StaminaMax;
			}
			if (_paramCount == 3)
			{
				return Misc.FloatCompare(_op, x, _value);
			}
		}
		return false;
	}
}
