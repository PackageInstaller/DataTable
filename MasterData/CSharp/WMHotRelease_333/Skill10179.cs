using System.Collections.Generic;
using UnityEngine;

public class Skill10179 : ActiveSkillCtrl
{
	private int _damagePercentOfMaxHp = 25;

	private int _maxPercentOfSelfForce = 100;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_damagePercentOfMaxHp = int.Parse(skill.skBase.SkillParameter[0]);
		_maxPercentOfSelfForce = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, GetTimelineName(SkillInfo), DamageType.SkillDamage);
		GetGridBombPerformData(data, targets);
		HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData.Init(_unit, targets, "hit", isRepair: false);
		data.AppendPerform(battleData);
		DamageType damageType = DamageType.SkillDamage;
		int a = Mathf.FloorToInt((float)((int)_unit.model.WeaponForce * _maxPercentOfSelfForce) * 0.01f);
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			DamagePerformData battleData2 = BattleDataPool.Inst.GetBattleData<DamagePerformData>();
			battleData2.DataType = PerformDataType.Damage;
			battleData2.damageType = damageType;
			battleData2.TimelineEvent = ((i != 0) ? string.Empty : "damage");
			battleData2.AttackerId = _unit.model.dynamicId;
			battleData2.Target = baseUnitCtrl;
			int b = Mathf.FloorToInt((float)((int)baseUnitCtrl.model.MaxHp * _damagePercentOfMaxHp) * 0.01f);
			int a2 = Mathf.Min(a, b);
			a2 = Mathf.Max(a2, 1);
			battleData2.SetDamage(data, a2, onlyHp: false, onlyArmor: false);
			battleData2.damageShowType = DamageValueAnimType.DotNum;
			data.AppendPerform(battleData2);
			battleData2.PreExcute();
			DamageHelper.DispatchBattleEventOfFixedDamage(data, _unit, _unit.model.unitForce, baseUnitCtrl, a2, baseUnitCtrl.model.pos);
			RawAddBuffCommand.CreateAndExcute(data, _unit, baseUnitCtrl, SkillInfo.skBase.BuffData.get_Item(0));
		}
		foreach (BaseUnitCtrl target in targets)
		{
			if ((int)target.model.Hp <= 0)
			{
				RawUnitDeadCommand.CreateAndExcute(data, target, _unit.model.dynamicId, damageType, forceDead: false);
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
