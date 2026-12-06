using System;
using System.Runtime.CompilerServices;

public class IKGHFAOKOCG
{
	private const uint AKNLADEHCOI = 1u;

	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private readonly uint GGIBMDEDJKI__BackingField;

	[CompilerGenerated]
	private readonly string JJKBEAIEPPH__BackingField;

	[CompilerGenerated]
	private readonly string FCPJNOGHGAO__BackingField;

	[CompilerGenerated]
	private readonly string JJIFELONEBC__BackingField;

	[CompilerGenerated]
	private readonly string LGNCMMPLPAA__BackingField;

	[CompilerGenerated]
	private readonly uint AJPPEMHJLMO__BackingField;

	[CompilerGenerated]
	private uint BPAHEJGNMAE__BackingField;

	[CompilerGenerated]
	private readonly uint AHBHHIBFHPE__BackingField;

	public uint BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
	}

	public uint NLCEOGLCJCH
	{
		[CompilerGenerated]
		get
		{
			return GGIBMDEDJKI__BackingField;
		}
	}

	public string EIJHCFIFEOE
	{
		[CompilerGenerated]
		get
		{
			return JJKBEAIEPPH__BackingField;
		}
	}

	public string MOMDNMIEKKE
	{
		[CompilerGenerated]
		get
		{
			return FCPJNOGHGAO__BackingField;
		}
	}

	public string PNKOHEKIGCP
	{
		[CompilerGenerated]
		get
		{
			return JJIFELONEBC__BackingField;
		}
	}

	public string ICEANNMBOCO
	{
		[CompilerGenerated]
		get
		{
			return LGNCMMPLPAA__BackingField;
		}
	}

	public uint MNNAJCJBGPO
	{
		[CompilerGenerated]
		get
		{
			return AJPPEMHJLMO__BackingField;
		}
	}

	public uint JNJADJHHPID
	{
		[CompilerGenerated]
		get
		{
			return BPAHEJGNMAE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BPAHEJGNMAE__BackingField = value;
		}
	}

	public uint FPMMFNNBHCI
	{
		[CompilerGenerated]
		get
		{
			return AHBHHIBFHPE__BackingField;
		}
	}

	public bool EBCOLLOBEGN
	{
		get
		{
			if (NLCEOGLCJCH == 1)
			{
				return FPMMFNNBHCI != 0;
			}
			return false;
		}
	}

	public bool OPABPJIDHKN => JNJADJHHPID >= MNNAJCJBGPO;

	public int GBJEMBPDNAG
	{
		get
		{
			if (EBCOLLOBEGN && JNJADJHHPID < FPMMFNNBHCI)
			{
				return (int)(FPMMFNNBHCI - JNJADJHHPID);
			}
			return 0;
		}
	}

	public IKGHFAOKOCG(uint IHCHOJFOAAJ, uint PAPJDGEPNMB, string BGHNGDJOPPC, string MLFAICGELIL, string MOJFFFDCIOM, string BJLEOIPFPBO)
	{
		EEHILFMHHOH__BackingField = IHCHOJFOAAJ;
		GGIBMDEDJKI__BackingField = PAPJDGEPNMB;
		JJKBEAIEPPH__BackingField = BGHNGDJOPPC ?? string.Empty;
		FCPJNOGHGAO__BackingField = MLFAICGELIL ?? string.Empty;
		JJIFELONEBC__BackingField = MOJFFFDCIOM ?? string.Empty;
		LGNCMMPLPAA__BackingField = BJLEOIPFPBO ?? string.Empty;
		uint.TryParse(EIJHCFIFEOE, out var result);
		AJPPEMHJLMO__BackingField = Math.Max(result, 1u);
		AHBHHIBFHPE__BackingField = ((NLCEOGLCJCH == 1) ? result : 0u);
	}

	public void NHNJKIAMACP(uint DEFOAMHMDLH)
	{
		JNJADJHHPID = DEFOAMHMDLH;
	}

	public void KEIKDONNFBL()
	{
		JNJADJHHPID = 0u;
	}
}
