using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class SimplePropertiesProvider : CommonPropertiesProvider
{
	public SimplePropertiesProvider(IEnumerable<CommonPropertyInfo> p1)
	{
		_0024Acb(p1);
	}

	public void _0024Acb(IEnumerable<CommonPropertyInfo> p1)
	{
		foreach (CommonPropertyInfo item in p1)
		{
			_0024UBb(item);
		}
		_0024uBb();
	}
}
