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
		m_dcBase = _0024kPB()._0024Xld();
		m_compBasicCtx = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		DateTime dateTime = m_compBasicCtx._0024Jpd();
		if (!_0024BRB(dateTime))
		{
			m_dcBase._0024Ure();
		}
	}

	public DateTime _0024bnD()
	{
		return m_dcBase._0024tre();
	}

	public int _0024BnD()
	{
		return m_dcBase._0024Tre();
	}

	public bool _0024cnD()
	{
		DateTime dateTime = m_compBasicCtx._0024Jpd();
		DateTime dateTime2 = new DateTime(m_dcBase._0024tre().Year, m_dcBase._0024tre().Month, m_dcBase._0024tre().Day);
		return dateTime >= dateTime2.AddDays(1.0);
	}

	protected bool _0024BRB(DateTime _1)
	{
		if (m_dcBase._0024tre().Year == _1.Year)
		{
			return m_dcBase._0024tre().Month == _1.Month;
		}
		return false;
	}
}
