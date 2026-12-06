using System.Collections.Generic;

public class Skill10110 : ActiveSkillCtrl
{
	private int _forcePercent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, targets.get_Item(0), SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		BaseUnitCtrl target = targets.get_Item(0);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		if (SkillInfo.Lv == 4)
		{
			previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
		}
		DamageCheck.GetSkillDamageData(data, _unit, target, SkillInfo.skBase.DamageCount, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		if (_unit.model.CommandSkill != null)
		{
			ChangeActiveSkillCDData battleData = BattleDataPool.Inst.GetBattleData<ChangeActiveSkillCDData>();
			battleData.Init(_unit, setSkillReady: false, isChangeMaxCD: false, -1, _unit.model.CommandSkill.ID);
			battleData.PreExcute();
			data.AppendPerform(battleData);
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
