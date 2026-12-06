using System;
using GF.DarKov.Guide;
using UnityEngine;

public sealed class EBGCCFONJFI : OGCPIJPJHII
{
	private readonly OCFIBOPBMCG KBFDMCMPEGD = new OCFIBOPBMCG();

	private readonly OCFIBOPBMCG NJBKEGHFNFN = new OCFIBOPBMCG();

	private DarKovGuideCanvas NCJNIAKGDKG;

	private RectTransform OLNPHCIEGIL;

	private CanvasGroup PHAKGMMNIGP;

	private RectTransform FFGOONKPOJE;

	private RectTransform FEJALODFLOB;

	private RectTransform HNPEIBONNJA;

	private RectTransform EMJGEGBIJPA;

	private float LEGECIFCCEN;

	private float FCBAGACLLON;

	private float APMIMDDJENN;

	private bool MDHKHJMLLIM;

	private float EKEOBJJLFAP;

	private bool GMIMFANJOFF;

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

	private RectTransform KDDCCEDOJCN(string IDCDGIOHPGO, Vector2 MOMKFFADDKH)
	{
		RectTransform rectTransform = FFGOONKPOJE.Find(IDCDGIOHPGO) as RectTransform;
		if (rectTransform == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] drag hint line node missing name=" + IDCDGIOHPGO);
			return null;
		}
		rectTransform.anchorMin = FFGOONKPOJE.pivot;
		rectTransform.anchorMax = FFGOONKPOJE.pivot;
		rectTransform.pivot = MOMKFFADDKH;
		rectTransform.anchoredPosition = Vector2.zero;
		return rectTransform;
	}

	private void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (MDHKHJMLLIM != KGLHBNLBMMA)
		{
			MDHKHJMLLIM = KGLHBNLBMMA;
			if (OLNPHCIEGIL != null)
			{
				OLNPHCIEGIL.gameObject.SetActive(KGLHBNLBMMA);
			}
			if (FFGOONKPOJE != null)
			{
				FFGOONKPOJE.gameObject.SetActive(KGLHBNLBMMA);
			}
		}
	}

	private bool CCLPKAADLAA(OCFIBOPBMCG APLIDBADNJG, float MDIJHOFAPFM, out Vector2 AMKCLACEABL)
	{
		AMKCLACEABL = Vector2.zero;
		RectTransform rectTransform = APLIDBADNJG.JLMICOGNMBA(MDIJHOFAPFM);
		if (rectTransform == null || !rectTransform.gameObject.activeInHierarchy)
		{
			return false;
		}
		RectTransform rectTransform2 = ((NCJNIAKGDKG != null) ? NCJNIAKGDKG.NGKDJOAJPGD : null);
		if (rectTransform2 == null)
		{
			return false;
		}
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(OCGOEMMKCBE(rectTransform.GetComponentInParent<Canvas>()), rectTransform.TransformPoint(rectTransform.rect.center));
		Camera cam = OCGOEMMKCBE(rectTransform2.GetComponentInParent<Canvas>());
		return RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform2, screenPoint, cam, out AMKCLACEABL);
	}

	private unsafe static void BAIDDOODICC(GameObject BJNGHCLFJAL)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and F8
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000e: Stack underflow*/ <= /*Error near IL_000e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((object[])/*Error near IL_000f: Stack underflow*/)[/*Error near IL_000f: Stack underflow*/] = (object)/*Error near IL_000f: Stack underflow*/;
				if ((double)/*Error near IL_001a: Stack underflow*/ > 6.346577686247612E-67)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001c: Stack underflow*/ == /*Error near IL_001c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001f: Stack underflow*/ > /*Error near IL_001d: Stack underflow*// /*Error near IL_001d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
			}
			if (/*Error near IL_0024: Stack underflow*/ > /*Error near IL_0024: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0026: Stack underflow*/ > /*Error near IL_0026: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}
		_003F val = /*Error near IL_0028: Stack underflow*/% checked((ushort)/*Error near IL_0027: Stack underflow*/);
		/*OpCode not supported: DebugBreak*/;
		checked
		{
			_ = /*Error near IL_002a: Stack underflow*/+ val;
			_ = 3;
			/*Error: End of method reached without returning.*/;
		}
	}

	private RectTransform EDIAMFIJPJE(string CFJOPLKBKLE)
	{
		string text = "Assets/_UI" + CFJOPLKBKLE;
		try
		{
			GameObject gameObject = PBBDCHLHEGL.EOOJPPCBNLE<GameObject>(text);
			if (gameObject == null)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] drag hint prefab missing path=" + text);
				return null;
			}
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, NCJNIAKGDKG.NGKDJOAJPGD, worldPositionStays: false);
			RectTransform rectTransform = gameObject2.transform as RectTransform;
			if (rectTransform == null)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] drag hint prefab invalid path=" + text);
				UnityEngine.Object.Destroy(gameObject2);
				return null;
			}
			BAIDDOODICC(gameObject2);
			return rectTransform;
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} drag hint build failed path={1} err={2}", "[DarKovGuide]", text, arg));
			return null;
		}
	}

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		GGPDMFGMOMK gGPDMFGMOMK = FJOHFBDLKDH as GGPDMFGMOMK;
		if (LBAGFFMFJLC == null || LBAGFFMFJLC.ANHADEMGJGE == null || gGPDMFGMOMK == null || string.IsNullOrEmpty(gGPDMFGMOMK.HNACIJOABPH) || string.IsNullOrEmpty(gGPDMFGMOMK.JDAAEGFCDOH))
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		NCJNIAKGDKG = LBAGFFMFJLC.ANHADEMGJGE;
		NCJNIAKGDKG.FPNPPHIPMGF(ECACABAAFDJ: true);
		KBFDMCMPEGD.IOHODPBFPGF(gGPDMFGMOMK.HNACIJOABPH);
		NJBKEGHFNFN.IOHODPBFPGF(gGPDMFGMOMK.JDAAEGFCDOH);
		FCBAGACLLON = ((gGPDMFGMOMK.LBNDPKHHDFK && gGPDMFGMOMK.LFDALDGJFHF > 0f) ? gGPDMFGMOMK.LFDALDGJFHF : 1.2f);
		APMIMDDJENN = 0f;
		EKEOBJJLFAP = 0f;
		GMIMFANJOFF = false;
		if (!BJOBMLCGEKF())
		{
			KAHDPAGDBEO();
			KBFDMCMPEGD.GGMBBFPLMHH();
			NJBKEGHFNFN.GGMBBFPLMHH();
			NCJNIAKGDKG = null;
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		MDHKHJMLLIM = true;
		FCHGPGONDMM(KGLHBNLBMMA: false);
		AGJGCDIDOIH = EDDBFAJMELK.Finished;
		return true;
	}

	private bool BJOBMLCGEKF()
	{
		FFGOONKPOJE = EDIAMFIJPJE("/Combat/TutorialGuide/UIGuideDragLineDot.prefab");
		OLNPHCIEGIL = EDIAMFIJPJE("/Combat/TutorialGuide/UIGuideDragHand.prefab");
		if (FFGOONKPOJE == null || OLNPHCIEGIL == null)
		{
			return false;
		}
		PHAKGMMNIGP = OLNPHCIEGIL.PLEEIGGKEIJ<CanvasGroup>();
		LEGECIFCCEN = FFGOONKPOJE.sizeDelta.y;
		FEJALODFLOB = KDDCCEDOJCN("DragLine", new Vector2(0f, 0.5f));
		HNPEIBONNJA = KDDCCEDOJCN("DragDot1", new Vector2(0.5f, 0.5f));
		EMJGEGBIJPA = KDDCCEDOJCN("DragDot2", new Vector2(0.5f, 0.5f));
		OLNPHCIEGIL.localScale = Vector3.one * 0.35f;
		if (FEJALODFLOB != null && HNPEIBONNJA != null)
		{
			return EMJGEGBIJPA != null;
		}
		return false;
	}

	private void HBNDIGHJOHA()
	{
		if (!(PHAKGMMNIGP == null))
		{
			float num = 0.3f;
			if (num <= 0f)
			{
				PHAKGMMNIGP.alpha = 1f;
				return;
			}
			float a = APMIMDDJENN / num;
			float b = (FCBAGACLLON - APMIMDDJENN) / num;
			PHAKGMMNIGP.alpha = Mathf.Clamp01(Mathf.Min(a, b));
		}
	}

	public void BNMIMODLHDJ()
	{
		KAHDPAGDBEO();
		KBFDMCMPEGD.GGMBBFPLMHH();
		NJBKEGHFNFN.GGMBBFPLMHH();
		NCJNIAKGDKG = null;
		MDHKHJMLLIM = false;
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}

	private void KAHDPAGDBEO()
	{
		if (OLNPHCIEGIL != null)
		{
			UnityEngine.Object.Destroy(OLNPHCIEGIL.gameObject);
			OLNPHCIEGIL = null;
		}
		if (FFGOONKPOJE != null)
		{
			UnityEngine.Object.Destroy(FFGOONKPOJE.gameObject);
			FFGOONKPOJE = null;
		}
		PHAKGMMNIGP = null;
		FEJALODFLOB = null;
		HNPEIBONNJA = null;
		EMJGEGBIJPA = null;
	}

	private static Camera OCGOEMMKCBE(Canvas JAOOCHFJHGJ)
	{
		if (JAOOCHFJHGJ == null || JAOOCHFJHGJ.renderMode == RenderMode.ScreenSpaceOverlay)
		{
			return null;
		}
		return JAOOCHFJHGJ.worldCamera;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (OLNPHCIEGIL == null || FFGOONKPOJE == null)
		{
			return;
		}
		bool flag = CCLPKAADLAA(KBFDMCMPEGD, MDIJHOFAPFM, out var AMKCLACEABL);
		bool flag2 = CCLPKAADLAA(NJBKEGHFNFN, MDIJHOFAPFM, out var AMKCLACEABL2);
		if (!flag || !flag2)
		{
			FCHGPGONDMM(KGLHBNLBMMA: false);
			EKEOBJJLFAP += MDIJHOFAPFM;
			if (!GMIMFANJOFF && EKEOBJJLFAP >= 5f)
			{
				GMIMFANJOFF = true;
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] drag hint endpoint unresolved from=" + (flag ? "ok" : KBFDMCMPEGD.LOBBEKICANH()) + " to=" + (flag2 ? "ok" : NJBKEGHFNFN.LOBBEKICANH()) + $" waited={EKEOBJJLFAP:F1}s(手指演示画不出来,该步只剩文本)");
			}
			return;
		}
		EKEOBJJLFAP = 0f;
		FCHGPGONDMM(KGLHBNLBMMA: true);
		APMIMDDJENN += MDIJHOFAPFM;
		while (APMIMDDJENN >= FCBAGACLLON)
		{
			APMIMDDJENN -= FCBAGACLLON;
		}
		Vector2 vector = Vector2.Lerp(AMKCLACEABL, AMKCLACEABL2, APMIMDDJENN / FCBAGACLLON);
		OLNPHCIEGIL.localPosition = new Vector3(vector.x, vector.y, 0f);
		HBNDIGHJOHA();
		Vector2 vector2 = AMKCLACEABL2 - AMKCLACEABL;
		FFGOONKPOJE.localPosition = new Vector3(AMKCLACEABL.x, AMKCLACEABL.y, 0f);
		FFGOONKPOJE.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(vector2.y, vector2.x) * 57.29578f);
		FEJALODFLOB.sizeDelta = new Vector2((vector - AMKCLACEABL).magnitude, LEGECIFCCEN);
		EMJGEGBIJPA.anchoredPosition = new Vector2(vector2.magnitude, 0f);
	}
}
