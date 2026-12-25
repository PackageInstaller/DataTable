using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class NameDelegateParamInfo : DelegateConditionParamInfo
{
	private Dictionary<int, string> m_nameMap = new Dictionary<int, string>();

	public override string GetString(int p1)
	{
		if (!m_nameMap.TryGetValue(p1, out var value))
		{
			value = string.Empty;
		}
		return ConfigDataUtils._0024Shb(value);
	}

	public void Add(int p1, string p2)
	{
		m_nameMap.set_Item(p1, p2);
	}
}
