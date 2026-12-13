using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterStarCrystalPropertiesProvider : CommonPropertiesProvider
{
	private int _0024DW;

	private readonly Dictionary<int, int> _0024eW;

	public CharacterStarCrystalPropertiesProvider(int _1, Dictionary<int, int> _1)
	{
		_0024DW = _1;
		_0024eW = _1;
	}

	public void _0024Abb()
	{
		_0024Pbb();
		foreach (KeyValuePair<int, int> item in _0024eW)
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
					_0024obb(new CommonPropertyInfo
					{
						Id = properties.Id,
						Value = properties.Value
					});
				}
			}
			else
			{
				DebugUtility._0024Pdb("CharacterStarCrystalPropertiesProvider::CalcProperties StarCrystal Error, CharId={0} slotId={1} starCrystalId={2}", _0024DW, key, value);
			}
		}
		_0024Nbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public void _0024bbb()
	{
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024Abb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
