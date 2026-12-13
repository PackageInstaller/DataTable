using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectAttackCityFinishNetTask : PeakArenaNetTaskBase<SBSectAttackCityFinishNetTask>
{
	public int m_cityId { get; private set; }

	public BattleRecord m_battleRecord { get; private set; }

	public SBSectAttackCityBattleResult m_battleResult { get; private set; }

	public List<int> ReputationInfos { get; private set; }

	public SBSectAttackCityFinishNetTask(int _1, BattleRecord _1)
	{
		m_cityId = _1;
		m_battleRecord = _1;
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

	private void OnSBSectAttackCityFinishAck(int _1, int _1, SBSectAttackCityBattleResult _1, List<int> _1)
	{
		if (m_cityId == _1)
		{
			if (_1 != null && _1.IsTimeout)
			{
				Result = 13616;
			}
			else
			{
				Result = _1;
			}
			m_battleResult = _1;
			ReputationInfos = _1;
			OnTransactionComplete();
		}
	}
}
