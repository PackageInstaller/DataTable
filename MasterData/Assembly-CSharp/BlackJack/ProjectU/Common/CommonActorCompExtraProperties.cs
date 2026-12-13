using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompExtraProperties(ICommonActorCompOwner _1) : ActorCompPropertiesProvider(_1), ICommonActorCompExtraProperties, ICommonActorComp, ICommonActorExtraProperties
{
	private SimplePropertiesProviderForFullUpdate _0024lJ;

	private List<CommonPropertyInfo> _0024LJ = new List<CommonPropertyInfo>();

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024lJ = new SimplePropertiesProviderForFullUpdate(_0024LJ);
		_0024PV(_0024lJ);
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		m_owner._0024Ocd()._0024zJC(this);
		m_owner._0024lAC()._0024zJC(this);
		return true;
	}

	public void _0024IJC(IEnumerable<CommonPropertyInfo> _1)
	{
		_0024LJ.AddRange(_1);
		_0024lJ._0024Ubb(_0024LJ);
	}

	public List<CommonPropertyInfo> _0024yDC()
	{
		return _0024LJ;
	}

	public void _0024YDC(IEnumerable<CommonPropertyInfo> _1)
	{
		_0024LJ.Clear();
		_0024IJC(_1);
	}
}
