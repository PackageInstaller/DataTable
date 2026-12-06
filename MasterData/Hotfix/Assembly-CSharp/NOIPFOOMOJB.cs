using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class NOIPFOOMOJB : INHMPGLAMAO
{
	public NOIPFOOMOJB()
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

	protected override void GONOJHNEOEH(object LCHDHKPOFMB)
	{
		JBMCOJOIJKO.FNFAPNNDOMG.IKLHJJEHJDE iKLHJJEHJDE = Singleton<HNODGCDADKL>.Instance.GBOJNOOJOEI(CBHLMCCJJEE.POONMCGHBBA.BHHDFGNPJGE);
		if (iKLHJJEHJDE != null)
		{
			int num = iKLHJJEHJDE.GIHKAGKCKEL;
			if (num >= 0)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.TriggerBuildLost, new List<int>
				{
					(int)CBHLMCCJJEE.POONMCGHBBA.JFCAGCJJEED,
					(int)iKLHJJEHJDE.BJHIGAPDGBP,
					num,
					(int)CBHLMCCJJEE.POONMCGHBBA.POONMCGHBBA
				});
			}
		}
	}

	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		Singleton<HNODGCDADKL>.Instance.HAHPOEOJKOK(CBHLMCCJJEE.POONMCGHBBA.JFCAGCJJEED, -1 * (int)CBHLMCCJJEE.POONMCGHBBA.POONMCGHBBA);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnScoreUpdate, CBHLMCCJJEE.POONMCGHBBA.JFCAGCJJEED, -1 * (int)CBHLMCCJJEE.POONMCGHBBA.POONMCGHBBA);
		JBMCOJOIJKO.FNFAPNNDOMG.IKLHJJEHJDE iKLHJJEHJDE = Singleton<HNODGCDADKL>.Instance.GBOJNOOJOEI(CBHLMCCJJEE.POONMCGHBBA.BHHDFGNPJGE);
		if (iKLHJJEHJDE != null)
		{
			int num = iKLHJJEHJDE.GIHKAGKCKEL;
			if (num >= 0)
			{
				Singleton<HNODGCDADKL>.Instance.HAHPOEOJKOK((uint)num, (int)CBHLMCCJJEE.POONMCGHBBA.POONMCGHBBA);
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnScoreUpdate, (uint)num, (int)CBHLMCCJJEE.POONMCGHBBA.POONMCGHBBA);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.TriggerBuildLost, new List<int>
			{
				(int)CBHLMCCJJEE.POONMCGHBBA.JFCAGCJJEED,
				(int)iKLHJJEHJDE.BJHIGAPDGBP,
				num,
				(int)CBHLMCCJJEE.POONMCGHBBA.POONMCGHBBA
			});
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorReactionChat, CBHLMCCJJEE.POONMCGHBBA.JFCAGCJJEED, KNEIEALBCIK.LECPLDOLIBO.PayBuildingPenalty);
		HOBJOPKIAIN();
	}

	public override void GCOIBHGFMOC()
	{
	}

	public override void NALMLFBHNBK()
	{
	}
}
