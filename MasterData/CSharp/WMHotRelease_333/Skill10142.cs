using System.Collections.Generic;
using UnityEngine;

public class Skill10142 : ActiveSkillCtrl
{
	private int _forcePercent = 50;

	private int _addForcePercent = 50;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_addForcePercent = int.Parse(skill.skBase.SkillParameter[1]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		_phaseList.Add("Phase_ready");
		_phaseList.Add("Phase_1");
		_phaseList.Add("Phase_end");
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, skillPerform, damageType, _phaseList);
		_phaseList.Clear();
		Attack(data, baseUnitCtrl, hitPos, _forcePercent, isAdd: false);
		if (!baseUnitCtrl.model.IsDead)
		{
			Attack(data, baseUnitCtrl, hitPos, _addForcePercent, isAdd: true);
			playTimeLineData.InsertPhase(2, "Phase_add");
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void Attack(PerformData data, BaseUnitCtrl target, GridVector hitPos, int forcePercent, bool isAdd)
	{
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, forcePercent);
		int num = -Mathf.FloorToInt((float)_unit.model.GetOrigin(AttributeType.Destroy) * 0.15f);
		previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += num;
		if (SkillInfo.Lv == 4)
		{
			previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
		}
		int attackCount = 1;
		int iD = SkillInfo.ID;
		DamageCheck.GetSkillDamageData(data, _unit, target, attackCount, isAoe: false, iD, "damage", needCheckAddAttack: true, hitPos);
		bool needTimelineEvent = true;
		List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(target, 1);
		int num2 = 0;
		for (int i = 0; i < surroundingUnits.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = surroundingUnits.get_Item(i);
			if (baseUnitCtrl.model.IsEnemyForce(_unit.model) && baseUnitCtrl.model.ArmyTypes.Contains(ArmyType.Air))
			{
				num2++;
				previewUnit.RefreshAttribute(_unit);
				previewUnit.AttributeDic.set_Item(AttributeType.ForcePercent, 50f);
				previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += num;
				if (SkillInfo.Lv == 4)
				{
					previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
				}
				RawSplashAttackCommand.CreateAndExcute(data, _unit, baseUnitCtrl, needTimelineEvent, string.Empty);
				needTimelineEvent = false;
			}
		}
		if (num2 == 0)
		{
			BattlePerformData battleData = BattleDataPool.Inst.GetBattleData<BattlePerformData>();
			battleData.TimelineEvent = "damageSplash";
			data.AppendPerform(battleData);
		}
		if (!isAdd)
		{
			OnSkillAttackCountParam onSkillAttackCountParam = new OnSkillAttackCountParam();
			onSkillAttackCountParam.Attacker = _unit;
			onSkillAttackCountParam.SkillId = SkillInfo.ID;
			onSkillAttackCountParam.Count = num2 + 1;
			onSkillAttackCountParam.PerformData = data;
			BattleEventSystem.Inst.DispatchEvent(123, onSkillAttackCountParam);
		}
	}

	public override void Clear()
	{
		base.Clear();
	}
}
