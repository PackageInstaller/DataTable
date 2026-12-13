using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterEquipEnchantmentPropertiesProvider : CommonPropertiesProvider
{
	private readonly CharacterEquipType _0024yw;

	private int _0024Yw;

	public CharacterEquipType EquipType => _0024yw;

	public int ScrollId => _0024Yw;

	public CharacterEquipEnchantmentPropertiesProvider(CharacterEquipType _1, InstanceBagItem _1)
	{
		_0024yw = _1;
		_0024Yw = _1?.m_itemId ?? 0;
		_0024oAb();
	}

	private void _0024oAb()
	{
		_0024Pbb();
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_0024Yw) != null)
		{
			_0024Nbb();
		}
	}

	public void _0024OAb(int _1)
	{
		_0024Yw = _1;
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024Pbb();
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_0024Yw) != null)
		{
			_0024Nbb();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
		}
	}
}
