using UnityEngine;

public class Skill40192 : PassiveSkillCtrl
{
	private int _checkPercent;

	private int _cd;

	private SkillCounter _cdCounter;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_checkPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_cd = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_cdCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 1);
		BattleEventSystem.Inst.AddEventListener(85, OnAfterActedAddBuff, this);
	}

	private void OnUnitHPAndArmorChange(int eventId, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (_cdCounter.GetCounterTimes() <= 0 && unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId && unitHpAndArmorChangeEvtParam.NewArmor >= unitHpAndArmorChangeEvtParam.OldArmor)
		{
			int num = Mathf.RoundToInt((float)((int)_unit.model.MaxArmor * _checkPercent) * 0.01f);
			if (unitHpAndArmorChangeEvtParam.NewArmor < num)
			{
				RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
				_cdCounter.RawChangeCount(unitHpAndArmorChangeEvtParam.PerformData, isSet: true, _cd);
			}
		}
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack && battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId)
		{
			_cdCounter.RawChangeCount(battleUnitActEndAddBuff.PerformData, isSet: false, -1);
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
		BattleEventSystem.Inst.RemoveEventListener(85, OnAfterActedAddBuff, this);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_cdCounter.Clear();
	}
}
