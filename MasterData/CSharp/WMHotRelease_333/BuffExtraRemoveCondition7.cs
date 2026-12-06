using UnityEngine;

public class BuffExtraRemoveCondition7 : BuffExtraRemoveCondition
{
	public override void Init(int buffCasterId, int statusId, int targetDynamicId, MapGridItemCtrl gridTarget, string param)
	{
		base.Init(buffCasterId, statusId, targetDynamicId, gridTarget, param);
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
	}

	public override void Active(PerformData data)
	{
		AddEventListener(data, 50);
	}

	public override void InActive(PerformData data)
	{
		RemoveEventListener(data, 50);
	}

	public override void Clear()
	{
		base.Clear();
	}

	private void OnAfterPerformCheck(int eventId, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.Attacker.model.dynamicId == _targetDynamicId)
			{
				Debug.Log("使用技能解除状态");
				RemoveBuff(performCheckParam.PerformData);
			}
		}
	}
}
