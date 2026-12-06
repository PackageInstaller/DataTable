using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class KDNNBAMPDFN : OPMNBKMCBHA
{
	[CompilerGenerated]
	private uint GIFHCINBPCE__BackingField;

	[CompilerGenerated]
	private uint JBENMILKFND__BackingField;

	private FNMJHICJPND FGJJLGHOHLK;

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

	public FNMJHICJPND IFNCGCIFGOP => FGJJLGHOHLK;

	public uint LNIEMPOKDBL
	{
		[CompilerGenerated]
		get
		{
			return JBENMILKFND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JBENMILKFND__BackingField = value;
		}
	}

	public uint FDHNMJPIAIE => 1u;

	public bool GNDFNDONLEG => LNIEMPOKDBL >= FDHNMJPIAIE;

	public void GPFBPJIDAJP(ODOGLAAOEFG OHOBGIGFMNL)
	{
	}

	public void DBOABIIKNMH(List<PNDKIMMLKGH> JPFCMHEDDEJ)
	{
		if (JPFCMHEDDEJ != null && !GNDFNDONLEG)
		{
			JPFCMHEDDEJ.Add(PNDKIMMLKGH.Teleport);
		}
	}

	public void ACOBOBPKIPN(List<NAPFNNDCNOA> JPFCMHEDDEJ)
	{
	}

	public bool CHBHOGIHKEB(NAPFNNDCNOA OMDPMFDBGBO)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public KDNNBAMPDFN()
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
		if (!GNDFNDONLEG)
		{
			return OCKGJEECIDH == PNDKIMMLKGH.Teleport;
		}
		return false;
	}

	public void CNOJEBGJKCK(MCKACCDGFAN.NKPJEFABGOO.GIELDAMBHKC GLJCEGGBFHC)
	{
		LNIEMPOKDBL = GLJCEGGBFHC.BAKDNICPCLE;
		if (GNDFNDONLEG)
		{
			FGJJLGHOHLK = FNMJHICJPND.Base;
			PPJLBADPBMB = EFBEMALADAI.AKLIOGMOBCK((uint)FGJJLGHOHLK);
		}
		else
		{
			PPJLBADPBMB = EFBEMALADAI.AKLIOGMOBCK(GLJCEGGBFHC.NLCEOGLCJCH);
			FGJJLGHOHLK = (FNMJHICJPND)GLJCEGGBFHC.NLCEOGLCJCH;
		}
	}
}
