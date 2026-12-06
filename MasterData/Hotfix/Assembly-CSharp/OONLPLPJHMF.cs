using UnityEngine;
using UnityEngine.UI;

public class OONLPLPJHMF
{
	public GameObject DNGMPHCIJAM;

	private RectTransform CCLGGJGMFPJ;

	private CanvasGroup BBIOOMDFPIA;

	private Selectable GMKFHGDMGDK;

	public object DMLAAAJAFLL;

	public RectTransform AJCPPGBMDJO
	{
		get
		{
			if (CCLGGJGMFPJ == null && DNGMPHCIJAM != null)
			{
				CCLGGJGMFPJ = DNGMPHCIJAM.GetComponent<RectTransform>();
			}
			return CCLGGJGMFPJ;
		}
	}

	public CanvasGroup DOBGCNIGHBB
	{
		get
		{
			if (BBIOOMDFPIA == null && DNGMPHCIJAM != null)
			{
				BBIOOMDFPIA = DNGMPHCIJAM.GetComponent<CanvasGroup>();
			}
			return BBIOOMDFPIA;
		}
	}

	public Selectable MMMFCJKPJBP
	{
		get
		{
			if (GMKFHGDMGDK == null && DNGMPHCIJAM != null)
			{
				GMKFHGDMGDK = DNGMPHCIJAM.GetComponent<Selectable>();
			}
			return GMKFHGDMGDK;
		}
	}

	public void PHHLGNJIOGB(RectTransform FAGMGGJEEDO)
	{
		RectTransform rectTransform = AJCPPGBMDJO;
		if (rectTransform != null)
		{
			rectTransform.anchorMin = FAGMGGJEEDO.anchorMin;
			rectTransform.anchorMax = FAGMGGJEEDO.anchorMax;
			rectTransform.anchoredPosition = FAGMGGJEEDO.anchoredPosition;
			rectTransform.sizeDelta = FAGMGGJEEDO.sizeDelta;
			rectTransform.localPosition = FAGMGGJEEDO.localPosition;
		}
	}

	public void EHLKCHNKAHG(float KLCPEBDGJAM)
	{
		if (AJCPPGBMDJO != null)
		{
			Vector2 sizeDelta = AJCPPGBMDJO.sizeDelta;
			sizeDelta.y = KLCPEBDGJAM;
			AJCPPGBMDJO.sizeDelta = sizeDelta;
		}
	}

	public void INCHCPJLNJL(float FGCMPAFPBJP)
	{
		if (AJCPPGBMDJO != null)
		{
			Vector2 sizeDelta = AJCPPGBMDJO.sizeDelta;
			sizeDelta.x = FGCMPAFPBJP;
			AJCPPGBMDJO.sizeDelta = sizeDelta;
		}
	}

	public OONLPLPJHMF()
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

	public void NCNGGGHMJDN(bool NMBFAHLNFFF)
	{
		if ((bool)MMMFCJKPJBP)
		{
			Navigation navigation = MMMFCJKPJBP.navigation;
			navigation.mode = (NMBFAHLNFFF ? Navigation.Mode.Automatic : Navigation.Mode.None);
			MMMFCJKPJBP.navigation = navigation;
		}
	}
}
