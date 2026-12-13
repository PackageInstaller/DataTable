using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterEquipSuitPropertiesProvider : CommonPropertiesProvider
{
	private readonly int _0024aW;

	private int _0024AW;

	public CharacterEquipSuitPropertiesProvider(int _1)
	{
		_0024aW = _1;
	}

	public void _0024QAb(int _1)
	{
		_0024RAb(_1);
	}

	public void _0024rAb(int _1)
	{
		_0024Pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024RAb(_1);
	}

	private void _0024RAb(int _1)
	{
		_0024AW = _1;
		foreach (ConfigDataCharacterEquipSuitInfo item in _0024SAb())
		{
			foreach (CommonPropertyInfo property in item.Properties)
			{
				_0024obb(new CommonPropertyInfo
				{
					Id = property.Id,
					Value = property.Value
				});
			}
		}
		_0024Nbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public IEnumerable<int> _0024sAb()
	{
		List<int> list = new List<int>();
		foreach (ConfigDataCharacterEquipSuitInfo item in _0024SAb())
		{
			list.Add(item.ActorBuffId);
		}
		return list;
	}

	public List<ConfigDataCharacterEquipSuitInfo> _0024SAb()
	{
		List<ConfigDataCharacterEquipSuitInfo> list = new List<ConfigDataCharacterEquipSuitInfo>();
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_0024aW);
		if (configDataCharacterBaseInfo != null)
		{
			for (int i = 0; i < configDataCharacterBaseInfo.EquipSuitIds.Count; i++)
			{
				ConfigDataCharacterEquipSuitInfo configDataCharacterEquipSuitInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEquipSuitInfo(configDataCharacterBaseInfo.EquipSuitIds.get_Item(i));
				if (configDataCharacterEquipSuitInfo.Section <= _0024AW)
				{
					list.Add(configDataCharacterEquipSuitInfo);
				}
			}
		}
		return list;
	}
}
