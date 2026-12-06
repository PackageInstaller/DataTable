using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public class EMIACFMKPOJ : CDOCGMCGJEP
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct DPEKLDPLNKL
	{
		public int idx;

		public string[] content;
	}

	[CompilerGenerated]
	private CEHLJPFLKEE HFAOPKBADHC__BackingField;

	[CompilerGenerated]
	private DKKCLPNLJGG KCPDNMOHDOB__BackingField;

	[CompilerGenerated]
	private uint HDMLOMBPOAO__BackingField;

	[CompilerGenerated]
	private uint AMPMMKJBDME__BackingField;

	[CompilerGenerated]
	private uint CPBHHGHBEAH__BackingField;

	[CompilerGenerated]
	private uint IKAMFDIIMAJ__BackingField;

	[CompilerGenerated]
	private uint ODMLKPLFKFK__BackingField;

	[CompilerGenerated]
	private uint KGBHOAEIIGO__BackingField;

	[CompilerGenerated]
	private bool BIDDCFMEKIF__BackingField;

	public CEHLJPFLKEE BHJJHABHLIL
	{
		[CompilerGenerated]
		get
		{
			return HFAOPKBADHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HFAOPKBADHC__BackingField = value;
		}
	}

	public DKKCLPNLJGG AMAINBNGKAK
	{
		[CompilerGenerated]
		get
		{
			return KCPDNMOHDOB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KCPDNMOHDOB__BackingField = value;
		}
	}

	public uint BNGAFAFHNIC
	{
		[CompilerGenerated]
		get
		{
			return HDMLOMBPOAO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HDMLOMBPOAO__BackingField = value;
		}
	}

	public uint ODKLNKPHKOG
	{
		[CompilerGenerated]
		get
		{
			return AMPMMKJBDME__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AMPMMKJBDME__BackingField = value;
		}
	}

	public uint JHBLOONIDLA
	{
		[CompilerGenerated]
		get
		{
			return CPBHHGHBEAH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CPBHHGHBEAH__BackingField = value;
		}
	}

	public uint LPCOPBNPBHO
	{
		[CompilerGenerated]
		get
		{
			return IKAMFDIIMAJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IKAMFDIIMAJ__BackingField = value;
		}
	}

	public uint DIICNFHDBNM
	{
		[CompilerGenerated]
		get
		{
			return ODMLKPLFKFK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ODMLKPLFKFK__BackingField = value;
		}
	}

	public uint KMCIMCMKOON
	{
		[CompilerGenerated]
		get
		{
			return KGBHOAEIIGO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KGBHOAEIIGO__BackingField = value;
		}
	}

	public bool IEDIKCBCLPI
	{
		[CompilerGenerated]
		get
		{
			return BIDDCFMEKIF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BIDDCFMEKIF__BackingField = value;
		}
	}

	[CompilerGenerated]
	internal static string GOJDPHPEJHL(ref DPEKLDPLNKL P_0)
	{
		if (P_0.idx >= P_0.content.Length)
		{
			return string.Empty;
		}
		return P_0.content[P_0.idx++];
	}

	public void GCOIBHGFMOC()
	{
	}

	public void MHNDHHHNDFB(string[] FCMKJABEDAA, DKKCLPNLJGG FJPEDDJOIPP)
	{
		DPEKLDPLNKL dPEKLDPLNKL = default;
		dPEKLDPLNKL.content = FCMKJABEDAA;
		AMAINBNGKAK = FJPEDDJOIPP;
		dPEKLDPLNKL.idx = 0;
		BHJJHABHLIL = GOJDPHPEJHL(ref dPEKLDPLNKL).CDDOOMEOCPC<CEHLJPFLKEE>();
		BNGAFAFHNIC = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(GOJDPHPEJHL(ref dPEKLDPLNKL).BBIDCLOJABF());
		ODKLNKPHKOG = MFDEJHDHNOF(OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(GOJDPHPEJHL(ref dPEKLDPLNKL).BBIDCLOJABF()));
		JHBLOONIDLA = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(GOJDPHPEJHL(ref dPEKLDPLNKL).BBIDCLOJABF());
		LPCOPBNPBHO = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(GOJDPHPEJHL(ref dPEKLDPLNKL).BBIDCLOJABF());
		DIICNFHDBNM = MFDEJHDHNOF(OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(GOJDPHPEJHL(ref dPEKLDPLNKL).BBIDCLOJABF()));
		KMCIMCMKOON = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(GOJDPHPEJHL(ref dPEKLDPLNKL).BBIDCLOJABF());
		IEDIKCBCLPI = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(GOJDPHPEJHL(ref dPEKLDPLNKL).BBIDCLOJABF());
	}

	private static uint MFDEJHDHNOF(int GOPPIEMNKPA)
	{
		if (GOPPIEMNKPA <= 0)
		{
			return 0u;
		}
		return (uint)(1 << GOPPIEMNKPA - 1);
	}
}
