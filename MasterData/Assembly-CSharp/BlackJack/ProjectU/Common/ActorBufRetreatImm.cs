using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRetreatImm : ActorBufBase
{
	public ActorBufRetreatImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		if (!_1._0024FcC(FightLogicFlag.FightLogicFlag_RetreatImmune))
		{
			if (!m_owner._0024sEC())
			{
				m_owner._0024SEC();
				m_owner._0024oab(m_owner, _1: true, _0024MR());
			}
			int num = _0024mR();
			if (num > 0)
			{
				_0024El()._0024uAd(m_owner._0024QeC(), m_owner._0024EbC(), num, 1);
			}
		}
	}

	protected int _0024mR()
	{
		if (m_confInfo.FuncParams.Count > 0)
		{
			return m_confInfo.FuncParams.get_Item(0);
		}
		return 0;
	}

	protected int _0024MR()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1);
		}
		return 0;
	}
}
