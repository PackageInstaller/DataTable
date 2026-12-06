using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class BFHFPAOIPCP : AKKFPAFPIJA
{
	[CompilerGenerated]
	private sealed class NMDNDDNPNGE
	{
		public OKAMLMKPLPG item;

		public BFHFPAOIPCP _003C_003E4__this;

		public Action hideCallback;

		internal void DPCCIEFCOLM()
		{
			item.IIOABMACGMK.parent = _003C_003E4__this.LEKFJCIHDGD.transform;
			_003C_003E4__this.LEKFJCIHDGD.HPHCNHJIOMP(item.IIOABMACGMK);
			item.MHEEICBDOEE();
			hideCallback?.Invoke();
		}

		public NMDNDDNPNGE()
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
	}

	[CompilerGenerated]
	private sealed class MKFAJFCICDL
	{
		public GHOPJIEINBE item;

		public BFHFPAOIPCP _003C_003E4__this;

		public Action hideCallback;

		public MKFAJFCICDL()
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

		internal void BBKNCJCEGHA()
		{
			item.IIOABMACGMK.parent = _003C_003E4__this.PNPJGDKJBAJ.transform;
			_003C_003E4__this.PNPJGDKJBAJ.HPHCNHJIOMP(item.IIOABMACGMK);
			item.MHEEICBDOEE();
			hideCallback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class FFHFIEMCFJP
	{
		public LCBFFIOHIHL item;

		public BFHFPAOIPCP _003C_003E4__this;

		public Action hideCallback;

		internal void KPACGIADNAM()
		{
			item.IIOABMACGMK.parent = _003C_003E4__this.CNJHDMJIFBD.transform;
			_003C_003E4__this.CNJHDMJIFBD.HPHCNHJIOMP(item.IIOABMACGMK);
			item.MHEEICBDOEE();
			hideCallback?.Invoke();
		}

		public FFHFIEMCFJP()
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
	}

	public ScrollListChild LEKFJCIHDGD;

	public ScrollListChild CNJHDMJIFBD;

	public RectTransform NFJPHPICLCK;

	private Canvas NCJNIAKGDKG;

	private ScrollListChild PNPJGDKJBAJ;

	public void MPHLDFBIBMG(OKAMLMKPLPG OIAPNLFMIFI, Action CEKENFBBGCO = null)
	{
		NMDNDDNPNGE CS_0024_003C_003E8__locals12 = new NMDNDDNPNGE();
		CS_0024_003C_003E8__locals12.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.hideCallback = CEKENFBBGCO;
		bool lJFMEEHFADN = CS_0024_003C_003E8__locals12.item.IIOABMACGMK != null && CS_0024_003C_003E8__locals12.item.IIOABMACGMK.gameObject.activeInHierarchy;
		CS_0024_003C_003E8__locals12.item.ENGADFKMDHK(lJFMEEHFADN, () =>
		{
			CS_0024_003C_003E8__locals12.item.IIOABMACGMK.parent = CS_0024_003C_003E8__locals12._003C_003E4__this.LEKFJCIHDGD.transform;
			CS_0024_003C_003E8__locals12._003C_003E4__this.LEKFJCIHDGD.HPHCNHJIOMP(CS_0024_003C_003E8__locals12.item.IIOABMACGMK);
			CS_0024_003C_003E8__locals12.item.MHEEICBDOEE();
			CS_0024_003C_003E8__locals12.hideCallback?.Invoke();
		});
	}

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mTran_InteractiveItemRoot", out LEKFJCIHDGD);
		ScrollListChild scrollListChild = JFECKPKINIC.GMBACJEEACH<ScrollListChild>("mChild_HUDRoot");
		NFJPHPICLCK = scrollListChild.GetComponent<RectTransform>();
		NCJNIAKGDKG = NFJPHPICLCK.GetComponent<Canvas>();
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mChild_InterEventRoot", out PNPJGDKJBAJ);
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mChild_CanAttackDot", out CNJHDMJIFBD);
	}

	public Vector3 MNMEJDLPJMH(Vector3 NMKNAJPAIIM)
	{
		Camera cam = Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA;
		Vector2 screenPoint = Singleton<KOOODOBOGBA>.Instance.IDIFDAKBCOE.WorldToScreenPoint(NMKNAJPAIIM);
		if (RectTransformUtility.ScreenPointToWorldPointInRectangle(NFJPHPICLCK, screenPoint, cam, out var worldPoint))
		{
			return worldPoint;
		}
		return Vector3.zero;
	}

	public void MMIOLNKLOCD(GHOPJIEINBE OIAPNLFMIFI, Action CEKENFBBGCO)
	{
		MKFAJFCICDL CS_0024_003C_003E8__locals12 = new MKFAJFCICDL();
		CS_0024_003C_003E8__locals12.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.hideCallback = CEKENFBBGCO;
		bool lJFMEEHFADN = CS_0024_003C_003E8__locals12.item.IIOABMACGMK != null && CS_0024_003C_003E8__locals12.item.IIOABMACGMK.gameObject.activeInHierarchy;
		CS_0024_003C_003E8__locals12.item.ENGADFKMDHK(lJFMEEHFADN, () =>
		{
			CS_0024_003C_003E8__locals12.item.IIOABMACGMK.parent = CS_0024_003C_003E8__locals12._003C_003E4__this.PNPJGDKJBAJ.transform;
			CS_0024_003C_003E8__locals12._003C_003E4__this.PNPJGDKJBAJ.HPHCNHJIOMP(CS_0024_003C_003E8__locals12.item.IIOABMACGMK);
			CS_0024_003C_003E8__locals12.item.MHEEICBDOEE();
			CS_0024_003C_003E8__locals12.hideCallback?.Invoke();
		});
	}

	public void FDOHHKKBIIN(LCBFFIOHIHL OIAPNLFMIFI, Action CEKENFBBGCO = null)
	{
		FFHFIEMCFJP CS_0024_003C_003E8__locals12 = new FFHFIEMCFJP();
		CS_0024_003C_003E8__locals12.item = OIAPNLFMIFI;
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.hideCallback = CEKENFBBGCO;
		bool lJFMEEHFADN = CS_0024_003C_003E8__locals12.item.IIOABMACGMK != null && CS_0024_003C_003E8__locals12.item.IIOABMACGMK.gameObject.activeInHierarchy;
		CS_0024_003C_003E8__locals12.item.ENGADFKMDHK(lJFMEEHFADN, () =>
		{
			CS_0024_003C_003E8__locals12.item.IIOABMACGMK.parent = CS_0024_003C_003E8__locals12._003C_003E4__this.CNJHDMJIFBD.transform;
			CS_0024_003C_003E8__locals12._003C_003E4__this.CNJHDMJIFBD.HPHCNHJIOMP(CS_0024_003C_003E8__locals12.item.IIOABMACGMK);
			CS_0024_003C_003E8__locals12.item.MHEEICBDOEE();
			CS_0024_003C_003E8__locals12.hideCallback?.Invoke();
		});
	}

	public void DLLNDOAKBKJ()
	{
		PNPJGDKJBAJ.PNIJEOPHBEE();
	}

	public LCBFFIOHIHL NFKGNOHJLDP()
	{
		Transform transform = CNJHDMJIFBD.JBJILGPFMHJ();
		transform.transform.parent = NFJPHPICLCK;
		return new LCBFFIOHIHL(transform, MNMEJDLPJMH);
	}

	public OKAMLMKPLPG HKBCHDBBDND()
	{
		Transform transform = LEKFJCIHDGD.JBJILGPFMHJ();
		transform.transform.parent = NFJPHPICLCK;
		return new OKAMLMKPLPG(transform, MNMEJDLPJMH);
	}

	public void JCIEPCBNPIO()
	{
		LEKFJCIHDGD.PNIJEOPHBEE();
	}

	public unsafe BFHFPAOIPCP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		*(_003F*)(nint)/*Error near IL_0004: Stack underflow*/ = /*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public GHOPJIEINBE KOAPICNALBG()
	{
		Transform transform = PNPJGDKJBAJ.JBJILGPFMHJ();
		transform.transform.parent = NFJPHPICLCK;
		return new GHOPJIEINBE(transform, MNMEJDLPJMH);
	}

	public void BBICLBPECNK()
	{
		CNJHDMJIFBD.PNIJEOPHBEE();
	}
}
