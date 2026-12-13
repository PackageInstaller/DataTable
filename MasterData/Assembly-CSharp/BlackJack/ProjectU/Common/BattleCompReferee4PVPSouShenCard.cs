using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompReferee4PVPSouShenCard : BattleCompReferee4SouShenCard
{
	protected BattleCompController m_compController;

	protected List<ControllerId> m_allControllerIds = new List<ControllerId>();

	protected bool m_bInited;

	protected uint m_maxOfflineTimeout;

	public BattleCompReferee4PVPSouShenCard(IBattleCompOwner _1)
		: base(_1)
	{
		m_maxOfflineTimeout = (uint)(ConfigDataSouShenPVPConstInfo.ConstValue.MaxOfflineTimeout * 1000);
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
		if (_0024lad())
		{
			return;
		}
		foreach (ControllerId allControllerId in m_allControllerIds)
		{
			if (!m_compController._0024QDC(allControllerId))
			{
				uint num = m_compController._0024Sh(allControllerId);
				if (num >= m_maxOfflineTimeout && m_owner._0024TCd() is BattleCompFightBase)
				{
					_0024OrA(allControllerId, GiveUpType.GiveUp);
					DebugUtility._0024qdb("BattleCompReferee4PVPSouShenCard - controllerId:{0} offlineTime:{1} reach maxOfflineTimeout, giveup", allControllerId, num);
				}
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

	protected override BattleTeamType _0024sad()
	{
		return BattleTeamType.TeamC;
	}

	protected void _0024kRA(bool _1)
	{
	}
}
