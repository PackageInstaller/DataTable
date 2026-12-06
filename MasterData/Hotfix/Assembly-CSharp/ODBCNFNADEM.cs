using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class ODBCNFNADEM : INHMPGLAMAO
{
	private uint CNIFPJFEAJE;

	public ODBCNFNADEM()
	{
		//IL_0005: Invalid comparison between I4 and Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3 < (int)/*Error near IL_0003: ldarg 52 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		CNIFPJFEAJE = Singleton<HNODGCDADKL>.Instance.JCHDEKKGHOB;
		if (Singleton<HNODGCDADKL>.Instance.KPOLPKHGPDJ(out var IKDKPBFGCLO) && IKDKPBFGCLO.PAPJDGEPNMB != JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.OKGJFEPLFNP.LuckyScore)
		{
			Singleton<HNODGCDADKL>.Instance.HAHPOEOJKOK(CNIFPJFEAJE, CBHLMCCJJEE.BPGJFFLHHDP.LPPOMJINJMB);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnScoreUpdate, CNIFPJFEAJE, CBHLMCCJJEE.BPGJFFLHHDP.LPPOMJINJMB);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.GameEventScore, new List<int>
		{
			(int)CNIFPJFEAJE,
			(int)CBHLMCCJJEE.BPGJFFLHHDP.JJEIJPAPPME,
			CBHLMCCJJEE.BPGJFFLHHDP.LPPOMJINJMB
		});
		IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldloca 14 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
	}

	public override void NALMLFBHNBK()
	{
	}

	public override void GCOIBHGFMOC()
	{
	}

	[CompilerGenerated]
	private void GFBEGPMHGIO(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldloca 14 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void GONOJHNEOEH(object LCHDHKPOFMB)
	{
		CNIFPJFEAJE = Singleton<HNODGCDADKL>.Instance.JCHDEKKGHOB;
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.GameEventScore, new List<int>
		{
			(int)CNIFPJFEAJE,
			(int)CBHLMCCJJEE.BPGJFFLHHDP.JJEIJPAPPME,
			CBHLMCCJJEE.BPGJFFLHHDP.LPPOMJINJMB
		});
	}
}
