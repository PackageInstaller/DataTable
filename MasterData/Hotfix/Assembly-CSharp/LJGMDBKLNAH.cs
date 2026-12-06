using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.Rendering;
using XLua.LuaUiBind;

public class LJGMDBKLNAH
{
	private uint OLJGJMBGMIG;

	private int GLEAACIGCAO;

	private List<LoopListViewItem2ForChat> FJCKKPPFOEF = new List<LoopListViewItem2ForChat>();

	private NLIPJPDNPAP GJNOMPGDBKL;

	private VolumeProfile EDPDLDCEHBG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private SuperChatScrollerController JAFPNGMOMPM;

	private void ONPCLADDBKN(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		NJIMDEOHIPL nJIMDEOHIPL = (NJIMDEOHIPL)(OIAPNLFMIFI.DMLAAAJAFLL = new NJIMDEOHIPL(OIAPNLFMIFI.HEBBAPGFALO));
		FJCKKPPFOEF.Add(OIAPNLFMIFI);
		nJIMDEOHIPL.JDGAPEDHOFL(FAPBGGDGHCG);
	}

	private void OJJOGEKAMEK()
	{
		IReadOnlyList<LoopListViewItem2ForChat> readOnlyList = JAFPNGMOMPM.LIEAFHPMJJP();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			JAFPNGMOMPM.GDHKJHHKLAN(readOnlyList.get_Item(i).CKBCDPFIMLH);
		}
	}

	private void FAPBGGDGHCG(uint EAMJDLKEBIC, int HKBKMKOIBMD)
	{
		if (OLJGJMBGMIG != EAMJDLKEBIC)
		{
			OLJGJMBGMIG = EAMJDLKEBIC;
			GJNOMPGDBKL = LKPKEOCIFAI.GJKMLBNOOIN.GetDataById(OLJGJMBGMIG);
			OJJOGEKAMEK();
		}
		COHEKJIAPEH.GEFBMLGCNOA = OLJGJMBGMIG;
		string text = null;
		if (HKBKMKOIBMD >= 0)
		{
			text = GJNOMPGDBKL.DGNAEEICDBI;
		}
		else
		{
			HKBKMKOIBMD = -HKBKMKOIBMD;
			text = GJNOMPGDBKL.FCEEKOELMII;
		}
		if (EDPDLDCEHBG != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(EDPDLDCEHBG);
		}
		if (!string.IsNullOrEmpty(text))
		{
			EDPDLDCEHBG = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<VolumeProfile>("Assets/_UI/Lobby/Camera/CameraFilterProfile/" + text + ".asset");
			if (EDPDLDCEHBG != null)
			{
				BOOPBKPHOMA.IMEHFOJFKKB.CCKCCEAFMEK(EDPDLDCEHBG, (float)HKBKMKOIBMD / 100f);
			}
			else
			{
				BOOPBKPHOMA.IMEHFOJFKKB.BAFFEEAICPI();
			}
		}
		else
		{
			BOOPBKPHOMA.IMEHFOJFKKB.BAFFEEAICPI();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JAFPNGMOMPM = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mScroll_Filter");
	}

	public LJGMDBKLNAH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		JAFPNGMOMPM.FNDPOPNPFMI = ONPCLADDBKN;
		JAFPNGMOMPM.PLPAJEHLGFB = DLHAKOLNFPJ;
		int num = (int)LKPKEOCIFAI.GJKMLBNOOIN.Count;
		if (num > 0)
		{
			OLJGJMBGMIG = LKPKEOCIFAI.GJKMLBNOOIN.GetDataByIndex(0).GEFBMLGCNOA;
		}
		COHEKJIAPEH.GEFBMLGCNOA = OLJGJMBGMIG;
		JAFPNGMOMPM.FHFAPLPACHG(num);
	}

	public void IPPHGLHMOEI()
	{
	}

	private void DLHAKOLNFPJ(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is NJIMDEOHIPL nJIMDEOHIPL)
		{
			NLIPJPDNPAP dataByIndex = LKPKEOCIFAI.GJKMLBNOOIN.GetDataByIndex(JFDBEBMJNEE);
			nJIMDEOHIPL.PKBKGFGNFBL(dataByIndex);
			nJIMDEOHIPL.OCJHPGDFPFE(OLJGJMBGMIG == dataByIndex.GEFBMLGCNOA);
		}
	}

	public void MHEEICBDOEE()
	{
		JAFPNGMOMPM.FNDPOPNPFMI = null;
		JAFPNGMOMPM.PLPAJEHLGFB = null;
		if (EDPDLDCEHBG != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(EDPDLDCEHBG);
		}
		BOOPBKPHOMA.IMEHFOJFKKB.BAFFEEAICPI();
	}
}
