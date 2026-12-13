using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterEquipSuitPropertiesProvider : CommonPropertiesProvider
{
	private readonly int _0024dW;

	private int _0024DW;

	public CharacterEquipSuitPropertiesProvider(int _1)
	{
		_0024dW = _1;
	}

	public void _0024sAb(int _1)
	{
		_0024tAb(_1);
	}

	public void _0024SAb(int _1)
	{
		_0024rbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024tAb(_1);
	}

	private void _0024tAb(int _1)
	{
		_0024DW = _1;
		foreach (ConfigDataCharacterEquipSuitInfo item in _0024uAb())
		{
			foreach (CommonPropertyInfo property in item.Properties)
			{
				_0024Pbb(new CommonPropertyInfo
				{
					Id = property.Id,
					Value = property.Value
				});
			}
		}
		_0024pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	public IEnumerable<int> _0024TAb()
	{
		List<int> list = new List<int>();
		foreach (ConfigDataCharacterEquipSuitInfo item in _0024uAb())
		{
			list.Add(item.ActorBuffId);
		}
		return list;
	}

	public List<ConfigDataCharacterEquipSuitInfo> _0024uAb()
	{
		List<ConfigDataCharacterEquipSuitInfo> list = new List<ConfigDataCharacterEquipSuitInfo>();
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_0024dW);
		if (configDataCharacterBaseInfo != null)
		{
			for (int i = 0; i < configDataCharacterBaseInfo.EquipSuitIds.Count; i++)
			{
				ConfigDataCharacterEquipSuitInfo configDataCharacterEquipSuitInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEquipSuitInfo(configDataCharacterBaseInfo.EquipSuitIds.get_Item(i));
				if (configDataCharacterEquipSuitInfo.Section <= _0024DW)
				{
					list.Add(configDataCharacterEquipSuitInfo);
				}
			}
		}
		return list;
	}
}
