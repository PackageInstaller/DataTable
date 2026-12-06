using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GF.DarKov;

[DisallowMultipleComponent]
public sealed class DarKovMonsterGM : DarKovMonoDebugBase<DarKovMonsterGM>
{
	public enum DEHCEOACBMK
	{
		PlayerDistanceAngel,
		FixPosition
	}

	private const string NJHGCANLAOB = "怪物创建";

	private const string HPAPEAGHKPG = "战斗GM";

	private const string EEAJCKKADDD = "怪物语音测试";

	private const float EACELINCJJP = 2f;

	private static readonly HashSet<IBAKHANGCEE> GGBNEOAABBP = new HashSet<IBAKHANGCEE>();

	public DEHCEOACBMK _monsterType;

	public uint MonsterConfigId;

	public uint Difficulty;

	public uint EnemyLevel;

	public float SpawnDistance;

	public Vector3 SpawnPosition;

	public float SpawnAngel;

	public uint BuffSourceInstanceId;

	public uint BuffTargetInstanceId;

	public uint BuffId;

	public int BuffCount = 1;

	public IBAKHANGCEE InvincibleCamp = IBAKHANGCEE.Player;

	public uint SoundEnemyInstanceId;

	public static bool darKovCantFindCharacter = false;

	public static bool darKovCantAddAlert = false;

	public float leashStatusRadius = 40f;

	public bool drawLeashGizmos = true;

	public string NJGMJOHODLG => GKCNINFNDLL();

	private bool KJICCLOCCFJ => _monsterType != DEHCEOACBMK.PlayerDistanceAngel;

	public static bool KFDCEOAENPD => GGBNEOAABBP.Contains(IBAKHANGCEE.Enemy);

	private string ELBJHMPLFIG
	{
		get
		{
			if (darKovCantFindCharacter)
			{
				return "取消无法发现角色";
			}
			return "无法发现角色";
		}
	}

	private string OLJLPAJEAPK
	{
		get
		{
			if (darKovCantAddAlert)
			{
				return "取消无法添加警戒值";
			}
			return "无法添加警戒值";
		}
	}

	private string BLJJPLFDGPO
	{
		get
		{
			if (NCKPFMJOBJH.JPKFOILEKIN)
			{
				return "恢复怪物AI";
			}
			return "暂停怪物AI";
		}
	}

	private void MLEHKFODCNM()
	{
		IKOOONCBKGC iKOOONCBKGC = DMAIBPDOCDD.OGEJIHNMBNJ;
		if (iKOOONCBKGC == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL("没有 AI");
			return;
		}
		iKOOONCBKGC.AJLMKBHAEJB(!iKOOONCBKGC.ALJKMEEBECK);
		PDOCNHDPILG.DLPJCGHFIBL(iKOOONCBKGC.ALJKMEEBECK ? "脱仇恨追踪已开启" : "脱仇恨追踪已关闭");
	}

	public void CKBPGNGNIJC()
	{
		HCNJGHGAOAL(KHLBDCGIDLB.AlertSound);
	}

	private bool LJEKIMPCGCO(out uint MJIONMBGACH)
	{
		MJIONMBGACH = 0u;
		LKPKEOCIFAI.LBMFBKMKOMM(FFHMEDHDOCG.DDEILPGDLMM());
		LKPKEOCIFAI.KBIPJHOOKDL.ForcePreLoadAll();
		FHCOGMKFCOD dataById = LKPKEOCIFAI.KBIPJHOOKDL.GetDataById(MonsterConfigId);
		if (dataById == null)
		{
			return false;
		}
		MJIONMBGACH = dataById.ENDIAEJLCGL;
		return true;
	}

	private static void PDNAHCGHEMF()
	{
		LKPKEOCIFAI.LBMFBKMKOMM(FFHMEDHDOCG.DDEILPGDLMM());
		LKPKEOCIFAI.BBOECKPEKNI.ForcePreLoadAll();
	}

