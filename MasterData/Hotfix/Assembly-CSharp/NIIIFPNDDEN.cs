using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NIIIFPNDDEN
{
	private readonly RectTransform NDOEKPIBJOF;

	private readonly RectTransform EJHDPELMMPF;

	private readonly RectTransform OONDJLFEOOI;

	private readonly RectTransform HGKJGFLFAMD;

	private readonly RectTransform NAEHPACDBPM;

	private readonly RectTransform FHJKMBJJOIG;

	private readonly RawImage NGFJNGIIKEM;

	private readonly GFButton KNIIGJNOFJJ;

	private readonly ScrollListChild JDEKKCHEFHC;

	private readonly ScrollListChild LGJIHEPMKFA;

	private readonly ScrollListChild CHIECIFLLCN;

	private readonly RectTransform GOHHMBKMAGF;

	private RectTransform COANGGBHGEN;

	private BBLCLOIIMKK PEBPCMAIIGO;

	private PLCMPFKEIGB NPELCFAMFHF;

	private PFKELJOCMCF FJELMKHHKLE;

	private GOMPKAKEGOL BDEGPCCNGBI;

	private string CMCNBAKCGDI;

	internal bool NFPCBJLKFBL
	{
		get
		{
			if (NDOEKPIBJOF != null)
			{
				return NDOEKPIBJOF.gameObject.activeInHierarchy;
			}
			return false;
		}
	}

	private Vector2 JBALHBOHCNA(float EBHHIOPELPO, RectTransform IIDOLPJOFBB)
	{
		RectTransform rectTransform = ((IIDOLPJOFBB != null) ? (IIDOLPJOFBB.parent as RectTransform) : null);
		if (HGKJGFLFAMD == null || rectTransform == null)
		{
			return Vector2.zero;
		}
		Vector2 vector = BKAPOFJCAEG.LGIGJKPPHIO(EBHHIOPELPO, BDEGPCCNGBI.IOAHDOMAJCD, HGKJGFLFAMD.rect.size);
		Vector3 vector2 = rectTransform.InverseTransformVector(HGKJGFLFAMD.TransformVector(new Vector3(vector.x, 0f, 0f)));
		Vector3 vector3 = rectTransform.InverseTransformVector(HGKJGFLFAMD.TransformVector(new Vector3(0f, vector.y, 0f)));
		return new Vector2(vector2.magnitude, vector3.magnitude);
	}

	private static RectTransform APIBJMFCLDJ(Transform IIHMKDNGOAA, string LJOKKHADJFE)
	{
		if (IIHMKDNGOAA == null)
		{
			return null;
		}
		Transform transform = IIHMKDNGOAA.Find(LJOKKHADJFE);
		object obj = transform as RectTransform;
		if (obj == null)
		{
			if ((object)transform == null)
			{
				return null;
			}
			obj = transform.GetComponent<RectTransform>();
		}
		return (RectTransform)obj;
	}

	private void OICIKGPANJE(Vector3 ADLPFNCLGBP)
	{
		Vector2 vector = ACEALKCNPCN(ADLPFNCLGBP);
		Vector3 vector2 = HGKJGFLFAMD.TransformPoint(vector);
		Vector3 vector3 = NDOEKPIBJOF.TransformPoint(NDOEKPIBJOF.rect.center);
		HGKJGFLFAMD.position += vector3 - vector2;
	}

	private bool EOPBKNGOOKO()
	{
		if (NGFJNGIIKEM == null)
		{
			return false;
		}
		string jEJNADDGAPN = BDEGPCCNGBI.JEJNADDGAPN;
		if (CMCNBAKCGDI == jEJNADDGAPN && NGFJNGIIKEM.texture != null)
		{
			OILDBLLCOND(null);
			return true;
		}
		Sprite sprite = PBBDCHLHEGL.EOOJPPCBNLE<Sprite>(jEJNADDGAPN);
		if (sprite == null)
		{
			Debug.LogError("[DarkovUIComp_MainMap] load map sprite failed: " + jEJNADDGAPN);
			return false;
		}
		string cMCNBAKCGDI = CMCNBAKCGDI;
		NGFJNGIIKEM.texture = sprite.texture;
		Rect textureRect = sprite.textureRect;
		NGFJNGIIKEM.uvRect = new Rect(textureRect.x / (float)sprite.texture.width, textureRect.y / (float)sprite.texture.height, textureRect.width / (float)sprite.texture.width, textureRect.height / (float)sprite.texture.height);
		CMCNBAKCGDI = jEJNADDGAPN;
		OILDBLLCOND(sprite);
		if (!string.IsNullOrEmpty(cMCNBAKCGDI) && cMCNBAKCGDI != jEJNADDGAPN)
		{
			PBBDCHLHEGL.DEAGFOOGAHP(cMCNBAKCGDI);
		}
		return true;
	}

	internal bool JGDNMNNOKBI(GOMPKAKEGOL KMAFPIKEIKI)
	{
		GOMPKAKEGOL bDEGPCCNGBI = BDEGPCCNGBI;
		BDEGPCCNGBI = KMAFPIKEIKI;
		NAMKKFCGHPD();
		if (!BDEGPCCNGBI.HINKHPHGKJN)
		{
			PEBPCMAIIGO?.COLDJCAAFOG(null);
			NPELCFAMFHF?.COLDJCAAFOG(null);
			FJELMKHHKLE?.BNMIMODLHDJ();
			return true;
		}
		if (!EOPBKNGOOKO())
		{
			BDEGPCCNGBI = bDEGPCCNGBI;
			NAMKKFCGHPD();
			return false;
		}
		PBEOIGFCCMB();
		return true;
	}

	private Vector2 ACEALKCNPCN(Vector3 MJKKFAGFKPA)
	{
		if (HGKJGFLFAMD == null)
		{
			return Vector2.zero;
		}
		Vector2 vector = BDEGPCCNGBI.AICHLLLHMPC(MJKKFAGFKPA);
		Rect rect = HGKJGFLFAMD.rect;
		return new Vector2((vector.x - HGKJGFLFAMD.pivot.x) * rect.width, (vector.y - HGKJGFLFAMD.pivot.y) * rect.height);
	}

	private Vector2 LCLJNEFDGCG(Vector2 BNOJPOJMOPO, RectTransform JPLJOEOEMIP)
	{
		RectTransform rectTransform = ((NAEHPACDBPM != null) ? NAEHPACDBPM : NDOEKPIBJOF);
		if (rectTransform == null || JPLJOEOEMIP == null)
		{
			return BNOJPOJMOPO;
		}
		Vector2 vector = JJJEEJPEKGN(rectTransform, rectTransform.rect.center, JPLJOEOEMIP);
		Vector2 vector2 = BNOJPOJMOPO - vector;
		float num = JFLBEGEMIFD(rectTransform, JPLJOEOEMIP);
		if (num <= 0f || vector2.sqrMagnitude <= num * num)
		{
			return BNOJPOJMOPO;
		}
		return vector + vector2.normalized * num;
	}

	public NIIIFPNDDEN(Transform IIHMKDNGOAA)
	{
		LuaBindingNew obj = ((IIHMKDNGOAA != null) ? IIHMKDNGOAA.GetComponent<LuaBindingNew>() : null);
		obj?.DEEGNNPPAOH<GFButton>("mBtn_ESMainMapItem", out KNIIGJNOFJJ);
		obj?.DEEGNNPPAOH<ScrollListChild>("mScrollListChild_Player", out JDEKKCHEFHC);
		obj?.DEEGNNPPAOH<ScrollListChild>("mScrollListChild_Area", out LGJIHEPMKFA);
		obj?.DEEGNNPPAOH<ScrollListChild>("mScrollListChild_Event", out CHIECIFLLCN);
		obj?.DEEGNNPPAOH<RectTransform>("mTrans_MapRoot", out EJHDPELMMPF);
		obj?.DEEGNNPPAOH<RectTransform>("mTrans_GrpNone", out FHJKMBJJOIG);
		obj?.DEEGNNPPAOH<RectTransform>("mTrans_Line", out GOHHMBKMAGF);
		NDOEKPIBJOF = EJHDPELMMPF ?? (IIHMKDNGOAA as RectTransform) ?? IIHMKDNGOAA?.GetComponent<RectTransform>();
		OONDJLFEOOI = APIBJMFCLDJ(IIHMKDNGOAA, "Root/MapRoot/GrpMap");
		HGKJGFLFAMD = APIBJMFCLDJ(IIHMKDNGOAA, "Root/MapRoot/GrpMap/RawImg_Map");
		NAEHPACDBPM = APIBJMFCLDJ(IIHMKDNGOAA, "Root/ImgMask") ?? APIBJMFCLDJ(IIHMKDNGOAA, "ImgMask") ?? APIBJMFCLDJ(IIHMKDNGOAA, "Root/ImgRing") ?? APIBJMFCLDJ(IIHMKDNGOAA, "ImgRing") ?? NDOEKPIBJOF;
		NGFJNGIIKEM = ((HGKJGFLFAMD != null) ? HGKJGFLFAMD.GetComponent<RawImage>() : null);
	}

	internal void OOBMAFNFHCM(NOIBENINIII FOKCCMBPPMC, List<EKBHOIHCBHH> KMNNCMMEIOD, EKBHOIHCBHH? JFMELDNDLHI)
	{
		if (!BDEGPCCNGBI.HINKHPHGKJN)
		{
			FJELMKHHKLE?.BNMIMODLHDJ();
			return;
		}
		bool flag = FOKCCMBPPMC != null && COANGGBHGEN != null && NDOEKPIBJOF != null && HGKJGFLFAMD != null;
		PEOAABCKDGJ(flag);
		if (!flag)
		{
			PEBPCMAIIGO?.COLDJCAAFOG(null);
			NPELCFAMFHF?.COLDJCAAFOG(null);
			FJELMKHHKLE?.BNMIMODLHDJ();
			return;
		}
		COANGGBHGEN.anchoredPosition = GLALFMFNOEI();
		OICIKGPANJE(FOKCCMBPPMC.COAJIAIFHLN.NNIKPDKALCI);
		EDGGOOJDABA(FOKCCMBPPMC.COAJIAIFHLN.KJHBGFCCFCE);
		NPELCFAMFHF?.COLDJCAAFOG(KMNNCMMEIOD);
		PEBPCMAIIGO?.COLDJCAAFOG(KMNNCMMEIOD);
		if (JFMELDNDLHI.HasValue && PEBPCMAIIGO != null && PEBPCMAIIGO.KEMPPDNJKBC(JFMELDNDLHI.Value.BJHIGAPDGBP, FJELMKHHKLE?.KFNAJMNOBDL, out var OEKBDIEELED))
		{
			FJELMKHHKLE?.COLDJCAAFOG(MLKKCFCCFJM(), OEKBDIEELED);
		}
		else
		{
			FJELMKHHKLE?.BNMIMODLHDJ();
		}
	}

	private void EDGGOOJDABA(Vector3 KJHBGFCCFCE)
	{
		if (!(COANGGBHGEN == null))
		{
			Camera camera = DMAIBPDOCDD.GOCAFCKIFMO?.BABHLDFLEFC;
			if (camera != null)
			{
				KJHBGFCCFCE = Quaternion.Euler(0f, 0f - camera.transform.eulerAngles.y, 0f) * KJHBGFCCFCE;
			}
			Vector2 vector = new Vector2(KJHBGFCCFCE.x, KJHBGFCCFCE.z);
			if (!(vector.sqrMagnitude <= 0.0001f))
			{
				float z = (0f - Mathf.Atan2(vector.x, vector.y)) * 57.29578f;
				COANGGBHGEN.localEulerAngles = new Vector3(0f, 0f, z);
			}
		}
	}

	private Vector2 GLALFMFNOEI()
	{
		if (!(NDOEKPIBJOF != null))
		{
			return Vector2.zero;
		}
		return NDOEKPIBJOF.rect.center;
	}

	private bool OOFJMOHEHKI(Vector3 NMKNAJPAIIM, RectTransform AHKOKMMOBLO, out Vector2 OKEABIMINKO)
	{
		OKEABIMINKO = Vector2.zero;
		RectTransform rectTransform = ((AHKOKMMOBLO != null) ? (AHKOKMMOBLO.parent as RectTransform) : null);
		if (HGKJGFLFAMD == null || rectTransform == null)
		{
			return false;
		}
		Vector2 vector = ACEALKCNPCN(NMKNAJPAIIM);
		Vector3 position = HGKJGFLFAMD.TransformPoint(vector);
		OKEABIMINKO = rectTransform.InverseTransformPoint(position);
		return true;
	}

	private Vector2 PCOCHOEHDGP(Vector3 NMKNAJPAIIM, RectTransform IIDOLPJOFBB)
	{
		if (!OOFJMOHEHKI(NMKNAJPAIIM, IIDOLPJOFBB, out var OKEABIMINKO))
		{
			return Vector2.zero;
		}
		return OKEABIMINKO;
	}

	private static Vector2 DNFOAEBHEML(RectTransform AHKOKMMOBLO, RectTransform BDKEBDDBCGN, RectTransform JPLJOEOEMIP)
	{
		if (AHKOKMMOBLO == null || BDKEBDDBCGN == null || JPLJOEOEMIP == null)
		{
			return Vector2.zero;
		}
		Vector3 position = AHKOKMMOBLO.TransformPoint(Vector3.zero);
		Vector3 position2 = BDKEBDDBCGN.TransformPoint(BDKEBDDBCGN.rect.center);
		return (Vector2)JPLJOEOEMIP.InverseTransformPoint(position2) - (Vector2)JPLJOEOEMIP.InverseTransformPoint(position);
	}

	private bool JBPKFECLAHK(Vector2 LPBOBGCNEEE, Vector2 AEIPCNLMLBC, RectTransform IIDOLPJOFBB)
	{
		RectTransform rectTransform = ((NAEHPACDBPM != null) ? NAEHPACDBPM : NDOEKPIBJOF);
		RectTransform rectTransform2 = ((IIDOLPJOFBB != null) ? (IIDOLPJOFBB.parent as RectTransform) : null);
		if (rectTransform == null || rectTransform2 == null)
		{
			return false;
		}
		Vector2 jPMLEOFBPOH = JJJEEJPEKGN(rectTransform, rectTransform.rect.center, rectTransform2);
		float gMFEAPEFCJP = JFLBEGEMIFD(rectTransform, rectTransform2);
		return BKAPOFJCAEG.FACBLBAEILA(LPBOBGCNEEE, AEIPCNLMLBC, jPMLEOFBPOH, gMFEAPEFCJP);
	}

	private void OILDBLLCOND(Sprite IFECOKPIPNB)
	{
		if (!(HGKJGFLFAMD == null))
		{
			Vector2 vector = ((IFECOKPIPNB != null) ? IFECOKPIPNB.rect.size : new Vector2(NGFJNGIIKEM.texture.width, NGFJNGIIKEM.texture.height));
			HGKJGFLFAMD.sizeDelta = vector * Mathf.Max(0.01f, BDEGPCCNGBI.MFBCNFCGABP);
		}
	}

	private void NAMKKFCGHPD()
	{
		EJHDPELMMPF?.gameObject.JMHGAPHAOEO(BDEGPCCNGBI.HINKHPHGKJN);
		FHJKMBJJOIG?.gameObject.JMHGAPHAOEO(!BDEGPCCNGBI.HINKHPHGKJN);
	}

	private void FBMEOFGLPBG()
	{
		JDOEBBAABDG.PGGIPMNNIKI(OEJACKPCJAB.Map);
	}

	public void MHEEICBDOEE()
	{
		KNIIGJNOFJJ?.onClick.RemoveListener(FBMEOFGLPBG);
		FJELMKHHKLE?.GCOIBHGFMOC();
		FJELMKHHKLE = null;
		PEBPCMAIIGO?.GCOIBHGFMOC();
		PEBPCMAIIGO = null;
		NPELCFAMFHF?.GCOIBHGFMOC();
		NPELCFAMFHF = null;
		if (!string.IsNullOrEmpty(CMCNBAKCGDI))
		{
			PBBDCHLHEGL.DEAGFOOGAHP(CMCNBAKCGDI);
			CMCNBAKCGDI = null;
		}
		COANGGBHGEN = null;
		JDEKKCHEFHC?.PNIJEOPHBEE();
	}

	private Vector2 EDJFBNFMCBO(Vector3 NMKNAJPAIIM, RectTransform AHKOKMMOBLO, RectTransform BDKEBDDBCGN)
	{
		if (HGKJGFLFAMD == null)
		{
			return Vector2.zero;
		}
		RectTransform rectTransform = ((NAEHPACDBPM != null) ? NAEHPACDBPM : NDOEKPIBJOF);
		RectTransform rectTransform2 = ((AHKOKMMOBLO != null) ? (AHKOKMMOBLO.parent as RectTransform) : null);
		if (rectTransform == null || rectTransform2 == null)
		{
			return Vector2.zero;
		}
		Vector2 vector = ACEALKCNPCN(NMKNAJPAIIM);
		Vector3 position = HGKJGFLFAMD.TransformPoint(vector);
		Vector2 bNOJPOJMOPO = rectTransform2.InverseTransformPoint(position);
		return LCLJNEFDGCG(bNOJPOJMOPO, rectTransform2) - DNFOAEBHEML(AHKOKMMOBLO, BDKEBDDBCGN, rectTransform2);
	}

	internal void LPGHBBNLIFA(GOMPKAKEGOL KMAFPIKEIKI, bool CFFDFLLFGFG)
	{
		BDEGPCCNGBI = KMAFPIKEIKI;
		NAMKKFCGHPD();
		KNIIGJNOFJJ?.onClick.RemoveListener(FBMEOFGLPBG);
		if (CFFDFLLFGFG)
		{
			KNIIGJNOFJJ?.onClick.AddListener(FBMEOFGLPBG);
		}
		if (BDEGPCCNGBI.HINKHPHGKJN)
		{
			EOPBKNGOOKO();
			PBEOIGFCCMB();
		}
	}

	public void HOHPEKIMPNF(NOIBENINIII FOKCCMBPPMC)
	{
		OOBMAFNFHCM(FOKCCMBPPMC, null, null);
	}

	private void PBEOIGFCCMB()
	{
		if (COANGGBHGEN == null)
		{
			FOIMCICEEEG();
		}
		if (PEBPCMAIIGO == null)
		{
			PEBPCMAIIGO = new BBLCLOIIMKK(CHIECIFLLCN, EDJFBNFMCBO);
		}
		if (NPELCFAMFHF == null)
		{
			NPELCFAMFHF = new PLCMPFKEIGB(LGJIHEPMKFA, PCOCHOEHDGP, JBALHBOHCNA, JBPKFECLAHK);
		}
		if (FJELMKHHKLE == null)
		{
			FJELMKHHKLE = new PFKELJOCMCF(GOHHMBKMAGF);
		}
	}

	private float JFLBEGEMIFD(RectTransform ILBHJGJPEHE, RectTransform JPLJOEOEMIP)
	{
		if (ILBHJGJPEHE == null || JPLJOEOEMIP == null)
		{
			return 0f;
		}
		Vector2 a = JJJEEJPEKGN(ILBHJGJPEHE, ILBHJGJPEHE.rect.center, JPLJOEOEMIP);
		Vector2 b = JJJEEJPEKGN(ILBHJGJPEHE, ILBHJGJPEHE.rect.center + Vector2.right * ILBHJGJPEHE.rect.width * 0.5f, JPLJOEOEMIP);
		Vector2 b2 = JJJEEJPEKGN(ILBHJGJPEHE, ILBHJGJPEHE.rect.center + Vector2.up * ILBHJGJPEHE.rect.height * 0.5f, JPLJOEOEMIP);
		return Mathf.Max(0f, Mathf.Min(Vector2.Distance(a, b), Vector2.Distance(a, b2)));
	}

	private void FOIMCICEEEG()
	{
		if (!(JDEKKCHEFHC == null))
		{
			JDEKKCHEFHC.PNIJEOPHBEE();
			Transform transform = JDEKKCHEFHC.JBJILGPFMHJ();
			if (!(transform == null))
			{
				transform.gameObject.SetActive(value: true);
				COANGGBHGEN = (transform as RectTransform) ?? transform.GetComponent<RectTransform>();
			}
		}
	}

	private void PEOAABCKDGJ(bool ECACABAAFDJ)
	{
		if (COANGGBHGEN != null)
		{
			COANGGBHGEN.gameObject.SetActive(ECACABAAFDJ);
		}
	}

	private static Vector2 JJJEEJPEKGN(RectTransform ODKMBEEDKME, Vector2 GBKLICCEEMF, RectTransform JPLJOEOEMIP)
	{
		return JPLJOEOEMIP.InverseTransformPoint(ODKMBEEDKME.TransformPoint(GBKLICCEEMF));
	}

	private Vector2 MLKKCFCCFJM()
	{
		RectTransform rectTransform = FJELMKHHKLE?.KFNAJMNOBDL;
		if (rectTransform == null || COANGGBHGEN == null)
		{
			return Vector2.zero;
		}
		Vector3 position = COANGGBHGEN.TransformPoint(COANGGBHGEN.rect.center);
		return rectTransform.InverseTransformPoint(position);
	}
}
