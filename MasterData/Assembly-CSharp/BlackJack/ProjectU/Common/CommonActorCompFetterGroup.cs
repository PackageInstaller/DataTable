using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompFetterGroup : ActorCompPropertiesProvider, ICommonActorCompFetterGroup, ICommonActorFetterGroup, ICommonActorComp
{
	private CharacterFetterGroupPropertiesProvider _0024mJ = new CharacterFetterGroupPropertiesProvider();

	private ICommonActorFetterGroupDataContainer _0024MJ;

	private Action _0024nJ;

	public CommonActorCompFetterGroup(ICommonActorCompOwner _1, ICommonActorFetterGroupDataContainer _1)
		: base(_1)
	{
		_0024MJ = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024mJ._0024UAb(_0024MJ._0024kRC());
		_0024pV(_0024mJ);
		m_owner._0024QGd()._0024VoC(this);
		m_owner._0024hfC()._0024VoC(this);
		return true;
	}

	public void _0024FoC(int _1, FettersConditionType _1, int _1)
	{
		_0024mJ._0024vAb(_1, _1, _1);
		if (_0024nJ != null)
		{
			_0024nJ();
		}
	}

	public void _0024goC(Action _1)
	{
		_0024nJ = (Action)Delegate.Combine(_0024nJ, _1);
	}
}
