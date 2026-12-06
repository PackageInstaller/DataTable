using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class HEMNFIMJION : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, GDKGLKCMGFB
{
	public class JBMACPPOBDO
	{
		public uint CPODAAABELI;

		public JBMACPPOBDO(uint BKDBEFPLKAA)
		{
			CPODAAABELI = BKDBEFPLKAA;
		}
	}

	private LobbyLoadingCtrl MJAIPLBKJDI;

	private int OBCMBFIKEIC;

	private int ECOABNENOII;

	private OEOEHHODOMN CKGKHOAOMPI;

	private uint CPODAAABELI;

	private bool OMLIDKCOPJJ;

	private float JCEHMLBBDNF;

	private float LPKDMJFIIGI;

	public KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF KNEHOBDMIMP => this;

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(41503u, null);
		base.FALCDMCOLAO();
		if (!OMLIDKCOPJJ)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1135u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(41505u, null);
		}
	}

	public void DCBAJJNBDMC(float PDHMIFOADMN)
	{
		OBCMBFIKEIC = (int)(PDHMIFOADMN * 100f);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (OMLIDKCOPJJ)
		{
			LPKDMJFIIGI += Time.deltaTime;
			ECOABNENOII = (int)(LPKDMJFIIGI / JCEHMLBBDNF * 100f);
			ECOABNENOII = Mathf.Min(ECOABNENOII, 100);
			MJAIPLBKJDI?.PHAPPIBPKED(ECOABNENOII);
		}
		else if (ECOABNENOII < OBCMBFIKEIC)
		{
			ECOABNENOII += 3;
			MJAIPLBKJDI?.PHAPPIBPKED(ECOABNENOII);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (!OMLIDKCOPJJ)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(0f);
			Singleton<MessageSystemEx>.Instance.SendMessage(1214u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(1429u, null);
		}
	}

	public HEMNFIMJION(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		OBCMBFIKEIC = 0;
		ECOABNENOII = 0;
		if (BLBAOLKJKLI.CEGOMBCLFEM is OEOEHHODOMN cKGKHOAOMPI)
		{
			CKGKHOAOMPI = cKGKHOAOMPI;
		}
		else if (BLBAOLKJKLI.CEGOMBCLFEM is JBMACPPOBDO jBMACPPOBDO)
		{
			CPODAAABELI = jBMACPPOBDO.CPODAAABELI;
			OMLIDKCOPJJ = true;
			JCEHMLBBDNF = (float)LKPKEOCIFAI.IHMIGPPBMCB.AFCLKNFHGGF * 0.001f;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		MJAIPLBKJDI = MLLNNPOCEDM.GetComponentInChildren<LobbyLoadingCtrl>();
		if (CKGKHOAOMPI != null)
		{
			BHCPPIICEPK.MBIGNIIIGFK mBIGNIIIGFK = CKGKHOAOMPI.CBPPBBIJIFP<BHCPPIICEPK.MBIGNIIIGFK>(BHCPPIICEPK.MBIGNIIIGFK.JJHIEGJDPCP);
			if (mBIGNIIIGFK != null)
			{
				MJAIPLBKJDI?.IPNFKGMIGKJ(mBIGNIIIGFK.CPODAAABELI);
			}
			else
			{
				MJAIPLBKJDI?.IPNFKGMIGKJ();
			}
		}
		else if (OMLIDKCOPJJ)
		{
			MJAIPLBKJDI?.IPNFKGMIGKJ(CPODAAABELI);
		}
		MJAIPLBKJDI?.PHAPPIBPKED(ECOABNENOII);
	}

	public bool JGNCMIAPFFJ()
	{
		if (OBCMBFIKEIC >= 99)
		{
			return ECOABNENOII >= 99;
		}
		return false;
	}
}
