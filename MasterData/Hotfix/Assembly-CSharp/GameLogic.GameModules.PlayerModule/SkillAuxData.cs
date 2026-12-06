using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxData
{
	private GameData_SkillAux _dataSkillAux;

	private SkillAuxConditionInstant _conditionInstant;

	private List<SkillAuxConditionStatus> _conditionStatus = new List<SkillAuxConditionStatus>();

	public static SkillAuxData Create(GameData_SkillAux in_dataAux)
	{
		if (in_dataAux == null)
		{
			return null;
		}
		return new SkillAuxData(in_dataAux);
	}

	public bool CheckFulFill(byte in_cond, DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (_conditionInstant != null && _conditionInstant.CondType == in_cond && _conditionInstant.Check(in_selfNotNull, in_invoker, in_suffer, in_extraParamLong, in_extraParamVector3, in_extraParamString))
		{
			for (int i = 0; i < _conditionStatus.Count; i++)
			{
				SkillAuxConditionStatus skillAuxConditionStatus = _conditionStatus.get_Item(i);
				if (DCombatDefine.ValidAuxStatusParams.ContainsKey(skillAuxConditionStatus.CondType) && !DCombatDefine.ValidAuxStatusParams.get_Item(skillAuxConditionStatus.CondType).Contains(in_cond))
				{
					return false;
				}
				if (!skillAuxConditionStatus.Check(in_selfNotNull, in_invoker, in_suffer, in_extraParamLong, in_extraParamVector3, in_extraParamString))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private SkillAuxData(GameData_SkillAux in_dataAux)
	{
		_dataSkillAux = in_dataAux;
		if (!_dataSkillAux.triggerConditionInstant.IsNullOrEmpty())
		{
			SkillAuxConditionInstant skillAuxConditionInstant = SkillAuxConditionInstant.Create(_dataSkillAux.triggerConditionInstant);
			if (skillAuxConditionInstant != null)
			{
				_conditionInstant = skillAuxConditionInstant;
			}
			else
			{
				Debug.LogError("triggerConditionInstant error condition: ", _dataSkillAux.ID, _dataSkillAux.triggerConditionInstant);
			}
		}
		if (_dataSkillAux.triggerConditionStatus.IsNullOrEmpty())
		{
			return;
		}
		List<List<string>> list = _dataSkillAux.triggerConditionStatus.ParseCommonMultiStrFromStr_cache();
		for (int i = 0; i < list.Count; i++)
		{
			SkillAuxConditionStatus skillAuxConditionStatus = SkillAuxConditionStatus.Create(list.get_Item(i));
			if (skillAuxConditionStatus != null)
			{
				_conditionStatus.Add(skillAuxConditionStatus);
				continue;
			}
			Debug.LogError("triggerConditionStatus error condition: ", _dataSkillAux.ID, _dataSkillAux.triggerConditionStatus);
		}
	}
}
