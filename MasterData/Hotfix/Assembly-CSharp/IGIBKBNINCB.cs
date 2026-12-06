using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;

public class IGIBKBNINCB
{
	public Transform IIOABMACGMK;

	private Text DCLHIBHKHKB;

	private UIRichText BALPIFAECBK;

	public IGIBKBNINCB(Transform IIHMKDNGOAA)
	{
		if (!(IIHMKDNGOAA == null))
		{
			IIOABMACGMK = IIHMKDNGOAA;
			DCLHIBHKHKB = IIHMKDNGOAA.Find("GrpText/Text_Name")?.GetComponent<Text>();
			Transform transform = IIHMKDNGOAA.Find("GrpDesList");
			BALPIFAECBK = ((transform != null) ? transform.GetComponentInChildren<UIRichText>(includeInactive: true) : null);
		}
	}

	public void PKBKGFGNFBL(string LOFOELMBDBM, string BFMLOLHOLPC)
	{
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = LOFOELMBDBM;
		}
		BALPIFAECBK.IPFGMDLKIFA(BFMLOLHOLPC ?? string.Empty);
	}

	public void MHEEICBDOEE()
	{
	}
}
