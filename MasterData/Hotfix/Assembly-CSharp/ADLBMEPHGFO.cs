using System;
using GF.DarKov.Guide;
using UnityEngine;

public sealed class ADLBMEPHGFO : AFEKPIAMADN
{
	private readonly OCFIBOPBMCG PMCINMLJINB = new OCFIBOPBMCG();

	private DarKovGuideCanvas NCJNIAKGDKG;

	private Action CPICDFMBJFJ;

	private bool GJIMMDJKPEE;

	private bool MJNLODMMKPA;

	private float LLIIOHLOANO;

	private float EKEOBJJLFAP;

	private bool GMIMFANJOFF;

	private bool PBNHHKPHGCM;

	public bool PLBOBPNMIIK => true;

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (PBNHHKPHGCM || CPICDFMBJFJ == null)
		{
			return;
		}
		if (MJNLODMMKPA)
		{
			LLIIOHLOANO += MDIJHOFAPFM;
			if (LLIIOHLOANO > 0.4f)
			{
				MJNLODMMKPA = false;
			}
		}
		try
		{
			IAOOLHKJEIM(MDIJHOFAPFM);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} ui click detect failed: {1}", "[DarKovGuide]", arg));
		}
	}

	public void DANNJKEKLGK()
	{
		PMCINMLJINB.GGMBBFPLMHH();
		NCJNIAKGDKG = null;
		CPICDFMBJFJ = null;
		GJIMMDJKPEE = false;
		MJNLODMMKPA = false;
		LLIIOHLOANO = 0f;
		EKEOBJJLFAP = 0f;
		GMIMFANJOFF = false;
		PBNHHKPHGCM = false;
	}

	private void IBCLOAPHBCM()
	{
		if (GJIMMDJKPEE && !MJNLODMMKPA)
		{
			MJNLODMMKPA = true;
			LLIIOHLOANO = 0f;
		}
		else
		{
			PBNHHKPHGCM = true;
			CPICDFMBJFJ?.Invoke();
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

	public bool BKKIOOPFPOI(PMIHJNFOGCN LBAGFFMFJLC, BKDLOBDLDMM FJOHFBDLKDH, Action KEGENMJFJPG)
	{
		if (!(FJOHFBDLKDH is JMAAMHALDJN jMAAMHALDJN) || LBAGFFMFJLC == null || LBAGFFMFJLC.ANHADEMGJGE == null || KEGENMJFJPG == null)
		{
			return false;
		}
		if (jMAAMHALDJN.HPJHGCMDJAB == DHOGPBPMDNP.HudElement)
		{
			PMCINMLJINB.KIOJCEMKLMO(jMAAMHALDJN.ICHMKKEHLEI);
		}
		else
		{
			PMCINMLJINB.IOHODPBFPGF(jMAAMHALDJN.GMAFDLPAJJE);
		}
		if (!PMCINMLJINB.FHIOGJLKMNK)
		{
			PMCINMLJINB.GGMBBFPLMHH();
			return false;
		}
		NCJNIAKGDKG = LBAGFFMFJLC.ANHADEMGJGE;
		CPICDFMBJFJ = KEGENMJFJPG;
		GJIMMDJKPEE = jMAAMHALDJN.HDHDCJAFGMM;
		MJNLODMMKPA = false;
		LLIIOHLOANO = 0f;
		EKEOBJJLFAP = 0f;
		GMIMFANJOFF = false;
		PBNHHKPHGCM = false;
		return true;
	}

	private void IAOOLHKJEIM(float MDIJHOFAPFM)
	{
		bool flag = ACOHOMACEJL(out var HOCCILHDMBC);
		DarKovGuideMaskGraphic darKovGuideMaskGraphic = ((NCJNIAKGDKG != null) ? NCJNIAKGDKG.GDICCENBCMF : null);
		if (darKovGuideMaskGraphic != null && darKovGuideMaskGraphic.IMGMNKDINBC)
		{
			EKEOBJJLFAP = 0f;
			if (flag && darKovGuideMaskGraphic.JJFGPJIKALF(HOCCILHDMBC, OCGOEMMKCBE(darKovGuideMaskGraphic.canvas)))
			{
				IBCLOAPHBCM();
			}
			return;
		}
		RectTransform rectTransform = PMCINMLJINB.JLMICOGNMBA(MDIJHOFAPFM);
		if (rectTransform == null || !rectTransform.gameObject.activeInHierarchy)
		{
			EKEOBJJLFAP += MDIJHOFAPFM;
			if (!GMIMFANJOFF && EKEOBJJLFAP >= 5f)
			{
				GMIMFANJOFF = true;
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] ui click target unresolved target=" + PMCINMLJINB.LOBBEKICANH() + $" waited={EKEOBJJLFAP:F1}s(本步既没有洞口热区也解析不到点击目标,该步只能等超时收场)");
			}
		}
		else
		{
			EKEOBJJLFAP = 0f;
			if (flag && RectTransformUtility.RectangleContainsScreenPoint(rectTransform, HOCCILHDMBC, OCGOEMMKCBE(rectTransform.GetComponentInParent<Canvas>())))
			{
				IBCLOAPHBCM();
			}
		}
	}

	private static bool ACOHOMACEJL(out Vector2 HOCCILHDMBC)
	{
		if (Input.GetMouseButtonDown(0))
		{
			HOCCILHDMBC = Input.mousePosition;
			return true;
		}
		int touchCount = Input.touchCount;
		for (int i = 0; i < touchCount; i++)
		{
			Touch touch = Input.GetTouch(i);
			if (touch.phase == TouchPhase.Began)
			{
				HOCCILHDMBC = touch.position;
				return true;
			}
		}
		HOCCILHDMBC = Vector2.zero;
		return false;
	}
}
