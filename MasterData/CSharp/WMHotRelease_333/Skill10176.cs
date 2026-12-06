using System.Collections.Generic;

public class Skill10176 : ActiveSkillCtrl
{
	private int _forcePercent = 150;

	private int _targetStatusId = 526;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_targetStatusId = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		if (targets == null || targets.Count == 0)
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
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		if (baseUnitCtrl.BuffContainer.CheckHadBuff(_targetStatusId))
		{
			int layer = baseUnitCtrl.BuffContainer.GetStatus(_targetStatusId).GetLayer();
			RawRemoveBuffCommand.CreateAndExcute(data, baseUnitCtrl, null, _targetStatusId);
			ChangeActiveSkillCDData.RawChangeActiveSkillCD(data, _unit, SkillInfo.ID, -layer);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
