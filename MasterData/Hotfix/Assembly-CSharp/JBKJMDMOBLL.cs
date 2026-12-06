using CommonFrameWork;
using GF2.Message;

public class JBKJMDMOBLL : DNPPMBDEKAD
{
	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(160003u, IJPODGDABOP);
	}

	private void IJPODGDABOP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JDMEEOAMAEI.GIHKAGKCKEL.PFJDKMCMFFE();
		OBOONDNMPED<ICNHFIGEPKN>(JDMEEOAMAEI);
		Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.LoginSucAndCanSendMessage, null, null);
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, global::LKIEDBJHDOG<KKCKODPIGNM> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(NMGEPGLEION.LoginSuc, IJPODGDABOP);
	}

	public JBKJMDMOBLL()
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

	protected override void OLNIFKIPHBG(object KLEKEKBHFIK, FEJCEGEILEB ILCDDLDDHCM)
	{
		if ((ILCDDLDDHCM as EEKHLLMLCPF).OMNMOPANPAB == JDMEEOAMAEI.GIHKAGKCKEL.HKEAMBENCAC())
		{
			base.OLNIFKIPHBG(KLEKEKBHFIK, ILCDDLDDHCM);
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network);
		}
	}

	protected override void PNOLCFCCOBC(object KLEKEKBHFIK, FEJCEGEILEB ILCDDLDDHCM)
	{
		if ((ILCDDLDDHCM as ALAEJLBAKAF).OMNMOPANPAB == JDMEEOAMAEI.GIHKAGKCKEL.HKEAMBENCAC())
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network);
			JDMEEOAMAEI.GIHKAGKCKEL.FAHDBEACMNB();
			Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.ConnectSuc, null, null);
			BNDGGPJEFLA.ECOAEOONBOL();
		}
	}

	protected override void FNOOHJDLLME(object KLEKEKBHFIK, FEJCEGEILEB ILCDDLDDHCM)
	{
		GCLEDLFPGDD gCLEDLFPGDD = ILCDDLDDHCM as GCLEDLFPGDD;
		if (gCLEDLFPGDD.OMNMOPANPAB == JDMEEOAMAEI.GIHKAGKCKEL.HKEAMBENCAC() && gCLEDLFPGDD.KFBBKDNAHNC != JCHJBLLAAEN.BeforeSendError && JDMEEOAMAEI.GIHKAGKCKEL.OIEEJNMMBEE != KKCKODPIGNM.ECHJPHBBCLB.Closed)
		{
			JDMEEOAMAEI.GIHKAGKCKEL.BNMGLBOBEMG();
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network);
		}
	}
}
