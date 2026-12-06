using System;
using DarKov.UI;
using GF.DarKov.Guide;
using UnityEngine;

public sealed class MODBINNBGAF : OGCPIJPJHII
{
	private DarKovGuideCanvas NCJNIAKGDKG;

	private RectTransform JKGCGJEILDL;

	private RectTransform HPJJHEMGIBH;

	private bool LDNEEBGHCIH;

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

	public MODBINNBGAF()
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

	private void DICKIOHGAGJ()
	{
		DarKovGuideMaskGraphic darKovGuideMaskGraphic = ((NCJNIAKGDKG != null) ? NCJNIAKGDKG.GDICCENBCMF : null);
		if (darKovGuideMaskGraphic == null || HPJJHEMGIBH == null || !darKovGuideMaskGraphic.JHCJBHFFFIM(out var OEKBDIEELED, out var MICLJJNHJEA))
		{
			BPGFNAODIIC();
			return;
		}
		Vector2 vector = new Vector2(OEKBDIEELED.x, OEKBDIEELED.y - MICLJJNHJEA.y * 0.5f - 16f);
		Vector3 position = HPJJHEMGIBH.TransformPoint(vector);
		Vector3 vector2 = JKGCGJEILDL.parent.InverseTransformPoint(position);
		JKGCGJEILDL.pivot = new Vector2(0.5f, 1f);
		JKGCGJEILDL.localPosition = new Vector3(vector2.x, vector2.y, 0f);
	}

	private bool KGFGNPBAJLH(FHOAAHIMEKL FJOHFBDLKDH)
	{
		string text = "Assets/_UI/ES/InputKey/InputKeyRow_PC.prefab";
		try
		{
			GameObject gameObject = PBBDCHLHEGL.EOOJPPCBNLE<GameObject>(text);
			if (gameObject == null)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] key hint prefab missing path=" + text);
				return false;
			}
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, NCJNIAKGDKG.NGKDJOAJPGD, worldPositionStays: false);
			JKGCGJEILDL = gameObject2.transform as RectTransform;
			UIInputKeyRow_PC component = gameObject2.GetComponent<UIInputKeyRow_PC>();
			if (JKGCGJEILDL == null || component == null)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] key hint prefab invalid path=" + text);
				return false;
			}
			component.LOBOGPEJPIN(FJOHFBDLKDH.CLJOAHODPHN);
			BAIDDOODICC(gameObject2);
			Canvas componentInParent = JKGCGJEILDL.GetComponentInParent<Canvas>();
			Canvas canvas = ((componentInParent != null) ? componentInParent.rootCanvas : null);
			HPJJHEMGIBH = ((canvas != null) ? (canvas.transform as RectTransform) : null);
			return true;
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} key hint build failed path={1} err={2}", "[DarKovGuide]", text, arg));
			return false;
		}
	}

	private void BPGFNAODIIC()
	{
		Vector2 vector = new Vector2(0.5f, 0.32f);
		JKGCGJEILDL.anchorMin = vector;
		JKGCGJEILDL.anchorMax = vector;
		JKGCGJEILDL.pivot = new Vector2(0.5f, 0.5f);
		JKGCGJEILDL.anchoredPosition = Vector2.zero;
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
		if (LDNEEBGHCIH && !(JKGCGJEILDL == null))
		{
			DICKIOHGAGJ();
		}
	}

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		FHOAAHIMEKL fHOAAHIMEKL = FJOHFBDLKDH as FHOAAHIMEKL;
		if (LBAGFFMFJLC == null || LBAGFFMFJLC.ANHADEMGJGE == null || fHOAAHIMEKL == null || fHOAAHIMEKL.CLJOAHODPHN == null || fHOAAHIMEKL.CLJOAHODPHN.Count == 0)
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		NCJNIAKGDKG = LBAGFFMFJLC.ANHADEMGJGE;
		NCJNIAKGDKG.FPNPPHIPMGF(ECACABAAFDJ: true);
		LDNEEBGHCIH = fHOAAHIMEKL.ABHDJCLDBJB;
		if (!KGFGNPBAJLH(fHOAAHIMEKL))
		{
			LPPEMPCHCEM();
			NCJNIAKGDKG = null;
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		BPGFNAODIIC();
		if (LDNEEBGHCIH)
		{
			DICKIOHGAGJ();
		}
		AGJGCDIDOIH = EDDBFAJMELK.Finished;
		return true;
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

	private void LPPEMPCHCEM()
	{
		if (JKGCGJEILDL != null)
		{
			UnityEngine.Object.Destroy(JKGCGJEILDL.gameObject);
			JKGCGJEILDL = null;
		}
	}

	public void BNMIMODLHDJ()
	{
		LPPEMPCHCEM();
		NCJNIAKGDKG = null;
		HPJJHEMGIBH = null;
		LDNEEBGHCIH = false;
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}
}
