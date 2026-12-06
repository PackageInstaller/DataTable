using System.Collections.Generic;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_SufferUsingSkillAction : SkillAuxConditionStatus
{
	private int _skillActionId;

	private string _alias = "";

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 2)
		{
			_skillActionId = in_listConditionParam.get_Item(1).ToInt();
			return true;
		}
		if (_paramCount == 3)
		{
			_alias = in_listConditionParam.get_Item(2);
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (in_suffer != null && in_suffer.CurState != null && in_suffer.CurState.Type == DCombatDefine.State.Attack && in_suffer.CurState is DCombaterStateAttack dCombaterStateAttack)
		{
			if (_paramCount == 2 && dCombaterStateAttack.SkillActionId == _skillActionId)
			{
				return true;
			}
			if (_paramCount == 3)
			{
				SkillAction activeSkillAction = in_suffer.Core.attackParams.activeSkillAction;
				if (activeSkillAction != null && activeSkillAction.Owner != null && activeSkillAction.Owner.Data != null)
				{
					return activeSkillAction.Owner.Data.alias.LineSpliteContain_and(_alias);
				}
			}
		}
		return false;
	}
}
