using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class ADIIOJADGJB : BKBKLNCKDAK
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform GKDDENBLEGI;

	public void PKBKGFGNFBL(OJCKAPJJMJO DMLAAAJAFLL)
	{
		bool jLDANEKNAAH = Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ >= DMLAAAJAFLL.KDJGOMNJJDG;
		GKDDENBLEGI.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public ADIIOJADGJB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
	}

	public void GCOIBHGFMOC()
	{
	}
}
