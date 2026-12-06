using System.Collections.Generic;
using UnityEngine;

public class Skill10155 : ActiveSkillCtrl
{
	private int _forcePercent = 100;

	private int _fixedDamagePercent = 40;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_fixedDamagePercent = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, GetTimelineName(SkillInfo), DamageType.SkillDamage);
		GetGridBombPerformData(data, targets);
		HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData.Init(_unit, targets, "hit", isRepair: false);
		data.AppendPerform(battleData);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
			previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
			previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(1));
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(i), 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
		}
		DamageType damageType = DamageType.SkillDamage;
		GetGridBombPerformData(data, targets);
		int damage = Mathf.FloorToInt((float)((int)_unit.model.WeaponForce * _fixedDamagePercent) * 0.01f);
		for (int j = 0; j < targets.Count; j++)
		{
			DamagePerformData battleData2 = BattleDataPool.Inst.GetBattleData<DamagePerformData>();
			battleData2.DataType = PerformDataType.Damage;
			battleData2.damageType = damageType;
			battleData2.TimelineEvent = ((j != 0) ? string.Empty : "damage");
			battleData2.AttackerId = _unit.model.dynamicId;
			battleData2.Target = targets.get_Item(j);
			battleData2.SetDamage(data, damage, onlyHp: false, onlyArmor: false);
			battleData2.damageShowType = DamageValueAnimType.DotNum;
			data.AppendPerform(battleData2);
			battleData2.PreExcute();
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
