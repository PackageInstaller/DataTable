using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class FKJKFIBMODH : HNFHOFHOGKJ
{
	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, global::LKIEDBJHDOG<KKCKODPIGNM> PPDCFMMNJGJ)
	{
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
	}

	protected override void GMAKCDLFBII(object KLEKEKBHFIK, FEJCEGEILEB ILCDDLDDHCM)
	{
		if ((ILCDDLDDHCM as PMKGEOKHGPG).OMNMOPANPAB == JDMEEOAMAEI.GIHKAGKCKEL.HKEAMBENCAC())
		{
			LoggerHelper.Info(" ChatNet  HeartBeat Miss");
			FEABINBHCGG();
		}
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KKCKODPIGNM> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
	}

	protected override void FNOOHJDLLME(object KLEKEKBHFIK, FEJCEGEILEB ILCDDLDDHCM)
	{
		GCLEDLFPGDD gCLEDLFPGDD = ILCDDLDDHCM as GCLEDLFPGDD;
		if (gCLEDLFPGDD.OMNMOPANPAB == JDMEEOAMAEI.GIHKAGKCKEL.HKEAMBENCAC() && gCLEDLFPGDD.KFBBKDNAHNC != JCHJBLLAAEN.BeforeSendError && JDMEEOAMAEI.GIHKAGKCKEL.OIEEJNMMBEE != KKCKODPIGNM.ECHJPHBBCLB.Closed)
		{
			FEABINBHCGG();
		}
	}

	protected override void AGPJLIIILBC()
	{
		base.AGPJLIIILBC();
		FEABINBHCGG();
	}

	public FKJKFIBMODH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC5*/;
	}

	private void FEABINBHCGG()
	{
		JDMEEOAMAEI.GIHKAGKCKEL.HKEIIHONCDH();
		JDMEEOAMAEI.GIHKAGKCKEL.COMOOCECGDF();
		Singleton<MessageSystemEx>.Instance.SendMessage(DMPBPDCHMJC.ChatNetChannelError, null, null);
		OBOONDNMPED<ELKGCCMHPPH>(JDMEEOAMAEI);
	}

	protected override void KAJHALMNCBI()
	{
		base.KAJHALMNCBI();
		FEABINBHCGG();
	}
}
