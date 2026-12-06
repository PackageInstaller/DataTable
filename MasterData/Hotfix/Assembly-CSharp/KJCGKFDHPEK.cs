using CommonFrameWork;
using GF2.Message;

public class KJCGKFDHPEK : HNFHOFHOGKJ
{
	private void IJPODGDABOP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KJFNKAGFHFL();
		JDMEEOAMAEI.GIHKAGKCKEL.HGEOMLMOCEE();
	}

	protected override bool DKFKCMCHGEI(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		base.DKFKCMCHGEI(FFFGAJGEOLP, KLEKEKBHFIK, KADMGCKFHND);
		Singleton<MessageSystemEx>.Instance.SendMessage(1152u, OLOPEGPBALI.JIIHPOBAENM.DarkZone);
		Singleton<MessageSystemEx>.Instance.SendMessage(NAOHNJFPNOP.ReconnectAndLogin, null, null);
		return true;
	}

	private void NOJJJLIOHKF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OBOONDNMPED<PDELOJOCIIH>(JDMEEOAMAEI);
	}

	protected override void KAJHALMNCBI()
	{
		JDMEEOAMAEI.OBOONDNMPED<GILLBBHIKJI>();
		JDMEEOAMAEI.GIHKAGKCKEL.HKEIIHONCDH();
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, global::LKIEDBJHDOG<KKCKODPIGNM> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(NAOHNJFPNOP.ReLoginSuccess, IJPODGDABOP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(NAOHNJFPNOP.ReLoginFailed, NHDDLBPEPHK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000021u, NOJJJLIOHKF);
	}

	protected override void DGCDGLINMAD()
	{
		base.DGCDGLINMAD();
		JDMEEOAMAEI.GIHKAGKCKEL.COMOOCECGDF();
		KAAAGBHECIC kAAAGBHECIC = global::CBJBMMNFNCJ<KAAAGBHECIC>.BPNNBLKPKGL();
		kAAAGBHECIC.LPGHBBNLIFA(JDMEEOAMAEI.GIHKAGKCKEL.HKEAMBENCAC());
		KKKFKGHONJE.MGKGKLHBNBM(this, kAAAGBHECIC);
	}

	public KJCGKFDHPEK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC5*/;
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(60006u, IJPODGDABOP);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(60007u, NHDDLBPEPHK);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1000021u, NOJJJLIOHKF);
	}

	private void NHDDLBPEPHK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JDMEEOAMAEI.GIHKAGKCKEL.CAALPNDCCMA();
		uint num = DKMPBDOFJNA.GPNEDNDNELJ;
		if (num != 30005)
		{
			DGCDGLINMAD();
		}
	}

	protected override void GKLLIOKMCEH()
	{
		base.GKLLIOKMCEH();
		Singleton<MessageSystemEx>.Instance.SendMessage(NAOHNJFPNOP.ReconnectSuc, null, null);
		POAKOALJNFE.HAHKPDIBMAI();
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

	protected override void AGPJLIIILBC()
	{
	}
}
