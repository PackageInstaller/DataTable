public class SkillStatus36 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(46, OnFirstStrikeCheck, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 46);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 46);
	}

	private void OnFirstStrikeCheck(int id, IParam param)
	{
		FirstStrikeCheckParam firstStrikeCheckParam = param as FirstStrikeCheckParam;
		if (firstStrikeCheckParam.Target.model.dynamicId == Target.model.dynamicId && WeaponSelectAndAttackHelper.CheckTargetIsValid(Target, firstStrikeCheckParam.Attacker, firstStrikeCheckParam.Attacker.model.pos, attackBack: true))
		{
			firstStrikeCheckParam.PerformData.IsFirstStrike = true;
		}
	}
}
