using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using LFloatMath.Math;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class Battle : IPODFactory, IReusableClass
{
	private int _idCreate = 1000;

	private List<BattlePlayer> _players;

	private long _hostPlayerId;

	private bool _allPlayerEntered;

	private Action<BattleEndData> onBattleEnd;

	private BattlePlayController _playCtrl;

	private readonly HashSet<BattlePlayer> _waitingSkillComplete = new HashSet<BattlePlayer>();

	private bool _waitingForSkillComplete;

	private bool _giveUp;

	private BattleEndData _endData;

	public long createTime;

	private bool _isActive;

	public int GenerateUnitID => _idCreate++;

	public CreateBattlePOD enterPOD { get; private set; }

	public int currentRandomSeed => (restartCount + enterPOD?.randomSeed).GetValueOrDefault();

	public int restartCount { get; private set; }

	public List<ISession> AllSessions { get; private set; }

	public BattlePlayer leaderPlayer
	{
		get
		{
			if (_players == null || _players.Count <= 0)
			{
				return null;
			}
			return _players.get_Item(0);
		}
	}

	public List<BattlePlayer> players => _players;

	public long id { get; private set; }

	public int frame { get; private set; }

	public bool isEnd { get; private set; }

	public bool isLocal => enterPOD.isLocal;

	public BattlePlayController playCtrl => _playCtrl;

	public bool isDisposed { get; private set; }

	public bool isStart { get; private set; }

	public LFloatMath.Math.Random random { get; private set; }

	public BattleType battleType { get; private set; }

	public uint MaxStore => 1u;

	public void Active()
	{
		if (!_isActive)
		{
			_isActive = true;
			playCtrl.StartBattle();
		}
	}

	public BattleEnterPOD Restart()
	{
		restartCount++;
		_isActive = false;
		_waitingSkillComplete.Clear();
		_waitingForSkillComplete = false;
		_endData = null;
		isEnd = false;
		_giveUp = false;
		_playCtrl?.Dispose();
		_playCtrl = null;
		random = new LFloatMath.Math.Random((uint)currentRandomSeed);
		_idCreate = random.Range(1000, 10000);
		frame = 0;
		_playCtrl = new BattlePlayController();
		_playCtrl.Initialize(this, enterPOD);
		for (int i = 0; i < _players.Count; i++)
		{
			_players.get_Item(i).isReadyToStart = false;
		}
		_allPlayerEntered = false;
		return GeneratePOD() as BattleEnterPOD;
	}

	public void LogicOnUpdate()
	{
		if (!_isActive)
		{
			return;
		}
		try
		{
			frame++;
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
		}
	}

	public void Init(CreateBattlePOD createPOD, Action<BattleEndData> onBattleEnd)
	{
		enterPOD = createPOD;
		restartCount = 0;
		_giveUp = false;
		random = new LFloatMath.Math.Random((uint)currentRandomSeed);
		_idCreate = random.Range(1000, 10000);
		id = createPOD.id;
		battleType = createPOD.battleType;
		_players = new List<BattlePlayer>();
		AllSessions = new List<ISession>();
		BattlePlayer battlePlayer = ClassPool.Get<BattlePlayer>();
		battlePlayer.InitId(createPOD.hostPlayerId, this);
		_players.Add(battlePlayer);
		_hostPlayerId = createPOD.hostPlayerId;
		foreach (long allPlayer in createPOD.allPlayers)
		{
			if (allPlayer != _hostPlayerId && allPlayer != 0L)
			{
				battlePlayer = ClassPool.Get<BattlePlayer>();
				battlePlayer.InitId(allPlayer, this);
				_players.Add(battlePlayer);
			}
		}
		_playCtrl = new BattlePlayController();
		_playCtrl.Initialize(this, enterPOD);
		this.onBattleEnd = onBattleEnd;
	}

	public void Dispose()
	{
		isDisposed = true;
		_playCtrl?.Dispose();
		_playCtrl = null;
		id = 0L;
		onBattleEnd = null;
		frame = 0;
		random = null;
		restartCount = 0;
	}

	public BattlePlayer GetPlayer(long id)
	{
		for (int i = 0; i < _players.Count; i++)
		{
			BattlePlayer battlePlayer = _players.get_Item(i);
			if (battlePlayer.id == id)
			{
				return battlePlayer;
			}
		}
		return null;
	}

	public bool IsAllPlayersReady()
	{
		bool result = true;
		for (int i = 0; i < _players.Count; i++)
		{
			if (!_players.get_Item(i).isReadyToStart)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public bool HasPlayers()
	{
		List<BattlePlayer> list = _players;
		if (list == null)
		{
			return false;
		}
		return list.Count > 0;
	}

	public BattlePlayer InitPlayer(LogicPlayer logicPlayer)
	{
		BattlePlayer player = GetPlayer(logicPlayer.id);
		if (player == null)
		{
			return null;
		}
		player.SetLogicPlayer(logicPlayer);
		if (player.id == _hostPlayerId)
		{
			isStart = true;
		}
		return player;
	}

	public bool EnterBattle(BattlePlayer player, ISession session)
	{
		player.session = session;
		AllSessions.Add(session);
		TryBroadcastEnterBattle();
		return true;
	}

	public void TryBroadcastEnterBattle()
	{
		if (_allPlayerEntered)
		{
			return;
		}
		bool flag = true;
		foreach (BattlePlayer player in _players)
		{
			if (player.session == null)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			BattleEnterPOD battle = GeneratePOD() as BattleEnterPOD;
			SBattleLogicModule.NetCore.SC_NotifyEnter_Broadcast(AllSessions, battle);
			_allPlayerEntered = true;
		}
	}

	public void OnPlayerLeave(BattlePlayer player)
	{
		_waitingSkillComplete.Remove(player);
		if (!_players.Remove(player))
		{
			return;
		}
		if (player.session != null)
		{
			AllSessions.Remove(player.session);
			SBattleLogicModule.NetCore.SC_NotifyLeave(player.session);
		}
		if (!isEnd && _waitingForSkillComplete && players.Count > 0 && _waitingSkillComplete.Count >= players.Count)
		{
			_waitingForSkillComplete = false;
			_waitingSkillComplete.Clear();
			playCtrl?.CallTurnComplete();
		}
		try
		{
			if (_endData != null)
			{
				LogicHelper.OnBattleEnd?.Invoke(_endData);
				onBattleEnd?.Invoke(_endData);
				_endData = null;
			}
		}
		catch (Exception ex)
		{
			LogicLog.LogError("战斗结算回调报错:" + ex);
		}
	}

	public void CastSkill(BattlePlayer player, BattleSkillPOD battleSkillPod)
	{
		if (!isEnd && battleSkillPod != null && playCtrl.unitCtrl.TryGetUnit(battleSkillPod.unitId, out var rUnit) && rUnit.unitPOD != null && (rUnit.teamIndex == 1 || rUnit.unitPOD.pid == player.id))
		{
			playCtrl.CastSkillByClient(battleSkillPod, null);
		}
	}

	public void SkillCompleteWithPlayer(BattlePlayer player)
	{
		if (!isEnd && _waitingForSkillComplete && _waitingSkillComplete.Add(player) && _waitingSkillComplete.Count >= players.Count)
		{
			_waitingForSkillComplete = false;
			_waitingSkillComplete.Clear();
			playCtrl?.CallTurnComplete();
		}
	}

	public bool AutoBattle(BattlePlayer player, BattleAutoPOD openPOD)
	{
		if (isEnd)
		{
			return false;
		}
		return playCtrl?.AutoBattle(openPOD) ?? false;
	}

	public void Substitute(int oldGuid)
	{
		_ = isEnd;
	}

	public void SkipBattle()
	{
		if (!isEnd && _isActive && playCtrl != null)
		{
			playCtrl.SkipBattle();
		}
	}

	public void GiveUpBattle()
	{
		if (!isEnd && _isActive && playCtrl != null)
		{
			_giveUp = true;
			playCtrl.EndBattle(1);
		}
	}

	public void RequestGuideBattle(int guideBattleCid)
	{
		if (!isEnd && playCtrl != null)
		{
			playCtrl.guideCid = guideBattleCid;
			playCtrl.condCtrl.TryCheckGlobalCondition(EBattleCheckType.Guide);
			playCtrl.ProcessConditionBlockResult();
		}
	}

	public void NotifyRound()
	{
		List<BattleUpdatePOD> list = new List<BattleUpdatePOD>();
		list.AddRange(GetAndClearResult());
		NotifyUpdates(list);
	}

	public void NotifyTurn()
	{
		List<BattleUpdatePOD> list = new List<BattleUpdatePOD>();
		list.AddRange(GetAndClearResult());
		NotifyUpdates(list);
	}

	public void NotifyPermitCast(int executor, int skillID)
	{
		List<BattleUpdatePOD> andClearResult = GetAndClearResult();
		andClearResult.Add(BattleUpdateFactory.CreatePermitCast(executor, skillID));
		NotifyUpdates(andClearResult);
	}

	public void NotifySkillCast(Unit executor, int skillId, LVector2 targetPos)
	{
		List<BattleUpdatePOD> list = new List<BattleUpdatePOD>();
		list.Add(BattleUpdateFactory.CreateCastSkill(executor.guid, skillId, executor.pos, targetPos));
		list.AddRange(GetAndClearResult());
		list.Add(BattleUpdateFactory.CreateCastSkillComplete(executor.guid, skillId));
		bool value = playCtrl.condCtrl.prepareEnd && !playCtrl.turnCtrl.hasPendingInsertSkill;
		NotifyUpdates(list, value);
		if (!playCtrl.skiping)
		{
			_waitingSkillComplete.Clear();
			_waitingForSkillComplete = true;
		}
	}

	public void BattleEnd(int nSuccessTeam)
	{
		if (isEnd)
		{
			return;
		}
		isEnd = true;
		List<BattleUpdatePOD> andClearResult = GetAndClearResult();
		NotifyUpdates(andClearResult, true);
		_endData = new BattleEndData
		{
			successTeam = nSuccessTeam,
			battleID = id,
			hostPlayerId = enterPOD.hostPlayerId,
			battleType = battleType,
			players = new List<BattlePlayer>(players),
			deadMonsters = new List<int>(playCtrl.killMonsters),
			monsterTeamGroup = enterPOD.monsterTeamGroupCid,
			restartCount = restartCount
		};
		var (bossHpTotal, bossHpLast) = playCtrl.teamCtrl.GetBossStatistics();
		_endData.bossHpTotal = bossHpTotal;
		_endData.bossHpLast = bossHpLast;
		if (playCtrl.teamCtrl.teams.TryGetValue(0, out var value))
		{
			_endData.allMonsterTeam.AddRange(playCtrl.teamCtrl.allMonsterTeam);
			for (int i = 0; i < value.units.Count; i++)
			{
				Unit unit = value.units.get_Item(i);
				if (!unit.IsTotem() && unit.summoner == null)
				{
					BattleUnitPOD battleUnitPOD = unit.ToUnitPod();
					if (battleUnitPOD != null)
					{
						unit.statistics.unit = battleUnitPOD;
						_endData.statistics.Add(unit.statistics);
					}
				}
			}
		}
		BattleEndPOD battleEndPOD = _endData.GeneratePOD() as BattleEndPOD;
		battleEndPOD.stopNow = playCtrl.skiping || _giveUp;
		SBattleLogicModule.NetCore.SC_NotifyEnd_Broadcast(AllSessions, battleEndPOD);
	}

	public void NotifyPendingUpdates()
	{
		List<BattleUpdatePOD> andClearResult = GetAndClearResult();
		if (andClearResult.Count > 0)
		{
			NotifyUpdates(andClearResult);
		}
	}

	public void NotifyNextWave(BattleTeam monsterTeam)
	{
		List<BattleUpdatePOD> andClearResult = GetAndClearResult();
		andClearResult.Insert(0, BattleUpdateFactory.CreateNextWave(monsterTeam.GeneratePOD() as BattleTeamViewPOD));
		NotifyUpdates(andClearResult);
	}

	public void NotifyNextStage(BattleTeam monsterTeam, int transitionCid, bool reBornPoint)
	{
		List<BattleUpdatePOD> andClearResult = GetAndClearResult();
		andClearResult.Insert(0, BattleUpdateFactory.CreateNextStage(monsterTeam.GeneratePOD() as BattleTeamViewPOD, transitionCid, reBornPoint));
		NotifyUpdates(andClearResult);
	}

	public void NotifySubstitute(Unit rDeadUnit, Unit rSubUnit)
	{
		List<BattleUpdatePOD> list = new List<BattleUpdatePOD>();
		list.Add(BattleUpdateFactory.CreateSubstitute(rDeadUnit.guid, rSubUnit.GeneratePOD() as BattleUnitViewPOD, rSubUnit.teamIndex));
		list.AddRange(GetAndClearResult());
		NotifyUpdates(list);
	}

	private void NotifyUpdates(List<BattleUpdatePOD> updates, bool? prepareEndOverride = null)
	{
		BattlePlayController battlePlayController = playCtrl;
		if (battlePlayController != null && !battlePlayController.skiping)
		{
			BattleUpdatesPOD battleUpdatesPOD = new BattleUpdatesPOD();
			battleUpdatesPOD.unsafe_updates = updates;
			battleUpdatesPOD.prepareEnd = prepareEndOverride ?? playCtrl.condCtrl.prepareEnd;
			SBattleLogicModule.NetCore.SC_NotifyUpdates_Broadcast(AllSessions, battleUpdatesPOD);
		}
	}

	private List<BattleUpdatePOD> GetAndClearResult()
	{
		playCtrl?.haloCtrl?.FullRefresh();
		return playCtrl.resultCtrl.GetResult();
	}

	public IPOD GeneratePOD()
	{
		BattleEnterPOD battleEnterPOD = new BattleEnterPOD
		{
			isLocal = enterPOD.isLocal,
			battleType = battleType,
			battleId = id
		};
		Dictionary<int, BattleTeam> teams = playCtrl.teamCtrl.teams;
		battleEnterPOD.teams.Add(teams.get_Item(0).GeneratePOD() as BattleTeamViewPOD);
		battleEnterPOD.teams.Add(teams.get_Item(1).GeneratePOD() as BattleTeamViewPOD);
		battleEnterPOD.battleScene = enterPOD.battleScene;
		battleEnterPOD.randomSeed = currentRandomSeed;
		battleEnterPOD.maxRound = playCtrl.maxRound;
		battleEnterPOD.successId = enterPOD.successId;
		battleEnterPOD.monsterTeamGroup = enterPOD.monsterTeamGroupCid;
		battleEnterPOD.strikeTeam = enterPOD.strikeTeam;
		return battleEnterPOD;
	}

	public void OnReset()
	{
		id = 0L;
		_playCtrl = null;
		frame = 0;
		_hostPlayerId = 0L;
		_waitingSkillComplete.Clear();
		_waitingForSkillComplete = false;
		if (_players != null)
		{
			foreach (BattlePlayer player in _players)
			{
				ClassPool.Put(player);
			}
			_players.Clear();
		}
		_players = null;
		if (AllSessions != null)
		{
			AllSessions.Clear();
			AllSessions = null;
		}
		_allPlayerEntered = false;
		_endData = null;
		onBattleEnd = null;
		restartCount = 0;
		_idCreate = 1000;
		enterPOD = null;
		isEnd = false;
		_giveUp = false;
		random = null;
		_isActive = false;
		battleType = BattleType.Fake;
		isStart = false;
		createTime = 0L;
		isDisposed = false;
	}
}
