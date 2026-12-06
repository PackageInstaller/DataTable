using System.Collections.Generic;

public class Skill15037 : ActiveSkillCtrl
{
	private int _statusId = 220;

	private int _forcePercent = 30;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		AddBuff(data, previewUnit, target);
		int damageCount = SkillInfo.skBase.DamageCount;
		int iD = SkillInfo.ID;
		DamageCheck.GetSkillDamageData(data, _unit, target, damageCount, isAoe: false, iD, "damage", needCheckAddAttack: true, hitPos);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void AddBuff(PerformData data, PreviewUnit previewAttacker, BaseUnitCtrl target)
	{
		List<StatusData> buffData = SkillInfo.skBase.BuffData;
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId);
		if (status == null)
		{
			previewAttacker.DamageAppendBuff.Add(buffData.get_Item(0));
			return;
		}
		previewAttacker.DamageAppendBuff.Add(buffData.get_Item(1));
		RawReduceBuffLayerCommand.CreateAndExcute(data, _unit, _statusId, 1);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
