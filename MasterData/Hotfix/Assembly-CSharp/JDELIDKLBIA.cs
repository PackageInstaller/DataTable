using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JDELIDKLBIA : JJJIPEBLKII
{
	public GFButton JAOGGIKCLJB;

	public Text PJLEMFOEDCM;

	public GFButton KBJOONPBBDG;

	public RectTransform ILGFOOFHHLB;

	public RectTransform MELDHJLODMP;

	public GFButton AOIKPLIOEOF;

	public Text DCJMHHBGCIB;

	public Text HOGPIKHPKED;

	public Animator KLFMFPNCGND;

	public RectTransform ODPDINHHEKO;

	public Text DAAKEIGOLDB;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<GFButton>("mBtn_Package", out JAOGGIKCLJB);
		JFECKPKINIC.DEEGNNPPAOH<Text>("mText_BagNumMain", out PJLEMFOEDCM);
		JFECKPKINIC.DEEGNNPPAOH<GFButton>("mBtn_Talent", out KBJOONPBBDG);
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mTrans_Talent", out ILGFOOFHHLB);
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mTrans_Score", out MELDHJLODMP);
		JFECKPKINIC.DEEGNNPPAOH<GFButton>("mBtn_Score", out AOIKPLIOEOF);
		JFECKPKINIC.DEEGNNPPAOH<Text>("mText_Score", out DCJMHHBGCIB);
		JFECKPKINIC.DEEGNNPPAOH<Text>("mText_AddScore", out HOGPIKHPKED);
		JFECKPKINIC.DEEGNNPPAOH<Animator>("mAni_Score", out KLFMFPNCGND);
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mTrans_BagTip", out ODPDINHHEKO);
		JFECKPKINIC.DEEGNNPPAOH<Text>("mText_BagTip", out DAAKEIGOLDB);
	}
}
