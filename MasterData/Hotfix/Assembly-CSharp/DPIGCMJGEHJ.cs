using System;
using System.Collections.Generic;
using GF2.FixedMath;
using UnityEngine;

internal sealed class DPIGCMJGEHJ
{
	private struct GNNJPHHAOKA
	{
		public uint GOOBACAAFPH;

		public fix64 JCCIOMCKNOH;

		public bool KACKILCOCII;

		public fixV3 BEGGJMADLDC;

		public GAOIAFMJJNA EOOGFICNNAN;
	}

	private const int LKAIIEKKMLJ = 20000;

	private readonly NCKPFMJOBJH KKNMGMLPEPH;

	private long MIADNJCMFGE;

	private uint OFEPPPNGAAI;

	private readonly Dictionary<uint, bool> PIFDELPFFCF = new Dictionary<uint, bool>();

	private readonly Dictionary<uint, long> CCBBBGFECJH = new Dictionary<uint, long>();

	private bool PHBBCNOFJKA;

	private readonly List<GNNJPHHAOKA> PAEGJINJKFD = new List<GNNJPHHAOKA>(10);

	private static readonly Func<uint, bool> ECMEBLHJDEN = (uint uid) => (DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(uid))?.IGIGMFBACPM ?? false;

	private static bool GAPIHMNMKPL
	{
		get
		{
			if (HIIGJCANFIE.JEKKLONAJKK)
			{
				return HIIGJCANFIE.GGIBHGKOILK(typeof(BDKJGELKDOK));
			}
			return false;
		}
	}

	private string BLLGCHHFAPB(IICMEALJOAC FCCLKAPJDNH, uint AEPJJGGOCLM, long NPCCFMGCDCI, long FFBGDDEKOBN)
	{
		if (FCCLKAPJDNH == null || !FCCLKAPJDNH.POILCJBCFOC(AEPJJGGOCLM, out var CBJNHMPKKCN))
		{
			return "removed from tar_list (target dead / despawned, or cleared by clear_combat_threat)";
		}
		NOIBENINIII nOIBENINIII = KKNMGMLPEPH.IPDNKGEFHAN();
		float num = nOIBENINIII?.PJFDLBJENCE?.PPJOCEJLFON ?? 0f;
		Vector3 b = new Vector3(fix64.KPIDMNAKHIJ(CBJNHMPKKCN.BEGGJMADLDC.x), fix64.KPIDMNAKHIJ(CBJNHMPKKCN.BEGGJMADLDC.y), fix64.KPIDMNAKHIJ(CBJNHMPKKCN.BEGGJMADLDC.z));
		float num2 = ((nOIBENINIII != null) ? Vector3.Distance(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI, b) : 0f);
		float num3 = ((FFBGDDEKOBN > 0) ? ((float)(NPCCFMGCDCI - CBJNHMPKKCN.GCHNNENGMBC) / (float)FFBGDDEKOBN) : 0f);
		string arg;
		if (CBJNHMPKKCN.ELNGANCCGEM)
		{
			if (NPCCFMGCDCI <= CBJNHMPKKCN.GCHNNENGMBC)
			{
				arg = "still valid but not selected";
			}
			else if (num <= 0f)
			{
				arg = "omniscience expired, chase range disabled";
			}
			else
			{
				arg = ((num2 > num) ? $"omniscience expired {num3:F1}s ago and last known pos {num2:F1}m > chase range {num:F1}m" : $"omniscience expired but inside chase range ({num2:F1}m <= {num:F1}m), not selected");
			}
		}
		else
		{
			arg = "position evidence invalid";
		}
		return $"{arg}, threat={CBJNHMPKKCN.DEPDHMDLDNF}";
	}

