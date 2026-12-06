using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_InFightZone : SkillAuxConditionInstant
{
	private bool _inFight;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 2)
		{
			_inFight = in_listConditionParam.get_Item(1).ToInt() == 1;
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount == 2 && Singleton<DCombatManager>.Get().InFight == _inFight)
		{
			return true;
		}
		return false;
	}
}
