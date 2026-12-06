using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FLAFGFOJKHI : JJJIPEBLKII
{
	public LuaBindingNew KEFFEGEIKGH;

	public Button NGNOMBAFPAM;

	public Button DOGDEJMEAHE;

	public RectTransform HIFLFOGNBPI;

	public Text JHLFFIGMFKC;

	public Image KKKGDKKHBCF;

	public Text FMJBDPMPOLG;

	public Text KPHPFJFJKNL;

	public ScrollListChild ODHFFLPBKEK;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<LuaBindingNew>("mBind_Energy", out KEFFEGEIKGH);
		KEFFEGEIKGH.DEEGNNPPAOH<ScrollListChild>("mTran_DesItemRoot", out ODHFFLPBKEK);
		KEFFEGEIKGH.DEEGNNPPAOH<Button>("mBtn_Energy", out NGNOMBAFPAM);
		KEFFEGEIKGH.DEEGNNPPAOH<Button>("mBtn_EnergyClose", out DOGDEJMEAHE);
		KEFFEGEIKGH.DEEGNNPPAOH<RectTransform>("mTran_DesRoot", out HIFLFOGNBPI);
		KEFFEGEIKGH.DEEGNNPPAOH<Text>("mText_BlueEnergy", out JHLFFIGMFKC);
		KEFFEGEIKGH.DEEGNNPPAOH<Image>("mImg_BlueEnergy", out KKKGDKKHBCF);
		KEFFEGEIKGH.DEEGNNPPAOH<Text>("mText_DesTitle", out FMJBDPMPOLG);
		KEFFEGEIKGH.DEEGNNPPAOH<Text>("mText_DesDetail", out KPHPFJFJKNL);
	}
}
