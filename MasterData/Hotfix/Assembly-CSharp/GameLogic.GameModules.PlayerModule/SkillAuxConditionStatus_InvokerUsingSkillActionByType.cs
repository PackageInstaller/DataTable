using System.Collections.Generic;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionStatus_InvokerUsingSkillActionByType : SkillAuxConditionStatus
{
	private bool _tf;

	private int _stype;

	public override bool Init(List<string> in_listConditionParam)
	{
		if (_paramCount == 3)
		{
			_tf = in_listConditionParam.get_Item(1).ToBool();
			_stype = in_listConditionParam.get_Item(2).ToInt();
			return true;
		}
		return false;
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_paramCount == 3 && in_invoker != null && in_invoker.CurState != null && in_invoker.CurState.Type == DCombatDefine.State.Attack)
		{
			SkillAction activeSkillAction = in_selfNotNull.Core.attackParams.activeSkillAction;
			if (activeSkillAction != null && activeSkillAction.Owner != null && activeSkillAction.Owner.Data != null)
			{
				int type = activeSkillAction.Owner.Data.type;
				if ((_tf && type == _stype) || (!_tf && type != _stype))
				{
					return true;
				}
			}
		}
		return false;
	}
}
