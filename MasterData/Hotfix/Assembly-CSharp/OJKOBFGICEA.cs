using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OJKOBFGICEA
{
	public struct NEJHJAGAAOE
	{
		public AEMMAGNNCEO ENADOCEEBKN;

		public Action JPMHFINOLMK;

		public bool OCCHAEHJJKK;
	}

	[CompilerGenerated]
	private sealed class LOMIHOPEKPN
	{
		public NEJHJAGAAOE buttonData;

		public LOMIHOPEKPN()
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

		internal void HPAPPHFOMEL()
		{
			if (buttonData.OCCHAEHJJKK)
			{
				EBKIANCIKLJ.BCHALHMDDGC(2002008);
			}
			else
			{
				buttonData.JPMHFINOLMK?.Invoke();
			}
		}
	}

	private Action OIBHGMICCGJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform KJOFMFKOGPA;

	private GFButton KHLJLAAKCNI;

	private ScrollListChild GNOFHLAEMOA;

	private void GEODINOACOA(NEJHJAGAAOE PKMIKHLNAPH)
	{
		Transform transform = GNOFHLAEMOA.JBJILGPFMHJ();
		if (!(transform == null))
		{
			transform.localScale = Vector3.one;
			transform.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			JADEPEEOFKP(transform, PKMIKHLNAPH);
		}
	}

	private void KEIKLLBOJMD()
	{
		OIBHGMICCGJ?.Invoke();
	}

	public void MEKHMJOHNAG(bool JLDANEKNAAH, Action AGINEIPLIHI)
	{
		LKJJKOAILIC(JLDANEKNAAH);
		OIBHGMICCGJ = AGINEIPLIHI;
	}

	public void FFNJDINCLLE(RectTransform AGLPPKEIENE, RectTransform EMBHNJOJJHE = null)
	{
		RectTransform rectTransform = ((IIOABMACGMK != null) ? (IIOABMACGMK.parent as RectTransform) : null);
		if (!(rectTransform == null) && !(AGLPPKEIENE == null))
		{
			Canvas.ForceUpdateCanvases();
			Camera pKONBMECNDM = OPHEKEIPLCL(AGLPPKEIENE);
			float num = KNAHBADALDC(AGLPPKEIENE, pKONBMECNDM);
			bool flag = ((EMBHNJOJJHE != null && EMBHNJOJJHE.gameObject.activeInHierarchy) ? (KNAHBADALDC(EMBHNJOJJHE, pKONBMECNDM) >= num) : (num < (float)Screen.width * 0.5f));
			Vector2 anchorMin = rectTransform.anchorMin;
			Vector2 anchorMax = rectTransform.anchorMax;
			Vector2 pivot = rectTransform.pivot;
			Vector2 anchoredPosition = rectTransform.anchoredPosition;
			float num2 = Mathf.Abs(anchoredPosition.x);
			pivot.x = (anchorMax.x = (anchorMin.x = (flag ? 0f : 1f)));
			anchoredPosition.x = (flag ? (0f - num2) : num2);
			rectTransform.anchorMin = anchorMin;
			rectTransform.anchorMax = anchorMax;
			rectTransform.pivot = pivot;
			rectTransform.anchoredPosition = anchoredPosition;
		}
	}

	private static float KNAHBADALDC(RectTransform AJCPPGBMDJO, Camera PKONBMECNDM)
	{
		Vector3[] array = new Vector3[4];
		AJCPPGBMDJO.GetWorldCorners(array);
		float num = RectTransformUtility.WorldToScreenPoint(PKONBMECNDM, array[0]).x;
		float num2 = num;
		for (int i = 1; i < array.Length; i++)
		{
			float x = RectTransformUtility.WorldToScreenPoint(PKONBMECNDM, array[i]).x;
			num = Mathf.Min(num, x);
			num2 = Mathf.Max(num2, x);
		}
		return (num + num2) * 0.5f;
	}

	public RectTransform EDICDGJFIHB()
	{
		return IIOABMACGMK as RectTransform;
	}

	private void GPCAGFELKIJ()
	{
		KHLJLAAKCNI?.ABKMCKCGHPF(KEIKLLBOJMD);
	}

	public void LKJJKOAILIC(bool KGLHBNLBMMA)
	{
		KHLJLAAKCNI?.transform.parent.KJKHOEOBEPE(KGLHBNLBMMA);
		KHLJLAAKCNI.KJKHOEOBEPE(KGLHBNLBMMA);
	}

	private static Camera OPHEKEIPLCL(RectTransform AJCPPGBMDJO)
	{
		Canvas componentInParent = AJCPPGBMDJO.GetComponentInParent<Canvas>();
		if (!(componentInParent == null) && componentInParent.renderMode != RenderMode.ScreenSpaceOverlay)
		{
			return componentInParent.worldCamera;
		}
		return null;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public OJKOBFGICEA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		GPCAGFELKIJ();
	}

	public RectTransform PLKDIBNFMAG()
	{
		if (!(IIOABMACGMK != null))
		{
			return null;
		}
		return IIOABMACGMK.parent as RectTransform;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KJOFMFKOGPA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Fixed");
		KHLJLAAKCNI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Discard");
		GNOFHLAEMOA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBtnList");
	}

	public void MHEEICBDOEE()
	{
		OIBHGMICCGJ = null;
		GNOFHLAEMOA?.PNIJEOPHBEE();
	}

	private void JADEPEEOFKP(Transform IIFNEBFEMAN, NEJHJAGAAOE PKMIKHLNAPH)
	{
		LOMIHOPEKPN CS_0024_003C_003E8__locals5 = new LOMIHOPEKPN();
		CS_0024_003C_003E8__locals5.buttonData = PKMIKHLNAPH;
		LuaBindingNew component = IIFNEBFEMAN.GetComponent<LuaBindingNew>();
		GFButton iGFOELMFLOP = component.GMBACJEEACH<GFButton>("mBtn_ESPropsQuickComItem");
		Image aAKDAINNPBB = component.GMBACJEEACH<Image>("mImg_Icon");
		iGFOELMFLOP.ABKMCKCGHPF(() =>
		{
			if (CS_0024_003C_003E8__locals5.buttonData.OCCHAEHJJKK)
			{
				EBKIANCIKLJ.BCHALHMDDGC(2002008);
			}
			else
			{
				CS_0024_003C_003E8__locals5.buttonData.JPMHFINOLMK?.Invoke();
			}
		});
		FANMHEHADJO(iGFOELMFLOP, CS_0024_003C_003E8__locals5.buttonData.OCCHAEHJJKK);
		Sprite iFECOKPIPNB = null;
		switch (CS_0024_003C_003E8__locals5.buttonData.ENADOCEEBKN)
		{
		case AEMMAGNNCEO.Equipment:
			iFECOKPIPNB = APCFNMEIDEM.OOIALDOLBOF(DMBKEHODEHE.MHEOFPKFHEI.get_Item(DMBKEHODEHE.IMEAGNCLCNI.Equip));
			break;
		case AEMMAGNNCEO.Weapon:
			iFECOKPIPNB = APCFNMEIDEM.OOIALDOLBOF(DMBKEHODEHE.MHEOFPKFHEI.get_Item(DMBKEHODEHE.IMEAGNCLCNI.Weapon));
			break;
		case AEMMAGNNCEO.SafeBox:
			iFECOKPIPNB = APCFNMEIDEM.OOIALDOLBOF(DMBKEHODEHE.MHEOFPKFHEI.get_Item(DMBKEHODEHE.IMEAGNCLCNI.Stash));
			break;
		case AEMMAGNNCEO.QuickBar:
			iFECOKPIPNB = APCFNMEIDEM.OOIALDOLBOF(DMBKEHODEHE.MHEOFPKFHEI.get_Item(DMBKEHODEHE.IMEAGNCLCNI.QuickSlot));
			break;
		case AEMMAGNNCEO.MainBag:
			iFECOKPIPNB = APCFNMEIDEM.OOIALDOLBOF(DMBKEHODEHE.MHEOFPKFHEI.get_Item(DMBKEHODEHE.IMEAGNCLCNI.Bag));
			break;
		}
		aAKDAINNPBB.NOKAKOLECDM(iFECOKPIPNB);
	}

	private static void FANMHEHADJO(GFButton IGFOELMFLOP, bool EJFIDFBKJKB)
	{
	}

	public void DPFOICIMADH(List<NEJHJAGAAOE> NIABHFOHBBB)
	{
		if (GNOFHLAEMOA == null)
		{
			return;
		}
		GNOFHLAEMOA.PNIJEOPHBEE();
		bool flag = NIABHFOHBBB != null && NIABHFOHBBB.Count > 0;
		GNOFHLAEMOA.KJKHOEOBEPE(flag);
		if (flag)
		{
			for (int i = 0; i < NIABHFOHBBB.Count; i++)
			{
				GEODINOACOA(NIABHFOHBBB.get_Item(i));
			}
		}
	}
}
