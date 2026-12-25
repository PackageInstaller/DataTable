using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterPresetPropertiesProvider : CommonPropertiesProvider
{
	public void _0024GBb(Dictionary<PropertiesId, int> p1)
	{
		foreach (KeyValuePair<PropertiesId, int> item in p1)
		{
			_0024VBb(item.Key, item.Value);
		}
		_0024uBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