	private IICMEALJOAC HFMHLCAGBEB(ENDHLKKDEPG JDNMKPCKAOB, EFNJNPDBIBH FBINCOIOMCE, long NPCCFMGCDCI, long IADKBFKIPIK)
	{
		if (JDNMKPCKAOB?.KMINPCPMAPL == null || FBINCOIOMCE == null)
		{
			return null;
		}
		PAEGJINJKFD.Clear();
		IICMEALJOAC iICMEALJOAC;
		if (!JDNMKPCKAOB.KMINPCPMAPL.EJFKOLNJNDA("tar_list", out var IMBDBDFDNLH) || (iICMEALJOAC = IMBDBDFDNLH as IICMEALJOAC) == null)
		{
			iICMEALJOAC = new IICMEALJOAC(10);
			JDNMKPCKAOB.KMINPCPMAPL.FEFCMDCNIAL("tar_list", iICMEALJOAC);
			if (GAPIHMNMKPL)
			{
				MGEFKNEBOLN($"创建个人黑板 tar_list: slots={iICMEALJOAC.HNGIOCOGMBJ} —— 原因: 首次构建个人目标列表");
			}
		}
		NOIBENINIII oLIOHPIGCIM = KKNMGMLPEPH.IPDNKGEFHAN();
		CDCHDAOPOIM cDCHDAOPOIM = BBOGOKAFBEI.MJODLIDNLNE;
		int num = FBINCOIOMCE.GKNGDCONDCL;
		bool flag = DMAIBPDOCDD.OGEJIHNMBNJ?.ALJKMEEBECK ?? false;
		PIFDELPFFCF.Clear();
		for (int i = 0; i < num; i++)
		{
			if (FBINCOIOMCE.FKDMIIIMPIC(i, out var HBPIDIGCCAA) && HBPIDIGCCAA.EEKPIJAHOFK != 0)
			{
				if (flag)
				{
					PIFDELPFFCF.set_Item(HBPIDIGCCAA.EEKPIJAHOFK, HBPIDIGCCAA.EPDHNNPLJMC);
				}
				NOIBENINIII nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(HBPIDIGCCAA.EEKPIJAHOFK);
				bool flag2 = iICMEALJOAC.POILCJBCFOC(HBPIDIGCCAA.EEKPIJAHOFK, out var CBJNHMPKKCN);
				if (!flag2)
				{
					CBJNHMPKKCN = new HKFGHKCLKBI
					{
						GOOBACAAFPH = HBPIDIGCCAA.EEKPIJAHOFK,
						ILMHHMIHCFL = GKLICMGGPHN.Hostile
					};
				}
				if (nOIBENINIII != null)
				{
					CBJNHMPKKCN.EOOGFICNNAN = nOIBENINIII.EOOGFICNNAN;
				}
				fix64 fix65 = cDCHDAOPOIM.BBIDCLOJABF(new GHAGHDGKMPK
				{
					GOOBACAAFPH = HBPIDIGCCAA.EEKPIJAHOFK,
					EIJBKGMBJHN = HBPIDIGCCAA.MPMLIIBCJBC,
					OEMPLGAOKIM = HBPIDIGCCAA.OEMPLGAOKIM,
					GDFGOLLMMHI = NPCCFMGCDCI
				});
				ref fix64 dEPDHMDLDNF = ref CBJNHMPKKCN.DEPDHMDLDNF;
				dEPDHMDLDNF = fix64.PFGINIDOEPH(dEPDHMDLDNF, HBPIDIGCCAA.EPDHNNPLJMC ? fix65 : HHGCIOGEHIJ.NFKOBNFAAHA(oLIOHPIGCIM, nOIBENINIII, fix65));
				if (HBPIDIGCCAA.DADPCAOPKFH && HBPIDIGCCAA.IGPHADGBGBG)
				{
					CBJNHMPKKCN.BEGGJMADLDC = HBPIDIGCCAA.FEKDAKHIIKK;
					CBJNHMPKKCN.ELNGANCCGEM = true;
					CBJNHMPKKCN.GCHNNENGMBC = NPCCFMGCDCI + IADKBFKIPIK;
					CBJNHMPKKCN.CFMAPPHAECO = NPCCFMGCDCI + IADKBFKIPIK;
					CBJNHMPKKCN.LHHNLIMKJJO = NPCCFMGCDCI;
				}
				if ((HBPIDIGCCAA.EPDHNNPLJMC | flag2) || HHGCIOGEHIJ.MJDIDOOOJMG(oLIOHPIGCIM, nOIBENINIII))
				{
					iICMEALJOAC.Update(CBJNHMPKKCN);
				}
				if (HBPIDIGCCAA.DADPCAOPKFH && HBPIDIGCCAA.IGPHADGBGBG)
				{
					PAEGJINJKFD.Add(new GNNJPHHAOKA
					{
						GOOBACAAFPH = HBPIDIGCCAA.EEKPIJAHOFK,
						JCCIOMCKNOH = fix65,
						KACKILCOCII = HBPIDIGCCAA.EPDHNNPLJMC,
						BEGGJMADLDC = CBJNHMPKKCN.BEGGJMADLDC,
						EOOGFICNNAN = CBJNHMPKKCN.EOOGFICNNAN
					});
				}
			}
		}
		FBINCOIOMCE.PAJHFIPEHCL();
		LDKEHMBGKOB(NPCCFMGCDCI, IADKBFKIPIK);
		PBFBHKMPJPN(iICMEALJOAC);
		return iICMEALJOAC;
	}

