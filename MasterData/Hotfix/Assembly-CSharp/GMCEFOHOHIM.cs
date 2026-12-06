using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GMCEFOHOHIM
{
	public sealed class MEDFOPLFOPL : MonoBehaviour
	{
		private GameObject BODAPNOMCFK;

		private RectTransform DIJNNJIDDCL;

		private void Update()
		{
			if (Input.GetMouseButtonUp(0))
			{
				Camera worldCamera = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.worldCamera;
				if (!RectTransformUtility.RectangleContainsScreenPoint(transform as RectTransform, Input.mousePosition, worldCamera) && (DIJNNJIDDCL == null || !RectTransformUtility.RectangleContainsScreenPoint(DIJNNJIDDCL, Input.mousePosition, worldCamera)))
				{
					((BODAPNOMCFK != null) ? BODAPNOMCFK : gameObject).SetActive(value: false);
				}
			}
		}

		public void NPDMGKJOMDO(GameObject JGAMOOBJOAL, RectTransform DKLAFDIEJHH)
		{
			BODAPNOMCFK = JGAMOOBJOAL;
			DIJNNJIDDCL = DKLAFDIEJHH;
		}

		public MEDFOPLFOPL()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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

	private const float OCMNHDMMBIG = 364f;

	private readonly Dictionary<uint, LuaBindingNew> DFMJBGEIFGP = new Dictionary<uint, LuaBindingNew>();

	private LuaBindingNew JMAFLPHDLFI;

	private Text KEEMPPFDLAJ;

	private Text NNJJMIOCCAF;

	private ScrollListChild CCDDHACKFCG;

	private Image JEANCCMNNHH;

	public Transform IIOABMACGMK;

	public void IPPHGLHMOEI()
	{
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (eFCOCGGDIFI != null)
		{
			float num = eFCOCGGDIFI.FDCDBJIEFIC();
			float num2 = eFCOCGGDIFI.KIGKBFACHDD();
			float num3 = ((num2 > 0f) ? (num / num2) : 0f);
			KDGEDELEBBG kDGEDELEBBG = HOJPBNKMMHA.HEOEBJJNEKH(num3);
			uint num4 = kDGEDELEBBG.JHNIEANCIKL;
			JJBPLKFAJEL dataById = LKPKEOCIFAI.OHHKJNKPPLD.GetDataById(num4, ignoreEmpty: true);
			if (dataById != null)
			{
				NNJJMIOCCAF.IADCEMBKBHK(JPKBLHJDOAI.MEKONCAOKFG(dataById.BFMLOLHOLPC));
			}
			else
			{
				NNJJMIOCCAF.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(2002045));
			}
			KEEMPPFDLAJ.IADCEMBKBHK(JPKBLHJDOAI.MEKONCAOKFG(kDGEDELEBBG.EFAOABPGIJN));
			JEANCCMNNHH.color = BJELBPNBMGF.JPDCCPKBBJJ(kDGEDELEBBG.GCILOCPPBFK);
			if (JEANCCMNNHH != null)
			{
				JEANCCMNNHH.fillAmount = Mathf.Clamp01(num3);
			}
			ONHABIPOHJH(num2);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (!(IIOABMACGMK == null))
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		}
	}

	public GMCEFOHOHIM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IIHMKDNGOAA.PLEEIGGKEIJ<MEDFOPLFOPL>();
		ONJKFIFJKEK();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		JMAFLPHDLFI = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KEEMPPFDLAJ = JMAFLPHDLFI.GMBACJEEACH<Text>("mText_State");
		NNJJMIOCCAF = JMAFLPHDLFI.GMBACJEEACH<Text>("mText_Buff");
		CCDDHACKFCG = JMAFLPHDLFI.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpProgressBar");
		JEANCCMNNHH = JMAFLPHDLFI.GMBACJEEACH<Image>("mImg_ProgressBar");
	}

	private void ONHABIPOHJH(float NCIEPKIKCLJ)
	{
		foreach (KDGEDELEBBG item in LKPKEOCIFAI.IMDLEEBPDLK.GetList())
		{
			if (item.CPBPFDKKJGN != 0 && DFMJBGEIFGP.TryGetValue(item.CPBPFDKKJGN, out var value))
			{
				value.GMBACJEEACH<Text>("mText_LoadNum").IADCEMBKBHK((NCIEPKIKCLJ * (float)item.CPBPFDKKJGN / 100f).ToString("F1") + "kg");
				value.GetComponent<RectTransform>().anchoredPosition = new Vector2((float)item.CPBPFDKKJGN / 100f * 364f, 0f);
			}
		}
	}

	private void ONJKFIFJKEK()
	{
		foreach (KDGEDELEBBG item in LKPKEOCIFAI.IMDLEEBPDLK.GetList())
		{
			if (item.CPBPFDKKJGN != 0)
			{
				LuaBindingNew component = CCDDHACKFCG.GHHMGPGKEBD().GetComponent<LuaBindingNew>();
				DFMJBGEIFGP.set_Item(item.CPBPFDKKJGN, component);
				component.KJKHOEOBEPE(JLDANEKNAAH: true);
				component.GMBACJEEACH<Text>("mText_Text").IADCEMBKBHK(JPKBLHJDOAI.MEKONCAOKFG(item.EFAOABPGIJN));
			}
		}
	}

	public void MHEEICBDOEE()
	{
		DFMJBGEIFGP.Clear();
	}
}
