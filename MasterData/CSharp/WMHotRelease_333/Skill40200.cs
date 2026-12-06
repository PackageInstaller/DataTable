using System.Collections.Generic;
using UnityEngine;

public class Skill40200 : PassiveSkillCtrl
{
	public int _addMHDefensePercent;

	public int _addHuoPaoFirePercent;

	public int _subMoveValue;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addMHDefensePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_addHuoPaoFirePercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_subMoveValue = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(8, OnUnitEntry, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 8);
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces);
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			AddAttribute(performData, allAliveUnitByType.get_Item(i));
		}
	}

	private void OnUnitEntry(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId);
		AddAttribute(battleRoleEnterEvtParam.PerformData, unitCtrl);
	}

	private void AddAttribute(PerformData performData, BaseUnitCtrl target)
	{
		if (!UnitForcesManager.Inst.IsEnemy(UnitForcesManager.Inst.playerUnitForces, target.model.unitForce) && target.model.ArmyTypes.Contains(ArmyType.Land))
		{
			if (_addMHDefensePercent != 0 && ((target.model.ArmySpecify == ArmySpecify.Medium && _skill.ID != 40202) || target.model.ArmySpecify == ArmySpecify.Heavy))
			{
				int changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.Defense) * _addMHDefensePercent) * 0.01f);
				RawChangeAttributeCommand.CreateAndExcute(performData, -1, target, AttributeType.Defense, changeValue);
			}
			if (_addHuoPaoFirePercent != 0 && target.model.ArmySoldier == ArmySoldier.LandSelfGun)
			{
				int changeValue2 = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.WeaponForce) * _addHuoPaoFirePercent) * 0.01f);
				RawChangeAttributeCommand.CreateAndExcute(performData, -1, target, AttributeType.WeaponForce, changeValue2);
			}
			if (_subMoveValue != 0 && target.model.ArmySpecify == ArmySpecify.Light)
			{
				RawChangeAttributeCommand.CreateAndExcute(performData, -1, target, AttributeType.MoveValue, _subMoveValue);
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
		_skillEventListener.RawRemoveListener(performData, 8);
		base.Disable(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
