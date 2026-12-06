using System;
using System.Collections.Generic;
using CommonFrameWork;
using UI.MultiPlatform;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

[LCKEAHJOPBF(ONHPIAFNBKA.No)]
public static class PAHCEPANCHG
{
	private static IBPODOFHMKP DOLMBBHEPHM = new IBPODOFHMKP();

	private static BBAAFOGJPEM LNCFANBLBMJ = new BBAAFOGJPEM();

	private static DNCOOGFFEJD OBPCCJKNALP = new DNCOOGFFEJD();

	private static float AABBPKJGIKH = 0f;

	public static void MEAAOJPGFPI(MonoBehaviour IEELGIJIDAL)
	{
		if (IEELGIJIDAL is Selectable iEELGIJIDAL)
		{
			DOLMBBHEPHM.IGHBHNGFACP(iEELGIJIDAL);
		}
		else if (IEELGIJIDAL is NavigableGridBase iEELGIJIDAL2)
		{
			LNCFANBLBMJ.IGHBHNGFACP(iEELGIJIDAL2);
		}
		else if (IEELGIJIDAL is HIDInputBindPage iEELGIJIDAL3)
		{
			OBPCCJKNALP.IGHBHNGFACP(iEELGIJIDAL3);
		}
	}

	public static void FOIEFAJJEEM(this Transform IIHMKDNGOAA, bool ECACABAAFDJ)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM() && !(IIHMKDNGOAA == null))
		{
			NavigableGridBase component = IIHMKDNGOAA.GetComponent<NavigableGridBase>();
			if (!(component == null))
			{
				component.enabled = ECACABAAFDJ;
			}
		}
	}

	private static HIDInputActionBinding PCADGMCDCHB(HIDInputBindPage EJGNAFIODKB, NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, Button ILBHDFODPJI, RectTransform MEDBFFEIMGC = null, PPMBNIEFEDN JPPAJHDGPPI = PPMBNIEFEDN.None, int KFHKDLHKMLC = 0)
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return null;
		}
		if (EJGNAFIODKB == null)
		{
			return null;
		}
		if (ILBHDFODPJI == null || EKKHGACDHMG == NDLPBGGFIIO.HACJFDKDGEB.None)
		{
			return null;
		}
		if (!EJGNAFIODKB.IsInit)
		{
			EJGNAFIODKB.LPGHBBNLIFA();
		}
		HIDInputActionBinding hIDInputActionBinding = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
		hIDInputActionBinding.bindingAction = KOMKEFDIANP.Click;
		hIDInputActionBinding.uiComp = ILBHDFODPJI;
		hIDInputActionBinding.hintId = KFHKDLHKMLC;
		hIDInputActionBinding.LDEPLOLALMC(EKKHGACDHMG);
		GFPSHintContainer gFPSHintContainer = null;
		if (MEDBFFEIMGC != null)
		{
			gFPSHintContainer = MEDBFFEIMGC.GetComponent<GFPSHintContainer>();
		}
		else if (JPPAJHDGPPI != PPMBNIEFEDN.None)
		{
			hIDInputActionBinding.hintBindMode = COJLGEKFFDO.MainLabel;
			hIDInputActionBinding.indicator = JPPAJHDGPPI;
		}
		if (gFPSHintContainer != null)
		{
			hIDInputActionBinding.hintContainer = gFPSHintContainer;
		}
		EJGNAFIODKB.LNAGMGODIAE(hIDInputActionBinding, NJHOOKGFIDN: true);
		if (EJGNAFIODKB.MMEBGEMEKAN() && EJGNAFIODKB.Status == MPHHOBGBBKB.Hooked)
		{
			Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(EJGNAFIODKB.RootPage, hIDInputActionBinding, NJHOOKGFIDN: true);
		}
		return hIDInputActionBinding;
	}

	public static void LLLNKOEOENH(MonoBehaviour IEELGIJIDAL)
	{
		if (IEELGIJIDAL is Selectable iEELGIJIDAL)
		{
			DOLMBBHEPHM.MLOGMAKDOEA(iEELGIJIDAL);
		}
		else if (IEELGIJIDAL is NavigableGridBase iEELGIJIDAL2)
		{
			Debug.LogError("[已废弃]尝试选中导航网格作为导航");
			LNCFANBLBMJ.MLOGMAKDOEA(iEELGIJIDAL2);
		}
		else if (IEELGIJIDAL is HIDInputBindPage iEELGIJIDAL3)
		{
			OBPCCJKNALP.MLOGMAKDOEA(iEELGIJIDAL3);
		}
	}

	public static MonoBehaviour OMPIEIIHDEC(this MonoBehaviour IEELGIJIDAL, EBBDKPOGBDM LOILLEENKPO = null)
	{
		if (IEELGIJIDAL is Selectable iEELGIJIDAL)
		{
			return DOLMBBHEPHM.OHHCJBMNMNM(iEELGIJIDAL, LOILLEENKPO);
		}
		if (IEELGIJIDAL is NavigableGridBase iEELGIJIDAL2)
		{
			return LNCFANBLBMJ.OHHCJBMNMNM(iEELGIJIDAL2, LOILLEENKPO);
		}
		if (IEELGIJIDAL is HIDInputBindPage iEELGIJIDAL3)
		{
			return OBPCCJKNALP.OHHCJBMNMNM(iEELGIJIDAL3, LOILLEENKPO);
		}
		return null;
	}

	public static bool BAJNGKONOKI(this MonoBehaviour IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		if (IEELGIJIDAL.transform.lossyScale.MFFMIEOCOIA())
		{
			return false;
		}
		if (IEELGIJIDAL is Selectable selectable)
		{
			if (selectable is Scrollbar)
			{
				return false;
			}
			return DOLMBBHEPHM.BAJNGKONOKI(selectable);
		}
		if (IEELGIJIDAL is NavigableGridBase iEELGIJIDAL)
		{
			return LNCFANBLBMJ.BAJNGKONOKI(iEELGIJIDAL);
		}
		if (IEELGIJIDAL is HIDInputBindPage iEELGIJIDAL2)
		{
			return OBPCCJKNALP.BAJNGKONOKI(iEELGIJIDAL2);
		}
		if (IEELGIJIDAL is HIDInputBindMainPage hIDInputBindMainPage)
		{
			return hIDInputBindMainPage.isActiveAndEnabled;
		}
		return false;
	}

	public static MonoBehaviour ONJGAEPBKDM(this MonoBehaviour IEELGIJIDAL, EBBDKPOGBDM LOILLEENKPO = null)
	{
		if (IEELGIJIDAL is Selectable iEELGIJIDAL)
		{
			return DOLMBBHEPHM.KDDFAMFAILM(iEELGIJIDAL, LOILLEENKPO);
		}
		if (IEELGIJIDAL is NavigableGridBase iEELGIJIDAL2)
		{
			return LNCFANBLBMJ.KDDFAMFAILM(iEELGIJIDAL2, LOILLEENKPO);
		}
		if (IEELGIJIDAL is HIDInputBindPage iEELGIJIDAL3)
		{
			return OBPCCJKNALP.KDDFAMFAILM(iEELGIJIDAL3, LOILLEENKPO);
		}
		return null;
	}

	public static bool MMEBGEMEKAN(this MonoBehaviour IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		if (IEELGIJIDAL is Selectable iEELGIJIDAL)
		{
			return DOLMBBHEPHM.JMPMDLNJKKJ(iEELGIJIDAL);
		}
		if (IEELGIJIDAL is NavigableGridBase iEELGIJIDAL2)
		{
			return LNCFANBLBMJ.JMPMDLNJKKJ(iEELGIJIDAL2);
		}
		if (IEELGIJIDAL is HIDInputBindPage iEELGIJIDAL3)
		{
			return OBPCCJKNALP.JMPMDLNJKKJ(iEELGIJIDAL3);
		}
		if (IEELGIJIDAL is UIContainer uIContainer)
		{
			if (uIContainer.JMMBMPEOOIA() == null)
			{
				return IEELGIJIDAL.isActiveAndEnabled;
			}
			return DOLMBBHEPHM.JMPMDLNJKKJ(uIContainer.JMMBMPEOOIA());
		}
		if (IEELGIJIDAL is GFPSHintContainer gFPSHintContainer)
		{
			if (gFPSHintContainer.JMMBMPEOOIA() == null)
			{
				return IEELGIJIDAL.isActiveAndEnabled;
			}
			return DOLMBBHEPHM.JMPMDLNJKKJ(gFPSHintContainer.JMMBMPEOOIA());
		}
		return IEELGIJIDAL.isActiveAndEnabled;
	}

	public static MonoBehaviour EGOFOFJAOCP(this MonoBehaviour IEELGIJIDAL, EBBDKPOGBDM LOILLEENKPO = null)
	{
		if (IEELGIJIDAL is Selectable iEELGIJIDAL)
		{
			return DOLMBBHEPHM.CBNKHOOLFGH(iEELGIJIDAL, LOILLEENKPO);
		}
		if (IEELGIJIDAL is NavigableGridBase iEELGIJIDAL2)
		{
			return LNCFANBLBMJ.CBNKHOOLFGH(iEELGIJIDAL2, LOILLEENKPO);
		}
		if (IEELGIJIDAL is HIDInputBindPage iEELGIJIDAL3)
		{
			return OBPCCJKNALP.CBNKHOOLFGH(iEELGIJIDAL3, LOILLEENKPO);
		}
		return null;
	}

	public static void EOIGBGCEDOG(this Selectable MMMFCJKPJBP, bool JLDANEKNAAH)
	{
		if (!(MMMFCJKPJBP == null))
		{
			CanvasGroupProxy component = MMMFCJKPJBP.gameObject.GetComponent<CanvasGroupProxy>();
			if (component != null)
			{
				component.OnInteractableChanged?.Invoke(JLDANEKNAAH);
			}
		}
	}

	public static void HPPJOFJBADM(this Button ILBHDFODPJI, NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, RectTransform MEDBFFEIMGC = null, PPMBNIEFEDN JPPAJHDGPPI = PPMBNIEFEDN.None, int KFHKDLHKMLC = 0, Action<HIDInputBindPage> MEKIKKJOCCL = null)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			HIDInputBindPage hIDInputBindPage = ILBHDFODPJI.GGIKAPJFCNL<HIDInputBindPage>();
			hIDInputBindPage.ActiveMode = CHPMMABNCFI.NavigableGrid;
			PCADGMCDCHB(hIDInputBindPage, EKKHGACDHMG, ILBHDFODPJI, MEDBFFEIMGC, JPPAJHDGPPI, KFHKDLHKMLC);
			if (MEKIKKJOCCL != null)
			{
				hIDInputBindPage.OnSelectAction = (Action<HIDInputBindPage>)Delegate.Combine(hIDInputBindPage.OnSelectAction, MEKIKKJOCCL);
			}
		}
	}

	public static MonoBehaviour DBBPCKOLHPA(this MonoBehaviour IEELGIJIDAL, EBBDKPOGBDM LOILLEENKPO = null)
	{
		if (IEELGIJIDAL is Selectable iEELGIJIDAL)
		{
			return DOLMBBHEPHM.MEJOJOBEFIF(iEELGIJIDAL, LOILLEENKPO);
		}
		if (IEELGIJIDAL is NavigableGridBase iEELGIJIDAL2)
		{
			return LNCFANBLBMJ.MEJOJOBEFIF(iEELGIJIDAL2, LOILLEENKPO);
		}
		if (IEELGIJIDAL is HIDInputBindPage iEELGIJIDAL3)
		{
			return OBPCCJKNALP.MEJOJOBEFIF(iEELGIJIDAL3, LOILLEENKPO);
		}
		return null;
	}

	public static void OGFNOGCAKBF(MonoBehaviour IEELGIJIDAL, bool ADMMFHHDPOI = false)
	{
		if (IEELGIJIDAL == null)
		{
			return;
		}
		if (ADMMFHHDPOI)
		{
			if (Time.realtimeSinceStartup - AABBPKJGIKH < 0.25f)
			{
				return;
			}
			AABBPKJGIKH = Time.realtimeSinceStartup;
		}
		if (IEELGIJIDAL is Selectable iEELGIJIDAL)
		{
			DOLMBBHEPHM.MADLFDAGOMO(iEELGIJIDAL);
		}
		else if (IEELGIJIDAL is NavigableGridBase iEELGIJIDAL2)
		{
			LNCFANBLBMJ.MADLFDAGOMO(iEELGIJIDAL2);
		}
		else if (IEELGIJIDAL is HIDInputBindPage iEELGIJIDAL3)
		{
			OBPCCJKNALP.MADLFDAGOMO(iEELGIJIDAL3);
		}
		else if (IEELGIJIDAL is ISubmitHandler submitHandler)
		{
			submitHandler.OnSubmit(HOKJLPADDBM.GBJOEDOMCAO());
		}
		else if (IEELGIJIDAL is IPointerClickHandler pointerClickHandler)
		{
			pointerClickHandler.OnPointerClick(HOKJLPADDBM.GBJOEDOMCAO());
		}
		else if (IEELGIJIDAL is IPointerDownHandler pointerDownHandler)
		{
			pointerDownHandler.OnPointerDown(HOKJLPADDBM.GBJOEDOMCAO());
		}
		else if (IEELGIJIDAL is UIContainer uIContainer)
		{
			Button button = uIContainer.JMMBMPEOOIA();
			if (button != null)
			{
				if (button is GFButton gFButton)
				{
					gFButton.MADLFDAGOMO(HOKJLPADDBM.GBJOEDOMCAO());
				}
				else
				{
					button.OnSubmit(HOKJLPADDBM.GBJOEDOMCAO());
				}
			}
		}
		else if (IEELGIJIDAL is GFPSHintContainer gFPSHintContainer)
		{
			Button button2 = gFPSHintContainer.JMMBMPEOOIA();
			if (button2 != null)
			{
				if (button2 is GFButton gFButton2)
				{
					gFButton2.MADLFDAGOMO(HOKJLPADDBM.GBJOEDOMCAO());
				}
				else
				{
					button2.OnSubmit(HOKJLPADDBM.GBJOEDOMCAO());
				}
			}
		}
		else
		{
			if (!(IEELGIJIDAL is ScrollListChild scrollListChild))
			{
				return;
			}
			List<Selectable> list = ListPool<Selectable>.Get();
			scrollListChild.GetComponentsInChildren(list);
			for (int i = 0; i < list.Count; i++)
			{
				if (!list.get_Item(i).transform.name.Equals("Indicator_Content"))
				{
					DOLMBBHEPHM.MADLFDAGOMO(list.get_Item(i));
					break;
				}
			}
			list.GCOIBHGFMOC();
		}
	}

	public static bool IFGBNHPDIAO(MonoBehaviour IEELGIJIDAL)
	{
		if (IEELGIJIDAL is Selectable iEELGIJIDAL)
		{
			return DOLMBBHEPHM.IFGBNHPDIAO(iEELGIJIDAL);
		}
		if (IEELGIJIDAL is NavigableGridBase iEELGIJIDAL2)
		{
			return LNCFANBLBMJ.IFGBNHPDIAO(iEELGIJIDAL2);
		}
		if (IEELGIJIDAL is HIDInputBindPage iEELGIJIDAL3)
		{
			return OBPCCJKNALP.IFGBNHPDIAO(iEELGIJIDAL3);
		}
		return false;
	}

	public static NavigableGridBase OJIFOKNDGKL(this MonoBehaviour IEELGIJIDAL)
	{
		if (IEELGIJIDAL is Selectable iEELGIJIDAL)
		{
			return DOLMBBHEPHM.OJIFOKNDGKL(iEELGIJIDAL);
		}
		if (IEELGIJIDAL is NavigableGridBase iEELGIJIDAL2)
		{
			return LNCFANBLBMJ.OJIFOKNDGKL(iEELGIJIDAL2);
		}
		if (IEELGIJIDAL is HIDInputBindPage iEELGIJIDAL3)
		{
			return OBPCCJKNALP.OJIFOKNDGKL(iEELGIJIDAL3);
		}
		return IEELGIJIDAL.transform.GetComponentInParent<NavigableGridBase>();
	}

	public static void NPHPGCCJMMO(this Selectable MMMFCJKPJBP, bool JLDANEKNAAH)
	{
		if (MMMFCJKPJBP == null)
		{
			return;
		}
		MMMFCJKPJBP.interactable = JLDANEKNAAH;
		CanvasGroupProxy component = MMMFCJKPJBP.gameObject.GetComponent<CanvasGroupProxy>();
		MFDFFBDCLOO value;
		if (component != null)
		{
			component.OnInteractableChanged?.Invoke(JLDANEKNAAH);
		}
		else if (UIElementSwitch.showPlatformHook.TryGetValue(MMMFCJKPJBP.gameObject, out value))
		{
			if (value.DHAHANAGPJP(JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation) is GFPSHintContainer gFPSHintContainer)
			{
				gFPSHintContainer.NGADOECMJMP = JLDANEKNAAH;
			}
		}
		else if (UIElementSwitch.showPlatformHook.TryGetValue(MMMFCJKPJBP.transform.parent.gameObject, out value) && value.DHAHANAGPJP(JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation) is GFPSHintContainer gFPSHintContainer2)
		{
			gFPSHintContainer2.NGADOECMJMP = JLDANEKNAAH;
		}
	}

	public static void FBNHMLBONHM(this Button ILBHDFODPJI)
	{
		if (NCLIFGJMABN.KMAGMOFBKMM())
		{
			HIDInputBindPage component = ILBHDFODPJI.GetComponent<HIDInputBindPage>();
			if (component != null)
			{
				component.NGPDCANJLJA();
			}
		}
	}

	public static Graphic GPKBLIIDJNC(this MonoBehaviour COAFHLEADCK)
	{
		if (COAFHLEADCK == null)
		{
			return null;
		}
		if (COAFHLEADCK is Selectable iEELGIJIDAL)
		{
			return DOLMBBHEPHM.GPKBLIIDJNC(iEELGIJIDAL);
		}
		if (COAFHLEADCK is NavigableGridBase iEELGIJIDAL2)
		{
			return LNCFANBLBMJ.GPKBLIIDJNC(iEELGIJIDAL2);
		}
		if (COAFHLEADCK is HIDInputBindPage iEELGIJIDAL3)
		{
			return OBPCCJKNALP.GPKBLIIDJNC(iEELGIJIDAL3);
		}
		return null;
	}
}
