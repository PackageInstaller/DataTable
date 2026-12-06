public class SkillStatus420 : BaseSkillStatus
{
	private int _targetSillId = 20113;

	private int _changeCommandSkillRange = 1;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetSillId = int.Parse(_statusInfo.ParamArr[0]);
		_changeCommandSkillRange = int.Parse(_statusInfo.ParamArr[1]);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		ActiveSkillCtrl activeSkill = Target.skillCtrl.GetActiveSkill(_targetSillId);
		if (activeSkill != null)
		{
			ChangeShotRangeData.RawChangeShootRange(performData, Target, _changeCommandSkillRange, _targetSillId);
		}
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		ActiveSkillCtrl activeSkill = Target.skillCtrl.GetActiveSkill(_targetSillId);
		if (activeSkill != null)
		{
			ChangeShotRangeData.RawChangeShootRange(performData, Target, -_changeCommandSkillRange, _targetSillId);
		}
	}
}
