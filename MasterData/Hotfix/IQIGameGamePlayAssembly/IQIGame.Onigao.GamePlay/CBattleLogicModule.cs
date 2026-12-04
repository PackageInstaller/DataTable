using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class CBattleLogicModule : Singleton<CBattleLogicModule>, CNetBattleLogic, INetClientModule
{
	private bool m_IsLocal;

	public static CNetBattleLogic NetCore => Singleton<CBattleLogicModule>.Instance;

	public bool IsLocal => m_IsLocal;

	private CBattleLogicModule()
	{
	}

	ISession CNetBattleLogic.GetSession()
	{
		if (m_IsLocal)
		{
			return Singleton<LocalLogicManager>.Instance.localLogicClientSession;
		}
		return Singleton<LogicServerModule>.Instance.CurrSession;
	}

	public void InitLocalBattle(CreateBattlePOD battlePOD, LogicPlayerPOD playerPOD, Action<BattleEndData> onBattleEnd = null)
	{
		if (!battlePOD.isLocal)
		{
			throw new ArgumentException();
		}
		m_IsLocal = true;
		Singleton<LocalLogicManager>.Instance.Init(playerPOD);
		LogicPlayer logicPlayer = Singleton<LocalLogicManager>.Instance.logicPlayer;
		logicPlayer.playData.reason = ConnectLogicReason.TryEnterBattle;
		logicPlayer.playData.battleId = battlePOD.id;
		Singleton<SBattleLogicModule>.Instance.CreateBattle(battlePOD, onBattleEnd, DateTimeUtil.CurrentTimeMillis());
		Singleton<SBattleLogicModule>.Instance.OnPlayerConnect(logicPlayer, battlePOD.id);
	}

	public bool ShutdownLocalBattle()
	{
		if (!m_IsLocal)
		{
			return false;
		}
		m_IsLocal = false;
		Battle localBattle = Singleton<SBattleLogicModule>.Instance.GetLocalBattle();
		if (localBattle != null)
		{
			foreach (BattlePlayer item in new List<BattlePlayer>(localBattle.players))
			{
				Singleton<SBattleLogicModule>.Instance.KickPlayerOut(item.id);
			}
			Singleton<SBattleLogicModule>.Instance.ShutdownBattle(localBattle.id);
		}
		LogicHelper.OnPlayerEnterBattle = null;
		LogicHelper.OnPlayerLeaveBattle = null;
		return true;
	}

	void CNetBattleLogic.SC_NotifyEnd(ISession session, BattleEndPOD battleEndPod)
	{
		Singleton<BattleManager>.Instance.TryEnqueueEnd(battleEndPod);
	}

	void CNetBattleLogic.SC_NotifyLeave(ISession session)
	{
		if (!Singleton<LevelPlayModule>.Instance.inLevelPlay)
		{
			session.Close(active: true);
		}
		Singleton<BattleManager>.Instance.ShutDown();
	}

	void CNetBattleLogic.SC_NotifyEnter(ISession session, BattleEnterPOD battleEnter)
	{
		MsgDispatcher.Broadcast(MsgEventType.BattleEnter);
		Singleton<BattleManager>.Instance.EnterBattle(battleEnter).Forget();
	}

	void CNetBattleLogic.SC_NotifyStart(ISession session)
	{
		Singleton<BattleManager>.Instance.BattleStartNow();
	}

	void CNetBattleLogic.SC_NotifyUpdates(ISession session, BattleUpdatesPOD updates)
	{
		PushShowQueue(updates);
	}

	void CNetBattleLogic.SC_NotifyRestart(ISession session, BattleEnterPOD restartPOD, int restartCount)
	{
		Singleton<BattleManager>.Instance.RestartBattle(restartPOD, restartCount);
	}

	private void PushShowQueue(BattleUpdatesPOD rPod)
	{
		Singleton<BattleManager>.Instance.TryEnqueueUpdates(rPod);
	}
}
