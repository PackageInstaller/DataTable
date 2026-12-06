using System;
using System.Runtime.CompilerServices;

public sealed class JKEOKCKGDEF
{
	[CompilerGenerated]
	private readonly int NDEOKKPDBGC__BackingField;

	[CompilerGenerated]
	private readonly float IICBJKLPEEA__BackingField;

	[CompilerGenerated]
	private readonly float DBBLIFEPOEO__BackingField;

	public int MBEPNKBIGEC
	{
		[CompilerGenerated]
		get
		{
			return NDEOKKPDBGC__BackingField;
		}
	}

	public float KLJGGGHONNB
	{
		[CompilerGenerated]
		get
		{
			return IICBJKLPEEA__BackingField;
		}
	}

	public float HNJJNHGKNFI
	{
		[CompilerGenerated]
		get
		{
			return DBBLIFEPOEO__BackingField;
		}
	}

	public static float EPJOMFBOBCJ(float DOKALDJOPDF)
	{
		return (float)Math.Round(DOKALDJOPDF * 10f, MidpointRounding.AwayFromZero) / 10f;
	}

	public bool EOLLBGCNKEK(float DOKALDJOPDF)
	{
		float num = EPJOMFBOBCJ(DOKALDJOPDF);
		if (num >= EPJOMFBOBCJ(KLJGGGHONNB))
		{
			return num <= EPJOMFBOBCJ(HNJJNHGKNFI);
		}
		return false;
	}

	public JKEOKCKGDEF(int HPHAFMGIFKK, float AMEBPAOJMBF, float MIDGCGLFIIM)
	{
		NDEOKKPDBGC__BackingField = HPHAFMGIFKK;
		IICBJKLPEEA__BackingField = AMEBPAOJMBF;
		DBBLIFEPOEO__BackingField = MIDGCGLFIIM;
	}
}
