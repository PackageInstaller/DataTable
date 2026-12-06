using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NEDMOELHCIO : JJJIPEBLKII
{
	public LuaBindingNew IAGMEOBIOCP;

	public Button OBGLEOMALLD;

	public Animation OEMEOJGPLJP;

	public Text BHBHKGJCFEN;

	public Text FLNPAKHNEGI;

	public Image GGMGMBPFJNO;

	public Image EEGIEEFOKNK;

	public ScrollListChild JIFFJKLOPGP;

	public SmoothMask IDIEJANMNBL;

	public LuaBindingNew LLHIDDJBGOC;

	public Button HDHFDEPOCBG;

	public ScrollListChild FNOIPMKLKFB;

	public Text NGGKFJGNHGJ;

	public RectTransform FAHAAHCGAAD;

	public LayoutElement DBMGCJDABAL;

	public LayoutElement FEGFLFCIENP;

	public LayoutElement MJIPDPHJNBO;

	public RectTransform HLLILCPIOMF;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<LuaBindingNew>("mBind_Air", out IAGMEOBIOCP);
		IAGMEOBIOCP.DEEGNNPPAOH<Button>("mBtn_Air", out OBGLEOMALLD);
		IAGMEOBIOCP.DEEGNNPPAOH<Text>("mText_AirValue", out BHBHKGJCFEN);
		IAGMEOBIOCP.DEEGNNPPAOH<Image>("mImg_AirBar", out GGMGMBPFJNO);
		IAGMEOBIOCP.DEEGNNPPAOH<ScrollListChild>("mTran_ItemRoot", out JIFFJKLOPGP);
		IAGMEOBIOCP.DEEGNNPPAOH<Animation>("mAni_Full", out OEMEOJGPLJP);
		IAGMEOBIOCP.DEEGNNPPAOH<SmoothMask>("mComp_Fill", out IDIEJANMNBL);
		IAGMEOBIOCP.DEEGNNPPAOH<Text>("mText_AirAdd", out FLNPAKHNEGI);
		IAGMEOBIOCP.DEEGNNPPAOH<Image>("mImg_AirBarBg", out EEGIEEFOKNK);
		GameObject gameObject = AGAKLCLLJEN.KELFAFLJCMA(JIFFJKLOPGP.childItem.gameObject, JIFFJKLOPGP.transform);
		LLHIDDJBGOC = gameObject.GetComponent<LuaBindingNew>();
		LLHIDDJBGOC.DEEGNNPPAOH<Button>("mBtn_Close", out HDHFDEPOCBG);
		LLHIDDJBGOC.DEEGNNPPAOH<ScrollListChild>("mTran_ItemRoot", out FNOIPMKLKFB);
		LLHIDDJBGOC.DEEGNNPPAOH<Text>("mText_AirValue", out NGGKFJGNHGJ);
		LLHIDDJBGOC.DEEGNNPPAOH<RectTransform>("mTran_AirValueRoot", out FAHAAHCGAAD);
		LLHIDDJBGOC.DEEGNNPPAOH<LayoutElement>("mLayout_Red", out DBMGCJDABAL);
		LLHIDDJBGOC.DEEGNNPPAOH<LayoutElement>("mLayout_Blue", out FEGFLFCIENP);
		LLHIDDJBGOC.DEEGNNPPAOH<LayoutElement>("mLayout_Yellow", out MJIPDPHJNBO);
		LLHIDDJBGOC.DEEGNNPPAOH<RectTransform>("mText_AirSegment", out HLLILCPIOMF);
	}
}
