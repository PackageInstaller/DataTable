using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class NFMMPPKLDPM : PFBMJGNNMAN
{
	public static int EENGCLABADP = 65;

	public static int HFOCBLNAPLH = 71;

	public static int ADEDBOJHMML = 1020225;

	public static int EMJACJEBPIC = 1020226;

	private float DKBCEIEJPNA;

	private bool BONLLENDPPG;

	private const int PDLMOJBHJOM = 300;

	private PICDFLDFDMD LIEPCACIPFA;

	public static bool LJADMMHEHPF = false;

	private static bool HBEMINHNHFF = false;

	public NFMMPPKLDPM()
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)((short[])/*Error near IL_0004: Stack underflow*/)[0 - /*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private static bool HFCKOONCHBL()
	{
		return DMAIBPDOCDD.CNEGNMJOJDI.PIEILFNKLGJ().TotalSeconds <= 300.0;
	}

	private void GDCLMAKJJLJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BCMMCOOEGDF();
	}

	public override void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		base.ECEHICEBJCD(ref BLBAOLKJKLI);
	}

	private void PFMOBLHOKAF(float PHLIBECGKMO)
	{
		if (BONLLENDPPG)
		{
			return;
		}
		DKBCEIEJPNA += PHLIBECGKMO;
		if (!(DKBCEIEJPNA <= 1f))
		{
			DKBCEIEJPNA = 0f;
			if (HFCKOONCHBL())
			{
				BONLLENDPPG = true;
				CGBMGEDJEOK.FHDBJEBELGP(HFOCBLNAPLH);
			}
		}
	}

	private void EHEKLJFAKMB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CGBMGEDJEOK.GIHGGCIHBLK(ADEDBOJHMML);
	}

	public override void FLEEKHBILKG()
	{
		CriWareAudioController.AFHFOPNLOOC();
		LIEPCACIPFA = LKPKEOCIFAI.BHEKPJEDLOH.GetDataById(DMAIBPDOCDD.BNNAOFANOEO.GMDNMDHMKPM);
		if (LIEPCACIPFA != null)
		{
			EENGCLABADP = (int)LIEPCACIPFA.KMPMHMCEGPH;
			HFOCBLNAPLH = (int)LIEPCACIPFA.CJLMFNODIAO;
		}
		JDBOEGLHBBG.IMEHFOJFKKB.PBBOFIGLEDD(DMAIBPDOCDD.JOFCDBFLMNO.OBABGIKACIM);
		JDBOEGLHBBG.IMEHFOJFKKB.FPCKGGHPBLC(DMAIBPDOCDD.JOFCDBFLMNO.OBABGIKACIM);
	}

	private void DBDFPBIBAKH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CGBMGEDJEOK.GIHGGCIHBLK(EMJACJEBPIC);
	}

	public static void BCMMCOOEGDF(bool KOIOGLNOFPH = true)
	{
		if (HBEMINHNHFF)
		{
			if (KOIOGLNOFPH)
			{
				CriWareAudioController.IMIOPINBCLD();
			}
			if (HFCKOONCHBL())
			{
				CGBMGEDJEOK.FHDBJEBELGP(HFOCBLNAPLH);
			}
			else
			{
				CGBMGEDJEOK.FHDBJEBELGP(EENGCLABADP);
			}
		}
	}

	public override void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		base.ANNAMAKHFOD(ref BLBAOLKJKLI);
	}

	private void BFNIEEKNKJO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool flag = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ);
		if (eOICOPLMKAL == null)
		{
			LoggerHelper.Error($"   暗区lead GunId {FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ} 找不到cmdData      ");
			return;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(eOICOPLMKAL.BOHJCMEPBHO);
		if (dataById == null)
		{
			return;
		}
		KDBMMHFJHPO dataById2 = LKPKEOCIFAI.JGDKEIMBOJE.GetDataById(dataById.DHHOFLAJEIH);
		if (dataById2 != null && dataById2.BLFHCKIEJKM != 0)
		{
			AEKFOBHKCNL dataById3 = LKPKEOCIFAI.PJFPNMEHFBF.GetDataById(dataById2.BLFHCKIEJKM);
			if (dataById3 != null)
			{
				CGBMGEDJEOK.GIHGGCIHBLK((flag ? dataById3.GMCCHNAFGMJ : dataById3.CNNNGDGKOIJ).BGEHJPHGIKO());
			}
			else
			{
				LoggerHelper.Error("[CriWare Atom] AudioVoiceConfig not exists:" + dataById2.BLFHCKIEJKM);
			}
		}
	}

	public override void NICOKPIEMHN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(110046u, GDCLMAKJJLJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1100013u, EHEKLJFAKMB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1100014u, DBDFPBIBAKH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110092u, BFNIEEKNKJO);
		LIEPCACIPFA = null;
		LJADMMHEHPF = false;
		JDBOEGLHBBG.IMEHFOJFKKB.GCOIBHGFMOC();
		HBEMINHNHFF = false;
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		PFMOBLHOKAF(PHLIBECGKMO);
	}

	public override void GHPCAEGMIMN()
	{
		HBEMINHNHFF = true;
		Singleton<MessageSystemEx>.Instance.AddListener(110046u, GDCLMAKJJLJ);
		Singleton<MessageSystemEx>.Instance.AddListener(1100013u, EHEKLJFAKMB);
		Singleton<MessageSystemEx>.Instance.AddListener(1100014u, DBDFPBIBAKH);
		Singleton<MessageSystemEx>.Instance.AddListener(110092u, BFNIEEKNKJO);
	}
}
