public class SkillStatus485 : BaseSkillStatus
{
	private int _moveValue;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_moveValue = int.Parse(_statusInfo.ParamArr[0]);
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

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId != Target.model.dynamicId || (performCheckParam.Type != PerformProcessType.Attack && performCheckParam.Type != PerformProcessType.Skill))
		{
			return;
		}
		if (performCheckParam.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillTargets.Count == 0 || skillCheckParam.SkillInfo.skBase.SkillType != SkillType.Attack)
			{
				return;
			}
		}
		ExtraMoveEventParam extraMoveEventParam = new ExtraMoveEventParam();
		extraMoveEventParam.StatusId = StatusId;
		extraMoveEventParam.Attacker = Target;
		extraMoveEventParam.MoveValue = _moveValue;
		performCheckParam.PerformData.AddExtraAction(BattleStateType.ExtraMovePerformState, extraMoveEventParam);
	}
}
