using System.Collections.Generic;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_MyElementType : SkillAuxConditionStatus
{
	private string _elementType = "";

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 2)
		{
			_elementType = in_listConditionParam.get_Item(1);
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount == 2 && in_selfNotNull.BindChar != null && in_selfNotNull.BindChar.Data != null)
		{
			return _elementType == in_selfNotNull.BindChar.Data.element_type;
		}
		return false;
	}
}
