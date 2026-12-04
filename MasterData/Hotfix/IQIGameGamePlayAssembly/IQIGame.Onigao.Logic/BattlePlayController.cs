using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class BattlePlayController : TController
{
	private readonly FSMSystem<EBattleState, int> _fsm = new FSMSystem<EBattleState, int>();

	private BattleStartState _startState;

	private BattleRoundStartState _roundStartState;

	private BattleRoundEndState _roundEndState;

	private BattleTurnStartState _turnStartState;

	private BattleTurnState _turnState;

	private BattleTurnEndState _turnEndState;

	private BattleEndState _endState;

	private BattleNextWave _nextWaveState;

	private BattleNextStage _nextStageState;

	public int battleSceneID;

	public int maxRound = 20;

	public int startRound;

	public int realRound;

	public int strikeTeam;

	public BattleType battleType;

	public bool skiping;

	private bool _autoBattle;

	public int guideCid;

	public readonly List<int> killMonsters = new List<int>();

	public Battle battle { get; private set; }

	public bool isChangingStage => _fsm.currentStateId == EBattleState.NextStage;

	public bool isChangingWave => _fsm.currentStateId == EBattleState.NextWave;

	public BattleTriggerController triggerCtrl { get; private set; }

	public BattleUnitController unitCtrl { get; private set; }

	public BattleTeamController teamCtrl { get; private set; }

	public BattleTurnQueueController queueCtrl { get; private set; }

	public BattleTurnController turnCtrl { get; private set; }

	public BattleUpdateResultContrller resultCtrl { get; private set; }

	public BattleCollisionController collisionCtrl { get; private set; }

	public BattleHaloController haloCtrl { get; private set; }

	public BattleAIController aiCtrl { get; private set; }

	public BattleMapController mapCtrl { get; private set; }

	public BattleConditionController condCtrl { get; private set; }

	public int roundNum => realRound;

	public void Initialize(Battle battle, CreateBattlePOD enterPOD)
	{
		this.battle = battle;
		triggerCtrl = new BattleTriggerController();
		AddSubController(triggerCtrl);
		unitCtrl = new BattleUnitController();
		AddSubController(unitCtrl);
		teamCtrl = new BattleTeamController();
		AddSubController(teamCtrl);
		queueCtrl = new BattleTurnQueueController();
		AddSubController(queueCtrl);
		turnCtrl = new BattleTurnController();
		AddSubController(turnCtrl);
		resultCtrl = new BattleUpdateResultContrller();
		AddSubController(resultCtrl);
		collisionCtrl = new BattleCollisionController();
		AddSubController(collisionCtrl);
		haloCtrl = new BattleHaloController();
		AddSubController(haloCtrl);
		aiCtrl = new BattleAIController();
		AddSubController(aiCtrl);
		mapCtrl = new BattleMapController();
		AddSubController(mapCtrl);
		condCtrl = new BattleConditionController();
		AddSubController(condCtrl);
		_startState = new BattleStartState(this);
		_fsm.AddState(_startState);
		_roundStartState = new BattleRoundStartState(this);
		_fsm.AddState(_roundStartState);
		_roundEndState = new BattleRoundEndState(this);
		_fsm.AddState(_roundEndState);
		_turnStartState = new BattleTurnStartState(this);
		_fsm.AddState(_turnStartState);
		_turnState = new BattleTurnState(this);
		_fsm.AddState(_turnState);
		_turnEndState = new BattleTurnEndState(this);
		_fsm.AddState(_turnEndState);
		_endState = new BattleEndState(this);
		_fsm.AddState(_endState);
		_nextWaveState = new BattleNextWave(this);
		_fsm.AddState(_nextWaveState);
		_nextStageState = new BattleNextStage(this);
		_fsm.AddState(_nextStageState);
		battleSceneID = enterPOD.battleScene;
		battleType = enterPOD.battleType;
		if (enterPOD.maxRound > 0)
		{
			maxRound = enterPOD.maxRound;
		}
		mapCtrl.Initialize(this, battleSceneID);
		collisionCtrl.Initialize(battleSceneID);
		haloCtrl.Initialize(this);
		aiCtrl.Initialize(this);
		condCtrl.Initialize(this);
		turnCtrl.Initialize(this);
		unitCtrl.Initialize(this);
		teamCtrl.Initialize(this);
		queueCtrl.Initialize(this);
		strikeTeam = (int)enterPOD.strikeTeam;
		realRound = ((strikeTeam >= 0) ? (-1) : 0);
		startRound = 0;
		if (enterPOD.successId > 0)
		{
			condCtrl.SetSuccessCond(enterPOD.successId);
		}
		unitCtrl.Enable();
		teamCtrl.Enable(enterPOD);
		queueCtrl.RefreshQueue();
	}

	public void StartBattle()
	{
		killMonsters.Clear();
		_fsm.Start(EBattleState.Start);
	}

	public void RoundStart()
	{
		realRound++;
		queueCtrl.RefreshQueue();
		List<int> list = new List<int>();
		queueCtrl.GetTurnQueue(list);
		BattleUpdatePOD rPOD = BattleUpdateFactory.CreateRound(roundNum, isRoundEnd: false, realRound, list);
		resultCtrl.Add(rPOD);
		triggerCtrl.Broadcast(EBattleTriggerType.Battle_RoundStart);
		List<Unit> list2 = ListPool<Unit>.Get();
		list2.AddRange(unitCtrl.units);
		for (int num = list2.Count - 1; num >= 0; num--)
		{
			Unit unit = list2.get_Item(num);
			if (!unit.IsDead())
			{
				unit.OnRoundStart();
			}
		}
		ProcessPendingDeaths();
		ListPool<Unit>.Put(list2);
		haloCtrl.FullRefresh();
		battle.NotifyRound();
	}

	public void RoundEnd(EBattleCheckType checkType = EBattleCheckType.None)
	{
		List<int> list = new List<int>();
		queueCtrl.GetTurnQueue(list);
		BattleUpdatePOD rPOD = BattleUpdateFactory.CreateRound(roundNum, isRoundEnd: true, realRound, list);
		triggerCtrl.Broadcast(EBattleTriggerType.Battle_RoundEnd);
		List<Unit> list2 = ListPool<Unit>.Get();
		list2.AddRange(unitCtrl.units);
		for (int num = list2.Count - 1; num >= 0; num--)
		{
			list2.get_Item(num).OnRoundEnd();
		}
		ProcessPendingDeaths();
		ListPool<Unit>.Put(list2);
		haloCtrl.FullRefresh();
		if (checkType != EBattleCheckType.None)
		{
			condCtrl.TryCheckGlobalCondition(checkType);
		}
		resultCtrl.Add(rPOD);
		battle.NotifyRound();
	}

	public void TurnStart()
	{
		List<int> list = new List<int>();
		queueCtrl.GetTurnQueue(list);
		BattleUpdatePOD rPOD = BattleUpdateFactory.CreateTurn(isTurnEnd: false, queueCtrl.current.unit.guid, list);
		resultCtrl.Add(rPOD);
		queueCtrl.current.OnTurnStart(realRound);
		Unit unit = queueCtrl.current.unit;
		triggerCtrl.Broadcast(EBattleTriggerType.Battle_TurnStart, unit);
		unit.GetComponent<SkillComponent>(ETComponentType.SkillComponent).OnTurnStart();
		unit.GetComponent<BuffComponent>(ETComponentType.BuffComponent).OnDot(EBuffDotTriggerType.TurnStart);
		ProcessPendingDeaths();
		haloCtrl.FullRefresh();
		battle.NotifyTurn();
	}

	public void TurnEnd(EBattleCheckType checkType = EBattleCheckType.None)
	{
		if (queueCtrl.current == null)
		{
			return;
		}
		queueCtrl.current.OnTurnEnd();
		queueCtrl.current.unit.GetComponent<BuffComponent>(ETComponentType.BuffComponent).OnDot(EBuffDotTriggerType.TurnEnd);
		ProcessPendingDeaths();
		foreach (KeyValuePair<int, BattleTeam> team in teamCtrl.teams)
		{
			BattleTeam value = team.Value;
			if (value.subtitute == null)
			{
				continue;
			}
			Unit unit = value.units.Find((Unit x) =>
			{
				if (x.unitPOD == null || x.summoner != null || x.IsTotem())
				{
					return false;
				}
				DeadComponent component = x.GetComponent<DeadComponent>(ETComponentType.DeadComponent);
				return component != null && !component.fakeDead;
			});
			if (unit != null)
			{
				Substitute(unit.guid);
			}
		}
		triggerCtrl.Broadcast(EBattleTriggerType.Battle_TurnEnd, queueCtrl.current.unit);
		haloCtrl.FullRefresh();
		if (checkType != EBattleCheckType.None)
		{
			condCtrl.TryCheckCondition(checkType, queueCtrl.current.unit);
		}
		List<int> list = new List<int>();
		queueCtrl.GetTurnQueue(list);
		BattleUpdatePOD rPOD = BattleUpdateFactory.CreateTurn(isTurnEnd: true, queueCtrl.current.unit.guid, list);
		resultCtrl.Add(rPOD);
		battle.NotifyTurn();
	}

	public void ProcessPendingDeaths()
	{
		List<Unit> list = ListPool<Unit>.Get();
		list.AddRange(unitCtrl.units);
		for (int i = 0; i < list.Count; i++)
		{
			DeadComponent component = list.get_Item(i).GetComponent<DeadComponent>(ETComponentType.DeadComponent);
			if (component != null && !component.realDead && !component.fakeDead)
			{
				component.Dead();
			}
		}
		ListPool<Unit>.Put(list);
	}

	public void CastSkillByClient(BattleSkillPOD battleSkillPod, List<LVector2Int> aiPath)
	{
		HandleImmediateTurnResult(turnCtrl.CastSkillByClient(battleSkillPod, aiPath));
	}

	public void CallTurnComplete()
	{
		HandleImmediateTurnResult(turnCtrl.OnPresentationComplete());
	}

	private void HandleImmediateTurnResult(EBattleTurnFlowResult result)
	{
		if (result == EBattleTurnFlowResult.TurnComplete && _fsm.isActive && _fsm.currentStateId == EBattleState.Turn)
		{
			_fsm.ChangeState(EBattleState.TurnEnd);
		}
	}

	public bool ProcessConditionBlockResult(EBattleConditionResult handledResults = EBattleConditionResult.None)
	{
		if (!condCtrl.TryClearBlockResult(out var result))
		{
			return false;
		}
		result &= ~handledResults;
		if ((result & EBattleConditionResult.BlueSuccess) > EBattleConditionResult.None)
		{
			EndBattle(1);
			return true;
		}
		if ((result & EBattleConditionResult.NextStage) > EBattleConditionResult.None)
		{
			_fsm.ChangeState(EBattleState.NextStage);
			return true;
		}
		if ((result & EBattleConditionResult.NextWave) > EBattleConditionResult.None)
		{
			_fsm.ChangeState(EBattleState.NextWave);
			return true;
		}
		if ((result & EBattleConditionResult.RedSuccess) > EBattleConditionResult.None)
		{
			EndBattle(0);
			return true;
		}
		return false;
	}

	public void EndBattle(int successTeam)
	{
		if (!battle.isEnd)
		{
			_fsm.ChangeState(EBattleState.End);
			_fsm.BroadcastEvent(1000000, successTeam);
		}
	}

	public void SkipBattle()
	{
		bool flag = skiping;
		skiping = true;
		if (!flag && _fsm.currentStateId == EBattleState.Turn)
		{
			HandleImmediateTurnResult(turnCtrl.OnSkipEnabled());
		}
	}

	public bool AutoBattle(BattleAutoPOD openPOD)
	{
		if (openPOD == null)
		{
			return _autoBattle;
		}
		_autoBattle = openPOD.isOpen;
		List<Unit> units = teamCtrl.teams.get_Item(0).units;
		for (int i = 0; i < units.Count; i++)
		{
			units.get_Item(i).GetComponent<AIComponent>(ETComponentType.AIComponet).active = _autoBattle;
		}
		if (_autoBattle && _fsm.currentStateId == EBattleState.Turn)
		{
			HandleImmediateTurnResult(turnCtrl.TryTakeOverPermitByAuto(openPOD, units));
		}
		return _autoBattle;
	}

	public void Substitute(int oldUnit)
	{
		Unit unit = unitCtrl.GetUnit(oldUnit);
		if (unit == null || unit.unitPOD == null || unit.summoner != null || unit.IsTotem())
		{
			return;
		}
		DeadComponent component = unit.GetComponent<DeadComponent>(ETComponentType.DeadComponent);
		if (component != null && !component.fakeDead)
		{
			BattleTeam battleTeam = teamCtrl.teams.get_Item(unit.teamIndex);
			if (battleTeam.subtitute != null)
			{
				BattleUnitPOD subtitute = battleTeam.subtitute;
				subtitute.formationIndex = unit.unitPOD.formationIndex;
				BattleSceneConfig sceneConfig = BattleSceneGlobal.GetSceneConfig(TableCenter.battleScene.Get(battle.playCtrl.battleSceneID).BattleSceneFile);
				LVector2 bornPos = ((battleTeam.teamIndex == 0) ? sceneConfig.redPos.get_Item(subtitute.formationIndex).ToLVector2() : sceneConfig.bluePos.get_Item(subtitute.formationIndex).ToLVector2());
				LVector2 forward = ((battleTeam.teamIndex == 0) ? sceneConfig.redForward.ToLVector2() : sceneConfig.blueForward.ToLVector2());
				Unit unit2 = UnitFactory.CreateBattleUnit(battle, subtitute.configID, battleTeam.teamIndex, (EUnitType)subtitute.unitType, subtitute.radius.ToLFloat() / LFloat.hundred, bornPos, forward, subtitute.attrs, subtitute.skills, _autoBattle || battleTeam.teamIndex == 1, subtitute.ai, subtitute.weaknessPoint, (EDamageType)subtitute.weaknessType, subtitute.flankAngle, subtitute.backAngle, subtitute.skinID, subtitute.pet, battleType == BattleType.WorldBoss);
				unit2.unitPOD = subtitute;
				unitCtrl.AddUnit(unit2);
				unitCtrl.RemoveUnit(unit, notify: false);
				battleTeam.subtitute = null;
				battle.NotifySubstitute(unit, unit2);
			}
		}
	}

	public void SetStageTransition(int transitionID)
	{
		if (transitionID > 0)
		{
			CfgBattleTransition cfgBattleTransition = TableCenter.battleTransition.Get(transitionID);
			condCtrl.SetMonsterStageCond(cfgBattleTransition.BattleConditionID);
		}
		else
		{
			condCtrl.ClearMonsterStageCond();
		}
	}

	private void ClearDeadUnit()
	{
		List<Unit> list = ListPool<Unit>.Get();
		list.AddRange(unitCtrl.units);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).teamIndex != 0)
			{
				DeadComponent component = list.get_Item(i).GetComponent<DeadComponent>(ETComponentType.DeadComponent);
				if (component != null && !component.fakeDead && component.realDead)
				{
					unitCtrl.RemoveUnit(list.get_Item(i));
				}
			}
		}
	}

	public override void Dispose()
	{
		haloCtrl?.BeginDispose();
		base.Dispose();
	}

	protected override void OnDispose()
	{
		_fsm.Dispose();
	}
}
