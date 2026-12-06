using System.Text.RegularExpressions;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OHEBCOCDCAG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public struct EFOKEBCMIPC
	{
		public object CEGOMBCLFEM;

		public string GOLAOIABNFD;

		public string NGKDJOAJPGD;

		public string EKOAAIONCOB;

		public string PPNIOCPKHAJ;

		public bool NIFPGJBJCHO;

		public MessageBoxAction PNBKEKBEALL;

		public string GJOAPGIIBCP;

		public MessageBoxAction FLKHFKCODLD;
	}

	private EFOKEBCMIPC FKBKMEFPPLH;

	public Button DFKHKPJCBEP;

	public Button GDAFPBPJKPG;

	public RectTransform MKEPBHEAOCE;

	public RectTransform CELCJNLKPAD;

	public RectTransform KBGHOENBKBO;

	public RectTransform JHMAABNFFJK;

	public Button EFNGIBDCLCK;

	public Button AHPKDCHMMLK;

	public Button AKDIOGMBLPA;

	public Text KBOMLNAKKAE;

	public Text EGGFMCMCMOK;

	public Text DCFKHIBPADE;

	private void CCBKNLOIBKB()
	{
		FKBKMEFPPLH = default;
		GDAFPBPJKPG.onClick.RemoveListener(JOLABLNNLPK);
		DFKHKPJCBEP.onClick.RemoveListener(JOLABLNNLPK);
		EFNGIBDCLCK.onClick.RemoveListener(JOLABLNNLPK);
		AKDIOGMBLPA.onClick.RemoveListener(HOLNGGADBOO);
		AHPKDCHMMLK.onClick.RemoveListener(HOLNGGADBOO);
	}

	private void HOLNGGADBOO()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		FKBKMEFPPLH.PNBKEKBEALL?.Invoke(FKBKMEFPPLH.CEGOMBCLFEM);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CCBKNLOIBKB();
	}

	public OHEBCOCDCAG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		FKBKMEFPPLH = (EFOKEBCMIPC)BLBAOLKJKLI.CEGOMBCLFEM;
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		EGGFMCMCMOK.text = Regex.Unescape(FKBKMEFPPLH.NGKDJOAJPGD);
		KBOMLNAKKAE.text = FKBKMEFPPLH.GOLAOIABNFD;
		if (FKBKMEFPPLH.NIFPGJBJCHO)
		{
			JHMAABNFFJK.gameObject.SetActive(Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork);
			return;
		}
		JHMAABNFFJK.gameObject.SetActive(value: true);
		DCFKHIBPADE.text = FKBKMEFPPLH.EKOAAIONCOB;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		IPNFKGMIGKJ(MLLNNPOCEDM.transform);
	}

	private void JOLABLNNLPK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		FKBKMEFPPLH.FLKHFKCODLD?.Invoke(FKBKMEFPPLH.CEGOMBCLFEM);
	}

	private void IPNFKGMIGKJ(Transform GLBFMEOGCKC)
	{
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		KBOMLNAKKAE = component.GMBACJEEACH<Text>("mText_TitleText");
		EGGFMCMCMOK = component.GMBACJEEACH<Text>("mText_Content");
		DCFKHIBPADE = component.GMBACJEEACH<Text>("mText_Text");
		CELCJNLKPAD = component.GMBACJEEACH<RectTransform>("mTrans_BtnConfirm");
		MKEPBHEAOCE = component.GMBACJEEACH<RectTransform>("mTrans_BtnCancel");
		KBGHOENBKBO = component.GMBACJEEACH<RectTransform>("mTrans_BtnGoTo");
		EFNGIBDCLCK = component.GMBACJEEACH<Button>("mBtn_BtnCancel");
		EFNGIBDCLCK.onClick.AddListener(JOLABLNNLPK);
		AHPKDCHMMLK = component.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		AHPKDCHMMLK.onClick.AddListener(HOLNGGADBOO);
		AKDIOGMBLPA = component.GMBACJEEACH<Button>("mBtn_BtnGoTo");
		AKDIOGMBLPA.onClick.AddListener(HOLNGGADBOO);
		DFKHKPJCBEP = component.GMBACJEEACH<Button>("mBtn_BgClose");
		DFKHKPJCBEP.onClick.AddListener(JOLABLNNLPK);
		GDAFPBPJKPG = component.GMBACJEEACH<Button>("mBtn_Close");
		GDAFPBPJKPG.onClick.AddListener(JOLABLNNLPK);
		JHMAABNFFJK = component.GMBACJEEACH<RectTransform>("mTrans_Text");
	}
}
