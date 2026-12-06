using System.Collections.Generic;
using UnityEngine;

public class Skill10100 : AssaultSkillCtrl
{
	private int _forcePercent = 100;

	private int _addDestroy = 1;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		int origin = unit.model.GetOrigin(AttributeType.Destroy);
		_addDestroy = Mathf.FloorToInt((float)origin * 0.2f);
		BattleEventSystem.Inst.AddEventListener(57, OnBeforeSearchTarget, this);
	}

	protected override void GetAssaultPerform(PerformData data)
	{
		GetPhases(data, _targets, null);
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl target = ((_targets == null || _targets.Count <= 0) ? null : _targets.get_Item(0));
		PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, skillPerform, damageType);
		_phaseList.Clear();
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		GridVector pos = _unit.model.pos;
		GridVector moveToPos = _moveToPos;
		battleData.SetMovePos(pos, moveToPos);
		_unit.model.UpdatePosition(moveToPos);
		data.AppendPerform(battleData);
		if (SkillInfo.skBase.NeedGridBombPerform)
		{
			GridBombPerformData battleData2 = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
			battleData2.TimelineEvent = "bombOnGrids";
			battleData2.CreateLinePathBomb(_unit, pos, moveToPos);
			data.AppendPerform(battleData2);
		}
		if (_targets.Count > 0)
		{
			int num = Mathf.FloorToInt((float)_forcePercent * 1f / (float)_targets.Count);
			PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
			for (int i = 0; i < _targets.Count; i++)
			{
				previewUnit.RefreshAttribute(_unit);
				previewUnit.SetAttribute(AttributeType.ForcePercent, num);
				previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += _addDestroy;
				previewUnit.IgnoreDodge = true;
				if (SkillInfo.Lv == 4)
				{
					previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
				}
				string timelineEvent = string.Empty;
				if (i == 0)
				{
					timelineEvent = "damage";
				}
				DamageCheck.GetSkillDamageData(data, _unit, _targets.get_Item(i), 1, isAoe: false, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, GridVector.INVALID);
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void OnBeforeSearchTarget(int eventId, IParam param)
	{
		BeforeSearchPararm beforeSearchPararm = param as BeforeSearchPararm;
		if (beforeSearchPararm.Attacker.dynamicId == _unit.model.dynamicId && beforeSearchPararm.SkillId == SkillInfo.skBase.ID)
		{
			beforeSearchPararm.IgnoreHide = true;
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(57, OnBeforeSearchTarget, this);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
