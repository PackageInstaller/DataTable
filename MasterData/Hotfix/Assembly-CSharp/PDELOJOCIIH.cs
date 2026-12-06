using CommonFrameWork;
using GF2.Message;

public class PDELOJOCIIH : KJCGKFDHPEK
{
	private global::EAEKNAHJFJK<IODEPLEAOLA> ANNLJAHCOJD = new global::EAEKNAHJFJK<IODEPLEAOLA>();

	private bool NHEABDNHJKF;

	private bool EPMCLPAFKIE;

	private bool DJJAJLIPFBL;

	private unsafe void DLMGPCLCIID(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (ushort)(*unchecked((float*)(nint)/*Error near IL_0003: Stack underflow*/));
			/*Error near IL_0004: Invalid metadata token*/;
		}
	}

	protected override bool DKFKCMCHGEI(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (!base.DKFKCMCHGEI(FFFGAJGEOLP, KLEKEKBHFIK, KADMGCKFHND))
		{
			return false;
		}
		ANNLJAHCOJD.PADJHECFOCO();
		return true;
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(110049u, MMPCNCCIHJF);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(110081u, DLMGPCLCIID);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(60011u, NCNDNLCLNLE);
		POAKOALJNFE.DHOCOAHDNHP<IODEPLEAOLA>(AFKDMDMGOAJ.MsgScDarkZoneHeartBeat, BFGIFKJEBND);
		LPODCIIGHID.LAJFHCIHOJL<DHIAMOMOGMN>(AFKDMDMGOAJ.MsgScDarkZoneFinished, NOEHEAMEOKI, FPDPCLKGMJF.Main);
		ANNLJAHCOJD.CDMLGPHDLGG(CHEIFNOKJEC);
		ANNLJAHCOJD.HPNADAFMNJF(LENFIGPMJFG);
		ANNLJAHCOJD.LKICNMFCGLG = 5f;
		ANNLJAHCOJD.ALOOAHPEFHI = 10f;
		ANNLJAHCOJD.ADHHDBJPJII = 15f;
		CEDALOOLDEN();
	}

	private bool CHEIFNOKJEC()
	{
		POAKOALJNFE.NJPJFHCHIMP(new IPIAIGKFLNA
		{
			IDCDOBMGOKG = DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.BDFOCHGIHLA.GIHJMENPCML()
		});
		DOEGJIBLCOE.PLGDOJJPNPJ("向服务器 发送心跳");
		return true;
	}

	private void LFGIEJDBGNH()
	{
		NHEABDNHJKF = false;
		EPMCLPAFKIE = false;
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		bool flag = KKCKODPIGNM.ECHJPHBBCLB.Connected_Login != JDMEEOAMAEI.GIHKAGKCKEL.OIEEJNMMBEE;
		bool flag2 = (ANNLJAHCOJD.NBPCNALIAKC() || ANNLJAHCOJD.KHMLKCHJBDP()) | flag;
		if (!flag)
		{
			FFFGAJGEOLP.GIHKAGKCKEL.NBFHDABCPBK(flag2 ? HBBBADBKHDA.FHCAKBGNMBD.OnReconnectDisplayOpen : HBBBADBKHDA.FHCAKBGNMBD.OnDialogDisplayClose);
			if (!DMAIBPDOCDD.DBHMFICPLEC.DPNKNGCHECH())
			{
				return;
			}
			ANNLJAHCOJD.GJJIKFDBEEA();
			if (ANNLJAHCOJD.BJPOINCHHIL())
			{
				DOEGJIBLCOE.PLGDOJJPNPJ("断网重连请求");
				ANNLJAHCOJD.FANBMNGPLKC();
				DGCDGLINMAD();
			}
		}
		if (flag2 != NHEABDNHJKF)
		{
			DOEGJIBLCOE.PLGDOJJPNPJ($"更新网络丢失状态 hasLost =  {ANNLJAHCOJD.NBPCNALIAKC()} disConnect = {ANNLJAHCOJD.KHMLKCHJBDP()}");
			NHEABDNHJKF = flag2;
			if (flag2)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(NAOHNJFPNOP.DzLostServer, null, null);
			}
			DMAIBPDOCDD.CNEGNMJOJDI.BAAMFICBLAL(NHEABDNHJKF);
		}
	}

	protected override bool KCOJFMBHIJF(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(4011u, null);
		return base.KCOJFMBHIJF(FFFGAJGEOLP, KLEKEKBHFIK, KADMGCKFHND);
	}

	private void NOEHEAMEOKI(DHIAMOMOGMN FJIJPJEHALB)
	{
		ANNLJAHCOJD.FANBMNGPLKC();
	}

	private void BFGIFKJEBND(IODEPLEAOLA FPDPPOEAFON)
	{
		ANNLJAHCOJD.ANCPEMKMHNA(FPDPPOEAFON);
	}

	private unsafe void NCNDNLCLNLE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (ushort)(*unchecked((float*)(nint)/*Error near IL_0003: Stack underflow*/));
			/*Error near IL_0004: Invalid metadata token*/;
		}
	}

	private bool LENFIGPMJFG()
	{
		return DMAIBPDOCDD.DBHMFICPLEC?.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.ReadyDzMapServerReceive) ?? false;
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, global::LKIEDBJHDOG<KKCKODPIGNM> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110049u, MMPCNCCIHJF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110081u, DLMGPCLCIID);
		Singleton<MessageSystemEx>.Instance.RemoveListener(NAOHNJFPNOP.ForceStopDarkZone, NCNDNLCLNLE);
		POAKOALJNFE.KGENMICNKGG<IODEPLEAOLA>(AFKDMDMGOAJ.MsgScDarkZoneHeartBeat, BFGIFKJEBND);
		LPODCIIGHID.GGBAEPMBPOH<DHIAMOMOGMN>(AFKDMDMGOAJ.MsgScDarkZoneFinished, NOEHEAMEOKI, FPDPCLKGMJF.Main);
		FFFGAJGEOLP.GIHKAGKCKEL.NBFHDABCPBK(HBBBADBKHDA.FHCAKBGNMBD.OnDialogDisplayClose);
		ANNLJAHCOJD.PCHDMFHOALF(CHEIFNOKJEC);
		ANNLJAHCOJD.FANBMNGPLKC();
	}

	private void CEDALOOLDEN()
	{
		LFGIEJDBGNH();
		ANNLJAHCOJD.PADJHECFOCO();
	}

	private void MMPCNCCIHJF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OBOONDNMPED<KJCGKFDHPEK>(JDMEEOAMAEI);
	}
}
