using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class KPKFCIEJDNC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, GDKGLKCMGFB
{
	private LobbyTransitionLoadingCtrl MJAIPLBKJDI;

	private int OBCMBFIKEIC;

	private int ECOABNENOII;

	private bool OMLIDKCOPJJ;

	private float JCEHMLBBDNF;

	private float LPKDMJFIIGI;

	public KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF KNEHOBDMIMP => this;

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(41503u, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(41505u, null);
		base.FALCDMCOLAO();
	}

	public bool JGNCMIAPFFJ()
	{
		if (OBCMBFIKEIC >= 99)
		{
			return ECOABNENOII >= 99;
		}
		return false;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MJAIPLBKJDI?.IPNFKGMIGKJ();
		MJAIPLBKJDI?.PHAPPIBPKED(ECOABNENOII);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		LPKDMJFIIGI += Time.deltaTime;
		ECOABNENOII = (int)(LPKDMJFIIGI / JCEHMLBBDNF * 100f);
		ECOABNENOII = Mathf.Min(ECOABNENOII, 100);
		MJAIPLBKJDI?.PHAPPIBPKED(ECOABNENOII);
	}

	public KPKFCIEJDNC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		OBCMBFIKEIC = 0;
		ECOABNENOII = 0;
	}

	public void DCBAJJNBDMC(float PDHMIFOADMN)
	{
		OBCMBFIKEIC = (int)(PDHMIFOADMN * 100f);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		JCEHMLBBDNF = (float)LKPKEOCIFAI.IHMIGPPBMCB.AFCLKNFHGGF * 0.001f;
		MJAIPLBKJDI = MLLNNPOCEDM.GetComponentInChildren<LobbyTransitionLoadingCtrl>();
	}
}
