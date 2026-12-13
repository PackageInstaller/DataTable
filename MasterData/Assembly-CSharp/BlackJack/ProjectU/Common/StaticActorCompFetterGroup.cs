using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompFetterGroup : StaticActorCompBase, IStaticActorCompFetterGroup, ICommonActorComp, IStaticActorFetterGroup
{
	private ICommonActorCompFetterGroup _0024xxA;

	private IStaticActorFetterGroupDataContainer _0024XxA;

	public StaticActorCompFetterGroup(IStaticActorCompOwner _1, IStaticActorFetterGroupDataContainer _1)
		: base(_1)
	{
		_0024XxA = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024xxA = m_owner._0024jAC();
		return true;
	}

	public void _0024shd(int _1, FettersConditionType _1, int _1)
	{
		if (!_0024XxA._0024Yid(_1, _1, _1))
		{
			_0024XxA._0024zid(_1, _1, _1);
			_0024xxA._0024jJC(_1, _1, _1);
		}
	}
}
