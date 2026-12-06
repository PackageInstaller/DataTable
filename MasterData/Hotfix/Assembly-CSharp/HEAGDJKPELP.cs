using UnityEngine;

public class HEAGDJKPELP : LMGHDNDMFCE
{
	private RectTransform IIHMKDNGOAA;

	private float CLCIJNPGAIB => IIHMKDNGOAA.sizeDelta.x;

	private float LGOFMLLGDFG => IIHMKDNGOAA.sizeDelta.y;

	private void CGNMOHGHBEK()
	{
		if (IIHMKDNGOAA != null)
		{
			Object.Destroy(IIHMKDNGOAA.gameObject);
			IIHMKDNGOAA = null;
		}
	}

	void LMGHDNDMFCE.OONPKLNIDAK()
	{
		//ILSpy generated this explicit interface implementation from .override directive in CGNMOHGHBEK
		this.CGNMOHGHBEK();
	}

	private void DPKHIMHMOGN(FGANGLLJFLN AGFOOEIJDHF, Rect ODKMBEEDKME)
	{
		if (IIHMKDNGOAA != null)
		{
			IIHMKDNGOAA.anchoredPosition = new Vector2(ODKMBEEDKME.x, 0f - ODKMBEEDKME.y);
		}
	}

	void LMGHDNDMFCE.AANPNBJLCBI(FGANGLLJFLN AGFOOEIJDHF, Rect ODKMBEEDKME)
	{
		//ILSpy generated this explicit interface implementation from .override directive in DPKHIMHMOGN
		this.DPKHIMHMOGN(AGFOOEIJDHF, ODKMBEEDKME);
	}

	public HEAGDJKPELP(RectTransform IIHMKDNGOAA)
	{
		this.IIHMKDNGOAA = IIHMKDNGOAA;
		IIHMKDNGOAA.pivot = new Vector2(0f, 1f);
		IIHMKDNGOAA.anchorMin = new Vector2(0f, 1f);
		IIHMKDNGOAA.anchorMax = new Vector2(0f, 1f);
		this.IIHMKDNGOAA.gameObject.SetActive(value: true);
	}
}
