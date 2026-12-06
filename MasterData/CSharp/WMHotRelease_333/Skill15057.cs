using System.Collections.Generic;
using UnityEngine;

public class Skill15057 : AssaultSkillCtrl
{
	private int _forcePercent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		GridVector pos = _unit.model.pos;
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		battleData.SetMovePos(pos, _moveToPos);
		_unit.model.UpdatePosition(_moveToPos);
		data.AppendPerform(battleData);
		if (SkillInfo.skBase.NeedGridBombPerform)
		{
			GridBombPerformData battleData2 = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
			battleData2.TimelineEvent = "bombOnGrids";
			battleData2.CreateLinePathBomb(_unit, pos, _moveToPos);
			data.AppendPerform(battleData2);
		}
		if (targets.Count > 0)
		{
			int num = 0;
			int num2 = Mathf.FloorToInt((float)_forcePercent * 1f / (float)targets.Count);
			PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
			for (int i = 0; i < targets.Count; i++)
			{
				previewUnit.RefreshAttribute(_unit);
				previewUnit.SetAttribute(AttributeType.ForcePercent, num2);
				string timelineEvent = string.Empty;
				if (i == 0)
				{
					timelineEvent = "damage";
				}
				DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(i), 1, isAoe: false, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
				if (!DamageHelper.IsDodge(previewUnit) && !previewUnit.IsImmune)
				{
					num++;
				}
			}
			if (num >= 2)
			{
				ChangeActiveSkillCDData.RawChangeActiveSkillCD(data, _unit, SkillInfo.ID, -1);
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	public override void Clear()
	{
		base.Clear();
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
		RawAddBuffCommand.CreateAndExcute(data, _unit, _unit, SkillInfo.skBase.BuffData.get_Item(0));
	}
}
