namespace BlackJack.ProjectU.Common.Components.Base;

public class StarShiftDataContainerBase : IStarShiftDataContainerBase
{
	private StarShiftDataSectionBase _0024qSb;

	public virtual void _0024HfD(StarShiftDataSectionBase _1)
	{
		_0024qSb = _1;
	}

	public bool _0024QiE()
	{
		return _0024qSb.m_initialized;
	}

	public void _0024riE()
	{
		_0024qSb.m_initialized = true;
		_0024qSb._0024uGd();
	}

	public ActorSignCultivateInfo _0024RiE(int _1)
	{
		return _0024qSb._0024ZVc(_1);
	}

	public void _0024siE(ActorSignCultivateInfo _1)
	{
		if (_0024qSb._0024YVc(_1))
		{
			_0024qSb._0024uGd();
		}
	}
}
