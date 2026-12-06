using System;

public sealed class IINPFFFKMJK
{
	public const int AOKDNEABDDG = 4;

	private readonly int OGBMEJAGOOK;

	private bool HBEMINHNHFF;

	private uint KLHIDKEECIG;

	public bool IIIIEDEGGIB => HBEMINHNHFF;

	public uint DJHJGLGBMDH => KLHIDKEECIG;

	public void GGMBBFPLMHH()
	{
		HBEMINHNHFF = false;
		KLHIDKEECIG = 0u;
	}

	public void ICELIPEMOCJ(uint MAGNOBPIFHH)
	{
		KLHIDKEECIG = MAGNOBPIFHH;
		HBEMINHNHFF = true;
	}

	public IINPFFFKMJK(int BKJBJFLIEOE = 4)
	{
		OGBMEJAGOOK = ((BKJBJFLIEOE <= 0) ? 1 : BKJBJFLIEOE);
	}

	public uint CNBOIAFLMAA(uint IMHFNBGNMIO)
	{
		if (!HBEMINHNHFF)
		{
			return 0u;
		}
		int num = (int)(IMHFNBGNMIO - KLHIDKEECIG);
		if (num <= 0)
		{
			return 0u;
		}
		return (uint)num;
	}

	public int AGPOFPMAEOC(uint IMHFNBGNMIO)
	{
		if (!HBEMINHNHFF)
		{
			ICELIPEMOCJ(IMHFNBGNMIO);
			return 0;
		}
		int num = (int)(IMHFNBGNMIO - KLHIDKEECIG);
		if (num <= 0)
		{
			return 0;
		}
		int num2 = Math.Min(num, OGBMEJAGOOK);
		KLHIDKEECIG += (uint)num2;
		return num2;
	}
}
