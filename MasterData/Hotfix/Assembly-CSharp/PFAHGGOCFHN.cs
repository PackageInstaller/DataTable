using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PFAHGGOCFHN
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image FHCJFELFFEN;

	private Animator IIELBLPBLKC;

	public void MHEEICBDOEE()
	{
	}

	public PFAHGGOCFHN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FHCJFELFFEN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Background");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