	private void MGEFKNEBOLN(string IHIJNGMLPPK)
	{
		if (GAPIHMNMKPL)
		{
			HIIGJCANFIE.CFAGEAGKLIM(KKNMGMLPEPH?.IPDNKGEFHAN()?.DECAHODEMEC ?? 0, "[PrepareCombatRuntimeContextNode] " + IHIJNGMLPPK);
		}
	}

	private string LHOLDPDIPCB(uint IEELGIJIDAL)
	{
		if (PIFDELPFFCF.TryGetValue(IEELGIJIDAL, out var value))
		{
			if (!value)
			{
				return "own vision / hearing this tick";
			}
			return "own hit this tick";
		}
		return "no own perception this tick: kept in tar_list, or written by squad share / friendly share / taunt";
	}

	private void HOOIBJDHNLI(IICMEALJOAC FCCLKAPJDNH, EFNJNPDBIBH FBINCOIOMCE, uint DNICENLELLB, long NPCCFMGCDCI, long FFBGDDEKOBN)
	{
		IKOOONCBKGC iKOOONCBKGC = DMAIBPDOCDD.OGEJIHNMBNJ;
		if (iKOOONCBKGC == null || !iKOOONCBKGC.ALJKMEEBECK)
		{
			return;
		}
		uint oFEPPPNGAAI = OFEPPPNGAAI;
		if (DNICENLELLB != oFEPPPNGAAI)
		{
			BBKMJOEJEMP.NLHEFGPAAPP(GLGNFCLLIKL: (oFEPPPNGAAI == 0) ? $"acquire #{DNICENLELLB} ({LHOLDPDIPCB(DNICENLELLB)})" : ((DNICENLELLB != 0) ? $"switch #{oFEPPPNGAAI} -> #{DNICENLELLB} ({LHOLDPDIPCB(DNICENLELLB)})" : $"lose #{oFEPPPNGAAI}: {BLLGCHHFAPB(FCCLKAPJDNH, oFEPPPNGAAI, NPCCFMGCDCI, FFBGDDEKOBN)}"), HEPBDCAFMOL: KKNMGMLPEPH, KAAFGNGLFGL: "target");
		}
		bool flag = BBKMJOEJEMP.DIGJDBHGEDO(KKNMGMLPEPH);
		if (flag != PHBBCNOFJKA)
		{
			PHBBCNOFJKA = flag;
			BBKMJOEJEMP.NLHEFGPAAPP(KKNMGMLPEPH, "leash", flag ? "combat tree on stack" : "combat tree popped (exit combat)");
		}
		if (FFBGDDEKOBN > 0 && (flag || FBINCOIOMCE.LGPCHEGANHC(NPCCFMGCDCI)))
		{
			OMEHGPONIBP oMEHGPONIBP = KKNMGMLPEPH.CAMGNDEFOLC();
			if (NPCCFMGCDCI >= oMEHGPONIBP.OANNOLPFGFF)
			{
				oMEHGPONIBP.OANNOLPFGFF = NPCCFMGCDCI + FFBGDDEKOBN;
				BBKMJOEJEMP.NLHEFGPAAPP(KKNMGMLPEPH, "snapshot", (DNICENLELLB != 0) ? $"chosen #{DNICENLELLB} ({LHOLDPDIPCB(DNICENLELLB)})" : "no chosen target");
			}
		}
	}

	public DPIGCMJGEHJ(NCKPFMJOBJH HEPBDCAFMOL)
	{
		KKNMGMLPEPH = HEPBDCAFMOL;
	}

