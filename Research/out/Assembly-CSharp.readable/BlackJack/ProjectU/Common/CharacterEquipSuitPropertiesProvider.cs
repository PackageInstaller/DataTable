using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterEquipSuitPropertiesProvider : CommonPropertiesProvider
{
	private readonly int _0024TW;

	private int _0024uW;

	public CharacterEquipSuitPropertiesProvider(int p1)
	{
		_0024TW = p1;
	}

	public void _0024xbb(int p1)
	{
		_0024ybb(p1);
	}

	public void _0024Xbb(int p1)
	{
		_0024wBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024ybb(p1);
	}

	private void _0024ybb(int p1)
	{
		_0024uW = p1;
		foreach (ConfigDataCharacterEquipSuitInfo item in _0024zbb())
		{
			foreach (CommonPropertyInfo property in item.Properties)
			{
				_0024UBb(new CommonPropertyInfo
				{
					Id = property.Id,
					Value = property.Value
				});
			}
		}
		_0024uBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public IEnumerable<int> _0024Ybb()
	{
		List<int> list = new List<int>();
		foreach (ConfigDataCharacterEquipSuitInfo item in _0024zbb())
		{
			list.Add(item.ActorBuffId);
		}
		return list;
	}

	public List<ConfigDataCharacterEquipSuitInfo> _0024zbb()
	{
		List<ConfigDataCharacterEquipSuitInfo> list = new List<ConfigDataCharacterEquipSuitInfo>();
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_0024TW);
		if (configDataCharacterBaseInfo != null)
		{
			for (int i = 0; i < configDataCharacterBaseInfo.EquipSuitIds.Count; i++)
			{
				ConfigDataCharacterEquipSuitInfo configDataCharacterEquipSuitInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEquipSuitInfo(configDataCharacterBaseInfo.EquipSuitIds.get_Item(i));
				if (configDataCharacterEquipSuitInfo.Section <= _0024uW)
				{
					list.Add(configDataCharacterEquipSuitInfo);
				}
			}
		}
		return list;
	}
}
