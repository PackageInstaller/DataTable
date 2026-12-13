using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterPresetPropertiesProvider : CommonPropertiesProvider
{
	public void _0024abb(Dictionary<PropertiesId, int> _1)
	{
		foreach (KeyValuePair<PropertiesId, int> item in _1)
		{
			_0024pbb(item.Key, item.Value);
		}
		_0024Nbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
