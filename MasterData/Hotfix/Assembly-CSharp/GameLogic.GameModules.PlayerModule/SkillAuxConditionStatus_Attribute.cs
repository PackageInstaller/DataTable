using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_Attribute : SkillAuxConditionStatus
{
	private CharacterAttribKey _key;

	private string _op = "";

	private int _value;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 4)
		{
			_key = (CharacterAttribKey)in_listConditionParam.get_Item(1).ToInt();
			_op = in_listConditionParam.get_Item(2);
			_value = in_listConditionParam.get_Item(3).ToInt();
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (in_invoker != null && _paramCount == 4)
		{
			int attributeValue = in_invoker.GetAttributeValue(_key);
			return Misc.IntCompare(_op, attributeValue, _value);
		}
		return false;
	}
}
