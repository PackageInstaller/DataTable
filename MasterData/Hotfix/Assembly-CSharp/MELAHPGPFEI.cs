using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MELAHPGPFEI : LAFHHMMEIFI
{
	private NDFIBDDCFNE OIAPNLFMIFI;

	private List<JPLPBAEFHDP> GFAJAHGECBK = new List<JPLPBAEFHDP>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text EANMNJCIKNF;

	private RectTransform MAPPKGKABIM;

	private RectTransform LDOOLNHLGAJ;

	private RectTransform AEBKOFKJAMC;

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		OIAPNLFMIFI.MHEEICBDOEE();
		OIAPNLFMIFI = null;
		for (int num = GFAJAHGECBK.Count - 1; num >= 0; num--)
		{
			GFAJAHGECBK.get_Item(num).MHEEICBDOEE();
		}
		GFAJAHGECBK.Clear();
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public MELAHPGPFEI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		EANMNJCIKNF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		if (OIAPNLFMIFI == null)
		{
			OIAPNLFMIFI = new NDFIBDDCFNE(MAPPKGKABIM, MDBOOEDJLKF: true);
			Dictionary<string, int> oEDJAIAEONJ = new Dictionary<string, int> { { "id", 1 } };
			OIAPNLFMIFI.PKBKGFGNFBL(oEDJAIAEONJ);
			OIAPNLFMIFI.PIFEODEPDGD(100);
		}
		Singleton<OKFGMLFEPHC>.Instance.DIMELHONMOK();
		OHECBEBEKKP();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EANMNJCIKNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Info");
		MAPPKGKABIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Currency");
		LDOOLNHLGAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GetWay");
		AEBKOFKJAMC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GetWay");
	}

	private void OHECBEBEKKP()
	{
		for (int num = GFAJAHGECBK.Count - 1; num >= 0; num--)
		{
			GFAJAHGECBK.get_Item(num).MHEEICBDOEE();
		}
		GFAJAHGECBK.Clear();
		List<ONFEOKGDFMJ> list = LKPKEOCIFAI.FJJFDMJOEPA.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			ONFEOKGDFMJ oHOBGIGFMNL = list.get_Item(i);
			RectTransform rectTransform = Object.Instantiate(AEBKOFKJAMC, LDOOLNHLGAJ);
			rectTransform.gameObject.SetActive(value: true);
			JPLPBAEFHDP jPLPBAEFHDP = new JPLPBAEFHDP(rectTransform);
			jPLPBAEFHDP.PKBKGFGNFBL(oHOBGIGFMNL);
			GFAJAHGECBK.Add(jPLPBAEFHDP);
		}
	}

	public void MHEEICBDOEE()
	{
	}
}
