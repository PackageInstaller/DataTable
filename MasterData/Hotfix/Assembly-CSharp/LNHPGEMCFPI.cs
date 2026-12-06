using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LNHPGEMCFPI
{
	[CompilerGenerated]
	private sealed class CELOCFFNACC
	{
		public Action<LNHPGEMCFPI> onClick;

		public LNHPGEMCFPI _003C_003E4__this;

		public CELOCFFNACC()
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

		internal void IONALCKIEOG()
		{
			onClick?.Invoke(_003C_003E4__this);
		}
	}

	private MJHJCPICCOD GEOKMPFJKPN;

	private JJMJDLIJMJC GMNMEFDCFNN;

	private OIJFLKHENML JGPHHHLKGFI;

	private bool JINCILIIKKG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton PJGNKJBOPAE;

	private ScrollListChild GGAPFOCGNLL;

	private Animator OBPBFLLAMGM;

	private RectTransform PPHGOJFLPGE;

	private RectTransform NIJKCOOEHPG;

	private RectTransform DLKGNKNFGEA;

	public JJMJDLIJMJC NKBNMBNBABJ => GMNMEFDCFNN;

	public OIJFLKHENML HLBEMDFFEFE => JGPHHHLKGFI;

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		OBPBFLLAMGM.SetBool("Bool", AEGBDPPNNHC);
	}

	public void PKBKGFGNFBL(JJMJDLIJMJC LEICGGNJPEP, Action<LNHPGEMCFPI> FAPMMFAGJFE, bool PCLAANFNHBN = true)
	{
		CELOCFFNACC CS_0024_003C_003E8__locals4 = new CELOCFFNACC();
		CS_0024_003C_003E8__locals4.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		GMNMEFDCFNN = LEICGGNJPEP;
		PJGNKJBOPAE.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals4.onClick?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		});
		JGPHHHLKGFI = HOMJKCMHFCE.OMFPOKKFHHO(LEICGGNJPEP.CICBJAGANKJ);
		uint num = Singleton<MAIACLPCDLN>.Instance.EDNKFJONEOC(LEICGGNJPEP, Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE);
		DLKGNKNFGEA.KJKHOEOBEPE(num == 0);
		DCLHIBHKHKB.text = JGPHHHLKGFI.LOFOELMBDBM.EFBNCCHMFCE;
		if (GEOKMPFJKPN == null)
		{
			Transform iIHMKDNGOAA = ((GGAPFOCGNLL.transform.childCount <= 0) ? GGAPFOCGNLL.GHHMGPGKEBD() : GGAPFOCGNLL.transform.GetChild(0));
			GEOKMPFJKPN = new MJHJCPICCOD(iIHMKDNGOAA);
			JINCILIIKKG = PCLAANFNHBN;
			if (PCLAANFNHBN)
			{
				FGGEABAEABB();
			}
			else
			{
				GEOKMPFJKPN.AGBIEHDPONB(JGPHHHLKGFI, 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			}
		}
	}

	public void FGGEABAEABB()
	{
		if (JINCILIIKKG)
		{
			int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(GMNMEFDCFNN.CICBJAGANKJ, 0L);
			GEOKMPFJKPN.AGBIEHDPONB(JGPHHHLKGFI, num, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			uint num2 = GMNMEFDCFNN.NMHKBPMAPFN;
			bool flag = num >= num2;
			GEOKMPFJKPN.LKOFIPCLDFP(flag ? num.ToString() : ("<color=#FF5E41>" + num + "</color>"));
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PJGNKJBOPAE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ControlRoomRecoveryItem");
		GGAPFOCGNLL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ImgItem");
		OBPBFLLAMGM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ControlRoomRecoveryItem");
		PPHGOJFLPGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recovery");
		NIJKCOOEHPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Equiped");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
	}

	public LNHPGEMCFPI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void OIFAHOPGGLG(bool HAGLNLAFGNA)
	{
		PPHGOJFLPGE.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	public void JIFINFKLOCE(bool AEGBDPPNNHC)
	{
		NIJKCOOEHPG.KJKHOEOBEPE(AEGBDPPNNHC);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}
}
