using System.Collections.Generic;

public class Skill45137 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 4);
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.victimDynamicId == _unit.model.dynamicId)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.casterDynamicId);
			List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(unitCtrl.model.unitForce, exceptBlock: true);
			for (int i = 0; i < allAliveUnitByType.Count; i++)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, allAliveUnitByType.get_Item(i), _skill.skBase.BuffData.get_Item(0));
				RawAddBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, allAliveUnitByType.get_Item(i), _skill.skBase.BuffData.get_Item(2));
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
		_skillEventListener.RawRemoveListener(performData, 4);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
