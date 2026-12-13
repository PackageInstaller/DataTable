using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterPresetPropertiesProvider : CommonPropertiesProvider
{
	public void _0024Bbb(Dictionary<PropertiesId, int> _1)
	{
		foreach (KeyValuePair<PropertiesId, int> item in _1)
		{
			_0024Qbb(item.Key, item.Value);
		}
		_0024pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
