using System;
using System.Collections.Generic;
using GF2.FixedMath;
using UnityEngine;

public class LEPPNLIMCHK : FHMLOLGIBEK
{
	private enum MNILEBCDCOA : ushort
	{
		GetHealthRate = 1,
		EsHaveTeamDubiousPoint = 2,
		EsIsPatrolOrWander = 3,
		EsCanAttackEnemy = 4,
		Ammo = 5,
		Alertness = 6,
		Reloading = 7,
		CanChaseTarget = 9,
		CanDetectedTarget = 10,
		DistanceToTarget = 12,
		EsHaveTarget = 13,
		MagazineBulletCount = 14,
		IsReachMemoryPos = 15,
		CanHeardTarget = 17,
		EsIsTeam = 18,
		EsIsLeader = 19,
		EsHaveDubiousPoint = 20,
		GetBlackBoardValue = 21,
		EsSkillIsRunning = 22,
		EsSkillIsCD = 23,
		EsDistanceToPlyer = 24,
		IsContainBuff = 25,
		GetTargetHealthRate = 26,
		EsSkillIsRunningByIndex = 27,
		EsSkillIsCDByIndex = 28,
		EsGetGroupCount = 29,
		EsIsTargetInFront = 30,
		IsContainBuffGroup = 31,
		EsIsTurning = 32,
		DistanceToCombatEntry = 33,
		HasCombatEntry = 34,
		EsIsCastingSkill = 35,
		GetAttributeValue = 36
	}

	private NOIBENINIII BCEDMIJFAAE;

	private bool FFOPLNEJADC;

	private static readonly Dictionary<BCAMCNEKLDB, string> LCEMBNPPDPC = new Dictionary<BCAMCNEKLDB, string>();

	private NCKPFMJOBJH FCLPJNCIBBB => BCEDMIJFAAE?.BLLNJPPEOKF;

	private EFNJNPDBIBH HMJNDLGEDLI => FCLPJNCIBBB?.FFEMOGKDGLP();

