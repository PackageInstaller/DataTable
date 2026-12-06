using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_AttackerCauseTargetRecover : SkillAuxConditionInstant
{
	private int _paramInt;

	private string _paramString = "";

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 1)
		{
			return true;
		}
		if (_paramCount == 2)
		{
			_paramInt = in_listConditionParam.get_Item(1).ToInt();
			return true;
		}
		if (_paramCount == 3)
		{
			_paramString = in_listConditionParam.get_Item(2);
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount == 1)
		{
			return true;
		}
		if (_paramCount == 2 && in_extraParamLong != null && in_extraParamLong.Length != 0)
		{
			return in_extraParamLong[0] == _paramInt;
		}
		if (_paramCount == 3 && !in_extraParamString.IsNullOrEmpty())
		{
			return in_extraParamString.LineSpliteContain_and(_paramString);
		}
		return false;
	}
}