	private void PBFBHKMPJPN(IICMEALJOAC DDGAAGLFPOP)
	{
		if (DDGAAGLFPOP == null || DDGAAGLFPOP.PLOJGEPEHHL == 0 || DMAIBPDOCDD.DDIEJIKCEEN == null)
		{
			return;
		}
		int num = DDGAAGLFPOP.GPNNGOCBDGN(ECMEBLHJDEN);
		if (num > 0)
		{
			BBKMJOEJEMP.NLHEFGPAAPP(KKNMGMLPEPH, "target", $"purge {num} dead / missing target(s) from tar_list");
			if (GAPIHMNMKPL)
			{
				MGEFKNEBOLN($"清理个人 tar_list: removed={num}, 剩余={DDGAAGLFPOP.PLOJGEPEHHL} —— 原因: 这些目标的实体已死或已不存在, 留着会占槽位并以陈旧 threat 压制活目标");
			}
		}
	}

	private void LDKEHMBGKOB(long NPCCFMGCDCI, long IADKBFKIPIK)
	{
		if (PAEGJINJKFD.Count == 0)
		{
			return;
		}
		long gCHNNENGMBC = NPCCFMGCDCI + IADKBFKIPIK;
		NOIBENINIII nOIBENINIII = KKNMGMLPEPH.IPDNKGEFHAN();
		EDHFCOHKPGO eDHFCOHKPGO = nOIBENINIII?.LCJGEJKPIFD;
		if (nOIBENINIII == null || eDHFCOHKPGO == null || !eDHFCOHKPGO.DGDFPPNAJGN())
		{
			return;
		}
		List<uint> list = eDHFCOHKPGO.KKCJFMMLGIL();
		if (list == null || list.Count == 0)
		{
			return;
		}
		Func<fix64, fix64> func = BKMKGLBOKFJ.CIJAEALDFDC;
		foreach (uint item in list)
		{
			if (item == 0 || item == nOIBENINIII.DECAHODEMEC)
			{
				continue;
			}
			NOIBENINIII nOIBENINIII2 = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(item);
			if (nOIBENINIII2 == null || nOIBENINIII2.EFNIKCHMADF == null || nOIBENINIII2.EFNIKCHMADF.KHPDGHODMFO)
			{
				continue;
			}
			DNGICGIPFCF dNGICGIPFCF = nOIBENINIII2.BLLNJPPEOKF?.EMHAJOBFCCA;
			if (dNGICGIPFCF == null)
			{
				continue;
			}
			IICMEALJOAC iICMEALJOAC;
			if (!dNGICGIPFCF.EJFKOLNJNDA("tar_list", out var IMBDBDFDNLH) || (iICMEALJOAC = IMBDBDFDNLH as IICMEALJOAC) == null)
			{
				iICMEALJOAC = new IICMEALJOAC(10);
				dNGICGIPFCF.FEFCMDCNIAL("tar_list", iICMEALJOAC);
			}
			EFNJNPDBIBH eFNJNPDBIBH = nOIBENINIII2.BLLNJPPEOKF.FFEMOGKDGLP();
			for (int i = 0; i < PAEGJINJKFD.Count; i++)
			{
				GNNJPHHAOKA lNMBPJHDCHD = PAEGJINJKFD.get_Item(i);
				if (eFNJNPDBIBH != null && eFNJNPDBIBH.JKAKGMKNNDA(lNMBPJHDCHD.KACKILCOCII, NPCCFMGCDCI))
				{
					KHCKCLFHGFP(nOIBENINIII2.BLLNJPPEOKF, nOIBENINIII.DECAHODEMEC, lNMBPJHDCHD, NPCCFMGCDCI);
					continue;
				}
				NOIBENINIII iEELGIJIDAL = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(lNMBPJHDCHD.GOOBACAAFPH);
				if (!iICMEALJOAC.POILCJBCFOC(lNMBPJHDCHD.GOOBACAAFPH, out var CBJNHMPKKCN))
				{
					if (!lNMBPJHDCHD.KACKILCOCII && !HHGCIOGEHIJ.MJDIDOOOJMG(nOIBENINIII2, iEELGIJIDAL))
					{
						continue;
					}
					BBKMJOEJEMP.NLHEFGPAAPP(nOIBENINIII2.BLLNJPPEOKF, "share", string.Format("squad share from #{0}: new target #{1} ({2})", nOIBENINIII.DECAHODEMEC, lNMBPJHDCHD.GOOBACAAFPH, lNMBPJHDCHD.KACKILCOCII ? "damage" : "seen"));
					CBJNHMPKKCN = new HKFGHKCLKBI
					{
						GOOBACAAFPH = lNMBPJHDCHD.GOOBACAAFPH,
						ILMHHMIHCFL = GKLICMGGPHN.Hostile,
						BEGGJMADLDC = lNMBPJHDCHD.BEGGJMADLDC,
						EOOGFICNNAN = lNMBPJHDCHD.EOOGFICNNAN,
						ELNGANCCGEM = true
					};
				}
				fix64 fix65 = func(lNMBPJHDCHD.JCCIOMCKNOH);
				ref fix64 dEPDHMDLDNF = ref CBJNHMPKKCN.DEPDHMDLDNF;
				dEPDHMDLDNF = fix64.PFGINIDOEPH(dEPDHMDLDNF, lNMBPJHDCHD.KACKILCOCII ? fix65 : HHGCIOGEHIJ.NFKOBNFAAHA(nOIBENINIII2, iEELGIJIDAL, fix65));
				CBJNHMPKKCN.GCHNNENGMBC = gCHNNENGMBC;
				CBJNHMPKKCN.LHHNLIMKJJO = NPCCFMGCDCI;
				CBJNHMPKKCN.ELNGANCCGEM = true;
				iICMEALJOAC.Update(CBJNHMPKKCN);
			}
		}
		if (GAPIHMNMKPL)
		{
			MGEFKNEBOLN($"同步目标给小队成员: targets={PAEGJINJKFD.Count}, members={list.Count} —— 原因: 本轮自己感知到目标, 目标条目同步给队友, threat 增量按配置比例分摊(可为0)");
		}
	}

