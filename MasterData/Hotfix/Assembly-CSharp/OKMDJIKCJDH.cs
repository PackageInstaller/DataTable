using CommonFrameWork;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OKMDJIKCJDH
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Component OCKLAIPKNAE;

	private RectTransform BGPOIHJJNDJ;

	private RectTransform CPHDNJLEMCM;

	private Animator DJKNDDKLNGM;

	private GFToggle CFLCJMBHBJE;

	public OKMDJIKCJDH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void NEKENOLFAJM(bool OLNJLCGMCGL)
	{
		if (CFLCJMBHBJE.isOn != OLNJLCGMCGL)
		{
			CFLCJMBHBJE.SetIsOnWithoutNotify(OLNJLCGMCGL);
			CFLCJMBHBJE.NNOOAIPJDMF(OLNJLCGMCGL);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OCKLAIPKNAE = EBPOFLJGDIC.GMBACJEEACH<Component>("btnLock");
		BGPOIHJJNDJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("transLock");
		CPHDNJLEMCM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("transUnlock");
		DJKNDDKLNGM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ComLockItemV2");
		CFLCJMBHBJE = EBPOFLJGDIC.GMBACJEEACH<GFToggle>("mToggle_ComLockItemV2");
	}

	public OKMDJIKCJDH()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void BIPHEMFGAFD(Transform NMMILDIJDLE, Transform BPNAMLNEDMJ)
	{
		GameObject gameObject = ((!(BPNAMLNEDMJ == null)) ? BPNAMLNEDMJ.gameObject : Singleton<JIHMNDGPNMF>.Instance.DJHPNDJKPND("UICommonFramework/ComLockItemV2.prefab", NMMILDIJDLE));
		CABFAEFNFJI(gameObject.transform);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void KFEHMMKEJLO(UnityAction<bool> JJKNCOLEFOO)
	{
		CFLCJMBHBJE.LIBEDOBEFKF();
		CFLCJMBHBJE.onValueChanged.AddListener(JJKNCOLEFOO);
	}
}
