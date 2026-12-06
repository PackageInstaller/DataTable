using System.Collections.Generic;
using UnityEngine;

public class Skill10162 : AssaultSkillCtrl
{
	private int _forcePercent = 120;

	private int _perStepAddPercent = 6;

	private int _maxAddPercent = 30;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		int num = _unit.model.pos.ManhattanDistanceTo(_unit.model.OriginPos);
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		int num2 = Mathf.Min(_perStepAddPercent * num, _maxAddPercent);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		previewUnit.DamageChangePercent += num2;
		previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		GridVector pos = _unit.model.pos;
		GridVector moveToPos = _moveToPos;
		battleData.SetMovePos(pos, moveToPos);
		_unit.model.UpdatePosition(moveToPos);
		data.AppendPerform(battleData);
		HitEffectData battleData2 = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData2.Init(_unit, targets, "hit", isRepair: false);
		data.AppendPerform(battleData2);
		BaseUnitCtrl target2 = targets.get_Item(0);
		string timelineEvent = "damage";
		DamageCheck.GetSkillDamageData(data, _unit, target2, 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
