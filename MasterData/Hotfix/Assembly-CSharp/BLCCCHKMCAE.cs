using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BLCCCHKMCAE : JJJIPEBLKII
{
	public LuaBindingNew BEPFGCCHJHH;

	public Button LOJIPDBHIGE;

	public Button JKOBHFPBOBK;

	public RectTransform FHKEFELLMBI;

	public Animator CGFFLCKEBIB;

	public RectTransform DEOLLPMDABI;

	public Text JMPGBFMPNJD;

	public Text PAIAHLCCIMP;

	public Text MMHGBACBANP;

	public Image KINJGGJIPAP;

	public Image JNCBDONCCPA;

	public Image EADCICDCGIL;

	public RectTransform ABMMCMCEBMK;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<LuaBindingNew>("mBind_Vigilant", out BEPFGCCHJHH);
		BEPFGCCHJHH.DEEGNNPPAOH<Button>("mBtn_Vigilant", out LOJIPDBHIGE);
		BEPFGCCHJHH.DEEGNNPPAOH<Button>("mBtn_VigilantClose", out JKOBHFPBOBK);
		BEPFGCCHJHH.DEEGNNPPAOH<RectTransform>("mTran_VigilantDes", out FHKEFELLMBI);
		BEPFGCCHJHH.DEEGNNPPAOH<RectTransform>("mTran_InfoChild", out ABMMCMCEBMK);
		BEPFGCCHJHH.DEEGNNPPAOH<Animator>("mAin_VigiLevel", out CGFFLCKEBIB);
		BEPFGCCHJHH.DEEGNNPPAOH<RectTransform>("mTran_SpeedUp", out DEOLLPMDABI);
		BEPFGCCHJHH.DEEGNNPPAOH<Text>("mText_VigilantValue", out JMPGBFMPNJD);
		BEPFGCCHJHH.DEEGNNPPAOH<Text>("mText_VigiLevel", out PAIAHLCCIMP);
		BEPFGCCHJHH.DEEGNNPPAOH<Text>("mText_VigiPrecent", out MMHGBACBANP);
		BEPFGCCHJHH.DEEGNNPPAOH<Image>("mImg_VigiBarValue", out KINJGGJIPAP);
		BEPFGCCHJHH.DEEGNNPPAOH<Image>("mImg_VigiBarAddValue", out JNCBDONCCPA);
		BEPFGCCHJHH.DEEGNNPPAOH<Image>("mImg_VigiBar", out EADCICDCGIL);
	}
}
