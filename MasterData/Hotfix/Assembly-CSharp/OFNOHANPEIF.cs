using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class OFNOHANPEIF : INHMPGLAMAO
{
	[CompilerGenerated]
	private void FKBBINALHGP(object BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourStoreDialog, CBHLMCCJJEE.FLJMCLFIJNB);
	}

	private void MKLGKNNMEGG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<HNODGCDADKL>.Instance.PGOLBOPGEIE(0u, 0u, IFNKOGPEFBM: true, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				ABHDJPNEKLJ();
			}
		});
	}

	public OFNOHANPEIF()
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

	private void ABHDJPNEKLJ()
	{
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

	public override void GCOIBHGFMOC()
	{
	}

	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		NENEFKAAIEO.PADJHECFOCO(KNEIEALBCIK.HIJFGJCLAKN.Idle);
		NENEFKAAIEO.DCNCKLOKFJM = KNEIEALBCIK.HHACAGJIOLN.Idle;
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnFinishShopEvent, MKLGKNNMEGG);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnRefreshShopEvent, JDBDCINLIBD);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelBlockActivityTourMainPanel, null, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.HideCommandPanel, null, null);
		PDOCNHDPILG.LKIEPGNONHF(HOMJKCMHFCE.OEFJKLGKDEC(410261));
		IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourStoreDialog, CBHLMCCJJEE.FLJMCLFIJNB);
		});
	}

	private void JDBDCINLIBD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CBHLMCCJJEE.FLJMCLFIJNB = DKMPBDOFJNA.PGLIFEADPLM as JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.NEGJIGMKIEN.KEMIPLBBEKO;
		Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<EFBEKJKKMOO>(LODPNJFOIBN.UIActivityTourStoreDialog)?.DOPOJMJGCLP(CBHLMCCJJEE.FLJMCLFIJNB);
	}

	[CompilerGenerated]
	private void BCPOMMKCLDG(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			ABHDJPNEKLJ();
		}
	}

	public override void NALMLFBHNBK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnFinishShopEvent, MKLGKNNMEGG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnRefreshShopEvent, JDBDCINLIBD);
	}

	[CompilerGenerated]
	private void BKEMGOBADIL(object BPHHALPPCME)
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
}
