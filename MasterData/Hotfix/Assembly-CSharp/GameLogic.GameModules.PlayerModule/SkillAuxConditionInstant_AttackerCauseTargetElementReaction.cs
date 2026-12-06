using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_AttackerCauseTargetElementReaction : SkillAuxConditionInstant
{
	private string _alias = "";

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 2)
		{
			_alias = in_listConditionParam.get_Item(1);
			return true;
		}
		return true;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount == 2)
		{
			string alias = _alias;
			if (in_extraParamString.IsNullOrEmpty())
			{
				return false;
			}
			return Singleton<DataHub>.Get().GetData<GameData_Buff>(in_extraParamString.ToInt())?.buffAlias.LineSpliteContain_and(alias) ?? false;
		}
		return true;
	}
}
