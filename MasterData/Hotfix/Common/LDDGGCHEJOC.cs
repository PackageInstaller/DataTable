using System.Runtime.CompilerServices;
using GF2.Battle.Meta;

internal class LDDGGCHEJOC : HKMGFDHAMJH, AGJJAJMOEEO, ADBLGNPIBCJ
{
	[CompilerGenerated]
	private uint CGDCLIHOGEA__BackingField;

	[CompilerGenerated]
	private uint GPPEOHIOLIH__BackingField;

	[CompilerGenerated]
	private bool GOAPLHMPDHN__BackingField;

	[CompilerGenerated]
	private uint GDKEJHHFOBK__BackingField;

	[CompilerGenerated]
	private uint MGHCNFPLKAN__BackingField;

	[CompilerGenerated]
	private uint ICLBNJNPDIM__BackingField;

	[CompilerGenerated]
	private uint BADKDCMOILG__BackingField;

	[CompilerGenerated]
	private Unique HJECIPAHCOM__BackingField;

	public uint BCAMDCFJBGC
	{
		[CompilerGenerated]
		get
		{
			return CGDCLIHOGEA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CGDCLIHOGEA__BackingField = value;
		}
	}

	public uint OKFHNEGEFCN
	{
		[CompilerGenerated]
		get
		{
			return GPPEOHIOLIH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GPPEOHIOLIH__BackingField = value;
		}
	}

	public bool FBNGPDLOGJI
	{
		[CompilerGenerated]
		get
		{
			return GOAPLHMPDHN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GOAPLHMPDHN__BackingField = value;
		}
	}

	public uint DCJJLEGPEJJ
	{
		[CompilerGenerated]
		get
		{
			return GDKEJHHFOBK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GDKEJHHFOBK__BackingField = value;
		}
	}

	public uint JBIKOJNGKIP
	{
		[CompilerGenerated]
		get
		{
			return MGHCNFPLKAN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MGHCNFPLKAN__BackingField = value;
		}
	}

	public uint MNJGHFIMECB
	{
		[CompilerGenerated]
		get
		{
			return ICLBNJNPDIM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ICLBNJNPDIM__BackingField = value;
		}
	}

	public uint ODEOPMDDEOP
	{
		[CompilerGenerated]
		get
		{
			return BADKDCMOILG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BADKDCMOILG__BackingField = value;
		}
	}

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

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<GKJGCCAPIMG>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public GKJGCCAPIMG BMAGMBPJAIM(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new GKJGCCAPIMG
		{
			NDLNINNCHLP = BDGJGCDKGEF(MLJAAIOBKGA),
			BCAMDCFJBGC = BCAMDCFJBGC,
			OKFHNEGEFCN = OKFHNEGEFCN,
			FBNGPDLOGJI = FBNGPDLOGJI,
			DCJJLEGPEJJ = DCJJLEGPEJJ,
			JBIKOJNGKIP = JBIKOJNGKIP,
			MNJGHFIMECB = MNJGHFIMECB,
			ODEOPMDDEOP = ODEOPMDDEOP,
			KKGEHCPMFDC = KKGEHCPMFDC
		};
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, BMAGMBPJAIM(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public override void Clear()
	{
		base.Clear();
		BCAMDCFJBGC = 0u;
		OKFHNEGEFCN = 0u;
		DCJJLEGPEJJ = 0u;
		JBIKOJNGKIP = 0u;
		MNJGHFIMECB = 0u;
		ODEOPMDDEOP = 0u;
		FBNGPDLOGJI = false;
		KKGEHCPMFDC = default;
	}

	protected void KDDHKNKGMEJ(in GKJGCCAPIMG AEBFNCFDIIG, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in AEBFNCFDIIG.NDLNINNCHLP, MLJAAIOBKGA);
		BCAMDCFJBGC = AEBFNCFDIIG.BCAMDCFJBGC;
		OKFHNEGEFCN = AEBFNCFDIIG.OKFHNEGEFCN;
		FBNGPDLOGJI = AEBFNCFDIIG.FBNGPDLOGJI;
		DCJJLEGPEJJ = AEBFNCFDIIG.DCJJLEGPEJJ;
		JBIKOJNGKIP = AEBFNCFDIIG.JBIKOJNGKIP;
		MNJGHFIMECB = AEBFNCFDIIG.MNJGHFIMECB;
		ODEOPMDDEOP = AEBFNCFDIIG.ODEOPMDDEOP;
		KKGEHCPMFDC = AEBFNCFDIIG.KKGEHCPMFDC;
	}

	public override string ToString()
	{
		return $"maker:{CHOJAILHNIJ.ID} target:{KKGEHCPMFDC.ID} 目标配置ID:{BCAMDCFJBGC} 击杀技能{OKFHNEGEFCN} 是否暴击{FBNGPDLOGJI} 克制类型{DCJJLEGPEJJ}";
	}

	public LDDGGCHEJOC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		/*Error near IL_0003: Unknown opcode: 0x78*/;
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		BCAMDCFJBGC = 0u;
		OKFHNEGEFCN = 0u;
		FBNGPDLOGJI = false;
		DCJJLEGPEJJ = 0u;
		JBIKOJNGKIP = 0u;
		MNJGHFIMECB = 0u;
		ODEOPMDDEOP = 0u;
		KKGEHCPMFDC = default;
	}
}
