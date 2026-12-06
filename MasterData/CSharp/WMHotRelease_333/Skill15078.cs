using System.Collections.Generic;

public class Skill15078 : ActiveSkillCtrl
{
	private int _forcePercent = 100;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, GetTimelineName(SkillInfo), DamageType.SkillDamage);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			data.TryAddPreviewUnit(baseUnitCtrl);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
			if (SkillInfo.skBase.BuffData.Count > 0)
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

	public override void Clear()
	{
		base.Clear();
	}

	protected override string GetTimelineName(SkillInfo skillInfo)
	{
		BigCrabAnimGroup bigCrabAnimGroup = BaseBattleScene.inst.unitAnimGroup as BigCrabAnimGroup;
		if (bigCrabAnimGroup.CheckHadLeg())
		{
			return "Skill_1";
		}
		return "Skill_1b";
	}
}
