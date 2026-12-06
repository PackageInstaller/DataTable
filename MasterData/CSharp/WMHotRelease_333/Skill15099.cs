using System.Collections.Generic;

public class Skill15099 : ActiveSkillCtrl
{
	private int _forcePercent = 180;

	private int _range = 3;

	private int _addDamagePercent = 100;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_range = int.Parse(skill.skBase.SkillParameter[1]);
		_addDamagePercent = int.Parse(skill.skBase.SkillParameter[2]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData.Init(_unit, targets, "hit", isRepair: false);
		data.AppendPerform(battleData);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
			previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(i), 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
		BaseUnitCtrl baseUnitCtrl2 = null;
		BaseUnitCtrl baseUnitCtrl3 = null;
		BaseUnitCtrl baseUnitCtrl4 = null;
		List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(targets.get_Item(0), _range);
		foreach (BaseUnitCtrl item in surroundingUnits)
		{
			if (!item.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
			{
				if ((item.model.cardId == 60032 || item.model.cardId == 60039) && !item.model.IsDead)
				{
					baseUnitCtrl2 = item;
				}
				else if ((item.model.cardId == 60033 || item.model.cardId == 60040) && !item.model.IsDead)
				{
					baseUnitCtrl3 = item;
				}
				else if ((item.model.cardId == 60034 || item.model.cardId == 60041) && !item.model.IsDead)
				{
					baseUnitCtrl4 = item;
				}
			}
		}
		if (!(baseUnitCtrl2 == null) && !(baseUnitCtrl3 == null) && !(baseUnitCtrl4 == null) && !(baseUnitCtrl == null) && !baseUnitCtrl.model.IsDead)
		{
			data.TryAddPreviewUnit(baseUnitCtrl3);
			RawAttackCommand.CreateAndExcute(data, baseUnitCtrl3, baseUnitCtrl, _addDamagePercent, DamageType.AddDamage, string.Empty, needCheckTargetDead: true);
			if (!(baseUnitCtrl == null) && !baseUnitCtrl.model.IsDead)
			{
				data.TryAddPreviewUnit(baseUnitCtrl4);
				RawAttackCommand.CreateAndExcute(data, baseUnitCtrl4, baseUnitCtrl, _addDamagePercent, DamageType.AddDamage, string.Empty, needCheckTargetDead: true);
			}
		}
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
