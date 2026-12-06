using System.Runtime.CompilerServices;
using GF2.FixedMath;
using UnityEngine;

public class GEGBEOJGOOD
{
	private fixV3 NOKKGPADENC;

	private Vector3 PONNMFMCNHC;

	private Vector3 OHHKJDMAHLF;

	[CompilerGenerated]
	private int MDMKCNIMOGC__BackingField;

	[CompilerGenerated]
	private int KHNAEGBIDAE__BackingField;

	[CompilerGenerated]
	private IIODHMOCMCA GLIMBIOHFIN__BackingField;

	[CompilerGenerated]
	private Quaternion NKBGPHCCKLH__BackingField = Quaternion.identity;

	private Quaternion NDGGIBEODDF = Quaternion.identity;

	[CompilerGenerated]
	private Vector3 KGNIBIFDOEJ__BackingField = Vector3.zero;

	[CompilerGenerated]
	private float BMBMPKMDCKF__BackingField;

	[CompilerGenerated]
	private fixV3 CPPHBGHLJKK__BackingField = fixV3.forward;

	[CompilerGenerated]
	private Vector3 ILAOCBJPGFE__BackingField = Vector3.forward;

	public fixV3 OPADFCOKLIM
	{
		get
		{
			if (HOBPOADFJMG != null)
			{
				return KKCHFJHEMKO(HOBPOADFJMG.JLMICOGNMBA());
			}
			return NOKKGPADENC;
		}
	}

	public Vector3 NNIKPDKALCI
	{
		get
		{
			if (HOBPOADFJMG != null)
			{
				return HOBPOADFJMG.JLMICOGNMBA();
			}
			return PONNMFMCNHC;
		}
	}

	public Vector3 EHHBOIHKAOJ
	{
		get
		{
			if (HOBPOADFJMG != null)
			{
				return PFJADOLABPJ(HOBPOADFJMG.JLMICOGNMBA());
			}
			return OHHKJDMAHLF;
		}
	}

	public int FINOKJAEFKI
	{
		[CompilerGenerated]
		get
		{
			return MDMKCNIMOGC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDMKCNIMOGC__BackingField = value;
		}
	}

	public int DNFLJBBMKBJ
	{
		[CompilerGenerated]
		get
		{
			return KHNAEGBIDAE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KHNAEGBIDAE__BackingField = value;
		}
	}

	public IIODHMOCMCA HOBPOADFJMG
	{
		[CompilerGenerated]
		get
		{
			return GLIMBIOHFIN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GLIMBIOHFIN__BackingField = value;
		}
	}

	public bool FJNNLOIDOAN => HOBPOADFJMG != null;

	public Quaternion GKNDENADGJN
	{
		[CompilerGenerated]
		get
		{
			return NKBGPHCCKLH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NKBGPHCCKLH__BackingField = value;
		}
	}

	public Vector3 NMKKOHAHIJE
	{
		[CompilerGenerated]
		get
		{
			return KGNIBIFDOEJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KGNIBIFDOEJ__BackingField = value;
		}
	}

	public float DHGMFPJDFNG
	{
		[CompilerGenerated]
		get
		{
			return BMBMPKMDCKF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BMBMPKMDCKF__BackingField = value;
		}
	}

	public fixV3 NLNIOFKGBOH
	{
		[CompilerGenerated]
		get
		{
			return CPPHBGHLJKK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CPPHBGHLJKK__BackingField = value;
		}
	}

	public Vector3 KJHBGFCCFCE
	{
		[CompilerGenerated]
		get
		{
			return ILAOCBJPGFE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ILAOCBJPGFE__BackingField = value;
		}
	}

	public void FLMPPNAKELO(Vector3 IJLLPNOCBPE)
	{
		NMKKOHAHIJE = IJLLPNOCBPE.normalized;
	}

	private static fixV3 KKCHFJHEMKO(Vector3 OGLEGEBAECC)
	{
		return fixV3.EPKDOJLJKKD(OGLEGEBAECC.NMDAOPHMADH(), JDOHLMPODPI.HHFMPOOCNNB);
	}

	public void HIMIMOIDEEG(float PHLIBECGKMO)
	{
	}

