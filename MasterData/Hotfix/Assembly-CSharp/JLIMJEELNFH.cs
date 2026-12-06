using System.Collections.Generic;
using System.Text;
using DarKov.UI;

public sealed class JLIMJEELNFH : JJLHGCCHEDD
{
	private readonly List<LKNPLACOLKF> MKEHALFFIHG = new List<LKNPLACOLKF>(4);

	private readonly StringBuilder HKHELBDODBB = new StringBuilder(256);

	private bool IKAHPAGBGOJ;

	public static JLIMJEELNFH IMEHFOJFKKB => PMOPOAMOAHO.KKEFBKJAOGA<JLIMJEELNFH>();

	public override bool PNGDGPHKMAF => true;

	public bool GKINMJIBCBN(EEFIHPPLCOE KAAFGNGLFGL, CCKAKICGKCH EMONFLOJIAG)
	{
		return AANPDPBNKHI(KAAFGNGLFGL, EMONFLOJIAG) == null;
	}

	private bool AIAPLLMCJBH()
	{
		for (int i = 0; i < MKEHALFFIHG.Count; i++)
		{
			LKNPLACOLKF lKNPLACOLKF = MKEHALFFIHG.get_Item(i);
			if (lKNPLACOLKF != null && lKNPLACOLKF.EFLDKNCAHMI)
			{
				return true;
			}
		}
		return false;
	}

	public override void NHLCAJHFPLF()
	{
	}

	private bool OFKECPJNBNC()
	{
		if (!HPCMDPPKMEG(EEFIHPPLCOE.Cutscene) && !HPCMDPPKMEG(EEFIHPPLCOE.Avg))
		{
			return HPCMDPPKMEG(EEFIHPPLCOE.Guide);
		}
		return true;
	}

	public override void GCOIBHGFMOC()
	{
		PFBJJOHHOFM(GKKHOOBOOFO: false);
		MKEHALFFIHG.Clear();
	}

