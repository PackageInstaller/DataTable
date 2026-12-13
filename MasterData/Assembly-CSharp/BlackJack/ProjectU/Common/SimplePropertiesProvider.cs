using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class SimplePropertiesProvider : CommonPropertiesProvider
{
	public SimplePropertiesProvider(IEnumerable<CommonPropertyInfo> _1)
	{
		_0024Vbb(_1);
	}

	public void _0024Vbb(IEnumerable<CommonPropertyInfo> _1)
	{
		foreach (CommonPropertyInfo item in _1)
		{
			_0024Pbb(item);
		}
		_0024pbb();
	}
}
