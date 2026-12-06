using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EPDDIANHPNI : EJFAGBGLCJM
{
	private List<LNHECHIEIEM> ELJPABAJLCD = new List<LNHECHIEIEM>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild PPOCIDJDMMH;

	private RectTransform ABDALNLHEPI;

	private Text ALECGJNLLNK;

	public new void MHEEICBDOEE()
	{
	}

	public override void DBBPPHOCLEC()
	{
		AGHHMENBCAK(HJPAABGGOED == OCIEHHIFJED.Lobby);
		if (HJPAABGGOED != OCIEHHIFJED.Lobby)
		{
			return;
		}
		List<uint> gPLECCNCKMN = Singleton<FHBNACNALEO>.Instance.GPLECCNCKMN;
		int num = 0;
		for (int i = 0; i < FHBNACNALEO.HMLAALELLIB; i++)
		{
			uint num2 = ((gPLECCNCKMN.Count > i) ? gPLECCNCKMN.get_Item(i) : 0u);
			LNHECHIEIEM lNHECHIEIEM = ELJPABAJLCD.get_Item(i);
			lNHECHIEIEM.AGHHMENBCAK(num2 != 0);
			if (num2 != 0)
			{
				num++;
				EOICOPLMKAL hFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num2);
				lNHECHIEIEM.JCCCOIDAKJJ(IDJOLHPECMD: false);
				lNHECHIEIEM.OCJHPGDFPFE(AEGBDPPNNHC: false);
				lNHECHIEIEM.EMHCKCOAOMA(AEGBDPPNNHC: false);
				lNHECHIEIEM.KBAKEFCFKAF(IDJOLHPECMD: true);
				lNHECHIEIEM.PPKPAOCJDDE(ENJJOABNCPO: false);
				lNHECHIEIEM.NOCOECGLCHM(IDJOLHPECMD: true);
				lNHECHIEIEM.MJIJOLHFLIB(hFFBNOLPGEK, null);
				lNHECHIEIEM.CNDIAJBCCCM(JHCEDHODBOE: false);
				lNHECHIEIEM.OLMPNMAHAEE(ENJJOABNCPO: false);
			}
		}
		ALECGJNLLNK.text = $"<color=#F26C1C>{num}</color>/{FHBNACNALEO.HMLAALELLIB}";
		ABDALNLHEPI.KJKHOEOBEPE(num <= 0);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public EPDDIANHPNI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		for (int i = 0; i < FHBNACNALEO.HMLAALELLIB; i++)
		{
			ELJPABAJLCD.Add(new LNHECHIEIEM(PPOCIDJDMMH.GHHMGPGKEBD()));
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PPOCIDJDMMH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Content");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}
}
