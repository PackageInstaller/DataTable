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

	public static int GetHeadPortrait(long p1)
	{
		return Convert.ToInt32(p1 >> 32);
	}

	public static int GetCharSkin(long p1)
	{
		return Convert.ToInt32((p1 & 0xFFFF0000u) >> 16);
	}

	public static int GetCharRarity(long p1)
	{
		return Convert.ToInt32((p1 & 0xE000) >> 13);
	}

	public static int GetHeadFrame(long p1)
	{
		return Convert.ToInt32(p1 & 0x1FFF);
	}

	public static long GenerateHeadIcon(int p1, int p2)
	{
		return ((long)p1 << 32) | (uint)(p2 & 0x1FFF);
	}

	public static void SetHeadPortrait(ref long p1, int p2)
	{
		p1 = ((long)p2 << 32) | (uint)(GetCharSkin(p1) << 16) | (uint)(GetCharRarity(p1) << 13) | (uint)GetHeadFrame(p1);
	}

	public static void SetCharSkin(ref long p1, int p2)
	{
		p1 = ((long)GetHeadPortrait(p1) << 32) | ((p2 << 16) & 0xFFFF0000u) | (uint)(GetCharRarity(p1) << 13) | (uint)GetHeadFrame(p1);
	}

	public static void SetCharRarity(ref long p1, int p2)
	{
		p1 = ((long)GetHeadPortrait(p1) << 32) | (uint)(GetCharSkin(p1) << 16) | (uint)((p2 << 13) & 0xE000) | (uint)GetHeadFrame(p1);
	}

	public static void SetHeadFrame(ref long p1, int p2)
	{
		p1 = ((long)GetHeadPortrait(p1) << 32) | (uint)(GetCharSkin(p1) << 16) | (uint)(GetCharRarity(p1) << 13) | (uint)(p2 & 0x1FFF);
	}
}
