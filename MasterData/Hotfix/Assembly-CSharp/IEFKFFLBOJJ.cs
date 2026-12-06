using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IEFKFFLBOJJ
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GLGJDBACKHL;

	private Text KJABGBOGLMD;

	private Text BIMHIODCEBF;

	private RectTransform NCMIGIGFLPK;

	private Text NLFCDOPMFIK;

	private Text EDBAPGBFOHF;

	private Text OFHOHEOBHAF;

	private RectTransform HAOGOIFALJO;

	private RectTransform FCLCNOABNAH;

	public void LAOHAIGECEA()
	{
		Singleton<BGOLELMCJCK>.Instance.ELEDMLNOOIE();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public IEFKFFLBOJJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GLGJDBACKHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SelfExpression");
		KJABGBOGLMD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SelfReward1_1");
		BIMHIODCEBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SelfReward1_2");
		NCMIGIGFLPK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SelfReward_Finish");
		NLFCDOPMFIK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GuildExpression");
		EDBAPGBFOHF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GuildReward1_1");
		OFHOHEOBHAF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GuildReward1_2");
		HAOGOIFALJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish2");
		FCLCNOABNAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish1");
	}

	public void PKBKGFGNFBL()
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		int num = Singleton<BGOLELMCJCK>.Instance.EKCJHIMNOJO();
		int num2 = Singleton<BGOLELMCJCK>.Instance.MNNCOKHIJHP();
		int num3 = Singleton<BGOLELMCJCK>.Instance.GDAGAEMDJBN();
		int num4 = Singleton<BGOLELMCJCK>.Instance.DANLIBPHAIJ();
		uint num5 = Singleton<BGOLELMCJCK>.Instance.NBDPLNCAFAG();
		ulong num6 = Singleton<BGOLELMCJCK>.Instance.FCCFNLKKDDJ();
		if (Singleton<BGOLELMCJCK>.Instance.JDBFMIGPJJM())
		{
			GLGJDBACKHL.text = num5.ToString();
			KJABGBOGLMD.text = num4.ToString();
			BIMHIODCEBF.text = "/" + num;
			NLFCDOPMFIK.text = num6.ToString();
			EDBAPGBFOHF.text = num3.ToString();
			OFHOHEOBHAF.text = "/" + num2;
			FCLCNOABNAH.gameObject.JMHGAPHAOEO(num4 >= num);
			HAOGOIFALJO.gameObject.JMHGAPHAOEO(num3 >= num2);
		}
	}
}
