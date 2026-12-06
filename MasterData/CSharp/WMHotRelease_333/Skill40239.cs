using System.Collections.Generic;
using UnityEngine;

public class Skill40239 : PassiveSkillCtrl
{
	private int _addCount = 3;

	private int _addPercent;

	private int _addPercent2;

	private int _checkStatusId = 518;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addCount = int.Parse(_skill.skBase.SkillParameter[0]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_addPercent2 = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(15, OnUnitActEnd, this);
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 15);
		_skillEventListener.RawAddListener(performData, 59);
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId != _dynamicId)
		{
			return;
		}
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(_unit.model.unitForce);
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		BaseUnitCtrl baseUnitCtrl = null;
		foreach (BaseUnitCtrl item in allAliveEnemy)
		{
			if (!item.model.ArmyTypes.Contains(ArmyType.Air) || FaceHelper.GetVirtualFaceTo(_unit, item) == Face.Front)
			{
				continue;
			}
			int num = item.model.pos.ManhattanDistanceTo(_unit.model.pos);
			int num2 = ((!(baseUnitCtrl == null)) ? baseUnitCtrl.model.pos.ManhattanDistanceTo(_unit.model.pos) : int.MaxValue);
			if (list.Count < _addCount)
			{
				list.Add(item);
				if (baseUnitCtrl == null || num > num2)
				{
					baseUnitCtrl = item;
				}
			}
			else
			{
				if (num >= num2)
				{
					continue;
				}
				list.Remove(baseUnitCtrl);
				list.Add(item);
				num2 = baseUnitCtrl.model.pos.ManhattanDistanceTo(list.get_Item(0).model.pos);
				foreach (BaseUnitCtrl item2 in list)
				{
					if (item2.model.pos.ManhattanDistanceTo(_unit.model.pos) >= num2)
					{
						baseUnitCtrl = item2;
					}
				}
			}
		}
		foreach (BaseUnitCtrl item3 in list)
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, item3, _skill.skBase.BuffData.get_Item(0));
		}
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (!(onAfterDamageEventParam.attacker == null) && onAfterDamageEventParam.attacker.model.dynamicId == _unit.model.dynamicId && !onAfterDamageEventParam.target.model.isBlock && !onAfterDamageEventParam.target.model.IsDead && (int)onAfterDamageEventParam.target.model.Hp > 0 && onAfterDamageEventParam.target.BuffContainer.CheckHadBuff(_skill.skBase.BuffData.get_Item(0).Id))
		{
			int num = ((!_unit.BuffContainer.CheckHadBuff(_checkStatusId)) ? _addPercent : _addPercent2);
			int damage = Mathf.FloorToInt((float)((int)_unit.model.WeaponForce * num) * 0.01f);
			DamagePerformData battleData = BattleDataPool.Inst.GetBattleData<DamagePerformData>();
			battleData.DataType = PerformDataType.Damage;
			battleData.damageType = DamageType.DotDamage;
			onAfterDamageEventParam.PerformData.AppendPerform(battleData);
			battleData.Target = onAfterDamageEventParam.target;
			battleData.AttackerId = _unit.model.dynamicId;
			battleData.SetDamage(onAfterDamageEventParam.PerformData, damage, onlyHp: false, onlyArmor: false);
			battleData.damageShowType = DamageValueAnimType.DotNum;
			battleData.PreExcute();
			if ((int)onAfterDamageEventParam.target.model.Hp <= 0)
			{
				RawUnitDeadCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, onAfterDamageEventParam.target, _dynamicId, DamageType.DotDamage, forceDead: false);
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
		_skillEventListener.RawRemoveListener(performData, 15);
		_skillEventListener.RawRemoveListener(performData, 59);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
