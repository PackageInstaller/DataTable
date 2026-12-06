using System.Collections.Generic;

public class Skill45032Buff : PassiveSkillCtrl
{
	private int _round;

	private int _distance;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 0);
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (_round == 0)
		{
			RawAddBuffCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
			List<BaseUnitCtrl> allAliveUnitInCorps = UnitManager.Inst.GetAllAliveUnitInCorps(_unit.model.unitForcesData);
			for (int i = 0; i < allAliveUnitInCorps.Count; i++)
			{
				BaseUnitCtrl baseUnitCtrl = allAliveUnitInCorps.get_Item(i);
				if (baseUnitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && _unit.model.pos.ManhattanDistanceTo(baseUnitCtrl.model.pos) <= _distance)
				{
					RawAddBuffCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, baseUnitCtrl, _skill.skBase.BuffData.get_Item(1));
				}
			}
			RawAddBuffCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
			_round = int.Parse(_skill.skBase.SkillParameter[0]);
		}
		else
		{
			_round--;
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
		_skillEventListener.RawRemoveListener(performData, 0);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
