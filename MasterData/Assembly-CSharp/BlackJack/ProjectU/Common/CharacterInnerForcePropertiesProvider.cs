using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterInnerForcePropertiesProvider : CommonPropertiesProvider
{
	private readonly Dictionary<PropertiesId, int> _0024vW = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	public void _0024BBb(Dictionary<PropertiesId, int> p1)
	{
		_0024vW.Clear();
		foreach (KeyValuePair<PropertiesId, int> item in p1)
		{
			_0024vW.Add(item.Key, item.Value);
		}
		_0024cBb();
	}

	private void _0024cBb()
	{
		_0024wBb();
		foreach (KeyValuePair<PropertiesId, int> item in _0024vW)
		{
			_0024UBb(new CommonPropertyInfo
			{
				Id = item.Key,
				Value = item.Value
			});
		}
		_0024uBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024CBb(Dictionary<PropertiesId, int> p1)
	{
		foreach (KeyValuePair<PropertiesId, int> item in p1)
		{
			_0024vW.set_Item(item.Key, item.Value);
		}
		_0024cBb();
	}
}
