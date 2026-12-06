using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using XLua.LuaUiBind;

public class DJJJHOLPJFE : global::ONKMKGKDLOA<object>
{
	private List<JMOKJDAEOEH> CPDIAOCEJHN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private SuperChatScrollerController AHPFHELNOOI;

	private RectTransform ABDALNLHEPI;

	private RectTransform HFGHFMJGDEH;

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is HHGALGGKGAH hHGALGGKGAH)
		{
			hHGALGGKGAH.PKBKGFGNFBL(CPDIAOCEJHN.get_Item(JFDBEBMJNEE));
		}
	}

	protected override void IBFLLHDMMKE()
	{
		AHPFHELNOOI.PLPAJEHLGFB = null;
		AHPFHELNOOI.FNDPOPNPFMI = null;
		base.IBFLLHDMMKE();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AHPFHELNOOI = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mScroll_List");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	public DJJJHOLPJFE(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA, (KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF)null)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AHPFHELNOOI.FNDPOPNPFMI = GMEFNBIMCGK;
		AHPFHELNOOI.PLPAJEHLGFB = LONFKADMIAH;
		CPDIAOCEJHN = Singleton<KILCFJOMFKF>.Instance.KBIHHFHACGO();
		int count = CPDIAOCEJHN.Count;
		HFGHFMJGDEH.KJKHOEOBEPE(count > 0);
		ABDALNLHEPI.KJKHOEOBEPE(count <= 0);
		if (count > 0)
		{
			AHPFHELNOOI.FHFAPLPACHG(count);
		}
	}

	private void GMEFNBIMCGK(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		HHGALGGKGAH iMBDBDFDNLH = new HHGALGGKGAH(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}
}
