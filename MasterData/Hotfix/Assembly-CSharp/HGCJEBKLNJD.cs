using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class HGCJEBKLNJD : OPMNBKMCBHA
{
	[CompilerGenerated]
	private uint GIFHCINBPCE__BackingField;

	[CompilerGenerated]
	private FNMJHICJPND JCCOLHFMMEK__BackingField;

	[CompilerGenerated]
	private bool NFDOKANHIMJ__BackingField;

	public uint PPJLBADPBMB
	{
		[CompilerGenerated]
		get
		{
			return GIFHCINBPCE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GIFHCINBPCE__BackingField = value;
		}
	}

	public FNMJHICJPND IFNCGCIFGOP
	{
		[CompilerGenerated]
		get
		{
			return JCCOLHFMMEK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JCCOLHFMMEK__BackingField = value;
		}
	}

	public bool IHMDDMPDIPC
	{
		[CompilerGenerated]
		get
		{
			return NFDOKANHIMJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NFDOKANHIMJ__BackingField = value;
		}
	}

	public void CNOJEBGJKCK(MCKACCDGFAN.NKPJEFABGOO.GIELDAMBHKC GLJCEGGBFHC)
	{
		IFNCGCIFGOP = (FNMJHICJPND)GLJCEGGBFHC.NLCEOGLCJCH;
		if (IFNCGCIFGOP == FNMJHICJPND.InterimSpawn && GLJCEGGBFHC.BAKDNICPCLE != 0)
		{
			IFNCGCIFGOP = FNMJHICJPND.Base;
		}
		PPJLBADPBMB = EFBEMALADAI.AKLIOGMOBCK((uint)IFNCGCIFGOP);
		IHMDDMPDIPC = true;
		if (IFNCGCIFGOP == FNMJHICJPND.InterimSpawn)
		{
			IHMDDMPDIPC = GLJCEGGBFHC.BAKDNICPCLE == 0;
		}
	}

	public HGCJEBKLNJD()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool FHDDGKIGIJL(PNDKIMMLKGH OCKGJEECIDH)
	{
		if (IHMDDMPDIPC)
		{
			return OCKGJEECIDH == PNDKIMMLKGH.Teleport;
		}
		return false;
	}

	public void GPFBPJIDAJP(ODOGLAAOEFG OHOBGIGFMNL)
	{
	}

	public void ACOBOBPKIPN(List<NAPFNNDCNOA> JPFCMHEDDEJ)
	{
	}

	public void DBOABIIKNMH(List<PNDKIMMLKGH> JPFCMHEDDEJ)
	{
		if (JPFCMHEDDEJ != null && IHMDDMPDIPC)
		{
			JPFCMHEDDEJ.Add(PNDKIMMLKGH.Teleport);
		}
	}

	public bool CHBHOGIHKEB(NAPFNNDCNOA OMDPMFDBGBO)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}