	private static ValueDropdownList<DEHCEOACBMK> OHDCNGFPHLH()
	{
		return new ValueDropdownList<DEHCEOACBMK>
		{
			{
				"玩家距离角度",
				DEHCEOACBMK.PlayerDistanceAngel
			},
			{
				"固定位置",
				DEHCEOACBMK.FixPosition
			}
		};
	}

	public static bool MOOLCFKLNOD(NOIBENINIII DKCCIKDMMLJ)
	{
		if (DKCCIKDMMLJ?.GMFACDDDBBA != null)
		{
			return GGBNEOAABBP.Contains((IBAKHANGCEE)DKCCIKDMMLJ.GMFACDDDBBA.PMNKNAAFMAO);
		}
		return false;
	}

	private static Vector3 COIHMOBHOCL(Vector3 DKAKMONIBJE, float MEEPBPJJGMN)
	{
		return DKAKMONIBJE * MEEPBPJJGMN;
	}

	private bool LBBPJNMHHEF()
	{
		if (!LJEKIMPCGCO(out var MJIONMBGACH))
		{
			return false;
		}
		PDNAHCGHEMF();
		List<NJEJKCJLGKA> list = LKPKEOCIFAI.BBOECKPEKNI.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			NJEJKCJLGKA nJEJKCJLGKA = list.get_Item(i);
			if (nJEJKCJLGKA.LBBIJACAJBE == MJIONMBGACH && nJEJKCJLGKA.ECDKBGDEBBK == Difficulty && nJEJKCJLGKA.IFNNONALBMP == EnemyLevel)
			{
				return true;
			}
		}
		return false;
	}

	public void ANLGPMBFHNJ()
	{
		if (!LBBPJNMHHEF())
		{
			Debug.LogWarning($"[DarKovMonsterGM] No es_enemy_levelproperty row matched, CfgId={MonsterConfigId}, Difficulty={Difficulty}, EnemyLevel={EnemyLevel}");
			return;
		}
		if (!DEJECJJAKDO(out var POBFAHKLMCM))
		{
			Debug.LogWarning("[DarKovMonsterGM] 出生点解析失败，无法创建怪物");
			return;
		}
		SpawnPosition = POBFAHKLMCM;
		if (DHHIHAKOOEM(MonsterConfigId, Difficulty, EnemyLevel, POBFAHKLMCM, out var BELEJMIPJMO))
		{
			Debug.Log($"[DarKovMonsterGM] AOI monster spawn submitted, CfgId={MonsterConfigId}, Difficulty={Difficulty}, EnemyLevel={EnemyLevel}, InstanceId={BELEJMIPJMO}, Pos={POBFAHKLMCM}");
		}
	}

	public void CBHGPDPDOGJ()
	{
		HCNJGHGAOAL(KHLBDCGIDLB.EncounterSound);
	}

	private bool FJJAIAFJPON(out Vector3 POBFAHKLMCM)
	{
		return FJJAIAFJPON(SpawnDistance, SpawnAngel, out POBFAHKLMCM);
	}

	private static List<uint> MKGHMJBMGOM(uint MJIONMBGACH, uint CNIAKPFKFJF)
	{
		PDNAHCGHEMF();
		List<uint> list = new List<uint>();
		HashSet<uint> hashSet = new HashSet<uint>();
		List<NJEJKCJLGKA> list2 = LKPKEOCIFAI.BBOECKPEKNI.GetList();
		for (int i = 0; i < list2.Count; i++)
		{
			NJEJKCJLGKA nJEJKCJLGKA = list2.get_Item(i);
			if (nJEJKCJLGKA.LBBIJACAJBE == MJIONMBGACH && nJEJKCJLGKA.ECDKBGDEBBK == CNIAKPFKFJF && hashSet.Add(nJEJKCJLGKA.IFNNONALBMP))
			{
				list.Add(nJEJKCJLGKA.IFNNONALBMP);
			}
		}
		list.Sort();
		return list;
	}

	private static void BBFODLNCHEG()
	{
		NCKPFMJOBJH.JPKFOILEKIN = !NCKPFMJOBJH.JPKFOILEKIN;
		PDOCNHDPILG.DLPJCGHFIBL(NCKPFMJOBJH.JPKFOILEKIN ? " 怪物AI已暂停" : " 怪物AI已恢复");
	}

	private static bool FJJAIAFJPON(float MEEPBPJJGMN, float DHGMFPJDFNG, out Vector3 POBFAHKLMCM)
	{
		POBFAHKLMCM = Vector3.zero;
		if (!PLMKGJLNIPN(out var GLALOEKLOMI))
		{
			return false;
		}
		Vector3 vector = COIHMOBHOCL(IKLKCHEHHGH(), MEEPBPJJGMN);
		Quaternion quaternion = Quaternion.AngleAxis(DHGMFPJDFNG, Vector3.up);
		return EMKDCEAOPID.FMGGODHBDBA(GLALOEKLOMI + quaternion * vector, out POBFAHKLMCM, 1.5f);
	}

	private void PMOLHIGFNOL()
	{
		BBFODLNCHEG();
	}

	private static Vector3 IKLKCHEHHGH()
	{
		//IL_0067: Invalid comparison between Unknown and VT
		//IL_006a: Invalid comparison between Unknown and I4
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0043: Invalid comparison between Unknown and I4
		((short[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 5;
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Unknown opcode: 0x24*/;
		}
		if (/*Error near IL_0036: Stack underflow*/ >= /*Error near IL_0036: Stack underflow*/)
		{
			if (/*Error near IL_003b: Stack underflow*/ <= /*Error near IL_003b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_003d: Stack underflow*/ == 0)
			{
				if (/*Error near IL_003f: Stack underflow*/ <= /*Error near IL_003f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0042: Stack underflow*/ > 4)
				{
					if ((int)/*Error near IL_0045: Stack underflow*/ <= (int)checked((short)/*Error near IL_0043: Stack underflow*/))
					{
						if (/*Error near IL_0047: Stack underflow*/ < /*Error near IL_0047: Stack underflow*/)
						{
							/*Error near IL_005f: Invalid branch target*/;
						}
						if (/*Error near IL_0049: Stack underflow*/ > /*Error near IL_0049: Stack underflow*/)
						{
							if (/*Error near IL_004b: Stack underflow*/ <= /*Error near IL_004b: Stack underflow*/)
							{
								/*Error near IL_004b: Metadata token must be either a methoddef, memberref or methodspec*/;
							}
							goto IL_0069;
						}
						if (/*Error near IL_0075: Stack underflow*/ < /*Error near IL_0075: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
					}
					_ = 3;
					/*Error: End of method reached without returning.*/;
				}
				/*Error near IL_005d: Unknown opcode: 0xAB*/;
			}
			if (/*Error near IL_006d: Stack underflow*/ > /*Error near IL_006d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 3;
			/*Error near IL_006e: Unknown opcode: 0x24*/;
		}
		Vector3? vector = default;
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0069: Stack underflow*/) > Unsafe.As<Vector3?, UIntPtr>(ref vector))
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_0069;
		IL_0069:
		if ((int)/*Error near IL_006c: Stack underflow*/ > (int)checked((short)/*Error near IL_006a: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_006e: Stack underflow*/ < /*Error near IL_006e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_006e: Unknown opcode: 0x24*/;
	}

	private void NNALJNKDHLF()
	{
		EnemyLevel = 0u;
		PMCECJBBDMA();
	}

	private static string GKCNINFNDLL()
	{
		if (GGBNEOAABBP.Count != 0)
		{
			return string.Join(", ", GGBNEOAABBP);
		}
		return "无";
	}

	public void KNPCBIHDBLI()
	{
		HEIENMGBBPD(InvincibleCamp, DOPNDNCHIAB: true);
		Debug.Log($"[DarKovMonsterGM] Camp invincibility enabled, Camp={InvincibleCamp}");
	}

	public void APAPKEKEJJH()
	{
		GGBNEOAABBP.Clear();
		Debug.Log("[DarKovMonsterGM] 已清空全部阵营无敌状态");
	}

	public static bool EHAHEFFBGBE(out bool DOPNDNCHIAB)
	{
		DOPNDNCHIAB = false;
		PDOCNHDPILG.DLPJCGHFIBL("当前包型不支持敌人阵营无敌 GM");
		return false;
	}

	public void HCNJGHGAOAL(KHLBDCGIDLB MBICEBBJEGC)
	{
		if (!HEODGCFIIHL.JLJOLABANJN(SoundEnemyInstanceId, out var DKCCIKDMMLJ) || DKCCIKDMMLJ.EOOGFICNNAN != GAOIAFMJJNA.EnemyEntity)
		{
			Debug.LogWarning($"[DarKovMonsterGM] Sound target enemy not found, InstanceId={SoundEnemyInstanceId}");
			return;
		}
		EECGILIAIAN eECGILIAIAN = DKCCIKDMMLJ.BLLNJPPEOKF?.NKGFNBPBCGI<EECGILIAIAN>();
		if (eECGILIAIAN == null)
		{
			Debug.LogWarning($"[DarKovMonsterGM] Sound target Puppet is unavailable, InstanceId={SoundEnemyInstanceId}");
			return;
		}
		eECGILIAIAN.HCNJGHGAOAL(MBICEBBJEGC);
		Debug.Log($"[DarKovMonsterGM] Enemy sound requested, InstanceId={SoundEnemyInstanceId}, SoundType={MBICEBBJEGC}");
	}

	public void NPMHHANFMKK()
	{
		HCNJGHGAOAL(KHLBDCGIDLB.DeadSound);
	}

	public void PACEBKACEAE()
	{
		HEIENMGBBPD(InvincibleCamp, DOPNDNCHIAB: false);
		Debug.Log($"[DarKovMonsterGM] Camp invincibility disabled, Camp={InvincibleCamp}");
	}

	private ValueDropdownList<uint> HBKJFGMEIBD()
	{
		PLMKGJLNIPN(out var GLALOEKLOMI);
		FPHGDKJCODL fPHGDKJCODL = new FPHGDKJCODL(GLALOEKLOMI, Vector3.zero, 30f);
		return HEODGCFIIHL.IGKDFJBJCOP(new GAOIAFMJJNA[2]
		{
			GAOIAFMJJNA.EnemyEntity,
			GAOIAFMJJNA.UnitCharacter
		}, false, fPHGDKJCODL);
	}

	private static string JBEBHDFEMOM(NOIBENINIII IGHOKCLHMJE)
	{
		NCKPFMJOBJH bLLNJPPEOKF = IGHOKCLHMJE.BLLNJPPEOKF;
		EFNJNPDBIBH eFNJNPDBIBH = bLLNJPPEOKF.FFEMOGKDGLP();
		long nPCCFMGCDCI = bLLNJPPEOKF.CNFHLMJFGAJ();
		string arg = (BBKMJOEJEMP.OPPPCKPHBKM(bLLNJPPEOKF, out var HIBJHKBGELE) ? $"{Vector3.Distance(IGHOKCLHMJE.COAJIAIFHLN.NNIKPDKALCI, HIBJHKBGELE):F1}m" : "none");
		string arg2 = (BBKMJOEJEMP.KECDMIHNBGL(bLLNJPPEOKF, out var _) ? "yes" : "no");
		return string.Format("#{0} enemy={1} ai={2} ", IGHOKCLHMJE.DECAHODEMEC, IGHOKCLHMJE.LCJGEJKPIFD?.JMMBCAFFMFE ?? 0, IGHOKCLHMJE.LCJGEJKPIFD?.AKFBPHIKGDJ?.NNCMGOEMLFN ?? "-") + $"inCombat={BBKMJOEJEMP.DIGJDBHGEDO(bLLNJPPEOKF)} hasTarget={BBKMJOEJEMP.HACDKFALHOD(bLLNJPPEOKF)} " + $"canReturnHome={bLLNJPPEOKF.IHJCGKDLLNK} distToEntry={arg} returnPoint={arg2} " + $"returning={eFNJNPDBIBH?.LGPCHEGANHC(nPCCFMGCDCI) ?? false} blind={eFNJNPDBIBH?.PGOPMHNKMKF(nPCCFMGCDCI) ?? false}";
	}

	private void MIKOKOCPGCE()
	{
		string text = EOJJINNJCPN.GIEEHAKHJHP();
		if (text == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL("没有 AI，未导出");
			return;
		}
		GUIUtility.systemCopyBuffer = text;
		Debug.Log("[Leash] trace exported: " + text);
		PDOCNHDPILG.DLPJCGHFIBL("已导出（路径已复制）：" + text);
	}

	public static bool GJIIKBPDJJJ(uint CIOFCAPMPOB, out uint BELEJMIPJMO, out Vector3 POBFAHKLMCM)
	{
		BELEJMIPJMO = 0u;
		POBFAHKLMCM = Vector3.zero;
		PDOCNHDPILG.DLPJCGHFIBL("当前包型不支持召唤怪物 GM");
		return false;
	}

	private void OnDrawGizmos()
	{
		if (!drawLeashGizmos || !Application.isPlaying)
		{
			return;
		}
		IReadOnlyList<AGGEBKLHHBE> readOnlyList = DMAIBPDOCDD.OGEJIHNMBNJ?.DINOAIELMGP();
		if (readOnlyList == null)
		{
			return;
		}
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList.get_Item(i) is NOIBENINIII { IGIGMFBACPM: not false, BLLNJPPEOKF: not null, BLLNJPPEOKF: var bLLNJPPEOKF } nOIBENINIII)
			{
				Vector3 vector = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
				if (BBKMJOEJEMP.OPPPCKPHBKM(bLLNJPPEOKF, out var HIBJHKBGELE))
				{
					Gizmos.color = new Color(0.9f, 0.6f, 0.1f);
					Gizmos.DrawWireSphere(HIBJHKBGELE, 0.6f);
				}
				if (BBKMJOEJEMP.KECDMIHNBGL(bLLNJPPEOKF, out var HIBJHKBGELE2))
				{
					Gizmos.color = new Color(0.2f, 0.75f, 0.65f);
					Gizmos.DrawLine(vector + Vector3.up, HIBJHKBGELE2 + Vector3.up);
				}
				EFNJNPDBIBH eFNJNPDBIBH = bLLNJPPEOKF.FFEMOGKDGLP();
				if (eFNJNPDBIBH != null && eFNJNPDBIBH.PGOPMHNKMKF(bLLNJPPEOKF.CNFHLMJFGAJ()))
				{
					Gizmos.color = new Color(0.45f, 0.4f, 0.95f);
					Gizmos.DrawWireCube(vector + Vector3.up * 2.2f, new Vector3(0.8f, 0.15f, 0.8f));
				}
			}
		}
	}

	private void PFILBLCAAHL()
	{
		Difficulty = 0u;
		EnemyLevel = 0u;
		GAHNDHPADFB();
		PMCECJBBDMA();
	}

	private static string OAKMPEKIKOF(FHCOGMKFCOD KIPKCBBNAHF)
	{
		if (KIPKCBBNAHF == null || KIPKCBBNAHF.FPGEFLMBLHH == 0)
		{
			return string.Empty;
		}
		return new BJDKAJNLCPA(KIPKCBBNAHF.FPGEFLMBLHH).JCKANLNOLGO?.FPGEFLMBLHH ?? string.Empty;
	}

	private ValueDropdownList<uint> GAHNDHPADFB()
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		if (!LJEKIMPCGCO(out var MJIONMBGACH))
		{
			Difficulty = 0u;
			EnemyLevel = 0u;
			return valueDropdownList;
		}
		List<uint> list = PJJPKDFMNPE(MJIONMBGACH);
		if (!list.Contains(Difficulty))
		{
			Difficulty = ((list.Count > 0) ? list.get_Item(0) : 0u);
			EnemyLevel = 0u;
		}
		for (int i = 0; i < list.Count; i++)
		{
			valueDropdownList.Add(list.get_Item(i).ToString(), list.get_Item(i));
		}
		return valueDropdownList;
	}

	private bool DEJECJJAKDO(out Vector3 POBFAHKLMCM)
	{
		POBFAHKLMCM = Vector3.zero;
		switch (_monsterType)
		{
		case DEHCEOACBMK.PlayerDistanceAngel:
			return FJJAIAFJPON(out POBFAHKLMCM);
		case DEHCEOACBMK.FixPosition:
			POBFAHKLMCM = SpawnPosition;
			return true;
		default:
			return false;
		}
	}

	private static NOIBENINIII MNEKCHJGJEH(float FLFFOBIOCPG)
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		IReadOnlyList<AGGEBKLHHBE> readOnlyList = DMAIBPDOCDD.OGEJIHNMBNJ?.DINOAIELMGP();
		if (nOIBENINIII == null || readOnlyList == null)
		{
			return null;
		}
		NOIBENINIII result = null;
		float num = FLFFOBIOCPG;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList.get_Item(i) is NOIBENINIII { IGIGMFBACPM: not false, BLLNJPPEOKF: not null } nOIBENINIII2)
			{
				float num2 = Vector3.Distance(nOIBENINIII2.COAJIAIFHLN.NNIKPDKALCI, nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI);
				if (num2 < num)
				{
					num = num2;
					result = nOIBENINIII2;
				}
			}
		}
		return result;
	}

	private void NAFMAGKKIOE()
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		IReadOnlyList<AGGEBKLHHBE> readOnlyList = DMAIBPDOCDD.OGEJIHNMBNJ?.DINOAIELMGP();
		if (nOIBENINIII == null || readOnlyList == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL("没有玩家或 AI");
			return;
		}
		StringBuilder stringBuilder = new StringBuilder("[Leash] status (radius ").Append(leashStatusRadius).Append("m):\n");
		int num = 0;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList.get_Item(i) is NOIBENINIII { IGIGMFBACPM: not false, BLLNJPPEOKF: not null } nOIBENINIII2 && !(Vector3.Distance(nOIBENINIII2.COAJIAIFHLN.NNIKPDKALCI, nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI) > leashStatusRadius))
			{
				stringBuilder.Append(JBEBHDFEMOM(nOIBENINIII2)).Append('\n');
				num++;
			}
		}
		Debug.Log(stringBuilder.ToString());
		PDOCNHDPILG.DLPJCGHFIBL($"已输出 {num} 只怪的脱战状态到 Console");
	}

	public void CNPMLGFNCGE()
	{
		if (BuffId == 0 || BuffCount <= 0)
		{
			Debug.LogWarning("[DarKovMonsterGM] BuffId 或 Buff层数非法，无法添加Buff");
			return;
		}
		if (!HEODGCFIIHL.JLJOLABANJN(BuffSourceInstanceId, out var DKCCIKDMMLJ) || !HEODGCFIIHL.JLJOLABANJN(BuffTargetInstanceId, out var DKCCIKDMMLJ2))
		{
			Debug.LogWarning("[DarKovMonsterGM] Buff来源单位或目标单位不存在，无法添加Buff");
			return;
		}
		if (DKCCIKDMMLJ2.NPNJFEFMCEN == null)
		{
			Debug.LogWarning($"[DarKovMonsterGM] 目标单位不存在BuffComp，Inst={DKCCIKDMMLJ2.DECAHODEMEC}");
			return;
		}
		DKCCIKDMMLJ2.NPNJFEFMCEN.MGENFCLAJHM(new JHKKLBHNJEL
		{
			MCECGOJNAPA = BuffId,
			PLOJGEPEHHL = BuffCount,
			LOHJAGBDEKK = DKCCIKDMMLJ,
			GADJKCPBAOA = new JMIOBPHMOIF(DKCCIKDMMLJ)
		});
		Debug.Log($"[DarKovMonsterGM] 已添加Buff，BuffId={BuffId}, Count={BuffCount}, Source={DKCCIKDMMLJ.DECAHODEMEC}, Target={DKCCIKDMMLJ2.DECAHODEMEC}");
	}

	private void GBGDFJNKFIE()
	{
		DHBKFJPOHIB(out var _);
	}

	private static bool DHHIHAKOOEM(uint FPHPEFAOPBF, uint CNIAKPFKFJF, uint CGHLOLKOIKH, Vector3 POBFAHKLMCM, out uint BELEJMIPJMO)
	{
		BELEJMIPJMO = 0u;
		HMIIBBJDHCE hMIIBBJDHCE = DMAIBPDOCDD.FFKGBEPHKJP;
		if (hMIIBBJDHCE == null)
		{
			Debug.LogWarning("[DarKovMonsterGM] DarKovGameMapManager is not initialized; monster spawn aborted");
			return false;
		}
		DEADNLFFIOM? dEADNLFFIOM = hMIIBBJDHCE.EBNAEJAJIGC(POBFAHKLMCM, FPHPEFAOPBF, CNIAKPFKFJF, CGHLOLKOIKH);
		if (!dEADNLFFIOM.HasValue)
		{
			Debug.LogWarning($"[DarKovMonsterGM] Monster spawn failed, CfgId={FPHPEFAOPBF}, Difficulty={CNIAKPFKFJF}, EnemyLevel={CGHLOLKOIKH}, Pos={POBFAHKLMCM}");
			return false;
		}
		BELEJMIPJMO = dEADNLFFIOM.Value.DECAHODEMEC;
		return true;
	}

	private static bool PLMKGJLNIPN(out Vector3 GLALOEKLOMI)
	{
		//IL_001b: Invalid comparison between Unknown and Obj
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_001e: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (float)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0011: Stack underflow*/ >= /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0013: Stack underflow*/ <= /*Error near IL_0013: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0015: Stack underflow*/ <= /*Error near IL_0015: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (3u != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001d: Stack underflow*/ != /*Error near IL_001d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0020: Stack underflow*/ < (int)checked((ushort)/*Error near IL_001e: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0022: Stack underflow*/ > /*Error near IL_0022: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0024: Stack underflow*/ >= /*Error near IL_0024: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
		HMIIBBJDHCE hMIIBBJDHCE = default;
		if ((object)/*Error near IL_001d: Stack underflow*/ != hMIIBBJDHCE)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0020: Stack underflow*/ < (int)checked((ushort)/*Error near IL_001e: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0022: Stack underflow*/ > /*Error near IL_0022: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0024: Stack underflow*/ >= /*Error near IL_0024: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private static void HEIENMGBBPD(IBAKHANGCEE AHBDNJBNMKM, bool DOPNDNCHIAB)
	{
		if (DOPNDNCHIAB)
		{
			GGBNEOAABBP.Add(AHBDNJBNMKM);
		}
		else
		{
			GGBNEOAABBP.Remove(AHBDNJBNMKM);
		}
	}

	private ValueDropdownList<uint> NMCFAAJJJDM()
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		LKPKEOCIFAI.LBMFBKMKOMM(FFHMEDHDOCG.DDEILPGDLMM());
		LKPKEOCIFAI.KBIPJHOOKDL.ForcePreLoadAll();
		LKPKEOCIFAI.JFAIMDEOJDG.ForcePreLoadAll();
		List<FHCOGMKFCOD> list = LKPKEOCIFAI.KBIPJHOOKDL.GetList();
		list.Sort((FHCOGMKFCOD a, FHCOGMKFCOD b) => a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ));
		foreach (FHCOGMKFCOD item in list)
		{
			string text = ABBILBKKIBA(item);
			valueDropdownList.Add(text, item.IHCHOJFOAAJ);
		}
		if (MonsterConfigId == 0 && list.Count > 0)
		{
			MonsterConfigId = list.get_Item(0).IHCHOJFOAAJ;
		}
		return valueDropdownList;
	}

	private ValueDropdownList<uint> PMCECJBBDMA()
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		if (!LJEKIMPCGCO(out var MJIONMBGACH))
		{
			EnemyLevel = 0u;
			return valueDropdownList;
		}
		List<uint> list = PJJPKDFMNPE(MJIONMBGACH);
		if (!list.Contains(Difficulty))
		{
			Difficulty = ((list.Count > 0) ? list.get_Item(0) : 0u);
		}
		List<uint> list2 = MKGHMJBMGOM(MJIONMBGACH, Difficulty);
		if (!list2.Contains(EnemyLevel))
		{
			EnemyLevel = ((list2.Count > 0) ? list2.get_Item(0) : 0u);
		}
		for (int i = 0; i < list2.Count; i++)
		{
			valueDropdownList.Add(list2.get_Item(i).ToString(), list2.get_Item(i));
		}
		return valueDropdownList;
	}

	private static string ABBILBKKIBA(FHCOGMKFCOD KIPKCBBNAHF)
	{
		if (KIPKCBBNAHF == null)
		{
			return "Invalid Enemy Config";
		}
		string text = KIPKCBBNAHF.LOFOELMBDBM?.EFBNCCHMFCE ?? KIPKCBBNAHF.IHCHOJFOAAJ.ToString();
		string text2 = OAKMPEKIKOF(KIPKCBBNAHF);
		if (string.IsNullOrEmpty(text2))
		{
			return $"CfgId:{KIPKCBBNAHF.IHCHOJFOAAJ} | {text} | ModelId:{KIPKCBBNAHF.FPGEFLMBLHH}";
		}
		return $"CfgId:{KIPKCBBNAHF.IHCHOJFOAAJ} | {text} | {text2} | ModelId:{KIPKCBBNAHF.FPGEFLMBLHH}";
	}

	public static bool DHBKFJPOHIB(out bool DOPNDNCHIAB)
	{
		DOPNDNCHIAB = false;
		PDOCNHDPILG.DLPJCGHFIBL("当前包型不支持不可发现 GM");
		return false;
	}

	private void ACGGDKLMBJN()
	{
		NOIBENINIII nOIBENINIII = MNEKCHJGJEH(float.MaxValue);
		if (nOIBENINIII == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL("附近没有怪");
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(LLLHLDECAFC.CLGIGBJFFBF(nOIBENINIII.DECAHODEMEC, 3000L, "gm") ? $"#{nOIBENINIII.DECAHODEMEC} 强制脱战" : $"#{nOIBENINIII.DECAHODEMEC} 不在战斗，未处理");
		}
	}

	private ValueDropdownList<uint> JLHEFGENMAK()
	{
		return HEODGCFIIHL.IGKDFJBJCOP(new GAOIAFMJJNA[1] { GAOIAFMJJNA.EnemyEntity }, false);
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Invalid branch target*/;
	}

	private void ODOCDIOKDCN()
	{
		darKovCantAddAlert = !darKovCantAddAlert;
	}

	private void PAODPCNFPEM()
	{
		NIFJDBIKOFK();
	}

	public override string NFOHNMBCPAM()
	{
		return "怪物测试";
	}

	private static List<uint> PJJPKDFMNPE(uint MJIONMBGACH)
	{
		PDNAHCGHEMF();
		List<uint> list = new List<uint>();
		HashSet<uint> hashSet = new HashSet<uint>();
		List<NJEJKCJLGKA> list2 = LKPKEOCIFAI.BBOECKPEKNI.GetList();
		for (int i = 0; i < list2.Count; i++)
		{
			NJEJKCJLGKA nJEJKCJLGKA = list2.get_Item(i);
			if (nJEJKCJLGKA.LBBIJACAJBE == MJIONMBGACH && hashSet.Add(nJEJKCJLGKA.ECDKBGDEBBK))
			{
				list.Add(nJEJKCJLGKA.ECDKBGDEBBK);
			}
		}
		list.Sort();
		return list;
	}

	private static void NIFJDBIKOFK()
	{
		int num = LLLHLDECAFC.NIFJDBIKOFK(3000L, "gm");
		PDOCNHDPILG.DLPJCGHFIBL($"强制脱战：{num} 只");
	}
}
