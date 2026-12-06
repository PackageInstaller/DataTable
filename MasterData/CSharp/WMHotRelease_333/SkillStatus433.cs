public class SkillStatus433 : BaseSkillStatus
{
	private int _targetStatusId = 353;

	private int _targetSkillId = 10019;

	private SkillFlag _skillFlag;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetStatusId = int.Parse(_statusInfo.ParamArr[0]);
		_targetSkillId = int.Parse(_statusInfo.ParamArr[1]);
		_skillFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		InitEventListenerInfo(67, OnStatusAdd, this);
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 67);
		AddEventListener(performData, 50);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 67);
		RemoveEventListener(performData, 50);
	}

	public void OnStatusAdd(int id, IParam param)
	{
		if (!_skillFlag.GetFlag())
		{
			OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
			if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == Target.model.dynamicId && onStatusAddParam.StatusId == _targetStatusId && Target.skillCtrl.GetSkillIsReady(_targetSkillId))
			{
				_skillFlag.RawSetFlag(onStatusAddParam.PerformData, value: true);
			}
		}
	}

	public void OnAfterPerformCheck(int id, IParam param)
	{
		if (!_skillFlag.GetFlag())
		{
			return;
		}
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type == PerformProcessType.Skill && performCheckParam.ProcessAttacker.model.dynamicId == Target.model.dynamicId)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.ID == _targetSkillId)
			{
				Target.skillCtrl.SetSkillReady(_targetSkillId);
				_skillFlag.RawSetFlag(performCheckParam.PerformData, value: false);
			}
		}
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
