using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCreateSPLandformByMove : ActorBufTriggerable
{
	public ActorBufCreateSPLandformByMove(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		List<BattleGrid> list = _0024El()._0024xed().m_path;
		if (list.Count == 0 && _0024lM())
		{
			list = new List<BattleGrid>();
			BattleGrid item = m_owner._0024oGC();
			list.Add(item);
		}
		BattleActorBase p = null;
		int p2 = (int)m_owner._0024BGC();
		int p3 = m_owner._0024bGC();
		if (_0024KM())
		{
			BattleActorChar battleActorChar = _0024bl();
			if (battleActorChar != null)
			{
				p2 = (int)battleActorChar._0024BGC();
				p3 = battleActorChar._0024bGC();
			}
		}
		m_owner._0024hAb();
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
		foreach (BattleGrid item2 in list)
		{
			if (_0024kM())
			{
				BattleActorGroundBuf battleActorGroundBuf = item2._0024OH();
				if (battleActorGroundBuf != null && battleActorGroundBuf.Config.ID == _0024JM() && battleActorGroundBuf.MasterID == m_owner._0024wgC())
				{
					continue;
				}
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (_0024El()._0024Ggd(_0024JM(), p2, p3, item2._0024DH().m_x, item2._0024DH().m_y, 0, out p, out var _, m_owner))
			{
				if (p is BattleActorGroundBuf battleActorGroundBuf2)
				{
					battleActorGroundBuf2._0024icA(m_owner._0024wgC());
				}
				m_owner._0024QAb(m_owner, p);
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024hAb();
		_0024El()._0024Ngd();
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
