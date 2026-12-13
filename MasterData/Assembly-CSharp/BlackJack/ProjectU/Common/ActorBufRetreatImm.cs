using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRetreatImm : ActorBufBase
{
	public ActorBufRetreatImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		if (!_1._0024bGC(FightLogicFlag.FightLogicFlag_RetreatImmune))
		{
			if (!m_owner._0024ojC())
			{
				m_owner._0024OjC();
				m_owner._0024Pab(m_owner, _1: true, _0024mR());
			}
			int num = _0024LR();
			if (num > 0)
			{
				_0024El()._0024wfd(m_owner._0024MIC(), m_owner._0024AFC(), num, 1);
			}
		}
	}

	protected int _0024LR()
	{
		if (m_confInfo.FuncParams.Count > 0)
		{
			return m_confInfo.FuncParams.get_Item(0);
		}
		return 0;
	}

	protected int _0024mR()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1);
		}
		return 0;
	}
}
