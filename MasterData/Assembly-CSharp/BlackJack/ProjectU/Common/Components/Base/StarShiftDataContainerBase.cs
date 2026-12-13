namespace BlackJack.ProjectU.Common.Components.Base;

public class StarShiftDataContainerBase : IStarShiftDataContainerBase
{
	private StarShiftDataSectionBase _0024TPb;

	public virtual void _0024kaD(StarShiftDataSectionBase _1)
	{
		_0024TPb = _1;
	}

	public bool _0024iBE()
	{
		return _0024TPb.m_initialized;
	}

	public void _0024IBE()
	{
		_0024TPb.m_initialized = true;
		_0024TPb._0024scd();
	}

	public ActorSignCultivateInfo _0024jBE(int _1)
	{
		return _0024TPb._0024ERc(_1);
	}

	public void _0024JBE(ActorSignCultivateInfo _1)
	{
		if (_0024TPb._0024DRc(_1))
		{
			_0024TPb._0024scd();
		}
	}
}
