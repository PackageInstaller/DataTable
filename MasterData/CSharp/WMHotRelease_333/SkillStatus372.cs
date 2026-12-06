public class SkillStatus372 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(59, OnAfterDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 59);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 59);
	}

	public void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.target.model.dynamicId == Target.model.dynamicId && onAfterDamageEventParam.damageType != DamageType.BeatBackDamage && onAfterDamageEventParam.damageType != DamageType.AddDamage && onAfterDamageEventParam.damageType != DamageType.DotDamage)
		{
			RawAddBuffCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, Target, Target, statusInfo.AppendStatus.get_Item(0));
		}
	}
}
