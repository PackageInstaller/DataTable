using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class DPMGIIKMEOD : INHMPGLAMAO
{
	public override void GCOIBHGFMOC()
	{
	}

	public DPMGIIKMEOD()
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
		foreach (JBMCOJOIJKO.FNFAPNNDOMG.HFEONDBAKJL item in Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP)
		{
			if (!item.HEOOJPLCFJB)
			{
				Singleton<HNODGCDADKL>.Instance.HAHPOEOJKOK(item.HCCEKGHIDPL, CBHLMCCJJEE.ELJHPFFCPHC.PAMBAEMDMJE);
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnScoreUpdate, item.HCCEKGHIDPL, CBHLMCCJJEE.ELJHPFFCPHC.PAMBAEMDMJE);
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnPunishTaxHappen, CBHLMCCJJEE.ELJHPFFCPHC.PAMBAEMDMJE, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.PunishScore, new List<int> { CBHLMCCJJEE.ELJHPFFCPHC.PAMBAEMDMJE });
		HOBJOPKIAIN();
	}

	protected override void GONOJHNEOEH(object LCHDHKPOFMB)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.PunishScore, new List<int> { CBHLMCCJJEE.ELJHPFFCPHC.PAMBAEMDMJE });
	}

	public override void NALMLFBHNBK()
	{
	}
}
