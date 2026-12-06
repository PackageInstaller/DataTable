public class SkillStatus196 : SkillStatus113
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(43, OnBeforeDamage, this);
		InitEventListenerInfo(107, OnCheckReplaceTimeline, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 43);
		AddEventListener(performData, 107);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
		RemoveEventListener(performData, 107);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type))
		{
			beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId).DamageAppendBuff.Add(_statusInfo.AppendStatus.get_Item(0));
		}
	}

	private void OnCheckReplaceTimeline(int id, IParam param)
	{
		CheckReplaceTimelineParam checkReplaceTimelineParam = param as CheckReplaceTimelineParam;
		if (checkReplaceTimelineParam.Attacker.model.dynamicId == Target.model.dynamicId && checkReplaceTimelineParam.DamageType == DamageType.AttackDamage)
		{
			checkReplaceTimelineParam.NewTimelineName = "Attack_2b";
		}
	}
}
