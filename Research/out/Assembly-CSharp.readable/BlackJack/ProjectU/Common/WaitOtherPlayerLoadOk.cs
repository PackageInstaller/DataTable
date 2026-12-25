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
		_0024ATd();
		_0024BTd();
	}

	public virtual void Dispose()
	{
		if (!m_hasDisposed)
		{
			m_hasDisposed = true;
			_0024bTd();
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
			_0024BTd();
		}
		return true;
	}

	protected virtual void _0024ATd()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.Battle_OnAllPlayerGetReady, () =>
		{
			m_IsOk = true;
			Debug.Log("[WaitOtherPlayerLoadOk]收到后端通知都已准备好");
		});
		GameStaticVar.playerContext.EventOnBattleCommandCommitAck += (IRawBattleCommand p1, int p2) =>
		{
			if (p1._0024rId() == BattleCommandType.GetReady && p1._0024QId() == BattleStaticVar.hostTeamControllerId)
			{
				m_isWaitingAck = false;
			}
		};
	}

	protected virtual void _0024bTd()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Battle_OnAllPlayerGetReady, () =>
		{
			m_IsOk = true;
			Debug.Log("[WaitOtherPlayerLoadOk]收到后端通知都已准备好");
		});
		GameStaticVar.playerContext.EventOnBattleCommandCommitAck -= (IRawBattleCommand p1, int p2) =>
		{
			if (p1._0024rId() == BattleCommandType.GetReady && p1._0024QId() == BattleStaticVar.hostTeamControllerId)
			{
				m_isWaitingAck = false;
			}
		};
	}

	protected virtual void _0024BTd()
	{
		if (_0024ZUb())
		{
			m_IsOk = true;
			Debug.Log("[WaitOtherPlayerLoadOk]已准备好");
			return;
		}
		if (_0024zUb())
		{
			Debug.Log("[WaitOtherPlayerLoadOk]我观众已准备好，等待通知");
			return;
		}
		m_lastSendTime = Time.realtimeSinceStartup;
		m_isWaitingAck = true;
		RawBattleCommandGetReady p = new RawBattleCommandGetReady(BattleStaticVar.hostTeamControllerId, 0L);
		new BattleCommandCommitReqNetTask(GameStaticVar.gamePlayer._0024VKd(), p).Start();
		Debug.Log("[WaitOtherPlayerLoadOk]通知后端已准备好");
	}

	private bool _0024zUb()
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (mainBattle == null)
		{
			return false;
		}
		string text = GameStaticVar.gamePlayer._0024qkD();
		FormationPlayerInfo formationPlayerInfo = mainBattle._0024vyC(ControllerId.ControllerId_AttackPlayer0);
		FormationPlayerInfo formationPlayerInfo2 = mainBattle._0024vyC(ControllerId.ControllerId_DefendPlayer0);
		if (text != formationPlayerInfo.UserId)
		{
			return text != formationPlayerInfo2.UserId;
		}
		return false;
	}

	private bool _0024ZUb()
	{
		BattleBase mainBattle = BattleStaticVar.mainBattle;
		if (mainBattle == null)
		{
			return false;
		}
		if (mainBattle._0024NyA())
		{
			return true;
		}
		List<ControllerId> list = mainBattle._0024oyA();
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
			if (!replay._0024kob(BattleCommandType.GetReady, item))
			{
				return false;
			}
		}
		return true;
	}

	private void _0024avb()
	{
		m_IsOk = true;
		Debug.Log("[WaitOtherPlayerLoadOk]收到后端通知都已准备好");
	}

	private void _0024Avb(IRawBattleCommand p1, int p2)
	{
		if (p1._0024rId() == BattleCommandType.GetReady && p1._0024QId() == BattleStaticVar.hostTeamControllerId)
		{
			m_isWaitingAck = false;
		}
	}
}
