public class SkillStatus409 : BaseSkillStatus
{
	private int _targetStatusId = 83;

	private int _count;

	private SkillCounter _counter;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetStatusId = int.Parse(_statusInfo.ParamArr[0]);
		_count = int.Parse(_statusInfo.ParamArr[1]);
		_counter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		InitEventListenerInfo(68, OnStatusEnd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		_counter.RawChangeCount(performData, isSet: true, _count);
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
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == Target.model.dynamicId && onStatusEndParam.StatusId == _targetStatusId && _counter.GetCounterTimes() > 0)
		{
			RawAddBuffCommand.CreateAndExcute(onStatusEndParam.PerformData, Target, MapGridLayout.inst.GetByPos(Target.model.pos), _statusInfo.AppendStatus.get_Item(0));
			_counter.RawChangeCount(onStatusEndParam.PerformData, isSet: false, -1);
		}
	}

	private void RemoveBuff(PerformData performData)
	{
		RawRemoveBuffCommand.CreateAndExcute(performData, Target, null, StatusId);
	}
}
