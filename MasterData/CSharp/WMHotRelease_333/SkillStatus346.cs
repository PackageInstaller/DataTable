public class SkillStatus346 : BaseSkillStatus
{
	private int _statusId = 190;

	private int _addRange = 1;

	private int _skillId = 10071;

	private SkillFlag _hadAddRangeFlag;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(67, OnStatusAdd, this);
		InitEventListenerInfo(68, OnStatusEnd, this);
		_hadAddRangeFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 67);
		AddEventListener(performData, 68);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 67);
		RemoveEventListener(performData, 68);
	}

	public void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == Target.model.dynamicId && onStatusAddParam.StatusId == _statusId && !_hadAddRangeFlag.GetFlag())
		{
			ChangeShotRangeData.RawChangeShootRange(onStatusAddParam.PerformData, Target, _addRange, _skillId);
			_hadAddRangeFlag.RawSetFlag(onStatusAddParam.PerformData, value: true);
		}
	}

	public void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == Target.model.dynamicId && onStatusEndParam.StatusId == _statusId)
		{
			ChangeShotRangeData.RawChangeShootRange(onStatusEndParam.PerformData, Target, -_addRange, _skillId);
			_hadAddRangeFlag.RawSetFlag(onStatusEndParam.PerformData, value: false);
		}
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
