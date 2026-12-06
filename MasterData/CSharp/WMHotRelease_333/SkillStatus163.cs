public class SkillStatus163 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(81, OnBeforeAddStatus, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 81);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 81);
	}

	private void OnBeforeAddStatus(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			int statusId = onStatusAddParam.StatusId;
			SkillStatusInfo skillStatusInfo = SkillStatusInfoCache.inst.Get(statusId);
			if (!skillStatusInfo.IsPositive)
			{
				onStatusAddParam.IsImmune = true;
				RawRemoveBuffCommand.CreateAndExcute(onStatusAddParam.PerformData, Target, null, StatusId);
			}
		}
	}
}
