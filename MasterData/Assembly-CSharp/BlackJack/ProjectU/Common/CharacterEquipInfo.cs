using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class CharacterEquipInfo
{
	[CompilerGenerated]
	private int _0024lCA;

	[CompilerGenerated]
	private CharacterEquipType _0024LCA;

	[CompilerGenerated]
	private int _0024mCA;

	[CompilerGenerated]
	private long _0024MCA;

	[CompilerGenerated]
	private int _0024nCA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024lCA;
		}
		[CompilerGenerated]
		set
		{
			_0024lCA = value;
		}
	}

	public CharacterEquipType EquipType
	{
		[CompilerGenerated]
		get
		{
			return _0024LCA;
		}
		[CompilerGenerated]
		set
		{
			_0024LCA = value;
		}
	}

	public int Section
	{
		[CompilerGenerated]
		get
		{
			return _0024mCA;
		}
		[CompilerGenerated]
		set
		{
			_0024mCA = value;
		}
	}

	public long ScrollInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024MCA;
		}
		[CompilerGenerated]
		set
		{
			_0024MCA = value;
		}
	}

	public int ScrollId
	{
		[CompilerGenerated]
		get
		{
			return _0024nCA;
		}
		[CompilerGenerated]
		set
		{
			_0024nCA = value;
		}
	}

	public static CharacterEquipInfo _0024pgb(int _1, CharacterEquipType _1)
	{
		int equipSectionMax = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1).EquipType2Infos.get_Item(_1).GetEquipSectionMax();
		return new CharacterEquipInfo(_1, _1, equipSectionMax);
	}

	public static CharacterEquipInfo _0024Pgb(CharacterEquipInstanceInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CharacterEquipInfo characterEquipInfo = new CharacterEquipInfo(_1.m_charId, _1.m_equipType, _1.m_section);
		if (_1.m_scrollInfo != null)
		{
			characterEquipInfo.ScrollId = _1.m_scrollInfo.m_itemId;
			characterEquipInfo.ScrollInstanceId = _1.m_scrollInfo.InstanceId;
		}
		return characterEquipInfo;
	}

	protected CharacterEquipInfo(int _1, CharacterEquipType _1, int _1)
	{
		ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1).EquipType2Infos.get_Item(_1).GetEquipSectionMax();
		CharId = _1;
		EquipType = _1;
		Section = _1;
	}

	public CharacterEquipInfo(int _1, CharacterEquipType _1)
		: this(_1, _1, 1)
	{
	}

	public CharacterEquipInfo _0024qgb()
	{
		return new CharacterEquipInfo(CharId, EquipType)
		{
			Section = Section,
			ScrollInstanceId = ScrollInstanceId,
			ScrollId = ScrollId
		};
	}

	public Rarity _0024Qgb(out int _1)
	{
		ConfigDataCharacterEquipInfo configDataCharacterEquipInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(CharId).EquipType2Infos.get_Item(EquipType);
		Rarity result = Rarity.Rarity_None;
		_1 = Section;
		foreach (ConfigDataCharacterEquipRarityInfo rarityInfo in configDataCharacterEquipInfo.RarityInfos)
		{
			int num = rarityInfo.Section2EnhanceInfo.Keys.Max();
			if (Section > num)
			{
				_1 = Section - num;
			}
			if (num >= Section)
			{
				result = rarityInfo.Rarity;
				break;
			}
		}
		return result;
	}
}
