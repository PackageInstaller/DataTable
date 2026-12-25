using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompFetterGroup : ActorCompPropertiesProvider, ICommonActorCompFetterGroup, ICommonActorFetterGroup, ICommonActorComp
{
	private CharacterFetterGroupPropertiesProvider _0024MJ = new CharacterFetterGroupPropertiesProvider();

	private ICommonActorFetterGroupDataContainer _0024nJ;

	private Action _0024NJ;

	public CommonActorCompFetterGroup(ICommonActorCompOwner p1, ICommonActorFetterGroupDataContainer p2)
		: base(p1)
	{
		_0024nJ = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024MJ._0024Zbb(_0024nJ._0024ISC());
		_0024QV(_0024MJ);
		m_owner._0024SHd()._0024upC(this);
		m_owner._0024CgC()._0024upC(this);
		return true;
	}

	public void _0024epC(int p1, FettersConditionType p2, int p3)
	{
		_0024MJ._0024aBb(p1, p2, p3);
		if (_0024NJ != null)
		{
			_0024NJ();
		}
	}

	public void _0024EpC(Action p1)
	{
		_0024NJ = (Action)Delegate.Combine(_0024NJ, p1);
	}
}
