public class SkillStatus145 : BaseSkillStatus
{
	private int _repairChangePercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_repairChangePercent = int.Parse(_statusInfo.ParamArr[0]);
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
		if (repairValueCheckParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit = ((!(repairValueCheckParam.Attacker != null)) ? repairValueCheckParam.PerformData.PreviewUnits.get_Item(-1) : repairValueCheckParam.PerformData.PreviewUnits.get_Item(repairValueCheckParam.Attacker.model.dynamicId));
			previewUnit.RepairChangePercent += _repairChangePercent;
		}
	}
}