	public bool OKLKJLAPMGP(ENDHLKKDEPG JDNMKPCKAOB, long LEKBPCLLOJE, long MHDFPFCPGGM)
	{
		EFNJNPDBIBH eFNJNPDBIBH = KKNMGMLPEPH.FFEMOGKDGLP();
		if (eFNJNPDBIBH == null)
		{
			NOIBENINIII nOIBENINIII = KKNMGMLPEPH.IPDNKGEFHAN();
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] PrepareCombatRuntimeContextAction 执行失败：PerceptionData 为空，实例={0}，敌人配置={1}", nOIBENINIII?.DECAHODEMEC ?? 0, nOIBENINIII?.LCJGEJKPIFD?.JMMBCAFFMFE ?? 0);
			return false;
		}
		long num = JDNMKPCKAOB.KFFDPKCLPJH.CNFHLMJFGAJ();
		long num2 = JDNMKPCKAOB.KFFDPKCLPJH.OGFJJJNPFAM();
		long num3 = LEKBPCLLOJE * num2 / 1000;
		if ((double)(num - MIADNJCMFGE) * 1000.0 / (double)num2 >= 20000.0)
		{
			MIADNJCMFGE = num;
		}
		IICMEALJOAC iICMEALJOAC = HFMHLCAGBEB(JDNMKPCKAOB, eFNJNPDBIBH, num, num3);
		uint num4 = 0u;
		long num5 = 0L;
		fixV3? fixV4 = null;
		if (iICMEALJOAC != null && iICMEALJOAC.ECKNKBCHKCE())
		{
			NOIBENINIII nOIBENINIII2 = KKNMGMLPEPH.IPDNKGEFHAN();
			fixV3 oICBJOEIKKP = fixV3.MEKONCAOKFG(nOIBENINIII2?.COAJIAIFHLN.NNIKPDKALCI ?? Vector3.zero);
			fix64 fGMNCGMEIHI = fix64.MEKONCAOKFG(nOIBENINIII2?.PJFDLBJENCE?.PPJOCEJLFON ?? 0f);
			MKMOBCJMKND.PJLPKNLMIEL<uint>(JDNMKPCKAOB.KMINPCPMAPL, "rec_tar", out var IMBDBDFDNLH);
			fix64 kINPDJNGLEL = ((MHDFPFCPGGM >= 0) ? fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(1000 + MHDFPFCPGGM), fix64.MEKONCAOKFG(1000)) : fix64.Zero);
			if (iICMEALJOAC.AFJJDPHPBKL(oICBJOEIKKP, num, fGMNCGMEIHI, IMBDBDFDNLH, kINPDJNGLEL, out var CBJNHMPKKCN))
			{
				num4 = CBJNHMPKKCN.GOOBACAAFPH;
				num5 = CBJNHMPKKCN.GCHNNENGMBC;
				fixV4 = CBJNHMPKKCN.BEGGJMADLDC;
				if (num5 < num)
				{
					num5 = num + num3;
					if (GAPIHMNMKPL)
					{
						MGEFKNEBOLN($"目标 {num4} 全知期已过但仍在追击圈内, 发布有效期续到 {num5}");
					}
				}
			}
		}
		if (num4 == 0)
		{
			_ = OFEPPPNGAAI;
		}
		HOOIBJDHNLI(iICMEALJOAC, eFNJNPDBIBH, num4, num, num2);
		OFEPPPNGAAI = num4;
		if (num4 != 0 && (eFNJNPDBIBH.LGPCHEGANHC(num) || eFNJNPDBIBH.PGOPMHNKMKF(num)))
		{
			eFNJNPDBIBH.DKENCLJBGHI();
			BBKMJOEJEMP.OOIOCDECABA(KKNMGMLPEPH.IPDNKGEFHAN(), $"target {num4} re-acquired while returning (hit / damage share / taunt): eyes open");
		}
		if (num4 != 0)
		{
			JDNMKPCKAOB.KMINPCPMAPL.FEFCMDCNIAL("tls", num);
			JDNMKPCKAOB.KMINPCPMAPL.FEFCMDCNIAL("rec_tar", num4);
			JDNMKPCKAOB.KMINPCPMAPL.FEFCMDCNIAL("rec_tar_omni_time", num5);
			JDNMKPCKAOB.KMINPCPMAPL.FEFCMDCNIAL("rec_tar_omni_add_ms", LEKBPCLLOJE);
			if (fixV4.HasValue)
			{
				JDNMKPCKAOB.KMINPCPMAPL.FEFCMDCNIAL("lkp", fixV4.Value);
			}
			if (GAPIHMNMKPL)
			{
				MGEFKNEBOLN(string.Format("写默认黑板: tls={0}, recTar(认定目标)={1}, omniTill={2}, lkp={3} —— 原因: 用个人 tar_list 选出的认定目标更新 AI 战斗目标(rec_tar)", num, num4, num5, fixV4.HasValue ? fixV4.Value.ToString() : "-"));
			}
		}
		else
		{
			MGEFKNEBOLN("本帧无认定目标 —— 原因: 个人 tar_list 中没有未过期的目标, 保留旧 rec_tar 交由全知期/脱战检测自然失效");
		}
		return true;
	}

	private void KHCKCLFHGFP(NCKPFMJOBJH BKCLBIPBPCI, uint DBPCINOPKFM, GNNJPHHAOKA LNMBPJHDCHD, long NPCCFMGCDCI)
	{
		if (BKCLBIPBPCI == null)
		{
			return;
		}
		IKOOONCBKGC iKOOONCBKGC = DMAIBPDOCDD.OGEJIHNMBNJ;
		if (iKOOONCBKGC != null && iKOOONCBKGC.ALJKMEEBECK)
		{
			uint key = BKCLBIPBPCI.IPDNKGEFHAN()?.DECAHODEMEC ?? 0;
			long num = BKCLBIPBPCI.OGFJJJNPFAM();
			if (!CCBBBGFECJH.TryGetValue(key, out var value) || num <= 0 || NPCCFMGCDCI - value >= num)
			{
				CCBBBGFECJH.set_Item(key, NPCCFMGCDCI);
				BBKMJOEJEMP.NLHEFGPAAPP(BKCLBIPBPCI, "share", string.Format("reject squad share from #{0}: target #{1} ({2}), blind while returning", DBPCINOPKFM, LNMBPJHDCHD.GOOBACAAFPH, LNMBPJHDCHD.KACKILCOCII ? "damage" : "seen"));
			}
		}
	}
}
