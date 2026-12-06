using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class IBFJDPCGGPF : INHMPGLAMAO
{
	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		if (CBHLMCCJJEE.BBMENBBONEO.HCCEKGHIDPL != 0)
		{
			string content = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410255), BPEABJHNNOE.CELGMLELLNG(CBHLMCCJJEE.BBMENBBONEO.PGNNCENKBHL));
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAIEventUpdate, CBHLMCCJJEE.BBMENBBONEO.HCCEKGHIDPL, content);
		}
		Singleton<HNODGCDADKL>.Instance.HAHPOEOJKOK(CBHLMCCJJEE.BBMENBBONEO.HCCEKGHIDPL, CBHLMCCJJEE.BBMENBBONEO.BEAGHHLKCMH);
		Singleton<HNODGCDADKL>.Instance.HAHPOEOJKOK(CBHLMCCJJEE.BBMENBBONEO.PGNNCENKBHL, -1 * CBHLMCCJJEE.BBMENBBONEO.BEAGHHLKCMH);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnScoreUpdate, CBHLMCCJJEE.BBMENBBONEO.HCCEKGHIDPL, CBHLMCCJJEE.BBMENBBONEO.BEAGHHLKCMH);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnScoreUpdate, CBHLMCCJJEE.BBMENBBONEO.PGNNCENKBHL, -1 * CBHLMCCJJEE.BBMENBBONEO.BEAGHHLKCMH);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.LootScore, new List<int>
		{
			(int)CBHLMCCJJEE.BBMENBBONEO.HCCEKGHIDPL,
			(int)CBHLMCCJJEE.BBMENBBONEO.PGNNCENKBHL,
			CBHLMCCJJEE.BBMENBBONEO.BEAGHHLKCMH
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

	protected override void GONOJHNEOEH(object LCHDHKPOFMB)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.LootScore, new List<int>
		{
			(int)CBHLMCCJJEE.BBMENBBONEO.HCCEKGHIDPL,
			(int)CBHLMCCJJEE.BBMENBBONEO.PGNNCENKBHL,
			CBHLMCCJJEE.BBMENBBONEO.BEAGHHLKCMH
		});
	}

	public IBFJDPCGGPF()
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

	public override void GCOIBHGFMOC()
	{
	}

	[CompilerGenerated]
	private void FKBBINALHGP(object BPHHALPPCME)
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

	public override void NALMLFBHNBK()
	{
	}
}
