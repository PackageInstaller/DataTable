using System;
using System.Collections.Generic;
using GF.DarKov.Cutscene;
using UnityEngine;

internal sealed class LNLCCKNODMO : ONCCJEMAPMK, PFDNDEHBKCH
{
	private const LJEDEACNLEH JBHHBOLOEEA = LJEDEACNLEH.Visible | LJEDEACNLEH.Face | LJEDEACNLEH.Anim | LJEDEACNLEH.Move;

	private const LJEDEACNLEH KDGFJGKEEDP = LJEDEACNLEH.Visible | LJEDEACNLEH.Face | LJEDEACNLEH.Anim;

	private HashSet<NOIBENINIII> OEEGDGFPAAE = new HashSet<NOIBENINIII>();

	private readonly int FCJGAJJLPCL;

	private NOIBENINIII DOELOLPEPAN;

	private LJEDEACNLEH DMFBHIGFGNB;

	private bool PMDMEFDACKA;

	private FNPDOFBLAOC MEGAICGCEKL;

	private BOKOLBABACJ EMGHMMDLHKD;

	private LPPHDHKPMPJ JHHEOGBAOCE;

	private bool GEOAFMLKPIG;

	private bool OPMPGKCPNFA;

	public OPJFGALNKKG LLKPMNHPHGD
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public int MNKMFFOAJKA => FCJGAJJLPCL;

	public INAFPMBCJEN MPGDGALNHOB
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public LJEDEACNLEH OBOBKOCLOLG => DMFBHIGFGNB;

	public bool CBMHAIPELEG
	{
		get
		{
			if (PMDMEFDACKA)
			{
				return DOELOLPEPAN != null;
			}
			return false;
		}
	}

	public bool BFKBGKHGFCM => true;

	public NOIBENINIII AIFIAHFDKEC => DOELOLPEPAN;

	public Transform MEEDMDMIPFM
	{
		get
		{
			if (DOELOLPEPAN == null || DOELOLPEPAN.NKGLAKNLJJM == null || DOELOLPEPAN.NKGLAKNLJJM.DIMLPEDMIBI == null)
			{
				return null;
			}
			return DOELOLPEPAN.NKGLAKNLJJM.DIMLPEDMIBI.FMFKPIGFEJD;
		}
	}

	public Vector3 BMPKMJAHGJB
	{
		get
		{
			if (DOELOLPEPAN == null)
			{
				return Vector3.zero;
			}
			return DOELOLPEPAN.FGFGFDDKLPC;
		}
	}

	public Vector3 KEDKDBNFCJF
	{
		get
		{
			if (DOELOLPEPAN == null)
			{
				return Vector3.forward;
			}
			return DOELOLPEPAN.KEDKDBNFCJF;
		}
	}

