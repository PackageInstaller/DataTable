using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using MICASDK;

public class KOLOMCAIAAF : DNPPMBDEKAD
{
	protected override void OLNIFKIPHBG(object KLEKEKBHFIK, FEJCEGEILEB ILCDDLDDHCM)
	{
	}

	protected override void PNOLCFCCOBC(object KLEKEKBHFIK, FEJCEGEILEB ILCDDLDDHCM)
	{
		if ((ILCDDLDDHCM as ALAEJLBAKAF).OMNMOPANPAB == JDMEEOAMAEI.GIHKAGKCKEL.HKEAMBENCAC())
		{
			Singleton<MessageSystemEx>.Instance.AddGlobalListener(35012u, IJPODGDABOP);
			JDMEEOAMAEI.GIHKAGKCKEL.FAHDBEACMNB();
			Singlet<PlatformLoginManager>.Instance.ConnectServerResponse();
		}
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, IJPODGDABOP);
	}

	private void IJPODGDABOP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, IJPODGDABOP);
		JDMEEOAMAEI.GIHKAGKCKEL.PFJDKMCMFFE();
		OBOONDNMPED<FGHDLFFHMGI>(JDMEEOAMAEI);
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, global::LKIEDBJHDOG<KKCKODPIGNM> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, IJPODGDABOP);
	}

	protected override void FNOOHJDLLME(object KLEKEKBHFIK, FEJCEGEILEB ILCDDLDDHCM)
	{
		GCLEDLFPGDD gCLEDLFPGDD = ILCDDLDDHCM as GCLEDLFPGDD;
		if (gCLEDLFPGDD.OMNMOPANPAB == JDMEEOAMAEI.GIHKAGKCKEL.HKEAMBENCAC() && gCLEDLFPGDD.KFBBKDNAHNC != JCHJBLLAAEN.BeforeSendError && JDMEEOAMAEI.GIHKAGKCKEL.OIEEJNMMBEE != KKCKODPIGNM.ECHJPHBBCLB.Closed)
		{
			if (gCLEDLFPGDD.KFBBKDNAHNC == JCHJBLLAAEN.SendError || gCLEDLFPGDD.KFBBKDNAHNC == JCHJBLLAAEN.SocketError || gCLEDLFPGDD.KFBBKDNAHNC == JCHJBLLAAEN.ConnectError)
			{
				JDMEEOAMAEI.GIHKAGKCKEL.GOPFNGKPLGN();
			}
			if (Singleton<AccountNetCmdHandler>.Instance.GFEEMLPBKOD)
			{
				Singleton<AccountNetCmdHandler>.Instance.AGPLKBLPFOB();
				Singleton<MessageSystemEx>.Instance.SendMessage(35021u, null);
			}
		}
	}

	public KOLOMCAIAAF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarg 146 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
