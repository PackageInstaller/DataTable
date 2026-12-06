using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class ELAPCAJFFAH : INHMPGLAMAO
{
	private uint CNIFPJFEAJE;

	public override void NALMLFBHNBK()
	{
	}

	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		CNIFPJFEAJE = Singleton<HNODGCDADKL>.Instance.JCHDEKKGHOB;
		Singleton<HNODGCDADKL>.Instance.HAHPOEOJKOK(CNIFPJFEAJE, CBHLMCCJJEE.ODPLJHDFBCG.ODPLJHDFBCG);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnScoreUpdate, CNIFPJFEAJE, CBHLMCCJJEE.ODPLJHDFBCG.ODPLJHDFBCG);
		JBMCOJOIJKO.FNFAPNNDOMG.IKLHJJEHJDE iKLHJJEHJDE = Singleton<HNODGCDADKL>.Instance.GBOJNOOJOEI(CBHLMCCJJEE.ODPLJHDFBCG.BMIIGAFHLBN);
		if (iKLHJJEHJDE != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.TriggerBuildExtra, new List<int>
			{
				(int)CNIFPJFEAJE,
				(int)iKLHJJEHJDE.BJHIGAPDGBP
			});
		}
		HOBJOPKIAIN();
	}

	protected override void GONOJHNEOEH(object LCHDHKPOFMB)
	{
		JBMCOJOIJKO.FNFAPNNDOMG.IKLHJJEHJDE iKLHJJEHJDE = Singleton<HNODGCDADKL>.Instance.GBOJNOOJOEI(CBHLMCCJJEE.ODPLJHDFBCG.BMIIGAFHLBN);
		if (iKLHJJEHJDE != null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.TriggerBuildExtra, new List<int>
			{
				(int)CNIFPJFEAJE,
				(int)iKLHJJEHJDE.BJHIGAPDGBP
			});
		}
	}

	public override void GCOIBHGFMOC()
	{
	}

	public ELAPCAJFFAH()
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
}
