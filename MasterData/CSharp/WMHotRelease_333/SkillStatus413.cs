public class SkillStatus413 : BaseSkillStatus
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
		if (onAfterDamageEventParam.attacker.model.dynamicId == Target.model.dynamicId && onAfterDamageEventParam.damageType == DamageType.AttackDamage)
		{
			RawAddBuffCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, Target, onAfterDamageEventParam.target, statusInfo.AppendStatus.get_Item(0));
		}
	}
}
