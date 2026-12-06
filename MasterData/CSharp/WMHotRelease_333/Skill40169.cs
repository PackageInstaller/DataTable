using System.Collections.Generic;
using UnityEngine;

public class Skill40169 : PassiveSkillCtrl
{
	private BuffHalo _buffHalo;

	private SkillEventListener _skillEventListener;

	private SkillCounter _xiboliyaCount;

	private int _addCount = 1;

	private int _eachAddPercent = 2;

	private int _hpCheckPercent = 30;

	private int _selfAddPercent = 15;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_xiboliyaCount = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(unit, CheckEnterUnit, Enter, Leave);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_buffHalo.Excute(performData);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 1);
		_skillEventListener.RawAddListener(performData, 4);
	}

	private bool CheckEnterUnit(BaseUnitCtrl target, GridVector targetPos)
	{
		if (!UnitForcesManager.Inst.IsFriend(_unit.model.unitForce, target.model.unitForce))
		{
			return false;
		}
		if (target.model.dynamicId == _unit.model.dynamicId)
		{
			return false;
		}
		return true;
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		if (target.model.DefenceArea == DefenceArea.XiBoLiYa)
		{
			int counterTimes = _xiboliyaCount.GetCounterTimes();
			_xiboliyaCount.RawChangeCount(performData, isSet: false, 1);
			int counterTimes2 = _xiboliyaCount.GetCounterTimes();
			List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(_unit.model.unitForce, exceptBlock: true);
			for (int i = 0; i < allAliveUnitByType.Count; i++)
			{
				BaseUnitCtrl baseUnitCtrl = allAliveUnitByType.get_Item(i);
				if (baseUnitCtrl.model.dynamicId != target.model.dynamicId && baseUnitCtrl.model.ArmySoldier == ArmySoldier.LandTanks)
				{
					if (counterTimes > 0)
					{
						SetUnitAttribute.ChangeAllAttribute(performData, baseUnitCtrl, _eachAddPercent * counterTimes, _dynamicId);
					}
					SetUnitAttribute.ChangeAllAttribute(performData, baseUnitCtrl, _eachAddPercent * counterTimes2, _dynamicId);
				}
			}
		}
		if (target.model.ArmySoldier == ArmySoldier.LandTanks)
		{
			int counterTimes3 = _xiboliyaCount.GetCounterTimes();
			if (counterTimes3 > 0)
			{
				SetUnitAttribute.ChangeAllAttribute(performData, target, _eachAddPercent * counterTimes3, _dynamicId);
			}
		}
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		if (target.model.DefenceArea == DefenceArea.XiBoLiYa)
		{
			_xiboliyaCount.RawChangeCount(performData, isSet: false, -1);
		}
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == 88 && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			RawCounterCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, _addCount, TriggerFrom.Buff, 88, finishOnCount0: false);
		}
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId == _unit.model.dynamicId && unitHpAndArmorChangeEvtParam.NewHp != unitHpAndArmorChangeEvtParam.OldHp)
		{
			int num = Mathf.RoundToInt((float)((int)_unit.model.MaxArmor * _hpCheckPercent) * 0.01f);
			if (unitHpAndArmorChangeEvtParam.OldHp >= num && unitHpAndArmorChangeEvtParam.NewHp < num)
			{
				SetUnitAttribute.ChangeAllAttribute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _selfAddPercent, _dynamicId);
			}
			else if (unitHpAndArmorChangeEvtParam.OldHp < num && unitHpAndArmorChangeEvtParam.NewHp >= num)
			{
				SetUnitAttribute.RevertAllAttributeChange(unitHpAndArmorChangeEvtParam.PerformData, _unit, _selfAddPercent, _dynamicId);
			}
		}
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.casterDynamicId == _unit.model.dynamicId && battleUnitDeadEvtParam.skillId == 10135)
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public override void OnPause(PerformData performData)
	{
		_buffHalo.Disable(performData);
		_skillEventListener.Pause(performData);
		int num = Mathf.RoundToInt((float)((int)_unit.model.MaxArmor * _hpCheckPercent) * 0.01f);
		if ((int)_unit.model.Hp < num)
		{
			SetUnitAttribute.RevertAllAttributeChange(performData, _unit, _selfAddPercent, _dynamicId);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_buffHalo.Excute(performData);
		_skillEventListener.Continue(performData);
		int num = Mathf.RoundToInt((float)((int)_unit.model.MaxArmor * _hpCheckPercent) * 0.01f);
		if ((int)_unit.model.Hp < num)
		{
			SetUnitAttribute.ChangeAllAttribute(performData, _unit, _selfAddPercent, _dynamicId);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_buffHalo.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 1);
		_skillEventListener.RawRemoveListener(performData, 4);
	}

	public override void Clear()
	{
		base.Clear();
		_buffHalo.Clear();
		_buffHalo = null;
		_skillEventListener.Clear();
	}
}
