using System;
using System.Runtime.CompilerServices;
using Darkov.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal sealed class BONDIMEEALO
{
	[CompilerGenerated]
	private sealed class DLKCIJBHBJP
	{
		public Action<uint> click;

		public DarkovMapRegionConfig region;

		internal void IONALCKIEOG()
		{
			click?.Invoke(region.regionId);
		}

		public DLKCIJBHBJP()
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

	private static readonly int FBPKKOMEGMF = Animator.StringToHash("Bool");

	private readonly Transform JKGCGJEILDL;

	private readonly GFButton GKALHOKINIG;

	private readonly Text GIKNHBAKJEF;

	private readonly Transform KFMEAFOECCK;

	private readonly Transform KCMNGOIOAKL;

	private readonly Transform ADJLDNENEON;

	private readonly Transform AGDFMIPGEHJ;

	private readonly Animator IOLNINABNNA;

	private UnityAction KCFKKOAOCIL;

	public BONDIMEEALO(Transform IIHMKDNGOAA)
	{
		JKGCGJEILDL = IIHMKDNGOAA;
		LuaBindingNew obj = ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.GetComponent<LuaBindingNew>() : null);
		obj?.DEEGNNPPAOH<GFButton>("mBtn_TabItem", out GKALHOKINIG);
		obj?.DEEGNNPPAOH<Text>("mText_Num", out GIKNHBAKJEF);
		obj?.DEEGNNPPAOH<Transform>("mTrans_ImgIcon", out KFMEAFOECCK);
		obj?.DEEGNNPPAOH<Transform>("mTrans_ImgLock", out KCMNGOIOAKL);
		obj?.DEEGNNPPAOH<Transform>("mTrans_Chr", out ADJLDNENEON);
		obj?.DEEGNNPPAOH<Transform>("mTrans_RedPoint", out AGDFMIPGEHJ);
		IOLNINABNNA = ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.GetComponent<Animator>() : null);
	}

	public void GCOIBHGFMOC()
	{
		if (GKALHOKINIG != null && KCFKKOAOCIL != null)
		{
			GKALHOKINIG.onClick.RemoveListener(KCFKKOAOCIL);
		}
		KCFKKOAOCIL = null;
	}

	public void PKBKGFGNFBL(DarkovMapRegionConfig OFFJPDGKNDL, int MKBEJPGNALH, bool AEGBDPPNNHC, bool OOCIJJKLLCI, bool LALMKINLJED, Action<uint> IGPMOLLBNLE, bool IEDFNEGOLPB = false)
	{
		DLKCIJBHBJP CS_0024_003C_003E8__locals6 = new DLKCIJBHBJP();
		CS_0024_003C_003E8__locals6.click = IGPMOLLBNLE;
		CS_0024_003C_003E8__locals6.region = OFFJPDGKNDL;
		if (!(JKGCGJEILDL == null) && CS_0024_003C_003E8__locals6.region != null)
		{
			JKGCGJEILDL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			JKGCGJEILDL.name = $"MapRegion_{CS_0024_003C_003E8__locals6.region.regionId}";
			if (GIKNHBAKJEF != null)
			{
				GIKNHBAKJEF.text = MKBEJPGNALH.ToString();
			}
			KFMEAFOECCK?.gameObject.JMHGAPHAOEO(OOCIJJKLLCI);
			KCMNGOIOAKL?.gameObject.JMHGAPHAOEO(!OOCIJJKLLCI);
			ADJLDNENEON?.gameObject.JMHGAPHAOEO(LALMKINLJED);
			IEDFNEGOLPB &= OOCIJJKLLCI;
			AGDFMIPGEHJ?.gameObject.JMHGAPHAOEO(IEDFNEGOLPB);
			if (IOLNINABNNA != null)
			{
				IOLNINABNNA.SetBool(FBPKKOMEGMF, !OOCIJJKLLCI);
			}
			GCOIBHGFMOC();
			KCFKKOAOCIL = () =>
			{
				CS_0024_003C_003E8__locals6.click?.Invoke(CS_0024_003C_003E8__locals6.region.regionId);
			};
			if (GKALHOKINIG != null)
			{
				GKALHOKINIG.interactable = !AEGBDPPNNHC;
				GKALHOKINIG.onClick.AddListener(KCFKKOAOCIL);
			}
		}
	}
}
