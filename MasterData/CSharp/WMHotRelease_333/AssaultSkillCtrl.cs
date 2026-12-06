using System.Collections.Generic;
using UnityEngine;

public class AssaultSkillCtrl : ActiveSkillCtrl
{
	protected GridVector _moveToPos;

	protected GridVector _desPos;

	protected List<BaseUnitCtrl> _targets = new List<BaseUnitCtrl>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		if (MapCtrl.inst.mapData.battleMode == BattleMode.AdvancedWars)
		{
			_moveToPos = _unit.model.pos;
			_desPos = _unit.model.pos;
		}
	}

	public void SetMoveToPos(GridVector pos)
	{
		_moveToPos = pos;
	}

	public void SetDesPos(GridVector pos)
	{
		_desPos = pos;
	}

	protected void SetTargets(List<BaseUnitCtrl> targets)
	{
		_targets.Clear();
		_targets.AddRange(targets);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		SetTargets(targets);
		GetAssaultPerform(data);
	}

	protected virtual void GetAssaultPerform(PerformData data)
	{
		GetPhases(data, _targets, null);
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl baseUnitCtrl = ((_targets == null || _targets.Count <= 0) ? null : _targets.get_Item(0));
		PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, skillPerform, damageType);
		FaceTo faceTo = ((baseUnitCtrl.model.pos.x < _unit.model.pos.x) ? FaceTo.Left : FaceTo.Right);
		FaceToData.RawForceFaceTo(data, _unit, faceTo);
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
		if (_targets.Count == 0)
		{
			RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
			return;
		}
		if (_skillLogicDic.Count > 0)
		{
			string text = "0";
			do
			{
				text = _skillLogicDic.get_Item(text).CreatePerform(data, _targets, null);
			}
			while (!(text == "-1") && CheckNextPerformId(text));
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected new bool CheckNextPerformId(string performId)
	{
		string[] nextPerform = _skillLogicDic.get_Item(performId).PerformData.NextPerform;
		for (int i = 0; i < nextPerform.Length; i++)
		{
			if (nextPerform[i] == performId)
			{
				Debug.LogError("严重错误：技能" + SkillInfo.ID + "的perform_info配置错误，nextperform id不能配置和当前一样");
				return false;
			}
		}
		return true;
	}
}
