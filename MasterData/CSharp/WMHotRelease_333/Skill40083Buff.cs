using UnityEngine;

public class Skill40083Buff : PassiveSkillCtrl
{
	private int _percent;

	private int _addPercent;

	private int _maxCount;

	private SkillCounter _curCounter;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_maxCount = int.Parse(_skill.skBase.SkillParameter[2]);
		_curCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_curCounter.SetTimes(_maxCount);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 1);
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId && unitHpAndArmorChangeEvtParam.NewHp != unitHpAndArmorChangeEvtParam.OldHp && _curCounter.GetCounterTimes() > 0)
		{
			int num = Mathf.RoundToInt((float)((int)_unit.model.MaxHp * _percent) * 0.01f);
			if (unitHpAndArmorChangeEvtParam.OldHp > num && unitHpAndArmorChangeEvtParam.NewHp <= num)
			{
				int changeValue = Mathf.RoundToInt((float)(_unit.model.GetOrigin(AttributeType.Defense) * _addPercent) * 0.01f);
				RawChangeAttributeCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.Defense, changeValue);
				_curCounter.RawChangeCount(unitHpAndArmorChangeEvtParam.PerformData, isSet: false, -1);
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
		_skillEventListener.RawRemoveListener(performData, 1);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_curCounter.Clear();
	}
}
