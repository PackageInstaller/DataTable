using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JNMJDFHDNAE
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator IIELBLPBLKC;

	private Image LDILIHMMIDB;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		LDILIHMMIDB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Fill");
	}

	public void CMPGFFFDOFG(string LOFOELMBDBM, int IMBDBDFDNLH)
	{
		AGAKLCLLJEN.AJCJJBBPHFH(IIELBLPBLKC, LOFOELMBDBM, IMBDBDFDNLH);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public JNMJDFHDNAE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IIELBLPBLKC.keepAnimatorControllerStateOnDisable = true;
	}
}
