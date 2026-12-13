using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class NameDelegateParamInfo : DelegateConditionParamInfo
{
	private Dictionary<int, string> m_nameMap = new Dictionary<int, string>();

	public override string GetString(int _1)
	{
		if (!m_nameMap.TryGetValue(_1, out var value))
		{
			value = string.Empty;
		}
		return ConfigDataUtils._0024kGb(value);
	}

	public void Add(int _1, string _1)
	{
		m_nameMap.set_Item(_1, _1);
	}
}
