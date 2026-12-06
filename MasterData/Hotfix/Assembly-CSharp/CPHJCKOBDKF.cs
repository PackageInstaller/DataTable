using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CPHJCKOBDKF
{
	private string PNGCMDKCJHK = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/{0}.png";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform EOBHELMIIEL;

	private RectTransform CMKLGAFEKJI;

	private Image GCLAMIDCKEG;

	private Text PNDCIAEAIHM;

	private RectTransform OPMCAAFEACI;

	private RectTransform IMMJFLDAPLO;

	private Image GBPKIOJKBPO;

	public void OOBMAFNFHCM(IDFCKGJCCBC DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		if (PNDCIAEAIHM != null)
		{
			PNDCIAEAIHM.text = DMLAAAJAFLL.ENMNKBIPHDM;
			if (HNCAKOMPGOM(DMLAAAJAFLL.JMINAJFPGHL, out var DEMILDDLMBN))
			{
				PNDCIAEAIHM.color = DEMILDDLMBN;
			}
			else
			{
				PNDCIAEAIHM.color = Color.white;
			}
		}
		IMMJFLDAPLO.KJKHOEOBEPE(DMLAAAJAFLL.CKLEOGKLDFC);
		OPMCAAFEACI.KJKHOEOBEPE(DMLAAAJAFLL.ODHPGJCLDJN);
		if (GCLAMIDCKEG != null)
		{
			bool flag = !string.IsNullOrEmpty(DMLAAAJAFLL.GPCAEFFCAME);
			GCLAMIDCKEG.transform.parent.gameObject.JMHGAPHAOEO(flag);
			if (flag)
			{
				GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(DMLAAAJAFLL.GPCAEFFCAME));
				if (HNCAKOMPGOM(DMLAAAJAFLL.NAKFAGCFHAK, out var DEMILDDLMBN2))
				{
					GCLAMIDCKEG.color = DEMILDDLMBN2;
				}
			}
		}
		if (HNCAKOMPGOM(DMLAAAJAFLL.BKFHMGGFCPB, out var DEMILDDLMBN3) && GBPKIOJKBPO != null)
		{
			GBPKIOJKBPO.color = DEMILDDLMBN3;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mAnimator");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		OPMCAAFEACI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Up");
		IMMJFLDAPLO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Down");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
	}

	private static bool HNCAKOMPGOM(string MGGJLFCKDJH, out Color DEMILDDLMBN)
	{
		DEMILDDLMBN = Color.white;
		if (string.IsNullOrEmpty(MGGJLFCKDJH))
		{
			return false;
		}
		return ColorUtility.TryParseHtmlString(MGGJLFCKDJH.StartsWith("#") ? MGGJLFCKDJH : ("#" + MGGJLFCKDJH), out DEMILDDLMBN);
	}

	public void MHEEICBDOEE()
	{
		IIOABMACGMK = null;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public CPHJCKOBDKF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
