using System.Collections.Generic;
using UnityEngine;

public class Skill15102 : ActiveSkillCtrl
{
	private int _fixedDamagePercent = 100;

	private int _summonCardId = 10150;

	private SkillSearchUnitAroundPos _searchComponent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		int range = int.Parse(skill.skBase.SkillParameter[0]);
		_fixedDamagePercent = int.Parse(skill.skBase.SkillParameter[1]);
		_summonCardId = int.Parse(skill.skBase.SkillParameter[2]);
		_searchComponent = new SkillSearchUnitAroundPos(range, isManhattan: false);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		DamageType damageType = DamageType.SkillDamage;
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, SkillInfo.skBase.skillPerform, damageType);
		int damage = Mathf.FloorToInt((float)((int)baseUnitCtrl.model.Hp * _fixedDamagePercent) * 0.01f);
		RawSetAttributeCommand.CreateAndExcute(data, _unit.model.dynamicId, baseUnitCtrl, AttributeType.Hp, 0);
		RawUnitDeadCommand.CreateAndExcute(data, baseUnitCtrl, _unit.model.dynamicId, damageType, forceDead: true, SkillInfo.ID);
		List<GridVector> grids = _searchComponent.OnSearchGridPos(baseUnitCtrl.model.pos);
		GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
		battleData.TimelineEvent = "bombOnGrids";
		battleData.CreateRandomBomb(_unit, grids, string.Empty);
		data.AppendPerform(battleData);
		List<BaseUnitModel> list = _searchComponent.OnSearchUnitModel(baseUnitCtrl.model.pos);
		bool flag = true;
		foreach (BaseUnitModel item in list)
		{
			if (item.ArmyTypes.Contains(ArmyType.Land))
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(item.dynamicId);
				data.TryAddPreviewUnit(unitCtrl);
				DamagePerformData battleData2 = BattleDataPool.Inst.GetBattleData<DamagePerformData>();
				battleData2.DataType = PerformDataType.Damage;
				battleData2.damageType = DamageType.SkillDamage;
				battleData2.TimelineEvent = ((!flag) ? string.Empty : "damage");
				flag = false;
				battleData2.AttackerId = _unit.model.dynamicId;
				battleData2.Target = unitCtrl;
				battleData2.SetDamage(data, damage, onlyHp: false, onlyArmor: false);
				battleData2.damageShowType = DamageValueAnimType.DotNum;
				data.AppendPerform(battleData2);
				battleData2.PreExcute();
			}
		}
		foreach (BaseUnitModel item2 in list)
		{
			if (item2.ArmyTypes.Contains(ArmyType.Land) && (int)item2.Hp <= 0)
			{
				BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(item2.dynamicId);
				RawUnitDeadCommand.CreateAndExcute(data, unitCtrl2, _unit.model.dynamicId, damageType, forceDead: false);
			}
		}
		RawSummonCommand.CreateAndExcute(data, _unit, baseUnitCtrl.model.pos, SkillInfo.ID, _summonCardId, isMonster: true, _unit.model.Info.Elite, _unit.model.Info.level);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}
}
