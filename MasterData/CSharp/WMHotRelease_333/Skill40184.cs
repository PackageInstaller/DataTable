using UnityEngine;

public class Skill40184 : PassiveSkillCtrl
{
	private int _triggerCount = 2;

	private SkillCounter _skillCounter;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_triggerCount = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(39, OnBeforeDead, this);
		_skillCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_skillCounter.SetTimes(_triggerCount);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 39);
	}

	private void OnBeforeDead(int id, IParam param)
	{
		if (_skillCounter.GetCounterTimes() != 0)
		{
			BeforeUnitDeadEvtParam beforeUnitDeadEvtParam = param as BeforeUnitDeadEvtParam;
			if (beforeUnitDeadEvtParam.dynamicId == _unit.model.dynamicId)
			{
				int value = Mathf.RoundToInt((float)((int)_unit.model.MaxHp * 50) * 0.01f);
				RawPassiveRepairCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, _unit, _unit, value, onlyArmor: false);
				RawAddBuffCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
				_skillCounter.RawChangeCount(beforeUnitDeadEvtParam.PerformData, isSet: false, -1);
			}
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
		_skillEventListener.RawRemoveListener(performData, 39);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
