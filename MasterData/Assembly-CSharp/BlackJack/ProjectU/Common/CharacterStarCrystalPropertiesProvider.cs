using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterStarCrystalPropertiesProvider : CommonPropertiesProvider
{
	private int _0024GW;

	private readonly Dictionary<int, int> _0024hW;

	public CharacterStarCrystalPropertiesProvider(int _1, Dictionary<int, int> _1)
	{
		_0024GW = _1;
		_0024hW = _1;
	}

	public void _0024cbb()
	{
		_0024rbb();
		foreach (KeyValuePair<int, int> item in _0024hW)
		{
			int key = item.Key;
			int value = item.Value;
			if (value <= 0)
			{
				continue;
			}
			ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(value);
			if (configDataStarCrystalInfo != null)
			{
				foreach (CommonPropertyInfo properties in configDataStarCrystalInfo.PropertiesList)
				{
					_0024Pbb(new CommonPropertyInfo
					{
						Id = properties.Id,
						Value = properties.Value
					});
				}
			}
			else
			{
				DebugUtility._0024rdb("CharacterStarCrystalPropertiesProvider::CalcProperties StarCrystal Error, CharId={0} slotId={1} starCrystalId={2}", _0024GW, key, value);
			}
		}
		_0024pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024Cbb()
	{
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024cbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
