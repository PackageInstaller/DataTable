using System;

namespace BlackJack.UtilityTools;

public class HeadIconTools
{
	private const int HeadPortraitOffsetBit = 32;

	private const uint CharSkinBitMask = 4294901760u;

	private const int CharSkinOffsetBit = 16;

	private const int CharRarityMask = 57344;

	private const int CharRarityOffsetBit = 13;

	private const int HeadFrameBitMask = 8191;

	public static long MaxHeadPortraitId => 4294967295L;

	public static int MaxHeadFrameId => 8191;

	public static int GetHeadPortrait(long _1)
	{
		return Convert.ToInt32(_1 >> 32);
	}

	public static int GetCharSkin(long _1)
	{
		return Convert.ToInt32((_1 & 0xFFFF0000u) >> 16);
	}

	public static int GetCharRarity(long _1)
	{
		return Convert.ToInt32((_1 & 0xE000) >> 13);
	}

	public static int GetHeadFrame(long _1)
	{
		return Convert.ToInt32(_1 & 0x1FFF);
	}

	public static long GenerateHeadIcon(int _1, int _1)
	{
		return ((long)_1 << 32) | (uint)(_1 & 0x1FFF);
	}

	public static void SetHeadPortrait(ref long _1, int _1)
	{
		_1 = ((long)_1 << 32) | (uint)(GetCharSkin(_1) << 16) | (uint)(GetCharRarity(_1) << 13) | (uint)GetHeadFrame(_1);
	}

	public static void SetCharSkin(ref long _1, int _1)
	{
		_1 = ((long)GetHeadPortrait(_1) << 32) | ((_1 << 16) & 0xFFFF0000u) | (uint)(GetCharRarity(_1) << 13) | (uint)GetHeadFrame(_1);
	}

	public static void SetCharRarity(ref long _1, int _1)
	{
		_1 = ((long)GetHeadPortrait(_1) << 32) | (uint)(GetCharSkin(_1) << 16) | (uint)((_1 << 13) & 0xE000) | (uint)GetHeadFrame(_1);
	}

	public static void SetHeadFrame(ref long _1, int _1)
	{
		_1 = ((long)GetHeadPortrait(_1) << 32) | (uint)(GetCharSkin(_1) << 16) | (uint)(GetCharRarity(_1) << 13) | (uint)(_1 & 0x1FFF);
	}
}
