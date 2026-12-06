using UnityEngine;

public class Skill40057Buff : PassiveSkillCtrl
{
	private int _percent;

	private int _statusID;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
		_statusID = int.Parse(_skill.skBase.SkillParameter[1]);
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
		if (performCheckParam.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && performCheckParam.Type == PerformProcessType.Move)
		{
			MoveCheckParam moveCheckParam = performCheckParam.CheckParm as MoveCheckParam;
			int num = _unit.model.OriginPos.ManhattanDistanceTo(moveCheckParam.MoveTarget);
			int num2 = _percent;
			if (_unit.BuffContainer.CheckHadBuff(_statusID))
			{
				num2 = _percent * 2;
			}
			int value = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * (num2 * num)) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, value, onlyArmor: true);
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
