using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KFLMLLBGLCF
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FJNDPJNIHMP;

	public KFLMLLBGLCF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FJNDPJNIHMP = EBPOFLJGDIC.GMBACJEEACH<Text>("mTxt_Des");
	}

	public void PKBKGFGNFBL(string NMDJADKCDGH)
	{
		uint eDMOPMCAJLP = uint.Parse(NMDJADKCDGH);
		FJNDPJNIHMP.text = LobbyHelper.OILHEGHJIFA((int)eDMOPMCAJLP);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
