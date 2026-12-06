using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AELNNIJBOCB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private static readonly int GCFBGHHPIBG = Animator.StringToHash("FadeIn_Special");

	private static readonly int MEOFEOLIOCO = Animator.StringToHash("FadeIn_Normal");

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FCMNOBCFLKI;

	private Animator IIELBLPBLKC;

	private Text GECIMGIOBCN;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		uint num = Singleton<KILCFJOMFKF>.Instance.LMJNPBHICAA();
		BCGKPPADEFF dataById = LKPKEOCIFAI.IMPCBCFLMIB.GetDataById(num);
		if (dataById.HBKHEIPIGLF != 0)
		{
			IIELBLPBLKC.SetTrigger(GCFBGHHPIBG);
		}
		else
		{
			IIELBLPBLKC.SetTrigger(MEOFEOLIOCO);
		}
		if (dataById.MEABEPELKID == 0)
		{
			GECIMGIOBCN.text = HOMJKCMHFCE.OEFJKLGKDEC(826123, dataById.OLHFFECDNFK);
		}
		else
		{
			GECIMGIOBCN.text = HOMJKCMHFCE.OEFJKLGKDEC(826124);
		}
	}

	public AELNNIJBOCB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181865092658723E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(FCMNOBCFLKI).onClick = HMKGLPHBJLK;
	}

	private void HMKGLPHBJLK(GameObject ILBHDFODPJI)
	{
		Singleton<KOOODOBOGBA>.Instance.COEDIAPMHBB(LODPNJFOIBN.UILobbyAmoTescoStorePanel);
		Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UILobbyAmoTescoRenewalPanel);
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(FCMNOBCFLKI).onClick = null;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FCMNOBCFLKI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Check");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		GECIMGIOBCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RefreshInfo");
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		uint num = Singleton<KILCFJOMFKF>.Instance.LMJNPBHICAA();
		if (LKPKEOCIFAI.IMPCBCFLMIB.GetDataById(num).HBKHEIPIGLF != 0)
		{
			IIELBLPBLKC.SetTrigger(GCFBGHHPIBG);
		}
		else
		{
			IIELBLPBLKC.SetTrigger(MEOFEOLIOCO);
		}
	}
}
