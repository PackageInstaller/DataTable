using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_MyStaminaValue : SkillAuxConditionStatus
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
		if (_paramCount == 3)
		{
			int in_v = Mathf.FloorToInt(in_selfNotNull.Stamina / in_selfNotNull.StaminaMax * 10000f);
			return Misc.IntCompare(_op, in_v, _value);
		}
		return false;
	}
}
