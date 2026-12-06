using System.Collections.Generic;

public class Skill10025 : ActiveSkillCtrl
{
	private int _forcePercent = 100;

	private int _addforcePercent = 100;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_addforcePercent = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		if (baseUnitCtrl.BuffContainer.CheckHadBuff(167))
		{
			previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent + _addforcePercent);
		}
		else
		{
			previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		}
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		if (!baseUnitCtrl.model.IsDead)
		{
			RemoveStatus(data, baseUnitCtrl);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void RemoveStatus(PerformData data, BaseUnitCtrl target)
	{
		List<BaseSkillStatus> canDisperseStatus = target.BuffContainer.GetCanDisperseStatus(isPositive: true);
		if (canDisperseStatus.Count != 0)
		{
			for (int i = 0; i < canDisperseStatus.Count; i++)
			{
				RawRemoveBuffCommand.CreateAndExcute(data, target, null, canDisperseStatus.get_Item(i).StatusId);
			}
		}
	}
}
