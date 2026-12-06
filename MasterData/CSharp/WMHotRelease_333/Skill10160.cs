using System.Collections.Generic;
using UnityEngine;

public class Skill10160 : AssaultSkillCtrl
{
	private int _totalForcePercent = 100;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_totalForcePercent = int.Parse(skill.skBase.SkillParameter[0]);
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
			int origin = _unit.model.GetOrigin(AttributeType.Destroy);
			int num2 = Mathf.FloorToInt((float)origin * 0.5f) * -1;
			previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += num2;
			if ((int)baseUnitCtrl.model.Armor == 0)
			{
				previewUnit.DamageChangePercent += 25;
			}
			previewUnit.IgnoreDodge = true;
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
			RawAddBuffCommand.CreateAndExcute(data, _unit, baseUnitCtrl, SkillInfo.skBase.BuffData.get_Item(0));
			RawAddBuffCommand.CreateAndExcute(data, _unit, baseUnitCtrl, SkillInfo.skBase.BuffData.get_Item(1));
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
