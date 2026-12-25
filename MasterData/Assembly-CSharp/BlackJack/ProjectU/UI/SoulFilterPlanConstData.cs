using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public static class SoulFilterPlanConstData
{
	public const byte None = 0;

	public const byte SortDefault = 1;

	public const byte SortGet = 2;

	public const byte SortLevel = 4;

	public const byte SortType = 8;

	public const byte SortRarity = 16;

	public const byte SortProp = 32;

	public const byte PartHeaven = 1;

	public const byte PartEarth = 2;

	public const byte PartDesolate = 4;

	public const byte RarityR = 1;

	public const byte RaritySR = 2;

	public const byte RaritySSR = 4;

	public const byte UnLock = 1;

	public const byte Lock = 2;

	public const byte UnDiscard = 1;

	public const byte Discard = 2;

	public const byte LabelAttack = 1;

	public const byte LabelDefense = 2;

	public const byte LabelSupport = 4;

	public const byte LabelMerge = 8;

	public const byte LabelSpecial = 16;

	public const byte UnMark = 1;

	public const byte Mark = 2;

	public const byte UnEquip = 1;

	public const byte Equip = 2;

	public const byte Show = 1;

	public const byte Hide = 2;

	public const byte PropYes = 1;

	public const byte PropNo = 2;

	public const byte PropCountLess2 = 1;

	public const byte PropCount1 = 2;

	public const byte PropCount2 = 4;

	public const byte PropCount3 = 8;

	public const byte PropCount4 = 16;

	public const byte AutoDiscard = 1;

	public const byte AutoSave = 2;

	public static byte GetFilterValueByIdx(int p1)
	{
		return (byte)(1 << p1);
	}

	public static byte Rarity2FValue(this Rarity p1)
	{
		return (byte)(1 << (int)(p1 - 2));
	}

	public static byte StoneType2FValue(this SoulStoneType p1)
	{
		return (byte)(1 << (int)(p1 - 1));
	}

	public static byte StoneLabel2FValue(this SoulStoneLabel p1)
	{
		return (byte)(1 << (int)(p1 - 1));
	}
}
