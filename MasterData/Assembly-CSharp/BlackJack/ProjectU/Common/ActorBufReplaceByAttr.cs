using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReplaceByAttr : ActorBufTriggerable
{
	public ActorBufReplaceByAttr(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024jkC()
	{
		return true;
	}

	protected override void _0024ikC()
	{
		m_owner._0024OjC();
		m_owner._0024Pab(m_owner, true);
		Grid2D grid2D = m_owner._0024lFC();
		int num = ((_0024Xr() != 0) ? _0024Xr() : m_owner.GetHpPercent());
		bool flag = _0024El()._0024dfd(_0024Wr(), m_owner._0024bFC(), num, (int)m_owner._0024gFC(), m_owner._0024FFC(), grid2D.m_x, grid2D.m_y, null, out var , out var _2);
		if (!flag)
		{
			DebugUtility._0024rdb("ActorBufReplaceByAttr::OnTriggerAction SummonActor fail errCode:{0}", _2);
		}
		else
		{
			._0024eEC();
		}
		if (flag)
		{
			_0024El()._0024Cab();
			_0024El()._0024pab(m_owner, , _0024xr());
			BattleEventOnActorMove battleEventOnActorMove = new BattleEventOnActorMove( as BattleActorChar);
			_0024El()._0024rfd(battleEventOnActorMove);
		}
		_0024El()._0024Lfd();
		_0024El()._0024Cab();
	}

	protected int _0024Wr()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024xr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Xr()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
