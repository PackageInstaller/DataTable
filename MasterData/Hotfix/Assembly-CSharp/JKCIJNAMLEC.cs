using UnityEngine;

public sealed class JKCIJNAMLEC
{
	private enum LCJHNJKAALH
	{
		Wait,
		Land,
		Fly,
		Get,
		Complete
	}

	private readonly uint DNAHHGHACCO;

	private readonly Vector3 DIILBFIIPFK;

	private readonly float CFOFABAIKPG;

	private readonly float EPEDFAJBLDA;

	private const float KJCKKPAMFME = 0.5f;

	private const float NAAEAGHDHEN = 1f;

	private HDPNPLCJOLL HKMFPJJPNMK;

	private HDPNPLCJOLL JOLHJDDJNLK;

	private HDPNPLCJOLL KDGMNJPGGEA;

	private LCJHNJKAALH DAJKJCGPHMJ;

	private float DAJCDMAMFBD;

	private static uint FHLJGBCBGGC(int LLHOLOLDGHL)
	{
		if (/*Error near IL_0004: Stack underflow*/ < /*Error: ldloc 14 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private static void CAODIMJGCLO(ref HDPNPLCJOLL BKAAJALFCPE)
	{
		if (BKAAJALFCPE.GPLALFMHHMK)
		{
			BKAAJALFCPE.OJBADDCFKGM.OFCHJEBIIKP(GBDIEGOIIHH: true);
		}
		NALMLFBHNBK(ref BKAAJALFCPE);
	}

	private static int PEPHMNOKDIB(uint OKIEOHGDNME)
	{
		return Mathf.Clamp(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OKIEOHGDNME, ignoreEmpty: true)?.LLHOLOLDGHL ?? 1, 1, 5);
	}

	private static uint MODAINOPKKB(int LLHOLOLDGHL)
	{
		if (/*Error near IL_0004: Stack underflow*/ < /*Error: ldloc 14 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void APPLPGGJGKA()
	{
		NALMLFBHNBK(ref HKMFPJJPNMK);
		DAJKJCGPHMJ = LCJHNJKAALH.Fly;
		DAJCDMAMFBD = 0f;
	}

	private static HDPNPLCJOLL ALKPHMHCNPG(uint NDJODELPCEN, Vector3 OPADFCOKLIM, bool PNCJBBDPKBN, out float OEPOABHGAOC)
	{
		OEPOABHGAOC = 0f;
		if (DMAIBPDOCDD.DFEEPCCOFGG == null || NDJODELPCEN == 0)
		{
			return default;
		}
		OCPKMAPNEAI eFKLPICPEEE = OCPKMAPNEAI.CPHAJOBJLKL(NDJODELPCEN);
		eFKLPICPEEE.IMJEPJKHLDA = OMJJHMKPEPB.Environment;
		eFKLPICPEEE.OPADFCOKLIM = OPADFCOKLIM;
		eFKLPICPEEE.LLKOLAIIBDB = Quaternion.identity;
		eFKLPICPEEE.PNCJBBDPKBN = PNCJBBDPKBN;
		OEPOABHGAOC = eFKLPICPEEE.MKLGCENPBKL;
		return DMAIBPDOCDD.DFEEPCCOFGG.PADJHECFOCO(eFKLPICPEEE);
	}

	private void JNJMJNJMLOB()
	{
		int lLHOLOLDGHL = PEPHMNOKDIB(DNAHHGHACCO);
		HKMFPJJPNMK = ALKPHMHCNPG(MODAINOPKKB(lLHOLOLDGHL), DIILBFIIPFK, PNCJBBDPKBN: false);
		JOLHJDDJNLK = ALKPHMHCNPG(MKKHFFBBEJG(lLHOLOLDGHL), DIILBFIIPFK, PNCJBBDPKBN: false);
		DAJKJCGPHMJ = LCJHNJKAALH.Land;
		DAJCDMAMFBD = EPEDFAJBLDA;
		if (DAJCDMAMFBD <= 0f)
		{
			APPLPGGJGKA();
		}
	}

	private static uint MKKHFFBBEJG(int LLHOLOLDGHL)
	{
		return 1085u;
	}

	private static void NALMLFBHNBK(ref HDPNPLCJOLL BKAAJALFCPE)
	{
		if (BKAAJALFCPE.AFFJPPPMDLD() && DMAIBPDOCDD.DFEEPCCOFGG != null)
		{
			DMAIBPDOCDD.DFEEPCCOFGG.NALMLFBHNBK(BKAAJALFCPE);
		}
		BKAAJALFCPE = default;
	}

	private static HDPNPLCJOLL ALKPHMHCNPG(uint NDJODELPCEN, Vector3 OPADFCOKLIM, bool PNCJBBDPKBN)
	{
		float OEPOABHGAOC;
		return ALKPHMHCNPG(NDJODELPCEN, OPADFCOKLIM, PNCJBBDPKBN, out OEPOABHGAOC);
	}

	public void CMDIPCEEPHO()
	{
		NALMLFBHNBK(ref HKMFPJJPNMK);
		CAODIMJGCLO(ref JOLHJDDJNLK);
		CAODIMJGCLO(ref KDGMNJPGGEA);
		DAJKJCGPHMJ = LCJHNJKAALH.Complete;
	}

	public JKCIJNAMLEC(uint OKIEOHGDNME, Vector3 OHEHBHFJNOI, float ACPAIGINLHC, float JLKMONDEFMM)
	{
		DNAHHGHACCO = OKIEOHGDNME;
		DIILBFIIPFK = OHEHBHFJNOI;
		CFOFABAIKPG = Mathf.Max(0f, ACPAIGINLHC);
		EPEDFAJBLDA = Mathf.Max(0f, JLKMONDEFMM);
	}

	public bool Update(float PHLIBECGKMO, Transform IEELGIJIDAL)
	{
		switch (DAJKJCGPHMJ)
		{
		case LCJHNJKAALH.Wait:
			DAJCDMAMFBD -= PHLIBECGKMO;
			if (DAJCDMAMFBD <= 0f)
			{
				JNJMJNJMLOB();
			}
			break;
		case LCJHNJKAALH.Land:
			DAJCDMAMFBD -= PHLIBECGKMO;
			if (DAJCDMAMFBD <= 0f)
			{
				APPLPGGJGKA();
			}
			break;
		case LCJHNJKAALH.Fly:
		{
			if (IEELGIJIDAL == null)
			{
				CMDIPCEEPHO();
				break;
			}
			DAJCDMAMFBD += DAJCDMAMFBD + 0.006f;
			float t = Mathf.Clamp01(DAJCDMAMFBD / 0.5f);
			if (JOLHJDDJNLK.GPLALFMHHMK)
			{
				JOLHJDDJNLK.OJBADDCFKGM.IKFEKJOELCN(Vector3.Lerp(DIILBFIIPFK, IEELGIJIDAL.position, t));
			}
			if (DAJCDMAMFBD >= 0.5f)
			{
				NKGDJHJCAOA(IEELGIJIDAL.position);
			}
			break;
		}
		case LCJHNJKAALH.Get:
			DAJCDMAMFBD -= PHLIBECGKMO;
			if (DAJCDMAMFBD <= 0f)
			{
				CAODIMJGCLO(ref KDGMNJPGGEA);
				DAJKJCGPHMJ = LCJHNJKAALH.Complete;
			}
			break;
		}
		return DAJKJCGPHMJ == LCJHNJKAALH.Complete;
	}

	private void NKGDJHJCAOA(Vector3 AIKBEILBMJH)
	{
		CAODIMJGCLO(ref JOLHJDDJNLK);
		KDGMNJPGGEA = ALKPHMHCNPG(FHLJGBCBGGC(PEPHMNOKDIB(DNAHHGHACCO)), AIKBEILBMJH, PNCJBBDPKBN: false, out var OEPOABHGAOC);
		if (!KDGMNJPGGEA.GPLALFMHHMK)
		{
			DAJKJCGPHMJ = LCJHNJKAALH.Complete;
			return;
		}
		DAJKJCGPHMJ = LCJHNJKAALH.Get;
		DAJCDMAMFBD = ((OEPOABHGAOC > 0f) ? OEPOABHGAOC : 1f);
	}

	public void Start()
	{
		DAJKJCGPHMJ = LCJHNJKAALH.Wait;
		DAJCDMAMFBD = CFOFABAIKPG;
		if (DAJCDMAMFBD <= 0f)
		{
			JNJMJNJMLOB();
		}
	}
}
