using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompFetterGroup : StaticActorCompBase, IStaticActorCompFetterGroup, ICommonActorComp, IStaticActorFetterGroup
{
	private ICommonActorCompFetterGroup _0024LZA;

	private IStaticActorFetterGroupDataContainer _0024mZA;

	public StaticActorCompFetterGroup(IStaticActorCompOwner p1, IStaticActorFetterGroupDataContainer p2)
		: base(p1)
	{
		_0024mZA = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024LZA = m_owner._0024AgC();
		return true;
	}

	public void _0024WMd(int p1, FettersConditionType p2, int p3)
	{
		if (!_0024mZA._0024Dod(p1, p2, p3))
		{
			_0024mZA._0024eod(p1, p2, p3);
			_0024LZA._0024epC(p1, p2, p3);
		}
	}
}
