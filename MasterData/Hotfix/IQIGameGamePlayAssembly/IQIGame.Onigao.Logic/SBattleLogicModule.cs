using System;
using System.Collections.Generic;
using System.Linq;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;
using NetProtocol.Server;

namespace IQIGame.Onigao.Logic;

public class SBattleLogicModule : Singleton<SBattleLogicModule>, SNetBattleLogic, INetServerModule
{
	private Dictionary<long, Battle> _battleMap = new Dictionary<long, Battle>();

	private List<Battle> _battles = new List<Battle>();

	private Dictionary<long, BattlePlayer> _battlePlayers = new Dictionary<long, BattlePlayer>();

	private Dictionary<ISession, BattlePlayer> _sessionPlayers = new Dictionary<ISession, BattlePlayer>();

	public int CreateBattleCount;

	private List<Battle> errorBattles = new List<Battle>();

	public static SNetBattleLogic NetCore => Singleton<SBattleLogicModule>.Instance;

	public int uniqueBattleLogicFrame
	{
		get
		{
			if (_battleMap.Count == 0)
			{
				return -1;
			}
			return _battleMap.First((KeyValuePair<long, Battle> x) => true).Value.frame;
		}
	}

	public BehaviacManager behaviacManager { get; private set; }

	public int BattleCount => _battles.Count;

	public List<Battle> AllBattles => _battles;

	private SBattleLogicModule()
	{
	}

	public Battle GetLocalBattle()
	{
		if (_battles.Count > 1)
		{
			throw new Exception("not local mode");
		}
		if (_battles.Count == 1)
		{
			Battle battle = _battles.get_Item(0);
			if (!battle.isLocal)
			{
				throw new Exception("not local mode");
			}
			return battle;
		}
		return null;
	}

	public Battle GetBattle(long id)
	{
		_battleMap.TryGetValue(id, out var value);
		return value;
	}

	public void LogicStart()
	{
		InitModuleManager();
	}

	public void LogicOnUpdate()
	{
		for (int num = _battles.Count - 1; num >= 0; num--)
		{
			try
			{
				_battles.get_Item(num).LogicOnUpdate();
			}
			catch (Exception e)
			{
				errorBattles.Add(_battles.get_Item(num));
				LogicLog.LogException(e);
			}
		}
		if (errorBattles.Count <= 0)
		{
			return;
		}
		try
		{
			for (int i = 0; i < errorBattles.Count; i++)
			{
				Battle battle = errorBattles.get_Item(i);
				if (battle.players != null)
				{
					foreach (BattlePlayer item in new List<BattlePlayer>(battle.players))
					{
						KickPlayerOut(item.id, shutdownIfNoPlayer: false);
					}
				}
				ShutdownBattle(battle.id);
			}
		}
		finally
		{
			errorBattles.Clear();
		}
	}

	public void LogicStop()
	{
		ShutdownModuleManager();
	}

	SNetBattleLogic.ReadyToStartResult SNetBattleLogic.CS_ReadyToStart(ISession session, int randSeed)
	{
		BattlePlayer player = GetBattlePlayer(session);
		if (player == null || player.battle == null)
		{
			return NetCore.SC_ReadyToStartResult(2);
		}
		Battle battle = player.battle;
		if (battle.currentRandomSeed != randSeed)
		{
			return NetCore.SC_ReadyToStartResult(3);
		}
		return NetCore.SC_ReadyToStartResult(0).SetDelayCall(() =>
		{
			if (player.battle == battle && !player.isReadyToStart)
			{
				player.isReadyToStart = true;
				if (battle.IsAllPlayersReady())
				{
					NetCore.SC_NotifyStart_Broadcast(battle.AllSessions);
					battle.Active();
				}
			}
		});
	}

	bool SNetBattleLogic.CS_RequestLeave(ISession session)
	{
		BattlePlayer battlePlayer = GetBattlePlayer(session);
		if (battlePlayer == null)
		{
			return false;
		}
		LeaveBattle(battlePlayer);
		return true;
	}

