using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class RoundManager : IUndo
{
	public const int LEAST_ROUND_DURATION_ONE_STAGE = 3;

	private int _newStageRoundMark;

	private UnitForcesData _noneForcesData;

	private int _curFactionTurnIndex = -1;

	private List<UnitForcesData> _unitForcesDatas = new List<UnitForcesData>();

	private bool _isNeedSwitchStage;

	private List<StageSwichConditionData>[] _stageSwitchConditions;

	private List<StageSwichConditionData> _allStageSwitchConditions;

	public bool hasReset;

	private List<Dictionary<string, object>> _record = new List<Dictionary<string, object>>();

	public static RoundManager inst => MapCtrl.inst.roundManager;

	public UnitForcesData CurCorpsTurn { get; private set; }

	public int CurRound { get; private set; }

	public int MaxRound { get; private set; }

	public int CurStage { get; private set; }

	public int MaxStage { get; private set; }

	public bool IsPlayerTurn
	{
		[CompilerGenerated]
		get
		{
			return CurCorpsTurn == UnitForcesManager.Inst.playerForcesData;
		}
	}

	public RoundManager(MapData mapData)
	{
		UndoCtrl.inst.Add(this, UndoPriority.High);
		MaxRound = mapData.maxRound;
		CurRound = 0;
		CurStage = 1;
		_noneForcesData = UnitForcesData.GetNoneData();
		List<UnitForcesData> unitForcesDatas = UnitForcesManager.Inst.unitForcesDatas;
		for (int i = 0; i < unitForcesDatas.Count; i++)
		{
			if (unitForcesDatas.get_Item(i).unitCtrlType != UnitCtrlType.None)
			{
				_unitForcesDatas.Add(unitForcesDatas.get_Item(i));
			}
		}
		_unitForcesDatas.Sort((UnitForcesData a, UnitForcesData b) => (a.turnIndex > b.turnIndex) ? 1 : ((a.turnIndex < b.turnIndex) ? (-1) : 0));
		_unitForcesDatas.Insert(0, _noneForcesData);
		CurCorpsTurn = _unitForcesDatas.get_Item(0);
		_curFactionTurnIndex = 0;
	}

	public void ModifyMaxRound(int round)
	{
		MaxRound = round;
	}

	public void ResetCurRound()
	{
		CurRound = 0;
		hasReset = true;
	}

	public UnitForcesData GetNextFaction()
	{
		return _unitForcesDatas.get_Item((_curFactionTurnIndex + 1) % _unitForcesDatas.Count);
	}

	public bool IsInLastTurn()
	{
		return CurCorpsTurn.forces == UnitForces.None;
	}

	public void SetNextTurn()
	{
		_curFactionTurnIndex = (_curFactionTurnIndex + 1) % _unitForcesDatas.Count;
		CurCorpsTurn = _unitForcesDatas.get_Item(_curFactionTurnIndex);
		if (EditorDebug.NeedShowLog())
		{
			LogState("切换行动方 -> 军团" + CurCorpsTurn?.corpsIndex);
		}
	}

	public void SetNextRound()
	{
		CurRound++;
		if (EditorDebug.NeedShowLog())
		{
			LogState("切换回合 -> " + CurRound);
		}
		_newStageRoundMark++;
		CheckStageConditionWhenSwitchRound();
	}

	public void SetRound(int round)
	{
		CurRound = round;
		if (EditorDebug.NeedShowLog())
		{
			LogState("切换回合 -> " + CurRound);
		}
		_newStageRoundMark = round;
		CheckStageConditionWhenSwitchRound();
	}

	public bool NextStage()
	{
		CurStage++;
		_newStageRoundMark = 0;
		bool flag = CurStage == MaxStage;
		BattleEventParam.BattleStageParam.currentStage = CurStage;
		BattleEventSystem.Inst.DispatchEvent(11, BattleEventParam.BattleStageParam);
		if (EditorDebug.NeedShowLog())
		{
			LogState("切换阶段 -> " + CurStage);
		}
		if (flag)
		{
			_isNeedSwitchStage = false;
		}
		return flag;
	}

	public void LogState(string log)
	{
		if (!(MapCtrl.inst == null))
		{
			LogStackManager.Log(MapCtrl.inst.gameObject, LogType.Round, log);
		}
	}

	private void CheckCurStageConditionIsOK()
	{
		int num = CurStage - 1;
		for (int i = 0; i < _stageSwitchConditions[num].Count; i++)
		{
			if (!_stageSwitchConditions[num].get_Item(i).isOK)
			{
				return;
			}
		}
		if (CurStage == 1)
		{
			NextStage();
		}
		else if (_newStageRoundMark >= 3)
		{
			NextStage();
		}
	}

	private void CheckStageConditionWhenSwitchRound()
	{
		if (!_isNeedSwitchStage)
		{
			return;
		}
		for (int i = 0; i < _allStageSwitchConditions.Count; i++)
		{
			if (!_allStageSwitchConditions.get_Item(i).isOK && _allStageSwitchConditions.get_Item(i).condition == StageSwitchConditionType.ReachCertainRound && CurRound == _allStageSwitchConditions.get_Item(i).reachRound)
			{
				_allStageSwitchConditions.get_Item(i).isOK = true;
			}
		}
		CheckCurStageConditionIsOK();
	}

	public void CheckStageConditionWhenSelfUnitDie(int selfSurvivalCount)
	{
		if (!_isNeedSwitchStage)
		{
			return;
		}
		for (int i = 0; i < _allStageSwitchConditions.Count; i++)
		{
			if (!_allStageSwitchConditions.get_Item(i).isOK && _allStageSwitchConditions.get_Item(i).condition == StageSwitchConditionType.SelfSurvivalCount && selfSurvivalCount <= _allStageSwitchConditions.get_Item(i).selfSurvivalCount)
			{
				_allStageSwitchConditions.get_Item(i).isOK = true;
			}
		}
		CheckCurStageConditionIsOK();
	}

	public bool WillReachSelfSurvivalWhenRetreat()
	{
		if (_allStageSwitchConditions == null)
		{
			return false;
		}
		for (int i = 0; i < _allStageSwitchConditions.Count; i++)
		{
			if (_allStageSwitchConditions.get_Item(i).condition == StageSwitchConditionType.SelfSurvivalCount)
			{
				int count = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces).Count;
				if (!_allStageSwitchConditions.get_Item(i).isOK && count - 1 <= _allStageSwitchConditions.get_Item(i).selfSurvivalCount)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void CheckStageConditionWhenEnemyUnitDie(int enemySurvivalCount)
	{
		if (!_isNeedSwitchStage)
		{
			return;
		}
		for (int i = 0; i < _allStageSwitchConditions.Count; i++)
		{
			if (!_allStageSwitchConditions.get_Item(i).isOK && _allStageSwitchConditions.get_Item(i).condition == StageSwitchConditionType.EnemySurvivalCount && enemySurvivalCount <= _allStageSwitchConditions.get_Item(i).enemySurvivalCount)
			{
				_allStageSwitchConditions.get_Item(i).isOK = true;
			}
		}
		CheckCurStageConditionIsOK();
	}

	public void CheckStageConditionWhenUnitEntry(int unitId)
	{
	}

	public void CheckStageConditionWhenUnitDie(BaseUnitModel model)
	{
		if (!_isNeedSwitchStage)
		{
			return;
		}
		for (int i = 0; i < _allStageSwitchConditions.Count; i++)
		{
			if (!_allStageSwitchConditions.get_Item(i).isOK && _allStageSwitchConditions.get_Item(i).condition == StageSwitchConditionType.CertainUnitDie && model.cardId == _allStageSwitchConditions.get_Item(i).unitId)
			{
				_allStageSwitchConditions.get_Item(i).isOK = true;
			}
		}
		CheckCurStageConditionIsOK();
	}

	public void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _record.Undo();
		CurRound = int.Parse(dictionary.get_Item("round").ToString());
		MaxRound = int.Parse(dictionary.get_Item("maxRound").ToString());
		hasReset = dictionary.get_Item("hasReset").ToString() == "1";
	}

	public void Record()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("round", CurRound.ToString());
		dictionary.Add("maxRound", MaxRound.ToString());
		dictionary.Add("hasReset", hasReset ? 1 : 0);
		Dictionary<string, object> data = dictionary;
		_record.Record(data);
	}
}