	public bool BDMJIKFEPGI(Vector3 KJHBGFCCFCE, float MKLGCENPBKL)
	{
		if (!HLJFBPKHDGB(LJEDEACNLEH.Face) || DOELOLPEPAN.OONPPDDLLNL == null)
		{
			return false;
		}
		if (!ODIHIBEIMKD(KJHBGFCCFCE, out var OALCPDCKBIL))
		{
			return false;
		}
		return EMGHMMDLHKD.Start(OALCPDCKBIL, MKLGCENPBKL);
	}

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (DOELOLPEPAN != null)
		{
			LJBLDNMMFJI();
			EMGHMMDLHKD.OKLKJLAPMGP(PHLIBECGKMO);
			if (MEGAICGCEKL != null)
			{
				MEGAICGCEKL.OKLKJLAPMGP(PHLIBECGKMO);
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		OOAKAOGIKNM();
		if (JHHEOGBAOCE != null)
		{
			JHHEOGBAOCE.KCCFLHAEGFG();
		}
		GEOAFMLKPIG = false;
		OPMPGKCPNFA = false;
		MEGAICGCEKL = null;
		EMGHMMDLHKD = null;
		JHHEOGBAOCE = null;
		DOELOLPEPAN = null;
		DMFBHIGFGNB = LJEDEACNLEH.None;
		PMDMEFDACKA = false;
	}

	public LNLCCKNODMO(int PPOBNPLCMNF)
	{
		FCJGAJJLPCL = PPOBNPLCMNF;
	}

	private string NEBNAIOIKML()
	{
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (gMHPHGGHCAL == null)
		{
			return "scene=(no entity mgr)";
		}
		gMHPHGGHCAL.CNLPBBCAOFO(GAOIAFMJJNA.EnemyEntity, ref OEEGDGFPAAE);
		int count = OEEGDGFPAAE.Count;
		gMHPHGGHCAL.CNLPBBCAOFO(GAOIAFMJJNA.NpcEntity, ref OEEGDGFPAAE);
		int count2 = OEEGDGFPAAE.Count;
		return $"scene=(alive enemy={count} npc={count2})";
	}

	public bool PDPOEGBNICF(Vector3 IEELGIJIDAL, float GMLNMKJCLGK, int AAJMLJNPOFE, Action MNPGOAFAJIL)
	{
		if (!HLJFBPKHDGB(LJEDEACNLEH.Move) || MEGAICGCEKL == null)
		{
			return false;
		}
		return MEGAICGCEKL.Start(IEELGIJIDAL, GMLNMKJCLGK, AAJMLJNPOFE, MNPGOAFAJIL);
	}

	public void OOAKAOGIKNM()
	{
		if (EMGHMMDLHKD != null)
		{
			EMGHMMDLHKD.OOAKAOGIKNM();
		}
		if (MEGAICGCEKL != null)
		{
			MEGAICGCEKL.OOAKAOGIKNM();
		}
	}

	private static bool BIBEELCPDMM(NOIBENINIII DKCCIKDMMLJ, uint ODILMPPAFDN)
	{
		if (DKCCIKDMMLJ == null)
		{
			return false;
		}
		if (DKCCIKDMMLJ.LCJGEJKPIFD != null && DKCCIKDMMLJ.LCJGEJKPIFD.GIBDKHGPEMH == ODILMPPAFDN)
		{
			return true;
		}
		if (DKCCIKDMMLJ.ABFIBOMEJBN != null)
		{
			return DKCCIKDMMLJ.ABFIBOMEJBN.OIOGIAAKIGN == ODILMPPAFDN;
		}
		return false;
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (HLJFBPKHDGB(LJEDEACNLEH.Visible))
		{
			JHHEOGBAOCE.FCHGPGONDMM(KGLHBNLBMMA);
		}
	}

	private void LJBLDNMMFJI()
	{
		if (MEEDMDMIPFM != null)
		{
			GEOAFMLKPIG = true;
		}
		else if (GEOAFMLKPIG && !OPMPGKCPNFA)
		{
			OPMPGKCPNFA = true;
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] scene actor view unloaded castId={FCJGAJJLPCL}, " + $"likely out of streaming radius {20f}");
			if (MEGAICGCEKL != null)
			{
				MEGAICGCEKL.OFCHJEBIIKP();
			}
		}
	}

	private NOIBENINIII COEJEBBDCGD(uint ODILMPPAFDN)
	{
		NOIBENINIII nOIBENINIII = null;
		foreach (NOIBENINIII item in OEEGDGFPAAE)
		{
			if (BIBEELCPDMM(item, ODILMPPAFDN) && (nOIBENINIII == null || item.DECAHODEMEC < nOIBENINIII.DECAHODEMEC))
			{
				nOIBENINIII = item;
			}
		}
		return nOIBENINIII;
	}