	public void HBADCEFODGB(LKNPLACOLKF IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA != null && !MKEHALFFIHG.Contains(IMJEPJKHLDA))
		{
			MKEHALFFIHG.Add(IMJEPJKHLDA);
		}
	}

	public override void LPGHBBNLIFA()
	{
	}

	private static bool CDAFCJBFIOD(EEFIHPPLCOE NDADPNBIFNF, CCKAKICGKCH EMONFLOJIAG, EEFIHPPLCOE OLIOHPIGCIM)
	{
		switch (NDADPNBIFNF)
		{
		case EEFIHPPLCOE.Guide:
			if (OLIOHPIGCIM != EEFIHPPLCOE.Avg && OLIOHPIGCIM != EEFIHPPLCOE.Cutscene)
			{
				return OLIOHPIGCIM == EEFIHPPLCOE.CutsceneOpening;
			}
			return true;
		case EEFIHPPLCOE.Avg:
			if (EMONFLOJIAG == CCKAKICGKCH.Nested)
			{
				return false;
			}
			if (OLIOHPIGCIM != EEFIHPPLCOE.Guide)
			{
				return OLIOHPIGCIM == EEFIHPPLCOE.Cutscene;
			}
			return true;
		default:
			return false;
		}
	}

	private void PFBJJOHHOFM(bool GKKHOOBOOFO)
	{
		if (GKKHOOBOOFO != IKAHPAGBGOJ)
		{
			IKAHPAGBGOJ = GKKHOOBOOFO;
			IEFEMBDAAII iEFEMBDAAII = DMAIBPDOCDD.LCCKJLDEKND;
			if (GKKHOOBOOFO)
			{
				iEFEMBDAAII?.DJJNDACEMIM(this);
				DarKovCursor.OCFCFLOIGBC(this, HKELMGOHKCH.Cinematic);
			}
			else
			{
				iEFEMBDAAII?.CBMFHHABKAD(this);
				DarKovCursor.DPFEIGDGFFM(this);
			}
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
		}
	}

	public override void ANFGKNDPANM(float PHLIBECGKMO)
	{
		PFBJJOHHOFM(AIAPLLMCJBH() && !OFKECPJNBNC());
	}

	private string HEFMKIFLEMD()
	{
		HKHELBDODBB.Clear();
		for (int i = 0; i < MKEHALFFIHG.Count; i++)
		{
			LKNPLACOLKF lKNPLACOLKF = MKEHALFFIHG.get_Item(i);
			if (lKNPLACOLKF != null && lKNPLACOLKF.EFLDKNCAHMI)
			{
				if (HKHELBDODBB.Length > 0)
				{
					HKHELBDODBB.Append("; ");
				}
				HKHELBDODBB.Append(CILFKBNHIKD(lKNPLACOLKF.HPJHGCMDJAB)).Append(' ').Append(lKNPLACOLKF.GHBEHEGIEJN);
			}
		}
		return HKHELBDODBB.ToString();
	}

	public bool HPCMDPPKMEG(EEFIHPPLCOE KAAFGNGLFGL)
	{
		for (int i = 0; i < MKEHALFFIHG.Count; i++)
		{
			LKNPLACOLKF lKNPLACOLKF = MKEHALFFIHG.get_Item(i);
			if (lKNPLACOLKF != null && lKNPLACOLKF.HPJHGCMDJAB == KAAFGNGLFGL && lKNPLACOLKF.DAFFKGOIDBM)
			{
				return true;
			}
		}
		return false;
	}

	public override void PAKCEIGMFDA()
	{
	}

	private LKNPLACOLKF AANPDPBNKHI(EEFIHPPLCOE KAAFGNGLFGL, CCKAKICGKCH EMONFLOJIAG)
	{
		for (int i = 0; i < MKEHALFFIHG.Count; i++)
		{
			LKNPLACOLKF lKNPLACOLKF = MKEHALFFIHG.get_Item(i);
			if (lKNPLACOLKF != null && CDAFCJBFIOD(KAAFGNGLFGL, EMONFLOJIAG, lKNPLACOLKF.HPJHGCMDJAB) && lKNPLACOLKF.DAFFKGOIDBM)
			{
				return lKNPLACOLKF;
			}
		}
		return null;
	}

	public static string CILFKBNHIKD(EEFIHPPLCOE KAAFGNGLFGL)
	{
		return KAAFGNGLFGL switch
		{
			EEFIHPPLCOE.Avg => "Avg", 
			EEFIHPPLCOE.Cutscene => "Cutscene", 
			EEFIHPPLCOE.CutsceneOpening => "CutsceneOpening", 
			EEFIHPPLCOE.Guide => "Guide", 
			_ => "Unknown", 
		};
	}

	public bool GKINMJIBCBN(EEFIHPPLCOE KAAFGNGLFGL, CCKAKICGKCH EMONFLOJIAG, out LKNPLACOLKF BEBJAKLBNOM)
	{
		BEBJAKLBNOM = AANPDPBNKHI(KAAFGNGLFGL, EMONFLOJIAG);
		return BEBJAKLBNOM == null;
	}

	public void GNCHLMIOCBK(LKNPLACOLKF IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA != null)
		{
			MKEHALFFIHG.Remove(IMJEPJKHLDA);
		}
	}

	public string DOIDMMLBOFG()
	{
		HKHELBDODBB.Clear();
		HKHELBDODBB.Append("stage sources=").Append(MKEHALFFIHG.Count);
		for (int i = 0; i < MKEHALFFIHG.Count; i++)
		{
			LKNPLACOLKF lKNPLACOLKF = MKEHALFFIHG.get_Item(i);
			if (lKNPLACOLKF != null)
			{
				HKHELBDODBB.Append('\n').Append("  ").Append(CILFKBNHIKD(lKNPLACOLKF.HPJHGCMDJAB));
				HKHELBDODBB.Append(" occupying=").Append(lKNPLACOLKF.DAFFKGOIDBM);
				HKHELBDODBB.Append(" handover=").Append(lKNPLACOLKF.EFLDKNCAHMI);
				HKHELBDODBB.Append(' ').Append(lKNPLACOLKF.GHBEHEGIEJN);
			}
		}
		return HKHELBDODBB.ToString();
	}
}
