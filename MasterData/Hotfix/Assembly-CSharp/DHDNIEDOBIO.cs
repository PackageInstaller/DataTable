using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DHDNIEDOBIO
{
	private class KMDFMDOKPHC : MonoBehaviour
	{
		private void Update()
		{
			if (Input.GetMouseButtonUp(0) && !RectTransformUtility.RectangleContainsScreenPoint(GetComponent<RectTransform>(), Input.mousePosition, Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.worldCamera))
			{
				gameObject.SetActive(value: false);
			}
		}

		public KMDFMDOKPHC()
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

	private Dictionary<uint, LuaBindingNew> DFMJBGEIFGP = new Dictionary<uint, LuaBindingNew>();

	private KDGEDELEBBG BHDGNIJPHHJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BJCLPGBEALG;

	private Text IADLJMFMNIA;

	private ScrollListChild MHOMPEGHLPO;

	private Image DFPALKFMADL;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BJCLPGBEALG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_State");
		IADLJMFMNIA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Buff");
		MHOMPEGHLPO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpProgressBar");
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar");
	}

	public void IPPHGLHMOEI()
	{
		float num = Singleton<MHJIIPMGNOD>.Instance.OENEAACKELA();
		float num2 = Singleton<MHJIIPMGNOD>.Instance.IJIJINFCJOK();
		float num3 = num / num2;
		KDGEDELEBBG kDGEDELEBBG = HOJPBNKMMHA.HEOEBJJNEKH(num3);
		if (BHDGNIJPHHJ != null && BHDGNIJPHHJ.CPBPFDKKJGN != kDGEDELEBBG.CPBPFDKKJGN)
		{
			BMPCFFFHKGM.ACMHJPFHBAC(BMPCFFFHKGM.GPEFLADAKEG.Weight);
		}
		BHDGNIJPHHJ = kDGEDELEBBG;
		BJCLPGBEALG.text = kDGEDELEBBG.EFAOABPGIJN.EFBNCCHMFCE;
		uint num4 = kDGEDELEBBG.JHNIEANCIKL;
		JJBPLKFAJEL dataById = LKPKEOCIFAI.OHHKJNKPPLD.GetDataById(num4, ignoreEmpty: true);
		if (dataById != null)
		{
			IADLJMFMNIA.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.BFMLOLHOLPC);
		}
		else
		{
			IADLJMFMNIA.text = HOMJKCMHFCE.OEFJKLGKDEC(2002045);
		}
		Color color = BJELBPNBMGF.JPDCCPKBBJJ(kDGEDELEBBG.GCILOCPPBFK);
		DFPALKFMADL.color = color;
		DFPALKFMADL.fillAmount = num3;
		foreach (KDGEDELEBBG item in LKPKEOCIFAI.IMDLEEBPDLK.GetList())
		{
			if (item.CPBPFDKKJGN != 0)
			{
				LuaBindingNew luaBindingNew = DFMJBGEIFGP.get_Item(item.CPBPFDKKJGN);
				luaBindingNew.GMBACJEEACH<Text>("mText_LoadNum").text = (num2 * (float)item.CPBPFDKKJGN / 100f).ToString("F1") + "kg";
				luaBindingNew.GetComponent<RectTransform>().anchoredPosition = new Vector2((float)item.CPBPFDKKJGN / 100f * 364f, 0f);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public DHDNIEDOBIO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IIHMKDNGOAA.PLEEIGGKEIJ<KMDFMDOKPHC>();
		foreach (KDGEDELEBBG item in LKPKEOCIFAI.IMDLEEBPDLK.GetList())
		{
			if (item.CPBPFDKKJGN != 0)
			{
				LuaBindingNew component = MHOMPEGHLPO.GHHMGPGKEBD().GetComponent<LuaBindingNew>();
				DFMJBGEIFGP.Add(item.CPBPFDKKJGN, component);
				component.KJKHOEOBEPE(JLDANEKNAAH: true);
				component.GMBACJEEACH<Text>("mText_Text").text = item.EFAOABPGIJN.EFBNCCHMFCE ?? "";
			}
		}
	}
}
