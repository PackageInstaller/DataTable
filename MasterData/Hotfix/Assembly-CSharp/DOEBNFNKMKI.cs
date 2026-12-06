using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DOEBNFNKMKI
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text JBBGBKGHMPL;

	private Text BGMGBCBCJDD;

	private RectTransform GNKBEFFADIE;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL()
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		string text = Singleton<HNKJJLDNLFI>.Instance.FACFINBNJAK();
		GAPBBEOBNKF.text = text;
		if (text.StartsWith(HOMJKCMHFCE.OEFJKLGKDEC(10014)))
		{
			GAPBBEOBNKF.color = INHJLCAAIPN.GMHADONGPNB;
		}
		else
		{
			GAPBBEOBNKF.color = INHJLCAAIPN.MLALHPNPMHN;
		}
		int num = Singleton<HNKJJLDNLFI>.Instance.DLJNBHIBLEC();
		int num2 = Singleton<HNKJJLDNLFI>.Instance.BBKDKLLFKHB();
		JBBGBKGHMPL.text = num2.ToString();
		BGMGBCBCJDD.text = "/" + num;
		GNKBEFFADIE.gameObject.JMHGAPHAOEO(num2 >= num);
	}

	public DOEBNFNKMKI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void LAOHAIGECEA()
	{
		int num = 1;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatMythicMainPanel, num);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		JBBGBKGHMPL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1_1");
		BGMGBCBCJDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1_2");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
	}
}
