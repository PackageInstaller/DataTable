public class SkillStatus219 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(57, OnBeforeSearchTarget, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 57);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 57);
	}

	private void OnBeforeSearchTarget(int id, IParam param)
	{
		BeforeSearchPararm beforeSearchPararm = param as BeforeSearchPararm;
		if (beforeSearchPararm.Attacker.IsEnemyForce(Target.model) && !beforeSearchPararm.PriorityUnit.ContainsKey(Target.model.dynamicId))
		{
			beforeSearchPararm.PriorityUnit.Add(Target.model.dynamicId, Target);
		}
	}
}
