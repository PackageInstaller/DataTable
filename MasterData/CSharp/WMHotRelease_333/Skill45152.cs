using UnityEngine;

public class Skill45152 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	private int _triggerHpPercent = 50;

	private int _repairArmorPercent = 50;

	private bool _hasTrigger;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_triggerHpPercent = int.Parse(skill.skBase.SkillParameter[0]);
		_repairArmorPercent = int.Parse(skill.skBase.SkillParameter[1]);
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
		if (!_hasTrigger)
		{
			UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
			if (unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId && !((float)unitHpAndArmorChangeEvtParam.OldHp / (float)(int)_unit.model.MaxHp * 100f <= (float)_triggerHpPercent) && !((float)unitHpAndArmorChangeEvtParam.NewHp / (float)(int)_unit.model.MaxHp * 100f > (float)_triggerHpPercent))
			{
				int value = Mathf.FloorToInt((float)(_repairArmorPercent * (int)_unit.model.MaxHp) * 0.01f);
				RawPassiveRepairCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, value, onlyArmor: true);
				RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
				RawTriggerCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
			}
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_hasTrigger = true;
		Skill45153 skill = _unit.skillCtrl.GetPassiveSkill(45153) as Skill45153;
		skill.SetTrigger(value: true);
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_hasTrigger = false;
		Skill45153 skill = _unit.skillCtrl.GetPassiveSkill(45153) as Skill45153;
		skill.SetTrigger(value: false);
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
	}
}
