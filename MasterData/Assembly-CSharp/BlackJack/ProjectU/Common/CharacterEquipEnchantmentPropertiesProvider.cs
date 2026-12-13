using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterEquipEnchantmentPropertiesProvider : CommonPropertiesProvider
{
	private readonly CharacterEquipType _0024bW;

	private int _0024BW;

	public CharacterEquipType EquipType => _0024bW;

	public int ScrollId => _0024BW;

	public CharacterEquipEnchantmentPropertiesProvider(CharacterEquipType _1, InstanceBagItem _1)
	{
		_0024bW = _1;
		_0024BW = _1?.m_itemId ?? 0;
		_0024PAb();
	}

	private void _0024PAb()
	{
		_0024rbb();
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_0024BW) != null)
		{
			_0024pbb();
		}
	}

	public void _0024qAb(int _1)
	{
		_0024BW = _1;
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024rbb();
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_0024BW) != null)
		{
			_0024pbb();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
		}
	}
}
