using UnityEngine;
using XLua.LuaUiBind;

public class KNOCDKCDKFJ
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KGPBHNLDLOA;

	public KNOCDKCDKFJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KGPBHNLDLOA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Dot");
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void EABCIINFCBH(bool DPGOLINEFNJ)
	{
		KGPBHNLDLOA.SetBool("Sel", DPGOLINEFNJ);
	}
}
