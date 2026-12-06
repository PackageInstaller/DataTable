public class SkillStatus487 : BaseSkillStatus
{
	private int _targetSkillId = 20101;

	private int _targetSkillId2 = 20100;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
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
		if (performCheckParam.ProcessAttacker.model.dynamicId != Target.model.dynamicId || performCheckParam.Type != PerformProcessType.Skill)
		{
			return;
		}
		SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
		if (_targetSkillId == skillCheckParam.SkillInfo.ID || skillCheckParam.SkillInfo.ID == _targetSkillId2)
		{
			EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
			enterExtraActionParam.Attacker = Target;
			enterExtraActionParam.TeleportState = AIState.SPG_ExtraActionTeleportState;
			if (performCheckParam.PerformData.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam))
			{
				RawReduceBuffLayerCommand.CreateAndExcute(performCheckParam.PerformData, Target, StatusId, 1);
			}
		}
	}
}
