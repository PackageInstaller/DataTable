using System.Collections.Generic;

public class SkillStatus423 : BaseSkillStatus
{
	private int _targetSkillId = 20096;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetSkillId = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 50);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 50);
	}

	public void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type != PerformProcessType.Skill || performCheckParam.ProcessAttacker.model.dynamicId != Target.model.dynamicId)
		{
			return;
		}
		SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
		if (skillCheckParam.SkillInfo.ID != _targetSkillId)
		{
			return;
		}
		List<BaseUnitCtrl> allAliveUnitInCorps = UnitManager.Inst.GetAllAliveUnitInCorps(Target.model.unitForcesData);
		foreach (BaseUnitCtrl item in allAliveUnitInCorps)
		{
			RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, Target, item, _statusInfo.AppendStatus.get_Item(0));
		}
	}
}
