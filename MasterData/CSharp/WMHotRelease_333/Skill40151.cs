using System.Collections.Generic;

public class Skill40151 : PassiveSkillCtrl, IDefenseAreaSkill
{
	private int _checkBuff = 317;

	private SkillEventListener _skillEventListener;

	private SkillFlag _ignoreAreaLimit;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(132, OnGridStatusEnd, this);
		_ignoreAreaLimit = SkillComponentManager.Inst.GetComponent<SkillFlag>();
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 132);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
		List<BaseUnitCtrl> allAliveUnitByTypeWithoutSelf = UnitManager.Inst.GetAllAliveUnitByTypeWithoutSelf(_unit.model.unitForce, _unit.model.dynamicId);
		for (int i = 0; i < allAliveUnitByTypeWithoutSelf.Count; i++)
		{
			if (_ignoreAreaLimit.GetFlag() || allAliveUnitByTypeWithoutSelf.get_Item(i).model.DefenceArea == DefenceArea.YaPingLing)
			{
				RawAddBuffCommand.CreateAndExcute(performData, _unit, allAliveUnitByTypeWithoutSelf.get_Item(i), _skill.skBase.BuffData.get_Item(1));
			}
		}
	}

	private void OnGridStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _checkBuff && onStatusEndParam.StatusAttackerId == _unit.model.dynamicId)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(onStatusEndParam.GridTarget.curUnit.dynamicId);
			if (!(unitCtrl == null) && UnitForcesManager.Inst.IsPlayerFriend(unitCtrl.model.unitForce))
			{
				RawAddBuffCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 132);
	}

	public override void Clear()
	{
		base.Clear();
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
