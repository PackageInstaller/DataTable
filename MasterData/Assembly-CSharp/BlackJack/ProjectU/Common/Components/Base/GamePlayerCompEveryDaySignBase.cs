using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompEveryDaySignBase : GamePlayerCompBase, IGamePlayerCompEveryDaySignBase, IGamePlayerComp, IGamePlayerEveryDaySignBase
{
	protected IEveryDaySignDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtx;

	protected GamePlayerCompEveryDaySignBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "EveryDaySign";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024Aqd();
		m_compBasicCtx = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		DateTime dateTime = m_compBasicCtx._0024NTd();
		if (!_0024WsB(dateTime))
		{
			m_dcBase._0024OXe();
		}
	}

	public DateTime _0024rsD()
	{
		return m_dcBase._0024nXe();
	}

	public int _0024RsD()
	{
		return m_dcBase._0024NXe();
	}

	public bool _0024ssD()
	{
		DateTime dateTime = m_compBasicCtx._0024NTd();
		DateTime dateTime2 = new DateTime(m_dcBase._0024nXe().Year, m_dcBase._0024nXe().Month, m_dcBase._0024nXe().Day);
		return dateTime >= dateTime2.AddDays(1.0);
	}

	protected bool _0024WsB(DateTime _1)
	{
		if (m_dcBase._0024nXe().Year == _1.Year)
		{
			return m_dcBase._0024nXe().Month == _1.Month;
		}
		return false;
	}
}
