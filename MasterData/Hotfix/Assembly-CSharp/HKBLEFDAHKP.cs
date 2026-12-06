using UnityEngine;
using XLua.LuaUiBind;

public class HKBLEFDAHKP
{
	public enum BBFMFMHNLNI
	{
		Early = 1,
		Good,
		Late,
		Miss,
		Perfect
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator BDOHHLOOFPP;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
	}

	public void ALKPHMHCNPG(BBFMFMHNLNI OMDPMFDBGBO)
	{
		BDOHHLOOFPP.SetInteger("New Int", (int)OMDPMFDBGBO);
	}

	public HKBLEFDAHKP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}
}