	private bool PPBAEKGAEKL()
	{
		if (BCEDMIJFAAE?.DIMLPEDMIBI == null)
		{
			return false;
		}
		if (BCEDMIJFAAE == null || !KGKDFMAMDNP(out var IEELGIJIDAL))
		{
			return false;
		}
		float num = Vector3.Distance(b: new Vector3(fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.x), fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.y), fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.z)), a: FCLPJNCIBBB.IPDNKGEFHAN().COAJIAIFHLN.NNIKPDKALCI);
		float num2 = FCLPJNCIBBB.IPDNKGEFHAN().PJFDLBJENCE.PPJOCEJLFON;
		return num < num2;
	}

	private long FKHDMPCNLIJ(long LALKNDJHFJA)
	{
		DMKADGNKAHF dMKADGNKAHF = BCEDMIJFAAE?.MFIOGNJJLCB;
		if (dMKADGNKAHF == null || LALKNDJHFJA <= 0 || LALKNDJHFJA > int.MaxValue)
		{
			return 0L;
		}
		try
		{
			if (LKPKEOCIFAI.JOADBBHMNJO?.GetDataById((uint)LALKNDJHFJA) == null)
			{
				return 0L;
			}
			return BNBNHCHDEIJ(dMKADGNKAHF, (int)LALKNDJHFJA);
		}
		catch (Exception ex)
		{
			if (!FFOPLNEJADC)
			{
				FFOPLNEJADC = true;
				Debug.LogError($"[EsGetAttributeValue] Failed to read attribute {LALKNDJHFJA}: {ex.Message}");
			}
			return 0L;
		}
	}

	public override long MBOIACGKMKJ(PAFJLEONFGO LFNIPDEBJCA, object BPNAMLNEDMJ, long JFCLCGEAGBI, long CALJLCJCLLJ)
	{
		BCEDMIJFAAE = BPNAMLNEDMJ as NOIBENINIII;
		if (FCLPJNCIBBB == null)
		{
			return 0L;
		}
		_ = LFNIPDEBJCA.DNKINNAGKKE;
		Debug.LogWarning($"[AiSensorResolver] 未注册的函数 ID: {LFNIPDEBJCA.DNKINNAGKKE}");
		return 0L;
	}

	private static int BNBNHCHDEIJ(DMKADGNKAHF DMLAAAJAFLL, int LALKNDJHFJA)
	{
		if (!DMLAAAJAFLL.IFONAAIEKIN(LALKNDJHFJA))
		{
			return DMLAAAJAFLL.BHCCFLBADFF(LALKNDJHFJA);
		}
		return DMLAAAJAFLL.BFDBLHIOLJA(LALKNDJHFJA);
	}

	public override long OKGLGKGAFGI(PAFJLEONFGO LFNIPDEBJCA, object BPNAMLNEDMJ)
	{
		BCEDMIJFAAE = BPNAMLNEDMJ as NOIBENINIII;
		if (FCLPJNCIBBB == null)
		{
			return 0L;
		}
		switch (LFNIPDEBJCA.DNKINNAGKKE)
		{
		case 1:
			return FIODDGIALEP();
		case 5:
			return FLMHFNFGIJK();
		case 6:
			return GINPOMCJBEK();
		case 7:
			if (!JHALHJAIKAG())
			{
				return 0L;
			}
			return 1L;
		case 32:
			if (!FBOABMPJFOI())
			{
				return 0L;
			}
			return 1L;
		case 13:
			if (!KOHPAFMBPMK())
			{
				return 0L;
			}
			return 1L;
		case 14:
			return EACFBMNPBPO();
		case 18:
			if (!HDOIAFLCEMF())
			{
				return 0L;
			}
			return 1L;
		case 19:
			if (!EIANFAIJPCO())
			{
				return 0L;
			}
			return 1L;
		case 20:
			if (!HMAGBGEELNB())
			{
				return 0L;
			}
			return 1L;
		case 17:
			if (!PPBAEKGAEKL())
			{
				return 0L;
			}
			return 1L;
		case 3:
			if (!OHMDAMILOIK())
			{
				return 0L;
			}
			return 1L;
		case 2:
			if (!BBPBIEFGJKN())
			{
				return 0L;
			}
			return 1L;
		case 9:
			if (!HHPEENBOBNP())
			{
				return 0L;
			}
			return 1L;
		case 4:
			if (!OHAMCEKKEJM())
			{
				return 0L;
			}
			return 1L;
		case 12:
			return LFBPFMJNLKO();
		case 24:
			return NHDFEHIHHKD();
		case 26:
			return LINBDCBEOIM();
		case 33:
			return CMHAFDLFLJO();
		case 34:
		{
			if (!BBKMJOEJEMP.KECDMIHNBGL(FCLPJNCIBBB, out var _))
			{
				return 0L;
			}
			return 1L;
		}
		case 35:
			if (BCEDMIJFAAE?.GPOLBJDHLIF == null || !BCEDMIJFAAE.GPOLBJDHLIF.ACLPJFKKOGJ)
			{
				return 0L;
			}
			return 1L;
		default:
			Debug.LogWarning($"[AiSensorResolver] 未注册的函数 ID: {LFNIPDEBJCA.DNKINNAGKKE}");
			return 0L;
		}
	}

	private bool BBPBIEFGJKN()
	{
		return BBKMJOEJEMP.BGOIANLKIJJ(FCLPJNCIBBB);
	}

	private bool BNOBBJNDAPJ(long JFDBEBMJNEE, out uint CMIJCFHPPEM)
	{
		CMIJCFHPPEM = 0u;
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE <= int.MaxValue)
		{
			return BBKMJOEJEMP.FILBKLLDANB(BCEDMIJFAAE, 0u, (int)JFDBEBMJNEE, out CMIJCFHPPEM);
		}
		return false;
	}

	private long MOKALFNICOC(long JJHIEGJDPCP)
	{
		BCAMCNEKLDB jJHIEGJDPCP = (BCAMCNEKLDB)JJHIEGJDPCP;
		if (!MKMOBCJMKND.PJLPKNLMIEL<long>(FCLPJNCIBBB?.EMHAJOBFCCA, FIEPPMIHLKM(jJHIEGJDPCP), out var IMBDBDFDNLH))
		{
			return 0L;
		}
		return IMBDBDFDNLH;
	}

	public override long BLPOGMINFID(PAFJLEONFGO LFNIPDEBJCA, object BPNAMLNEDMJ, long JFCLCGEAGBI, long CALJLCJCLLJ, long FAJEDEMCPIB)
	{
		BCEDMIJFAAE = BPNAMLNEDMJ as NOIBENINIII;
		if (FCLPJNCIBBB == null)
		{
			return 0L;
		}
		Debug.LogWarning($"[AiSensorResolver] 不支持的 3 参数函数：{LFNIPDEBJCA.DNKINNAGKKE}");
		return 0L;
	}

	private bool NJOKABNAFIE(long DHGMFPJDFNG)
	{
		NOIBENINIII nOIBENINIII = FCLPJNCIBBB?.IPDNKGEFHAN();
		if (nOIBENINIII == null || !KGKDFMAMDNP(out var IEELGIJIDAL))
		{
			return false;
		}
		GEGBEOJGOOD gEGBEOJGOOD = nOIBENINIII.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client);
		Vector3 aFEANGCIHIP = new Vector3(fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.x), fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.y), fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.z));
		float num = Mathf.Clamp(DHGMFPJDFNG, 0f, 180f);
		return Mathf.Abs(LAAJGIMJFAC.GIPPKKLFPLN(gEGBEOJGOOD.KJHBGFCCFCE, gEGBEOJGOOD.NNIKPDKALCI, aFEANGCIHIP)) <= num;
	}

	public LEPPNLIMCHK()
	{
		ILEACPMOADA();
	}

	public override long CDMNEJIPLCK(PAFJLEONFGO LFNIPDEBJCA, object BPNAMLNEDMJ, long JFCLCGEAGBI)
	{
		BCEDMIJFAAE = BPNAMLNEDMJ as NOIBENINIII;
		if (FCLPJNCIBBB == null)
		{
			return 0L;
		}
		switch (LFNIPDEBJCA.DNKINNAGKKE)
		{
		case 21:
			return MOKALFNICOC(JFCLCGEAGBI);
		case 36:
			return FKHDMPCNLIJ(JFCLCGEAGBI);
		case 22:
			if (!BBKMJOEJEMP.KFFOALKHPKI(BCEDMIJFAAE, (uint)JFCLCGEAGBI))
			{
				return 0L;
			}
			return 1L;
		case 23:
			if (!BBKMJOEJEMP.OCEADAOOKHA(BCEDMIJFAAE, (uint)JFCLCGEAGBI))
			{
				return 0L;
			}
			return 1L;
		case 27:
		{
			if (!BNOBBJNDAPJ(JFCLCGEAGBI, out var CMIJCFHPPEM2) || !BBKMJOEJEMP.KFFOALKHPKI(BCEDMIJFAAE, CMIJCFHPPEM2))
			{
				return 0L;
			}
			return 1L;
		}
		case 28:
		{
			if (!BNOBBJNDAPJ(JFCLCGEAGBI, out var CMIJCFHPPEM) || !BBKMJOEJEMP.OCEADAOOKHA(BCEDMIJFAAE, CMIJCFHPPEM))
			{
				return 0L;
			}
			return 1L;
		}
		case 25:
			if (!BBKMJOEJEMP.MECLGHMBHEI(BCEDMIJFAAE, (uint)JFCLCGEAGBI))
			{
				return 0L;
			}
			return 1L;
		case 29:
			return BBKMJOEJEMP.BDFINPLPKOL((uint)JFCLCGEAGBI);
		case 30:
			if (!NJOKABNAFIE(JFCLCGEAGBI))
			{
				return 0L;
			}
			return 1L;
		case 31:
			if (!BBKMJOEJEMP.NAJHOKCKBMF(BCEDMIJFAAE, (uint)JFCLCGEAGBI))
			{
				return 0L;
			}
			return 1L;
		default:
			Debug.LogWarning($"[AiSensorResolver] 未注册的函数 ID: {LFNIPDEBJCA.DNKINNAGKKE}");
			return 0L;
		}
	}

	private bool OHMDAMILOIK()
	{
		if (BCEDMIJFAAE == null)
		{
			return false;
		}
		if (!BCEDMIJFAAE.JCFHJMFBIBO.PIMMONBHKCM())
		{
			if (BCEDMIJFAAE.JCFHJMFBIBO != null)
			{
				return BCEDMIJFAAE.JCFHJMFBIBO.HBIFFFMGIHI().Count > 0;
			}
			return false;
		}
		return true;
	}

	private bool KOHPAFMBPMK()
	{
		try
		{
			return BBKMJOEJEMP.HACDKFALHOD(FCLPJNCIBBB);
		}
		catch (Exception ex)
		{
			Debug.LogError("[HasTarget] 异常：" + ex.Message);
			return false;
		}
	}

	private bool FBOABMPJFOI()
	{
		NOIBENINIII nOIBENINIII = FCLPJNCIBBB?.IPDNKGEFHAN();
		if (nOIBENINIII == null || nOIBENINIII.AAPDEIGHAPB?.PMKEJAGAGAG != true)
		{
			if (nOIBENINIII == null)
			{
				return false;
			}
			return nOIBENINIII.MNBPAODDDJG?.GNNGNFPEMPB?.IJPBNGKKNBN(GNAMGJEJLCM.UseStandRotate) == true;
		}
		return true;
	}

	private int LINBDCBEOIM()
	{
		try
		{
			if (!KGKDFMAMDNP(out var IEELGIJIDAL) || !IEELGIJIDAL.FLLNDMIMMII)
			{
				return 0;
			}
			NOIBENINIII nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN.FCADPJACLIC(IEELGIJIDAL.EAAJCAGDKEI);
			if (nOIBENINIII == null)
			{
				return 0;
			}
			float num = (float)BNBNHCHDEIJ(nOIBENINIII.MFIOGNJJLCB, 1001) * 1f;
			float num2 = (float)BNBNHCHDEIJ(nOIBENINIII.MFIOGNJJLCB, 3001) * 1f;
			return (num2 > 0f) ? Mathf.CeilToInt(num / num2 * 100f) : 0;
		}
		catch (Exception ex)
		{
			Debug.LogError("[GetHealth] 异常：" + ex.Message);
			return 0;
		}
	}

	private bool JHALHJAIKAG()
	{
		try
		{
			return (FCLPJNCIBBB?.IPDNKGEFHAN())?.HBGBMHBDPGK.JHALHJAIKAG ?? false;
		}
		catch (Exception ex)
		{
			Debug.LogError("[IsReloading] 异常：" + ex.Message);
			return false;
		}
	}

	private bool EIANFAIJPCO()
	{
		return BBKMJOEJEMP.ILKFHIFMGAJ(FCLPJNCIBBB);
	}

	private bool HDOIAFLCEMF()
	{
		return BBKMJOEJEMP.DGDFPPNAJGN(FCLPJNCIBBB?.IPDNKGEFHAN());
	}

	private long NHDFEHIHHKD()
	{
		try
		{
			NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.AGKLHECLKBL;
			if (nOIBENINIII == null)
			{
				return 999999L;
			}
			return (long)(Vector3.Distance(FCLPJNCIBBB.IPDNKGEFHAN().COAJIAIFHLN.NNIKPDKALCI, nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI) * 100f);
		}
		catch (Exception ex)
		{
			Debug.LogError("[EsDistanceToPlyer] 异常：" + ex.Message);
			return 999999L;
		}
	}

	private void ILEACPMOADA()
	{
		HBADCEFODGB("Reloading", new PAFJLEONFGO(7), 0);
		HBADCEFODGB("GetHealthRate", new PAFJLEONFGO(1), 0);
		HBADCEFODGB("GetTargetHealthRate", new PAFJLEONFGO(26), 0);
		HBADCEFODGB("MagazineBulletCount", new PAFJLEONFGO(14), 0);
		HBADCEFODGB("IsReachMemoryPos", new PAFJLEONFGO(15), 0);
		HBADCEFODGB("CanHeardTarget", new PAFJLEONFGO(17), 0);
		HBADCEFODGB("DistanceToTarget", new PAFJLEONFGO(12), 0);
		HBADCEFODGB("Ammo", new PAFJLEONFGO(5), 0);
		HBADCEFODGB("CanChaseTarget", new PAFJLEONFGO(9), 0);
		HBADCEFODGB("CanDetectedTarget", new PAFJLEONFGO(10), 0);
		HBADCEFODGB("EsIsTeam", new PAFJLEONFGO(18), 0);
		HBADCEFODGB("EsIsLeader", new PAFJLEONFGO(19), 0);
		HBADCEFODGB("EsHaveTeamDubiousPoint", new PAFJLEONFGO(2), 0);
		HBADCEFODGB("EsCanAttackEnemy", new PAFJLEONFGO(4), 0);
		HBADCEFODGB("Alertness", new PAFJLEONFGO(6), 0);
		HBADCEFODGB("EsHaveDubiousPoint", new PAFJLEONFGO(20), 0);
		HBADCEFODGB("EsGetBlackBoardValue", new PAFJLEONFGO(21), 1);
		HBADCEFODGB("EsSkillIsRunning", new PAFJLEONFGO(22), 1);
		HBADCEFODGB("EsSkillIsCD", new PAFJLEONFGO(23), 1);
		HBADCEFODGB("EsSkillIsRunningByIndex", new PAFJLEONFGO(27), 1);
		HBADCEFODGB("EsSkillIsCDByIndex", new PAFJLEONFGO(28), 1);
		HBADCEFODGB("EsIsPatrolOrWander", new PAFJLEONFGO(3), 0);
		HBADCEFODGB("EsHaveTarget", new PAFJLEONFGO(13), 0);
		HBADCEFODGB("EsDistanceToPlyer", new PAFJLEONFGO(24), 0);
		HBADCEFODGB("IsContainBuff", new PAFJLEONFGO(25), 1);
		HBADCEFODGB("EsGetGroupCount", new PAFJLEONFGO(29), 1);
		HBADCEFODGB("EsIsTargetInFront", new PAFJLEONFGO(30), 1);
		HBADCEFODGB("IsContainBuffGroup", new PAFJLEONFGO(31), 1);
		HBADCEFODGB("EsIsTurning", new PAFJLEONFGO(32), 0);
		HBADCEFODGB("DistanceToCombatEntry", new PAFJLEONFGO(33), 0);
		HBADCEFODGB("HasCombatEntry", new PAFJLEONFGO(34), 0);
		HBADCEFODGB("EsIsCastingSkill", new PAFJLEONFGO(35), 0);
		HBADCEFODGB("EsGetAttributeValue", new PAFJLEONFGO(36), 1);
	}

	private bool HHPEENBOBNP()
	{
		NCKPFMJOBJH nCKPFMJOBJH = FCLPJNCIBBB;
		if (nCKPFMJOBJH?.IPDNKGEFHAN() == null)
		{
			return false;
		}
		return AJDMEJFJFGD.HHPEENBOBNP(nCKPFMJOBJH.EMHAJOBFCCA, nCKPFMJOBJH.CNFHLMJFGAJ(), nCKPFMJOBJH.NKGFNBPBCGI<EECGILIAIAN>());
	}

	private long LFBPFMJNLKO()
	{
		try
		{
			if (!KGKDFMAMDNP(out var IEELGIJIDAL))
			{
				return 999999L;
			}
			return (long)(Vector3.Distance(b: new Vector3(fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.x), fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.y), fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.z)), a: FCLPJNCIBBB.IPDNKGEFHAN().COAJIAIFHLN.NNIKPDKALCI) * 100f);
		}
		catch (Exception ex)
		{
			Debug.LogError("[GetDistanceToTarget] 异常：" + ex.Message);
			return 999999L;
		}
	}

	private int FIODDGIALEP()
	{
		try
		{
			NOIBENINIII nOIBENINIII = FCLPJNCIBBB.IPDNKGEFHAN();
			if (nOIBENINIII == null)
			{
				return 0;
			}
			float num = (float)BNBNHCHDEIJ(nOIBENINIII.MFIOGNJJLCB, 1001) * 1f;
			float num2 = (float)BNBNHCHDEIJ(nOIBENINIII.MFIOGNJJLCB, 3001) * 1f;
			return (num2 > 0f) ? ((int)(num / num2 * 100f)) : 0;
		}
		catch (Exception ex)
		{
			Debug.LogError("[GetHealth] 异常：" + ex.Message);
			return 0;
		}
	}

	private static string FIEPPMIHLKM(BCAMCNEKLDB JJHIEGJDPCP)
	{
		if (!LCEMBNPPDPC.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value = JJHIEGJDPCP.ToString();
			LCEMBNPPDPC.set_Item(JJHIEGJDPCP, value);
		}
		return value;
	}

	private bool KGKDFMAMDNP(out NEAAGALECHG IEELGIJIDAL)
	{
		return BBKMJOEJEMP.KGKDFMAMDNP(FCLPJNCIBBB, out IEELGIJIDAL);
	}

	private long GINPOMCJBEK()
	{
		try
		{
			return (long)Math.Round(HMJNDLGEDLI?.BDBHOAGNOED ?? 0f);
		}
		catch (Exception ex)
		{
			Debug.LogError("[GetAlertness] 异常：" + ex.Message);
			return 0L;
		}
	}

	public Vector3 GDGPCMHCHLM()
	{
		if (KGKDFMAMDNP(out var IEELGIJIDAL))
		{
			return new Vector3(fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.x), fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.y), fix64.KPIDMNAKHIJ(IEELGIJIDAL.BMPKMJAHGJB.z));
		}
		return Vector3.zero;
	}

	private bool HMAGBGEELNB()
	{
		Vector3 HIBJHKBGELE;
		return BBKMJOEJEMP.KCFNDKGBAIO(FCLPJNCIBBB, out HIBJHKBGELE);
	}

	private long EACFBMNPBPO()
	{
		try
		{
			NOIBENINIII nOIBENINIII = FCLPJNCIBBB.IPDNKGEFHAN();
			if (nOIBENINIII == null)
			{
				return 0L;
			}
			return nOIBENINIII.GOOJKACKHMK.NBMIGHOOAMB.EJDPDLJHBNN;
		}
		catch (Exception ex)
		{
			Debug.LogError("[GetAmmo] 异常：" + ex.Message);
			return 0L;
		}
	}

	private long FLMHFNFGIJK()
	{
		try
		{
			NOIBENINIII nOIBENINIII = FCLPJNCIBBB.IPDNKGEFHAN();
			if (nOIBENINIII == null)
			{
				return 0L;
			}
			_ = nOIBENINIII.GOOJKACKHMK.CPBBIOMDJFD.NJDOHPDMNOG;
			_ = nOIBENINIII.GOOJKACKHMK.NBMIGHOOAMB.ECOEIALADGN;
			return nOIBENINIII.MFIOGNJJLCB.BFDBLHIOLJA(7004);
		}
		catch (Exception ex)
		{
			Debug.LogError("[GetAmmo] 异常：" + ex.Message);
			return 0L;
		}
	}

	public Vector3 JNJIIOBIPJF()
	{
		EFNJNPDBIBH eFNJNPDBIBH = BCEDMIJFAAE.BLLNJPPEOKF.FFEMOGKDGLP();
		if (eFNJNPDBIBH.MILBEPGFDCC != null && eFNJNPDBIBH.MILBEPGFDCC.EJFKOLNJNDA<PCPMIFKBIPG>(out var IMBDBDFDNLH))
		{
			return IMBDBDFDNLH.BMPKMJAHGJB;
		}
		return Vector3.zero;
	}

	private long CMHAFDLFLJO()
	{
		if (!BBKMJOEJEMP.OPPPCKPHBKM(FCLPJNCIBBB, out var HIBJHKBGELE))
		{
			return 0L;
		}
		return (long)(Vector3.Distance(FCLPJNCIBBB.IPDNKGEFHAN().COAJIAIFHLN.NNIKPDKALCI, HIBJHKBGELE) * 100f);
	}

	private bool OHAMCEKKEJM()
	{
		return BBKMJOEJEMP.PAOJEILHFPJ(FCLPJNCIBBB, LHECOGNKFIP: false);
	}
}
