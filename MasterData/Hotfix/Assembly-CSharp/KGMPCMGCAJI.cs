using System;
using System.Collections.Generic;
using GF.DarKov.Guide;
using UnityEngine;
using UnityEngine.EventSystems;

public sealed class KGMPCMGCAJI : AFEKPIAMADN
{
	private readonly OCFIBOPBMCG AGGPOCIIKBA = new OCFIBOPBMCG();

	private readonly OCFIBOPBMCG DLEPNHLJGJL = new OCFIBOPBMCG();

	private readonly List<RaycastResult> BPKEBPCBGNG = new List<RaycastResult>();

	private readonly Action<CCFPEKLEMFO, PointerEventData> BBENDKHMADM;

	private DarKovGuideCanvas NCJNIAKGDKG;

	private Action CPICDFMBJFJ;

	private Transform NCFLIJGDBGD;

	private Vector2 CMFHKGFPJDP;

	private bool KHIMBLOMJKF;

	private float PLNAFKMKNGA;

	private bool CJFDIONJLJH;

	private float EKEOBJJLFAP;

	private bool GMIMFANJOFF;

	private bool PBNHHKPHGCM;

	public bool PLBOBPNMIIK => true;

	public KGMPCMGCAJI()
	{
		BBENDKHMADM = APPLFKINHEA;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (PBNHHKPHGCM || CPICDFMBJFJ == null)
		{
			return;
		}
		RectTransform rectTransform = AGGPOCIIKBA.JLMICOGNMBA(MDIJHOFAPFM);
		RectTransform rectTransform2 = (KHIMBLOMJKF ? null : DLEPNHLJGJL.JLMICOGNMBA(MDIJHOFAPFM));
		if (!(rectTransform == null) && (KHIMBLOMJKF || !(rectTransform2 == null)))
		{
			EKEOBJJLFAP = 0f;
			return;
		}
		EKEOBJJLFAP += MDIJHOFAPFM;
		if (!GMIMFANJOFF && EKEOBJJLFAP >= 5f)
		{
			GMIMFANJOFF = true;
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] ui drag target unresolved start=" + AGGPOCIIKBA.LOBBEKICANH() + " end=" + (KHIMBLOMJKF ? CMFHKGFPJDP.ToString() : DLEPNHLJGJL.LOBBEKICANH()) + $" waited={EKEOBJJLFAP:F1}s(起点或终点一直解析不到,该步只能等超时收场)");
		}
	}

	private bool KEDKDBNFCJF<T>(PointerEventData IKDKPBFGCLO, ExecuteEvents.EventFunction<T> BKAAJALFCPE, bool BEHCINIDKMP) where T : IEventSystemHandler
	{
		RectTransform rectTransform = AGGPOCIIKBA.JLMICOGNMBA(0f);
		if (rectTransform == null || !rectTransform.gameObject.activeInHierarchy || EventSystem.current == null)
		{
			return false;
		}
		if (!BEHCINIDKMP)
		{
			NCFLIJGDBGD = null;
			BPKEBPCBGNG.Clear();
			EventSystem.current.RaycastAll(IKDKPBFGCLO, BPKEBPCBGNG);
			for (int i = 0; i < BPKEBPCBGNG.Count; i++)
			{
				GameObject gameObject = BPKEBPCBGNG.get_Item(i).gameObject;
				if (gameObject != null && gameObject.transform.IsChildOf(rectTransform))
				{
					NCFLIJGDBGD = gameObject.transform;
					break;
				}
			}
			BPKEBPCBGNG.Clear();
		}
		Transform transform;
		if (NCFLIJGDBGD != null && NCFLIJGDBGD.gameObject.activeInHierarchy)
		{
			transform = NCFLIJGDBGD;
		}
		else
		{
			transform = (BEHCINIDKMP ? rectTransform : null);
		}
		if (transform == null)
		{
			return false;
		}
		ExecuteEvents.ExecuteHierarchy(transform.gameObject, IKDKPBFGCLO, BKAAJALFCPE);
		return true;
	}

	public bool BKKIOOPFPOI(PMIHJNFOGCN LBAGFFMFJLC, BKDLOBDLDMM FJOHFBDLKDH, Action KEGENMJFJPG)
	{
		if (!(FJOHFBDLKDH is IGECDEKODIN iGECDEKODIN) || LBAGFFMFJLC == null || LBAGFFMFJLC.ANHADEMGJGE == null || KEGENMJFJPG == null)
		{
			return false;
		}
		AGGPOCIIKBA.IOHODPBFPGF(iGECDEKODIN.FHAPACPHMLB);
		KHIMBLOMJKF = iGECDEKODIN.CBEEGPPJJMG;
		CMFHKGFPJDP = iGECDEKODIN.CHIBGILIDDM;
		if (!KHIMBLOMJKF)
		{
			DLEPNHLJGJL.IOHODPBFPGF(iGECDEKODIN.OGMNENKPKHA);
		}
		if (!AGGPOCIIKBA.FHIOGJLKMNK || (!KHIMBLOMJKF && !DLEPNHLJGJL.FHIOGJLKMNK))
		{
			AGGPOCIIKBA.GGMBBFPLMHH();
			DLEPNHLJGJL.GGMBBFPLMHH();
			return false;
		}
		PLNAFKMKNGA = (iGECDEKODIN.PCAFIBMKILI ? iGECDEKODIN.GJAGFNAKIOD : 80f);
		NCJNIAKGDKG = LBAGFFMFJLC.ANHADEMGJGE;
		NCJNIAKGDKG.FGAOHEKFFOO(BBENDKHMADM);
		CPICDFMBJFJ = KEGENMJFJPG;
		CJFDIONJLJH = false;
		EKEOBJJLFAP = 0f;
		GMIMFANJOFF = false;
		PBNHHKPHGCM = false;
		return true;
	}

	private void APPLFKINHEA(CCFPEKLEMFO GEGHENLENEF, PointerEventData IKDKPBFGCLO)
	{
		if (PBNHHKPHGCM || CPICDFMBJFJ == null || IKDKPBFGCLO == null)
		{
			return;
		}
		try
		{
			CINCEPAENNM(GEGHENLENEF, IKDKPBFGCLO);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} ui drag handle failed phase={1}: {2}", "[DarKovGuide]", GEGHENLENEF, arg));
		}
	}

	private static Camera OCGOEMMKCBE(Canvas JAOOCHFJHGJ)
	{
		if (JAOOCHFJHGJ == null || JAOOCHFJHGJ.renderMode == RenderMode.ScreenSpaceOverlay)
		{
			return null;
		}
		return JAOOCHFJHGJ.worldCamera;
	}

	private void CINCEPAENNM(CCFPEKLEMFO GEGHENLENEF, PointerEventData IKDKPBFGCLO)
	{
		switch (GEGHENLENEF)
		{
		case CCFPEKLEMFO.Down:
			KEDKDBNFCJF(IKDKPBFGCLO, ExecuteEvents.pointerDownHandler, BEHCINIDKMP: false);
			break;
		case CCFPEKLEMFO.Up:
			KEDKDBNFCJF(IKDKPBFGCLO, ExecuteEvents.pointerUpHandler, BEHCINIDKMP: true);
			break;
		case CCFPEKLEMFO.BeginDrag:
			CJFDIONJLJH = KEDKDBNFCJF(IKDKPBFGCLO, ExecuteEvents.beginDragHandler, BEHCINIDKMP: false);
			break;
		case CCFPEKLEMFO.Drag:
			if (CJFDIONJLJH)
			{
				KEDKDBNFCJF(IKDKPBFGCLO, ExecuteEvents.dragHandler, BEHCINIDKMP: true);
			}
			break;
		case CCFPEKLEMFO.EndDrag:
			if (CJFDIONJLJH)
			{
				CJFDIONJLJH = false;
				KEDKDBNFCJF(IKDKPBFGCLO, ExecuteEvents.endDragHandler, BEHCINIDKMP: true);
				if (KGCMHJIIGOI(IKDKPBFGCLO.position))
				{
					PBNHHKPHGCM = true;
					CPICDFMBJFJ?.Invoke();
				}
			}
			break;
		}
	}

	public void DANNJKEKLGK()
	{
		if (NCJNIAKGDKG != null)
		{
			NCJNIAKGDKG.MAOICOIFFCL(BBENDKHMADM);
		}
		AGGPOCIIKBA.GGMBBFPLMHH();
		DLEPNHLJGJL.GGMBBFPLMHH();
		BPKEBPCBGNG.Clear();
		NCFLIJGDBGD = null;
		NCJNIAKGDKG = null;
		CPICDFMBJFJ = null;
		KHIMBLOMJKF = false;
		CMFHKGFPJDP = Vector2.zero;
		PLNAFKMKNGA = 0f;
		CJFDIONJLJH = false;
		EKEOBJJLFAP = 0f;
		GMIMFANJOFF = false;
		PBNHHKPHGCM = false;
	}

	private bool KGCMHJIIGOI(Vector2 HOCCILHDMBC)
	{
		if (KHIMBLOMJKF)
		{
			return Vector2.Distance(HOCCILHDMBC, CMFHKGFPJDP) <= PLNAFKMKNGA;
		}
		RectTransform rectTransform = DLEPNHLJGJL.JLMICOGNMBA(0f);
		if (rectTransform == null || !rectTransform.gameObject.activeInHierarchy)
		{
			return false;
		}
		Camera cam = OCGOEMMKCBE(rectTransform.GetComponentInParent<Canvas>());
		if (RectTransformUtility.RectangleContainsScreenPoint(rectTransform, HOCCILHDMBC, cam))
		{
			return true;
		}
		Vector2 b = RectTransformUtility.WorldToScreenPoint(cam, rectTransform.TransformPoint(rectTransform.rect.center));
		return Vector2.Distance(HOCCILHDMBC, b) <= PLNAFKMKNGA;
	}
}
