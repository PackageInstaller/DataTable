using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterInnerForcePropertiesProvider : CommonPropertiesProvider
{
	private readonly Dictionary<PropertiesId, int> _0024BW = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	public void _0024vAb(Dictionary<PropertiesId, int> _1)
	{
		_0024BW.Clear();
		foreach (KeyValuePair<PropertiesId, int> item in _1)
		{
			_0024BW.Add(item.Key, item.Value);
		}
		_0024VAb();
	}

	private void _0024VAb()
	{
		_0024Pbb();
		foreach (KeyValuePair<PropertiesId, int> item in _0024BW)
		{
			_0024obb(new CommonPropertyInfo
			{
				Id = item.Key,
				Value = item.Value
			});
		}
		_0024Nbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024wAb(Dictionary<PropertiesId, int> _1)
	{
		foreach (KeyValuePair<PropertiesId, int> item in _1)
		{
			_0024BW.set_Item(item.Key, item.Value);
		}
		_0024VAb();
	}
}
