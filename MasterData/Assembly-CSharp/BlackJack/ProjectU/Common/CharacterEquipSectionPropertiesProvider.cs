using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterEquipSectionPropertiesProvider : CommonPropertiesProvider
{
	private readonly int _0024zw;

	private readonly CharacterEquipType _0024Zw;

	public CharacterEquipType EquipType => _0024Zw;

	public CharacterEquipSectionPropertiesProvider(int _1, CharacterEquipType _1)
	{
		_0024zw = _1;
		_0024Zw = _1;
	}

	public void _0024pAb(int _1)
	{
		_0024qAb(_1);
	}

	public void _0024PAb(int _1)
	{
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024Pbb();
		_0024qAb(_1);
	}

	private void _0024qAb(int _1)
	{
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_0024zw);
		if (configDataCharacterBaseInfo == null)
		{
			return;
		}
		ConfigDataCharacterEquipEnhanceInfo equipEnhanceInfo = configDataCharacterBaseInfo.GetEquipEnhanceInfo(_0024Zw, _1);
		if (equipEnhanceInfo == null)
		{
			return;
		}
		foreach (CommonPropertyInfo property in equipEnhanceInfo.Properties)
		{
			_0024obb(new CommonPropertyInfo
			{
				Id = property.Id,
				Value = property.Value
			});
		}
		_0024Nbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
