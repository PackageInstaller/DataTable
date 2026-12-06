using System.Collections.Generic;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_InvokerHaveBuff : SkillAuxConditionStatus
{
	private string _alias = "";

	private bool _have;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 3)
		{
			_alias = in_listConditionParam.get_Item(1);
			_have = in_listConditionParam.get_Item(2).ToBool();
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (in_invoker != null && _paramCount == 3)
		{
			return in_invoker.HasBuffOfAlias(_alias) == _have;
		}
		return false;
	}
}
