public class SkillStatus395 : BaseSkillStatus
{
	private int _targetStatusId = 98;

	private int _changePercentPerLayer;

	private SkillFlag _skillFlag;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_changePercentPerLayer = int.Parse(_statusInfo.ParamArr[0]);
		_skillFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		InitEventListenerInfo(130, OnStatusAddGrid, this);
		InitEventListenerInfo(51, OnBeforeRepair, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 130);
		AddEventListener(performData, 51);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 130);
		RemoveEventListener(performData, 51);
	}

	private void OnStatusAddGrid(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _targetStatusId && onStatusAddParam.GridTarget != null)
		{
			BaseSkillStatus status = onStatusAddParam.GridTarget.BuffContainer.GetStatus(_targetStatusId);
			if (status.CasterId == Target.model.dynamicId)
			{
				_skillFlag.RawSetFlag(onStatusAddParam.PerformData, value: true);
			}
		}
	}

	private void OnBeforeRepair(int id, IParam param)
	{
		if (_skillFlag.GetFlag())
		{
			RepairValueCheckParam repairValueCheckParam = param as RepairValueCheckParam;
			if (!(repairValueCheckParam.Attacker == null) && repairValueCheckParam.Attacker.model.dynamicId == Target.model.dynamicId)
			{
				PreviewUnit previewUnit = repairValueCheckParam.PerformData.PreviewUnits.get_Item(repairValueCheckParam.Attacker.model.dynamicId);
				previewUnit.RepairChangePercent += _changePercentPerLayer * _layer;
				_skillFlag.RawSetFlag(repairValueCheckParam.PerformData, value: false);
			}
		}
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
