public class SkillStatus61 : BaseSkillStatus
{
	private float _percent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_percent = float.Parse(_statusInfo.ParamArr[0]);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		SetUnitAttribute.ChangeAllAttribute(performData, Target, _percent * (float)_layer, CasterId);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		SetUnitAttribute.RevertAllAttributeChange(performData, Target, _percent * (float)_layer, CasterId);
	}

	protected override void UpdateLayer(int oldLayer, int newLayer)
	{
		base.UpdateLayer(oldLayer, newLayer);
		if (oldLayer != newLayer)
		{
			SetUnitAttribute.RevertAllAttributeChange(Target, _percent * (float)oldLayer, CasterId);
			SetUnitAttribute.ChangeAllAttribute(Target, _percent * (float)newLayer, CasterId);
		}
	}
}
