using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompExtraProperties(ICommonActorCompOwner p1) : ActorCompPropertiesProvider(p1), ICommonActorCompExtraProperties, ICommonActorComp, ICommonActorExtraProperties
{
	private SimplePropertiesProviderForFullUpdate _0024LJ;

	private List<CommonPropertyInfo> _0024mJ = new List<CommonPropertyInfo>();

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024LJ = new SimplePropertiesProviderForFullUpdate(_0024mJ);
		_0024QV(_0024LJ);
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_owner._0024SHd()._0024upC(this);
		m_owner._0024CgC()._0024upC(this);
		return true;
	}

	public void _0024DpC(IEnumerable<CommonPropertyInfo> p1)
	{
		_0024mJ.AddRange(p1);
		_0024LJ._0024bcb(_0024mJ);
	}

	public List<CommonPropertyInfo> _0024PjC()
	{
		return _0024mJ;
	}

	public void _0024qjC(IEnumerable<CommonPropertyInfo> p1)
	{
		_0024mJ.Clear();
		_0024DpC(p1);
	}
}
