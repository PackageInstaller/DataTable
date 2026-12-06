using System.Collections.Generic;
using UnityEngine;

public class Skill10157 : ActiveSkillCtrl
{
	private int _forcePercent = 200;

	private int _maxSubDestoryPercent = 80;

	private int _addDamageFactor = 3;

	private int _maxAddDamagePercent = 100;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_maxSubDestoryPercent = int.Parse(skill.skBase.SkillParameter[1]);
		_addDamageFactor = int.Parse(skill.skBase.SkillParameter[2]);
		_maxAddDamagePercent = int.Parse(skill.skBase.SkillParameter[3]);
		BattleEventSystem.Inst.AddEventListener(49, OnBeforePerformCheck, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, GetTimelineName(SkillInfo), DamageType.SkillDamage);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		int num = baseUnitCtrl.model.Armor;
		if (num > 0)
		{
			int damage = Mathf.Min(num, Mathf.FloorToInt((float)((int)_unit.model.WeaponForce * _maxSubDestoryPercent) * 0.01f));
			DamagePerformData battleData = BattleDataPool.Inst.GetBattleData<DamagePerformData>();
			battleData.DataType = PerformDataType.Damage;
			battleData.damageType = DamageType.DotDamage;
			data.AppendPerform(battleData);
			battleData.Target = baseUnitCtrl;
			battleData.AttackerId = _unit.model.dynamicId;
			battleData.SetDamage(data, damage, onlyHp: false, onlyArmor: false);
			battleData.damageShowType = DamageValueAnimType.DotNum;
			battleData.PreExcute();
		}
		previewUnit.IgnoreDodge = true;
		previewUnit.IgnoreDefense = true;
		previewUnit.IsTraverse = false;
		int num2 = _unit.model.Destroy;
		int num3 = baseUnitCtrl.model.Defense;
		if (num2 > num3)
		{
			int a = Mathf.FloorToInt((float)(num2 - num3) / (float)_addDamageFactor);
			a = Mathf.Min(a, _maxAddDamagePercent);
			previewUnit.DamageChangePercent += a;
		}
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void OnBeforePerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && performCheckParam.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (SkillInfo.ID == skillCheckParam.SkillInfo.ID)
			{
				RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, SkillInfo.skBase.BuffData.get_Item(0));
			}
		}
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(49, OnBeforePerformCheck, this);
	}
}
