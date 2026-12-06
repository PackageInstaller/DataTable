using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FIPMPHECGCI
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DHGPIEKGOCH;

	private Text LEAOJEIKGGJ;

	public void JDMNNICMOMI(uint EBIKBKEKOHI, uint ABPJPIICEOF)
	{
		JLMMKGPIMCL dataById = LKPKEOCIFAI.GJGJLLCNMFI.GetDataById(EBIKBKEKOHI);
		if (dataById != null)
		{
			DHGPIEKGOCH.text = dataById.AOGICOKKCMM();
			LEAOJEIKGGJ.text = dataById.NMHDECNGJKF((int)ABPJPIICEOF);
		}
	}

	public FIPMPHECGCI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void IJKIFCJBLJM(bool ECHOLOHJICA)
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DHGPIEKGOCH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EventDescription");
		LEAOJEIKGGJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EventResult");
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
