using System.Collections.Generic;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_BeHeal : SkillAuxConditionInstant
{
	public override bool Init(List<string> in_listConditionParam)
	{
		return true;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (in_extraParamLong != null && in_extraParamLong.Length != 0)
		{
			in_selfNotNull.SetAuxParam(42, in_extraParamLong[0].ToString());
		}
		return true;
	}
}
