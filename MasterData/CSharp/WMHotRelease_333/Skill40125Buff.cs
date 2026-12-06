using System.Collections.Generic;

public class Skill40125Buff : PassiveSkillCtrl
{
	private int _cd;

	private SkillCounter _cdCounter;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_cd = int.Parse(_skill.skBase.SkillParameter[0]);
		_cdCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
		_skillEventListener.RawAddListener(performData, 0);
	}

	private void OnBattleRound(int id, IParam param)
	{
		if (_cdCounter.GetCounterTimes() > 0)
		{
			BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
			_cdCounter.RawChangeCount(battleRoundEvtParam.PerformData, isSet: false, -1);
		}
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId && battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack && _cdCounter.GetCounterTimes() <= 0 && !GetEnemyAttackRange(battleUnitActEndAddBuff.ProcessAttacker.model.pos))
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
			_cdCounter.RawChangeCount(battleUnitActEndAddBuff.PerformData, isSet: true, _cd);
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
		_skillEventListener.RawRemoveListener(performData, 85);
		_skillEventListener.RawRemoveListener(performData, 0);
	}

	public override void Clear()
	{
		base.Clear();
		_cdCounter.Clear();
		_skillEventListener.Clear();
	}

	private bool GetEnemyAttackRange(GridVector targetPos)
	{
		Dictionary<int, GridVector> dictionary = new Dictionary<int, GridVector>();
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.enemyUnitForces, exceptBlock: true);
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			BaseUnitModel model = allAliveUnitByType.get_Item(i).model;
			model.RefreshAllWalkAndAttackPos();
			List<GridVector> list = new List<GridVector>();
			list.AddRange(model.curAllAttackablePosOffset);
			GridVector pos = allAliveUnitByType.get_Item(i).model.pos;
			for (int j = 0; j < list.Count; j++)
			{
				GridVector gridVector = list.get_Item(j) + pos;
				dictionary.set_Item(gridVector.ToInt(), gridVector);
			}
		}
		foreach (KeyValuePair<int, GridVector> item in dictionary)
		{
			if (item.Value.ManhattanDistanceTo(targetPos) <= 0)
			{
				return true;
			}
		}
		return false;
	}
}