	public bool JLMICOGNMBA(IHONKHPGNMB JDNMKPCKAOB, DarKovCutsceneCastData CPKFOMPAIPO, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (CPKFOMPAIPO == null)
		{
			PGJKIKKCAPJ = "cast is null";
			return false;
		}
		NOIBENINIII nOIBENINIII = null;
		BEFKJIADOIA pickKind = (BEFKJIADOIA)CPKFOMPAIPO.pickKind;
		switch (pickKind)
		{
		case BEFKJIADOIA.MasterPlayer:
			nOIBENINIII = ((PHLALMOHEID.NJDAHKKCOKB != null) ? PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL : null);
			break;
		case BEFKJIADOIA.ByTemplateId:
			nOIBENINIII = JEDAFKECDEM(CPKFOMPAIPO.templateId);
			break;
		case BEFKJIADOIA.NearestToAnchor:
			nOIBENINIII = KKDECNFKMAP(IGOGEOFDPBA(CPKFOMPAIPO), CPKFOMPAIPO.templateId);
			break;
		case BEFKJIADOIA.FromContext:
			nOIBENINIII = ((JDNMKPCKAOB != null) ? (JDNMKPCKAOB.GDOHHOBOCBC(CPKFOMPAIPO.castId) ?? JDNMKPCKAOB.AGJAOKPOMFG) : null);
			break;
		default:
			PGJKIKKCAPJ = "unknown pickKind " + CPKFOMPAIPO.pickKind;
			return false;
		}
		if (nOIBENINIII == null)
		{
			PGJKIKKCAPJ = $"pick failed kind={pickKind} template={CPKFOMPAIPO.templateId} {NEBNAIOIKML()}";
			return false;
		}
		LJEDEACNLEH lJEDEACNLEH = PCNGHJFBPHH(nOIBENINIII.EOOGFICNNAN);
		if (lJEDEACNLEH == LJEDEACNLEH.None)
		{
			PGJKIKKCAPJ = "unsupported entity type " + nOIBENINIII.EOOGFICNNAN;
			return false;
		}
		AGBKMAHKKAE(nOIBENINIII, CPKFOMPAIPO.castId);
		DOELOLPEPAN = nOIBENINIII;
		DMFBHIGFGNB = lJEDEACNLEH;
		if (nOIBENINIII.EOOGFICNNAN == GAOIAFMJJNA.EnemyEntity)
		{
			MEGAICGCEKL = new BGAHCAKEBCK(nOIBENINIII);
		}
		else if (nOIBENINIII.EOOGFICNNAN == GAOIAFMJJNA.UnitCharacter)
		{
			MEGAICGCEKL = new OACAODPHMGP(nOIBENINIII, FCJGAJJLPCL);
		}
		EMGHMMDLHKD = new FKKJGDJFMGP(nOIBENINIII, FCJGAJJLPCL);
		JHHEOGBAOCE = new HPNPNDHDMAJ(nOIBENINIII, FCJGAJJLPCL);
		PMDMEFDACKA = true;
		return true;
	}

	private void EOKPEELPPAP(Vector3 BFJLIJLCNDM, uint ODILMPPAFDN, ref NOIBENINIII NECBFGMOMEM, ref float KIPPPFHEDIN)
	{
		foreach (NOIBENINIII item in OEEGDGFPAAE)
		{
			if (item != null && (ODILMPPAFDN == 0 || BIBEELCPDMM(item, ODILMPPAFDN)))
			{
				float sqrMagnitude = (item.FGFGFDDKLPC - BFJLIJLCNDM).sqrMagnitude;
				if (!(sqrMagnitude > KIPPPFHEDIN) && (sqrMagnitude != KIPPPFHEDIN || NECBFGMOMEM == null || item.DECAHODEMEC < NECBFGMOMEM.DECAHODEMEC))
				{
					KIPPPFHEDIN = sqrMagnitude;
					NECBFGMOMEM = item;
				}
			}
		}
	}

	public void GMJCHGAKBMG(Vector3 OPADFCOKLIM, Vector3 KJHBGFCCFCE)
	{
	}

	public void GHLECOCMHFL()
	{
		if (MEGAICGCEKL != null)
		{
			MEGAICGCEKL.OOAKAOGIKNM();
		}
	}

	private static LJEDEACNLEH PCNGHJFBPHH(GAOIAFMJJNA DEEFGAJACKE)
	{
		return DEEFGAJACKE switch
		{
			GAOIAFMJJNA.UnitCharacter => MCJJAMEHMOC.CCCHNOOEEGB(INAFPMBCJEN.Scene, BCJLKHJCCAL.Character), 
			GAOIAFMJJNA.EnemyEntity => MCJJAMEHMOC.CCCHNOOEEGB(INAFPMBCJEN.Scene, BCJLKHJCCAL.Enemy), 
			GAOIAFMJJNA.NpcEntity => MCJJAMEHMOC.CCCHNOOEEGB(INAFPMBCJEN.Scene, BCJLKHJCCAL.Npc), 
			_ => LJEDEACNLEH.None, 
		};
	}

	private bool HLJFBPKHDGB(LJEDEACNLEH LADEAMDNBOM)
	{
		if (PMDMEFDACKA && DOELOLPEPAN != null)
		{
			return (DMFBHIGFGNB & LADEAMDNBOM) != 0;
		}
		return false;
	}

