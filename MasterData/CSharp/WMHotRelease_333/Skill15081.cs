using System.Collections.Generic;

public class Skill15081 : ActiveSkillCtrl
{
	private int _forcePercent = 250;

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
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, GetTimelineName(SkillInfo), DamageType.SkillDamage);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, SkillInfo.skBase.DamageCount, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		RawAddBuffCommand.CreateAndExcute(data, _unit, baseUnitCtrl, SkillInfo.skBase.BuffData.get_Item(0));
		List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(baseUnitCtrl.model, 2);
		for (int i = 0; i < surroundingUnits.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl2 = surroundingUnits.get_Item(i);
			if (baseUnitCtrl2.model.ArmyTypes.Contains(ArmyType.Land) && baseUnitCtrl2.model.IsEnemyForce(_unit.model))
			{
				RawAddBuffCommand.CreateAndExcute(data, _unit, baseUnitCtrl2, SkillInfo.skBase.BuffData.get_Item(0));
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	public override void Clear()
	{
		base.Clear();
	}
}
