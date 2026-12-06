using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class DBPJKPLFJCG : INHMPGLAMAO
{
	private uint CNIFPJFEAJE;

	public DBPJKPLFJCG()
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
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.TakeCard, new List<int>
		{
			(int)CNIFPJFEAJE,
			(int)CBHLMCCJJEE.NFCJAIFIBCO.MFBEFLKHIHE
		});
		if (Singleton<HNODGCDADKL>.Instance.NDKIPBHOJJJ != 0)
		{
			Singleton<HNODGCDADKL>.Instance.HAHPOEOJKOK(CNIFPJFEAJE, -1 * (int)Singleton<HNODGCDADKL>.Instance.NDKIPBHOJJJ);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnScoreUpdate, CNIFPJFEAJE, -1 * (int)Singleton<HNODGCDADKL>.Instance.NDKIPBHOJJJ);
			Singleton<HNODGCDADKL>.Instance.NDKIPBHOJJJ = 0u;
			IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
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
		else
		{
			HOBJOPKIAIN();
		}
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
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.TakeCard, new List<int>
		{
			(int)CNIFPJFEAJE,
			(int)CBHLMCCJJEE.NFCJAIFIBCO.MFBEFLKHIHE
		});
	}

	public override void NALMLFBHNBK()
	{
	}

	public override void GCOIBHGFMOC()
	{
	}
}
