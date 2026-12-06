using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GMCKDBIAKFP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public GameObject OHFCAEPNGJN;

	private Image KOECAIJNHBF;

	private int? EJDCHNGLIMN;

	private string APDCNFHOJBJ;

	private GEDOJPFMCMG IOJPEFJHEJM;

	private PCODPEIDJAH KIIEAPKCGMK;

	private RectTransform PKOHLEGPCGM;

	private RectTransform FIJKGIAJDMF;

	private Button PIENGCEEJEK;

	private Text DBJFDPODOCA;

	private Text OPJALGPNDCJ;

	private Image EFMPEBCELCB;

	private Transform COKGEOCJMNG;

	private Transform PCPKFGAONHB;

	private bool JFKGONDMNIN;

	private float MLPLJGPDIGC;

	private List<GameObject> PNPEAKHFCCO;

	private List<Sprite> MLKBHFEFIGG;

	private Dictionary<string, Component> BBMNEBPFMPL = new Dictionary<string, Component>();

	protected override void FALCDMCOLAO()
	{
		if (PIENGCEEJEK != null)
		{
			PIENGCEEJEK.onClick.RemoveListener(ANKOEBNILDF);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		if (MMCIMBBDCPD.CEGOMBCLFEM is (int, GEDOJPFMCMG) tuple)
		{
			EJDCHNGLIMN = tuple.Item1;
			IOJPEFJHEJM = tuple.Item2;
		}
		else
		{
			IOJPEFJHEJM = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
			EJDCHNGLIMN = (int?)MMCIMBBDCPD.CEGOMBCLFEM;
		}
		KIIEAPKCGMK = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(IOJPEFJHEJM.MCGAGLHLLPG);
		LuaBindingNew component = MLLNNPOCEDM.transform.GetComponent<LuaBindingNew>();
		for (int i = 0; i < component.HOBDJGKFHHB.Count; i++)
		{
			BBMNEBPFMPL.set_Item(component.HOBDJGKFHHB.get_Item(i), component.BOPCJOMIGAC(component.HOBDJGKFHHB.get_Item(i)));
		}
		DBJFDPODOCA = BBMNEBPFMPL.get_Item("m_PanelText") as Text;
		OPJALGPNDCJ = BBMNEBPFMPL.get_Item("m_TextName") as Text;
		PKOHLEGPCGM = BBMNEBPFMPL.get_Item("m_TransPanel") as RectTransform;
		FIJKGIAJDMF = BBMNEBPFMPL.get_Item("m_TransAvatar") as RectTransform;
		PIENGCEEJEK = BBMNEBPFMPL.get_Item("m_BtnNextScreen") as Button;
		KOECAIJNHBF = BBMNEBPFMPL.get_Item("m_ImageAvatar") as Image;
		COKGEOCJMNG = BBMNEBPFMPL.get_Item("m_BasePanel") as RectTransform;
		EFMPEBCELCB = BBMNEBPFMPL.get_Item("m_ImageMask") as Image;
		PCPKFGAONHB = BBMNEBPFMPL.get_Item("mTrans_DragHandler") as RectTransform;
		PIENGCEEJEK.onClick.AddListener(ANKOEBNILDF);
		PNPEAKHFCCO = new List<GameObject>();
		MLKBHFEFIGG = new List<Sprite>();
		PKOHLEGPCGM.gameObject.SetActive(value: false);
		BBMNEBPFMPL.get_Item("m_SkipButton").gameObject.SetActive(value: false);
		float pBJNMIALFIJ = (float)LKPKEOCIFAI.CAHFMCNKGKL.JHOEFEPMMKH;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object o) =>
		{
			_ = -25;
			/*Error near IL_0002: Invalid branch target*/;
		});
	}

	private void ANKOEBNILDF()
	{
		_ = -25;
		/*Error near IL_0002: Invalid branch target*/;
	}

	public GMCKDBIAKFP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void IFAHFLNJCLO()
	{
		if (OHFCAEPNGJN == null)
		{
			OHFCAEPNGJN = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Tutorial).FCAFBHNFJAB.gameObject;
			OHFCAEPNGJN.SetActive(value: true);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		IFAHFLNJCLO();
		MLLNNPOCEDM.SetActive(value: false);
		switch (EJDCHNGLIMN)
		{
		case 2:
		{
			uint num2 = LKPKEOCIFAI.BOPCKECOHHO.GetDataById(KIIEAPKCGMK.IHCHOJFOAAJ).PPOCNBAMMCH;
			APDCNFHOJBJ = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(num2).NHIJNFCHPLL);
			break;
		}
		case 3:
		{
			uint num = LKPKEOCIFAI.BOPCKECOHHO.GetDataById(KIIEAPKCGMK.IHCHOJFOAAJ).ABMMACDJIMN;
			APDCNFHOJBJ = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(num).NHIJNFCHPLL);
			break;
		}
		}
		OPJALGPNDCJ.text = JPKBLHJDOAI.MEKONCAOKFG(KIIEAPKCGMK.MOLMKCBPIAH);
		DBJFDPODOCA.text = APDCNFHOJBJ;
		KOECAIJNHBF.sprite = APCFNMEIDEM.MGDHICNJGFG(IOJPEFJHEJM.BOJNNPENBGF.NMNNDHHFFIC, IOJPEFJHEJM.BOJNNPENBGF.BFBADFOJAOI);
		PIENGCEEJEK.onClick.AddListener(ANKOEBNILDF);
		MLLNNPOCEDM.SetActive(value: true);
		PKOHLEGPCGM.gameObject.SetActive(value: true);
		Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI).FCAFBHNFJAB.gameObject.SetActive(value: false);
	}
}
