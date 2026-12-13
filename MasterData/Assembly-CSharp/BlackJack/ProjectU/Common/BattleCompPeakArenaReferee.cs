using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompPeakArenaReferee : BattleCompReferee
{
	protected BattleCompController m_compController;

	protected List<ControllerId> m_allControllerIds = new List<ControllerId>();

	protected bool m_bInited;

	protected uint m_maxOfflineTimeout;

	protected bool m_isPendingWin;

	protected int m_battleMode;

	public BattleCompPeakArenaReferee(IBattleCompOwner _1)
		: base(_1)
	{
		m_maxOfflineTimeout = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaPlayerMaxOfflineTimeOut) * 1000);
		if (m_owner is BattleBase battleBase)
		{
			m_battleMode = battleBase._0024Sed();
		}
	}

	protected override void _0024jad(BattleEvent _1)
	{
		if (m_isPendingWin)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		if (m_attackWinCondGroups.Any((BattleWinCondGroup battleWinCondGroup) => battleWinCondGroup._0024iRA()))
		{
			m_winTeamType = BattleTeamType.TeamA;
			flag = true;
		}
		if (m_defendWinCondGroups.Any((BattleWinCondGroup battleWinCondGroup) => battleWinCondGroup._0024iRA()))
		{
			m_winTeamType = BattleTeamType.TeamB;
			flag2 = true;
		}
		if (flag & flag2)
		{
			m_winTeamType = _0024sad();
			if (_1._0024GYA() == BattleEventType.BattleEventType_OnActorDie && _1 is BattleEventOnActorDie { DeadActor: not null } battleEventOnActorDie)
			{
				switch (battleEventOnActorDie.DeadActor._0024gFC())
				{
				case BattleTeamType.TeamA:
					m_winTeamType = BattleTeamType.TeamB;
					break;
				case BattleTeamType.TeamB:
					m_winTeamType = BattleTeamType.TeamA;
					break;
				}
			}
		}
		else if (m_isReachTurnMax && !flag && !flag2)
		{
			_0024lrA(GiveUpType.MaxTurn);
		}
		if (m_winTeamType.HasValue)
		{
			m_compRecord._0024XAd().m_winTeam = m_winTeamType;
		}
	}

	public override void _0024CDC(uint _1)
	{
		if (!m_bInited)
		{
			foreach (BattleTeamBase item in m_owner._0024rCd()._0024JUC())
			{
				m_allControllerIds.Add(item._0024oHA());
			}
			m_bInited = true;
		}
		if (_0024lad() || m_isPendingWin)
		{
			return;
		}
		if (DateTime.Now > m_maxBattleEndTime)
		{
			if (m_battleMode._0024jeb())
			{
				_0024lrA(GiveUpType.MaxBattleTime);
			}
			else
			{
				m_compFight._0024jZC(2015);
			}
			return;
		}
		foreach (ControllerId allControllerId in m_allControllerIds)
		{
			if (!m_compController._0024QDC(allControllerId) && m_compController._0024Sh(allControllerId) >= m_maxOfflineTimeout && m_owner._0024TCd() is BattleCompFightBase)
			{
				_0024OrA(allControllerId, GiveUpType.GiveUp);
			}
		}
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_compController = m_owner._0024PCd() as BattleCompController;
		m_compFight.EventOnBattleStarting += delegate
		{
		};
		return true;
	}

	protected void _0024KrA(bool _1)
	{
	}

	protected void _0024lrA(GiveUpType _1)
	{
		int num = 0;
		m_winTeamType = BattleTeamType.TeamC;
		IBattleCompStat battleCompStat = m_owner._0024ZCd();
		foreach (BattleTeamBase item in m_owner._0024rCd()._0024JUC())
		{
			if (!(item is BattleTeamPlayer battleTeamPlayer))
			{
				continue;
			}
			int num2 = battleCompStat._0024wed(battleTeamPlayer._0024EIA());
			DebugUtility._0024qdb("CheckDamageForWinner team:{0}, damage:{1}", battleTeamPlayer._0024hHA(), num2);
			if (num2 != 0)
			{
				if (num > 0 && num2 == num)
				{
					m_winTeamType = BattleTeamType.TeamC;
					break;
				}
				if (num2 > num)
				{
					num = num2;
					m_winTeamType = item._0024hHA();
				}
			}
		}
		if (m_winTeamType == BattleTeamType.TeamC && m_owner is BattleBase battleBase)
		{
			switch (battleBase._0024wXA())
			{
			case BattleCamp.Attack:
				m_winTeamType = BattleTeamType.TeamB;
				break;
			case BattleCamp.Defend:
				m_winTeamType = BattleTeamType.TeamA;
				break;
			}
		}
		DebugUtility._0024qdb("CheckDamageForWinner win team:{0}", m_winTeamType);
		m_compRecord._0024XAd().m_isAllAlive = true;
		if (_1 == GiveUpType.MaxBattleTime)
		{
			ControllerId controllerId = ControllerId.ControllerId_None;
			if (m_winTeamType == BattleTeamType.TeamA)
			{
				controllerId = ControllerId.ControllerId_DefendPlayer0;
			}
			else if (m_winTeamType == BattleTeamType.TeamB)
			{
				controllerId = ControllerId.ControllerId_AttackPlayer0;
			}
			if (controllerId != ControllerId.ControllerId_None)
			{
				m_winTeamType = null;
				m_isPendingWin = true;
				_0024OrA(controllerId, _1);
			}
		}
	}
}
