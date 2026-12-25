using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterStarCrystalPropertiesProvider : CommonPropertiesProvider
{
	private int _0024xW;

	private readonly Dictionary<int, int> _0024XW;

	public CharacterStarCrystalPropertiesProvider(int p1, Dictionary<int, int> p2)
	{
		_0024xW = p1;
		_0024XW = p2;
	}

	public void _0024hBb()
	{
		_0024wBb();
		foreach (KeyValuePair<int, int> item in _0024XW)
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
					_0024UBb(new CommonPropertyInfo
					{
						Id = properties.Id,
						Value = properties.Value
					});
				}
			}
			else
			{
				DebugUtility._0024WDb("CharacterStarCrystalPropertiesProvider::CalcProperties StarCrystal Error, CharId={0} slotId={1} starCrystalId={2}", _0024xW, key, value);
			}
		}
		_0024uBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024HBb()
	{
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024hBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
