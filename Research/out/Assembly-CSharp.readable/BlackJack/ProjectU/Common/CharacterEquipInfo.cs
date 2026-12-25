using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class CharacterEquipInfo
{
	[CompilerGenerated]
	private int _0024ddA;

	[CompilerGenerated]
	private CharacterEquipType _0024DdA;

	[CompilerGenerated]
	private int _0024edA;

	[CompilerGenerated]
	private long _0024EdA;

	[CompilerGenerated]
	private int _0024fdA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024ddA;
		}
		[CompilerGenerated]
		set
		{
			_0024ddA = value;
		}
	}

	public CharacterEquipType EquipType
	{
		[CompilerGenerated]
		get
		{
			return _0024DdA;
		}
		[CompilerGenerated]
		set
		{
			_0024DdA = value;
		}
	}

	public int Section
	{
		[CompilerGenerated]
		get
		{
			return _0024edA;
		}
		[CompilerGenerated]
		set
		{
			_0024edA = value;
		}
	}

	public long ScrollInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024EdA;
		}
		[CompilerGenerated]
		set
		{
			_0024EdA = value;
		}
	}

	public int ScrollId
	{
		[CompilerGenerated]
		get
		{
			return _0024fdA;
		}
		[CompilerGenerated]
		set
		{
			_0024fdA = value;
		}
	}

	public static CharacterEquipInfo _0024vGb(int p1, CharacterEquipType p2)
	{
		int equipSectionMax = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1).EquipType2Infos.get_Item(p2).GetEquipSectionMax();
		return new CharacterEquipInfo(p1, p2, equipSectionMax);
	}

	public static CharacterEquipInfo _0024VGb(CharacterEquipInstanceInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CharacterEquipInfo characterEquipInfo = new CharacterEquipInfo(p1.m_charId, p1.m_equipType, p1.m_section);
		if (p1.m_scrollInfo != null)
		{
			characterEquipInfo.ScrollId = p1.m_scrollInfo.m_itemId;
			characterEquipInfo.ScrollInstanceId = p1.m_scrollInfo.InstanceId;
		}
		return characterEquipInfo;
	}

	protected CharacterEquipInfo(int p1, CharacterEquipType p2, int p3)
	{
		ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1).EquipType2Infos.get_Item(p2).GetEquipSectionMax();
		CharId = p1;
		EquipType = p2;
		Section = p3;
	}

	public CharacterEquipInfo(int p1, CharacterEquipType p2)
		: this(p1, p2, 1)
	{
	}

	public CharacterEquipInfo _0024wGb()
	{
		return new CharacterEquipInfo(CharId, EquipType)
		{
			Section = Section,
			ScrollInstanceId = ScrollInstanceId,
			ScrollId = ScrollId
		};
	}

	public Rarity _0024WGb(out int p1)
	{
		ConfigDataCharacterEquipInfo configDataCharacterEquipInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(CharId).EquipType2Infos.get_Item(EquipType);
		Rarity result = Rarity.Rarity_None;
		p1 = Section;
		foreach (ConfigDataCharacterEquipRarityInfo rarityInfo in configDataCharacterEquipInfo.RarityInfos)
		{
			int num = rarityInfo.Section2EnhanceInfo.Keys.Max();
			if (Section > num)
			{
				p1 = Section - num;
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
