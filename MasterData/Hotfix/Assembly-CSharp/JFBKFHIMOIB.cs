using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal sealed class JFBKFHIMOIB
{
	[CompilerGenerated]
	private sealed class EGCELCMMKLP
	{
		public Action trackCallback;

		public Action cancelCallback;

		public EGCELCMMKLP()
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

		internal void NGNBEHDKNJK()
		{
			cancelCallback();
		}

		internal void DPHFCGNLEBN()
		{
			trackCallback();
		}
	}

	private readonly Transform JKGCGJEILDL;

	private readonly Animator IOLNINABNNA;

	private readonly Text CANLNAKPCAN;

	private readonly Text AOCIKOFFOAM;

	private readonly Image OJGHHCGOMCF;

	private readonly Image MLKDCDILCNJ;

	private readonly Transform PDKGKHMPBFB;

	private readonly bool BGNHFOKNPKC;

	private readonly RectTransform IEPHMDCCDHN;

	private readonly Button NPPCEPHJLCE;

	private readonly Button CMCHOGHPOKH;

	private UnityAction ABNLLDJFKNA;

	private UnityAction BLGJKEAGHJK;

	private bool EHNJFIAEONN;

	private bool OEKMNDNLJMC;

	private static T EODKMODNGAJ<T>(Transform IIHMKDNGOAA, string BKMKLPILHGN) where T : Component
	{
		Transform transform = FJLJHJKBIBM(IIHMKDNGOAA, BKMKLPILHGN);
		if (!(transform != null))
		{
			return null;
		}
		return transform.GetComponent<T>();
	}

	public void FJCKNDEFDKB(bool IDJOLHPECMD)
	{
		JKGCGJEILDL?.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private static Transform FJLJHJKBIBM(Transform IIHMKDNGOAA, string BKMKLPILHGN)
	{
		if (IIHMKDNGOAA == null)
		{
			return null;
		}
		if (IIHMKDNGOAA.name == BKMKLPILHGN)
		{
			return IIHMKDNGOAA;
		}
		for (int i = 0; i < IIHMKDNGOAA.childCount; i++)
		{
			Transform transform = FJLJHJKBIBM(IIHMKDNGOAA.GetChild(i), BKMKLPILHGN);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	private void KLHGLMGMDGP()
	{
		if (ABNLLDJFKNA != null)
		{
			NPPCEPHJLCE?.onClick.RemoveListener(ABNLLDJFKNA);
		}
		if (BLGJKEAGHJK != null)
		{
			CMCHOGHPOKH?.onClick.RemoveListener(BLGJKEAGHJK);
		}
		ABNLLDJFKNA = null;
		BLGJKEAGHJK = null;
	}

	public void MHEEICBDOEE()
	{
		KLHGLMGMDGP();
		OEKMNDNLJMC = false;
		CFFPNCMJJOG(string.Empty);
		PDKGKHMPBFB?.gameObject.JMHGAPHAOEO(BGNHFOKNPKC);
	}

	public JFBKFHIMOIB(Transform IIHMKDNGOAA)
	{
		JKGCGJEILDL = IIHMKDNGOAA;
		IOLNINABNNA = ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.GetComponent<Animator>() : null);
		LuaBindingNew luaBindingNew = ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.GetComponent<LuaBindingNew>() : null);
		CANLNAKPCAN = EODKMODNGAJ<Text>(IIHMKDNGOAA, "Text_Name");
		AOCIKOFFOAM = luaBindingNew?.GMBACJEEACH<Text>("mText_Des") ?? EODKMODNGAJ<Text>(IIHMKDNGOAA, "Text_Des");
		OJGHHCGOMCF = EODKMODNGAJ<Image>(IIHMKDNGOAA, "Img_Icon");
		MLKDCDILCNJ = EODKMODNGAJ<Image>(IIHMKDNGOAA, "Img_Bg");
		PDKGKHMPBFB = FJLJHJKBIBM(IIHMKDNGOAA, "GrpDetail");
		BGNHFOKNPKC = PDKGKHMPBFB != null && PDKGKHMPBFB.gameObject.activeSelf;
		IEPHMDCCDHN = FJLJHJKBIBM(IIHMKDNGOAA, "GrpTrackDetail") as RectTransform;
		NPPCEPHJLCE = PEJNMIDKAOO.JLMICOGNMBA(FJLJHJKBIBM(IIHMKDNGOAA, "Btn_Track"));
		CMCHOGHPOKH = PEJNMIDKAOO.JLMICOGNMBA(FJLJHJKBIBM(IIHMKDNGOAA, "Btn_TrackCancel"));
	}

	private void CFFPNCMJJOG(string JNKJGPLPKNN)
	{
		EHNJFIAEONN = AOCIKOFFOAM != null && !string.IsNullOrWhiteSpace(JNKJGPLPKNN);
		if (AOCIKOFFOAM != null)
		{
			AOCIKOFFOAM.text = (EHNJFIAEONN ? JNKJGPLPKNN : string.Empty);
			AOCIKOFFOAM.gameObject.JMHGAPHAOEO(EHNJFIAEONN);
		}
		IEPHMDCCDHN?.gameObject.JMHGAPHAOEO(EHNJFIAEONN || OEKMNDNLJMC);
	}

	public void PKBKGFGNFBL(EKBHOIHCBHH DMLAAAJAFLL, Sprite HJANMMINPGN)
	{
		if (CANLNAKPCAN != null)
		{
			CANLNAKPCAN.text = DMLAAAJAFLL.HEAKDELLBPK ?? string.Empty;
		}
		if (OJGHHCGOMCF != null)
		{
			OJGHHCGOMCF.sprite = HJANMMINPGN;
			OJGHHCGOMCF.gameObject.JMHGAPHAOEO(HJANMMINPGN != null);
		}
		if (MLKDCDILCNJ != null)
		{
			MLKDCDILCNJ.color = DAJPEDJKCPJ.JLMICOGNMBA(DMLAAAJAFLL.MIAAHFLBBPC);
		}
		Transform pDKGKHMPBFB = PDKGKHMPBFB;
		if ((object)pDKGKHMPBFB != null)
		{
			pDKGKHMPBFB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		CFFPNCMJJOG(DMLAAAJAFLL.CBKAMNBKFLA);
		Transform jKGCGJEILDL = JKGCGJEILDL;
		if ((object)jKGCGJEILDL != null)
		{
			jKGCGJEILDL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
	}

	public void HGGPOBMLFJP(bool BNDDNOOCKKD, bool NMAELDPFMAB, Action EIIPNJDLGKJ, Action OEJGMACPIOE)
	{
		EGCELCMMKLP CS_0024_003C_003E8__locals6 = new EGCELCMMKLP();
		CS_0024_003C_003E8__locals6.trackCallback = EIIPNJDLGKJ;
		CS_0024_003C_003E8__locals6.cancelCallback = OEJGMACPIOE;
		OEKMNDNLJMC = BNDDNOOCKKD;
		IEPHMDCCDHN?.gameObject.JMHGAPHAOEO(EHNJFIAEONN || OEKMNDNLJMC);
		PEJNMIDKAOO.FCHGPGONDMM(NPPCEPHJLCE, BNDDNOOCKKD && !NMAELDPFMAB);
		PEJNMIDKAOO.FCHGPGONDMM(CMCHOGHPOKH, BNDDNOOCKKD & NMAELDPFMAB);
		KLHGLMGMDGP();
		if (BNDDNOOCKKD && CS_0024_003C_003E8__locals6.trackCallback != null)
		{
			ABNLLDJFKNA = () =>
			{
				CS_0024_003C_003E8__locals6.trackCallback();
			};
			NPPCEPHJLCE?.onClick.AddListener(ABNLLDJFKNA);
		}
		if (BNDDNOOCKKD && CS_0024_003C_003E8__locals6.cancelCallback != null)
		{
			BLGJKEAGHJK = () =>
			{
				CS_0024_003C_003E8__locals6.cancelCallback();
			};
			CMCHOGHPOKH?.onClick.AddListener(BLGJKEAGHJK);
		}
	}
}
