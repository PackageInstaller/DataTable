public class SkillStatus339 : BaseSkillStatus
{
	private int _forcePercent;

	private int _buffId = 340;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_forcePercent = int.Parse(_statusInfo.ParamArr[0]);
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
		if (onAfterDamageEventParam.target.model.dynamicId == Target.model.dynamicId && onAfterDamageEventParam.attacker.BuffContainer.CheckHadBuff(_buffId))
		{
			DamageCheck.DamageDataWithoutTimeline(onAfterDamageEventParam.PerformData, Target, onAfterDamageEventParam.attacker, DamageType.BeatBackDamage, _forcePercent, string.Empty);
		}
	}
}
