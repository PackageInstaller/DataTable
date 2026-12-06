using UnityEngine;

public class NCHICOFPNLD : BOKNLBMHDEO, KHGLMFEDMKD, MLOCLDHOPAO, JCMIIHNGEBA
{
	private Vector3 KFMGLFLLHLM;

	private float NACGMEJJAFG = -1f;

	private float ACPLLCEAMKI;

	public Quaternion BEIJBKIPGOO = Quaternion.identity;

	public float KNMMPKKABCL = 0.05f;

	private bool IPPIEGIBLAM;

	private bool MKIBKHLFFJM;

	private float PMAFAMGEHLC;

	private const float LCAPMJIHIJN = 0.5f;

	private const float BFBKIAAIFAA = 0.01f;

	private const float BGNBNCHEPCL = 3f;

	private const float NLPECIIHDOM = 3f;

	public void LAJIBDAFMOA(bool NGFAJNGIJAP = false)
	{
		JPNNIBDOLCI();
		ILHFDCPMKIG(NGFAJNGIJAP);
	}

	public void BGEOHDGJPOC()
	{
	}

	private void IALJMPCAFBC(Quaternion BIOFIFOBOGK, float KAPEHFHJBDL)
	{
		if (DNCPDCJEAIG.MAOHHLJACDI.ILBCCJGNAGL)
		{
			return;
		}
		if (AGOGOJGBFBE(BIOFIFOBOGK))
		{
			IPPIEGIBLAM = false;
		}
		if (IPPIEGIBLAM)
		{
			Transform transform = DNCPDCJEAIG.FMFKPIGFEJD;
			if (KAPEHFHJBDL >= 1f)
			{
				transform.rotation = BIOFIFOBOGK;
				return;
			}
			float num = Mathf.Clamp(KAPEHFHJBDL, 0f, 1f);
			float t = ((PMAFAMGEHLC > 0f) ? (1f - Mathf.Pow(1f - num, PMAFAMGEHLC * 60f)) : num);
			transform.rotation = Quaternion.LerpUnclamped(transform.rotation, BIOFIFOBOGK, t);
		}
	}

	public bool EKPPFDOOHHL(Vector3 PIHOFEGHCBI, out BJBJINDCNON PLDNADKNAIA, bool OOGBHPAKPNP)
	{
		PLDNADKNAIA = default;
		Vector3 vector = DNCPDCJEAIG.EKJFIIHOJHE();
		Vector3 hIBJHKBGELE = vector + PIHOFEGHCBI;
		EEPFACLAADJ eEPFACLAADJ = DNCPDCJEAIG.KCIBLBOIOAI;
		if (eEPFACLAADJ != null && eEPFACLAADJ.CDDBEGLLOHM(PIHOFEGHCBI, out var KMDKPCOLHKD))
		{
			NKDDGIDHKEB gDOKHMHOCKH = ((KMDKPCOLHKD.HPJHGCMDJAB != EHCEJDNIGNI.DropLink) ? NKDDGIDHKEB.GroundedLink : NKDDGIDHKEB.DropLink);
			PLDNADKNAIA = new BJBJINDCNON(KMDKPCOLHKD.NNFJBNCIEJP, gDOKHMHOCKH, KMDKPCOLHKD);
			return true;
		}
		if (!(eEPFACLAADJ?.NMMADDHBOAD(hIBJHKBGELE, out var DPPELIBFEDH) ?? EMKDCEAOPID.FMGGODHBDBA(hIBJHKBGELE, out DPPELIBFEDH)))
		{
			return false;
		}
		EMKDCEAOPID eMKDCEAOPID = DMAIBPDOCDD.PHJDODJPJOB;
		if (eMKDCEAOPID != null && eMKDCEAOPID.OIDOPNHMDNG(vector, DPPELIBFEDH, out var HEHGOKEBIPF) && eMKDCEAOPID.DOCDBJJCHEO(HEHGOKEBIPF, vector, DPPELIBFEDH))
		{
			if (Mathf.Abs(DPPELIBFEDH.y - vector.y) >= 0.5f)
			{
				return false;
			}
			PLDNADKNAIA = new BJBJINDCNON(DPPELIBFEDH, NKDDGIDHKEB.CrossRegionFallback);
			return true;
		}
		if (!EMKDCEAOPID.AMMHOPNKIPG(vector, DPPELIBFEDH, 1, out var LJOKKHADJFE) || !IDAPLGADGBA(DPPELIBFEDH, LJOKKHADJFE))
		{
			if (OOGBHPAKPNP && Mathf.Abs(DPPELIBFEDH.y - vector.y) < 0.5f && eMKDCEAOPID != null && eMKDCEAOPID.OIDOPNHMDNG(vector, DPPELIBFEDH, out HEHGOKEBIPF, PPGMPAHCNHM: true) && eMKDCEAOPID.DOCDBJJCHEO(HEHGOKEBIPF, vector, DPPELIBFEDH))
			{
				PLDNADKNAIA = new BJBJINDCNON(DPPELIBFEDH, NKDDGIDHKEB.CrossRegionFallback);
				return true;
			}
			return false;
		}
		if (Mathf.Abs(DPPELIBFEDH.y - vector.y) >= 0.5f)
		{
			return false;
		}
		if ((float)LJOKKHADJFE.Length > 3f)
		{
			float num = 0f;
			for (int i = 1; i < LJOKKHADJFE.Length; i++)
			{
				num += Vector3.Distance(LJOKKHADJFE[i], LJOKKHADJFE[i - 1]);
				if (num > 3f)
				{
					return false;
				}
			}
		}
		PLDNADKNAIA = new BJBJINDCNON(DPPELIBFEDH, NKDDGIDHKEB.NormalNavMesh);
		return true;
	}

