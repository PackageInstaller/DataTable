using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCreateSPLandformByMove : ActorBufTriggerable
{
	public ActorBufCreateSPLandformByMove(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		List<BattleGrid> list = _0024El()._0024vdd().m_path;
		if (list.Count == 0 && _0024lM())
		{
			list = new List<BattleGrid>();
			BattleGrid item = m_owner._0024SFC();
			list.Add(item);
		}
		BattleActorBase  = null;
		int num = (int)m_owner._0024gFC();
		int num2 = m_owner._0024FFC();
		if (_0024KM())
		{
			BattleActorChar battleActorChar = _0024bl();
			if (battleActorChar != null)
			{
				num = (int)battleActorChar._0024gFC();
				num2 = battleActorChar._0024FFC();
			}
		}
		m_owner._0024Cab();
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		foreach (BattleGrid item2 in list)
		{
			if (_0024kM())
			{
				BattleActorGroundBuf battleActorGroundBuf = item2._0024OH();
				if (battleActorGroundBuf != null && battleActorGroundBuf.Config.ID == _0024JM() && battleActorGroundBuf.MasterID == m_owner._0024AFC())
				{
					continue;
				}
			}
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (_0024El()._0024Efd(_0024JM(), num, num2, item2._0024DH().m_x, item2._0024DH().m_y, 0, out , out var _, m_owner))
			{
				if ( is BattleActorGroundBuf battleActorGroundBuf2)
				{
					battleActorGroundBuf2._0024dcA(m_owner._0024AFC());
				}
				m_owner._0024mab(m_owner, );
			}
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024Cab();
		_0024El()._0024Lfd();
	}

	protected int _0024JM()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private bool _0024kM()
	{
		return m_confInfo.FuncParams.get_Item(1) == 1;
	}

	private bool _0024KM()
	{
		if (m_confInfo.FuncParams.Count >= 3)
		{
			return m_confInfo.FuncParams.get_Item(2) == 1;
		}
		return false;
	}

	private bool _0024lM()
	{
		if (m_confInfo.FuncParams.Count >= 4)
		{
			return m_confInfo.FuncParams.get_Item(3) == 1;
		}
		return false;
	}
}
