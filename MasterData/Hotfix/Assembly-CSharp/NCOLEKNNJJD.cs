using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NCOLEKNNJJD
{
	[CompilerGenerated]
	private sealed class LGFDJEOPFDI
	{
		public Action callback;

		public LGFDJEOPFDI()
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

		internal void OJNOIAKLBJE()
		{
			callback();
		}
	}

	private UnityAction IDJEEPIACBN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton LAAFCLLMNII;

	private Image GCLAMIDCKEG;

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		if (GCLAMIDCKEG != null)
		{
			GCLAMIDCKEG.color = (AEGBDPPNNHC ? Color.white : new Color(1f, 1f, 1f, 0.65f));
		}
		if (LAAFCLLMNII != null)
		{
			LAAFCLLMNII.interactable = !AEGBDPPNNHC;
		}
	}

	public void PKBKGFGNFBL(Sprite HJANMMINPGN)
	{
		if (GCLAMIDCKEG != null)
		{
			GCLAMIDCKEG.sprite = HJANMMINPGN;
			GCLAMIDCKEG.gameObject.JMHGAPHAOEO(HJANMMINPGN != null);
		}
	}

	public NCOLEKNNJJD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
		if (LAAFCLLMNII != null && IDJEEPIACBN != null)
		{
			LAAFCLLMNII.onClick.RemoveListener(IDJEEPIACBN);
		}
		IDJEEPIACBN = null;
	}

	public void BIAOPJMJOEO(Action JJKNCOLEFOO)
	{
		LGFDJEOPFDI CS_0024_003C_003E8__locals3 = new LGFDJEOPFDI();
		CS_0024_003C_003E8__locals3.callback = JJKNCOLEFOO;
		if (LAAFCLLMNII == null)
		{
			return;
		}
		MHEEICBDOEE();
		if (CS_0024_003C_003E8__locals3.callback != null)
		{
			IDJEEPIACBN = () =>
			{
				CS_0024_003C_003E8__locals3.callback();
			};
			LAAFCLLMNII.onClick.AddListener(IDJEEPIACBN);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LAAFCLLMNII = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ESMapPinItem");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}
}
