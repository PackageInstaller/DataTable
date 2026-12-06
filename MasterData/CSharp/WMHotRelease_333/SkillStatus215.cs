public class SkillStatus215 : SkillStatus113
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(13, OnUnitBeforeShowWalkablePos, this);
		InitEventListenerInfo(81, OnBeforeAddStatus, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 13);
		AddEventListener(performData, 81);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 13);
		RemoveEventListener(performData, 81);
	}

	private void OnUnitBeforeShowWalkablePos(int id, IParam param)
	{
		BeforeUpdateWalkablePosParam beforeUpdateWalkablePosParam = param as BeforeUpdateWalkablePosParam;
		if (beforeUpdateWalkablePosParam.DynamicId == Target.model.dynamicId)
		{
			beforeUpdateWalkablePosParam.DisableMove = true;
		}
	}

	private void OnBeforeAddStatus(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.Target.model.dynamicId == Target.model.dynamicId && onStatusAddParam.StatusId == 2)
		{
			onStatusAddParam.IsImmune = true;
		}
	}
}