	SNetBattleLogic.CastSkillResult SNetBattleLogic.CS_CastSkill(ISession session, BattleSkillPOD battleSkillPod)
	{
		BattlePlayer battlePlayer = GetBattlePlayer(session);
		if (battlePlayer == null)
		{
			return NetCore.SC_CastSkillResult(2);
		}
		battlePlayer.battle.CastSkill(battlePlayer, battleSkillPod);
		return NetCore.SC_CastSkillResult(0);
	}

	bool SNetBattleLogic.CS_CastComplete(ISession session)
	{
		BattlePlayer battlePlayer = GetBattlePlayer(session);
		if (battlePlayer == null)
		{
			return false;
		}
		battlePlayer.battle.SkillCompleteWithPlayer(battlePlayer);
		return true;
	}

	SNetBattleLogic.AutoBattleResult SNetBattleLogic.CS_AutoBattle(ISession session, BattleAutoPOD openPOD)
	{
		BattlePlayer battlePlayer = GetBattlePlayer(session);
		if (battlePlayer == null)
		{
			return NetCore.SC_AutoBattleResult(2);
		}
		bool open = battlePlayer.battle.AutoBattle(battlePlayer, openPOD);
		return NetCore.SC_AutoBattleResult(0, open);
	}

	bool SNetBattleLogic.CS_Substitute(ISession session, int oldGuid)
	{
		BattlePlayer battlePlayer = GetBattlePlayer(session);
		if (battlePlayer == null)
		{
			return false;
		}
		battlePlayer.battle.Substitute(oldGuid);
		return true;
	}

	bool SNetBattleLogic.CS_SkipBattle(ISession session)
	{
		BattlePlayer battlePlayer = GetBattlePlayer(session);
		if (battlePlayer == null)
		{
			return false;
		}
		battlePlayer.battle.SkipBattle();
		return true;
	}

	bool SNetBattleLogic.CS_RequestGuideBattle(ISession session, int guideBattleCid)
	{
		BattlePlayer battlePlayer = GetBattlePlayer(session);
		if (battlePlayer == null)
		{
			return false;
		}
		battlePlayer.battle.RequestGuideBattle(guideBattleCid);
		return true;
	}

	bool SNetBattleLogic.CS_RestartBattle(ISession session, int randomSeed)
	{
		BattlePlayer battlePlayer = GetBattlePlayer(session);
		if (battlePlayer == null || battlePlayer.battle == null || battlePlayer.battle.isEnd || battlePlayer.battle.currentRandomSeed != randomSeed)
		{
			return false;
		}
		BattleEnterPOD battleEnterPOD = battlePlayer.battle.Restart();
		if (battleEnterPOD == null)
		{
			return false;
		}
		NetCore.SC_NotifyRestart_Broadcast(battlePlayer.battle.AllSessions, battleEnterPOD, battlePlayer.battle.restartCount);
		return true;
	}

	bool SNetBattleLogic.CS_GiveUpBattle(ISession session)
	{
		BattlePlayer battlePlayer = GetBattlePlayer(session);
		if (battlePlayer == null || battlePlayer.battle == null)
		{
			return false;
		}
		battlePlayer.battle.GiveUpBattle();
		return true;
	}

	private bool ValidateBattle(CreateBattlePOD battlePOD)
	{
		if (_battleMap.ContainsKey(battlePOD.id))
		{
			LogicLog.LogFatal($"重复创建战斗：{battlePOD.id}");
			return false;
		}
		foreach (long allPlayer in battlePOD.allPlayers)
		{
			if (_battlePlayers.TryGetValue(allPlayer, out var value))
			{
				LogicLog.LogFatal($"玩家已在其它战斗中：pid = {allPlayer}, oldBattleId = {value.battle?.id}, newBattleId = {battlePOD.id}");
				return false;
			}
		}
		return true;
	}

	public bool CreateBattle(CreateBattlePOD enterPOD, Action<BattleEndData> onBattleEnd, long createTime)
	{
		Battle battle = null;
		try
		{
			if (!ValidateBattle(enterPOD))
			{
				return false;
			}
			battle = ClassPool.Get<Battle>();
			battle.Init(enterPOD, onBattleEnd);
			battle.createTime = createTime;
			_battleMap.Add(battle.id, battle);
			_battles.Add(battle);
			foreach (BattlePlayer player in battle.players)
			{
				_battlePlayers.Add(player.id, player);
			}
			CreateBattleCount++;
			return true;
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
			if (battle != null)
			{
				try
				{
					RemoveBattle(battle);
				}
				catch (Exception e2)
				{
					LogicLog.LogException(e2);
				}
			}
		}
		return false;
	}