	private void GAFOMIJADNL(Vector3 HIBJHKBGELE)
	{
		DNCPDCJEAIG.FMFKPIGFEJD.position = HIBJHKBGELE;
	}

	public bool EKPPFDOOHHL(Vector3 PIHOFEGHCBI, out BJBJINDCNON PLDNADKNAIA)
	{
		return EKPPFDOOHHL(PIHOFEGHCBI, out PLDNADKNAIA, OOGBHPAKPNP: false);
	}

	public bool KFHMNKKFEEA(Vector3 PIHOFEGHCBI, out Vector3 INCDNLCINGI)
	{
		bool KHKNCLMFFJF;
		return KFHMNKKFEEA(PIHOFEGHCBI, out INCDNLCINGI, out KHKNCLMFFJF);
	}

	public static bool IDAPLGADGBA(Vector3 DCPJCKFKKAP, Vector3[] LJOKKHADJFE)
	{
		if (LJOKKHADJFE != null && LJOKKHADJFE.Length != 0)
		{
			return Vector3.Distance(LJOKKHADJFE[LJOKKHADJFE.Length - 1], DCPJCKFKKAP) <= 0.01f;
		}
		return false;
	}

	public void OKGJPLHBPJC(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}

	public void ILHFDCPMKIG(bool KAKLNCGPPBE)
	{
		if (!DNCPDCJEAIG.MAOHHLJACDI.ILBCCJGNAGL && !OELDMCFLKDN())
		{
			Quaternion quaternion = DNCPDCJEAIG.MAOHHLJACDI.COAJIAIFHLN.GKNDENADGJN;
			if ((ACPLLCEAMKI != DNCPDCJEAIG.MAOHHLJACDI.COAJIAIFHLN.DHGMFPJDFNG || BEIJBKIPGOO != quaternion) | KAKLNCGPPBE)
			{
				ACPLLCEAMKI = DNCPDCJEAIG.MAOHHLJACDI.COAJIAIFHLN.DHGMFPJDFNG;
				BEIJBKIPGOO = quaternion;
				IPPIEGIBLAM = true;
			}
			IALJMPCAFBC(BEIJBKIPGOO, KAKLNCGPPBE ? 1f : KNMMPKKABCL);
		}
	}

	public void LBDLCCAFBDM(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}

	public override void LPGHBBNLIFA()
	{
	}

	private bool OELDMCFLKDN()
	{
		return DNCPDCJEAIG.MAOHHLJACDI.MNBPAODDDJG?.KPCHBPOKNFE ?? false;
	}

	public float GCDCOFNEDBC()
	{
		return ACPLLCEAMKI;
	}

	public Vector3 DAPGPDGCICH()
	{
		return KFMGLFLLHLM;
	}

	private void JPNNIBDOLCI()
	{
		if (!OELDMCFLKDN())
		{
			KFMGLFLLHLM = DNCPDCJEAIG.MAOHHLJACDI.COAJIAIFHLN.NNIKPDKALCI;
			GAFOMIJADNL(KFMGLFLLHLM);
		}
	}

	public void FGEMEAAKNNJ(float PHLIBECGKMO)
	{
		if (!DNCPDCJEAIG.MAOHHLJACDI.ILBCCJGNAGL)
		{
			PMAFAMGEHLC = PHLIBECGKMO;
			LAJIBDAFMOA();
		}
	}

	public void HIIHJLINEFP()
	{
		LAJIBDAFMOA();
	}

	private bool AGOGOJGBFBE(Quaternion POBNEHJCFBH)
	{
		if (DNCPDCJEAIG.MAOHHLJACDI.ILBCCJGNAGL)
		{
			return false;
		}
		if ((double)Quaternion.Angle(POBNEHJCFBH, DNCPDCJEAIG.FMFKPIGFEJD.rotation) > 0.001)
		{
			return false;
		}
		return true;
	}

	public void HKNEPIEJNNK(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}

	public bool KFHMNKKFEEA(Vector3 PIHOFEGHCBI, out Vector3 INCDNLCINGI, out bool KHKNCLMFFJF)
	{
		if (!EKPPFDOOHHL(PIHOFEGHCBI, out var PLDNADKNAIA))
		{
			INCDNLCINGI = Vector3.zero;
			KHKNCLMFFJF = false;
			return false;
		}
		INCDNLCINGI = PLDNADKNAIA.BMPKMJAHGJB;
		KHKNCLMFFJF = PLDNADKNAIA.BFPDEPBEOAK == NKDDGIDHKEB.DropLink;
		return true;
	}
}
