using System.Collections.Generic;
using UnityEngine;

public class Skill10170 : AssaultSkillCtrl, ITrigger
{
	private const int _targetStatusId = 518;

	private int _addRange = 1;

	private int _setSkillReadyCount = 3;

	private bool _isAdd;

	private int _forcePercent;

	private List<int> _record = new List<int>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		BattleEventSystem.Inst.AddEventListener(67, OnStatusAdd, this);
		BattleEventSystem.Inst.AddEventListener(68, OnStatusEnd, this);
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
				bool flag = DamageHelper.IsDodge(previewUnit);
				if (_isAdd && !flag && !previewUnit.IsImmune)
				{
					num++;
				}
			}
			if (num >= _setSkillReadyCount)
			{
				ChangeActiveSkillCDData.RawSetActiveSkillReady(data, _unit, SkillInfo.ID);
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId && onStatusAddParam.StatusId == 518)
		{
			RawTriggerCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, null, finishOnTrigger: false);
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId && onStatusEndParam.StatusId == 518)
		{
			RawTriggerCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 1, null, finishOnTrigger: false);
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			ChangeSkillRange(_addRange);
			_isAdd = true;
		}
		else
		{
			ChangeSkillRange(-_addRange);
			_isAdd = false;
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(67, OnStatusAdd, this);
		BattleEventSystem.Inst.RemoveEventListener(68, OnStatusEnd, this);
		if (_isAdd)
		{
			ChangeSkillRange(-_addRange);
		}
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _record.Undo();
		if (num != -1)
		{
			bool flag = num == 1;
			if (flag != _isAdd)
			{
				ChangeSkillRange((!_isAdd) ? (-_addRange) : _addRange);
				_isAdd = flag;
			}
		}
	}

	public override void Record()
	{
		base.Record();
		_record.Record(_isAdd ? 1 : 0);
	}
}
