using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class MALOPBMFCNF : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	private JCOGPNGFLLA AJFFIPEEMKH;

	private EGAHAJMOIEO CIKJGCICJAL;

	public MALOPBMFCNF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_0007: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0008: Stack underflow*/ == ((double[])/*Error near IL_0007: Stack underflow*/)[/*Error near IL_0004: ldloc 205 (out-of-bounds)*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void KFOCPDLGLLD()
	{
		if (!NFMMPPKLDPM.LJADMMHEHPF)
		{
			NFMMPPKLDPM.BCMMCOOEGDF();
		}
	}

	private void ENGADFKMDHK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		if (CIKJGCICJAL == EGAHAJMOIEO.Win)
		{
			KFOCPDLGLLD();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		int value = 0;
		int iPHIGCPAMGO = 0;
		switch (CIKJGCICJAL)
		{
		case EGAHAJMOIEO.Win:
			value = 0;
			iPHIGCPAMGO = 903178;
			PAGLJCNBAMO();
			break;
		case EGAHAJMOIEO.Lose:
			value = 1;
			iPHIGCPAMGO = 903179;
			break;
		case EGAHAJMOIEO.Over:
			value = 2;
			iPHIGCPAMGO = 903180;
			break;
		}
		AJFFIPEEMKH.OKFLJFIDGIM.SetInteger("Result", value);
		if (!DMAIBPDOCDD.CNEGNMJOJDI.MCDPOOHIEMG)
		{
			BDMBBEEBBJP bDMBBEEBBJP = DMAIBPDOCDD.CNEGNMJOJDI.JAKIJKNIFLO;
			if (bDMBBEEBBJP != null)
			{
				AJFFIPEEMKH.FCHCNDAIAKP.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO), bDMBBEEBBJP.JOHAFKBDFPB.HEDPEIBJEEE);
			}
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPHHALPPCME) =>
		{
			ENGADFKMDHK();
		});
	}

	protected override void IAADGMJOODK()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, true, CPNPJMDIHLD.DzBattleSettlement);
		DMAIBPDOCDD.CNEGNMJOJDI.MMPMEHFGKDJ(KCILNKKMMAA: false, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.OpenTask);
		Singleton<MessageSystemEx>.Instance.SendMessage(1000008u, null);
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void NJFABPPGJEJ(object BPHHALPPCME)
	{
		ENGADFKMDHK();
	}

	private void PAGLJCNBAMO()
	{
		CGBMGEDJEOK.FHDBJEBELGP(64);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, false, CPNPJMDIHLD.DzBattleSettlement);
		DMAIBPDOCDD.CNEGNMJOJDI.MMPMEHFGKDJ(KCILNKKMMAA: true, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.OpenTask);
		AJFFIPEEMKH = new JCOGPNGFLLA(KMJIHGABOMM);
		CIKJGCICJAL = (EGAHAJMOIEO)MDOEPDEILIN;
	}
}
