using System.Collections.Generic;

public class Skill10161 : AssaultSkillCtrl
{
	private int _forcePercent = 100;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		base.Init(skill, unit);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPhases(data, targets, hitPos);
		string timelineName = GetTimelineName(SkillInfo);
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, timelineName, damageType, _phaseList);
		_phaseList.Clear();
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		int num = _forcePercent;
		if (baseUnitCtrl.model.ArmyTypes.Contains(ArmyType.Air))
		{
			previewUnit.IgnoreDodge = true;
			num = _forcePercent * 2;
		}
		previewUnit.SetAttribute(AttributeType.ForcePercent, num);
		previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
		DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(0), 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
