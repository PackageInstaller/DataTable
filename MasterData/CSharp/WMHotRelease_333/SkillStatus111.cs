public class SkillStatus111 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(39, OnBeforeDead, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 39);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 39);
	}

	private void OnBeforeDead(int id, IParam param)
	{
		BeforeUnitDeadEvtParam beforeUnitDeadEvtParam = param as BeforeUnitDeadEvtParam;
		if (beforeUnitDeadEvtParam.dynamicId == Target.model.dynamicId)
		{
			RawSetAttributeCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, Target.model.dynamicId, Target, AttributeType.Hp, 1);
			RefreshHpBarData.RawRefreshHpBar(beforeUnitDeadEvtParam.PerformData, Target);
		}
	}
}
