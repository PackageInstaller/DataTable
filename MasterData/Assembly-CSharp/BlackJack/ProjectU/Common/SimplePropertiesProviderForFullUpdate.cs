using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class SimplePropertiesProviderForFullUpdate : CommonPropertiesProvider
{
	public SimplePropertiesProviderForFullUpdate(IEnumerable<CommonPropertyInfo> _1)
	{
		_0024Ubb(_1);
	}

	public void _0024Ubb(IEnumerable<CommonPropertyInfo> _1)
	{
		_0024Pbb();
		_0024Obb(_1);
		_0024Nbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
