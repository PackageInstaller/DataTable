using System;
using System.Runtime.CompilerServices;

public struct MINEPBMKGEL
{
	[CompilerGenerated]
	private int LOFEEFHHKPG__BackingField;

	[CompilerGenerated]
	private ulong ACDFGINKENL__BackingField;

	[CompilerGenerated]
	private int[] DGCPNHMBOEH__BackingField;

	[CompilerGenerated]
	private int[] KPLFFCGKCGP__BackingField;

	[CompilerGenerated]
	private bool DDIFNOCFKCP__BackingField;

	public int KBNKFGLPKGM
	{
		[CompilerGenerated]
		get
		{
			return LOFEEFHHKPG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LOFEEFHHKPG__BackingField = value;
		}
	}

	public ulong NFFKJPBFJEF
	{
		[CompilerGenerated]
		get
		{
			return ACDFGINKENL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ACDFGINKENL__BackingField = value;
		}
	}

	public int[] DOCNJLCGCPJ
	{
		[CompilerGenerated]
		get
		{
			return DGCPNHMBOEH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DGCPNHMBOEH__BackingField = value;
		}
	}

	public int[] FJJMEGJIIOG
	{
		[CompilerGenerated]
		get
		{
			return KPLFFCGKCGP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KPLFFCGKCGP__BackingField = value;
		}
	}

	public bool KGNHMMBIPBI
	{
		[CompilerGenerated]
		get
		{
			return DDIFNOCFKCP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DDIFNOCFKCP__BackingField = value;
		}
	}

	public MINEPBMKGEL(int GBIDLLLDJGL, int[] AIMMFHKIILC, bool OGNHOHKGNID = false)
	{
		KBNKFGLPKGM = GBIDLLLDJGL;
		if (AIMMFHKIILC[0] != 0)
		{
			DOCNJLCGCPJ = new int[AIMMFHKIILC.Length];
			for (int i = 0; i < AIMMFHKIILC.Length; i++)
			{
				DOCNJLCGCPJ[i] = AIMMFHKIILC[i];
			}
		}
		else
		{
			DOCNJLCGCPJ = Array.Empty<int>();
		}
		NFFKJPBFJEF = 0uL;
		FJJMEGJIIOG = Array.Empty<int>();
		KGNHMMBIPBI = OGNHOHKGNID;
	}

	public void GCOIBHGFMOC()
	{
		DOCNJLCGCPJ = Array.Empty<int>();
		FJJMEGJIIOG = Array.Empty<int>();
	}
}
