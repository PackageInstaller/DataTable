public class SkillStatus183 : BaseSkillStatus
{
	private int _range;

	private int _repairAddPercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_range = int.Parse(_statusInfo.ParamArr[0]);
		_repairAddPercent = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(51, OnBeforeRepair, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 51);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 51);
	}

	private void OnBeforeRepair(int id, IParam param)
	{
		RepairValueCheckParam repairValueCheckParam = param as RepairValueCheckParam;
		if (Target.model.unitForce == repairValueCheckParam.Target.model.unitForce && repairValueCheckParam.Target.model.ArmyTypes.Contains(ArmyType.Land))
		{
			int num = Target.model.pos.ManhattanDistanceTo(repairValueCheckParam.Target.model.pos);
			if (num <= _range)
			{
				PreviewUnit previewUnit = ((!(repairValueCheckParam.Attacker != null)) ? repairValueCheckParam.PerformData.PreviewUnits.get_Item(-1) : repairValueCheckParam.PerformData.PreviewUnits.get_Item(repairValueCheckParam.Attacker.model.dynamicId));
				previewUnit.RepairChangePercent += _repairAddPercent;
			}
		}
	}
}
