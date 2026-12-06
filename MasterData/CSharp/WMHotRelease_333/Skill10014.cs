using System.Collections.Generic;

public class Skill10014 : ActiveSkillCtrl
{
	private int _forcePercent;

	private int _addPercent;

	private int _addCount;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_addPercent = int.Parse(skill.skBase.SkillParameter[1]);
		_addCount = int.Parse(skill.skBase.SkillParameter[2]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPhases(data, targets, hitPos);
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, SkillInfo.skBase.skillPerform, DamageType.SkillDamage, _phaseList);
		_phaseList.Clear();
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, SkillInfo.skBase, _unit.model.pos);
		PreviewUnit previewAttacker = data.TryAddPreviewUnit(_unit);
		if (skillTargets.Count == 1)
		{
			AttackTarget(_forcePercent, data, previewAttacker, baseUnitCtrl, needCheckAdd: false, hitPos, chargePower: false);
			for (int i = 0; i < _addCount; i++)
			{
				AttackTarget(_addPercent, data, previewAttacker, baseUnitCtrl, i == _addCount - 1, hitPos, chargePower: true);
			}
		}
		else
		{
			AttackTarget(_forcePercent, data, previewAttacker, baseUnitCtrl, needCheckAdd: false, hitPos, chargePower: false);
			for (int j = 0; j < _addCount; j++)
			{
				if ((int)baseUnitCtrl.model.Hp <= 0)
				{
					skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, SkillInfo.skBase, _unit.model.pos);
					if (skillTargets.Count == 1)
					{
						AttackTarget(_addPercent, data, previewAttacker, baseUnitCtrl, j == _addCount - 1, hitPos, chargePower: true);
						continue;
					}
					RawUnitDeadCommand.CreateAndExcute(data, baseUnitCtrl, _unit.model.dynamicId, DamageType.SkillDamage, forceDead: false, SkillInfo.ID);
					skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, SkillInfo.skBase, _unit.model.pos);
					if (skillTargets.Count == 0)
					{
						AttackTarget(_addPercent, data, previewAttacker, baseUnitCtrl, j == _addCount - 1, hitPos, chargePower: true);
						continue;
					}
					baseUnitCtrl = FindTargetHelper.FindNearstTarget(_unit, skillTargets);
					AttackTarget(_addPercent, data, previewAttacker, baseUnitCtrl, j == _addCount - 1, hitPos, chargePower: true);
				}
				else
				{
					AttackTarget(_addPercent, data, previewAttacker, baseUnitCtrl, j == _addCount - 1, hitPos, chargePower: true);
				}
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void AttackTarget(int forcePercent, PerformData data, PreviewUnit previewAttacker, BaseUnitCtrl target, bool needCheckAdd, GridVector hitPos, bool chargePower)
	{
		if (_unit.model.IsDead)
		{
			RawUnitDeadCommand.CreateAndExcute(data, _unit, -1, DamageType.SkillDamage, forceDead: true, -1, deadActionInTimeline: true);
			return;
		}
		previewAttacker.RefreshAttribute(_unit);
		previewAttacker.SetAttribute(AttributeType.ForcePercent, forcePercent);
		DamageCheck.GetSkillDamageData(data, _unit, target, 1, isAoe: true, SkillInfo.ID, "damage", needCheckAdd, hitPos);
		if (chargePower)
		{
			ChargePowerData battleData = BattleDataPool.Inst.GetBattleData<ChargePowerData>();
			battleData.Init(_unit, 10015, 1);
			battleData.PreExcute();
			data.AppendPerform(battleData);
		}
	}
}
