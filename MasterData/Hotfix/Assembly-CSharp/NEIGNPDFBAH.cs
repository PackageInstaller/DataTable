using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using XLua.LuaUiBind;

public class NEIGNPDFBAH
{
	private IIGJPGFAKNI ENJPDDJNBDO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private SuperGridScrollerController IGBLNABFKPG;

	private RectTransform IDNDNCHMOGJ;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IGBLNABFKPG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_List");
		IDNDNCHMOGJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GuildWarSurveyPlayerRankItem");
	}

	public void IPPHGLHMOEI()
	{
		IGBLNABFKPG.NDHGHLJMJKB = Singleton<BGOLELMCJCK>.Instance.JNGECFFPOBL.Count;
		IGBLNABFKPG.OOBMAFNFHCM();
		if (ENJPDDJNBDO == null)
		{
			ENJPDDJNBDO = new IIGJPGFAKNI(IDNDNCHMOGJ);
		}
		int num = 0;
		for (int i = 0; i < Singleton<BGOLELMCJCK>.Instance.JNGECFFPOBL.Count; i++)
		{
			FAKAOGGEFPN fAKAOGGEFPN = AccountNetCmdHandler.MBOFIKPHPBM(Singleton<BGOLELMCJCK>.Instance.JNGECFFPOBL.get_Item(i).JBGLLFEKJMH);
			if (fAKAOGGEFPN != null && fAKAOGGEFPN.EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
			{
				num = i;
			}
		}
		ENJPDDJNBDO.PKBKGFGNFBL(Singleton<BGOLELMCJCK>.Instance.JNGECFFPOBL.get_Item(num), num);
	}

	private void GKLOCCJHCMN(LoopGridViewItem IIAFALNHEHI)
	{
		IIGJPGFAKNI iMBDBDFDNLH = new IIGJPGFAKNI(IIAFALNHEHI.transform);
		IIAFALNHEHI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public void MHEEICBDOEE()
	{
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem IIAFALNHEHI)
	{
		IIGJPGFAKNI obj = IIAFALNHEHI.DMLAAAJAFLL as IIGJPGFAKNI;
		KFJCEKBMONE dMLAAAJAFLL = Singleton<BGOLELMCJCK>.Instance.JNGECFFPOBL.get_Item(JFDBEBMJNEE);
		obj.PKBKGFGNFBL(dMLAAAJAFLL, JFDBEBMJNEE);
	}

	public NEIGNPDFBAH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IGBLNABFKPG.FNDPOPNPFMI = GKLOCCJHCMN;
		IGBLNABFKPG.PLPAJEHLGFB = LONFKADMIAH;
	}
}
