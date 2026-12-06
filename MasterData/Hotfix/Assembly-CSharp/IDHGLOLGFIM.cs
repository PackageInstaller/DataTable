using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal sealed class IDHGLOLGFIM
{
	[CompilerGenerated]
	private sealed class NNBOEIGNGNF
	{
		public Action trackCallback;

		public Action cancelCallback;

		internal void NGNBEHDKNJK()
		{
			cancelCallback();
		}

		public NNBOEIGNGNF()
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

		internal void DPHFCGNLEBN()
		{
			trackCallback();
		}
	}

	private static readonly int LEEHFINGAJK = Animator.StringToHash("FadeIn");

	private static readonly int HKDHPAFFEMK = Animator.StringToHash("FadeOut");

	private readonly Transform JKGCGJEILDL;

	private readonly Animator IOLNINABNNA;

	private readonly Text CANLNAKPCAN;

	private readonly Text AOCIKOFFOAM;

	private readonly Image OJGHHCGOMCF;

	private readonly Image MLKDCDILCNJ;

	private readonly ScrollListChild CIEMCFEIGGJ;

	private readonly RectTransform IEPHMDCCDHN;

	private readonly Button NPPCEPHJLCE;

	private readonly Button CMCHOGHPOKH;

	private UnityAction ABNLLDJFKNA;

	private UnityAction BLGJKEAGHJK;

	public void HGGPOBMLFJP(bool BNDDNOOCKKD, bool NMAELDPFMAB, Action EIIPNJDLGKJ, Action OEJGMACPIOE)
	{
		NNBOEIGNGNF CS_0024_003C_003E8__locals6 = new NNBOEIGNGNF();
		CS_0024_003C_003E8__locals6.trackCallback = EIIPNJDLGKJ;
		CS_0024_003C_003E8__locals6.cancelCallback = OEJGMACPIOE;
		IEPHMDCCDHN?.gameObject.JMHGAPHAOEO(BNDDNOOCKKD);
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

	public void HIFJHEGMBHF(string CDDHFHBBCMD, string JNKJGPLPKNN, Sprite HJANMMINPGN)
	{
		if (CANLNAKPCAN != null)
		{
			CANLNAKPCAN.text = CDDHFHBBCMD ?? string.Empty;
		}
		if (OJGHHCGOMCF != null)
		{
			OJGHHCGOMCF.sprite = HJANMMINPGN;
			OJGHHCGOMCF.gameObject.JMHGAPHAOEO(HJANMMINPGN != null);
		}
		CIEMCFEIGGJ?.PNIJEOPHBEE();
		CFFPNCMJJOG(JNKJGPLPKNN);
		if (IOLNINABNNA != null)
		{
			IOLNINABNNA.ResetTrigger(HKDHPAFFEMK);
			IOLNINABNNA.SetTrigger(LEEHFINGAJK);
		}
	}

	internal bool CFFPNCMJJOG(string JNKJGPLPKNN)
	{
		if (AOCIKOFFOAM == null)
		{
			return false;
		}
		bool flag = !string.IsNullOrWhiteSpace(JNKJGPLPKNN);
		string text = (flag ? JNKJGPLPKNN : string.Empty);
		if (AOCIKOFFOAM.text == text && AOCIKOFFOAM.gameObject.activeSelf == flag)
		{
			return false;
		}
		AOCIKOFFOAM.text = text;
		AOCIKOFFOAM.gameObject.JMHGAPHAOEO(flag);
		return true;
	}

	public IDHGLOLGFIM(Transform IIHMKDNGOAA)
	{
		JKGCGJEILDL = IIHMKDNGOAA;
		LuaBindingNew luaBindingNew = ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.GetComponent<LuaBindingNew>() : null);
		IOLNINABNNA = ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.GetComponent<Animator>() : null);
		CANLNAKPCAN = luaBindingNew?.GMBACJEEACH<Text>("mText_Name");
		AOCIKOFFOAM = luaBindingNew?.GMBACJEEACH<Text>("mText_Des");
		OJGHHCGOMCF = luaBindingNew?.GMBACJEEACH<Image>("mImg_Icon");
		MLKDCDILCNJ = EODKMODNGAJ<Image>(IIHMKDNGOAA, "Img_Bg");
		CIEMCFEIGGJ = luaBindingNew?.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		IEPHMDCCDHN = luaBindingNew?.GMBACJEEACH<RectTransform>("mTrans_GrpTrackDetail");
		NPPCEPHJLCE = luaBindingNew?.GMBACJEEACH<Button>("mBtn_Track");
		CMCHOGHPOKH = luaBindingNew?.GMBACJEEACH<Button>("mBtn_TrackCancel");
		if (CIEMCFEIGGJ?.childItem != null && CIEMCFEIGGJ.childItem.parent == CIEMCFEIGGJ.transform)
		{
			CIEMCFEIGGJ.childItem.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	public void MHEEICBDOEE()
	{
		KLHGLMGMDGP();
		CIEMCFEIGGJ?.PNIJEOPHBEE();
		CFFPNCMJJOG(string.Empty);
		if (IOLNINABNNA != null)
		{
			IOLNINABNNA.ResetTrigger(LEEHFINGAJK);
			IOLNINABNNA.ResetTrigger(HKDHPAFFEMK);
		}
	}

	private static void KFPGBENBMNM(Transform IIHMKDNGOAA, BAFGDOHJGHK IEELGIJIDAL)
	{
		Text text = EODKMODNGAJ<Text>(IIHMKDNGOAA, "Text_Target");
		if (text != null)
		{
			string arg = (string.IsNullOrEmpty(IEELGIJIDAL.MOLMKCBPIAH) ? $"任务目标-{IEELGIJIDAL.AEBGIGLHENM}" : IEELGIJIDAL.MOLMKCBPIAH);
			text.text = $"{arg}({IEELGIJIDAL.NAEJIDJEDKH.IGGCGCNCHBD}/{IEELGIJIDAL.NAEJIDJEDKH.HDHPJINHOMO})";
		}
		Transform transform = FJLJHJKBIBM(IIHMKDNGOAA, "Trans_ImgFinish");
		Transform transform2 = FJLJHJKBIBM(IIHMKDNGOAA, "ImgNone");
		transform?.gameObject.JMHGAPHAOEO(IEELGIJIDAL.CHBHOPHEGHL);
		transform2?.gameObject.JMHGAPHAOEO(!IEELGIJIDAL.CHBHOPHEGHL);
	}

	private static T EODKMODNGAJ<T>(Transform IIHMKDNGOAA, string BKMKLPILHGN) where T : Component
	{
		Transform transform = FJLJHJKBIBM(IIHMKDNGOAA, BKMKLPILHGN);
		if (!(transform != null))
		{
			return null;
		}
		return transform.GetComponent<T>();
	}

	public void PKBKGFGNFBL(GHCJGELIJML BBBCBJOMFIE, uint HGPFOIDPJJD, Sprite HJANMMINPGN)
	{
		CFFPNCMJJOG(string.Empty);
		if (CANLNAKPCAN != null)
		{
			CANLNAKPCAN.text = BBBCBJOMFIE?.MOLMKCBPIAH ?? string.Empty;
		}
		if (OJGHHCGOMCF != null)
		{
			OJGHHCGOMCF.sprite = HJANMMINPGN;
			OJGHHCGOMCF.gameObject.JMHGAPHAOEO(HJANMMINPGN != null);
		}
		CIEMCFEIGGJ?.PNIJEOPHBEE();
		if (BBBCBJOMFIE != null && CIEMCFEIGGJ != null)
		{
			IReadOnlyList<BAFGDOHJGHK> readOnlyList = BBBCBJOMFIE.EHOMLJOEPPB();
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				BAFGDOHJGHK bAFGDOHJGHK = readOnlyList.get_Item(i);
				if (bAFGDOHJGHK != null && !bAFGDOHJGHK.CHBHOPHEGHL)
				{
					Transform transform = CIEMCFEIGGJ.JBJILGPFMHJ();
					if (!(transform == null))
					{
						KFPGBENBMNM(transform, bAFGDOHJGHK);
						transform.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
					}
				}
			}
		}
		if (IOLNINABNNA != null)
		{
			IOLNINABNNA.ResetTrigger(HKDHPAFFEMK);
			IOLNINABNNA.SetTrigger(LEEHFINGAJK);
		}
	}

	public void IFMCJJDGPIM(Color DEMILDDLMBN, Sprite HJANMMINPGN)
	{
		if (MLKDCDILCNJ != null)
		{
			MLKDCDILCNJ.color = DAJPEDJKCPJ.JLMICOGNMBA(DEMILDDLMBN);
		}
		if (OJGHHCGOMCF != null)
		{
			OJGHHCGOMCF.sprite = HJANMMINPGN;
			OJGHHCGOMCF.gameObject.JMHGAPHAOEO(HJANMMINPGN != null);
		}
	}

	public void FJCKNDEFDKB(bool IDJOLHPECMD)
	{
		JKGCGJEILDL?.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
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
}
