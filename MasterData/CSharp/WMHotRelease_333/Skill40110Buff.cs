using UnityEngine;

public class Skill40110Buff : PassiveSkillCtrl, IPassiveSkillCD
{
	private int _percent;

	private SkillCDCtrl _cdCtrl;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
		_cdCtrl = new SkillCDCtrl();
		_cdCtrl.Init(_unit.model.dynamicId, _skill);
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
		if (_cdCtrl.CooldownRound <= 0 && unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId && unitHpAndArmorChangeEvtParam.NewArmor != unitHpAndArmorChangeEvtParam.OldArmor && unitHpAndArmorChangeEvtParam.NewArmor <= 0)
		{
			int value = Mathf.RoundToInt((float)((int)_unit.model.MaxArmor * _percent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, value, onlyArmor: true);
			RawTriggerCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
			RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
			RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_cdCtrl.AfterSkillTrigger();
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_cdCtrl.SetSkillReady();
	}

	public SkillCDCtrl GetCDCtrl()
	{
		return _cdCtrl;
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
		_cdCtrl.Clear();
		_skillEventListener.Clear();
	}
}
