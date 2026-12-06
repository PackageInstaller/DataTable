using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CNOENGIPCEI
{
	public const string JHGKOADIILN = "UIRes/Atlas/EndlessTower/Img_EndlessTowerRankReward_1";

	public const string JAPBIFBHAFO = "UIRes/Atlas/EndlessTower/Img_EndlessTowerRankReward_2";

	public const string LFAKKGJDCIE = "UIRes/Atlas/EndlessTower/Img_EndlessTowerRankReward_3";

	private uint PNNMKIICJPD;

	private uint JDOAEINPJFL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MJMIPKLNPOA;

	private RectTransform EJGGFKJKHPB;

	private RectTransform ICGEFHIAJDD;

	private Image GCLAMIDCKEG;

	private Image GBPKIOJKBPO;

	private RectTransform KCLJHJBGHGG;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public CNOENGIPCEI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		EJGGFKJKHPB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Max");
		ICGEFHIAJDD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RankNow");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		KCLJHJBGHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSel");
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void PKBKGFGNFBL(uint PNNMKIICJPD, uint JDOAEINPJFL, int JFDBEBMJNEE)
	{
		HBNPBKKNGHC dataById = LKPKEOCIFAI.KOGFOBNODLE.GetDataById(PNNMKIICJPD);
		if (dataById == null)
		{
			return;
		}
		this.PNNMKIICJPD = PNNMKIICJPD;
		this.JDOAEINPJFL = JDOAEINPJFL;
		MJMIPKLNPOA.text = dataById.LIKDJPIGFAF.EFBNCCHMFCE;
		GCLAMIDCKEG.DMDCAAIMKDO(APCFNMEIDEM.OOIALDOLBOF(dataById.GPCAEFFCAME));
		EJGGFKJKHPB.EJIOKCJNFOL(JMIBAFKJDJF: false);
		ICGEFHIAJDD.EJIOKCJNFOL(JMIBAFKJDJF: false);
		switch (JFDBEBMJNEE)
		{
		case 0:
			GBPKIOJKBPO.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/EndlessTower/Img_EndlessTowerRankReward_1");
			break;
		case 1:
			GBPKIOJKBPO.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/EndlessTower/Img_EndlessTowerRankReward_2");
			break;
		default:
			GBPKIOJKBPO.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/EndlessTower/Img_EndlessTowerRankReward_3");
			break;
		}
		KCLJHJBGHGG.EJIOKCJNFOL(JMIBAFKJDJF: false);
		EFEPLNMFCBB.HKHKOJCANEC hKHKOJCANEC = Singleton<EFEPLNMFCBB>.Instance.CFEBPAFDIIH(JDOAEINPJFL);
		if (hKHKOJCANEC != null)
		{
			uint num = 0u;
			if (hKHKOJCANEC.JHKAPJMIBFK != 0)
			{
				num = EFEPLNMFCBB.AFIOFMDLEAJ(JDOAEINPJFL, 1u, hKHKOJCANEC.JHKAPJMIBFK);
			}
			if (num == 0)
			{
				num = EFEPLNMFCBB.AFIOFMDLEAJ(JDOAEINPJFL, 2u, hKHKOJCANEC.BDCJPCCFAEL);
			}
			bool jMIBAFKJDJF = num == PNNMKIICJPD;
			ICGEFHIAJDD.EJIOKCJNFOL(jMIBAFKJDJF);
			KCLJHJBGHGG.EJIOKCJNFOL(jMIBAFKJDJF);
		}
	}
}
