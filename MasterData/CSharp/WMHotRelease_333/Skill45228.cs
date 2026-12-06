using System.Collections.Generic;
using UnityEngine;

public class Skill45228 : PassiveSkillCtrl
{
	private int _percent1;

	private int _percent2;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent1 = int.Parse(_skill.skBase.SkillParameter[0]);
		_percent2 = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
		_unit.BuffContainer.AddPassiveTag(BuffTag.PreventControlTag);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
		_skillEventListener.RawAddListener(performData, 1);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(2));
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Type == PerformProcessType.AttackBack || battleUnitActEndAddBuff.Type == PerformProcessType.SkillBack || battleUnitActEndAddBuff.Attacker.model.dynamicId != _dynamicId)
		{
			return;
		}
		int num = Mathf.FloorToInt((float)((int)_unit.model.MaxHp * _percent1) * 0.01f);
		if ((int)_unit.model.Hp > num)
		{
			RawShowEffectCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, "VFX_11240203_scan", isRepair: false);
			List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(_unit.model.unitForce);
			for (int i = 0; i < allAliveEnemy.Count; i++)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, allAliveEnemy.get_Item(i), _skill.skBase.BuffData.get_Item(0));
			}
		}
	}

	private void OnUnitHPAndArmorChange(int eventId, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId && unitHpAndArmorChangeEvtParam.NewHp != unitHpAndArmorChangeEvtParam.OldHp)
		{
			int num = Mathf.FloorToInt((float)((int)_unit.model.MaxHp * _percent2) * 0.01f);
			if (unitHpAndArmorChangeEvtParam.NewHp <= num && unitHpAndArmorChangeEvtParam.OldHp > num)
			{
				RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
			}
			if (unitHpAndArmorChangeEvtParam.NewHp > num && unitHpAndArmorChangeEvtParam.OldHp <= num)
			{
				RawRemoveBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, null, _skill.skBase.BuffData.get_Item(1).Id);
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		_unit.BuffContainer.RemovePassiveTag(BuffTag.PreventControlTag);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		_unit.BuffContainer.AddPassiveTag(BuffTag.PreventControlTag);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 85);
		_skillEventListener.RawRemoveListener(performData, 1);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
