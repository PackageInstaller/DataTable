using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCreateSPLandformByMove : ActorBufTriggerable
{
	public ActorBufCreateSPLandformByMove(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		List<BattleGrid> list = _0024El()._0024tYC().m_path;
		if (list.Count == 0 && _0024lM())
		{
			list = new List<BattleGrid>();
			BattleGrid item = m_owner._0024WbC();
			list.Add(item);
		}
		BattleActorBase  = null;
		int num = (int)m_owner._0024kbC();
		int num2 = m_owner._0024JbC();
		if (_0024KM())
		{
			BattleActorChar battleActorChar = _0024bl();
			if (battleActorChar != null)
			{
				num = (int)battleActorChar._0024kbC();
				num2 = battleActorChar._0024JbC();
			}
		}
		m_owner._0024bab();
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		foreach (BattleGrid item2 in list)
		{
			if (_0024kM())
			{
				BattleActorGroundBuf battleActorGroundBuf = item2._0024oH();
				if (battleActorGroundBuf != null && battleActorGroundBuf.Config.ID == _0024JM() && battleActorGroundBuf.MasterID == m_owner._0024EbC())
				{
					continue;
				}
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (_0024El()._0024CAd(_0024JM(), num, num2, item2._0024dH().m_x, item2._0024dH().m_y, 0, out , out var _, m_owner))
			{
				if ( is BattleActorGroundBuf battleActorGroundBuf2)
				{
					battleActorGroundBuf2._0024FcA(m_owner._0024EbC());
				}
				m_owner._0024Kab(m_owner, );
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024bab();
		_0024El()._0024JAd();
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
