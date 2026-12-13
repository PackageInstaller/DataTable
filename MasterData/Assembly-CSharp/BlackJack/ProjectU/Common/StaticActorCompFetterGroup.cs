using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompFetterGroup : StaticActorCompBase, IStaticActorCompFetterGroup, ICommonActorComp, IStaticActorFetterGroup
{
	private ICommonActorCompFetterGroup _0024ozA;

	private IStaticActorFetterGroupDataContainer _0024OzA;

	public StaticActorCompFetterGroup(IStaticActorCompOwner _1, IStaticActorFetterGroupDataContainer _1)
		: base(_1)
	{
		_0024OzA = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024ozA = m_owner._0024ffC();
		return true;
	}

	public void _0024ULd(int _1, FettersConditionType _1, int _1)
	{
		if (!_0024OzA._0024Bnd(_1, _1, _1))
		{
			_0024OzA._0024cnd(_1, _1, _1);
			_0024ozA._0024FoC(_1, _1, _1);
		}
	}
}
