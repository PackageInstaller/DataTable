using System.Collections.Generic;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_AttackHitTargetLetShieldEmptyUseSkillAction : SkillAuxConditionInstant
{
	private int _paramInt;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 2)
		{
			_paramInt = in_listConditionParam.get_Item(1).ToInt();
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount == 2 && in_extraParamLong != null && in_extraParamLong.Length > 1)
		{
			return _paramInt == in_extraParamLong[1];
		}
		return false;
	}
}
