using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectAttackCityFinishNetTask : PeakArenaNetTaskBase<SBSectAttackCityFinishNetTask>
{
	public int m_cityId { get; private set; }

	public BattleRecord m_battleRecord { get; private set; }

	public SBSectAttackCityBattleResult m_battleResult { get; private set; }

	public List<int> ReputationInfos { get; private set; }

	public SBSectAttackCityFinishNetTask(int p1, BattleRecord p2)
	{
		m_cityId = p1;
		m_battleRecord = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSBSectAttackCityFinishReq(m_cityId, m_battleRecord);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectAttackCityFinishAck += OnSBSectAttackCityFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSBSectAttackCityFinishAck -= OnSBSectAttackCityFinishAck;
	}

	private void OnSBSectAttackCityFinishAck(int p1, int p2, SBSectAttackCityBattleResult p3, List<int> p4)
	{
		if (m_cityId == p2)
		{
			if (p3 != null && p3.IsTimeout)
			{
				Result = 13616;
			}
			else
			{
				Result = p1;
			}
			m_battleResult = p3;
			ReputationInfos = p4;
			OnTransactionComplete();
		}
	}
}
