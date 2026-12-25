using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReplaceByAttr : ActorBufTriggerable
{
	public ActorBufReplaceByAttr(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GlC()
	{
		return true;
	}

	protected override void _0024FlC()
	{
		m_owner._0024KkC();
		m_owner._0024uAb(m_owner, p3: true);
		Grid2D grid2D = m_owner._0024GGC();
		int p = ((_0024Yr() != 0) ? _0024Yr() : m_owner.GetHpPercent());
		bool flag = _0024El()._0024fgd(_0024Xr(), m_owner._0024WgC(), p, (int)m_owner._0024BGC(), m_owner._0024bGC(), grid2D.m_x, grid2D.m_y, null, out var p2, out var p3);
		if (!flag)
		{
			DebugUtility._0024WDb("ActorBufReplaceByAttr::OnTriggerAction SummonActor fail errCode:{0}", p3);
		}
		else
		{
			p2._0024ZfC();
		}
		if (flag)
		{
			_0024El()._0024hAb();
			_0024El()._0024TAb(m_owner, p2, _0024yr());
			BattleEventOnActorMove p4 = new BattleEventOnActorMove(p2 as BattleActorChar);
			_0024El()._0024tgd(p4);
		}
		_0024El()._0024Ngd();
		_0024El()._0024hAb();
	}

	protected int _0024Xr()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024yr()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Yr()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
