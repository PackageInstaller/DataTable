public class SkillStatus270 : BaseSkillStatus, ICounter
{
	private int _addLayer;

	private int _statusId;

	private int _exDuration;

	private SkillCounter _curLeftCounter;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_addLayer = int.Parse(_statusInfo.ParamArr[0]);
		_statusId = int.Parse(_statusInfo.ParamArr[1]);
		_exDuration = int.Parse(_statusInfo.ParamArr[2]);
		InitEventListenerInfo(116, OnGridEffectTrigger, this);
		_curLeftCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_curLeftCounter.SetTimes(1);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 116);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 116);
	}

	public void OnGridEffectTrigger(int id, IParam param)
	{
		GridEffectTriggerParam gridEffectTriggerParam = param as GridEffectTriggerParam;
		BaseUnitCtrl unit = gridEffectTriggerParam.unit;
		if (!GridTarget.IsOccupyByUnit(unit))
		{
			return;
		}
		StatusData statusData = StatusData.CreateDefault();
		statusData.Id = _statusId;
		statusData.Duration = _exDuration;
		statusData.Layer = _addLayer;
		RawAddBuffCommand.CreateAndExcute(gridEffectTriggerParam.PerformData, null, unit, statusData);
		if (_curLeftCounter.GetCounterTimes() - 1 <= 0)
		{
			RawRemoveBuffCommand.CreateAndExcute(gridEffectTriggerParam.PerformData, null, GridTarget, StatusId);
			if (GridTarget.block != null)
			{
				RawUnitDeadCommand.CreateAndExcute(gridEffectTriggerParam.PerformData, GridTarget.block, -1, DamageType.None, forceDead: true);
			}
		}
		else
		{
			_curLeftCounter.RawChangeCount(gridEffectTriggerParam.PerformData, isSet: false, -1);
		}
	}

	public void ChangeCount(int num)
	{
		if (num <= 0)
		{
			num = int.MaxValue;
		}
		_curLeftCounter.SetTimes(num);
	}

	public void RevertCount(int num)
	{
	}

	public int CurrentCount()
	{
		return _curLeftCounter.GetCounterTimes();
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
