using System.Collections.Generic;
using UnityEngine;

public class Skill40098Buff : PassiveSkillCtrl
{
	private int _percent;

	private bool _isInitInBattle;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent = int.Parse(skill.skBase.SkillParameter[0]);
		BattleEventSystem.Inst.AddEventListener(121, OnBattleStartBeforeUnitActive, this);
		_isInitInBattle = GameCtrl.inst.isInFighting;
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(_unit.model.unitForce);
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitByType.get_Item(i);
			if (baseUnitCtrl.model.dynamicId != _unit.model.dynamicId)
			{
				int num = Mathf.FloorToInt((float)(baseUnitCtrl.model.GetOrigin(AttributeType.MaxHp) * _percent) * 0.01f);
				RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, baseUnitCtrl, AttributeType.MaxHp, num);
				RawPassiveRepairCommand.CreateAndExcute(performData, _unit, baseUnitCtrl, num, onlyArmor: false);
			}
		}
		if (_isInitInBattle)
		{
			UnlockLimit(performData);
		}
	}

	private void OnBattleStartBeforeUnitActive(int id, IParam param)
	{
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(_unit.model.unitForce);
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitByType.get_Item(i);
			if (baseUnitCtrl.model.dynamicId != _unit.model.dynamicId)
			{
				UnlockDefenseAreaSkillLimit(baseUnitCtrl);
			}
		}
	}

	private void UnlockDefenseAreaSkillLimit(BaseUnitCtrl unit)
	{
		List<SkillInfo> tacticsSkill = unit.model.TacticsSkill;
		if (tacticsSkill == null)
		{
			return;
		}
		for (int i = 0; i < tacticsSkill.Count; i++)
		{
			SkillInfo skillInfo = tacticsSkill.get_Item(i);
			if (skillInfo.skBase.SkillTagList.Contains(SkillTag.DefenseAreaSkill))
			{
				IDefenseAreaSkill defenseAreaSkill = unit.skillCtrl.GetPassiveSkill(skillInfo.ID) as IDefenseAreaSkill;
				defenseAreaSkill.UnlockLimit();
			}
		}
	}

	private void UnlockDefenseAreaSkillLimitInBattle(PerformData performData, BaseUnitCtrl unit)
	{
		List<SkillInfo> tacticsSkill = unit.model.TacticsSkill;
		if (tacticsSkill == null)
		{
			return;
		}
		for (int i = 0; i < tacticsSkill.Count; i++)
		{
			SkillInfo skillInfo = tacticsSkill.get_Item(i);
			if (skillInfo.skBase.SkillTagList.Contains(SkillTag.DefenseAreaSkill))
			{
				IDefenseAreaSkill defenseAreaSkill = unit.skillCtrl.GetPassiveSkill(skillInfo.ID) as IDefenseAreaSkill;
				defenseAreaSkill.UnlockLimitInBattle(performData);
			}
		}
	}

	private void RestoreDefenseAreaSkillLimit(PerformData performData, BaseUnitCtrl unit)
	{
		List<SkillInfo> tacticsSkill = unit.model.TacticsSkill;
		if (tacticsSkill == null)
		{
			return;
		}
		for (int i = 0; i < tacticsSkill.Count; i++)
		{
			SkillInfo skillInfo = tacticsSkill.get_Item(i);
			if (skillInfo.skBase.SkillTagList.Contains(SkillTag.DefenseAreaSkill))
			{
				IDefenseAreaSkill defenseAreaSkill = unit.skillCtrl.GetPassiveSkill(skillInfo.ID) as IDefenseAreaSkill;
				defenseAreaSkill.RevertLimit(performData);
			}
		}
	}

	private void UnlockLimit(PerformData performData)
	{
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(_unit.model.unitForce);
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitByType.get_Item(i);
			if (baseUnitCtrl.model.dynamicId != _unit.model.dynamicId)
			{
				UnlockDefenseAreaSkillLimitInBattle(performData, baseUnitCtrl);
			}
		}
	}

	private void RestoreLimit(PerformData performData)
	{
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(_unit.model.unitForce);
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitByType.get_Item(i);
			if (baseUnitCtrl.model.dynamicId != _unit.model.dynamicId)
			{
				RestoreDefenseAreaSkillLimit(performData, baseUnitCtrl);
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		RestoreLimit(performData);
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(_unit.model.unitForce);
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitByType.get_Item(i);
			if (baseUnitCtrl.model.dynamicId != _unit.model.dynamicId)
			{
				int changeValue = Mathf.FloorToInt((float)(baseUnitCtrl.model.GetOrigin(AttributeType.MaxHp) * _percent) * 0.01f);
				RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, baseUnitCtrl, AttributeType.MaxHp, changeValue);
				if ((int)baseUnitCtrl.model.Hp > (int)baseUnitCtrl.model.MaxHp)
				{
					RawSetAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, baseUnitCtrl, AttributeType.Hp, baseUnitCtrl.model.MaxHp);
				}
			}
		}
	}

	public override void OnContinue(PerformData performData)
	{
		UnlockLimit(performData);
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(_unit.model.unitForce);
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitByType.get_Item(i);
			if (baseUnitCtrl.model.dynamicId != _unit.model.dynamicId)
			{
				int num = Mathf.FloorToInt((float)(baseUnitCtrl.model.GetOrigin(AttributeType.MaxHp) * _percent) * 0.01f);
				RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, baseUnitCtrl, AttributeType.MaxHp, num);
				RawPassiveRepairCommand.CreateAndExcute(performData, _unit, baseUnitCtrl, num, onlyArmor: false);
			}
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		if (!IsPausing())
		{
			RestoreLimit(performData);
		}
	}

	public override void Clear()
	{
		BattleEventSystem.Inst.RemoveEventListener(121, OnBattleStartBeforeUnitActive, this);
		base.Clear();
	}
}
