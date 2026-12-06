using UnityEngine;

public class Skill40162 : PassiveSkillCtrl
{
	private int _repairPercent = 30;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_repairPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(10, OnBattleTurnBegin, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 10);
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn == _unit.model.unitForcesData.forces && MapGridLayout.inst.dx58Range.ContainsGridVector(_unit.model.pos))
		{
			int value = Mathf.FloorToInt((float)((int)_unit.model.MaxHp * _repairPercent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, _unit, value, onlyArmor: false);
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
		_skillEventListener.RawRemoveListener(performData, 10);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
