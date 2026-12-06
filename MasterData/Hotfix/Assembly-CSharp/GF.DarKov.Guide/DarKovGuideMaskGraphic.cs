using UnityEngine;
using UnityEngine.UI;

namespace GF.DarKov.Guide;

public sealed class DarKovGuideMaskGraphic : Image
{
	private static readonly int FJMEHBPAONB = Shader.PropertyToID("_Center");

	private static readonly int JNMBICHAIMC = Shader.PropertyToID("_Width");

	private static readonly int GAJOKKMONKB = Shader.PropertyToID("_Height");

	private static readonly int PIJOPMPFBIB = Shader.PropertyToID("_IsOval");

	private Material EOFDOKHCIPK;

	private Vector2 PLFBPNMAMAI = new Vector2(-100000f, -100000f);

	private float FALDFIJFFLH = 2f;

	private float GMGMPMFCHJC = 2f;

	private bool FCFGJGFNCEB;

	private bool EIDIOCCHLGI;

	private bool ECOEGBGICLF;

	public bool IMGMNKDINBC => EIDIOCCHLGI;

	public bool AOGCIABPIKF => ECOEGBGICLF;

	private RectTransform PHFJKDLICIE()
	{
		Canvas canvas = base.canvas;
		if (canvas == null)
		{
			return base.rectTransform;
		}
		Canvas rootCanvas = canvas.rootCanvas;
		if (rootCanvas == null)
		{
			return base.rectTransform;
		}
		RectTransform rectTransform = rootCanvas.transform as RectTransform;
		if (rectTransform == null)
		{
			return base.rectTransform;
		}
		return rectTransform;
	}

	public bool JJFGPJIKALF(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		if (!EIDIOCCHLGI)
		{
			return false;
		}
		if (!HIHGCBHBJGH(HOCCILHDMBC, PKONBMECNDM, out var AMKCLACEABL))
		{
			return false;
		}
		return GCJJPLKIMDC(AMKCLACEABL);
	}

	public bool HIHGCBHBJGH(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out Vector2 AMKCLACEABL)
	{
		AMKCLACEABL = Vector2.zero;
		RectTransform rectTransform = PHFJKDLICIE();
		if (rectTransform == null)
		{
			return false;
		}
		return RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, HOCCILHDMBC, PKONBMECNDM, out AMKCLACEABL);
	}

	public void MIPBIMDNGOK(Material GIHFLCGMCLG)
	{
		if ((object)EOFDOKHCIPK != GIHFLCGMCLG)
		{
			EOFDOKHCIPK = GIHFLCGMCLG;
			material = GIHFLCGMCLG;
			ABDFNKDCCKK();
		}
	}

	public override bool IsRaycastLocationValid(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		if (!base.IsRaycastLocationValid(HOCCILHDMBC, PKONBMECNDM))
		{
			return false;
		}
		if (!EIDIOCCHLGI || !ECOEGBGICLF)
		{
			return true;
		}
		if (!HIHGCBHBJGH(HOCCILHDMBC, PKONBMECNDM, out var AMKCLACEABL))
		{
			return true;
		}
		return !GCJJPLKIMDC(AMKCLACEABL);
	}

	public void JHMAFMOFLIJ()
	{
		EIDIOCCHLGI = false;
		ECOEGBGICLF = false;
		FCFGJGFNCEB = false;
		PLFBPNMAMAI = new Vector2(-100000f, -100000f);
		FALDFIJFFLH = 2f;
		GMGMPMFCHJC = 2f;
		ABDFNKDCCKK();
	}

	public void FGKCKKDLHIC(in DGHCNMBKEDF JKDPOBFJOMH)
	{
		if (!JKDPOBFJOMH.CLMHKIKNFKA)
		{
			JHMAFMOFLIJ();
			return;
		}
		float num = Mathf.Max(JKDPOBFJOMH.HBGMFPIEBEO, 2f);
		float num2 = Mathf.Max(JKDPOBFJOMH.EIDIBPDDAPG, 2f);
		ECOEGBGICLF = JKDPOBFJOMH.ONFJAIKAFNB;
		if (!EIDIOCCHLGI || FCFGJGFNCEB != JKDPOBFJOMH.DOIHBEDFAOC || !(PLFBPNMAMAI == JKDPOBFJOMH.LLNFIDOBHCG) || !Mathf.Approximately(FALDFIJFFLH, num) || !Mathf.Approximately(GMGMPMFCHJC, num2))
		{
			EIDIOCCHLGI = true;
			PLFBPNMAMAI = JKDPOBFJOMH.LLNFIDOBHCG;
			FALDFIJFFLH = num;
			GMGMPMFCHJC = num2;
			FCFGJGFNCEB = JKDPOBFJOMH.DOIHBEDFAOC;
			ABDFNKDCCKK();
		}
	}

	private void ABDFNKDCCKK()
	{
		if (!(EOFDOKHCIPK == null))
		{
			EOFDOKHCIPK.SetVector(FJMEHBPAONB, new Vector4(PLFBPNMAMAI.x, PLFBPNMAMAI.y, 0f, 0f));
			EOFDOKHCIPK.SetFloat(JNMBICHAIMC, FALDFIJFFLH);
			EOFDOKHCIPK.SetFloat(GAJOKKMONKB, GMGMPMFCHJC);
			EOFDOKHCIPK.SetFloat(PIJOPMPFBIB, FCFGJGFNCEB ? 1f : 0f);
		}
	}

	private bool GCJJPLKIMDC(Vector2 AMKCLACEABL)
	{
		if (FALDFIJFFLH <= 0f || GMGMPMFCHJC <= 0f)
		{
			return false;
		}
		float num = Mathf.Abs(AMKCLACEABL.x - PLFBPNMAMAI.x);
		float num2 = Mathf.Abs(AMKCLACEABL.y - PLFBPNMAMAI.y);
		if (FCFGJGFNCEB)
		{
			float num3 = num / FALDFIJFFLH * 2f;
			float num4 = num2 / GMGMPMFCHJC * 2f;
			return num3 * num3 + num4 * num4 <= 1f;
		}
		if (num <= FALDFIJFFLH * 0.5f)
		{
			return num2 <= GMGMPMFCHJC * 0.5f;
		}
		return false;
	}

	public bool JHCJBHFFFIM(out Vector2 OEKBDIEELED, out Vector2 MICLJJNHJEA)
	{
		OEKBDIEELED = PLFBPNMAMAI;
		MICLJJNHJEA = new Vector2(FALDFIJFFLH, GMGMPMFCHJC);
		return EIDIOCCHLGI;
	}
}
