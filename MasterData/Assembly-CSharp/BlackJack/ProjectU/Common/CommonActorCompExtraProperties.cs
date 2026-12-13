using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompExtraProperties(ICommonActorCompOwner _1) : ActorCompPropertiesProvider(_1), ICommonActorCompExtraProperties, ICommonActorComp, ICommonActorExtraProperties
{
	private SimplePropertiesProviderForFullUpdate _0024lJ;

	private List<CommonPropertyInfo> _0024LJ = new List<CommonPropertyInfo>();

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024lJ = new SimplePropertiesProviderForFullUpdate(_0024LJ);
		_0024pV(_0024lJ);
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_owner._0024QGd()._0024VoC(this);
		m_owner._0024hfC()._0024VoC(this);
		return true;
	}

	public void _0024foC(IEnumerable<CommonPropertyInfo> _1)
	{
		_0024LJ.AddRange(_1);
		_0024lJ._0024wbb(_0024LJ);
	}

	public List<CommonPropertyInfo> _0024TiC()
	{
		return _0024LJ;
	}

	public void _0024uiC(IEnumerable<CommonPropertyInfo> _1)
	{
		_0024LJ.Clear();
		_0024foC(_1);
	}
}
