using System.Collections.Generic;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_InvokerCharacterHasAlias : SkillAuxConditionStatus
{
	private string _alias = "";

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 2)
		{
			_alias = in_listConditionParam.get_Item(1);
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount == 2 && in_invoker != null && in_invoker.BindChar != null && in_invoker.BindChar.Data != null)
		{
			return in_invoker.BindChar.Data.alias.LineSpliteContain_and(_alias);
		}
		return false;
	}
}