	private Vector3 IGOGEOFDPBA(DarKovCutsceneCastData CPKFOMPAIPO)
	{
		if (DMAOAHJAFDP.LJOPGANNILO(CPKFOMPAIPO.pickAnchorName, $"sceneActor castId={FCJGAJJLPCL}", out var HIBJHKBGELE, out var _))
		{
			return HIBJHKBGELE;
		}
		return CPKFOMPAIPO.spawnPosition.ToVector3();
	}

	public bool JCAGGFOAOOJ(string MCIGEDGMPKK, int DBCJOJGIAGB, float JGKPMLJCJDL, Action AAFICHJBFAP)
	{
		if (!HLJFBPKHDGB(LJEDEACNLEH.Anim) || string.IsNullOrEmpty(MCIGEDGMPKK))
		{
			return false;
		}
		KOGLJBPFAHL kOGLJBPFAHL = ((DOELOLPEPAN.NKGLAKNLJJM != null && DOELOLPEPAN.NKGLAKNLJJM.DIMLPEDMIBI != null) ? DOELOLPEPAN.NKGLAKNLJJM.DIMLPEDMIBI.NNGDJJABHDA : null);
		if (kOGLJBPFAHL == null)
		{
			return false;
		}
		return kOGLJBPFAHL.PADJHECFOCO(MCIGEDGMPKK, DBCJOJGIAGB, JGKPMLJCJDL, AAFICHJBFAP) != null;
	}

	private static bool ODIHIBEIMKD(Vector3 MAFGBGEHLBJ, out Vector3 OALCPDCKBIL)
	{
		MAFGBGEHLBJ.y = 0f;
		if (MAFGBGEHLBJ.sqrMagnitude <= Mathf.Epsilon)
		{
			OALCPDCKBIL = Vector3.forward;
			return false;
		}
		OALCPDCKBIL = MAFGBGEHLBJ.normalized;
		return true;
	}

	private static void AGBKMAHKKAE(NOIBENINIII DKCCIKDMMLJ, int PPOBNPLCMNF)
	{
		NOIBENINIII nOIBENINIII = ((PHLALMOHEID.NJDAHKKCOKB != null) ? PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL : null);
		if (nOIBENINIII != null && nOIBENINIII != DKCCIKDMMLJ)
		{
			float num = Vector3.Distance(nOIBENINIII.FGFGFDDKLPC, DKCCIKDMMLJ.FGFGFDDKLPC);
			if (!(num <= 20f))
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[Cutscene] scene actor far from player castId={PPOBNPLCMNF} " + $"dist={num:F1} limit={20f}");
			}
		}
	}

	private NOIBENINIII KKDECNFKMAP(Vector3 BFJLIJLCNDM, uint ODILMPPAFDN)
	{
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (gMHPHGGHCAL == null)
		{
			return null;
		}
		NOIBENINIII NECBFGMOMEM = null;
		float KIPPPFHEDIN = float.MaxValue;
		gMHPHGGHCAL.CNLPBBCAOFO(GAOIAFMJJNA.EnemyEntity, ref OEEGDGFPAAE);
		EOKPEELPPAP(BFJLIJLCNDM, ODILMPPAFDN, ref NECBFGMOMEM, ref KIPPPFHEDIN);
		gMHPHGGHCAL.CNLPBBCAOFO(GAOIAFMJJNA.NpcEntity, ref OEEGDGFPAAE);
		EOKPEELPPAP(BFJLIJLCNDM, ODILMPPAFDN, ref NECBFGMOMEM, ref KIPPPFHEDIN);
		return NECBFGMOMEM;
	}

	private NOIBENINIII JEDAFKECDEM(uint ODILMPPAFDN)
	{
		if (ODILMPPAFDN == 0)
		{
			return null;
		}
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (gMHPHGGHCAL == null)
		{
			return null;
		}
		gMHPHGGHCAL.CNLPBBCAOFO(GAOIAFMJJNA.EnemyEntity, ref OEEGDGFPAAE);
		NOIBENINIII nOIBENINIII = COEJEBBDCGD(ODILMPPAFDN);
		if (nOIBENINIII != null)
		{
			return nOIBENINIII;
		}
		gMHPHGGHCAL.CNLPBBCAOFO(GAOIAFMJJNA.NpcEntity, ref OEEGDGFPAAE);
		return COEJEBBDCGD(ODILMPPAFDN);
	}

	public bool EFOFNHDAKPN(IHONKHPGNMB JDNMKPCKAOB, DarKovCutsceneCastData CPKFOMPAIPO, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		return true;
	}
}
