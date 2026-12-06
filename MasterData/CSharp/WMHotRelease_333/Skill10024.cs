using System.Collections.Generic;

public class Skill10024 : ActiveSkillCtrl
{
	private int _forcePercent = 100;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		bool flag = baseUnitCtrl.BuffContainer.CheckHadBuff(167);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		if (flag)
		{
			ChangeActiveSkillCDData battleData = BattleDataPool.Inst.GetBattleData<ChangeActiveSkillCDData>();
			battleData.Init(_unit, setSkillReady: false, isChangeMaxCD: false, -1, SkillInfo.ID);
			battleData.PreExcute();
			data.AppendPerform(battleData);
			if (SkillInfo.Lv == 4)
			{
				ChargePowerData battleData2 = BattleDataPool.Inst.GetBattleData<ChargePowerData>();
				battleData2.Init(_unit, 10025, 1);
				battleData2.PreExcute();
				data.AppendPerform(battleData2);
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}
}
