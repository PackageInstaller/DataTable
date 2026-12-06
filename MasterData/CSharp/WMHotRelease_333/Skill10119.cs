using System.Collections.Generic;
using UnityEngine;

public class Skill10119 : ActiveSkillCtrl
{
	private int _forcePercent = 50;

	private float _armorDamagePercent = 0.5f;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_armorDamagePercent = (float)int.Parse(skill.skBase.SkillParameter[1]) * 0.01f;
		BattleEventSystem.Inst.AddEventListener(84, OnAfterCalculateDamage, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPhases(data, targets, hitPos);
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl target = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, skillPerform, damageType);
		_phaseList.Clear();
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		int attackCount = 1;
		int iD = SkillInfo.ID;
		DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(0), attackCount, isAoe: false, iD, "damage", needCheckAddAttack: true, hitPos);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void OnAfterCalculateDamage(int id, IParam param)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
		if (!(afterCalculateDamageParam.Attacker == null) && afterCalculateDamageParam.Attacker.model.dynamicId == _unit.model.dynamicId && afterCalculateDamageParam.SkillId == SkillInfo.ID && (int)afterCalculateDamageParam.Target.model.Armor > 0)
		{
			int num = Mathf.RoundToInt((float)afterCalculateDamageParam.DamageValue * (1f + _armorDamagePercent));
			int num2 = num - (int)afterCalculateDamageParam.Target.model.Armor;
			if (num2 <= 0)
			{
				afterCalculateDamageParam.DamageValue = num;
			}
			else
			{
				afterCalculateDamageParam.DamageValue = Mathf.RoundToInt((float)(int)afterCalculateDamageParam.Target.model.Armor + (float)num2 / (1f + _armorDamagePercent));
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(84, OnAfterCalculateDamage, this);
	}
}
