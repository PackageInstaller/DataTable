using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.Battle.Meta;

internal class APDBLHDCDNG : HKMGFDHAMJH, AGJJAJMOEEO, ADBLGNPIBCJ
{
	[Flags]
	public enum MNDMBNFECCM
	{
		None = 0,
		Positive = 1,
		Negative = 2,
		Crowd = 4
	}

	[CompilerGenerated]
	private Unique HJECIPAHCOM__BackingField;

	[CompilerGenerated]
	private uint PDPMDLFAKGG__BackingField;

	[CompilerGenerated]
	private MNDMBNFECCM ACDFGINKENL__BackingField;

	[CompilerGenerated]
	private uint OJDABNNJIEO__BackingField;

	public uint GGKKGFIGDFN;

	[CompilerGenerated]
	private uint APGKOKHJMPM__BackingField;

	public Unique KKGEHCPMFDC
	{
		[CompilerGenerated]
		get
		{
			return HJECIPAHCOM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HJECIPAHCOM__BackingField = value;
		}
	}

	public uint MCECGOJNAPA
	{
		[CompilerGenerated]
		get
		{
			return PDPMDLFAKGG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PDPMDLFAKGG__BackingField = value;
		}
	}

	public MNDMBNFECCM NFFKJPBFJEF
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

	public uint NGPABPFGPOL
	{
		[CompilerGenerated]
		get
		{
			return OJDABNNJIEO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OJDABNNJIEO__BackingField = value;
		}
	}

	public uint PHLCGOHMEBK
	{
		[CompilerGenerated]
		get
		{
			return APGKOKHJMPM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			APGKOKHJMPM__BackingField = value;
		}
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		KKGEHCPMFDC = default;
		MCECGOJNAPA = 0u;
		NFFKJPBFJEF = MNDMBNFECCM.None;
		NGPABPFGPOL = 0u;
		GGKKGFIGDFN = 0u;
		PHLCGOHMEBK = 0u;
	}

	public override string ToString()
	{
		return $"makerUID:{CHOJAILHNIJ.ID} targetUID:{KKGEHCPMFDC.ID} BuffId:{MCECGOJNAPA} buff类型{NFFKJPBFJEF} buff层数{NGPABPFGPOL} 实际添加层数:{GGKKGFIGDFN}";
	}

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<IIMKPNPMJEE>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public static bool FFELFKCPFLA(int KHNALIKDEAC, MNDMBNFECCM COMOPPJNCBP)
	{
		return KHNALIKDEAC switch
		{
			1 => (COMOPPJNCBP & MNDMBNFECCM.Positive) == MNDMBNFECCM.Positive, 
			2 => (COMOPPJNCBP & MNDMBNFECCM.Negative) == MNDMBNFECCM.Negative, 
			3 => (COMOPPJNCBP & MNDMBNFECCM.Crowd) == MNDMBNFECCM.Crowd, 
			_ => false, 
		};
	}

	public APDBLHDCDNG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		/*Error near IL_0003: Unknown opcode: 0x78*/;
	}

	public IIMKPNPMJEE LICGBPHAPCF(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new IIMKPNPMJEE
		{
			NDLNINNCHLP = BDGJGCDKGEF(MLJAAIOBKGA),
			KKGEHCPMFDC = KKGEHCPMFDC,
			MCECGOJNAPA = MCECGOJNAPA,
			NFFKJPBFJEF = (int)NFFKJPBFJEF,
			NGPABPFGPOL = NGPABPFGPOL,
			GGKKGFIGDFN = GGKKGFIGDFN,
			PHLCGOHMEBK = PHLCGOHMEBK
		};
	}

	public static void MEALLOHBPHE(MNDMBNFECCM COMOPPJNCBP, ref List<uint> PLDNADKNAIA)
	{
		if (PLDNADKNAIA != null)
		{
			if ((COMOPPJNCBP & MNDMBNFECCM.Positive) == MNDMBNFECCM.Positive)
			{
				PLDNADKNAIA.Add(1u);
			}
			if ((COMOPPJNCBP & MNDMBNFECCM.Negative) == MNDMBNFECCM.Negative)
			{
				PLDNADKNAIA.Add(2u);
			}
			if ((COMOPPJNCBP & MNDMBNFECCM.Crowd) == MNDMBNFECCM.Crowd)
			{
				PLDNADKNAIA.Add(3u);
			}
		}
	}

	protected void KDDHKNKGMEJ(in IIMKPNPMJEE MMMLDJBJKMM, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in MMMLDJBJKMM.NDLNINNCHLP, MLJAAIOBKGA);
		KKGEHCPMFDC = MMMLDJBJKMM.KKGEHCPMFDC;
		MCECGOJNAPA = MMMLDJBJKMM.MCECGOJNAPA;
		NFFKJPBFJEF = (MNDMBNFECCM)MMMLDJBJKMM.NFFKJPBFJEF;
		NGPABPFGPOL = MMMLDJBJKMM.NGPABPFGPOL;
		GGKKGFIGDFN = MMMLDJBJKMM.GGKKGFIGDFN;
		PHLCGOHMEBK = MMMLDJBJKMM.PHLCGOHMEBK;
	}

	public override void Clear()
	{
		base.Clear();
		KKGEHCPMFDC = default;
		MCECGOJNAPA = 0u;
		NFFKJPBFJEF = MNDMBNFECCM.None;
		NGPABPFGPOL = 0u;
		PHLCGOHMEBK = 0u;
		GGKKGFIGDFN = 0u;
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, LICGBPHAPCF(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}
}
