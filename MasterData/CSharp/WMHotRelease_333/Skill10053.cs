using System.Collections.Generic;
using UnityEngine;

public class Skill10053 : ActiveSkillCtrl
{
	private int _totalForcePercent = 200;

	private int _addDamagePercent = 15;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_totalForcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_addDamagePercent = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		int num = Mathf.FloorToInt((float)_totalForcePercent * 1f / (float)targets.Count);
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		GetGridBombPerformData(data, targets);
		HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData.Init(_unit, targets, "hit", isRepair: false);
		data.AppendPerform(battleData);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, num);
			if (baseUnitCtrl.model.ArmySoldier == ArmySoldier.AirBomber)
			{
				previewUnit.DamageChangePercent += _addDamagePercent;
			}
			if (SkillInfo.Lv == 4)
			{
				previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
			}
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
