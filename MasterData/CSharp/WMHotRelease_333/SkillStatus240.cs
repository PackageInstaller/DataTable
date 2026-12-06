public class SkillStatus240 : BaseSkillStatus
{
	private int _endRound = 1;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		_endRound = RoundManager.inst.CurRound + statusData.Duration;
		StatusData statusData2 = new StatusData(statusData);
		statusData2.Duration = 0;
		base.InitStatus(attacker, target, gridTarget, statusData2, statusInfo);
		InitEventListenerInfo(88, OnBeforeChangeRound, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 88);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 88);
	}

	private void OnBeforeChangeRound(int id, IParam param)
	{
		BeforeChangeRoundParam beforeChangeRoundParam = param as BeforeChangeRoundParam;
		if (_endRound == RoundManager.inst.CurRound)
		{
			RawUnitDeadCommand.CreateAndExcute(beforeChangeRoundParam.PerformData, Target, Target.model.dynamicId, DamageType.None, forceDead: true);
		}
	}
}
