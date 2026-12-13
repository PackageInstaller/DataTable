using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterInnerForcePropertiesProvider : CommonPropertiesProvider
{
	private readonly Dictionary<PropertiesId, int> _0024EW = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	public void _0024WAb(Dictionary<PropertiesId, int> _1)
	{
		_0024EW.Clear();
		foreach (KeyValuePair<PropertiesId, int> item in _1)
		{
			_0024EW.Add(item.Key, item.Value);
		}
		_0024xAb();
	}

	private void _0024xAb()
	{
		_0024rbb();
		foreach (KeyValuePair<PropertiesId, int> item in _0024EW)
		{
			_0024Pbb(new CommonPropertyInfo
			{
				Id = item.Key,
				Value = item.Value
			});
		}
		_0024pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024XAb(Dictionary<PropertiesId, int> _1)
	{
		foreach (KeyValuePair<PropertiesId, int> item in _1)
		{
			_0024EW.set_Item(item.Key, item.Value);
		}
		_0024xAb();
	}
}
