using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NLPEHPEDIEA
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image JLAOPHIJGLJ;

	private Text HKBFFCPCLEB;

	private RectTransform BIKDNDBOLHC;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public NLPEHPEDIEA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(Tuple<int, string> DMLAAAJAFLL)
	{
		BIKDNDBOLHC.KJKHOEOBEPE(DMLAAAJAFLL.Item1 != -1);
		if (DMLAAAJAFLL.Item1 == 0)
		{
			JLAOPHIJGLJ.sprite = BPEABJHNNOE.LNMGKIINMHE();
		}
		else if (DMLAAAJAFLL.Item1 > 0)
		{
			LCKLPHAEICP dataById = LKPKEOCIFAI.LOLLALCNDDC.GetDataById(DMLAAAJAFLL.Item1);
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.LACOLGMKKAJ(dataById.BBMNEBPFMPL);
		}
		HKBFFCPCLEB.text = DMLAAAJAFLL.Item2;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail");
		BIKDNDBOLHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAvatar");
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}
}
