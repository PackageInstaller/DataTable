using System.Collections.Generic;

public class Skill15046 : ActiveSkillCtrl
{
	private int _forcePercent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		int attackCount = 1;
		int iD = SkillInfo.ID;
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl target2 = targets.get_Item(0);
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
			AddBuff(previewUnit, target2);
			DamageCheck.GetSkillDamageData(data, _unit, target2, attackCount, isAoe: true, iD, timelineEvent, i == targets.Count - 1, hitPos);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void AddBuff(PreviewUnit previewAttacker, BaseUnitCtrl target)
	{
		previewAttacker.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
		previewAttacker.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(1));
		if (target.BuffContainer.CheckHadBuff(SkillInfo.skBase.BuffData.get_Item(1).Id))
		{
			previewAttacker.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(2));
		}
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