	public bool ShutdownBattle(long battleId)
	{
		try
		{
			Battle battle = GetBattle(battleId);
			if (battle == null)
			{
				return false;
			}
			if (battle.HasPlayers())
			{
				LogicLog.LogError("Battle KickPlayerOut is required");
			}
			RemoveBattle(battle);
			return true;
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
		}
		return false;
	}

	public bool OnPlayerConnect(LogicPlayer logicPlayer, long battleId)
	{
		try
		{
			Battle battle = GetBattle(battleId);
			if (battle == null)
			{
				LogicLog.LogFatal($"找不到战斗 {battleId}");
				return false;
			}
			BattlePlayer battlePlayer = battle.InitPlayer(logicPlayer);
			if (battlePlayer == null)
			{
				LogicLog.LogFatal($"找不到玩家 {logicPlayer.id}");
				return false;
			}
			if (!battle.EnterBattle(battlePlayer, logicPlayer.session))
			{
				return false;
			}
			_sessionPlayers.Add(logicPlayer.session, battlePlayer);
			LogicHelper.OnPlayerEnterBattle?.Invoke(battlePlayer.id, battleId);
			return true;
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
		}
		return false;
	}

	public bool KickPlayerOut(long pid, bool shutdownIfNoPlayer = true)
	{
		try
		{
			if (_battlePlayers.TryGetValue(pid, out var value))
			{
				if (value.logicPlayer == null)
				{
					Battle battle = value.battle;
					battle.players.Remove(value);
					if (shutdownIfNoPlayer && !battle.HasPlayers())
					{
						RemoveBattle(battle);
					}
					RemovePlayer(value);
				}
				else
				{
					LeaveBattle(value, shutdownIfNoPlayer);
				}
				return true;
			}
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
		}
		return false;
	}

	private void RemoveBattle(Battle battle)
	{
		_battleMap.Remove(battle.id);
		_battles.Remove(battle);
		if (battle.players != null)
		{
			foreach (BattlePlayer player in battle.players)
			{
				if (_battlePlayers.TryGetValue(player.id, out var value) && value == player)
				{
					_battlePlayers.Remove(player.id);
				}
				if (player.session != null && _sessionPlayers.TryGetValue(player.session, out value) && value == player)
				{
					_sessionPlayers.Remove(player.session);
				}
			}
		}
		battle.Dispose();
		ClassPool.Put(battle);
	}

	private void InitModuleManager()
	{
		if (behaviacManager == null)
		{
			behaviacManager = Singleton<BehaviacGlobal>.Instance.CreateManager(-1f);
		}
	}

	private void ShutdownModuleManager()
	{
		if (behaviacManager != null)
		{
			Singleton<BehaviacGlobal>.Instance.ReleaseManager(behaviacManager);
			behaviacManager = null;
		}
	}

	public void LeaveBattle(BattlePlayer player, bool shutdownIfNoPlayer = true)
	{
		long id = player.id;
		Battle battle = player.battle;
		long id2 = battle.id;
		try
		{
			battle.OnPlayerLeave(player);
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
		}
		RemovePlayer(player);
		if (shutdownIfNoPlayer && !battle.HasPlayers())
		{
			ShutdownBattle(id2);
		}
		LogicHelper.OnPlayerLeaveBattle?.Invoke(id, id2);
	}

	private void RemovePlayer(BattlePlayer player)
	{
		if (_battlePlayers.Remove(player.id))
		{
			if (player.session != null)
			{
				_sessionPlayers.Remove(player.session);
			}
			ClassPool.Put(player);
		}
	}

	public BattlePlayer GetBattlePlayer(ISession session)
	{
		if (_sessionPlayers.TryGetValue(session, out var value))
		{
			return value;
		}
		return null;
	}
}
