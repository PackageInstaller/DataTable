using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IAGKAFDMEAF : global::ILIPKMFINDP<GBANKONDPEH.IBELPIGGGJE>
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private GFButton BHMBNPHKLKN;

	private RectTransform ABDALNLHEPI;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	protected override void OHDNOGJGOEC(GBANKONDPEH.IBELPIGGGJE OLPJCDCCCHI)
	{
		switch (OLPJCDCCCHI)
		{
		case GBANKONDPEH.IBELPIGGGJE.TodayMessage:
			GCLAMIDCKEG.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Lobby/MessageBoard/Icon_LobbyMessageBoard_Message");
			break;
		case GBANKONDPEH.IBELPIGGGJE.FavoriteMessage:
			GCLAMIDCKEG.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Lobby/MessageBoard/Icon_LobbyMessageBoard_Favorites");
			break;
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public IAGKAFDMEAF(Transform IIHMKDNGOAA)
		: base(IIHMKDNGOAA as RectTransform)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
