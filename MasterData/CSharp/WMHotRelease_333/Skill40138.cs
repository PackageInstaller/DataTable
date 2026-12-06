using System.Collections.Generic;

public class Skill40138 : PassiveSkillCtrl, IDefenseAreaSkill
{
	private int _statusId = -1;

	private SkillEventListener _skillEventListener;

	private SkillFlag _ignoreAreaLimit;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(8, OnUnitEntry, this);
		_statusId = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_ignoreAreaLimit = SkillComponentManager.Inst.GetComponent<SkillFlag>();
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(_unit.model.unitForce);
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			if ((allAliveUnitByType.get_Item(i).model.DefenceArea == DefenceArea.PuLuShi || _ignoreAreaLimit.GetFlag()) && allAliveUnitByType.get_Item(i).model.ArmyTypes.Contains(ArmyType.Land))
			{
				RawAddBuffCommand.CreateAndExcute(performData, _unit, allAliveUnitByType.get_Item(i), _skill.skBase.BuffData.get_Item(0));
			}
		}
		_skillEventListener.RawAddListener(performData, 8);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnUnitEntry(int eventId, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId);
		if ((unitCtrl.model.DefenceArea == DefenceArea.PuLuShi || _ignoreAreaLimit.GetFlag()) && _unit.model.unitForce == unitCtrl.model.unitForce && unitCtrl.model.ArmyTypes.Contains(ArmyType.Land))
		{
			RawAddBuffCommand.CreateAndExcute(battleRoleEnterEvtParam.PerformData, _unit, unitCtrl, _skill.skBase.BuffData.get_Item(0));
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId && _unit.BuffContainer.CheckHadBuff(_statusId))
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, MapGridLayout.inst.GetByPos(_unit.model.pos), _skill.skBase.BuffData.get_Item(1));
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
		_skillEventListener.RawRemoveListener(performData, 8);
		_skillEventListener.RawRemoveListener(performData, 85);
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
