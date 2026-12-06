using System.Collections.Generic;

public class Skill40116Buff : PassiveSkillCtrl
{
	private int _statusID;

	private SkillEventListener _skillEventListener;

	private int _qiangjiSkillId = 20109;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusID = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 50);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && performCheckParam.Type == PerformProcessType.Skill && performCheckParam.CheckParm is SkillCheckParam skillCheckParam && skillCheckParam.SkillInfo.skBase.ID == _qiangjiSkillId)
		{
			List<BaseSkillStatus> canDisperseStatus = _unit.BuffContainer.GetCanDisperseStatus(isPositive: false);
			for (int i = 0; i < canDisperseStatus.Count; i++)
			{
				RawRemoveBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, null, canDisperseStatus.get_Item(i).StatusId);
			}
			RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 50);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
