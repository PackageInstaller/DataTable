using System.Collections.Generic;
using UnityEngine;

public class Skill10172 : ActiveSkillCtrl
{
	private int _forcePercent = 100;

	private int _addDestroy = 300;

	private int _addDamageDefenseRatio = 50;

	private int _addDamagePercent = 5;

	private int _maxAddDamagePercent = 50;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_addDestroy = int.Parse(skill.skBase.SkillParameter[1]);
		_addDamageDefenseRatio = int.Parse(skill.skBase.SkillParameter[2]);
		_addDamagePercent = int.Parse(skill.skBase.SkillParameter[3]);
		_maxAddDamagePercent = int.Parse(skill.skBase.SkillParameter[4]);
		BattleEventSystem.Inst.AddEventListener(49, OnBeforePerformCheck, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets.Count != 0) ? targets.get_Item(0) : null);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		if (SkillInfo.skBase.NeedGridBombPerform)
		{
			GridVector pos = _unit.model.pos;
			List<GridVector> redPos = SkillIndicator.GetSkillRange(_unit.model, SkillInfo.skBase, pos).GetRedPos(pos);
			GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
			battleData.TimelineEvent = "bombOnGrids";
			battleData.CreateRandomBomb(_unit, redPos, string.Empty);
			data.AppendPerform(battleData);
		}
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
			previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += _addDestroy;
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			int num = (int)baseUnitCtrl.model.Defense / _addDamageDefenseRatio;
			int num2 = Mathf.Min(_maxAddDamagePercent, num * _addDamagePercent);
			previewUnit.DamageChangePercent += num2;
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
		}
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
