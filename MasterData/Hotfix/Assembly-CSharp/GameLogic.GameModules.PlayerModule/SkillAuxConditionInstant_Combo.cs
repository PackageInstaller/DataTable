using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_Combo : SkillAuxConditionInstant
{
	private string _op = "";

	private int _value;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 3)
		{
			_op = in_listConditionParam.get_Item(1);
			_value = in_listConditionParam.get_Item(2).ToInt();
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount == 3 && in_extraParamLong != null && in_extraParamLong.Length > 1)
		{
			if (!Misc.IntCompare(_op, (int)in_extraParamLong[0], _value))
			{
				return Misc.IntCompare(_op, (int)in_extraParamLong[1], _value);
			}
			return false;
		}
		return false;
	}
}
