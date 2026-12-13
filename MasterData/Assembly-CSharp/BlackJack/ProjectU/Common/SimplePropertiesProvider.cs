using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class SimplePropertiesProvider : CommonPropertiesProvider
{
	public SimplePropertiesProvider(IEnumerable<CommonPropertyInfo> _1)
	{
		_0024ubb(_1);
	}

	public void _0024ubb(IEnumerable<CommonPropertyInfo> _1)
	{
		foreach (CommonPropertyInfo item in _1)
		{
			_0024obb(item);
		}
		_0024Nbb();
	}
}
