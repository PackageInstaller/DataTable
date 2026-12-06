using System.Collections.Generic;
using UnityEngine;

public class Skill40028Buff : PassiveSkillCtrl
{
	private int _maxHpPercent;

	private SkillFlag _isTriggerFlag;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_maxHpPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
		_isTriggerFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_isTriggerFlag.SetFlag(flag: false);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 1);
	}

	private void OnUnitHPAndArmorChange(int eventId, IParam param)
	{
		if (_isTriggerFlag.GetFlag())
		{
			return;
		}
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId != _dynamicId || unitHpAndArmorChangeEvtParam.NewArmor == unitHpAndArmorChangeEvtParam.OldArmor || unitHpAndArmorChangeEvtParam.NewArmor > 0 || unitHpAndArmorChangeEvtParam.NewHp <= 0)
		{
			return;
		}
		int num = Mathf.FloorToInt((float)((int)_unit.model.MaxHp * _maxHpPercent) * 0.01f);
		RawChangeAttributeCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _dynamicId, _unit, AttributeType.MaxHp, num);
		RawPassiveRepairCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, num, onlyArmor: false);
		RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		List<ActiveSkillCtrl> list = new List<ActiveSkillCtrl>();
		foreach (KeyValuePair<int, ActiveSkillCtrl> item in _unit.skillCtrl.GetAllActiveSkill())
		{
			list.Add(item.Value);
		}
		if (list.Count >= 2)
		{
			ActiveSkillCtrl activeSkillCtrl = list.get_Item(1);
			if (activeSkillCtrl.SkillInfo.skBase.CDType != SkillCDType.CD)
			{
				activeSkillCtrl.SetSkillReady();
			}
		}
		_isTriggerFlag.RawSetFlag(unitHpAndArmorChangeEvtParam.PerformData, value: true);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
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
		_skillEventListener.Clear();
		_isTriggerFlag.Clear();
	}
}
