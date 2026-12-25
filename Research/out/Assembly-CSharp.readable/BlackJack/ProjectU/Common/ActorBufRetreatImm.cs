using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRetreatImm : ActorBufBase
{
	public ActorBufRetreatImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		if (!p1._0024xhC(FightLogicFlag.FightLogicFlag_RetreatImmune))
		{
			if (!m_owner._0024kkC())
			{
				m_owner._0024KkC();
				m_owner._0024uAb(m_owner, p3: true, _0024nR());
			}
			int num = _0024MR();
			if (num > 0)
			{
				_0024El()._0024ygd(m_owner._0024IJC(), m_owner._0024wgC(), num, 1);
			}
		}
	}

	protected int _0024MR()
	{
		if (m_confInfo.FuncParams.Count > 0)
		{
			return m_confInfo.FuncParams.get_Item(0);
		}
		return 0;
	}

	protected int _0024nR()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1);
		}
		return 0;
	}
}
