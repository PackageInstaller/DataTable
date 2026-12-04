using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class BattleConditionController : TController
{
	private BattlePlayController _playCtrl;

	private IBattleCondition _successCondition;

	private IBattleCondition _monsterStageCondition;

	private EBattleConditionResult _blockResult;

	private Predicate<Unit> _unitAlive;

	private const EBattleConditionResult ConditionBlockMask = EBattleConditionResult.RedSuccess | EBattleConditionResult.BlueSuccess | EBattleConditionResult.NextWave | EBattleConditionResult.NextStage;

	private readonly Dictionary<int, List<(IBattleCondition, int)>> _bubbleCondition = new Dictionary<int, List<(IBattleCondition, int)>>();

	private readonly Dictionary<int, List<(IBattleCondition, IReadOnlyList<int>)>> _skillOrderCondition = new Dictionary<int, List<(IBattleCondition, IReadOnlyList<int>)>>();

	public bool prepareEnd
	{
		get
		{
			if ((_blockResult & EBattleConditionResult.BlueSuccess) == 0)
			{
				if (!_playCtrl.isChangingStage && !_playCtrl.isChangingWave && (_blockResult & (EBattleConditionResult.NextWave | EBattleConditionResult.NextStage)) == 0)
				{
					return (_blockResult & EBattleConditionResult.RedSuccess) != 0;
				}
				return false;
			}
			return true;
		}
	}

	public void Initialize(BattlePlayController controller)
	{
		_playCtrl = controller;
		_unitAlive = (Unit unit) => !unit.IsDead() && !unit.IsTotem();
	}

	public void TryCheckGlobalCondition(EBattleCheckType checkType)
	{
		TryCheckCondition(checkType, null);
	}

	public void TryCheckCondition(EBattleCheckType checkType, Unit unit, object param1 = null, object param2 = null)
	{
		CheckCondition(checkType, unit, param1, param2, out var result);
		_blockResult |= result & (EBattleConditionResult.RedSuccess | EBattleConditionResult.BlueSuccess | EBattleConditionResult.NextWave | EBattleConditionResult.NextStage);
	}

	public bool TryClearBlockResult(out EBattleConditionResult result)
	{
		result = _blockResult;
		_blockResult = EBattleConditionResult.None;
		return result != EBattleConditionResult.None;
	}

	private void CheckCondition(EBattleCheckType checkType, Unit unit, object param1, object param2, out EBattleConditionResult result)
	{
		result = EBattleConditionResult.None;
		CheckConditionWithoutBlock(checkType, unit, param1, param2, ref result);
		if (CheckFailure(checkType))
		{
			result = EBattleConditionResult.BlueSuccess;
		}
		else if (CheckMonsterStage(checkType))
		{
			result = EBattleConditionResult.NextStage;
		}
		else
		{
			CheckBattleResult(checkType, ref result);
		}
	}

	public EBattleConditionResult RecheckSuccessAfterTeamChange()
	{
		EBattleConditionResult result = EBattleConditionResult.None;
		EBattleCheckType checkType = EBattleCheckType.RoundEnd | (_successCondition?.checkType ?? EBattleCheckType.None);
		if (CheckFailure(checkType))
		{
			return EBattleConditionResult.BlueSuccess;
		}
		CheckBattleResult(checkType, ref result);
		return result & (EBattleConditionResult.RedSuccess | EBattleConditionResult.BlueSuccess);
	}

	private bool CheckFailure(EBattleCheckType checkType)
	{
		if (_playCtrl.realRound > _playCtrl.maxRound)
		{
			return true;
		}
		if ((checkType & EBattleCheckType.RoundEnd) > EBattleCheckType.None && _playCtrl.realRound == _playCtrl.maxRound)
		{
			return true;
		}
		if (_playCtrl.teamCtrl.teams.TryGetValue(0, out var value) && value.subtitute == null)
		{
			return !value.units.Exists(_unitAlive);
		}
		return false;
	}

	private void CheckBattleResult(EBattleCheckType checkType, ref EBattleConditionResult result)
	{
		bool flag = CheckSuccess(checkType);
		bool flag2 = _playCtrl.teamCtrl.teams.TryGetValue(1, out var value) && !value.units.Exists(_unitAlive);
		if (flag2 && _playCtrl.teamCtrl.monsterQueue.Count > 0)
		{
			result = EBattleConditionResult.NextWave;
		}
		else if (flag)
		{
			result = EBattleConditionResult.RedSuccess;
		}
		else if (flag2)
		{
			result = EBattleConditionResult.RedSuccess;
		}
	}

	private void CheckConditionWithoutBlock(EBattleCheckType checkType, Unit unit, object param1, object param2, ref EBattleConditionResult result)
	{
		if (unit != null && CheckBubble(checkType, unit, param1, param2, out var bubbleCid))
		{
			result |= EBattleConditionResult.Bubble;
			if (bubbleCid > 0)
			{
				_playCtrl.resultCtrl.Add(BattleUpdateFactory.CreateBubble(unit, bubbleCid));
			}
		}
		if (unit != null && CheckSkillOrder(checkType, unit, param1, param2, out var skillOrder))
		{
			result |= EBattleConditionResult.ChangeSkillOrder;
			if (skillOrder != null)
			{
				unit.GetComponent<SkillComponent>(ETComponentType.SkillComponent).SetSkillOrder(skillOrder);
			}
		}
	}

	public void SetSuccessCond(int cid)
	{
		CfgBattleCondition cfgBattleCondition = TableCenter.battleCondition.Get(cid);
		if (cfgBattleCondition != null)
		{
			_successCondition = BattleConditionFactory.Create((EBattleConditionType)cfgBattleCondition.Type, cfgBattleCondition.Param);
		}
		else
		{
			LogicLog.LogError("创建战斗胜利条件失败，未找到条件配置");
		}
	}

	public void SetMonsterStageCond(int cid)
	{
		CfgBattleCondition cfgBattleCondition = TableCenter.battleCondition.Get(cid);
		if (cfgBattleCondition != null)
		{
			_monsterStageCondition = BattleConditionFactory.Create((EBattleConditionType)cfgBattleCondition.Type, cfgBattleCondition.Param);
		}
		else
		{
			LogicLog.LogError("创建战斗怪物阶段条件失败，未找到条件配置");
		}
	}

	public void ClearMonsterStageCond()
	{
		_monsterStageCondition = null;
	}

	public bool CheckSuccess(EBattleCheckType checkType)
	{
		return _successCondition?.Check(_playCtrl.battle, null, checkType, null, null) ?? false;
	}

	public bool CheckMonsterStage(EBattleCheckType checkType)
	{
		if (_monsterStageCondition != null)
		{
			return _monsterStageCondition.Check(_playCtrl.battle, null, checkType, null, null);
		}
		return false;
	}

	public void AddBubbleCondition(Unit unit, int bubbleCid)
	{
		if (!_bubbleCondition.TryGetValue(unit.guid, out var value))
		{
			value = new List<(IBattleCondition, int)>();
			_bubbleCondition.set_Item(unit.guid, value);
		}
		int num = TableCenter.battleBubble.Get(bubbleCid)?.BattleConditionID ?? 0;
		if (num > 0)
		{
			CfgBattleCondition cfgBattleCondition = TableCenter.battleCondition.Get(num);
			if (cfgBattleCondition != null)
			{
				IBattleCondition item = BattleConditionFactory.Create((EBattleConditionType)cfgBattleCondition.Type, cfgBattleCondition.Param);
				value.Add((item, bubbleCid));
			}
			else
			{
				LogicLog.LogError("创建战斗气泡条件失败，未找到条件配置");
			}
		}
	}

	public void AddCheckOrderCondition(Unit unit, int conditionCid, IReadOnlyList<int> skillOrder)
	{
		if (!_skillOrderCondition.TryGetValue(unit.guid, out var value))
		{
			value = new List<(IBattleCondition, IReadOnlyList<int>)>();
			_skillOrderCondition.set_Item(unit.guid, value);
		}
		CfgBattleCondition cfgBattleCondition = TableCenter.battleCondition.Get(conditionCid);
		if (cfgBattleCondition != null)
		{
			IBattleCondition item = BattleConditionFactory.Create((EBattleConditionType)cfgBattleCondition.Type, cfgBattleCondition.Param);
			value.Add((item, skillOrder));
		}
		else
		{
			LogicLog.LogError("创建战斗检查顺序条件失败，未找到条件配置");
		}
	}

	public bool CheckBubble(EBattleCheckType checkType, Unit unit, object param1, object param2, out int bubbleCid)
	{
		if (_bubbleCondition.TryGetValue(unit.guid, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).Item1.Check(unit.battle, unit, checkType, param1, param2))
				{
					bubbleCid = value.get_Item(i).Item2;
					return true;
				}
			}
		}
		bubbleCid = 0;
		return false;
	}

	public bool CheckSkillOrder(EBattleCheckType checkType, Unit unit, object param1, object param2, out IReadOnlyList<int> skillOrder)
	{
		if (_skillOrderCondition.TryGetValue(unit.guid, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).Item1.Check(unit.battle, unit, checkType, param1, param2))
				{
					skillOrder = value.get_Item(i).Item2;
					return true;
				}
			}
		}
		skillOrder = null;
		return false;
	}

	public void OnUnitRemoved(Unit unit)
	{
		_bubbleCondition.Remove(unit.guid);
		_skillOrderCondition.Remove(unit.guid);
	}

	protected override void OnDispose()
	{
		_blockResult = EBattleConditionResult.None;
		_unitAlive = null;
		_successCondition = null;
		_monsterStageCondition = null;
		_playCtrl = null;
		_bubbleCondition.Clear();
		_skillOrderCondition.Clear();
	}
}
