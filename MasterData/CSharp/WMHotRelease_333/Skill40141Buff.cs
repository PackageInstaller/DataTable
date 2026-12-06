using System.Collections.Generic;
using UnityEngine;

public class Skill40141Buff : PassiveSkillCtrl, IDefenseAreaSkill
{
	private BuffHalo _buffHalo;

	private SkillEventListener _skillEventListener;

	private SkillFlag _ignoreAreaLimit;

	private AttributeType[] _attributes = new AttributeType[2]
	{
		AttributeType.Defense,
		AttributeType.MotorValue
	};

	private int _addPercent;

	private int _addFirePercent;

	private int _addBuffTimes;

	private SkillCounter _cdCounter;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_addFirePercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_addBuffTimes = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(unit, CheckEnterUnit, Enter, Leave);
		_ignoreAreaLimit = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_cdCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_buffHalo.Excute(performData);
		SetUnitAttribute.ChangeAllAttribute(performData, _unit, _addPercent, _unit.model.dynamicId, _attributes);
		_skillEventListener.RawAddListener(performData, 4);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 0);
	}

	private bool CheckEnterUnit(BaseUnitCtrl target, GridVector targetPos)
	{
		if (!UnitForcesManager.Inst.IsFriend(_unit.model.unitForce, target.model.unitForce))
		{
			return false;
		}
		if (target.model.DefenceArea != DefenceArea.XiBoLiYa && !_ignoreAreaLimit.GetFlag())
		{
			return false;
		}
		return true;
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		if (target.model.DefenceArea == DefenceArea.XiBoLiYa || _ignoreAreaLimit.GetFlag())
		{
			SetUnitAttribute.ChangeAllAttribute(performData, target, _addPercent, _unit.model.dynamicId, _attributes);
		}
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		if (target.model.DefenceArea == DefenceArea.XiBoLiYa || _ignoreAreaLimit.GetFlag())
		{
			SetUnitAttribute.RevertAllAttributeChange(performData, target, _addPercent, _unit.model.dynamicId, _attributes);
		}
	}

	public void OnBattleRound(int id, IParam param)
	{
		_cdCounter.SetTimes(0);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (DamageHelper.CheckIsAttackDamage(beforeDamageParam.Type) && beforeDamageParam.AttackerId != -1)
		{
			BaseUnitCtrl baseUnitCtrl = _unit;
			if (beforeDamageParam.AttackerId != _dynamicId)
			{
				baseUnitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
			}
			if (!(baseUnitCtrl == null) && !_unit.model.IsEnemyForce(baseUnitCtrl.model) && (baseUnitCtrl.model.DefenceArea == DefenceArea.XiBoLiYa || _ignoreAreaLimit.GetFlag()))
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				int num = Mathf.FloorToInt((float)(((int)_unit.model.Defense + (int)_unit.model.MotorValue) * _addFirePercent) * 0.01f);
				previewUnit.AttributeDic.get_Item(AttributeType.WeaponForce) += num;
			}
		}
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.casterDynamicId != _unit.model.dynamicId || _cdCounter.GetCounterTimes() >= _addBuffTimes)
		{
			return;
		}
		List<BaseUnitCtrl> allAliveUnitByTypeWithoutSelf = UnitManager.Inst.GetAllAliveUnitByTypeWithoutSelf(_unit.model.unitForce, _unit.model.dynamicId);
		for (int i = 0; i < allAliveUnitByTypeWithoutSelf.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitByTypeWithoutSelf.get_Item(i);
			if (baseUnitCtrl.model.DefenceArea == DefenceArea.XiBoLiYa || _ignoreAreaLimit.GetFlag())
			{
				StatusData statusData = new StatusData(_skill.skBase.BuffData.get_Item(0));
				if (baseUnitCtrl.model.dynamicId == _unit.model.dynamicId && statusData.Duration != -1 && statusData.Duration != 0)
				{
					statusData.Duration++;
				}
				RawAddBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, baseUnitCtrl, statusData);
			}
		}
		_cdCounter.RawChangeCount(battleUnitDeadEvtParam.PerformData, isSet: false, 1);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		_buffHalo.Disable(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		_buffHalo.Excute(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_buffHalo.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 4);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 0);
	}

	public override void Clear()
	{
		base.Clear();
		_buffHalo.Clear();
		_buffHalo = null;
		_skillEventListener.Clear();
		_ignoreAreaLimit.Clear();
		_cdCounter.Clear();
	}

	public void UnlockLimit()
	{
		_ignoreAreaLimit.SetFlag(flag: true);
	}

	public void UnlockLimitInBattle(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: true);
	}

	public void RevertLimit(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: false);
	}
}
