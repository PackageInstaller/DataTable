using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterEquipEnchantmentPropertiesProvider : CommonPropertiesProvider
{
	private readonly CharacterEquipType _0024RW;

	private int _0024sW;

	public CharacterEquipType EquipType => _0024RW;

	public int ScrollId => _0024sW;

	public CharacterEquipEnchantmentPropertiesProvider(CharacterEquipType p1, InstanceBagItem p2)
	{
		_0024RW = p1;
		_0024sW = p2?.m_itemId ?? 0;
		_0024Ubb();
	}

	private void _0024Ubb()
	{
		_0024wBb();
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_0024sW) != null)
		{
			_0024uBb();
		}
	}

	public void _0024vbb(int p1)
	{
		_0024sW = p1;
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024wBb();
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_0024sW) != null)
		{
			_0024uBb();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
		}
	}
}
