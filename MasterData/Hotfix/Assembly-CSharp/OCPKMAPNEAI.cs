using CommonFrameWork;
using GF.DarKov.ECS;
using UnityEngine;

public struct OCPKMAPNEAI
{
	public OMJJHMKPEPB IMJEPJKHLDA;

	public uint NDJODELPCEN;

	public string LJOKKHADJFE;

	public float MKLGCENPBKL;

	public float LDFDKFBCNIF;

	public float NLNEEDPPHFH;

	public bool PNCJBBDPKBN;

	public bool MDPBGFOBOOG;

	public Vector3 OPADFCOKLIM;

	public Quaternion LLKOLAIIBDB;

	public Vector3 NLEPJEHDPIN;

	private bool HBJECDAFJFM;

	private Vector3? PFOMEHMMAML;

	public MLNDPCGMJNM HNNMPOKMMOM;

	public uint KELOPNCEKHO;

	public bool[] EIMGMEOBPDJ;

	public Transform GFNPAGLLMBF;

	public Vector3 DEPHEPBBEPG;

	public NOIBENINIII MLFEHHBOKDK;

	public const uint IAGOJHJLBPA = 301u;

	public bool BHKAODMKAHP => KELOPNCEKHO == 301;

	public OCPKMAPNEAI(uint IHCHOJFOAAJ)
	{
		IMJEPJKHLDA = OMJJHMKPEPB.Unknown;
		NDJODELPCEN = IHCHOJFOAAJ;
		LJOKKHADJFE = null;
		MKLGCENPBKL = 0f;
		LDFDKFBCNIF = 0f;
		PNCJBBDPKBN = false;
		MDPBGFOBOOG = false;
		OPADFCOKLIM = Vector3.zero;
		LLKOLAIIBDB = Quaternion.identity;
		NLEPJEHDPIN = Vector3.one;
		HBJECDAFJFM = false;
		PFOMEHMMAML = null;
		HNNMPOKMMOM = MLNDPCGMJNM.OncePos;
		KELOPNCEKHO = 0u;
		EIMGMEOBPDJ = new bool[3];
		GFNPAGLLMBF = null;
		DEPHEPBBEPG = Vector3.zero;
		MLFEHHBOKDK = null;
		NLNEEDPPHFH = 0f;
		if (NDJODELPCEN == 0)
		{
			return;
		}
		HMPDOOPFHJN dataById = LKPKEOCIFAI.AEKHBLAFGOA.GetDataById(NDJODELPCEN);
		if (dataById != null)
		{
			HBJECDAFJFM = dataById.OCEEBDGLJGE != 0;
			LJOKKHADJFE = Singleton<JIHMNDGPNMF>.Instance.BOCLIEFPKMP(dataById.DHFDLIIJLKP);
			MKLGCENPBKL = (float)dataById.IIHOOPNILOB / 1000f;
			PNCJBBDPKBN = MKLGCENPBKL > 0f;
			if (dataById.NLEPJEHDPIN.Count == 1)
			{
				NLEPJEHDPIN = Vector3.one * dataById.NLEPJEHDPIN[0] / 1000f;
			}
			else if (dataById.NLEPJEHDPIN.Count == 3)
			{
				NLEPJEHDPIN = new Vector3(dataById.NLEPJEHDPIN[0], dataById.NLEPJEHDPIN[1], dataById.NLEPJEHDPIN[2]) / 1000f;
			}
			if (dataById.MKEMAJFGGCH.Count == 1)
			{
				OPADFCOKLIM = Vector3.up * dataById.MKEMAJFGGCH[0] / 1000f;
			}
			else if (dataById.MKEMAJFGGCH.Count == 3)
			{
				OPADFCOKLIM = new Vector3(dataById.MKEMAJFGGCH[0], dataById.MKEMAJFGGCH[1], dataById.MKEMAJFGGCH[2]) / 1000f;
			}
			HNNMPOKMMOM = (MLNDPCGMJNM)dataById.JEFNBMHEFID;
			KELOPNCEKHO = dataById.PLBJLNMMDCI;
			NLNEEDPPHFH = (float)dataById.MJLIKAFJMOB / 1000f;
			if (dataById.HKKGPEEAAPH.Count == 1)
			{
				EIMGMEOBPDJ = new bool[3] { true, true, true };
			}
			else if (dataById.HKKGPEEAAPH.Count == 3)
			{
				EIMGMEOBPDJ = new bool[3]
				{
					dataById.HKKGPEEAAPH[0] == 1,
					dataById.HKKGPEEAAPH[1] == 1,
					dataById.HKKGPEEAAPH[2] == 1
				};
			}
		}
	}

