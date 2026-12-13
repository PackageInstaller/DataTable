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

	public override void _0024Gzc(uint _1)
	{
		if (!m_bInited)
		{
			foreach (BattleTeamBase item in m_owner._0024pyC()._0024hqC())
			{
				m_allControllerIds.Add(item._0024rHA());
			}
			m_bInited = true;
		}
		if (_0024jVC())
		{
			return;
		}
		foreach (ControllerId allControllerId in m_allControllerIds)
		{
			if (!m_compController._0024Uzc(allControllerId))
			{
				uint num = m_compController._0024sh(allControllerId);
				if (num >= m_maxOfflineTimeout && m_owner._0024RyC() is BattleCompFightBase)
				{
					_0024mrA(allControllerId, GiveUpType.GiveUp);
					DebugUtility._0024Odb("BattleCompReferee4PVPSouShenCard - controllerId:{0} offlineTime:{1} reach maxOfflineTimeout, giveup", allControllerId, num);
				}
			}
		}
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_compController = m_owner._0024NyC() as BattleCompController;
		m_compFight.EventOnBattleStarting += delegate
		{
		};
		return true;
	}

	protected override BattleTeamType _0024qVC()
	{
		return BattleTeamType.TeamC;
	}

	protected void _0024HRA(bool _1)
	{
	}
}
