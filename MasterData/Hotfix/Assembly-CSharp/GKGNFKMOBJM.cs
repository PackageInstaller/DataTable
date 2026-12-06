using System.Collections.Generic;
using GF.DarKov.Cutscene;
using UnityEngine;

internal sealed class GKGNFKMOBJM : KNOADMABPCE
{
	private Vector3 GDLEOKDBOJD;

	private float MAMHEBJEOJH;

	private int KHNPMOMNOPN;

	private bool PFPINDLPCHO;

	private string BGACDMALGBP;

	private readonly List<Vector3> OHFALBAKGLJ = new List<Vector3>();

	private int CGCMPLMIDKO;

	private bool JEBJHGCFFGJ;

	protected override void HEDCNIKFCDC()
	{
		if (DMAOAHJAFDP.LJOPGANNILO(BGACDMALGBP, GetType().Name, out var HIBJHKBGELE, out var _))
		{
			GDLEOKDBOJD = HIBJHKBGELE;
		}
		ONCCJEMAPMK oNCCJEMAPMK = FGHIOHCPJCF;
		if (oNCCJEMAPMK == null || !oNCCJEMAPMK.CBMHAIPELEG)
		{
			HJHNNCMCBGH();
			return;
		}
		if ((oNCCJEMAPMK.OBOBKOCLOLG & LJEDEACNLEH.Move) == 0)
		{
			HJHNNCMCBGH();
			return;
		}
		CGCMPLMIDKO = 0;
		JEBJHGCFFGJ = false;
		if (!JMEFGGHLHBI(oNCCJEMAPMK))
		{
			HJHNNCMCBGH();
		}
	}

	private void FOLJOAEGEBJ()
	{
		CGCMPLMIDKO++;
		if (CGCMPLMIDKO > OHFALBAKGLJ.Count)
		{
			PFPINDLPCHO = true;
		}
		else
		{
			JEBJHGCFFGJ = true;
		}
	}

	private bool JMEFGGHLHBI(ONCCJEMAPMK HLENOEFFOKD)
	{
		Vector3 iEELGIJIDAL = ((CGCMPLMIDKO < OHFALBAKGLJ.Count) ? OHFALBAKGLJ.get_Item(CGCMPLMIDKO) : GDLEOKDBOJD);
		return HLENOEFFOKD.PDPOEGBNICF(iEELGIJIDAL, MAMHEBJEOJH, KHNPMOMNOPN, FOLJOAEGEBJ);
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (PFPINDLPCHO || FGHIOHCPJCF is LOPOFCPMEJA { LADOMFNPHAO: not false })
		{
			HJHNNCMCBGH();
			return;
		}
		if (JEBJHGCFFGJ)
		{
			JEBJHGCFFGJ = false;
			ONCCJEMAPMK oNCCJEMAPMK = FGHIOHCPJCF;
			if (oNCCJEMAPMK == null || !oNCCJEMAPMK.CBMHAIPELEG || !JMEFGGHLHBI(oNCCJEMAPMK))
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[Cutscene] move mark leg rejected castId={MNKMFFOAJKA} leg={CGCMPLMIDKO}, settle to target");
				OOAKAOGIKNM();
				return;
			}
		}
		if (OLHCEDOOEKK > OLFFCCHBKAN && EIDGGGEBAME >= OLHCEDOOEKK - OLFFCCHBKAN)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[Cutscene] move mark deadline castId={MNKMFFOAJKA}, settle to target");
			OOAKAOGIKNM();
		}
	}

	protected override void CDONLEGFDCP(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		GDLEOKDBOJD = BLBAOLKJKLI.target.ToVector3();
		MAMHEBJEOJH = BLBAOLKJKLI.speed;
		KHNPMOMNOPN = BLBAOLKJKLI.speedGear;
		BGACDMALGBP = BLBAOLKJKLI.anchorName;
		OHFALBAKGLJ.Clear();
		List<DarKovCutsceneWaypoint> waypoints = BLBAOLKJKLI.waypoints;
		int num = 0;
		while (waypoints != null && num < waypoints.Count)
		{
			if (waypoints.get_Item(num) != null)
			{
				OHFALBAKGLJ.Add(waypoints.get_Item(num).p.ToVector3());
			}
			num++;
		}
	}

	protected override void JHLEKMLBHEP()
	{
		ONCCJEMAPMK oNCCJEMAPMK = FGHIOHCPJCF;
		if (oNCCJEMAPMK != null && oNCCJEMAPMK.CBMHAIPELEG)
		{
			oNCCJEMAPMK.GHLECOCMHFL();
			if ((oNCCJEMAPMK.OBOBKOCLOLG & LJEDEACNLEH.Place) != LJEDEACNLEH.None)
			{
				Vector3 vector = GDLEOKDBOJD - oNCCJEMAPMK.BMPKMJAHGJB;
				vector.y = 0f;
				Vector3 kJHBGFCCFCE = ((vector.sqrMagnitude > 0.0001f) ? vector.normalized : oNCCJEMAPMK.KEDKDBNFCJF);
				oNCCJEMAPMK.GMJCHGAKBMG(GDLEOKDBOJD, kJHBGFCCFCE);
			}
		}
	}
}
