using UnityEngine;

public class Skill45012Buff : PassiveSkillCtrl
{
	private int _addPercent;

	private int _maxPercent;

	private SkillCounter _curPercentCounter;

	private AttributeType[] attributes = new AttributeType[2]
	{
		AttributeType.WeaponForce,
		AttributeType.Defense
	};

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_maxPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
		_curPercentCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_curPercentCounter.SetTimes(0);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 4);
	}

	private void OnUnitDead(int id, IParam param)
	{
		if (_curPercentCounter.GetCounterTimes() >= _maxPercent)
		{
			return;
		}
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.casterDynamicId == _unit.model.dynamicId)
		{
			for (int i = 0; i < attributes.Length; i++)
			{
				AttributeType attributeType = attributes[i];
				int changeValue = Mathf.FloorToInt(_unit.model.GetOrigin(attributeType) * _addPercent / 100);
				RawChangeAttributeCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit.model.dynamicId, _unit, attributeType, changeValue);
			}
			_curPercentCounter.RawChangeCount(battleUnitDeadEvtParam.PerformData, isSet: false, _addPercent);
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
		_skillEventListener.RawRemoveListener(performData, 4);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_curPercentCounter.Clear();
	}
}
