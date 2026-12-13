using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterEquipSectionPropertiesProvider : CommonPropertiesProvider
{
	private readonly int _0024cW;

	private readonly CharacterEquipType _0024CW;

	public CharacterEquipType EquipType => _0024CW;

	public CharacterEquipSectionPropertiesProvider(int _1, CharacterEquipType _1)
	{
		_0024cW = _1;
		_0024CW = _1;
	}

	public void _0024QAb(int _1)
	{
		_0024RAb(_1);
	}

	public void _0024rAb(int _1)
	{
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024rbb();
		_0024RAb(_1);
	}

	private void _0024RAb(int _1)
	{
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_0024cW);
		if (configDataCharacterBaseInfo == null)
		{
			return;
		}
		ConfigDataCharacterEquipEnhanceInfo equipEnhanceInfo = configDataCharacterBaseInfo.GetEquipEnhanceInfo(_0024CW, _1);
		if (equipEnhanceInfo == null)
		{
			return;
		}
		foreach (CommonPropertyInfo property in equipEnhanceInfo.Properties)
		{
			_0024Pbb(new CommonPropertyInfo
			{
				Id = property.Id,
				Value = property.Value
			});
		}
		_0024pbb();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}
}
