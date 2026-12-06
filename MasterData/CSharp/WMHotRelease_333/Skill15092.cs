using System.Collections.Generic;

public class Skill15092 : ActiveSkillCtrl
{
	private int _ignoreDefensePercent = 100;

	private int _damagePercent = 60;

	private int _statusID = 478;

	private int _addDamagePercent = 2;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_ignoreDefensePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_damagePercent = int.Parse(skill.skBase.SkillParameter[1]);
		_addDamagePercent = int.Parse(skill.skBase.SkillParameter[2]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		GetGridBombPerformData(data, targets);
		HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData.Init(_unit, targets, "hit", isRepair: false);
		data.AppendPerform(battleData);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.IgnoreDefensePercent += _ignoreDefensePercent;
			if (baseUnitCtrl.BuffContainer.CheckHadBuff(_statusID))
			{
				previewUnit.SetAttribute(AttributeType.ForcePercent, _damagePercent * _addDamagePercent);
			}
			else
			{
				previewUnit.SetAttribute(AttributeType.ForcePercent, _damagePercent);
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
}
