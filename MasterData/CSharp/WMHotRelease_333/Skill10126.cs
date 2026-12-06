using System.Collections.Generic;
using UnityEngine;

public class Skill10126 : ActiveSkillCtrl
{
	private int _totalPercent = 350;

	private int _maxTargetCount = 3;

	private List<BaseUnitCtrl> _tempTargets = new List<BaseUnitCtrl>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_totalPercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPhases(data, targets, hitPos);
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl target = ((targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, skillPerform, damageType);
		_phaseList.Clear();
		if (SkillInfo.skBase.NeedGridBombPerform)
		{
			GridVector pos = _unit.model.pos;
			List<GridVector> redPos = SkillIndicator.GetSkillRange(_unit.model, SkillInfo.skBase, pos).GetRedPos(pos);
			GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
			battleData.TimelineEvent = "bombOnGrids";
			battleData.CreateRandomBomb(_unit, redPos, string.Empty);
			data.AppendPerform(battleData);
		}
		if (targets.Count == 0)
		{
			RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
			return;
		}
		_tempTargets.Clear();
		GetTargets(data, targets);
		int forcePercent = Mathf.FloorToInt((float)_totalPercent * 1f / (float)_tempTargets.Count);
		DamageCheck.GetSkillFieldDamageData(data, _unit, _tempTargets, forcePercent, 0, SkillInfo.ID);
		_tempTargets.Clear();
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void GetTargets(PerformData data, List<BaseUnitCtrl> targets)
	{
		if (targets.Count <= 3)
		{
			_tempTargets.AddRange(targets);
			return;
		}
		int count = targets.Count;
		for (int i = 0; i < count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			if (baseUnitCtrl.model.ArmySpecify == ArmySpecify.Light)
			{
				_tempTargets.Add(baseUnitCtrl);
				if (_tempTargets.Count == _maxTargetCount)
				{
					break;
				}
			}
		}
		for (int j = 0; j < _tempTargets.Count; j++)
		{
			targets.Remove(_tempTargets.get_Item(j));
		}
		int num = _maxTargetCount - _tempTargets.Count;
		if (num > 0)
		{
			for (int k = 0; k < num; k++)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
				int randomInt = probabilityTriggerData.GetRandomInt(0, targets.Count);
				BaseUnitCtrl item = targets.get_Item(randomInt);
				_tempTargets.Add(item);
				targets.RemoveAt(randomInt);
			}
		}
	}
}
