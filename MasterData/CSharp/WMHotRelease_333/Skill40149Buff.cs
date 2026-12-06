using System.Collections.Generic;
using UnityEngine;

public class Skill40149Buff : PassiveSkillCtrl, IDefenseAreaSkill
{
	private int _addDefensePercent = 50;

	private int _statusId = 85;

	private SkillFlag _ignoreAreaLimit;

	private BuffHalo _buffHalo;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addDefensePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(unit, CheckEnterUnit, Enter, Leave);
		_ignoreAreaLimit = SkillComponentManager.Inst.GetComponent<SkillFlag>();
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(_unit.model.unitForce, exceptBlock: true);
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitByType.get_Item(i);
			if (UnitForcesManager.Inst.IsFriend(_unit.model.unitForce, baseUnitCtrl.model.unitForce) && (baseUnitCtrl.model.DefenceArea == DefenceArea.XiBoLiYa || _ignoreAreaLimit.GetFlag()))
			{
				RawAddBuffCommand.CreateAndExcute(performData, _unit, baseUnitCtrl, _skill.skBase.BuffData.get_Item(0));
			}
		}
	}

	private void OnStatusAdd(int eventId, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _statusId && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			_buffHalo.Excute(onStatusAddParam.PerformData);
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _statusId && !(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			_buffHalo.Disable(onStatusEndParam.PerformData);
		}
	}

	private bool CheckEnterUnit(BaseUnitCtrl target, GridVector targetPos)
	{
		if (UnitForcesManager.Inst.IsEnemy(_unit.model.unitForce, target.model.unitForce) || !target.model.ArmyTypes.Contains(ArmyType.Land) || _unit.model.pos.ManhattanDistanceTo(targetPos) > 2)
		{
			return false;
		}
		return true;
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		int changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.Defense) * _addDefensePercent) * 0.01f);
		RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.Defense, changeValue);
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		int changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.Defense) * _addDefensePercent) * 0.01f);
		RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, target, AttributeType.Defense, changeValue);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusId))
		{
			_buffHalo.Disable(performData);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusId))
		{
			_buffHalo.Excute(performData);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
	}

	public override void Clear()
	{
		base.Clear();
		_buffHalo.Clear();
		_skillEventListener.Clear();
		_ignoreAreaLimit.Clear();
	}

	public void UnlockLimit()
	{
		_ignoreAreaLimit.SetFlag(flag: true);
	}

	public void UnlockLimitInBattle(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: true);
	}

	public void RevertLimit(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: false);
	}
}
