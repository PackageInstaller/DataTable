using System.Collections.Generic;
using GF.DarKov.Guide;
using UnityEngine;
using UnityEngine.UI;

public sealed class CBBNOAHHBHN : OGCPIJPJHII
{
	private sealed class MDMGMPGOCAG
	{
		public OCFIBOPBMCG CKLKMJFIKBK;

		public RectTransform KLHFEKGGHDN;

		public Image CGGDBKDMMPF;

		public RectTransform KLDHFPLHPAN;

		public Camera EBLNFKNOIGM;

		public MDMGMPGOCAG()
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
	}

	private readonly List<MDMGMPGOCAG> LLOFEGNDPPN = new List<MDMGMPGOCAG>();

	private readonly Vector3[] FCALHPLEJPK = new Vector3[4];

	private DarKovGuideCanvas NCJNIAKGDKG;

	private Camera GMAIFLJEGAP;

	private EDDBFAJMELK AGJGCDIDOIH;

	public bool FECCJGGOLLC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool PLBOBPNMIIK => true;

	public EDDBFAJMELK BFNMHCFDELN => AGJGCDIDOIH;

	private void BIJDNGKHKAP(MDMGMPGOCAG BEBJAKLBNOM, float MDIJHOFAPFM)
	{
		RectTransform rectTransform = BEBJAKLBNOM.CKLKMJFIKBK.JLMICOGNMBA(MDIJHOFAPFM);
		if (rectTransform == null || BEBJAKLBNOM.KLHFEKGGHDN == null)
		{
			if (BEBJAKLBNOM.CGGDBKDMMPF != null && BEBJAKLBNOM.CGGDBKDMMPF.enabled)
			{
				BEBJAKLBNOM.CGGDBKDMMPF.enabled = false;
			}
			return;
		}
		if ((object)BEBJAKLBNOM.KLDHFPLHPAN != rectTransform)
		{
			BEBJAKLBNOM.KLDHFPLHPAN = rectTransform;
			Canvas componentInParent = rectTransform.GetComponentInParent<Canvas>();
			BEBJAKLBNOM.EBLNFKNOIGM = ((componentInParent != null) ? componentInParent.worldCamera : null);
		}
		rectTransform.GetWorldCorners(FCALHPLEJPK);
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(BEBJAKLBNOM.EBLNFKNOIGM, FCALHPLEJPK[0]);
		Vector2 screenPoint2 = RectTransformUtility.WorldToScreenPoint(BEBJAKLBNOM.EBLNFKNOIGM, FCALHPLEJPK[2]);
		RectTransform rect = NCJNIAKGDKG.NGKDJOAJPGD;
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screenPoint, GMAIFLJEGAP, out var localPoint) && RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screenPoint2, GMAIFLJEGAP, out var localPoint2))
		{
			BEBJAKLBNOM.KLHFEKGGHDN.anchoredPosition = (localPoint + localPoint2) * 0.5f;
			BEBJAKLBNOM.KLHFEKGGHDN.sizeDelta = new Vector2(Mathf.Abs(localPoint2.x - localPoint.x), Mathf.Abs(localPoint2.y - localPoint.y));
			if (!BEBJAKLBNOM.CGGDBKDMMPF.enabled)
			{
				BEBJAKLBNOM.CGGDBKDMMPF.enabled = true;
			}
		}
	}

	public void BNMIMODLHDJ()
	{
		for (int i = 0; i < LLOFEGNDPPN.Count; i++)
		{
			Image cGGDBKDMMPF = LLOFEGNDPPN.get_Item(i).CGGDBKDMMPF;
			if (cGGDBKDMMPF != null)
			{
				Object.Destroy(cGGDBKDMMPF.gameObject);
			}
		}
		LLOFEGNDPPN.Clear();
		NCJNIAKGDKG = null;
		GMAIFLJEGAP = null;
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (AGJGCDIDOIH == EDDBFAJMELK.Finished && !(NCJNIAKGDKG == null) && !(NCJNIAKGDKG.NGKDJOAJPGD == null))
		{
			for (int i = 0; i < LLOFEGNDPPN.Count; i++)
			{
				BIJDNGKHKAP(LLOFEGNDPPN.get_Item(i), MDIJHOFAPFM);
			}
		}
	}

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		BHCBAICCGJP bHCBAICCGJP = FJOHFBDLKDH as BHCBAICCGJP;
		if (LBAGFFMFJLC == null || LBAGFFMFJLC.ANHADEMGJGE == null || bHCBAICCGJP == null || bHCBAICCGJP.EJIDJMDIPOL == null || bHCBAICCGJP.EJIDJMDIPOL.Length == 0)
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		NCJNIAKGDKG = LBAGFFMFJLC.ANHADEMGJGE;
		NCJNIAKGDKG.FPNPPHIPMGF(ECACABAAFDJ: true);
		RectTransform rectTransform = NCJNIAKGDKG.NGKDJOAJPGD;
		if (rectTransform == null)
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		Canvas componentInParent = rectTransform.GetComponentInParent<Canvas>();
		GMAIFLJEGAP = ((componentInParent != null) ? componentInParent.worldCamera : null);
		for (int i = 0; i < bHCBAICCGJP.EJIDJMDIPOL.Length; i++)
		{
			if (!string.IsNullOrEmpty(bHCBAICCGJP.EJIDJMDIPOL[i]))
			{
				Image image = CNGIIHMCKKL.BPDAEFCNHNN(rectTransform, "UiBlock" + i, OBOAPHGIHHI: true);
				image.color = Color.clear;
				image.enabled = false;
				RectTransform rectTransform2 = image.rectTransform;
				rectTransform2.anchorMin = new Vector2(0.5f, 0.5f);
				rectTransform2.anchorMax = new Vector2(0.5f, 0.5f);
				rectTransform2.pivot = new Vector2(0.5f, 0.5f);
				OCFIBOPBMCG oCFIBOPBMCG = new OCFIBOPBMCG();
				oCFIBOPBMCG.IOHODPBFPGF(bHCBAICCGJP.EJIDJMDIPOL[i]);
				LLOFEGNDPPN.Add(new MDMGMPGOCAG
				{
					CKLKMJFIKBK = oCFIBOPBMCG,
					KLHFEKGGHDN = rectTransform2,
					CGGDBKDMMPF = image
				});
			}
		}
		AGJGCDIDOIH = EDDBFAJMELK.Finished;
		return true;
	}
}
