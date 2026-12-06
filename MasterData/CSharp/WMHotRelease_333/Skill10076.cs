using System.Collections.Generic;

public class Skill10076 : AssaultSkillCtrl, ITrigger
{
	private int _addRange = 1;

	private bool _isAdd;

	private List<int> _statusId = new List<int> { 216, 217, 218, 348, 349 };

	private List<int> _record = new List<int>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		BattleEventSystem.Inst.AddEventListener(67, OnStatusAdd, this);
		BattleEventSystem.Inst.AddEventListener(68, OnStatusEnd, this);
	}

	protected override void GetAssaultPerform(PerformData data)
	{
		GetPhases(data, _targets, null);
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl baseUnitCtrl = ((_targets == null || _targets.Count <= 0) ? null : _targets.get_Item(0));
		PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, skillPerform, damageType);
		FaceTo faceTo = ((baseUnitCtrl.model.pos.x < _unit.model.pos.x) ? FaceTo.Left : FaceTo.Right);
		FaceToData.RawForceFaceTo(data, _unit, faceTo);
		_phaseList.Clear();
		int num = -1;
		if (_targets.Count > 0)
		{
			num = data.GetPerformListCount();
			if (_skillLogicDic.Count > 0)
			{
				string text = "0";
				do
				{
					text = _skillLogicDic.get_Item(text).CreatePerform(data, _targets, null);
				}
				while (!(text == "-1") && CheckNextPerformId(text));
			}
		}
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		GridVector pos = _unit.model.pos;
		GridVector moveToPos = _moveToPos;
		battleData.SetMovePos(pos, moveToPos);
		_unit.model.UpdatePosition(moveToPos);
		if (num != -1)
		{
			data.InsertPerform(battleData, num);
			num++;
		}
		else
		{
			data.AppendPerform(battleData);
		}
		if (SkillInfo.skBase.NeedGridBombPerform)
		{
			GridBombPerformData battleData2 = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
			battleData2.TimelineEvent = "bombOnGrids";
			battleData2.CreateLinePathBomb(_unit, pos, moveToPos);
			if (num != -1)
			{
				data.InsertPerform(battleData2, num);
			}
			else
			{
				data.AppendPerform(battleData2);
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId && _statusId.Contains(onStatusAddParam.StatusId))
		{
			RawTriggerCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, null, finishOnTrigger: false);
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId && _statusId.Contains(onStatusEndParam.StatusId))
		{
			RawTriggerCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 1, null, finishOnTrigger: false);
		}
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
		if (!_isAdd)
		{
			return;
		}
		for (int i = 0; i < targets.Count; i++)
		{
			int dynamicId = targets.get_Item(i).model.dynamicId;
			if (data.PreviewUnits.get_Item(dynamicId).ArmorAndHp <= 0)
			{
				List<StatusData> buffData = SkillInfo.skBase.BuffData;
				StatusData buff = buffData.get_Item(0);
				AddBuffCommand(data, _unit, _unit, buff);
				break;
			}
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
