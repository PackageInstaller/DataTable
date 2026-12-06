using System.Collections.Generic;
using UnityEngine;

public class Skill10118 : ActiveSkillCtrl
{
	private int _forcePercent = 50;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		if (SkillInfo.Lv == 4)
		{
			for (int i = 0; i < targets.Count; i++)
			{
				RawAddBuffCommand.CreateAndExcute(data, _unit, targets.get_Item(i), SkillInfo.skBase.BuffData.get_Item(0));
			}
		}
		int num = Mathf.FloorToInt((float)_forcePercent * 1f / (float)targets.Count);
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl target = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, skillPerform, damageType);
		GridVector pos = _unit.model.pos;
		List<GridVector> redPos = SkillIndicator.GetSkillRange(_unit.model, SkillInfo.skBase, pos).GetRedPos(pos);
		GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
		battleData.TimelineEvent = "bombOnGrids";
		battleData.CreateRandomBomb(_unit, redPos, string.Empty);
		data.AppendPerform(battleData);
		HitEffectData battleData2 = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData2.Init(_unit, targets, "hit", isRepair: false);
		data.AppendPerform(battleData2);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int j = 0; j < targets.Count; j++)
		{
			BaseUnitCtrl target2 = targets.get_Item(j);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, num);
			string timelineEvent = string.Empty;
			if (j == 0)
			{
				timelineEvent = "damage";
			}
			DamageCheck.GetSkillDamageData(data, _unit, target2, 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	public override void Clear()
	{
		base.Clear();
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
