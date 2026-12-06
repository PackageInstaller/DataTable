using System.Collections.Generic;

public class Skill10002 : ActiveSkillCtrl
{
	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, skillPerform, damageType, _phaseList);
		HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData.Init(_unit, targets, "hit", isRepair: true, hitOnShield: false);
		data.AppendPerform(battleData);
		if (SkillInfo.Lv == 4)
		{
			for (int i = 0; i < targets.Count; i++)
			{
				BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
				if (baseUnitCtrl.model.ActiveSkill.Count != 0)
				{
					SkillInfo skillInfo = baseUnitCtrl.model.ActiveSkill.get_Item(0);
					if (skillInfo.skBase.CDType == SkillCDType.CD)
					{
						ChangeActiveSkillCDData.RawChangeActiveSkillCD(data, baseUnitCtrl, skillInfo.ID, -2);
					}
				}
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}
}
