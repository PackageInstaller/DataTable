public class Skill40008Buff : PassiveSkillCtrl, IPassiveSkillCD
{
	private SkillCDCtrl _cdCtrl;

	private bool _isUsed;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(15, OnUnitActEnd, this);
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
		_cdCtrl = new SkillCDCtrl();
		_cdCtrl.Init(_dynamicId, skill);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 15);
		_skillEventListener.RawAddListener(performData, 1);
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (_isUsed || _cdCtrl.CooldownRound > 0 || unitHpAndArmorChangeEvtParam.PerformData == null || unitHpAndArmorChangeEvtParam.PerformData.PreviewUnits == null || !unitHpAndArmorChangeEvtParam.PerformData.PreviewUnits.ContainsKey(_unit.model.dynamicId) || unitHpAndArmorChangeEvtParam.DynamicId != _unit.model.dynamicId)
		{
			return;
		}
		int oldArmor = unitHpAndArmorChangeEvtParam.OldArmor;
		if ((int)_unit.model.Armor <= 0 && oldArmor != 0)
		{
			for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
			{
				RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(i));
			}
			RawTriggerCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
		}
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		if (_isUsed)
		{
			BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
			if (battleUnitActEndEvtParam.dynamicId == _dynamicId)
			{
				RawTriggerCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 1, null, finishOnTrigger: false);
			}
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_cdCtrl.AfterSkillTrigger();
			_isUsed = true;
		}
		else
		{
			_isUsed = false;
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_cdCtrl.SetSkillReady();
			_isUsed = false;
		}
		else
		{
			_isUsed = true;
		}
	}

	public SkillCDCtrl GetCDCtrl()
	{
		return _cdCtrl;
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 15);
		_skillEventListener.RawRemoveListener(performData, 1);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_cdCtrl.Clear();
		_skillEventListener.Clear();
	}
}
