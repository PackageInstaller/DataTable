using System.Collections.Generic;

public class Skill10177 : ActiveSkillCtrl
{
	private int _forcePercent = 200;

	private int _targetStatusId = 526;

	private int _perChargePower = 2;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_targetStatusId = int.Parse(skill.skBase.SkillParameter[1]);
		_perChargePower = int.Parse(skill.skBase.SkillParameter[2]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
		previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(1));
		previewUnit.IgnoreDodge = true;
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		if (baseUnitCtrl.BuffContainer.CheckHadBuff(_targetStatusId))
		{
			int layer = baseUnitCtrl.BuffContainer.GetStatus(_targetStatusId).GetLayer();
			RawRemoveBuffCommand.CreateAndExcute(data, baseUnitCtrl, null, _targetStatusId);
			ChargePowerData.RawChargePower(data, _unit, SkillInfo.ID, layer * _perChargePower);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
