using CommonFrameWork;
using GF2.Message;

public class ICNHFIGEPKN : HNFHOFHOGKJ
{
	public ICNHFIGEPKN()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC5*/;
	}

	private void NHDDLBPEPHK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JDMEEOAMAEI.GIHKAGKCKEL.CAALPNDCCMA();
		int num = ((DKMPBDOFJNA.PGLIFEADPLM is int num2) ? num2 : 0);
		KJFNKAGFHFL();
		DMAIBPDOCDD.MHLBKMBMMJI?.BJABODABJCD?.CMDIPCEEPHO($"ReLoginRejected:{num}");
	}

	protected override void AGPJLIIILBC()
	{
	}

	protected override bool DKFKCMCHGEI(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		base.DKFKCMCHGEI(FFFGAJGEOLP, KLEKEKBHFIK, KADMGCKFHND);
		Singleton<MessageSystemEx>.Instance.SendMessage(1152u, OLOPEGPBALI.JIIHPOBAENM.DarKov);
		Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.ReconnectAndLogin, null, null);
		return true;
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, global::LKIEDBJHDOG<KKCKODPIGNM> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(NMGEPGLEION.ReLoginSuccess, IJPODGDABOP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(NMGEPGLEION.ReLoginFailed, NHDDLBPEPHK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1010001u, KMGMABMKEAN);
	}

	private void IJPODGDABOP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KJFNKAGFHFL();
		JDMEEOAMAEI.GIHKAGKCKEL.HGEOMLMOCEE();
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(160006u, IJPODGDABOP);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(160007u, NHDDLBPEPHK);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1010001u, KMGMABMKEAN);
	}

	protected override void DGCDGLINMAD()
	{
		base.DGCDGLINMAD();
		JDMEEOAMAEI.GIHKAGKCKEL.COMOOCECGDF();
		KAAAGBHECIC kAAAGBHECIC = global::CBJBMMNFNCJ<KAAAGBHECIC>.BPNNBLKPKGL();
		kAAAGBHECIC.LPGHBBNLIFA(JDMEEOAMAEI.GIHKAGKCKEL.HKEAMBENCAC());
		KKKFKGHONJE.MGKGKLHBNBM(this, kAAAGBHECIC);
	}

	private void KMGMABMKEAN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OBOONDNMPED<DJADCBHPEKP>(JDMEEOAMAEI);
	}

	protected override void FGLHFNNDOOM()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xC7*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ >= /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ != /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	protected override void GKLLIOKMCEH()
	{
		base.GKLLIOKMCEH();
		Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.ReconnectSuc, null, null);
		BNDGGPJEFLA.LIPCLEGOHKB();
	}

	protected override void KAJHALMNCBI()
	{
		JDMEEOAMAEI.OBOONDNMPED<JBKJMDMOBLL>();
		JDMEEOAMAEI.GIHKAGKCKEL.HKEIIHONCDH();
	}
}
