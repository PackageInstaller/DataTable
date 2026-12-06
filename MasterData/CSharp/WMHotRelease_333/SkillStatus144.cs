public class SkillStatus144 : BaseSkillStatus
{
	private int _attackRangeChangePerLayer;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_attackRangeChangePerLayer = int.Parse(_statusInfo.ParamArr[0]);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		int changeValue = _attackRangeChangePerLayer * _layer;
		ChangeShotRangeData.RawChangeShootRange(performData, Target, changeValue, -1);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		int changeValue = _attackRangeChangePerLayer * _layer * -1;
		ChangeShotRangeData.RawChangeShootRange(performData, Target, changeValue, -1);
	}

	protected override void UpdateLayer(int oldLayer, int newLayer)
	{
		int num = newLayer - oldLayer;
		Target.model.AttackRangeChange(_attackRangeChangePerLayer * num);
	}
}
