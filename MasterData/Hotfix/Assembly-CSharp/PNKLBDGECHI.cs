using System.Collections.Generic;
using GF.DarKov.Cutscene;
using UnityEngine;

internal sealed class PNKLBDGECHI : KNOADMABPCE
{
	private struct FLACPPGMCAK
	{
		public float FGHOGOPGPKH;

		public Vector3 BMPKMJAHGJB;

		public Quaternion MBBACMGANGM;

		public string HPKLCLNLKNL;

		public float DAMPHEOKIEN;
	}

	private readonly List<FLACPPGMCAK> LHGJAAAEAKC = new List<FLACPPGMCAK>();

	private int MHLLDJPGMAP;

	private bool HAEHLOIDEGJ;

	private float EKOJMBAKDJH;

	private Vector3 MMCIOCAAPDA;

	private bool EHOIPPLMNDD;

	protected override void HEDCNIKFCDC()
	{
		if (LHGJAAAEAKC.Count == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] 运镜节点没有机位点,本节点不产生任何运动");
			return;
		}
		for (int i = 0; i < LHGJAAAEAKC.Count; i++)
		{
			if (DMAOAHJAFDP.LJOPGANNILO(LHGJAAAEAKC.get_Item(i).HPKLCLNLKNL, GetType().Name, out var HIBJHKBGELE, out var NHLPKFFGLCK))
			{
				FLACPPGMCAK value = LHGJAAAEAKC.get_Item(i);
				value.BMPKMJAHGJB = HIBJHKBGELE;
				value.MBBACMGANGM = Quaternion.Euler(NHLPKFFGLCK);
				LHGJAAAEAKC.set_Item(i, value);
			}
		}
		FADFKMOAJAG fADFKMOAJAG = ((CAPOIBMIJAF != null) ? CAPOIBMIJAF.LFNEJHCPPCK : null);
		if (fADFKMOAJAG == null)
		{
			return;
		}
		if (!fADFKMOAJAG.JMPMDLNJKKJ)
		{
			if (HAEHLOIDEGJ)
			{
				fADFKMOAJAG.LOIIOBLCEGL(LHGJAAAEAKC.get_Item(0).BMPKMJAHGJB, null);
			}
			else
			{
				fADFKMOAJAG.KIOMHMGBHLJ(LHGJAAAEAKC.get_Item(0).BMPKMJAHGJB, LHGJAAAEAKC.get_Item(0).MBBACMGANGM);
			}
		}
		if (!HAEHLOIDEGJ)
		{
			fADFKMOAJAG.MLCBIPNBJLE(null, null);
		}
		EKOJMBAKDJH = fADFKMOAJAG.BJJCMMIKCGG;
		PFOPACIPGBM(0f);
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		float num = OLHCEDOOEKK - OLFFCCHBKAN;
		float dEFOAMHMDLH = ((num > 0f) ? Mathf.Clamp01(EIDGGGEBAME / num) : 1f);
		PFOPACIPGBM(dEFOAMHMDLH);
	}

	protected override void CDONLEGFDCP(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		LHGJAAAEAKC.Clear();
		MHLLDJPGMAP = BLBAOLKJKLI.ease;
		HAEHLOIDEGJ = BLBAOLKJKLI.cameraMode == 1;
		List<DarKovCutsceneCameraPoint> points = BLBAOLKJKLI.points;
		if (points == null)
		{
			return;
		}
		FLACPPGMCAK item = default;
		for (int i = 0; i < points.Count; i++)
		{
			DarKovCutsceneCameraPoint darKovCutsceneCameraPoint = points.get_Item(i);
			if (darKovCutsceneCameraPoint != null)
			{
				item.FGHOGOPGPKH = darKovCutsceneCameraPoint.t;
				item.BMPKMJAHGJB = darKovCutsceneCameraPoint.position.ToVector3();
				item.MBBACMGANGM = Quaternion.Euler(darKovCutsceneCameraPoint.euler.ToVector3());
				item.HPKLCLNLKNL = ((darKovCutsceneCameraPoint.anchorName != null) ? darKovCutsceneCameraPoint.anchorName : string.Empty);
				item.DAMPHEOKIEN = darKovCutsceneCameraPoint.fov;
				LHGJAAAEAKC.Add(item);
			}
		}
	}

	private float FFNDLEHIPEH(FLACPPGMCAK PLBJLNMMDCI)
	{
		if (!(PLBJLNMMDCI.DAMPHEOKIEN > 0f))
		{
			return EKOJMBAKDJH;
		}
		return PLBJLNMMDCI.DAMPHEOKIEN;
	}

	protected override void JHLEKMLBHEP()
	{
		PFOPACIPGBM(1f);
	}

	private void PFOPACIPGBM(float DEFOAMHMDLH)
	{
		FADFKMOAJAG fADFKMOAJAG = ((CAPOIBMIJAF != null) ? CAPOIBMIJAF.LFNEJHCPPCK : null);
		if (fADFKMOAJAG != null && LHGJAAAEAKC.Count != 0)
		{
			NNANHFAGKBI(DEFOAMHMDLH, out var OPADFCOKLIM, out var LLKOLAIIBDB, out var LNCKHOIOCCK);
			if (HAEHLOIDEGJ)
			{
				fADFKMOAJAG.KGCFLHBIACL(OPADFCOKLIM);
			}
			else
			{
				fADFKMOAJAG.MLCBIPNBJLE(null, null);
				fADFKMOAJAG.BLABHFLGDMK(OPADFCOKLIM, LLKOLAIIBDB);
			}
			fADFKMOAJAG.NFOIIMBNDPP(LNCKHOIOCCK);
			if (!EHOIPPLMNDD || (OPADFCOKLIM - MMCIOCAAPDA).sqrMagnitude >= 25f)
			{
				CAPOIBMIJAF.LBMEHMLLPGF(OPADFCOKLIM);
				MMCIOCAAPDA = OPADFCOKLIM;
				EHOIPPLMNDD = true;
			}
		}
	}

	private void NNANHFAGKBI(float DEFOAMHMDLH, out Vector3 OPADFCOKLIM, out Quaternion LLKOLAIIBDB, out float LNCKHOIOCCK)
	{
		FLACPPGMCAK pLBJLNMMDCI = LHGJAAAEAKC.get_Item(0);
		if (LHGJAAAEAKC.Count == 1 || DEFOAMHMDLH <= pLBJLNMMDCI.FGHOGOPGPKH)
		{
			OPADFCOKLIM = pLBJLNMMDCI.BMPKMJAHGJB;
			LLKOLAIIBDB = pLBJLNMMDCI.MBBACMGANGM;
			LNCKHOIOCCK = FFNDLEHIPEH(pLBJLNMMDCI);
			return;
		}
		FLACPPGMCAK pLBJLNMMDCI2 = LHGJAAAEAKC.get_Item(LHGJAAAEAKC.Count - 1);
		if (DEFOAMHMDLH >= pLBJLNMMDCI2.FGHOGOPGPKH)
		{
			OPADFCOKLIM = pLBJLNMMDCI2.BMPKMJAHGJB;
			LLKOLAIIBDB = pLBJLNMMDCI2.MBBACMGANGM;
			LNCKHOIOCCK = FFNDLEHIPEH(pLBJLNMMDCI2);
			return;
		}
		for (int i = 0; i < LHGJAAAEAKC.Count - 1; i++)
		{
			FLACPPGMCAK pLBJLNMMDCI3 = LHGJAAAEAKC.get_Item(i);
			FLACPPGMCAK pLBJLNMMDCI4 = LHGJAAAEAKC.get_Item(i + 1);
			if (!(DEFOAMHMDLH > pLBJLNMMDCI4.FGHOGOPGPKH))
			{
				float num = pLBJLNMMDCI4.FGHOGOPGPKH - pLBJLNMMDCI3.FGHOGOPGPKH;
				float t = ((num > 0f) ? Mathf.Clamp01((DEFOAMHMDLH - pLBJLNMMDCI3.FGHOGOPGPKH) / num) : 1f);
				if (MHLLDJPGMAP == 1)
				{
					t = Mathf.SmoothStep(0f, 1f, t);
				}
				OPADFCOKLIM = Vector3.Lerp(pLBJLNMMDCI3.BMPKMJAHGJB, pLBJLNMMDCI4.BMPKMJAHGJB, t);
				LLKOLAIIBDB = Quaternion.Slerp(pLBJLNMMDCI3.MBBACMGANGM, pLBJLNMMDCI4.MBBACMGANGM, t);
				LNCKHOIOCCK = Mathf.Lerp(FFNDLEHIPEH(pLBJLNMMDCI3), FFNDLEHIPEH(pLBJLNMMDCI4), t);
				return;
			}
		}
		OPADFCOKLIM = pLBJLNMMDCI2.BMPKMJAHGJB;
		LLKOLAIIBDB = pLBJLNMMDCI2.MBBACMGANGM;
		LNCKHOIOCCK = FFNDLEHIPEH(pLBJLNMMDCI2);
	}
}
