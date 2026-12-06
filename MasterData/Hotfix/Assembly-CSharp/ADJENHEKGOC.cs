using System;
using System.Runtime.CompilerServices;

public sealed class ADJENHEKGOC
{
	private COFKOADEIAK IBPJOFEFHLC;

	[CompilerGenerated]
	private NKMFPGCGEDE NNMNNJJOKNA__BackingField;

	[CompilerGenerated]
	private HLALEPNLFJL KAAEKKECBDG__BackingField;

	private Action<HDKGPGGKGPJ> MCOHCAHOMOC;

	private FPKJNKJODNN MAOCNKGOIEF;

	private global::CBJBMMNFNCJ<HDKGPGGKGPJ> LFNODDJKKAL = new global::CBJBMMNFNCJ<HDKGPGGKGPJ>(4);

	private IKECJHLOHCI BLJHFPOPPDB;

	private int HHIGMHJBDFC;

	private int OIIIHMHACPB;

	private static int MMILPMHFOAB;

	public NKMFPGCGEDE BCFLEPFNNMJ
	{
		[CompilerGenerated]
		get
		{
			return NNMNNJJOKNA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NNMNNJJOKNA__BackingField = value;
		}
	}

	public HLALEPNLFJL PKCPEBFFFCJ
	{
		[CompilerGenerated]
		get
		{
			return KAAEKKECBDG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KAAEKKECBDG__BackingField = value;
		}
	}

	public IKECJHLOHCI MNAFPLCJAIJ => BLJHFPOPPDB;

	public int GPNEDNDNELJ => HHIGMHJBDFC;

	public void MOLNICLKEDB(HLALEPNLFJL BJFADKFHDDO)
	{
		PKCPEBFFFCJ = BJFADKFHDDO;
	}

	public static int AGPDEPPOAEM()
	{
		return ++MMILPMHFOAB;
	}

	public void ACFPFAOKGLO()
	{
		OBOONDNMPED(NKMFPGCGEDE.Processing);
	}

	public ADJENHEKGOC(INNEPKDCCGK LBAGFFMFJLC, int IHCHOJFOAAJ)
	{
	}

	private void OBOONDNMPED(NKMFPGCGEDE BJFADKFHDDO)
	{
		BCFLEPFNNMJ = BJFADKFHDDO;
	}

	public void GCOIBHGFMOC(bool FEKHHHHFBDD = false)
	{
	}

	private void GFPIANHCFHC(HDKGPGGKGPJ KGNMBIOBCLO)
	{
	}

	[CompilerGenerated]
	private void CIEAELJDPPF(IABCJINPGJE NAPOICNDPCB)
	{
		MOLNICLKEDB(HLALEPNLFJL.PrewarmDone);
	}

	private void EBGCCJGNPMF(FPKJNKJODNN JMHLCEFOIAN, IKECJHLOHCI BMMFMMCFIOO)
	{
	}

	private ulong EGMHOADLFAO(ulong LCHEENAAGGA, ulong EONJDPHIHJB)
	{
		return LCHEENAAGGA;
	}

	public void HKCJLJJJFHO()
	{
	}

	public void AMDCJFKFHKE()
	{
		if (MAOCNKGOIEF == null)
		{
			PIMODBGFEMM();
		}
		GNAGGKELJFD();
		EBGCCJGNPMF(MAOCNKGOIEF, BLJHFPOPPDB);
	}

	private void GNAGGKELJFD()
	{
	}

	public void HBJKPHFKFJE()
	{
		NKPCJIMOOLG.CKHGCCLDHFA($"[Estimate_Log] 预热开始： 预热信息：{MNAFPLCJAIJ}, id : {HHIGMHJBDFC}");
		MOLNICLKEDB(HLALEPNLFJL.PrewarmDone);
		PIMODBGFEMM();
		GNAGGKELJFD();
		MAOCNKGOIEF.OIDGFPIENGH((IABCJINPGJE NAPOICNDPCB) =>
		{
			MOLNICLKEDB(HLALEPNLFJL.PrewarmDone);
		});
		MOLNICLKEDB(HLALEPNLFJL.PrewarmWaiting);
	}

	public void FLBDLOPFDIM(IKECJHLOHCI BMMFMMCFIOO, Action<HDKGPGGKGPJ> JGHBLNBFMFG)
	{
		MCOHCAHOMOC = JGHBLNBFMFG;
		BLJHFPOPPDB = BMMFMMCFIOO;
		NKPCJIMOOLG.CKHGCCLDHFA($"[Estimate_Log] 准备预算一个技能： 预算数据：{BMMFMMCFIOO}, id : {HHIGMHJBDFC}");
		OBOONDNMPED(NKMFPGCGEDE.Preparing);
	}

	private unsafe void PIMODBGFEMM()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		uint num = *(uint*)(nint)/*Error near IL_0006: Stack underflow*/;
		if (1 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (num != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(long*)(nint)/*Error near IL_000b: Stack underflow*/;
		/*Error: End of method reached without returning.*/;
	}

	public override string ToString()
	{
		return $"ID : {HHIGMHJBDFC}，预算技能信息：{BLJHFPOPPDB.ToString()}";
	}
}
