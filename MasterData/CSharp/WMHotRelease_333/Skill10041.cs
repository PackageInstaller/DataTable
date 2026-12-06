using System.Collections.Generic;
using UnityEngine;

public class Skill10041 : AssaultSkillCtrl
{
	private int _totalForcePercent = 100;

	private int _changeValue;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_totalForcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_changeValue = Mathf.FloorToInt((float)_unit.model.GetOrigin(AttributeType.Destroy) * 0.2f);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		int num = Mathf.FloorToInt((float)_totalForcePercent * 1f / (float)targets.Count);
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		GridVector pos = _unit.model.pos;
		GridVector moveToPos = _moveToPos;
		battleData.SetMovePos(pos, moveToPos);
		_unit.model.UpdatePosition(moveToPos);
		data.AppendPerform(battleData);
		GridBombPerformData battleData2 = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
		battleData2.TimelineEvent = "bombOnGrids";
		battleData2.CreateLinePathBomb(_unit, pos, moveToPos);
		data.AppendPerform(battleData2);
		HitEffectData battleData3 = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData3.Init(_unit, targets, "hit", isRepair: false);
		data.AppendPerform(battleData3);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, num);
			previewUnit.AttributeDic.get_Item(AttributeType.Destroy) -= _changeValue;
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			if ((int)baseUnitCtrl.model.Armor <= 0)
			{
				previewUnit.DamageChangePercent += 30;
			}
			DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}
}
