using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OLJOPIJFEPB : JJJIPEBLKII
{
	public UICountdown LFEMDIMGEAF;

	public Button MEHKNMHLPND;

	public Text LKDGOLPMHJD;

	public Text CFPLGCBJCOP;

	public Text DOACMMLEIHE;

	public Text FHOJIIOKDOC;

	public Button AJHKGIIBAME;

	public RectTransform PFNHODBBFGP;

	public RectTransform NCGGOCPPBEG;

	public Button CELPAOPEDGP;

	public Text ODCPACHNOMO;

	public Text MMDAHKINOFD;

	public RectTransform LOBEHHKLAJJ;

	public RectTransform BEJMAFMAHCM;

	public RectTransform NNAHJDKPLGD;

	public ScrollListChild IICLJPJIFBC;

	public RectTransform KIEMBBLPCGE;

	public Button IFMDMFOLHDC;

	public RectTransform INNBGDPBFIG;

	public Image ACLOBKDDLHG;

	public Text CACPDLNOHEC;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		LuaBindingNew component = JFECKPKINIC.GMBACJEEACH<RectTransform>("mTrans_Ethnic").GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<UICountdown>("mText_ResetTime", out LFEMDIMGEAF);
		component.DEEGNNPPAOH<Button>("mBtn_Reward", out MEHKNMHLPND);
		component.DEEGNNPPAOH<Text>("mText_Information", out LKDGOLPMHJD);
		component.DEEGNNPPAOH<Text>("mText_Gold", out CFPLGCBJCOP);
		component.DEEGNNPPAOH<Text>("mText_Purple", out DOACMMLEIHE);
		component.DEEGNNPPAOH<Text>("mText_Blue", out FHOJIIOKDOC);
		component.DEEGNNPPAOH<Button>("mBtn_Talent", out AJHKGIIBAME);
		component.DEEGNNPPAOH<RectTransform>("mTrans_Lock", out PFNHODBBFGP);
		component.DEEGNNPPAOH<RectTransform>("mTrans_TalentRedPoint", out NCGGOCPPBEG);
		component.DEEGNNPPAOH<Button>("mBtn_Score", out CELPAOPEDGP);
		component.DEEGNNPPAOH<Text>("mText_Score", out ODCPACHNOMO);
		component.DEEGNNPPAOH<Text>("mText_Total", out MMDAHKINOFD);
		component.DEEGNNPPAOH<RectTransform>("mTrans_ScoreRedPoint", out LOBEHHKLAJJ);
		component.DEEGNNPPAOH<RectTransform>("mTrans_MapPoint1", out BEJMAFMAHCM);
		component.DEEGNNPPAOH<RectTransform>("mTrans_MapPoint2", out NNAHJDKPLGD);
		component.DEEGNNPPAOH<ScrollListChild>("mList_MapItem", out IICLJPJIFBC);
		component.DEEGNNPPAOH<RectTransform>("mTrans_HiddenStage", out KIEMBBLPCGE);
		component.DEEGNNPPAOH<Button>("mBtn_HiddenStage", out IFMDMFOLHDC);
		component.DEEGNNPPAOH<RectTransform>("mTrans_HiddenStageRedPoint", out INNBGDPBFIG);
		component.DEEGNNPPAOH<Image>("mIcon_AutoCoin", out ACLOBKDDLHG);
		component.DEEGNNPPAOH<Text>("mText_AutoCoinNum", out CACPDLNOHEC);
	}

	public Transform GNGLOGNENCG(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= BEJMAFMAHCM.childCount)
		{
			return null;
		}
		return BEJMAFMAHCM.GetChild(JFDBEBMJNEE);
	}

	public RectTransform GEFKPBHAHDH(Transform IIHMKDNGOAA)
	{
		Transform transform = IICLJPJIFBC.JBJILGPFMHJ(IIHMKDNGOAA);
		transform.localPosition = Vector3.zero;
		return transform as RectTransform;
	}

	public void NAMBDHGDPNC(Transform OFMMBJAKPIN)
	{
		IICLJPJIFBC.HPHCNHJIOMP(OFMMBJAKPIN);
	}
}
