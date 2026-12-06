using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DMICAOEKELO : JJJIPEBLKII
{
	private const int LIMDIIAICPF = 240401;

	private const int CPKKMPPCAAC = 240404;

	private const int OKPNLHIMFCP = 240408;

	private const string GCIGPOPMFLL = "FadeIn";

	private const string PFBHJHMPDFK = "FadeOut";

	private Image LLLJGHBEFGG;

	private RectTransform LAMPDEIFOLN;

	private Animator IOLNINABNNA;

	public Image AMPKHCHKIHF;

	public Text NKNPLCAILPH;

	public RectTransform IJIPAIJFHEB;

	public CriManaMoviePlayerForUI MEAPJJCNAMJ;

	public Text BJOPCHLECBO;

	private RectTransform GOLHOJIIHCA;

	private RectTransform KJPFBAPBKFO;

	private Text KKIOIBCAENI;

	private RectTransform DGBANBNEIDC;

	public ScrollListChild BDKEAIONPNI;

	public GFButton LKJNBLOJKOK;

	public GameObject COCDEFCDMML;

	public RectTransform HAFLNGAJAFK;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		ScrollListChild scrollListChild = JFECKPKINIC.GMBACJEEACH<ScrollListChild>("mTransInfo");
		Transform transform;
		if (scrollListChild.PGCCFJPCIPJ().Count == 1)
		{
			transform = scrollListChild.PGCCFJPCIPJ().get_Item(0);
		}
		else
		{
			scrollListChild.PNIJEOPHBEE();
			transform = scrollListChild.JBJILGPFMHJ();
		}
		LuaBindingNew component = transform.GetComponent<LuaBindingNew>();
		AJCGEODOEAL(component);
	}

	public void Update(bool OOFNKNIGGKG, NodeTree.FEOOLECBNMD DCNCKLOKFJM, uint JPFNKHLHHGF)
	{
		if (!OOFNKNIGGKG)
		{
			if (DCNCKLOKFJM == NodeTree.FEOOLECBNMD.Activated)
			{
				GOLHOJIIHCA.gameObject.SetActive(value: true);
				KJPFBAPBKFO.gameObject.SetActive(value: false);
				BDKEAIONPNI.gameObject.SetActive(value: false);
				DGBANBNEIDC.gameObject.SetActive(value: false);
			}
			else
			{
				GOLHOJIIHCA.gameObject.SetActive(value: false);
				KJPFBAPBKFO.gameObject.SetActive(value: true);
				KKIOIBCAENI.text = HOMJKCMHFCE.OEFJKLGKDEC(240404);
				BDKEAIONPNI.gameObject.SetActive(value: false);
				DGBANBNEIDC.gameObject.SetActive(value: false);
			}
			return;
		}
		switch (DCNCKLOKFJM)
		{
		case NodeTree.FEOOLECBNMD.Lock:
			GOLHOJIIHCA.gameObject.SetActive(value: false);
			KJPFBAPBKFO.gameObject.SetActive(value: true);
			KKIOIBCAENI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240408), JPFNKHLHHGF);
			DGBANBNEIDC.gameObject.SetActive(value: false);
			break;
		case NodeTree.FEOOLECBNMD.NodeRequire:
			GOLHOJIIHCA.gameObject.SetActive(value: false);
			KJPFBAPBKFO.gameObject.SetActive(value: true);
			KKIOIBCAENI.text = HOMJKCMHFCE.OEFJKLGKDEC(240401);
			DGBANBNEIDC.gameObject.SetActive(value: false);
			break;
		case NodeTree.FEOOLECBNMD.CostRequire:
		case NodeTree.FEOOLECBNMD.Activatable:
			GOLHOJIIHCA.gameObject.SetActive(value: false);
			KJPFBAPBKFO.gameObject.SetActive(value: false);
			BDKEAIONPNI.gameObject.SetActive(value: true);
			DGBANBNEIDC.gameObject.SetActive(value: true);
			COCDEFCDMML?.SetActive(DCNCKLOKFJM == NodeTree.FEOOLECBNMD.Activatable);
			break;
		default:
			GOLHOJIIHCA.gameObject.SetActive(value: true);
			KJPFBAPBKFO.gameObject.SetActive(value: false);
			BDKEAIONPNI.gameObject.SetActive(value: false);
			DGBANBNEIDC.gameObject.SetActive(value: false);
			break;
		}
	}

	public void FJCKNDEFDKB(bool JMIBAFKJDJF)
	{
		LLLJGHBEFGG.raycastTarget = JMIBAFKJDJF;
		LAMPDEIFOLN.gameObject.SetActive(JMIBAFKJDJF);
		if (JMIBAFKJDJF)
		{
			IOLNINABNNA.Play("FadeIn");
		}
		else
		{
			IOLNINABNNA.Play("FadeOut");
		}
	}

	private void AJCGEODOEAL(LuaBindingNew JFECKPKINIC)
	{
		IOLNINABNNA = JFECKPKINIC.GetComponent<Animator>();
		AMPKHCHKIHF = JFECKPKINIC.GMBACJEEACH<Image>("mImg_Icon");
		NKNPLCAILPH = JFECKPKINIC.GMBACJEEACH<Text>("mText_Name");
		IJIPAIJFHEB = JFECKPKINIC.GMBACJEEACH<RectTransform>("mTransVideo");
		MEAPJJCNAMJ = JFECKPKINIC.GMBACJEEACH<CriManaMoviePlayerForUI>("mVideo");
		BJOPCHLECBO = JFECKPKINIC.GMBACJEEACH<Text>("mText_info");
		KJPFBAPBKFO = JFECKPKINIC.GMBACJEEACH<RectTransform>("mTransLock");
		KKIOIBCAENI = JFECKPKINIC.GMBACJEEACH<Text>("mText_Lock");
		DGBANBNEIDC = JFECKPKINIC.GMBACJEEACH<RectTransform>("mTransActivation");
		LKJNBLOJKOK = JFECKPKINIC.GMBACJEEACH<GFButton>("mBtn_Activation");
		COCDEFCDMML = LKJNBLOJKOK.transform.Find("Trans_RedPoint").gameObject;
		BDKEAIONPNI = JFECKPKINIC.GMBACJEEACH<ScrollListChild>("mListConsume");
		GOLHOJIIHCA = JFECKPKINIC.GMBACJEEACH<RectTransform>("mTransActivated");
		LLLJGHBEFGG = JFECKPKINIC.GMBACJEEACH<Image>("mImgBg");
		LAMPDEIFOLN = JFECKPKINIC.GMBACJEEACH<RectTransform>("mTransAction");
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mTrans_Unusable", out HAFLNGAJAFK);
	}
}
