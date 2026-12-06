using System.Diagnostics;
using System.Threading;
using Google.Protobuf;

public static class MOGCHCAHKMN
{
	private const int ACIPLJGKHMO = -1;

	private static DIMJIILCPFO DPHGCIDIBAF;

	private static int PIDOGHKLAOE = -1;

	[Conditional("BATTLE_ANALYSIS_POST_COMPARE")]
	public static void CFAGEAGKLIM<T>(T MJCKAFAFJCH) where T : struct, GKOJNOMLOKC
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public static int NDEAONAHAOC(byte[] LCNHFANPFOA)
	{
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private static bool EHMHHLDBMCG()
	{
		int num = Volatile.Read(ref PIDOGHKLAOE);
		if (num != -1)
		{
			return num == Thread.CurrentThread.ManagedThreadId;
		}
		return false;
	}

	[Conditional("BATTLE_ANALYSIS_POST_COMPARE")]
	public static void LJIAGLOFMFN(string CIKJEHLNBCI = "")
	{
		Volatile.Read(ref DPHGCIDIBAF)?.LJIAGLOFMFN(CIKJEHLNBCI);
	}

	public static void DDHOEAIIDMG(DIMJIILCPFO MJKKAFIJAHB)
	{
		Volatile.Write(ref DPHGCIDIBAF, MJKKAFIJAHB);
	}

	[Conditional("BATTLE_ANALYSIS_POST_COMPARE")]
	public static void FJIJNEPFJOL()
	{
		Volatile.Read(ref DPHGCIDIBAF)?.FJIJNEPFJOL();
		CNOGJJEHAJF();
	}

	[Conditional("BATTLE_ANALYSIS_POST_COMPARE")]
	internal static void DEGMGHNEMAN(KPMGCBPIFBH EKPJEDFPBNJ)
	{
		if (EKPJEDFPBNJ.NLCEOGLCJCH == FEEBKCEFLHH.ePlayer || EKPJEDFPBNJ.NLCEOGLCJCH == FEEBKCEFLHH.eEnemy || EKPJEDFPBNJ.NLCEOGLCJCH == FEEBKCEFLHH.eSummoned || EKPJEDFPBNJ.NLCEOGLCJCH == FEEBKCEFLHH.eBodyPart || EKPJEDFPBNJ.NLCEOGLCJCH == FEEBKCEFLHH.eMultiPartRole || EKPJEDFPBNJ.NLCEOGLCJCH == FEEBKCEFLHH.eMirage)
		{
			Volatile.Read(ref DPHGCIDIBAF)?.HAEHGAGAGBM(EKPJEDFPBNJ.GPNEDNDNELJ, EKPJEDFPBNJ.MOLMKCBPIAH);
		}
	}

	[Conditional("BATTLE_ANALYSIS_POST_COMPARE")]
	public static void DIFICMPDBGI<T>(T MJCKAFAFJCH) where T : struct, GKOJNOMLOKC
	{
		if (EHMHHLDBMCG())
		{
			Volatile.Read(ref DPHGCIDIBAF)?.DIFICMPDBGI(MJCKAFAFJCH);
		}
	}

	[Conditional("BATTLE_ANALYSIS_POST_COMPARE")]
	public static void ACLCJCKGFIN<T>(ref int DHELIDOJAOP, T MJCKAFAFJCH) where T : struct, GKOJNOMLOKC
	{
		if (!EHMHHLDBMCG())
		{
			DHELIDOJAOP = -1;
		}
		else
		{
			DHELIDOJAOP = Volatile.Read(ref DPHGCIDIBAF)?.ACLCJCKGFIN(MJCKAFAFJCH) ?? (-1);
		}
	}

	private static byte[] NMNJAPIJLGJ(IABCJINPGJE HBDENOOILBE)
	{
		if (!(HBDENOOILBE is LAEBHMIKPNN { DIJNEGNMDGF: not null } lAEBHMIKPNN) || lAEBHMIKPNN.DIJNEGNMDGF.Count == 0)
		{
			return null;
		}
		EBCIIDAKHLK eBCIIDAKHLK = new EBCIIDAKHLK();
		foreach (JHIPCCLDIPC item in lAEBHMIKPNN.DIJNEGNMDGF)
		{
			if (item?.IDHPIPJFOED != null)
			{
				eBCIIDAKHLK.FAOLLPJOFLH(item);
				item.IDHPIPJFOED.CFLDFEOLDLE(eBCIIDAKHLK);
			}
		}
		return eBCIIDAKHLK.EPCCEFBIFML.ToByteArray();
	}

	[Conditional("BATTLE_ANALYSIS_POST_COMPARE")]
	public static void DLDGHEELGMO(int NCMPGMDLNFB)
	{
		Interlocked.Exchange(ref PIDOGHKLAOE, NCMPGMDLNFB);
	}

	public static int NDEAONAHAOC(IABCJINPGJE HBDENOOILBE)
	{
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static void CNOGJJEHAJF()
	{
		Interlocked.Exchange(ref PIDOGHKLAOE, -1);
	}

	[Conditional("BATTLE_ANALYSIS_POST_COMPARE")]
	public static void KKOEODNHGHI(int DHELIDOJAOP)
	{
		if (DHELIDOJAOP >= 0 && EHMHHLDBMCG())
		{
			Volatile.Read(ref DPHGCIDIBAF)?.KKOEODNHGHI(DHELIDOJAOP);
		}
	}
}
