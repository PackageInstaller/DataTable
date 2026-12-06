using System;

public class Skill45284 : PassiveSkillCtrl
{
	private int _changeBuffRound = 2;

	private int _needSummonAliveUnitCount = 4;

	private int _summonCardId = 10150;

	private int _summonCount = 2;

	private int _forbidSummonStatusId = 513;

	private SkillFlag _addBuff2Flag;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_changeBuffRound = int.Parse(skill.skBase.SkillParameter[0]);
		_needSummonAliveUnitCount = int.Parse(skill.skBase.SkillParameter[1]);
		_summonCardId = int.Parse(skill.skBase.SkillParameter[2]);
		_summonCount = int.Parse(skill.skBase.SkillParameter[3]);
		_forbidSummonStatusId = int.Parse(skill.skBase.SkillParameter[4]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(88, OnBeforeChangeRound, this);
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_skillEventListener.AddEventInfo(10, OnBattleTurnBegin, this);
		_skillEventListener.AddEventInfo(8, OnRoleEnter, this);
		_addBuff2Flag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_addBuff2Flag.SetFlag(flag: false);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 88);
		_skillEventListener.RawAddListener(performData, 0);
		_skillEventListener.RawAddListener(performData, 10);
		_skillEventListener.RawAddListener(performData, 8);
	}

	private void OnBeforeChangeRound(int id, IParam param)
	{
		BeforeChangeRoundParam beforeChangeRoundParam = param as BeforeChangeRoundParam;
		int num = beforeChangeRoundParam.CurrentRound + 1;
		if (num != 1)
		{
			int num2 = num % (2 * _changeBuffRound);
			if (num2 == 1)
			{
				_addBuff2Flag.RawSetFlag(beforeChangeRoundParam.PerformData, value: false);
			}
			else if (num2 == _changeBuffRound + 1)
			{
				_addBuff2Flag.RawSetFlag(beforeChangeRoundParam.PerformData, value: true);
			}
		}
	}

	private void OnBattleRound(int eventId, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (battleRoundEvtParam.currentRound == 1)
		{
			AddOrRemoveAllUnitsSpecBuff(battleRoundEvtParam.PerformData, _skill.skBase.BuffData.get_Item(0));
			return;
		}
		int num = battleRoundEvtParam.currentRound % (2 * _changeBuffRound);
		if (num == 1)
		{
			AddOrRemoveAllUnitsSpecBuff(battleRoundEvtParam.PerformData, _skill.skBase.BuffData.get_Item(1), isAdd: false);
			AddOrRemoveAllUnitsSpecBuff(battleRoundEvtParam.PerformData, _skill.skBase.BuffData.get_Item(0));
		}
		else if (num == _changeBuffRound + 1)
		{
			AddOrRemoveAllUnitsSpecBuff(battleRoundEvtParam.PerformData, _skill.skBase.BuffData.get_Item(0), isAdd: false);
			AddOrRemoveAllUnitsSpecBuff(battleRoundEvtParam.PerformData, _skill.skBase.BuffData.get_Item(1));
		}
	}

	private void AddOrRemoveAllUnitsSpecBuff(PerformData performData, StatusData statusData, bool isAdd = true)
	{
		foreach (BaseUnitCtrl allAliveUnitCtrl in UnitManager.Inst.GetAllAliveUnitCtrls(-1, exceptBlock: true))
		{
			if (isAdd)
			{
				RawAddBuffCommand.CreateAndExcute(performData, _unit, allAliveUnitCtrl, statusData);
			}
			else
			{
				RawRemoveBuffCommand.CreateAndExcute(performData, allAliveUnitCtrl, null, statusData.Id);
			}
		}
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn != _unit.model.unitForce || _unit.BuffContainer.CheckHadBuff(_forbidSummonStatusId))
		{
			return;
		}
		int num = 0;
		foreach (BaseUnitCtrl item in UnitManager.Inst.GetUnitsByCardId(_summonCardId))
		{
			if (!(item == null) && !item.model.IsDead)
			{
				num++;
			}
		}
		if (num >= _needSummonAliveUnitCount)
		{
			return;
		}
		for (int i = 0; i < _summonCount; i++)
		{
			for (int j = 2; j < 10; j++)
			{
				GridVector gridVector = ManhattanSearch(_unit.model.pos, j);
				if (gridVector != null)
				{
					RawSummonCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, gridVector, _skill.ID, _summonCardId, isMonster: true, _unit.model.Info.Elite, _unit.model.Info.level);
					break;
				}
			}
		}
	}

	private void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		RawAddBuffCommand.CreateAndExcute(battleRoleEnterEvtParam.PerformData, _unit, UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId), (!_addBuff2Flag.GetFlag()) ? _skill.skBase.BuffData.get_Item(0) : _skill.skBase.BuffData.get_Item(1));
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
		_skillEventListener.RawRemoveListener(performData, 88);
		_skillEventListener.RawRemoveListener(performData, 0);
		_skillEventListener.RawRemoveListener(performData, 10);
		_skillEventListener.RawRemoveListener(performData, 8);
		AddOrRemoveAllUnitsSpecBuff(performData, (!_addBuff2Flag.GetFlag()) ? _skill.skBase.BuffData.get_Item(0) : _skill.skBase.BuffData.get_Item(1), isAdd: false);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_addBuff2Flag.Clear();
	}

	private bool CheckPosCanMoveOrSummon(GridVector checkPos)
	{
		MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(checkPos);
		if (byPos == null)
		{
			return false;
		}
		if (byPos.hasUnit || !byPos.data.isAttackRange)
		{
			return false;
		}
		if (!byPos.data.HasEffect(GridEffect.DX01))
		{
			return false;
		}
		return true;
	}

	private GridVector ManhattanSearch(GridVector originPos, int distance)
	{
		for (int num = originPos.x + distance; num > originPos.x; num--)
		{
			for (int num2 = originPos.y; num2 > originPos.y - distance; num2--)
			{
				if (Math.Abs(num - originPos.x) + Math.Abs(num2 - originPos.y) == distance)
				{
					GridVector gridVector = new GridVector(num, num2);
					if (CheckPosCanMoveOrSummon(gridVector))
					{
						return gridVector;
					}
				}
			}
		}
		for (int num3 = originPos.x; num3 > originPos.x - distance; num3--)
		{
			for (int i = originPos.y - distance; i < originPos.y; i++)
			{
				if (Math.Abs(num3 - originPos.x) + Math.Abs(i - originPos.y) == distance)
				{
					GridVector gridVector2 = new GridVector(num3, i);
					if (CheckPosCanMoveOrSummon(gridVector2))
					{
						return gridVector2;
					}
				}
			}
		}
		for (int j = originPos.x - distance; j < originPos.x; j++)
		{
			for (int k = originPos.y; k < originPos.y + distance; k++)
			{
				if (Math.Abs(j - originPos.x) + Math.Abs(k - originPos.y) == distance)
				{
					GridVector gridVector3 = new GridVector(j, k);
					if (CheckPosCanMoveOrSummon(gridVector3))
					{
						return gridVector3;
					}
				}
			}
		}
		for (int l = originPos.x; l < originPos.x + distance; l++)
		{
			for (int num4 = originPos.y + distance; num4 > originPos.y; num4--)
			{
				if (Math.Abs(l - originPos.x) + Math.Abs(num4 - originPos.y) == distance)
				{
					GridVector gridVector4 = new GridVector(l, num4);
					if (CheckPosCanMoveOrSummon(gridVector4))
					{
						return gridVector4;
					}
				}
			}
		}
		return null;
	}
}
