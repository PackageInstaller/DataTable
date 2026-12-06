using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DKBGHNBCOHI
{
	private int GBFDGLCHEBG;

	private uint FFEKBIMOLKK;

	private Action<int, uint> CPMJBAAIPAD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton NHEKAKCOJPO;

	private Animator PPOJPPPAPCC;

	private RectTransform NDKDJMEBOGA;

	private Text ALECGJNLLNK;

	private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		CPMJBAAIPAD?.Invoke(GBFDGLCHEBG, FFEKBIMOLKK);
	}

	public void ANBLLJCOING(bool IDJOLHPECMD)
	{
		NDKDJMEBOGA.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public DKBGHNBCOHI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NHEKAKCOJPO).onClick = LFOBCGNGCPB;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AMMIGFJMANB(bool NMBFAHLNFFF)
	{
		NHEKAKCOJPO.interactable = NMBFAHLNFFF;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NHEKAKCOJPO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LobbyPartyPlotCareTabItem");
		PPOJPPPAPCC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_LobbyPartyPlotCareTabItem");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint DOOHNFDLEEN, Action<int, uint> PMAGDKFOOJG)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		FFEKBIMOLKK = DOOHNFDLEEN;
		CPMJBAAIPAD = PMAGDKFOOJG;
		PANJFFLBDGH dataById = LKPKEOCIFAI.JIPBKELBMME.GetDataById(DOOHNFDLEEN);
		ALECGJNLLNK.text = dataById.ILKDELKKEJM.ToString();
		Singleton<ELCLECKEIGP>.Instance.BNDGLBBIOND();
		_ = DateTimeOffset.FromUnixTimeSeconds(Singleton<ELCLECKEIGP>.Instance.FEBELJIIFMC).LocalDateTime;
		ANBLLJCOING(!Singleton<ELCLECKEIGP>.Instance.OCBPMJEENAK(DOOHNFDLEEN));
	}
}
