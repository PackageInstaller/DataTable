using System.Collections.Generic;
using UnityEngine;

public class Skill40086Buff : PassiveSkillCtrl, IDefenseAreaSkill
{
	private int _damageAddPercent;

	private int _defenseAddPercent;

	private SkillCounter _hadXiboliyaCounter;

	private SkillEventListener _skillEventListener;

	private SkillFlag _ignoreAreaLimit;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_damageAddPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_defenseAddPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_unit.model.IgnoreAirAttakerRole = true;
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
		_skillEventListener.AddEventInfo(8, OnRoleEnter, this);
		_ignoreAreaLimit = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_hadXiboliyaCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_hadXiboliyaCounter.SetTimes(0);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 4);
		_skillEventListener.RawAddListener(performData, 8);
		CheckChangeAttreibute(performData, null, isAdd: false);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && beforeDamageParam.Target.model.ArmyTypes.Contains(ArmyType.Air))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent += _damageAddPercent;
		}
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		CheckChangeAttreibute(battleUnitDeadEvtParam.PerformData, unitCtrl, isAdd: false);
	}

	private void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId);
		CheckChangeAttreibute(battleRoleEnterEvtParam.PerformData, unitCtrl, isAdd: true);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		ChangeAttreibute(performData, 0);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		CheckChangeAttreibute(performData, null, isAdd: false);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 4);
		_skillEventListener.RawRemoveListener(performData, 8);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_ignoreAreaLimit.Clear();
		_hadXiboliyaCounter.Clear();
	}

	private void ChangeAttreibute(PerformData performData, int newCount)
	{
		if (_hadXiboliyaCounter.GetCounterTimes() > 0)
		{
			int changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.Defense) * _hadXiboliyaCounter.GetCounterTimes() * _defenseAddPercent) * 0.01f);
			RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.Defense, changeValue);
		}
		_hadXiboliyaCounter.RawChangeCount(performData, isSet: true, newCount);
		int changeValue2 = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.Defense) * _hadXiboliyaCounter.GetCounterTimes() * _defenseAddPercent) * 0.01f);
		RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.Defense, changeValue2);
	}

	private void CheckChangeAttreibute(PerformData performData, BaseUnitCtrl unit, bool isAdd)
	{
		if (unit == null)
		{
			List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(_unit.model.unitForce, exceptBlock: true);
			int num = 0;
			if (_ignoreAreaLimit.GetFlag())
			{
				num = allAliveUnitByType.Count;
			}
			else
			{
				for (int i = 0; i < allAliveUnitByType.Count; i++)
				{
					if (allAliveUnitByType.get_Item(i).model.DefenceArea == DefenceArea.XiBoLiYa)
					{
						num++;
					}
				}
			}
			ChangeAttreibute(performData, num);
		}
		else
		{
			int num2 = (isAdd ? 1 : (-1));
			if (!unit.model.isBlock && (unit.model.DefenceArea == DefenceArea.XiBoLiYa || _ignoreAreaLimit.GetFlag()))
			{
				int newCount = _hadXiboliyaCounter.GetCounterTimes() + num2;
				ChangeAttreibute(performData, newCount);
			}
		}
	}

	public void UnlockLimit()
	{
		_ignoreAreaLimit.SetFlag(flag: true);
	}

	public void UnlockLimitInBattle(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: true);
		CheckChangeAttreibute(performData, null, isAdd: false);
	}

	public void RevertLimit(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: false);
		CheckChangeAttreibute(performData, null, isAdd: false);
	}
}