	public void AMMKJEMOPGE(float PHLIBECGKMO)
	{
	}

	public bool OGOCJGMCCCI(fix64 EJGBEEEFABK, fix64 ICGJECOMGCC)
	{
		return true;
	}

	public void LDDAGPILMGO(Quaternion LLKOLAIIBDB)
	{
		LLKOLAIIBDB = LLKOLAIIBDB.normalized;
		JANPNHLNOEB(Mathf.RoundToInt(LLKOLAIIBDB.eulerAngles.y));
		NDGGIBEODDF = Quaternion.Inverse(Quaternion.Euler(0f, DHGMFPJDFNG, 0f)) * LLKOLAIIBDB;
		GKNDENADGJN = LLKOLAIIBDB;
	}

	public void DJIHJHJAEHM(bool GBICCPAHKKH)
	{
	}

	public void OEBKEFMBMME(GEGBEOJGOOD NLGPEGFIHJN, Vector3 KHILNMLJJBN, float GMDLIAICJED, Vector2 DKGMOEBPAEL)
	{
		if (NLGPEGFIHJN != null && NLGPEGFIHJN != this && !NLGPEGFIHJN.EMEBHJJBGPP(this))
		{
			HOBPOADFJMG = new IIODHMOCMCA(NLGPEGFIHJN, KHILNMLJJBN, GMDLIAICJED, DKGMOEBPAEL, NNIKPDKALCI);
		}
	}

	public void MHMNHHGDGPL()
	{
		if (HOBPOADFJMG != null)
		{
			Vector3 oGLEGEBAECC = HOBPOADFJMG.JLMICOGNMBA();
			HOBPOADFJMG = null;
			JFGDLAGIDGB(KKCHFJHEMKO(oGLEGEBAECC));
		}
	}

	public void JANPNHLNOEB(float KLKFDOIGEPM)
	{
		if (KLKFDOIGEPM != DHGMFPJDFNG)
		{
			DHGMFPJDFNG = KLKFDOIGEPM;
			Quaternion quaternion = Quaternion.Euler(0f, DHGMFPJDFNG, 0f);
			GKNDENADGJN = quaternion * NDGGIBEODDF;
			KJHBGFCCFCE = quaternion * Vector3.forward;
			NLNIOFKGBOH = KJHBGFCCFCE.NMDAOPHMADH();
		}
	}

	private static Vector3 PFJADOLABPJ(Vector3 NECKPKCEBJM)
	{
		return new Vector3(NECKPKCEBJM.x, 0f, NECKPKCEBJM.z);
	}

	public void IKFEKJOELCN(fixV3 OJBCJMNPKNL)
	{
		if (HOBPOADFJMG != null)
		{
			HOBPOADFJMG.FKPJNJPLCNG(KPBOFCBOINA(OJBCJMNPKNL));
		}
		else if (!fixV3.DPCKPIFHMEG(NOKKGPADENC, OJBCJMNPKNL))
		{
			JFGDLAGIDGB(OJBCJMNPKNL);
		}
	}

	private bool EMEBHJJBGPP(GEGBEOJGOOD MOOIAKONNFG)
	{
		for (IIODHMOCMCA iIODHMOCMCA = HOBPOADFJMG; iIODHMOCMCA != null; iIODHMOCMCA = iIODHMOCMCA.GHOLELMCPFC.HOBPOADFJMG)
		{
			if (iIODHMOCMCA.GHOLELMCPFC == MOOIAKONNFG)
			{
				return true;
			}
		}
		return false;
	}

	private void JFGDLAGIDGB(fixV3 HIBJHKBGELE)
	{
		NOKKGPADENC = HIBJHKBGELE;
		PONNMFMCNHC = KPBOFCBOINA(HIBJHKBGELE);
		OHHKJDMAHLF = PFJADOLABPJ(PONNMFMCNHC);
	}

	public void BFAONBCJNCE(float PHLIBECGKMO)
	{
	}

	private static Vector3 KPBOFCBOINA(fixV3 CCEDPPPHDFI)
	{
		return fixV3.NHLIFFEIEPA(CCEDPPPHDFI, JDOHLMPODPI.HHFMPOOCNNB).DABFGEAIMIC();
	}
}
