using System.Collections.Generic;
using UnityEngine;

public class Skill10019 : ActiveSkillCtrl
{
	private int _baseForcePercent = 100;

	private int _totalForcePercent = 100;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_baseForcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_totalForcePercent = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		List<BaseUnitCtrl> list2 = new List<BaseUnitCtrl>();
		if (_unit.BuffContainer.CheckHadBuff(353))
		{
			for (int i = 0; i < targets.Count; i++)
			{
				if ((int)targets.get_Item(i).model.MoveValue == 0)
				{
					list.Add(targets.get_Item(i));
				}
				else
				{
					list2.Add(targets.get_Item(i));
				}
			}
		}
		else
		{
			list2 = targets;
		}
		int num = _baseForcePercent + Mathf.FloorToInt((float)_totalForcePercent * 1f / (float)list2.Count);
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		GetGridBombPerformData(data, targets);
		HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData.Init(_unit, targets, "hit", isRepair: false);
		data.AppendPerform(battleData);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		bool flag = false;
		for (int j = 0; j < list2.Count; j++)
		{
			BaseUnitCtrl target2 = list2.get_Item(j);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, num);
			string timelineEvent = string.Empty;
			if (j == 0)
			{
				timelineEvent = "damage";
				flag = true;
			}
			DamageCheck.GetSkillDamageData(data, _unit, target2, 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
		}
		for (int k = 0; k < list.Count; k++)
		{
			BaseUnitCtrl target3 = list.get_Item(k);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _baseForcePercent + _totalForcePercent);
			string timelineEvent2 = string.Empty;
			if (k == 0 && !flag)
			{
				timelineEvent2 = "damage";
			}
			DamageCheck.GetSkillDamageData(data, _unit, target3, 1, isAoe: true, SkillInfo.ID, timelineEvent2, needCheckAddAttack: true, hitPos);
		}
		if (SkillInfo.Lv == 4)
		{
			int iD = _unit.model.ActiveSkill.get_Item(0).ID;
			ChangeActiveSkillCDData.RawSetActiveSkillReady(data, _unit, iD);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}
}
