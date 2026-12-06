using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_InvokerShieldValue : SkillAuxConditionStatus
{
	private string _op = "";

	private float _ratio;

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
		if (_paramCount == 3 && in_invoker != null)
		{
			int in_v = (int)(_ratio * (float)in_invoker.MaxShieldPoint);
			return Misc.IntCompare(_op, in_invoker.ShieldPoint, in_v);
		}
		return false;
	}
}
