public class SkillStatus408 : BaseSkillStatus
{
	private int _targetStatusId = 2;

	private int _probability;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetStatusId = int.Parse(_statusInfo.ParamArr[0]);
		_probability = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(68, OnStatusEnd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 68);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 68);
	}

	public void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == Target.model.dynamicId && onStatusEndParam.StatusId == _targetStatusId)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(onStatusEndParam.PerformData);
			if (probabilityTriggerData.GetIsTriggerByProbability(_probability))
			{
				RawAddBuffCommand.CreateAndExcute(onStatusEndParam.PerformData, Target, Target, _statusInfo.AppendStatus.get_Item(0));
			}
		}
	}
}
