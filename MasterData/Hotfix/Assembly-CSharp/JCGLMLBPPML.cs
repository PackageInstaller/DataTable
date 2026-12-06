using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class JCGLMLBPPML
{
	private int KABDNJFGKME;

	private IJIDKEDBJCD DJNJAFJFIDM;

	private JCGLMLBPPML[] BMICGHECFFG;

	private JCGLMLBPPML NMMILDIJDLE;

	private List<CIDDPPHIJKJ> GJADODNENDL;

	private float HPAOEKPHOJO = float.NegativeInfinity;

	private int LIIAEDJDEMG;

	private int JFDBEBMJNEE;

	private bool KFPCLLJCCPD;

	[CompilerGenerated]
	private Bounds KLJKKOBGBAC__BackingField;

	public Bounds DFADCJIPDON
	{
		[CompilerGenerated]
		get
		{
			return KLJKKOBGBAC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KLJKKOBGBAC__BackingField = value;
		}
	}

	public void IJNIIGKFAFM(CIDDPPHIJKJ KILFPECINGN)
	{
		if (PBNCPDBLOJH())
		{
			for (int i = 0; i < BMICGHECFFG.Length; i++)
			{
				float num = Mathf.Max(BMICGHECFFG[i].HPAOEKPHOJO, 0f);
				if (CFCOGMBGBAD.FADDPAHOPEG(BMICGHECFFG[i].DFADCJIPDON, KILFPECINGN.BEGGJMADLDC, KILFPECINGN.EAEOCKOMKAO + num))
				{
					BMICGHECFFG[i].IJNIIGKFAFM(KILFPECINGN);
				}
				else
				{
					BMICGHECFFG[i].JMODKPPJGGJ(KILFPECINGN);
				}
			}
		}
		else
		{
			ILBJPFFGIKA(KILFPECINGN);
		}
	}

	public void OODEOPKPCEB()
	{
		if (PBNCPDBLOJH())
		{
			for (int i = 0; i < BMICGHECFFG.Length; i++)
			{
				BMICGHECFFG[i].OODEOPKPCEB();
			}
			return;
		}
		DJNJAFJFIDM.MKBACBHADCP = true;
		if (GJADODNENDL == null)
		{
			return;
		}
		for (int num = GJADODNENDL.Count - 1; num >= 0; num--)
		{
			CIDDPPHIJKJ cIDDPPHIJKJ = GJADODNENDL.get_Item(num);
			if (cIDDPPHIJKJ.BPJPNHDIOGJ)
			{
				GIFNBCLLOAB(num, cIDDPPHIJKJ);
				DJNJAFJFIDM.MJJAINOHKDH(cIDDPPHIJKJ);
			}
			else if (!DFADCJIPDON.Intersects(cIDDPPHIJKJ.LAKLPDAJBDB))
			{
				GIFNBCLLOAB(num, cIDDPPHIJKJ);
				DJNJAFJFIDM.GNNIDNCHKBM(cIDDPPHIJKJ);
			}
		}
	}

	public void MDJGHELLFPI(CIDDPPHIJKJ KILFPECINGN)
	{
		bool flag = false;
		if (KABDNJFGKME < DJNJAFJFIDM.OOEDCAEDMPH && !KFPCLLJCCPD)
		{
			GHOGGEIPNCN();
		}
		if (KFPCLLJCCPD)
		{
			for (int i = 0; i < BMICGHECFFG.Length; i++)
			{
				JCGLMLBPPML jCGLMLBPPML = BMICGHECFFG[i];
				if (jCGLMLBPPML.DFADCJIPDON.Intersects(KILFPECINGN.LAKLPDAJBDB))
				{
					jCGLMLBPPML.MDJGHELLFPI(KILFPECINGN);
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			DJNJAFJFIDM.MKBACBHADCP = true;
			FEHOFIPDOFP(KILFPECINGN);
		}
	}

	private float CDBPAOGDJPC()
	{
		HPAOEKPHOJO = float.NegativeInfinity;
		if (BMICGHECFFG != null)
		{
			JCGLMLBPPML[] bMICGHECFFG = BMICGHECFFG;
			foreach (JCGLMLBPPML jCGLMLBPPML in bMICGHECFFG)
			{
				HPAOEKPHOJO = Mathf.Max(HPAOEKPHOJO, jCGLMLBPPML.NBBMFIPGBIA());
			}
		}
		return HPAOEKPHOJO;
	}

	private float LDDKGPLHHOB()
	{
		HPAOEKPHOJO = float.NegativeInfinity;
		if (GJADODNENDL != null && GJADODNENDL.Count > 0)
		{
			foreach (CIDDPPHIJKJ item in GJADODNENDL)
			{
				if (!item.BPJPNHDIOGJ)
				{
					HPAOEKPHOJO = Mathf.Max(HPAOEKPHOJO, item.LAKLPDAJBDB.extents.magnitude);
				}
			}
		}
		return HPAOEKPHOJO;
	}

	private void FEHOFIPDOFP(CIDDPPHIJKJ KILFPECINGN)
	{
		if (GJADODNENDL.Count == 0)
		{
			NMMILDIJDLE?.KCCIDJEOHEN(JFDBEBMJNEE);
		}
		GJADODNENDL.Add(KILFPECINGN);
		KILFPECINGN.ANIMILJOMII(this);
	}

	private void KCCIDJEOHEN(int JFDBEBMJNEE)
	{
		bool flag = LIIAEDJDEMG == 0;
		LIIAEDJDEMG |= 1 << JFDBEBMJNEE;
		if (flag)
		{
			NMMILDIJDLE?.KCCIDJEOHEN(this.JFDBEBMJNEE);
		}
	}

	public float NBBMFIPGBIA()
	{
		if (PBNCPDBLOJH())
		{
			return HPAOEKPHOJO = CDBPAOGDJPC();
		}
		return HPAOEKPHOJO = LDDKGPLHHOB();
	}

	private void GHOGGEIPNCN()
	{
		if (BMICGHECFFG == null)
		{
			BMICGHECFFG = new JCGLMLBPPML[4];
		}
		LIIAEDJDEMG = 0;
		int gAJPCGHJGAL = 0;
		for (int i = -1; i <= 1; i += 2)
		{
			for (int j = -1; j <= 1; j += 2)
			{
				Vector3 vector = new Vector3(DFADCJIPDON.size.x * 0.25f * (float)i, 0f, DFADCJIPDON.size.z * 0.25f * (float)j);
				Vector3 size = new Vector3(DFADCJIPDON.size.x * 0.5f, 10f, DFADCJIPDON.size.z * 0.5f);
				Bounds dFADCJIPDON = new Bounds(DFADCJIPDON.center + vector, size);
				JCGLMLBPPML jCGLMLBPPML = DJNJAFJFIDM.CBJBNKIAHFI(gAJPCGHJGAL, dFADCJIPDON, KABDNJFGKME + 1, DJNJAFJFIDM, this);
				BMICGHECFFG[gAJPCGHJGAL++] = jCGLMLBPPML;
			}
		}
		KFPCLLJCCPD = true;
	}

	public void ILBJPFFGIKA(CIDDPPHIJKJ KILFPECINGN)
	{
		foreach (CIDDPPHIJKJ item in GJADODNENDL)
		{
			if (KILFPECINGN != item)
			{
				if (!KILFPECINGN.FADDPAHOPEG(item))
				{
					KILFPECINGN.NEIDPFDFIKL(PIEJCMLCBBL: false, item);
				}
				else
				{
					KILFPECINGN.NEIDPFDFIKL(PIEJCMLCBBL: true, item);
				}
			}
		}
	}

	public void OEPGPPIDECH()
	{
		if (GJADODNENDL.Count != 0)
		{
			Gizmos.color = Color.blue;
			Gizmos.DrawWireCube(DFADCJIPDON.center, DFADCJIPDON.size);
		}
		else
		{
			Gizmos.color = Color.gray;
			Gizmos.DrawWireCube(DFADCJIPDON.center, DFADCJIPDON.size);
		}
		if (PBNCPDBLOJH())
		{
			JCGLMLBPPML[] bMICGHECFFG = BMICGHECFFG;
			for (int i = 0; i < bMICGHECFFG.Length; i++)
			{
				bMICGHECFFG[i].OEPGPPIDECH();
			}
			return;
		}
		foreach (CIDDPPHIJKJ item in GJADODNENDL)
		{
			if (item.HNMCDKGMOMG)
			{
				Gizmos.color = Color.blue;
				Gizmos.DrawCube(item.LAKLPDAJBDB.center, item.LAKLPDAJBDB.size);
			}
			else
			{
				Gizmos.color = (BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.HNCPFIMANAO.MOBCBGGNBDI(item) ? Color.green : Color.red);
				Gizmos.DrawCube(item.LAKLPDAJBDB.center, item.LAKLPDAJBDB.size);
			}
		}
	}

	private bool PBNCPDBLOJH()
	{
		return LIIAEDJDEMG > 0;
	}

	private void GIFNBCLLOAB(int JFDBEBMJNEE, CIDDPPHIJKJ KILFPECINGN)
	{
		GJADODNENDL.RemoveAt(JFDBEBMJNEE);
		if (GJADODNENDL.Count == 0)
		{
			NMMILDIJDLE?.MAEAMKGLKIG(this.JFDBEBMJNEE);
		}
		KILFPECINGN.ANIMILJOMII(null);
	}

	public void JMODKPPJGGJ(CIDDPPHIJKJ KILFPECINGN)
	{
		if (PBNCPDBLOJH())
		{
			for (int i = 0; i < BMICGHECFFG.Length; i++)
			{
				BMICGHECFFG[i].JMODKPPJGGJ(KILFPECINGN);
			}
			return;
		}
		foreach (CIDDPPHIJKJ item in GJADODNENDL)
		{
			if (KILFPECINGN != item && !KILFPECINGN.FADDPAHOPEG(item))
			{
				KILFPECINGN.NEIDPFDFIKL(PIEJCMLCBBL: false, item);
			}
		}
	}

	private void MAEAMKGLKIG(int JFDBEBMJNEE)
	{
		if (LIIAEDJDEMG <= 0)
		{
			return;
		}
		LIIAEDJDEMG &= ~(1 << JFDBEBMJNEE);
		if (LIIAEDJDEMG <= 0)
		{
			for (int i = 0; i < BMICGHECFFG.Length; i++)
			{
				DJNJAFJFIDM.NDPJHHFBFMA(BMICGHECFFG[i]);
			}
			KFPCLLJCCPD = false;
			NMMILDIJDLE?.MAEAMKGLKIG(this.JFDBEBMJNEE);
		}
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, Bounds DFADCJIPDON, int KABDNJFGKME, IJIDKEDBJCD OPAMHLMAHEE, JCGLMLBPPML NMMILDIJDLE)
	{
		this.KABDNJFGKME = KABDNJFGKME;
		this.DFADCJIPDON = DFADCJIPDON;
		DJNJAFJFIDM = OPAMHLMAHEE;
		this.NMMILDIJDLE = NMMILDIJDLE;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		if (GJADODNENDL == null)
		{
			GJADODNENDL = new List<CIDDPPHIJKJ>(10);
		}
		else
		{
			GJADODNENDL.Clear();
		}
		HPAOEKPHOJO = float.NegativeInfinity;
	}
}
