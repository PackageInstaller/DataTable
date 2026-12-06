using System;
using System.Collections.Generic;
using System.Text;
using GF.DarKov;
using GF2.FixedMath;
using UnityEngine;

internal static class BBKMJOEJEMP
{
	private static readonly DNKPGHODBLK EPMNDLAKFPL = new DNKPGHODBLK();

	private const float GIBMOLNPDJE = 2f;

	public static bool ILKFHIFMGAJ(ENDHLKKDEPG JDNMKPCKAOB, NOIBENINIII AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null && LKFGCGMLDHA(JDNMKPCKAOB, out var CJFMNDPGOAJ) && CJFMNDPGOAJ != 0)
		{
			return AGFOOEIJDHF.DECAHODEMEC == CJFMNDPGOAJ;
		}
		return false;
	}

	private static bool DPDOHIPGLMB(Vector3 HIBJHKBGELE, Vector3 AKOPIEPIMGE)
	{
		if (new Vector2(HIBJHKBGELE.x - AKOPIEPIMGE.x, HIBJHKBGELE.z - AKOPIEPIMGE.z).magnitude <= 2f)
		{
			return Mathf.Abs(HIBJHKBGELE.y - AKOPIEPIMGE.y) <= 1.5f;
		}
		return false;
	}

	public static bool ILIJIMKLBNC(out Vector3 HIBJHKBGELE)
	{
		HIBJHKBGELE = Vector3.zero;
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			return false;
		}
		HIBJHKBGELE = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		return true;
	}

	public static bool KECDMIHNBGL(NCKPFMJOBJH HEPBDCAFMOL, out Vector3 HIBJHKBGELE)
	{
		HIBJHKBGELE = Vector3.zero;
		DNGICGIPFCF dNGICGIPFCF = HEPBDCAFMOL?.EMHAJOBFCCA;
		if (dNGICGIPFCF != null)
		{
			return MKMOBCJMKND.PJLPKNLMIEL<Vector3>(dNGICGIPFCF, "combat_return_pos", out HIBJHKBGELE);
		}
		return false;
	}

	public static bool FILBKLLDANB(NOIBENINIII AGFOOEIJDHF, uint HMBMEJLFHFK, int HFJDIJMJKPO, out uint BMHIEPEKHLP)
	{
		BMHIEPEKHLP = 0u;
		if (HFJDIJMJKPO == -1)
		{
			BMHIEPEKHLP = HMBMEJLFHFK;
			return BMHIEPEKHLP != 0;
		}
		if (HFJDIJMJKPO < 0 || AGFOOEIJDHF == null)
		{
			return false;
		}
		FHCOGMKFCOD fHCOGMKFCOD = AGFOOEIJDHF.LCJGEJKPIFD?.AKFBPHIKGDJ;
		if (fHCOGMKFCOD == null && AGFOOEIJDHF.ABFIBOMEJBN != null && AGFOOEIJDHF.ABFIBOMEJBN.ONACGFGNJJF != 0)
		{
			fHCOGMKFCOD = LKPKEOCIFAI.KBIPJHOOKDL.GetDataById(AGFOOEIJDHF.ABFIBOMEJBN.ONACGFGNJJF);
		}
		if (fHCOGMKFCOD?.AFOODPIFHKD == null || HFJDIJMJKPO >= fHCOGMKFCOD.AFOODPIFHKD.Count)
		{
			return false;
		}
		BMHIEPEKHLP = fHCOGMKFCOD.AFOODPIFHKD[HFJDIJMJKPO];
		return BMHIEPEKHLP != 0;
	}

	private static bool GLGPOGPKIDE(uint MJLGNMONAGI)
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(MJLGNMONAGI);
		if (nOIBENINIII == null)
		{
			nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN?.EGBCBDMBDLM(MJLGNMONAGI);
		}
		return nOIBENINIII?.IGIGMFBACPM ?? false;
	}

	private static void KDBNJBFLNOK(NCKPFMJOBJH HEPBDCAFMOL, long FIHPLOLFMNI, bool AGPLCMIDIGI, string PHJFKNCFFCG)
	{
		DNGICGIPFCF dNGICGIPFCF = HEPBDCAFMOL?.EMHAJOBFCCA;
		EFNJNPDBIBH eFNJNPDBIBH = HEPBDCAFMOL?.FFEMOGKDGLP();
		if (dNGICGIPFCF == null || eFNJNPDBIBH == null)
		{
			return;
		}
		if (dNGICGIPFCF.EJFKOLNJNDA("tar_list", out var IMBDBDFDNLH) && IMBDBDFDNLH is IICMEALJOAC iICMEALJOAC)
		{
			iICMEALJOAC.NIJCKENBIHJ();
		}
		dNGICGIPFCF.BPHECINOEEH("rec_tar");
		dNGICGIPFCF.BPHECINOEEH("rec_tar_omni_time");
		dNGICGIPFCF.BPHECINOEEH("lkp");
		dNGICGIPFCF.BPHECINOEEH("tls");
		eFNJNPDBIBH.CAHPOICEFNI();
		NOIBENINIII aGFOOEIJDHF = HEPBDCAFMOL.IPDNKGEFHAN();
		long num = HEPBDCAFMOL.OGFJJJNPFAM();
		long num2 = HEPBDCAFMOL.CNFHLMJFGAJ();
		if (num <= 0 || !OPPPCKPHBKM(HEPBDCAFMOL, out var HIBJHKBGELE))
		{
			OOIOCDECABA(aGFOOEIJDHF, "targets cleared (" + PHJFKNCFFCG + "), no entry to return to");
			return;
		}
		if (!eFNJNPDBIBH.LGPCHEGANHC(num2))
		{
			dNGICGIPFCF.FEFCMDCNIAL("combat_return_pos", HIBJHKBGELE);
		}
		eFNJNPDBIBH.HFJEOMNJEON(num2, num2 + Math.Max(0L, FIHPLOLFMNI) * num / 1000, AGPLCMIDIGI);
		OOIOCDECABA(aGFOOEIJDHF, string.Format("targets cleared ({0}), return to {1} (timeout {2}ms{3})", PHJFKNCFFCG, IGGCKLCAHNF(HIBJHKBGELE), FIHPLOLFMNI, AGPLCMIDIGI ? ", cap released" : ""));
	}

	private static bool AMCIOEBOCGI(object IMBDBDFDNLH, out uint FJLPDJOIEAI)
	{
		FJLPDJOIEAI = 0u;
		if (IMBDBDFDNLH == null)
		{
			return false;
		}
		try
		{
			FJLPDJOIEAI = Convert.ToUInt32(IMBDBDFDNLH);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static bool DIGJDBHGEDO(NCKPFMJOBJH HEPBDCAFMOL)
	{
		if (HEPBDCAFMOL?.NOBFIIIHBAO() is GIPJDDMBGLJ gIPJDDMBGLJ && gIPJDDMBGLJ.NAIEIHGHFDE() is GLCOBLDMFIF gLCOBLDMFIF)
		{
			return gLCOBLDMFIF.HANPADACAEC().ABAGPCLKKKO() != null;
		}
		return false;
	}

	private static void BEAFPBJPLIJ(NCKPFMJOBJH OCFPBMHKNFO)
	{
		if (OPPPCKPHBKM(OCFPBMHKNFO, out var _) && !KHPIFCHNIOB(OCFPBMHKNFO))
		{
			NOIBENINIII nOIBENINIII = OCFPBMHKNFO.IPDNKGEFHAN();
			KFECHLDADKN kFECHLDADKN = nOIBENINIII.LCJGEJKPIFD?.KIAFNNOHBHN;
			if (kFECHLDADKN != null)
			{
				kFECHLDADKN.EOHADFKAOCK();
				OOIOCDECABA(nOIBENINIII, "leash cycle complete: squad entry removed");
			}
			else
			{
				OCFPBMHKNFO.EMHAJOBFCCA.BPHECINOEEH("combat_entry_pos");
				OOIOCDECABA(nOIBENINIII, "leash cycle complete: entry removed");
			}
		}
	}

	public static bool ILKFHIFMGAJ(NCKPFMJOBJH HEPBDCAFMOL)
	{
		NOIBENINIII nOIBENINIII = HEPBDCAFMOL?.IPDNKGEFHAN();
		if (nOIBENINIII != null && LKFGCGMLDHA(HEPBDCAFMOL, out var CJFMNDPGOAJ) && CJFMNDPGOAJ != 0)
		{
			return nOIBENINIII.DECAHODEMEC == CJFMNDPGOAJ;
		}
		return false;
	}

	private static bool LOBBDOJOFHJ(NCKPFMJOBJH HEPBDCAFMOL)
	{
		if (HEPBDCAFMOL == null)
		{
			return false;
		}
		return HEPBDCAFMOL.FFEMOGKDGLP()?.LGPCHEGANHC(HEPBDCAFMOL.CNFHLMJFGAJ()) == true;
	}

	public static bool FMEFIHNDGDO(DDAGPFOHOGC HAGMMFDBFLI, string JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		if (HAGMMFDBFLI == null || !HAGMMFDBFLI.EJFKOLNJNDA("squad_member_list", out var IMBDBDFDNLH2) || !(IMBDBDFDNLH2 is List<uint> list))
		{
			return false;
		}
		foreach (uint item in list)
		{
			NOIBENINIII nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN.FCADPJACLIC(item);
			if (nOIBENINIII?.BLLNJPPEOKF?.EMHAJOBFCCA != null)
			{
				nOIBENINIII.BLLNJPPEOKF.EMHAJOBFCCA.FEFCMDCNIAL(JJHIEGJDPCP, IMBDBDFDNLH);
			}
		}
		return true;
	}

	public static void NLHEFGPAAPP(NCKPFMJOBJH HEPBDCAFMOL, string KAAFGNGLFGL, string GLGNFCLLIKL)
	{
		if (HEPBDCAFMOL != null)
		{
			IKOOONCBKGC iKOOONCBKGC = DMAIBPDOCDD.OGEJIHNMBNJ;
			if (iKOOONCBKGC != null && iKOOONCBKGC.ALJKMEEBECK)
			{
				HEPBDCAFMOL.CAMGNDEFOLC().LDLOOKIHCMO(HEPBDCAFMOL.CNFHLMJFGAJ(), OMHIICNDGBA.FJGEBJEBPJG, KAAFGNGLFGL, GLGNFCLLIKL, CNDIBCMHBNL(HEPBDCAFMOL));
			}
		}
	}

	public static bool POJMCGNDAFN(ENDHLKKDEPG JDNMKPCKAOB, NCKPFMJOBJH HEPBDCAFMOL, out DDAGPFOHOGC BGJBICACLDE)
	{
		BGJBICACLDE = JDNMKPCKAOB?.KMINPCPMAPL;
		if (BGJBICACLDE != null)
		{
			return true;
		}
		BGJBICACLDE = HEPBDCAFMOL?.EMHAJOBFCCA;
		return BGJBICACLDE != null;
	}

	public static void HKIEDNPOADO(NCKPFMJOBJH HEPBDCAFMOL)
	{
		NOIBENINIII nOIBENINIII = HEPBDCAFMOL?.IPDNKGEFHAN();
		DNGICGIPFCF dNGICGIPFCF = HEPBDCAFMOL?.EMHAJOBFCCA;
		if (nOIBENINIII == null || dNGICGIPFCF == null)
		{
			return;
		}
		if (OPPPCKPHBKM(HEPBDCAFMOL, out var HIBJHKBGELE) && KHPIFCHNIOB(HEPBDCAFMOL))
		{
			OOIOCDECABA(nOIBENINIII, "enter combat: keep entry " + IGGCKLCAHNF(HIBJHKBGELE) + " (leash cycle not finished)");
			return;
		}
		if (!EMKDCEAOPID.FMGGODHBDBA(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI, out var DPPELIBFEDH, 2f, -1, CJKIGPHMAKG: false))
		{
			OOIOCDECABA(nOIBENINIII, "enter combat: navmesh sample failed at " + IGGCKLCAHNF(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI) + ", no entry recorded");
			return;
		}
		KFECHLDADKN kFECHLDADKN = nOIBENINIII.LCJGEJKPIFD?.KIAFNNOHBHN;
		if (kFECHLDADKN != null)
		{
			long num = kFECHLDADKN.HKIEDNPOADO(DPPELIBFEDH);
			OOIOCDECABA(nOIBENINIII, $"enter combat: squad entry = {IGGCKLCAHNF(DPPELIBFEDH)} (group {kFECHLDADKN.NIGNAOPNOIE}, ver {num})");
		}
		else
		{
			dNGICGIPFCF.FEFCMDCNIAL("combat_entry_pos", DPPELIBFEDH);
			OOIOCDECABA(nOIBENINIII, "enter combat: entry = " + IGGCKLCAHNF(DPPELIBFEDH));
		}
	}

	private static void MDMKHJPAHNO(List<uint> IPJFEDNPMKP, DDAGPFOHOGC HAGMMFDBFLI)
	{
		if (IPJFEDNPMKP == null || IPJFEDNPMKP.Count == 0 || HAGMMFDBFLI == null)
		{
			return;
		}
		foreach (uint item in IPJFEDNPMKP)
		{
			NOIBENINIII nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(item);
			if (nOIBENINIII != null && nOIBENINIII.EFNIKCHMADF != null && !nOIBENINIII.EFNIKCHMADF.KHPDGHODMFO)
			{
				(nOIBENINIII.BLLNJPPEOKF?.EMHAJOBFCCA)?.FEFCMDCNIAL("squad_bb", HAGMMFDBFLI);
			}
		}
	}

	public static bool BGOIANLKIJJ(NCKPFMJOBJH HEPBDCAFMOL)
	{
		NOIBENINIII nOIBENINIII = HEPBDCAFMOL?.IPDNKGEFHAN();
		if (nOIBENINIII == null || !LEAIBGFDNKK(HEPBDCAFMOL.EMHAJOBFCCA, out var HBKCHDNPHIN))
		{
			return false;
		}
		foreach (uint item in HBKCHDNPHIN)
		{
			if (item != nOIBENINIII.DECAHODEMEC)
			{
				NCKPFMJOBJH nCKPFMJOBJH = DMAIBPDOCDD.DDIEJIKCEEN.FCADPJACLIC(item)?.BLLNJPPEOKF;
				if (nCKPFMJOBJH?.FFEMOGKDGLP()?.MILBEPGFDCC != null && KCFNDKGBAIO(nCKPFMJOBJH, out var _))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool OCEADAOOKHA(NOIBENINIII AGFOOEIJDHF, uint CMIJCFHPPEM)
	{
		if (AGFOOEIJDHF?.GPOLBJDHLIF != null)
		{
			return AGFOOEIJDHF.GPOLBJDHLIF.LPFLFLGPBOC(CMIJCFHPPEM) == KHMCKKAAMOF.CoolDown;
		}
		return false;
	}

	public static bool PAOJEILHFPJ(NCKPFMJOBJH HEPBDCAFMOL, bool LHECOGNKFIP)
	{
		NOIBENINIII nOIBENINIII = HEPBDCAFMOL?.IPDNKGEFHAN();
		if (nOIBENINIII == null || !KGKDFMAMDNP(HEPBDCAFMOL, out var IEELGIJIDAL))
		{
			return false;
		}
		Vector3 vector = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		Vector3 vector2 = new Vector3(fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.x), fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.y), fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.z));
		float num = nOIBENINIII.PJFDLBJENCE.JPCLNNINKCI;
		if (num <= 0f || Vector3.Distance(vector, vector2) > num)
		{
			return false;
		}
		if (LHECOGNKFIP)
		{
			return true;
		}
		EPMNDLAKFPL.KCLIJAAMAGB = vector;
		EPMNDLAKFPL.FPDIAICBIPN = HEPBDCAFMOL.EFBIPMCHKFO();
		if (EPMNDLAKFPL.MONBHLIAPKK(vector2))
		{
			return true;
		}
		DarKovGameRoot.NCKFCHONFCG(out var HLIPHBIPNJE);
		EPMNDLAKFPL.OMHELDEEMOD = num;
		EPMNDLAKFPL.GCFFHIJGGKN(HLIPHBIPNJE);
		return !EPMNDLAKFPL.GPINJKGCFKN(vector2);
	}

	public static bool LEAIBGFDNKK(DDAGPFOHOGC HAGMMFDBFLI, out List<uint> HBKCHDNPHIN)
	{
		HBKCHDNPHIN = null;
		if (HAGMMFDBFLI == null)
		{
			return false;
		}
		if (NGKLOMGMLDJ(HAGMMFDBFLI, out HBKCHDNPHIN))
		{
			return true;
		}
		return false;
	}

	public static bool KCFNDKGBAIO(NCKPFMJOBJH HEPBDCAFMOL, out Vector3 HIBJHKBGELE)
	{
		HIBJHKBGELE = Vector3.zero;
		EFNJNPDBIBH eFNJNPDBIBH = HEPBDCAFMOL?.FFEMOGKDGLP();
		if (eFNJNPDBIBH == null || !eFNJNPDBIBH.DECAJAJBNCA(out var OPADFCOKLIM))
		{
			return false;
		}
		HIBJHKBGELE = new Vector3(fix64.KPIDMNAKHIJ(OPADFCOKLIM.x), fix64.KPIDMNAKHIJ(OPADFCOKLIM.y), fix64.KPIDMNAKHIJ(OPADFCOKLIM.z));
		return true;
	}

	public static void APNJMDFFOJK(NCKPFMJOBJH HEPBDCAFMOL)
	{
		HEPBDCAFMOL?.FFEMOGKDGLP()?.DKENCLJBGHI();
		HEPBDCAFMOL?.EMHAJOBFCCA?.BPHECINOEEH("combat_return_pos");
	}

	public static int BDFINPLPKOL(uint DONIJOKCEHD)
	{
		return DMAIBPDOCDD.DDIEJIKCEEN.DFDPLGGNLKG(DONIJOKCEHD);
	}

	public static void PAIDBGBKJCA(NCKPFMJOBJH OCFPBMHKNFO, long FIHPLOLFMNI, bool AGPLCMIDIGI, long DCAOFPINCBJ)
	{
		if (OCFPBMHKNFO != null)
		{
			BHKMFBKCPPK(OCFPBMHKNFO, CDMOPNHABEN: false, FIHPLOLFMNI, AGPLCMIDIGI);
			if (OCFPBMHKNFO.IHJCGKDLLNK && KECDMIHNBGL(OCFPBMHKNFO, out var _))
			{
				KDFPCBCLMHO(OCFPBMHKNFO, CDMOPNHABEN: false, 0L);
			}
			else if (DCAOFPINCBJ > 0)
			{
				KDFPCBCLMHO(OCFPBMHKNFO, CDMOPNHABEN: false, DCAOFPINCBJ);
			}
		}
	}

	public static bool BNEIJIPLEDM(ENDHLKKDEPG JDNMKPCKAOB, NCKPFMJOBJH HEPBDCAFMOL, out DDAGPFOHOGC BGJBICACLDE, out DDAGPFOHOGC HAGMMFDBFLI)
	{
		BGJBICACLDE = null;
		HAGMMFDBFLI = null;
		if (!POJMCGNDAFN(JDNMKPCKAOB, HEPBDCAFMOL, out BGJBICACLDE))
		{
			return false;
		}
		JDHCLGLMHPA(HEPBDCAFMOL, BGJBICACLDE);
		if (!BGJBICACLDE.EJFKOLNJNDA("squad_bb", out var IMBDBDFDNLH) || !(IMBDBDFDNLH is DDAGPFOHOGC dDAGPFOHOGC))
		{
			return false;
		}
		HAGMMFDBFLI = dDAGPFOHOGC;
		return true;
	}

	public static bool LKFGCGMLDHA(NCKPFMJOBJH HEPBDCAFMOL, out uint CJFMNDPGOAJ)
	{
		CJFMNDPGOAJ = 0u;
		if (HEPBDCAFMOL?.EMHAJOBFCCA == null)
		{
			return false;
		}
		if (!HEPBDCAFMOL.EMHAJOBFCCA.EJFKOLNJNDA("squad_bb", out var IMBDBDFDNLH) || !(IMBDBDFDNLH is DDAGPFOHOGC hAGMMFDBFLI))
		{
			return false;
		}
		return LKFGCGMLDHA(hAGMMFDBFLI, out CJFMNDPGOAJ);
	}

	public static void BFGIPHDEJPH(NCKPFMJOBJH HEPBDCAFMOL)
	{
		NOIBENINIII nOIBENINIII = HEPBDCAFMOL?.IPDNKGEFHAN();
		DNGICGIPFCF dNGICGIPFCF = HEPBDCAFMOL?.EMHAJOBFCCA;
		EFNJNPDBIBH eFNJNPDBIBH = HEPBDCAFMOL?.FFEMOGKDGLP();
		if (nOIBENINIII == null || dNGICGIPFCF == null || eFNJNPDBIBH == null)
		{
			return;
		}
		long nPCCFMGCDCI = HEPBDCAFMOL.CNFHLMJFGAJ();
		if (!KECDMIHNBGL(HEPBDCAFMOL, out var HIBJHKBGELE))
		{
			if (eFNJNPDBIBH.KLDBBGALBJB(nPCCFMGCDCI))
			{
				eFNJNPDBIBH.DKENCLJBGHI();
			}
			return;
		}
		string arg;
		if (eFNJNPDBIBH.KLDBBGALBJB(nPCCFMGCDCI))
		{
			arg = "return timeout";
		}
		else
		{
			arg = (DPDOHIPGLMB(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI, HIBJHKBGELE) ? "arrived" : "path to return point failed");
		}
		eFNJNPDBIBH.DKENCLJBGHI();
		dNGICGIPFCF.BPHECINOEEH("combat_return_pos");
		eFNJNPDBIBH.LJOOKPNOJKN();
		eFNJNPDBIBH.FLABODFILNM(null);
		OOIOCDECABA(nOIBENINIII, $"finish return ({arg}): dist to return point {Vector3.Distance(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI, HIBJHKBGELE):F1}m");
		BEAFPBJPLIJ(HEPBDCAFMOL);
	}

	public static bool KGKDFMAMDNP(NCKPFMJOBJH HEPBDCAFMOL, out NEAAGALECHG IEELGIJIDAL)
	{
		IEELGIJIDAL = default;
		EFNJNPDBIBH eFNJNPDBIBH = HEPBDCAFMOL?.FFEMOGKDGLP();
		DNGICGIPFCF dNGICGIPFCF = HEPBDCAFMOL?.EMHAJOBFCCA;
		if (eFNJNPDBIBH == null || dNGICGIPFCF == null || !MKMOBCJMKND.PJLPKNLMIEL<uint>(dNGICGIPFCF, "rec_tar", out var IMBDBDFDNLH) || IMBDBDFDNLH == 0 || !eFNJNPDBIBH.OGDJMPJHPDN(IMBDBDFDNLH, out IEELGIJIDAL))
		{
			return false;
		}
		if (IEELGIJIDAL.PFOLMIGKEDF)
		{
			return IEELGIJIDAL.EAAJCAGDKEI == IMBDBDFDNLH;
		}
		if (IEELGIJIDAL.FLLNDMIMMII && IEELGIJIDAL.EAAJCAGDKEI == IMBDBDFDNLH && MKMOBCJMKND.PJLPKNLMIEL<long>(dNGICGIPFCF, "rec_tar_omni_time", out var IMBDBDFDNLH2))
		{
			return OMHIICNDGBA.PBPGNMMNBNC <= IMBDBDFDNLH2;
		}
		return false;
	}

	public static void KDFPCBCLMHO(NCKPFMJOBJH OCFPBMHKNFO, bool CDMOPNHABEN, long JMFBHFILGKD)
	{
		if (OCFPBMHKNFO == null)
		{
			return;
		}
		BHOJBPLGKGC(OCFPBMHKNFO, JMFBHFILGKD);
		NOIBENINIII nOIBENINIII = OCFPBMHKNFO.IPDNKGEFHAN();
		EDHFCOHKPGO eDHFCOHKPGO = nOIBENINIII?.LCJGEJKPIFD;
		if (!CDMOPNHABEN || eDHFCOHKPGO == null || !eDHFCOHKPGO.DGDFPPNAJGN())
		{
			return;
		}
		List<uint> list = new List<uint>(eDHFCOHKPGO.KKCJFMMLGIL());
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != nOIBENINIII.DECAHODEMEC)
			{
				NOIBENINIII nOIBENINIII2 = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(list.get_Item(i));
				NCKPFMJOBJH nCKPFMJOBJH = ((nOIBENINIII2 != null && nOIBENINIII2.IGIGMFBACPM) ? nOIBENINIII2.BLLNJPPEOKF : null);
				if (nCKPFMJOBJH != null && LOBBDOJOFHJ(nCKPFMJOBJH))
				{
					BHOJBPLGKGC(nCKPFMJOBJH, JMFBHFILGKD);
				}
			}
		}
	}

	public static bool NAJHOKCKBMF(NOIBENINIII AGFOOEIJDHF, uint CGCPOKBPJLJ)
	{
		if (CGCPOKBPJLJ != 0 && AGFOOEIJDHF?.NPNJFEFMCEN != null)
		{
			return AGFOOEIJDHF.NPNJFEFMCEN.DLOCKPDAGCO(CGCPOKBPJLJ);
		}
		return false;
	}

	private static bool NGKLOMGMLDJ(DDAGPFOHOGC HAGMMFDBFLI, out List<uint> HBKCHDNPHIN)
	{
		HBKCHDNPHIN = null;
		if (!HAGMMFDBFLI.EJFKOLNJNDA("squad_member_list", out var IMBDBDFDNLH) || !(IMBDBDFDNLH is List<uint> list))
		{
			return false;
		}
		HBKCHDNPHIN = list;
		return true;
	}

	private static List<uint> AKFDCFIEJFK(DDAGPFOHOGC HAGMMFDBFLI)
	{
		if (HAGMMFDBFLI == null || !HAGMMFDBFLI.EJFKOLNJNDA("squad_member_list", out var IMBDBDFDNLH) || !(IMBDBDFDNLH is List<uint> list))
		{
			return null;
		}
		List<uint> list2 = new List<uint>();
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (uint item in list)
		{
			if (item != 0 && hashSet.Add(item))
			{
				NOIBENINIII nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(item);
				if (nOIBENINIII != null && nOIBENINIII.EFNIKCHMADF != null && !nOIBENINIII.EFNIKCHMADF.KHPDGHODMFO)
				{
					list2.Add(item);
				}
			}
		}
		return list2;
	}

	public static void BHKMFBKCPPK(NCKPFMJOBJH OCFPBMHKNFO, bool CDMOPNHABEN, long FIHPLOLFMNI, bool AGPLCMIDIGI)
	{
		if (OCFPBMHKNFO == null)
		{
			return;
		}
		NOIBENINIII nOIBENINIII = OCFPBMHKNFO.IPDNKGEFHAN();
		EDHFCOHKPGO eDHFCOHKPGO = nOIBENINIII?.LCJGEJKPIFD;
		if (CDMOPNHABEN && eDHFCOHKPGO?.KIAFNNOHBHN != null && !eDHFCOHKPGO.KIAFNNOHBHN.JENDEJKPGEG())
		{
			CDMOPNHABEN = false;
		}
		string text;
		if (AGPLCMIDIGI)
		{
			text = "combat cap";
		}
		else
		{
			text = (OPPPCKPHBKM(OCFPBMHKNFO, out var HIBJHKBGELE) ? $"dist to entry {Vector3.Distance(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI, HIBJHKBGELE):F1}m" : "no entry");
		}
		OOIOCDECABA(nOIBENINIII, "clear threat (" + (CDMOPNHABEN ? "squad" : "self") + ", " + text + ")");
		KDBNJBFLNOK(OCFPBMHKNFO, FIHPLOLFMNI, AGPLCMIDIGI, "self");
		if (!CDMOPNHABEN || eDHFCOHKPGO == null || !eDHFCOHKPGO.DGDFPPNAJGN())
		{
			return;
		}
		List<uint> list = new List<uint>(eDHFCOHKPGO.KKCJFMMLGIL());
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != nOIBENINIII.DECAHODEMEC)
			{
				NOIBENINIII nOIBENINIII2 = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(list.get_Item(i));
				NCKPFMJOBJH nCKPFMJOBJH = ((nOIBENINIII2 != null && nOIBENINIII2.IGIGMFBACPM) ? nOIBENINIII2.BLLNJPPEOKF : null);
				if (nCKPFMJOBJH != null && (DIGJDBHGEDO(nCKPFMJOBJH) || HACDKFALHOD(nCKPFMJOBJH)))
				{
					KDBNJBFLNOK(nCKPFMJOBJH, FIHPLOLFMNI, AGPLCMIDIGI, $"squad release by #{nOIBENINIII.DECAHODEMEC}");
				}
			}
		}
	}

	private static string IGGCKLCAHNF(Vector3 NECKPKCEBJM)
	{
		switch ((int)/*Error near IL_002c: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		case 0:
			/*Error: Invalid branch target*/;
		case 1:
			/*Error: Invalid branch target*/;
		case 2:
			/*Error: Invalid branch target*/;
		case 3:
			/*Error: Invalid branch target*/;
		case 4:
			/*Error: Invalid branch target*/;
		case 5:
			/*Error: Invalid branch target*/;
		case 6:
			/*Error: Invalid branch target*/;
		case 7:
			/*Error: Invalid branch target*/;
		case 8:
			/*Error: Invalid branch target*/;
		}
	}

	private static void JDHCLGLMHPA(NCKPFMJOBJH HEPBDCAFMOL, DDAGPFOHOGC BGJBICACLDE)
	{
		if (HEPBDCAFMOL == null || BGJBICACLDE == null)
		{
			return;
		}
		bool num = BGJBICACLDE.EJFKOLNJNDA("squad_bb", out var IMBDBDFDNLH) && IMBDBDFDNLH is DDAGPFOHOGC;
		EDHFCOHKPGO eDHFCOHKPGO = HEPBDCAFMOL.IPDNKGEFHAN()?.LCJGEJKPIFD;
		if (!num)
		{
			if (eDHFCOHKPGO != null && eDHFCOHKPGO.DGDFPPNAJGN())
			{
				List<uint> list = eDHFCOHKPGO.KKCJFMMLGIL();
				if (list != null && list.Count != 0)
				{
					DNGICGIPFCF dNGICGIPFCF = new DNGICGIPFCF();
					dNGICGIPFCF.FEFCMDCNIAL("squad_lead", eDHFCOHKPGO.GAGKJMPHHDF());
					dNGICGIPFCF.FEFCMDCNIAL("squad_member_list", list);
					dNGICGIPFCF.FEFCMDCNIAL("alert_score", 0L);
					BGJBICACLDE.FEFCMDCNIAL("squad_bb", dNGICGIPFCF);
					MDMKHJPAHNO(list, dNGICGIPFCF);
				}
			}
			return;
		}
		DDAGPFOHOGC dDAGPFOHOGC = (DDAGPFOHOGC)IMBDBDFDNLH;
		if (eDHFCOHKPGO != null && eDHFCOHKPGO.DGDFPPNAJGN())
		{
			dDAGPFOHOGC.FEFCMDCNIAL("squad_member_list", eDHFCOHKPGO.KKCJFMMLGIL());
		}
		List<uint> list2 = AKFDCFIEJFK(dDAGPFOHOGC);
		bool flag = false;
		if (!dDAGPFOHOGC.EJFKOLNJNDA("squad_lead", out var IMBDBDFDNLH2) || IMBDBDFDNLH2 == null || !AMCIOEBOCGI(IMBDBDFDNLH2, out var FJLPDJOIEAI) || FJLPDJOIEAI == 0)
		{
			flag = true;
		}
		else
		{
			NOIBENINIII nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN.EGBCBDMBDLM(FJLPDJOIEAI);
			if (nOIBENINIII == null || nOIBENINIII.EFNIKCHMADF == null || nOIBENINIII.EFNIKCHMADF.KHPDGHODMFO)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			return;
		}
		NOIBENINIII nOIBENINIII2 = HEPBDCAFMOL.IPDNKGEFHAN();
		if (nOIBENINIII2 != null)
		{
			dDAGPFOHOGC.FEFCMDCNIAL("squad_lead", nOIBENINIII2.DECAHODEMEC);
			if (list2 == null || list2.Count == 0)
			{
				list2 = eDHFCOHKPGO?.KKCJFMMLGIL();
			}
			MDMKHJPAHNO(list2, dDAGPFOHOGC);
		}
	}

	public static void KMJHDDELFOO(NOIBENINIII AGFOOEIJDHF, Vector3 AFEANGCIHIP)
	{
		if (AGFOOEIJDHF?.KOFHIBEDIJO != null)
		{
			Vector3 vector = AFEANGCIHIP - AGFOOEIJDHF.COAJIAIFHLN.NNIKPDKALCI;
			vector.y = 0f;
			if (!(vector.sqrMagnitude <= 0.0001f))
			{
				AGFOOEIJDHF.OONPPDDLLNL.LAJJFAHLDBI(vector.normalized, BEDJEKGHIAN.AiTarget, AFEANGCIHIP);
				AGFOOEIJDHF.KOFHIBEDIJO.MIFAMMMJPLH(new Vector2(vector.x, vector.z).normalized);
			}
		}
	}

	public static bool DGDFPPNAJGN(NOIBENINIII AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF?.LCJGEJKPIFD != null)
		{
			return AGFOOEIJDHF.LCJGEJKPIFD.DGDFPPNAJGN();
		}
		return false;
	}

	public static void OOIOCDECABA(NOIBENINIII AGFOOEIJDHF, string IHIJNGMLPPK)
	{
		NLHEFGPAAPP(AGFOOEIJDHF?.BLLNJPPEOKF, "leash", IHIJNGMLPPK);
		if (HIIGJCANFIE.JEKKLONAJKK && HIIGJCANFIE.GGIBHGKOILK(typeof(DGJMCPJEAGH)))
		{
			HIIGJCANFIE.CFAGEAGKLIM(AGFOOEIJDHF?.DECAHODEMEC ?? 0, "[Leash] " + IHIJNGMLPPK);
		}
	}

	public static string CNDIBCMHBNL(NCKPFMJOBJH HEPBDCAFMOL)
	{
		NOIBENINIII nOIBENINIII = HEPBDCAFMOL?.IPDNKGEFHAN();
		DNGICGIPFCF dNGICGIPFCF = HEPBDCAFMOL?.EMHAJOBFCCA;
		EFNJNPDBIBH eFNJNPDBIBH = HEPBDCAFMOL?.FFEMOGKDGLP();
		if (nOIBENINIII == null || dNGICGIPFCF == null || eFNJNPDBIBH == null)
		{
			return string.Empty;
		}
		long num = HEPBDCAFMOL.CNFHLMJFGAJ();
		long num2 = HEPBDCAFMOL.OGFJJJNPFAM();
		Vector3 vector = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		StringBuilder stringBuilder = new StringBuilder(192);
		stringBuilder.Append("pos=").Append(IGGCKLCAHNF(vector)).Append(" inCombat=")
			.Append(DIGJDBHGEDO(HEPBDCAFMOL) ? 1 : 0);
		MKMOBCJMKND.PJLPKNLMIEL<uint>(dNGICGIPFCF, "rec_tar", out var IMBDBDFDNLH);
		stringBuilder.Append(" recTar=").Append(IMBDBDFDNLH);
		if (IMBDBDFDNLH != 0 && num2 > 0 && MKMOBCJMKND.PJLPKNLMIEL<long>(dNGICGIPFCF, "rec_tar_omni_time", out var IMBDBDFDNLH2))
		{
			stringBuilder.Append(" omniLeft=").Append(((float)(IMBDBDFDNLH2 - num) / (float)num2).ToString("F1")).Append('s');
		}
		stringBuilder.Append(" chaseValid=").Append(HACDKFALHOD(HEPBDCAFMOL) ? 1 : 0);
		int value = ((dNGICGIPFCF.EJFKOLNJNDA("tar_list", out var IMBDBDFDNLH3) && IMBDBDFDNLH3 is IICMEALJOAC iICMEALJOAC) ? iICMEALJOAC.PLOJGEPEHHL : 0);
		stringBuilder.Append(" tarList=").Append(value);
		if (OPPPCKPHBKM(HEPBDCAFMOL, out var HIBJHKBGELE))
		{
			stringBuilder.Append(" entryDist=").Append(Vector3.Distance(vector, HIBJHKBGELE).ToString("F1"));
		}
		else
		{
			stringBuilder.Append(" entry=none");
		}
		stringBuilder.Append(" returnPt=").Append(KECDMIHNBGL(HEPBDCAFMOL, out var _) ? 1 : 0);
		if (num2 > 0 && eFNJNPDBIBH.LGPCHEGANHC(num))
		{
			stringBuilder.Append(" returnLeft=").Append(((float)(eFNJNPDBIBH.GGLELJBIICI - num) / (float)num2).ToString("F1")).Append('s');
		}
		if (eFNJNPDBIBH.PGOPMHNKMKF(num))
		{
			stringBuilder.Append(" blind=").Append(eFNJNPDBIBH.EHGKELKHDGD ? "untilHome" : "timed");
		}
		if (eFNJNPDBIBH.HGDCMLJOIDP)
		{
			stringBuilder.Append(" capReleased=1");
		}
		NOIBENINIII nOIBENINIII2 = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII2 != null)
		{
			stringBuilder.Append(" playerDist=").Append(Vector3.Distance(vector, nOIBENINIII2.COAJIAIFHLN.NNIKPDKALCI).ToString("F1"));
		}
		return stringBuilder.ToString();
	}

	public static bool HACDKFALHOD(NCKPFMJOBJH HEPBDCAFMOL)
	{
		NEAAGALECHG IEELGIJIDAL;
		return KGKDFMAMDNP(HEPBDCAFMOL, out IEELGIJIDAL);
	}

	public static bool LKFGCGMLDHA(ENDHLKKDEPG JDNMKPCKAOB, out uint CJFMNDPGOAJ)
	{
		CJFMNDPGOAJ = 0u;
		if (JDNMKPCKAOB?.KMINPCPMAPL == null)
		{
			return false;
		}
		if (!JDNMKPCKAOB.KMINPCPMAPL.EJFKOLNJNDA("squad_bb", out var IMBDBDFDNLH) || !(IMBDBDFDNLH is DDAGPFOHOGC hAGMMFDBFLI))
		{
			return false;
		}
		return LKFGCGMLDHA(hAGMMFDBFLI, out CJFMNDPGOAJ);
	}

	public static bool OPPPCKPHBKM(NCKPFMJOBJH HEPBDCAFMOL, out Vector3 HIBJHKBGELE)
	{
		HIBJHKBGELE = Vector3.zero;
		NOIBENINIII nOIBENINIII = HEPBDCAFMOL?.IPDNKGEFHAN();
		DNGICGIPFCF dNGICGIPFCF = HEPBDCAFMOL?.EMHAJOBFCCA;
		if (nOIBENINIII == null || dNGICGIPFCF == null)
		{
			return false;
		}
		long CIKJEHLNBCI;
		return (nOIBENINIII.LCJGEJKPIFD?.KIAFNNOHBHN)?.LEMNBMKKBJG(out HIBJHKBGELE, out CIKJEHLNBCI) ?? MKMOBCJMKND.PJLPKNLMIEL<Vector3>(dNGICGIPFCF, "combat_entry_pos", out HIBJHKBGELE);
	}

	private static bool LKFGCGMLDHA(DDAGPFOHOGC HAGMMFDBFLI, out uint CJFMNDPGOAJ)
	{
		CJFMNDPGOAJ = 0u;
		if (HAGMMFDBFLI == null || !HAGMMFDBFLI.EJFKOLNJNDA("squad_lead", out var IMBDBDFDNLH) || IMBDBDFDNLH == null)
		{
			return false;
		}
		try
		{
			CJFMNDPGOAJ = Convert.ToUInt32(IMBDBDFDNLH);
			return true;
		}
		catch
		{
			CJFMNDPGOAJ = 0u;
			return false;
		}
	}

	private static bool KHPIFCHNIOB(NCKPFMJOBJH OCFPBMHKNFO)
	{
		NOIBENINIII nOIBENINIII = OCFPBMHKNFO.IPDNKGEFHAN();
		EDHFCOHKPGO eDHFCOHKPGO = nOIBENINIII?.LCJGEJKPIFD;
		if (eDHFCOHKPGO == null || !eDHFCOHKPGO.DGDFPPNAJGN())
		{
			return LOBBDOJOFHJ(OCFPBMHKNFO);
		}
		List<uint> list = eDHFCOHKPGO.KKCJFMMLGIL();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != nOIBENINIII.DECAHODEMEC)
			{
				NOIBENINIII nOIBENINIII2 = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(list.get_Item(i));
				NCKPFMJOBJH nCKPFMJOBJH = ((nOIBENINIII2 != null && nOIBENINIII2.IGIGMFBACPM) ? nOIBENINIII2.BLLNJPPEOKF : null);
				if (nCKPFMJOBJH != null && (DIGJDBHGEDO(nCKPFMJOBJH) || LOBBDOJOFHJ(nCKPFMJOBJH)))
				{
					return true;
				}
			}
		}
		return LOBBDOJOFHJ(OCFPBMHKNFO);
	}

	public static void MHHEOEKFHAB(NOIBENINIII AGFOOEIJDHF, JMMHGOAOKJJ NJLELAOLJLP)
	{
		if (AGFOOEIJDHF?.FLOFFJEJKGL != null && NJLELAOLJLP != null)
		{
			Vector3 vector = AGFOOEIJDHF.FLOFFJEJKGL.NLNJHCABLKN();
			vector.y = 0f;
			if (!(vector.sqrMagnitude <= 0.0001f))
			{
				NJLELAOLJLP.MIFAMMMJPLH(new Vector2(vector.x, vector.z).normalized);
			}
		}
	}

	public static bool ODMLNAAPECJ(ENDHLKKDEPG JDNMKPCKAOB, NCKPFMJOBJH HEPBDCAFMOL, out Vector3 HIBJHKBGELE)
	{
		HIBJHKBGELE = HEPBDCAFMOL.IPDNKGEFHAN().COAJIAIFHLN.NNIKPDKALCI;
		if (KCFNDKGBAIO(HEPBDCAFMOL, out HIBJHKBGELE))
		{
			return true;
		}
		if (!HEPBDCAFMOL.IPDNKGEFHAN().LCJGEJKPIFD.DGDFPPNAJGN())
		{
			return false;
		}
		float num = float.MaxValue;
		if (!LEAIBGFDNKK(HEPBDCAFMOL.EMHAJOBFCCA, out var HBKCHDNPHIN))
		{
			return num < float.MaxValue;
		}
		foreach (uint item in HBKCHDNPHIN)
		{
			NOIBENINIII nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN.FCADPJACLIC(item);
			if (nOIBENINIII?.BLLNJPPEOKF?.FFEMOGKDGLP().MILBEPGFDCC != null && KCFNDKGBAIO(nOIBENINIII.BLLNJPPEOKF, out var HIBJHKBGELE2))
			{
				float num2 = Vector3.Distance(HEPBDCAFMOL.IPDNKGEFHAN().COAJIAIFHLN.NNIKPDKALCI, HIBJHKBGELE2);
				if (num2 < num)
				{
					num = num2;
					HIBJHKBGELE = HIBJHKBGELE2;
				}
			}
		}
		return num < float.MaxValue;
	}

	private static void BHOJBPLGKGC(NCKPFMJOBJH HEPBDCAFMOL, long JMFBHFILGKD)
	{
		EFNJNPDBIBH eFNJNPDBIBH = HEPBDCAFMOL?.FFEMOGKDGLP();
		long num = HEPBDCAFMOL?.OGFJJJNPFAM() ?? 0;
		if (eFNJNPDBIBH != null && num > 0)
		{
			long nPCCFMGCDCI = HEPBDCAFMOL.CNFHLMJFGAJ();
			if (JMFBHFILGKD <= 0 && !eFNJNPDBIBH.LGPCHEGANHC(nPCCFMGCDCI))
			{
				OOIOCDECABA(HEPBDCAFMOL.IPDNKGEFHAN(), "suppress vision until home: not returning, ignored");
				return;
			}
			eFNJNPDBIBH.GKKFACOINFA(nPCCFMGCDCI, (JMFBHFILGKD <= 0) ? 0 : (JMFBHFILGKD * num / 1000));
			OOIOCDECABA(HEPBDCAFMOL.IPDNKGEFHAN(), (JMFBHFILGKD <= 0) ? "vision suppressed until home" : $"vision suppressed {JMFBHFILGKD}ms");
		}
	}

	public static bool MECLGHMBHEI(NOIBENINIII AGFOOEIJDHF, uint JDIOPLGDMBD)
	{
		return AGFOOEIJDHF?.NPNJFEFMCEN?.OMBEDLLEOMM(JDIOPLGDMBD) != null;
	}

	public static bool KFFOALKHPKI(NOIBENINIII AGFOOEIJDHF, uint CMIJCFHPPEM)
	{
		if (AGFOOEIJDHF?.GPOLBJDHLIF != null)
		{
			return AGFOOEIJDHF.GPOLBJDHLIF.DJLNBLBMNNH(CMIJCFHPPEM);
		}
		return false;
	}
}
