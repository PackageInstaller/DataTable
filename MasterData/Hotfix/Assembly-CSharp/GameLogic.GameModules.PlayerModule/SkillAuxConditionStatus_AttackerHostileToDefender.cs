using System.Collections.Generic;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_AttackerHostileToDefender : SkillAuxConditionStatus
{
	public override bool Init(List<string> in_listConditionParam)
	{
		return true;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (in_invoker != null && in_invoker.BindChar != null && in_suffer != null && in_suffer.BindChar != null)
		{
			return GLMisc.IsTwoCharacterHostile(in_invoker.BindChar, in_suffer.BindChar, in_neutralAsHostile: false);
		}
		return false;
	}
}
