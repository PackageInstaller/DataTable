using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompReferee4PVPSouShenCard : BattleCompReferee4SouShenCard
{
	protected BattleCompController m_compController;

	protected List<ControllerId> m_allControllerIds = new List<ControllerId>();

	protected bool m_bInited;

	protected uint m_maxOfflineTimeout;

	public BattleCompReferee4PVPSouShenCard(IBattleCompOwner p1)
		: base(p1)
	{
		m_maxOfflineTimeout = (uint)(ConfigDataSouShenPVPConstInfo.ConstValue.MaxOfflineTimeout * 1000);
	}

	public override void _0024XeC(uint p1)
	{
		if (!m_bInited)
		{
			foreach (BattleTeamBase item in m_owner._0024tDd()._0024kVC())
			{
				m_allControllerIds.Add(item._0024CiA());
			}
			m_bInited = true;
		}
		if (_0024mbd())
		{
			return;
		}
		foreach (ControllerId allControllerId in m_allControllerIds)
		{
			if (!m_compController._0024LEC(allControllerId))
			{
				uint num = m_compController._0024Sh(allControllerId);
				if (num >= m_maxOfflineTimeout && m_owner._0024VDd() is BattleCompFightBase)
				{
					_0024HRA(allControllerId, GiveUpType.GiveUp);
					DebugUtility._0024VDb("BattleCompReferee4PVPSouShenCard - controllerId:{0} offlineTime:{1} reach maxOfflineTimeout, giveup", allControllerId, num);
				}
			}
		}
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_compController = m_owner._0024RDd() as BattleCompController;
		m_compFight.EventOnBattleStarting += (bool p1) =>
		{
		};
		return true;
	}

	protected override BattleTeamType _0024tbd()
	{
		return BattleTeamType.TeamC;
	}

	protected void _0024dsA(bool p1)
	{
	}
}
