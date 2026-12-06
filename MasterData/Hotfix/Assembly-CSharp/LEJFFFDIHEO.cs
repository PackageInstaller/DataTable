using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LEJFFFDIHEO
{
	[CompilerGenerated]
	private sealed class CABHIIMMDKC
	{
		public Action action;

		public CABHIIMMDKC()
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

		internal void NOJGPDEAMNL()
		{
			if (!UIScrollArea.JGBKMHANILI())
			{
				action();
			}
		}
	}

	public readonly GameObject AMGEEMKONGM;

	public readonly RectTransform KLHFEKGGHDN;

	public readonly Image CGGDBKDMMPF;

	public readonly TextMeshProUGUI ODABMLGKIBL;

	internal float HBGMFPIEBEO;

	internal float EIDIBPDDAPG;

	internal bool PCBMJIADLBH;

	internal bool NJDJJBBAIAM;

	internal LEJFFFDIHEO GBOIIGCIENC;

	internal LEJFFFDIHEO JBLBDHAHGEC;

	public float AJEJFOILEOG(float JANPGDKKKIN)
	{
		if (ODABMLGKIBL == null || string.IsNullOrEmpty(ODABMLGKIBL.text))
		{
			return 32f;
		}
		string text = ODABMLGKIBL.text;
		float num = 4f;
		for (int i = 0; i < text.Length; i++)
		{
			num += (KMCHOMHFLLH(text.get_Chars(i)) ? JANPGDKKKIN : (JANPGDKKKIN * 0.62f));
		}
		return Mathf.Max(num, 32f);
	}

	public LEJFFFDIHEO KOIAPPBENEP()
	{
		PCBMJIADLBH = true;
		JBBOHAIBAIC();
		return this;
	}

	internal LEJFFFDIHEO(string LOFOELMBDBM, RectTransform NMMILDIJDLE, bool FOILLLMNMHF, bool BBPHIDJDMJC)
	{
		AMGEEMKONGM = new GameObject(LOFOELMBDBM, typeof(RectTransform));
		AMGEEMKONGM.layer = NMMILDIJDLE.gameObject.layer;
		KLHFEKGGHDN = (RectTransform)AMGEEMKONGM.transform;
		KLHFEKGGHDN.SetParent(NMMILDIJDLE, worldPositionStays: false);
		KLHFEKGGHDN.anchorMin = (KLHFEKGGHDN.anchorMax = new Vector2(0f, 1f));
		KLHFEKGGHDN.pivot = new Vector2(0f, 1f);
		if (FOILLLMNMHF)
		{
			CGGDBKDMMPF = AMGEEMKONGM.AddComponent<Image>();
		}
		if (BBPHIDJDMJC)
		{
			ODABMLGKIBL = AMGEEMKONGM.AddComponent<TextMeshProUGUI>();
			LLHKMIBMNEK.KHHAIAPMDAF(ODABMLGKIBL);
			ODABMLGKIBL.raycastTarget = false;
			ODABMLGKIBL.richText = true;
			ODABMLGKIBL.color = GFHFGNBNGKC.ODABMLGKIBL;
		}
	}

	private static bool KMCHOMHFLLH(char EPCMFJADIGC)
	{
		if ((EPCMFJADIGC < 'ᄀ' || EPCMFJADIGC > 'ᅟ') && (EPCMFJADIGC < '⺀' || EPCMFJADIGC > '\ua4cf') && (EPCMFJADIGC < '가' || EPCMFJADIGC > '힣') && (EPCMFJADIGC < '豈' || EPCMFJADIGC > '\ufaff') && (EPCMFJADIGC < '︰' || EPCMFJADIGC > '\ufe6f') && (EPCMFJADIGC < '\uff00' || EPCMFJADIGC > '｠'))
		{
			if (EPCMFJADIGC >= '￠')
			{
				return EPCMFJADIGC <= '￦';
			}
			return false;
		}
		return true;
	}

	public LEJFFFDIHEO LFOBCGNGCPB(Action EKKHGACDHMG)
	{
		CABHIIMMDKC CS_0024_003C_003E8__locals3 = new CABHIIMMDKC();
		CS_0024_003C_003E8__locals3.action = EKKHGACDHMG;
		Button button = AMGEEMKONGM.GetComponent<Button>();
		if (button == null)
		{
			button = AMGEEMKONGM.AddComponent<Button>();
			button.targetGraphic = CGGDBKDMMPF;
			button.transition = Selectable.Transition.ColorTint;
			button.colors = new ColorBlock
			{
				normalColor = Color.white,
				highlightedColor = new Color(1.18f, 1.18f, 1.18f, 1f),
				pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f),
				selectedColor = Color.white,
				disabledColor = new Color(1f, 1f, 1f, 0.35f),
				colorMultiplier = 1f,
				fadeDuration = 0.08f
			};
		}
		button.onClick.RemoveAllListeners();
		if (CS_0024_003C_003E8__locals3.action != null)
		{
			button.onClick.AddListener(() =>
			{
				if (!UIScrollArea.JGBKMHANILI())
				{
					CS_0024_003C_003E8__locals3.action();
				}
			});
		}
		return this;
	}

	public LEJFFFDIHEO MFHFBJCJIML(bool BMOHPPJLGFH)
	{
		if (BMOHPPJLGFH)
		{
			return PKOLECOIGEK(GFHFGNBNGKC.EGMKEHBDOOF, GFHFGNBNGKC.EGMKEHBDOOF, 5, 0);
		}
		return PKOLECOIGEK(GFHFGNBNGKC.HFMCDDPKIHL, GFHFGNBNGKC.CDMJDHGJKLE, 5, 1);
	}

	public LEJFFFDIHEO CLMHKIKNFKA(bool ECACABAAFDJ)
	{
		AMGEEMKONGM.SetActive(ECACABAAFDJ);
		return this;
	}

	public LEJFFFDIHEO MEGBENKDIPG(string IMBDBDFDNLH, int JANPGDKKKIN, Color DEMILDDLMBN, TextAlignmentOptions AFFHHDKCOLM)
	{
		if (ODABMLGKIBL == null)
		{
			return this;
		}
		ODABMLGKIBL.text = IMBDBDFDNLH ?? string.Empty;
		ODABMLGKIBL.fontSize = JANPGDKKKIN;
		ODABMLGKIBL.color = DEMILDDLMBN;
		ODABMLGKIBL.alignment = AFFHHDKCOLM;
		ODABMLGKIBL.enableWordWrapping = false;
		ODABMLGKIBL.overflowMode = TextOverflowModes.Ellipsis;
		return this;
	}

	public LEJFFFDIHEO CNKNDIFCNKF()
	{
		KLHFEKGGHDN.anchorMin = Vector2.zero;
		KLHFEKGGHDN.anchorMax = Vector2.one;
		KLHFEKGGHDN.pivot = new Vector2(0.5f, 0.5f);
		KLHFEKGGHDN.offsetMin = Vector2.zero;
		KLHFEKGGHDN.offsetMax = Vector2.zero;
		return this;
	}

	public LEJFFFDIHEO CJPHHKEFHFE(Sprite IFECOKPIPNB)
	{
		if (JBLBDHAHGEC != null && JBLBDHAHGEC.CGGDBKDMMPF != null)
		{
			JBLBDHAHGEC.CGGDBKDMMPF.sprite = IFECOKPIPNB;
			JBLBDHAHGEC.CGGDBKDMMPF.enabled = IFECOKPIPNB != null;
		}
		return this;
	}

	public LEJFFFDIHEO CNOKAGBIJKI(string IMBDBDFDNLH)
	{
		if (GBOIIGCIENC != null && GBOIIGCIENC.ODABMLGKIBL != null)
		{
			GBOIIGCIENC.ODABMLGKIBL.text = IMBDBDFDNLH ?? string.Empty;
		}
		return this;
	}

	public LEJFFFDIHEO FHOHKHLGAMM(float FGCMPAFPBJP, float KLCPEBDGJAM)
	{
		if (FGCMPAFPBJP > 0f)
		{
			HBGMFPIEBEO = FGCMPAFPBJP;
			PCBMJIADLBH = true;
		}
		if (KLCPEBDGJAM > 0f)
		{
			EIDIBPDDAPG = KLCPEBDGJAM;
			NJDJJBBAIAM = true;
		}
		JBBOHAIBAIC();
		return this;
	}

	internal void JBBOHAIBAIC()
	{
		KLHFEKGGHDN.sizeDelta = new Vector2(HBGMFPIEBEO, EIDIBPDDAPG);
	}

	public LEJFFFDIHEO PKOLECOIGEK(Color IPPLJAEKFGE, Color EICEKGEDHDH, int KKLLNAOJDIL, int JFNOPJALJEH)
	{
		if (CGGDBKDMMPF == null)
		{
			return this;
		}
		CGGDBKDMMPF.sprite = ABLHLILHKPO.GAGGMDLIAHO(KKLLNAOJDIL, JFNOPJALJEH, IPPLJAEKFGE, EICEKGEDHDH);
		CGGDBKDMMPF.type = Image.Type.Sliced;
		CGGDBKDMMPF.color = Color.white;
		return this;
	}
}
