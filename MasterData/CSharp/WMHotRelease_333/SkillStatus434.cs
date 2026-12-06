public class SkillStatus434 : BaseSkillStatus
{
	private int _targetStatusId = 111;

	private SkillFlag _skillFlag;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetStatusId = int.Parse(_statusInfo.ParamArr[0]);
		_skillFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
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
		if (!_skillFlag.GetFlag())
		{
			OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
			if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == Target.model.dynamicId && onStatusEndParam.StatusId == _targetStatusId)
			{
				RawAddBuffCommand.CreateAndExcute(onStatusEndParam.PerformData, Target, Target, _statusInfo.AppendStatus.get_Item(0));
				_skillFlag.RawSetFlag(onStatusEndParam.PerformData, value: true);
			}
		}
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