	public void EECCFHLIFOE(NOIBENINIII DKCCIKDMMLJ)
	{
		if (IMJEPJKHLDA == OMJJHMKPEPB.Unknown)
		{
			IMJEPJKHLDA = OMJJHMKPEPB.Gameplay;
		}
		if (BHKAODMKAHP)
		{
			return;
		}
		Transform oFMMBJAKPIN;
		if (DKCCIKDMMLJ.NKGLAKNLJJM == null)
		{
			Debug.LogError($"{DKCCIKDMMLJ.EOOGFICNNAN.ToString()} {DKCCIKDMMLJ.EJNJEKKMDMC} has no ViewComp");
			oFMMBJAKPIN = DKCCIKDMMLJ.DIMLPEDMIBI.FMFKPIGFEJD;
		}
		else
		{
			oFMMBJAKPIN = DKCCIKDMMLJ.NKGLAKNLJJM.GNGLOGNENCG(KELOPNCEKHO);
		}
		EECCFHLIFOE(oFMMBJAKPIN);
		if (HBJECDAFJFM && DKCCIKDMMLJ.DIMLPEDMIBI != null)
		{
			if (!PFOMEHMMAML.HasValue)
			{
				PFOMEHMMAML = NLEPJEHDPIN;
			}
			NLEPJEHDPIN = Vector3.Scale(PFOMEHMMAML.Value, DKCCIKDMMLJ.DIMLPEDMIBI.IMLIPDGHFHP);
		}
		if (HNNMPOKMMOM == MLNDPCGMJNM.AlwaysPos || HNNMPOKMMOM == MLNDPCGMJNM.AlwaysPosAndRot)
		{
			MLFEHHBOKDK = DKCCIKDMMLJ;
		}
	}

	public static OCPKMAPNEAI CPHAJOBJLKL(DecoPerformFxParam KJLDMPIDMEC, KLEJAKJNEKA AGFOOEIJDHF)
	{
		uint dzAssetID = KJLDMPIDMEC.dzAssetID;
		OCPKMAPNEAI result = new OCPKMAPNEAI(dzAssetID);
		if (KJLDMPIDMEC.bindNode != null)
		{
			Transform transform = KJLDMPIDMEC.bindNode.transform;
			if (KJLDMPIDMEC.followBind)
			{
				result.GFNPAGLLMBF = transform;
			}
			result.OPADFCOKLIM = transform.position;
			result.LLKOLAIIBDB = transform.rotation;
		}
		else
		{
			result.OPADFCOKLIM = AGFOOEIJDHF.FMFKPIGFEJD.position;
			result.LLKOLAIIBDB = AGFOOEIJDHF.FMFKPIGFEJD.rotation;
		}
		result.IMJEPJKHLDA = OMJJHMKPEPB.Environment;
		result.DEPHEPBBEPG = KJLDMPIDMEC.offset;
		result.LDFDKFBCNIF = KJLDMPIDMEC.delayTime;
		return result;
	}

	public void EECCFHLIFOE(Transform OFMMBJAKPIN)
	{
		if (BHKAODMKAHP || OFMMBJAKPIN == null)
		{
			return;
		}
		switch (HNNMPOKMMOM)
		{
		case MLNDPCGMJNM.OncePos:
			OPADFCOKLIM = OFMMBJAKPIN.position;
			break;
		case MLNDPCGMJNM.OncePosAndRot:
			OPADFCOKLIM = OFMMBJAKPIN.position;
			LLKOLAIIBDB = OFMMBJAKPIN.rotation;
			break;
		case MLNDPCGMJNM.AlwaysPos:
			GFNPAGLLMBF = OFMMBJAKPIN;
			OPADFCOKLIM = OFMMBJAKPIN.position;
			break;
		case MLNDPCGMJNM.AlwaysPosAndRot:
			GFNPAGLLMBF = OFMMBJAKPIN;
			OPADFCOKLIM = OFMMBJAKPIN.position;
			LLKOLAIIBDB = OFMMBJAKPIN.rotation;
			break;
		default:
			Debug.LogError($"待补充的绑定方式{HNNMPOKMMOM}");
			break;
		}
		Vector3 eulerAngles = LLKOLAIIBDB.eulerAngles;
		for (int i = 0; i < EIMGMEOBPDJ.Length; i++)
		{
			if (EIMGMEOBPDJ[i])
			{
				eulerAngles.set_Item(i, (float)Random.Range(0, 360));
			}
		}
		LLKOLAIIBDB = Quaternion.Euler(eulerAngles);
	}

	public static OCPKMAPNEAI CPHAJOBJLKL(uint IHCHOJFOAAJ = 0u)
	{
		return new OCPKMAPNEAI(IHCHOJFOAAJ);
	}
}
