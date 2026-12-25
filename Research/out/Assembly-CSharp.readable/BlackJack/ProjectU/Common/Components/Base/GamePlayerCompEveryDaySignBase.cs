using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompEveryDaySignBase : GamePlayerCompBase, IGamePlayerCompEveryDaySignBase, IGamePlayerComp, IGamePlayerEveryDaySignBase
{
	protected IEveryDaySignDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtx;

	protected GamePlayerCompEveryDaySignBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		m_dcBase = _0024NrB()._0024Crd();
		m_compBasicCtx = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		DateTime p2 = m_compBasicCtx._0024PUd();
		if (!_0024ftB(p2))
		{
			m_dcBase._0024Dze();
		}
	}

	public DateTime _0024ttD()
	{
		return m_dcBase._0024cze();
	}

	public int _0024TtD()
	{
		return m_dcBase._0024Cze();
	}

	public bool _0024utD()
	{
		DateTime dateTime = m_compBasicCtx._0024PUd();
		DateTime dateTime2 = new DateTime(m_dcBase._0024cze().Year, m_dcBase._0024cze().Month, m_dcBase._0024cze().Day);
		return dateTime >= dateTime2.AddDays(1.0);
	}

	protected bool _0024ftB(DateTime p1)
	{
		if (m_dcBase._0024cze().Year == p1.Year)
		{
			return m_dcBase._0024cze().Month == p1.Month;
		}
		return false;
	}
}
