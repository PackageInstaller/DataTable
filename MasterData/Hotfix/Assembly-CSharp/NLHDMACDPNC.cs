using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NLHDMACDPNC
{
	private static int EDMLKCMJGCP = Animator.StringToHash("Bool");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JDHONFBEKIM;

	private Animator KNLOEPNJDIK;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public NLHDMACDPNC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(string MFEDIPDEJIO, bool MKGPFBGKACG)
	{
		JDHONFBEKIM.text = MFEDIPDEJIO;
		if (MKGPFBGKACG)
		{
			KNLOEPNJDIK.SetBool(EDMLKCMJGCP, value: true);
		}
		else
		{
			KNLOEPNJDIK.SetBool(EDMLKCMJGCP, value: false);
		}
	}
}
