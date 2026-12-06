using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OLPADJELEKN : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	private Text FPDHOOBECKC;

	private Text NIFIEBOENCP;

	private Text HMMJAIILOMF;

	private Text DMHLLCJIPIA;

	private Text IEAHGNKPIDC;

	private Text AAGPMINIEOD;

	private Transform BBNHAEJEKFE;

	private Transform IDLIKMAGJMM;

	private Transform HEBIGMHGPGP;

	private Transform IIHMKDNGOAA;

	private Image FBNNJNBPPAN;

	private Text DEKPPNIKPJD;

	private Button LHOAKLHLOPK;

	private Canvas ABDMLPHPMIP;

	private Text LJOJGPGHLNP;

	private Text PFDBKPGILDB;

	private Sequence EEDAOOIMGBM;

	private CanvasGroup KPBFJPDCEGC;

	private Animator OKFLJFIDGIM;

	protected override void FAGHHFMMNLH()
	{
		MHCKECCEIAH.BHFILGOOKKA(EMFFPAFKCJI, 9999);
		KPBFJPDCEGC = KMJIHGABOMM.GetComponent<CanvasGroup>();
		KMJIHGABOMM.gameObject.SetActive(value: false);
		LuaBindingNew component = EMFFPAFKCJI.GetComponent<LuaBindingNew>();
		BBNHAEJEKFE = component.GMBACJEEACH<Transform>("mLeftTrans");
		IDLIKMAGJMM = component.GMBACJEEACH<Transform>("mRightTrans");
		HEBIGMHGPGP = component.GMBACJEEACH<Transform>("mLeftDownTrans");
		DMHLLCJIPIA = component.GMBACJEEACH<Text>("mLeftCampNameText");
		AAGPMINIEOD = component.GMBACJEEACH<Text>("mRightCampNameText");
		IEAHGNKPIDC = component.GMBACJEEACH<Text>("mLeftDownCampNameText");
		FPDHOOBECKC = component.GMBACJEEACH<Text>("mLeftEnemyNameText");
		NIFIEBOENCP = component.GMBACJEEACH<Text>("mRightEnemyNameText");
		HMMJAIILOMF = component.GMBACJEEACH<Text>("mLeftDownEnemyNameText");
		LHOAKLHLOPK = component.GMBACJEEACH<Button>("mScreenBtn");
		OKFLJFIDGIM = component.GMBACJEEACH<Animator>("mAnimator");
		IIHMKDNGOAA = component.GMBACJEEACH<Transform>("mRoot");
		LHOAKLHLOPK.onClick.AddListener(BPNKIHNBAED);
		LHOAKLHLOPK.interactable = false;
		EEDAOOIMGBM = DOTween.Sequence();
		EEDAOOIMGBM.AppendInterval(2.5f);
		EEDAOOIMGBM.AppendCallback(EOPMAFPMHPK);
		EEDAOOIMGBM.SetAutoKill(autoKillOnCompletion: false);
		EEDAOOIMGBM.Pause();
		JIMBEGHOAAG = false;
		Singleton<MessageSystemEx>.Instance.AddListener(610u, FJJILBMMCDP);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, LHOAKLHLOPK);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (!(MDOEPDEILIN is object[] array))
		{
			return;
		}
		BossNamePos.PJDDIDBBHND pJDDIDBBHND = (BossNamePos.PJDDIDBBHND)array[0];
		KMJIHGABOMM.gameObject.SetActive(value: true);
		switch (pJDDIDBBHND)
		{
		case BossNamePos.PJDDIDBBHND.Left:
			BBNHAEJEKFE.gameObject.SetActive(value: true);
			IDLIKMAGJMM.gameObject.SetActive(value: false);
			HEBIGMHGPGP.gameObject.SetActive(value: false);
			OKFLJFIDGIM.SetInteger("NewEnemyShow_FadeOut", 0);
			break;
		case BossNamePos.PJDDIDBBHND.Right:
			BBNHAEJEKFE.gameObject.SetActive(value: false);
			IDLIKMAGJMM.gameObject.SetActive(value: true);
			HEBIGMHGPGP.gameObject.SetActive(value: false);
			OKFLJFIDGIM.SetInteger("NewEnemyShow_FadeOut", 1);
			break;
		case BossNamePos.PJDDIDBBHND.LeftDown:
			BBNHAEJEKFE.gameObject.SetActive(value: false);
			IDLIKMAGJMM.gameObject.SetActive(value: false);
			HEBIGMHGPGP.gameObject.SetActive(value: true);
			OKFLJFIDGIM.SetInteger("NewEnemyShow_FadeOut", 3);
			break;
		}
		KIGIFPPMDJM kIGIFPPMDJM = (KIGIFPPMDJM)array[1];
		int num = (int)array[2];
		if (num != 0)
		{
			string text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(num).NHIJNFCHPLL);
			FPDHOOBECKC.text = text;
		}
		else
		{
			FPDHOOBECKC.text = JPKBLHJDOAI.MEKONCAOKFG(kIGIFPPMDJM.LOFOELMBDBM);
		}
		APCFNMEIDEM.OLNAPJDDHDK(kIGIFPPMDJM.GECJANICDID, kIGIFPPMDJM.OMBMBNHHFID());
		GBNIEFMANKP dataById = LKPKEOCIFAI.ODBJKFBKPHF.GetDataById(kIGIFPPMDJM.KCOMKDFAKMH);
		if (dataById != null)
		{
			DMHLLCJIPIA.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		}
		else
		{
			Debug.LogError($"UINewBossShowPanel >> enemy_camp:{kIGIFPPMDJM.KCOMKDFAKMH} can't find CampData!");
		}
		EEDAOOIMGBM.Restart();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			if (KPBFJPDCEGC != null)
			{
				KPBFJPDCEGC.alpha = 1f;
			}
		});
	}

	private void FJJILBMMCDP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		IIHMKDNGOAA.gameObject.SetActive(value: false);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(16, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public OLPADJELEKN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	[CompilerGenerated]
	private void NALLGMGIIEK(object BPHHALPPCME)
	{
		if (KPBFJPDCEGC != null)
		{
			KPBFJPDCEGC.alpha = 1f;
		}
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(610u, FJJILBMMCDP);
		base.FALCDMCOLAO();
	}

	private void BPNKIHNBAED()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(16, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public void EOPMAFPMHPK()
	{
		LHOAKLHLOPK.interactable = true;
	}
}
