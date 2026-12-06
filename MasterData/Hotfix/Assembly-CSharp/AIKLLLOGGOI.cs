using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal sealed class AIKLLLOGGOI
{
	public readonly RectTransform MEEDMDMIPFM;

	public readonly Animator NAPEHNFBMFI;

	public readonly RectTransform NGKDJOAJPGD;

	public readonly RectTransform IBMBJBBKDIA;

	public readonly RectTransform FPNONOHPDHI;

	public readonly RectTransform HICJNMGJJIB;

	public readonly Image HKNPMDEDDLE;

	public readonly Transform ABHGJBEMOIL;

	public readonly Text ICGKECHBJBJ;

	public readonly Transform CHCOPDEBMHM;

	public readonly Transform HNEAFHONMHK;

	public readonly ScrollListChild EPCGDNPIDEG;

	public readonly ScrollListChild MHBABPIHAGI;

	public readonly ScrollRect OLPJEJCIIBM;

	public readonly Transform KCACOICILOO;

	public readonly Text COAJIAIFHLN;

	public readonly Button PNBKEKBEALL;

	public readonly GFButton LPBELJFFCCI;

	public readonly GFButton BKADHEHNIML;

	public readonly Slider CJNELGOOCBB;

	public readonly ScrollListChild CKNPHAENDJK;

	public readonly ScrollListChild MALFPEANACG;

	public readonly ScrollListChild IPMOELHACFA;

	internal static void KPIOLAAEAEJ(UnityEngine.Object IMBDBDFDNLH)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < (int)(ushort)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	internal static void BNMIMODLHDJ(Transform IIHMKDNGOAA, params string[] DPNDBEBCAGB)
	{
		foreach (string n in DPNDBEBCAGB)
		{
			IIHMKDNGOAA.Find(n)?.gameObject.SetActive(value: false);
		}
	}

	public void FADPDDGAHPD()
	{
		foreach (Transform item in CKNPHAENDJK.transform)
		{
			if (item.gameObject.activeSelf)
			{
				Image image = JHALEJIMINO<Image>(item, "Btn_Icon/ImgSel");
				JHALEJIMINO<Image>(item, "Btn_Icon/ImgHL").enabled = !image.gameObject.activeSelf;
			}
		}
	}

	internal static T JHALEJIMINO<T>(Transform IIHMKDNGOAA, string LJOKKHADJFE) where T : Component
	{
		Transform transform = (string.IsNullOrEmpty(LJOKKHADJFE) ? IIHMKDNGOAA : IIHMKDNGOAA.Find(LJOKKHADJFE));
		T val = ((transform != null) ? transform.GetComponent<T>() : null);
		if (val == null)
		{
			throw new InvalidOperationException("局外地图资产绑定缺失：" + IIHMKDNGOAA.name + "/" + LJOKKHADJFE + " (" + typeof(T).Name + ")");
		}
		return val;
	}

	public AIKLLLOGGOI(Transform IIHMKDNGOAA)
	{
		MEEDMDMIPFM = (RectTransform)IIHMKDNGOAA;
		NAPEHNFBMFI = IIHMKDNGOAA.Find("Root")?.GetComponent<Animator>();
		LuaBindingNew luaBindingNew = JHALEJIMINO<LuaBindingNew>(IIHMKDNGOAA, "");
		NGKDJOAJPGD = JHALEJIMINO<RectTransform>(IIHMKDNGOAA, "Root/GrpBg/GrpMapInfo/Content");
		IBMBJBBKDIA = (RectTransform)NGKDJOAJPGD.parent;
		FPNONOHPDHI = JHALEJIMINO<RectTransform>(IIHMKDNGOAA, "Root/GrpBg/GrpMapInfo/Content/GrpMark/Trans_Event");
		HICJNMGJJIB = JHALEJIMINO<RectTransform>(IIHMKDNGOAA, "Root/GrpBorn");
		HKNPMDEDDLE = JHALEJIMINO<Image>(IIHMKDNGOAA, "Root/GrpBg/GrpMapInfo/Content/GrpMap/Img_Map");
		ABHGJBEMOIL = JHALEJIMINO<RectTransform>(IIHMKDNGOAA, "Root/GrpBg/GrpNone");
		ICGKECHBJBJ = JHALEJIMINO<Text>(IIHMKDNGOAA, "Root/GrpBg/GrpNone/GrpNoneText/TextNone");
		CHCOPDEBMHM = JHALEJIMINO<RectTransform>(IIHMKDNGOAA, "Root/GrpResize");
		HNEAFHONMHK = JHALEJIMINO<RectTransform>(IIHMKDNGOAA, "Root/GrpLayNum");
		EPCGDNPIDEG = JHALEJIMINO<ScrollListChild>(IIHMKDNGOAA, "Root/GrpLayNum/Content");
		MHBABPIHAGI = JHALEJIMINO<ScrollListChild>(IIHMKDNGOAA, "Root/GrpBorn/GrpList/Trans_BornList/Viewport/Content");
		OLPJEJCIIBM = JHALEJIMINO<ScrollRect>(IIHMKDNGOAA, "Root/GrpBorn/GrpList/Trans_BornList");
		KCACOICILOO = JHALEJIMINO<RectTransform>(IIHMKDNGOAA, "Root/GrpBorn/GrpList/Trans_Empty");
		COAJIAIFHLN = JHALEJIMINO<Text>(IIHMKDNGOAA, "Root/GrpBorn/GrpPlace/GrpName/Text_Place");
		PNBKEKBEALL = JHALEJIMINO<UIContainer>(IIHMKDNGOAA, "Root/GrpBorn/GrpAction/BtnSelect").BAELAHFIHKD();
		if (PNBKEKBEALL == null)
		{
			throw new InvalidOperationException("局外地图确认按钮模板未初始化");
		}
		LPBELJFFCCI = luaBindingNew.GMBACJEEACH<GFButton>("mBtn_Increase");
		BKADHEHNIML = luaBindingNew.GMBACJEEACH<GFButton>("mBtn_Reduce");
		CJNELGOOCBB = JHALEJIMINO<Slider>(IIHMKDNGOAA, "Root/GrpResize/GrpSlider");
		CKNPHAENDJK = luaBindingNew.GMBACJEEACH<ScrollListChild>("mScrollListChild_Event");
		MALFPEANACG = luaBindingNew.GMBACJEEACH<ScrollListChild>("mScrollListChild_PlaceName");
		IPMOELHACFA = luaBindingNew.GMBACJEEACH<ScrollListChild>("mScrollListChild_AreaName");
		HICJNMGJJIB.gameObject.SetActive(value: true);
		RectTransform rectTransform = luaBindingNew.GMBACJEEACH<RectTransform>("mTrans_GrpBg");
		RectTransform rectTransform2 = luaBindingNew.GMBACJEEACH<RectTransform>("mTrans_GrpBg2");
		if (rectTransform == null || rectTransform2 == null)
		{
			throw new InvalidOperationException("局外地图背景绑定缺失");
		}
		rectTransform.gameObject.SetActive(value: false);
		rectTransform2.gameObject.SetActive(value: true);
		BNMIMODLHDJ(IIHMKDNGOAA, "Root/GrpRight", "Root/GrpAction", "Root/Weather", "Root/GrpBg/GrpMapInfo/Content/GrpMap/Img_MapNext");
		luaBindingNew.GMBACJEEACH<RectTransform>("mTrans_GrpInteractiveList").gameObject.SetActive(value: false);
		string[] array = new string[5] { "mScrollListChild_Player", "mScrollListChild_Direction", "mScrollListChild_Area", "mScrollListChild_ESMapQuest", "mScrollListChild_InteractiveList" };
		foreach (string jMEHJMHMAMH in array)
		{
			luaBindingNew.GMBACJEEACH<ScrollListChild>(jMEHJMHMAMH)?.gameObject.SetActive(value: false);
		}
		Image image = IBMBJBBKDIA.GetComponent<Image>();
		if (image == null)
		{
			image = IBMBJBBKDIA.gameObject.AddComponent<Image>();
			image.color = Color.clear;
		}
		image.raycastTarget = true;
	}
}
