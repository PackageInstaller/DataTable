public class SkillStatus389 : BaseSkillStatus
{
	private int _targetStatusId = 85;

	private int _damageChangePercentPerLayer;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_damageChangePercentPerLayer = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(67, OnStatusAdd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 67);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 67);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _targetStatusId && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			SkillStatus85 skillStatus = Target.BuffContainer.GetStatus(_targetStatusId) as SkillStatus85;
			skillStatus.RawChangeTransferPercent(onStatusAddParam.PerformData, _damageChangePercentPerLayer * _layer);
		}
	}
}
