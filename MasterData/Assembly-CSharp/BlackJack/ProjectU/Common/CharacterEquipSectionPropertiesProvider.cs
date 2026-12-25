using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterEquipSectionPropertiesProvider : CommonPropertiesProvider
{
	private readonly int _0024SW;

	private readonly CharacterEquipType _0024tW;

	public CharacterEquipType EquipType => _0024tW;

	public CharacterEquipSectionPropertiesProvider(int p1, CharacterEquipType p2)
	{
		_0024SW = p1;
		_0024tW = p2;
	}

	public void _0024Vbb(int p1)
	{
		_0024Wbb(p1);
	}

	public void _0024wbb(int p1)
	{
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024wBb();
		_0024Wbb(p1);
	}

	private void _0024Wbb(int p1)
	{
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_0024SW);
		if (configDataCharacterBaseInfo == null)
		{
			return;
		}
		ConfigDataCharacterEquipEnhanceInfo equipEnhanceInfo = configDataCharacterBaseInfo.GetEquipEnhanceInfo(_0024tW, p1);
		if (equipEnhanceInfo == null)
		{
			return;
		}
		foreach (CommonPropertyInfo property in equipEnhanceInfo.Properties)
		{
			_0024UBb(new CommonPropertyInfo
			{
				Id = property.Id,
				Value = property.Value
			});
		}
		_0024uBb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
