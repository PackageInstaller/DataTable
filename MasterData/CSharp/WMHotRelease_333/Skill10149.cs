using System.Collections.Generic;

public class Skill10149 : ActiveSkillCtrl
{
	private int _damagePercent;

	private int _buffId = 474;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_damagePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_buffId = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		if (_unit.BuffContainer.CheckHadBuff(_buffId) || targets == null || targets.Count == 0)
		{
			base.GetSkillPerform(data, targets, dynamicParam, hitPos);
			return;
		}
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl2 = targets.get_Item(i);
			int num = _unit.model.pos.ManhattanDistanceTo(baseUnitCtrl.model.pos);
			int num2 = _unit.model.pos.ManhattanDistanceTo(baseUnitCtrl2.model.pos);
			if (num2 < num)
			{
				baseUnitCtrl = baseUnitCtrl2;
			}
		}
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _damagePercent);
		previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: true, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
		if (_unit.BuffContainer.CheckHadBuff(_buffId) || targets == null || targets.Count == 0)
		{
			base.CheckAddBuff(data, targets);
		}
	}

	protected override string GetTimelineName(SkillInfo skillInfo)
	{
		if (!_unit.BuffContainer.CheckHadBuff(_buffId))
		{
			return SkillInfo.skBase.skillPerform;
		}
		return SkillInfo.skBase.skillPerform + "b";
	}
}
