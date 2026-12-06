using UnityEngine;

public class SkillStatus513 : BaseSkillStatus
{
	private int _subDefenseValue = 75;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		int num = int.Parse(_statusInfo.ParamArr[0]);
		_subDefenseValue = Mathf.FloorToInt((float)(Target.model.GetOrigin(AttributeType.Defense) * num) * 0.01f);
		InitEventListenerInfo(52, OnProcessInterruptCheck, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Defense, -_subDefenseValue);
		AddEventListener(performData, 52);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Defense, -_subDefenseValue);
		RemoveEventListener(performData, 52);
	}

	private void OnProcessInterruptCheck(int id, IParam param)
	{
		ProcessInterruptCheckParam processInterruptCheckParam = param as ProcessInterruptCheckParam;
		if ((processInterruptCheckParam.Type == PerformProcessType.AttackBack || processInterruptCheckParam.Type == PerformProcessType.SkillBack) && processInterruptCheckParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			processInterruptCheckParam.IsInterrupt = true;
		}
	}
}
