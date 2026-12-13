using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.ProjectU.Battle;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class WaitOtherPlayerLoadOk : IEnumerator, IDisposable
{
	protected float m_startWaitTime;

	protected float m_lastSendTime;

	protected bool m_hasDisposed;

	protected bool m_IsOk;

	protected bool m_isWaitingAck;

	public virtual object Current => null;

	public WaitOtherPlayerLoadOk()
	{
		m_IsOk = false;
		m_startWaitTime = Time.realtimeSinceStartup;
		_0024UNd();
		_0024VNd();
	}

	public virtual void Dispose()
	{
		if (!m_hasDisposed)
		{
			m_hasDisposed = true;
			_0024vNd();
		}
	}

	public virtual void Reset()
	{
	}

	public virtual bool MoveNext()
	{
		if (m_IsOk)
		{
			Dispose();
			return false;
		}
		if (Time.realtimeSinceStartup - m_startWaitTime >= 60f)
		{
			Debug.Log("[WaitOtherPlayerLoadOk]等待超时结束");
			Dispose();
			return false;
		}
		if (m_isWaitingAck && Time.realtimeSinceStartup - m_lastSendTime > 5f)
		{
			_0024VNd();
		}
		return true;
	}

	protected virtual void _0024UNd()
	{
		Singleton<EventManager>.Instance._0024MNb(EventID.Battle_OnAllPlayerGetReady, () =>
		{
			m_IsOk = true;
			Debug.Log("[WaitOtherPlayerLoadOk]收到后端通知都已准备好");
		});
		GameStaticVar.playerContext.EventOnBattleCommandCommitAck += (IRawBattleCommand rawBattleCommand, int num) =>
		{
			if (rawBattleCommand._0024ndd() == BattleCommandType.GetReady && rawBattleCommand._0024Mdd() == BattleStaticVar.hostTeamControllerId)
			{
				m_isWaitingAck = false;
			}
		};
	}

	protected virtual void _0024vNd()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.Battle_OnAllPlayerGetReady, () =>
		{
			m_IsOk = true;
			Debug.Log("[WaitOtherPlayerLoadOk]收到后端通知都已准备好");
		});
		GameStaticVar.playerContext.EventOnBattleCommandCommitAck -= (IRawBattleCommand rawBattleCommand, int num) =>
		{
			if (rawBattleCommand._0024ndd() == BattleCommandType.GetReady && rawBattleCommand._0024Mdd() == BattleStaticVar.hostTeamControllerId)
			{
				m_isWaitingAck = false;
			}
		};
	}

	protected virtual void _0024VNd()
	{
		if (_0024Nub())
		{
			m_IsOk = true;
			Debug.Log("[WaitOtherPlayerLoadOk]已准备好");
			return;
		}
		if (_0024nub())
		{
			Debug.Log("[WaitOtherPlayerLoadOk]我观众已准备好，等待通知");
			return;
		}
		m_lastSendTime = Time.realtimeSinceStartup;
		m_isWaitingAck = true;
		RawBattleCommandGetReady rawBattleCommandGetReady = new RawBattleCommandGetReady(BattleStaticVar.hostTeamControllerId, 0L);
		new BattleCommandCommitReqNetTask(GameStaticVar.gamePlayer._0024Rfd(), rawBattleCommandGetReady).Start();
		Debug.Log("[WaitOtherPlayerLoadOk]通知后端已准备好");
	}

	private bool _0024nub()
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (mainBattle == null)
		{
			return false;
		}
		string text = GameStaticVar.gamePlayer._0024PeD();
		FormationPlayerInfo formationPlayerInfo = mainBattle._0024sSC(ControllerId.ControllerId_AttackPlayer0);
		FormationPlayerInfo formationPlayerInfo2 = mainBattle._0024sSC(ControllerId.ControllerId_DefendPlayer0);
		if (text != formationPlayerInfo.UserId)
		{
			return text != formationPlayerInfo2.UserId;
		}
		return false;
	}

	private bool _0024Nub()
	{
		BattleBase mainBattle = BattleStaticVar.mainBattle;
		if (mainBattle == null)
		{
			return false;
		}
		if (mainBattle._0024sXA())
		{
			return true;
		}
		List<ControllerId> list = mainBattle._0024SXA();
		if (list == null || list.Count == 0)
		{
			return true;
		}
		BattleReplay4Online replay = GameStaticVar.playerContext.m_replay;
		if (replay == null)
		{
			return false;
		}
		foreach (ControllerId item in list)
		{
			if (!replay._0024ANb(BattleCommandType.GetReady, item))
			{
				return false;
			}
		}
		return true;
	}

	private void _0024oub()
	{
		m_IsOk = true;
		Debug.Log("[WaitOtherPlayerLoadOk]收到后端通知都已准备好");
	}

	private void _0024Oub(IRawBattleCommand _1, int _1)
	{
		if (_1._0024ndd() == BattleCommandType.GetReady && _1._0024Mdd() == BattleStaticVar.hostTeamControllerId)
		{
			m_isWaitingAck = false;
		}
	}
}
