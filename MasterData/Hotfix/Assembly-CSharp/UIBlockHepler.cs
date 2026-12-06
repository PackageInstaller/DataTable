using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class UIBlockHepler : MonoBehaviour
{
	private GameObject LFFKCBFAAME;

	private RectTransform NMMILDIJDLE;

	private RectTransform LFJHAJBADLF;

	private Action JJKNCOLEFOO;

	private bool PKMOINEKCNC;

	public PPMBNIEFEDN gamepadCancel = PPMBNIEFEDN.Common_Cancel;

	private HIDInputBindPage HOBJGDKPKLN;

	private HIDInputActionBinding GDGBNOAGNNB;

	public HIDInputBindPage MNNNOJPJELD
	{
		get
		{
			if (HOBJGDKPKLN == null)
			{
				HOBJGDKPKLN = GetComponentInParent<HIDInputBindPage>();
			}
			return HOBJGDKPKLN;
		}
	}

	public void BLOGKOGNDJM()
	{
		if (LFFKCBFAAME != null)
		{
			RectTransform component = LFFKCBFAAME.GetComponent<RectTransform>();
			if (LFJHAJBADLF != null)
			{
				component.SetParent(LFJHAJBADLF, worldPositionStays: false);
			}
			else
			{
				component.SetParent(NMMILDIJDLE, worldPositionStays: false);
			}
			component.anchorMin = Vector3.zero;
			component.anchorMax = Vector3.one;
			component.sizeDelta = Vector2.zero;
			component.anchoredPosition = Vector2.one;
			if (NMMILDIJDLE != null)
			{
				component.parent = transform;
			}
			component.SetAsFirstSibling();
		}
	}

	public Button LCCOHDGFPLE()
	{
		return LFFKCBFAAME.GetComponent<Button>();
	}

	private void OnDisable()
	{
		ANIEKKJCACJ();
	}

	public void OnEnable()
	{
		if (PKMOINEKCNC && (NMMILDIJDLE != null || LFJHAJBADLF != null) && LFFKCBFAAME == null)
		{
			PADHCPMJFBB();
		}
	}

	private void PADHCPMJFBB()
	{
		LFFKCBFAAME = new GameObject("Blocker");
		RectTransform rectTransform = LFFKCBFAAME.AddComponent<RectTransform>();
		if (LFJHAJBADLF != null)
		{
			rectTransform.SetParent(LFJHAJBADLF, worldPositionStays: false);
		}
		else
		{
			rectTransform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		}
		rectTransform.anchorMin = Vector3.zero;
		rectTransform.anchorMax = Vector3.one;
		rectTransform.sizeDelta = Vector2.zero;
		rectTransform.anchoredPosition = Vector2.one;
		LFFKCBFAAME.AddComponent<Image>().color = Color.clear;
		Button button = LFFKCBFAAME.AddComponent<Button>();
		button.transition = Selectable.Transition.None;
		button.navigation = new Navigation
		{
			mode = Navigation.Mode.None
		};
		button.onClick.AddListener(IBJBAAOHKBP);
		PDDJGEEFGHG(button);
		LFFKCBFAAME.AddComponent<LayoutElement>().ignoreLayout = true;
		LFFKCBFAAME.AddComponent<DragBlock>();
		if (NMMILDIJDLE != null)
		{
			rectTransform.parent = transform;
		}
		rectTransform.SetAsFirstSibling();
	}

	public void ANIEKKJCACJ()
	{
		if (!(LFFKCBFAAME != null))
		{
			return;
		}
		UnityEngine.Object.Destroy(LFFKCBFAAME);
		LFFKCBFAAME = null;
		if (GDGBNOAGNNB != null)
		{
			if (GDGBNOAGNNB.BindRoot is HIDInputBindPage hIDInputBindPage)
			{
				hIDInputBindPage.LNAGMGODIAE(GDGBNOAGNNB, NJHOOKGFIDN: false);
				Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(hIDInputBindPage.RootPage, GDGBNOAGNNB, NJHOOKGFIDN: false);
				EAHFCLCHNPL.MGBABOEPEIH(GDGBNOAGNNB);
			}
			GDGBNOAGNNB = null;
		}
	}

	private void OnDestroy()
	{
		LFFKCBFAAME = null;
	}

	private void IBJBAAOHKBP()
	{
		ANIEKKJCACJ();
		if (JJKNCOLEFOO == null)
		{
			gameObject.SetActive(value: false);
		}
		else
		{
			JJKNCOLEFOO();
		}
	}

	public void MGPCJJANMAI(RectTransform NMMILDIJDLE, RectTransform LFJHAJBADLF, Action JJKNCOLEFOO = null)
	{
		this.NMMILDIJDLE = NMMILDIJDLE;
		this.LFJHAJBADLF = LFJHAJBADLF;
		this.JJKNCOLEFOO = JJKNCOLEFOO;
		PKMOINEKCNC = true;
	}

	private void PDDJGEEFGHG(Button IGFOELMFLOP)
	{
		if (MNNNOJPJELD != null && MNNNOJPJELD.RootPage != null)
		{
			if (!MNNNOJPJELD.IsInit)
			{
				MNNNOJPJELD.LPGHBBNLIFA();
			}
			GDGBNOAGNNB = EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding;
			GDGBNOAGNNB.bindingAction = KOMKEFDIANP.Click;
			GDGBNOAGNNB.uiComp = IGFOELMFLOP;
			GDGBNOAGNNB.LDEPLOLALMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel);
			GDGBNOAGNNB.hintBindMode = COJLGEKFFDO.MainLabel;
			GDGBNOAGNNB.indicator = gamepadCancel;
			MNNNOJPJELD.LNAGMGODIAE(GDGBNOAGNNB, NJHOOKGFIDN: true);
			if (MNNNOJPJELD.MMEBGEMEKAN() && MNNNOJPJELD.Status == MPHHOBGBBKB.Hooked)
			{
				Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(MNNNOJPJELD.RootPage, GDGBNOAGNNB, NJHOOKGFIDN: true);
			}
		}
	}
}
