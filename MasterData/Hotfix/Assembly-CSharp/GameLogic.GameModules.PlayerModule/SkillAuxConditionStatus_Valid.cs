using System.Collections.Generic;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_Valid : SkillAuxConditionStatus
{
	private bool _valid;

	private bool _isSuffer;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 2)
		{
			_valid = in_listConditionParam.get_Item(1).ToBool();
			return true;
		}
		if (_paramCount == 3)
		{
			_valid = in_listConditionParam.get_Item(1).ToBool();
			_isSuffer = in_listConditionParam.get_Item(2).ToBool();
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount == 2)
		{
			return in_selfNotNull.Valid == _valid;
		}
		if (_paramCount == 3)
		{
			if (_isSuffer)
			{
				return in_suffer?.Valid == _valid;
			}
			return in_selfNotNull.Valid == _valid;
		}
		return false;
	}
}
