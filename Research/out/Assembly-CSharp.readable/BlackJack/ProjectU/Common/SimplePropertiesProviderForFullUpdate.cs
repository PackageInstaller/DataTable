using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class SimplePropertiesProviderForFullUpdate : CommonPropertiesProvider
{
	public SimplePropertiesProviderForFullUpdate(IEnumerable<CommonPropertyInfo> p1)
	{
		_0024bcb(p1);
	}

	public void _0024bcb(IEnumerable<CommonPropertyInfo> p1)
	{
		_0024wBb();
		_0024vBb(p1);
		_0024uBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
