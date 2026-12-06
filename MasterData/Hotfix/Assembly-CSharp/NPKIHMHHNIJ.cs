using System;
using UnityEngine;

public sealed class NPKIHMHHNIJ : GFPKAOMCCAD
{
	private const string JOAEILPNGLN = "Assets/Config/Darkov/IobjTimeline/";

	private readonly string BOEODLDJNNO;

	public sealed override void CGOLMBEAJIA(NOIBENINIII DKCCIKDMMLJ)
	{
		if (string.IsNullOrEmpty(BOEODLDJNNO))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[EquipSpGun] Timeline prefab name is empty, performance aborted");
			return;
		}
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII == null || nOIBENINIII.FEFHBDAHJNK == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[EquipSpGun] Current player or PerformComp is unavailable, performance aborted");
			return;
		}
		string text = (BOEODLDJNNO.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase) ? BOEODLDJNNO : (BOEODLDJNNO + ".prefab"));
		string iPHKEPIABKB = "Assets/Config/Darkov/IobjTimeline/" + text;
		Transform transform = DKCCIKDMMLJ.DIMLPEDMIBI.FMFKPIGFEJD;
		PJOIKHJECGH pJOIKHJECGH = new PJOIKHJECGH();
		pJOIKHJECGH.JEKAPBCHDAD(new EKECIPKEBGA(iPHKEPIABKB, transform.position, transform.rotation));
		nOIBENINIII.FEFHBDAHJNK.PADJHECFOCO(pJOIKHJECGH);
	}

	public NPKIHMHHNIJ(string OEGJLBAHNMI)
	{
		BOEODLDJNNO = OEGJLBAHNMI?.Trim();
	}
}
