using System.Collections.Generic;
using UnityEngine;

public class Skill15079 : ActiveSkillCtrl
{
	private int _forcePercent = 100;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, GetTimelineName(SkillInfo), DamageType.SkillDamage);
		HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData.Init(_unit, targets, "hit", isRepair: false);
		data.AppendPerform(battleData);
		int num = Mathf.FloorToInt(_forcePercent / targets.Count);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			data.TryAddPreviewUnit(baseUnitCtrl);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, num);
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	public override void Clear()
	{
		base.Clear();
	}

	protected override string GetTimelineName(SkillInfo skillInfo)
	{
		BigCrabAnimGroup bigCrabAnimGroup = BaseBattleScene.inst.unitAnimGroup as BigCrabAnimGroup;
		if (bigCrabAnimGroup.CheckHadLeg())
		{
			return "Skill_2";
		}
		return "Skill_2b";
	}
}
