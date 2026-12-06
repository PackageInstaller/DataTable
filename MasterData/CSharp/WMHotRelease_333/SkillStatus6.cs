public class SkillStatus6 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(13, OnUnitBeforeShowWalkablePos, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 13);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 13);
	}

	private void OnUnitBeforeShowWalkablePos(int id, IParam param)
	{
		BeforeUpdateWalkablePosParam beforeUpdateWalkablePosParam = param as BeforeUpdateWalkablePosParam;
		if (beforeUpdateWalkablePosParam.DynamicId == Target.model.dynamicId)
		{
			beforeUpdateWalkablePosParam.DisableMove = true;
		}
	}
}
