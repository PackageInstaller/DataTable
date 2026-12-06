public class SkillStatus403 : BaseSkillStatus
{
	private int _targetStatusId = 165;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetStatusId = int.Parse(_statusInfo.ParamArr[0]);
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
		if (onStatusAddParam.StatusId == _targetStatusId && !(onStatusAddParam.Target == null) && onStatusAddParam.Attacker.model.dynamicId == Target.model.dynamicId)
		{
			RawAddBuffCommand.CreateAndExcute(onStatusAddParam.PerformData, Target, onStatusAddParam.Target, _statusInfo.AppendStatus.get_Item(0));
		}
	}
}
