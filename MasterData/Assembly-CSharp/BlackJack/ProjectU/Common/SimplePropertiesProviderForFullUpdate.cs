using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class SimplePropertiesProviderForFullUpdate : CommonPropertiesProvider
{
	public SimplePropertiesProviderForFullUpdate(IEnumerable<CommonPropertyInfo> _1)
	{
		_0024wbb(_1);
	}

	public void _0024wbb(IEnumerable<CommonPropertyInfo> _1)
	{
		_0024rbb();
		_0024qbb(_1);
		_0024pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
