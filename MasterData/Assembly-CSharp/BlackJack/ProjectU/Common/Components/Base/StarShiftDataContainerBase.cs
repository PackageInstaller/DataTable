namespace BlackJack.ProjectU.Common.Components.Base;

public class StarShiftDataContainerBase : IStarShiftDataContainerBase
{
	private StarShiftDataSectionBase _0024Mtb;

	public virtual void _0024JgD(StarShiftDataSectionBase p1)
	{
		_0024Mtb = p1;
	}

	public bool _0024hJE()
	{
		return _0024Mtb.m_initialized;
	}

	public void _0024HJE()
	{
		_0024Mtb.m_initialized = true;
		_0024Mtb._0024wHd();
	}

	public ActorSignCultivateInfo _0024iJE(int p1)
	{
		return _0024Mtb._0024UWc(p1);
	}

	public void _0024IJE(ActorSignCultivateInfo p1)
	{
		if (_0024Mtb._0024TWc(p1))
		{
			_0024Mtb._0024wHd();
		}
	}
}
