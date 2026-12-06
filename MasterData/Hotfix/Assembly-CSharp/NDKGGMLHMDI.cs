using System.Collections.Generic;
using Darkov.Common;
using UnityEngine;

public static class NDKGGMLHMDI
{
	public enum PKBHOBGDDHE
	{
		Unchecked,
		EnemyDepot,
		SpawnGroup,
		InteractDepot,
		InteractTemplate,
		Npc,
		InteractOrNpc
	}

	public sealed class HOADEOKMLCB
	{
		public uint BJJDGJBHGNC;

		public uint AEBGIGLHENM;

		public uint ODFNNDKHJOC;

		public string ACKBJCHJADL;

		public string MKFKIGOPDGB;

		public string OKGDADKEBFL;

		public string DNKINNAGKKE;

		public string HPJHGCMDJAB;

		public string KNIKBGOADJF;

		public string OMODCHEEAND;

		public string DGLIFMBFFAK;

		public string BJLHMOBMAMJ;

		public bool AHGDAKGEIAK;

		public bool IGPHADGBGBG;

		public Vector3 BMPKMJAHGJB;

		public HOADEOKMLCB()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private sealed class NGPEBBFGBDI
	{
		public readonly List<string> CBLHHMLLKCE = new List<string>();

		public readonly List<string> ADIILMNPCMN = new List<string>();

		public readonly List<string> CAPOIBMIJAF = new List<string>();

		public bool IGPHADGBGBG;

		public Vector3 BMPKMJAHGJB;
	}

	private sealed class KLECLBPCOCK
	{
		private readonly Dictionary<string, NGPEBBFGBDI> BPFIAEGFEME = new Dictionary<string, NGPEBBFGBDI>();

		public bool LONLMPFAFCA;

		public void GFEJMJGMBNI(PKBHOBGDDHE KAAFGNGLFGL, uint IHCHOJFOAAJ, string IMJEPJKHLDA)
		{
			GMBACJEEACH(KAAFGNGLFGL, IHCHOJFOAAJ).ADIILMNPCMN.Add(IMJEPJKHLDA);
			if (KAAFGNGLFGL == PKBHOBGDDHE.InteractDepot || KAAFGNGLFGL == PKBHOBGDDHE.Npc)
			{
				GFEJMJGMBNI(PKBHOBGDDHE.InteractOrNpc, IHCHOJFOAAJ, IMJEPJKHLDA);
			}
		}

		public void OCDBEMKEIPD(PKBHOBGDDHE KAAFGNGLFGL, uint IHCHOJFOAAJ, string IMJEPJKHLDA, Vector3? OPADFCOKLIM = null)
		{
			NGPEBBFGBDI nGPEBBFGBDI = GMBACJEEACH(KAAFGNGLFGL, IHCHOJFOAAJ);
			nGPEBBFGBDI.CBLHHMLLKCE.Add(IMJEPJKHLDA);
			if (OPADFCOKLIM.HasValue && !nGPEBBFGBDI.IGPHADGBGBG)
			{
				nGPEBBFGBDI.IGPHADGBGBG = true;
				nGPEBBFGBDI.BMPKMJAHGJB = OPADFCOKLIM.Value;
			}
			if (KAAFGNGLFGL == PKBHOBGDDHE.InteractDepot || KAAFGNGLFGL == PKBHOBGDDHE.Npc)
			{
				OCDBEMKEIPD(PKBHOBGDDHE.InteractOrNpc, IHCHOJFOAAJ, IMJEPJKHLDA, OPADFCOKLIM);
			}
		}

		public void GOOGODFJMOC(PKBHOBGDDHE KAAFGNGLFGL, uint IHCHOJFOAAJ, NOIBENINIII DKCCIKDMMLJ)
		{
			if (IHCHOJFOAAJ != 0)
			{
				NGPEBBFGBDI nGPEBBFGBDI = GMBACJEEACH(KAAFGNGLFGL, IHCHOJFOAAJ);
				nGPEBBFGBDI.CAPOIBMIJAF.Add($"instance={DKCCIKDMMLJ.DECAHODEMEC} {DKCCIKDMMLJ.MNBPAODDDJG?.HEAKDELLBPK}");
				nGPEBBFGBDI.IGPHADGBGBG = true;
				nGPEBBFGBDI.BMPKMJAHGJB = DKCCIKDMMLJ.COAJIAIFHLN.NNIKPDKALCI;
				if (KAAFGNGLFGL == PKBHOBGDDHE.InteractDepot || KAAFGNGLFGL == PKBHOBGDDHE.Npc)
				{
					GOOGODFJMOC(PKBHOBGDDHE.InteractOrNpc, IHCHOJFOAAJ, DKCCIKDMMLJ);
				}
			}
		}

		public NGPEBBFGBDI GMBACJEEACH(PKBHOBGDDHE KAAFGNGLFGL, uint IHCHOJFOAAJ)
		{
			string key = string.Concat(KAAFGNGLFGL, ":", IHCHOJFOAAJ);
			if (!BPFIAEGFEME.TryGetValue(key, out var value))
			{
				value = new NGPEBBFGBDI();
				BPFIAEGFEME.Add(key, value);
			}
			return value;
		}
	}

	public struct CKLPCJJIAEH
	{
		public float FJGEBJEBPJG;

		public uint BJJDGJBHGNC;

		public string ODABMLGKIBL;

		public bool BEHJPHMPDJJ;
	}

	private const int OIONPMGFGGK = 512;

	private static readonly List<CKLPCJJIAEH> BPFIAEGFEME = new List<CKLPCJJIAEH>(512);

	private static bool LCECPIAMKOL;

	private static readonly Dictionary<uint, bool> MKNBPNPHGMO = new Dictionary<uint, bool>();

	private static readonly Dictionary<uint, int> AMLLLFOJJNP = new Dictionary<uint, int>();

	public static int PLOJGEPEHHL => BPFIAEGFEME.Count;

	internal static bool HPHAECIGMFP(PABGMDOBDPM DCNCKLOKFJM, uint JIIPEPEMJPO, uint JBJGINICBNL, AOKOAENIODH IEELGIJIDAL)
	{
		if (IEELGIJIDAL != null && IEELGIJIDAL.IEPJMIFCGBD)
		{
			if (JBJGINICBNL == 0)
			{
				return DCNCKLOKFJM == PABGMDOBDPM.Doing;
			}
			return JIIPEPEMJPO == JBJGINICBNL;
		}
		return false;
	}

	private static void DNDBKIGAABC(uint JIIPEPEMJPO, PABGMDOBDPM DCNCKLOKFJM)
	{
		CFAGEAGKLIM(JIIPEPEMJPO, "状态变迁 → " + ICBKIPKPJBP(DCNCKLOKFJM), BDNEIAJJCCF: false);
	}

	public static void ECBBCPNGCMB(uint JIIPEPEMJPO, int JENJHNLHGFO)
	{
		AMLLLFOJJNP.set_Item(JIIPEPEMJPO, JENJHNLHGFO);
		CFAGEAGKLIM(JIIPEPEMJPO, (JENJHNLHGFO == 0) ? "接取回执:成功" : $"接取回执:服务器拒绝 code={JENJHNLHGFO}", JENJHNLHGFO != 0);
	}

	private static void MCNCBDNFAMN(KLECLBPCOCK JFDBEBMJNEE, BKMDJICAOOE JJDBINEHHEK)
	{
		LKPKEOCIFAI.OIGIOGAMABD.ForcePreLoadAll();
		foreach (EJACPDCIOIE item in LKPKEOCIFAI.OIGIOGAMABD.GetList())
		{
			if (item != null && item.CNIAKPFKFJF == JJDBINEHHEK.BJHDNLKHMDJ)
			{
				JFDBEBMJNEE.GFEJMJGMBNI(PKBHOBGDDHE.EnemyDepot, item.ALHBKKJKIEO, $"EnemyDepotV1 uid={item.FJLPDJOIEAI} point_id={item.ALHBKKJKIEO}");
			}
		}
		LKPKEOCIFAI.BJHGNLEIOBN.ForcePreLoadAll();
		foreach (ILJHDKHNLJC item2 in LKPKEOCIFAI.BJHGNLEIOBN.GetList())
		{
			if (item2 != null && item2.CNIAKPFKFJF == JJDBINEHHEK.BJHDNLKHMDJ)
			{
				JFDBEBMJNEE.GFEJMJGMBNI(PKBHOBGDDHE.SpawnGroup, item2.KCIPJFKDOHH, $"EnemySpawnGroupV1 uid={item2.FJLPDJOIEAI} group_id={item2.KCIPJFKDOHH}");
			}
		}
		LKPKEOCIFAI.PGFOMEPKMGE.ForcePreLoadAll();
		foreach (PIIIMEHPPGB item3 in LKPKEOCIFAI.PGFOMEPKMGE.GetList())
		{
			if (item3 != null && item3.CNIAKPFKFJF == JJDBINEHHEK.BJHDNLKHMDJ)
			{
				string iMJEPJKHLDA = $"IobjDepotV1 uid={item3.FJLPDJOIEAI} depot_id={item3.DAIHIDLLBGH} template={item3.PLELINGNBKM}";
				JFDBEBMJNEE.GFEJMJGMBNI(PKBHOBGDDHE.InteractDepot, item3.DAIHIDLLBGH, iMJEPJKHLDA);
				JFDBEBMJNEE.GFEJMJGMBNI(PKBHOBGDDHE.InteractTemplate, item3.PLELINGNBKM, iMJEPJKHLDA);
			}
		}
		LKPKEOCIFAI.LCGBPMMJMMP.ForcePreLoadAll();
		foreach (EPDHJBBJMGM item4 in LKPKEOCIFAI.LCGBPMMJMMP.GetList())
		{
			if (item4 != null && item4.CNIAKPFKFJF == JJDBINEHHEK.BJHDNLKHMDJ)
			{
				JFDBEBMJNEE.GFEJMJGMBNI(PKBHOBGDDHE.Npc, item4.IHCHOJFOAAJ, $"NpcDepotV1 uid={item4.FJLPDJOIEAI} id={item4.IHCHOJFOAAJ}");
			}
		}
	}

	public static bool NDNPNGPFMML(uint JIIPEPEMJPO, out int JENJHNLHGFO)
	{
		return AMLLLFOJJNP.TryGetValue(JIIPEPEMJPO, out JENJHNLHGFO);
	}

	private static KLECLBPCOCK JCOAFEMBAFM(BKMDJICAOOE JJDBINEHHEK)
	{
		KLECLBPCOCK kLECLBPCOCK = new KLECLBPCOCK();
		DarkovLevelConfigSO darkovLevelConfigSO = JJDBINEHHEK.PIKDDJCMPNB;
		kLECLBPCOCK.LONLMPFAFCA = darkovLevelConfigSO != null && darkovLevelConfigSO.levelParts != null;
		if (darkovLevelConfigSO?.levelParts != null)
		{
			for (int i = 0; i < darkovLevelConfigSO.levelParts.Count; i++)
			{
				DarkovLevelConfigPartSO darkovLevelConfigPartSO = darkovLevelConfigSO.levelParts.get_Item(i);
				if (darkovLevelConfigPartSO == null)
				{
					kLECLBPCOCK.LONLMPFAFCA = false;
					continue;
				}
				string text = "SO=" + darkovLevelConfigSO.name + "/Part=" + darkovLevelConfigPartSO.name + "(" + darkovLevelConfigPartSO.partName + ")";
				if (darkovLevelConfigPartSO.interactiveObjects != null)
				{
					KELNPJEPADG(kLECLBPCOCK, darkovLevelConfigPartSO.interactiveObjects.dynamicInstances, text + "/dynamicInstances");
				}
				if (darkovLevelConfigPartSO.monsterSpawn?.spawnGroups != null)
				{
					foreach (DarkovMonsterSpawnGroupConfig spawnGroup in darkovLevelConfigPartSO.monsterSpawn.spawnGroups)
					{
						if (spawnGroup == null)
						{
							kLECLBPCOCK.LONLMPFAFCA = false;
							continue;
						}
						string text2 = text + $"/spawnGroup={spawnGroup.spawnGroupId}({spawnGroup.groupName})";
						kLECLBPCOCK.OCDBEMKEIPD(PKBHOBGDDHE.SpawnGroup, spawnGroup.spawnGroupId, text2);
						if (spawnGroup.spawnPoints == null)
						{
							continue;
						}
						foreach (DarkovMonsterSpawnPointConfig spawnPoint in spawnGroup.spawnPoints)
						{
							if (spawnPoint == null)
							{
								kLECLBPCOCK.LONLMPFAFCA = false;
							}
							else
							{
								kLECLBPCOCK.OCDBEMKEIPD(PKBHOBGDDHE.EnemyDepot, spawnPoint.spawnPointId, text2 + $"/point={spawnPoint.spawnPointId}", spawnPoint.position);
							}
						}
					}
				}
				if (darkovLevelConfigPartSO.npcs?.instances == null)
				{
					continue;
				}
				foreach (DarkovNpcInstanceConfig instance in darkovLevelConfigPartSO.npcs.instances)
				{
					if (instance == null)
					{
						kLECLBPCOCK.LONLMPFAFCA = false;
					}
					else
					{
						kLECLBPCOCK.OCDBEMKEIPD(PKBHOBGDDHE.Npc, instance.instanceId, text + $"/npc={instance.instanceId}", instance.position);
					}
				}
			}
		}
		MCNCBDNFAMN(kLECLBPCOCK, JJDBINEHHEK);
		LFFFNDMKMHG lFFFNDMKMHG = JJDBINEHHEK.JGGPMECKAIE;
		if (lFFFNDMKMHG != null)
		{
			foreach (uint item in lFFFNDMKMHG.KNHOKDHCILE)
			{
				kLECLBPCOCK.OCDBEMKEIPD(PKBHOBGDDHE.InteractDepot, item, $"StageLevel[{lFFFNDMKMHG.FJLPDJOIEAI}].interactive_object_data");
			}
			foreach (uint item2 in lFFFNDMKMHG.LLGNJONPOHF)
			{
				kLECLBPCOCK.OCDBEMKEIPD(PKBHOBGDDHE.Npc, item2, $"StageLevel[{lFFFNDMKMHG.FJLPDJOIEAI}].npc_list");
			}
			foreach (PIIIMEHPPGB item3 in LKPKEOCIFAI.PGFOMEPKMGE.GetList())
			{
				if (item3 != null && item3.CNIAKPFKFJF == JJDBINEHHEK.BJHDNLKHMDJ && lFFFNDMKMHG.KNHOKDHCILE.Contains(item3.DAIHIDLLBGH))
				{
					kLECLBPCOCK.OCDBEMKEIPD(PKBHOBGDDHE.InteractTemplate, item3.PLELINGNBKM, $"StageLevel[{lFFFNDMKMHG.FJLPDJOIEAI}].interactive_object_data -> depot={item3.DAIHIDLLBGH}");
				}
			}
		}
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (gMHPHGGHCAL != null)
		{
			List<NOIBENINIII> PLDNADKNAIA = new List<NOIBENINIII>();
			GAOIAFMJJNA[] array = new GAOIAFMJJNA[3]
			{
				GAOIAFMJJNA.EnemyEntity,
				GAOIAFMJJNA.InterationEntity,
				GAOIAFMJJNA.NpcEntity
			};
			foreach (GAOIAFMJJNA gAOIAFMJJNA in array)
			{
				PLDNADKNAIA.Clear();
				gMHPHGGHCAL.LKOGPJGLDIF(gAOIAFMJJNA, ref PLDNADKNAIA);
				foreach (NOIBENINIII item4 in PLDNADKNAIA)
				{
					if (item4 == null)
					{
						continue;
					}
					if (gAOIAFMJJNA == GAOIAFMJJNA.EnemyEntity)
					{
						kLECLBPCOCK.GOOGODFJMOC(PKBHOBGDDHE.EnemyDepot, item4.LCJGEJKPIFD?.IEDJHPLNIML?.ALHBKKJKIEO ?? 0, item4);
						kLECLBPCOCK.GOOGODFJMOC(PKBHOBGDDHE.SpawnGroup, item4.LCJGEJKPIFD?.NIGNAOPNOIE ?? 0, item4);
						continue;
					}
					uint num = item4.EECLMFDFDOC?.KDILAFCPNBE ?? 0;
					if (num == 0)
					{
						num = item4.ABFIBOMEJBN?.EMLFJCGBGBP ?? 0;
					}
					kLECLBPCOCK.GOOGODFJMOC((gAOIAFMJJNA == GAOIAFMJJNA.NpcEntity) ? PKBHOBGDDHE.Npc : PKBHOBGDDHE.InteractDepot, num, item4);
					kLECLBPCOCK.GOOGODFJMOC(PKBHOBGDDHE.InteractTemplate, item4.EECLMFDFDOC?.NBFMAIGCMHB ?? 0, item4);
				}
			}
		}
		return kLECLBPCOCK;
	}

	public static void NIJCKENBIHJ()
	{
		BPFIAEGFEME.Clear();
		MKNBPNPHGMO.Clear();
		AMLLLFOJJNP.Clear();
	}

	private static string JLIMLHCNOHH(uint JIIPEPEMJPO)
	{
		if (JIIPEPEMJPO == 0)
		{
			return string.Empty;
		}
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (lKPOBDHKNKA?.CPFACOEBHLF != null && lKPOBDHKNKA.CPFACOEBHLF.BDBFECLFMJG(JIIPEPEMJPO, out var NLNIODAMACF))
		{
			return $"《{NLNIODAMACF.MOLMKCBPIAH}》({JIIPEPEMJPO}) ";
		}
		return $"任务({JIIPEPEMJPO}) ";
	}

	private static void OOIDKLLODBD()
	{
		CFAGEAGKLIM(0u, "全量任务数据同步完成", BDNEIAJJCCF: false);
	}

	public static void LHKGICMEMMO()
	{
		if (LCECPIAMKOL)
		{
			FGBKLDGJDIJ.MMEHPMAGGFH.MODICEEOPPK(DNDBKIGAABC);
			FGBKLDGJDIJ.ECGLLIBNCDB.MODICEEOPPK(MGJCHKGPFOB);
			FGBKLDGJDIJ.KJIKPMMIDJL.MODICEEOPPK(PNFOKGDADFO);
			FGBKLDGJDIJ.FFCJICPOAHM.MODICEEOPPK(IBFGHIHFLDN);
			FGBKLDGJDIJ.ADKHCFAPJPD.MODICEEOPPK(OOIDKLLODBD);
			FGBKLDGJDIJ.KNLCPOOGHKI.MODICEEOPPK(PLKELMFOACN);
			LCECPIAMKOL = false;
			MKNBPNPHGMO.Clear();
			CFAGEAGKLIM(0u, "退局:时间轴停止记录", BDNEIAJJCCF: false);
		}
	}

	public static void AHJGOGLCCDO(int EGEJDLPBLCH, int EEDDMBMAADN)
	{
		CFAGEAGKLIM(0u, $"服务器推送:进行中{EGEJDLPBLCH}条/新完成{EEDDMBMAADN}条", BDNEIAJJCCF: false);
	}

	private static void HNEJHGCCIFP(List<HOADEOKMLCB> JNPKKNPHAOK, KLECLBPCOCK JFDBEBMJNEE, GHCJGELIJML NLNIODAMACF, BAFGDOHJGHK IEELGIJIDAL, uint FLAGOKDGNPL, string OHONBAIHFMB, uint IHCHOJFOAAJ, PKBHOBGDDHE KAAFGNGLFGL, string LBAGFFMFJLC)
	{
		NGPEBBFGBDI nGPEBBFGBDI = JFDBEBMJNEE.GMBACJEEACH(KAAFGNGLFGL, IHCHOJFOAAJ);
		bool flag = KAAFGNGLFGL != PKBHOBGDDHE.InteractTemplate && KAAFGNGLFGL != PKBHOBGDDHE.InteractOrNpc && nGPEBBFGBDI.ADIILMNPCMN.Count > 1;
		string kNIKBGOADJF;
		if (nGPEBBFGBDI.CBLHHMLLKCE.Count > 0)
		{
			kNIKBGOADJF = "本关有配置";
		}
		else if (nGPEBBFGBDI.CAPOIBMIJAF.Count > 0)
		{
			kNIKBGOADJF = "仅 Runtime 有，本关配置未找到";
		}
		else
		{
			kNIKBGOADJF = (JFDBEBMJNEE.LONLMPFAFCA ? "本关未配置此 ID" : "本关归属待确认");
		}
		JNPKKNPHAOK.Add(new HOADEOKMLCB
		{
			BJJDGJBHGNC = NLNIODAMACF.NIGNAOPNOIE,
			AEBGIGLHENM = IEELGIJIDAL.AEBGIGLHENM,
			ODFNNDKHJOC = FLAGOKDGNPL,
			ACKBJCHJADL = $"{NLNIODAMACF.NIGNAOPNOIE}《{NLNIODAMACF.MOLMKCBPIAH}》 {NLNIODAMACF.BFNMHCFDELN}",
			OKGDADKEBFL = OHONBAIHFMB,
			DNKINNAGKKE = IHCHOJFOAAJ.ToString(),
			HPJHGCMDJAB = KAAFGNGLFGL.ToString(),
			KNIKBGOADJF = kNIKBGOADJF,
			OMODCHEEAND = ((nGPEBBFGBDI.ADIILMNPCMN.Count == 0) ? "当前难度导出表缺失" : (flag ? "业务 ID 重复" : "当前难度表中存在")),
			DGLIFMBFFAK = ((nGPEBBFGBDI.CAPOIBMIJAF.Count == 0) ? "未创建 / 不在 AOI" : $"已创建 {nGPEBBFGBDI.CAPOIBMIJAF.Count} 个"),
			BJLHMOBMAMJ = LBAGFFMFJLC + "\n本关来源: " + IMAFFIPMCGB(nGPEBBFGBDI.CBLHHMLLKCE) + "\n表记录: " + IMAFFIPMCGB(nGPEBBFGBDI.ADIILMNPCMN) + "\nRuntime: " + IMAFFIPMCGB(nGPEBBFGBDI.CAPOIBMIJAF),
			AHGDAKGEIAK = ((nGPEBBFGBDI.CBLHHMLLKCE.Count == 0 || nGPEBBFGBDI.ADIILMNPCMN.Count == 0) | flag),
			IGPHADGBGBG = nGPEBBFGBDI.IGPHADGBGBG,
			BMPKMJAHGJB = nGPEBBFGBDI.BMPKMJAHGJB
		});
	}

	private static void CFAGEAGKLIM(uint JIIPEPEMJPO, string EFAOABPGIJN, bool BDNEIAJJCCF)
	{
		if (BPFIAEGFEME.Count >= 512)
		{
			BPFIAEGFEME.RemoveAt(0);
		}
		BPFIAEGFEME.Add(new CKLPCJJIAEH
		{
			FJGEBJEBPJG = Time.realtimeSinceStartup,
			BJJDGJBHGNC = JIIPEPEMJPO,
			ODABMLGKIBL = JLIMLHCNOHH(JIIPEPEMJPO) + EFAOABPGIJN,
			BEHJPHMPDJJ = BDNEIAJJCCF
		});
	}

	public static void AOKHNOKFMIC(List<CKLPCJJIAEH> EJAPKFKLGAL)
	{
		EJAPKFKLGAL.Clear();
		EJAPKFKLGAL.AddRange(BPFIAEGFEME);
	}

	public static void NEPCDMAGACE(uint JIIPEPEMJPO, bool HOELBCHFHHA)
	{
		CFAGEAGKLIM(JIIPEPEMJPO, HOELBCHFHHA ? "自动接取:已发送 ReceiveQuest" : "自动接取:发送失败(SendOp=false)", !HOELBCHFHHA);
	}

	private static void IBFGHIHFLDN(uint JIIPEPEMJPO, uint MDGKPNMCALN)
	{
		CFAGEAGKLIM(JIIPEPEMJPO, $"目标{MDGKPNMCALN}达成", BDNEIAJJCCF: false);
	}

	public static void LKGKACJACCJ(uint JIIPEPEMJPO)
	{
		CFAGEAGKLIM(JIIPEPEMJPO, "自动接取:op创建失败(同步系统未创建)", BDNEIAJJCCF: true);
	}

	private static string IMAFFIPMCGB(List<string> MHJJIJFELHB)
	{
		if (MHJJIJFELHB.Count != 0)
		{
			return string.Join("; ", MHJJIJFELHB);
		}
		return "未找到";
	}

	private static string MHBAAFIFOBD(MKHGICGKFKH PAPJDGEPNMB, int OHONBAIHFMB)
	{
		if (PAPJDGEPNMB == MKHGICGKFKH.EsTargetStatusThreshold)
		{
			return "Threshold: param1[0]=Attribute ID，count=阈值，param4[0]=Enemy depot ID（param4为空时监听玩家自身）。";
		}
		return "此列未纳入已核实的关卡引用契约；可能是状态/百分比/Buff/道具等值，保留原值，不因本关查不到同号对象而报缺失。";
	}

	public static void OKJMCMBCJAJ()
	{
		NIJCKENBIHJ();
		if (!LCECPIAMKOL)
		{
			FGBKLDGJDIJ.MMEHPMAGGFH.BKLNOBHICGJ(DNDBKIGAABC);
			FGBKLDGJDIJ.ECGLLIBNCDB.BKLNOBHICGJ(MGJCHKGPFOB);
			FGBKLDGJDIJ.KJIKPMMIDJL.BKLNOBHICGJ(PNFOKGDADFO);
			FGBKLDGJDIJ.FFCJICPOAHM.BKLNOBHICGJ(IBFGHIHFLDN);
			FGBKLDGJDIJ.ADKHCFAPJPD.BKLNOBHICGJ(OOIDKLLODBD);
			FGBKLDGJDIJ.KNLCPOOGHKI.BKLNOBHICGJ(PLKELMFOACN);
			LCECPIAMKOL = true;
			CFAGEAGKLIM(0u, "进局:时间轴开始记录", BDNEIAJJCCF: false);
		}
	}

	public static string ICBKIPKPJBP(PABGMDOBDPM DCNCKLOKFJM)
	{
		return DCNCKLOKFJM switch
		{
			PABGMDOBDPM.Locked => "锁定(前置未完成)", 
			PABGMDOBDPM.CanAccept => "可接取", 
			PABGMDOBDPM.Doing => "进行中", 
			PABGMDOBDPM.CanFinish => "可提交", 
			PABGMDOBDPM.Finished => "已完成", 
			_ => "无状态", 
		};
	}

	private static void KELNPJEPADG(KLECLBPCOCK JFDBEBMJNEE, List<DarkovInteractiveObjectInstanceConfig> FJKAANNKHIK, string IMJEPJKHLDA)
	{
		if (FJKAANNKHIK == null)
		{
			return;
		}
		foreach (DarkovInteractiveObjectInstanceConfig item in FJKAANNKHIK)
		{
			if (item == null)
			{
				JFDBEBMJNEE.LONLMPFAFCA = false;
				continue;
			}
			string iMJEPJKHLDA = IMJEPJKHLDA + $"/depot={item.instanceId} template={item.templateId} normalRefresh={item.normalRefresh}";
			JFDBEBMJNEE.OCDBEMKEIPD(PKBHOBGDDHE.InteractDepot, item.instanceId, iMJEPJKHLDA, item.position);
			JFDBEBMJNEE.OCDBEMKEIPD(PKBHOBGDDHE.InteractTemplate, item.templateId, iMJEPJKHLDA, item.position);
		}
	}

	public static void NAJHJNGGHKF(uint JIIPEPEMJPO, string EFAOABPGIJN)
	{
		CFAGEAGKLIM(JIIPEPEMJPO, "[面板操作] " + EFAOABPGIJN, BDNEIAJJCCF: false);
	}

	public static void JAHMIGIFABE(uint JIIPEPEMJPO, bool LJFHNGCDIMH)
	{
		if (!MKNBPNPHGMO.TryGetValue(JIIPEPEMJPO, out var value) || value != LJFHNGCDIMH)
		{
			MKNBPNPHGMO.set_Item(JIIPEPEMJPO, LJFHNGCDIMH);
			CFAGEAGKLIM(JIIPEPEMJPO, LJFHNGCDIMH ? "自动接取:激活条件满足" : "自动接取:激活条件不满足", !LJFHNGCDIMH);
		}
	}

	private static void PLKELMFOACN(MILELMBOCLO GKMEIICPEMB)
	{
		CFAGEAGKLIM(GKMEIICPEMB.DBOHNGAAECE, GKMEIICPEMB.AFFJPPPMDLD ? $"追踪切换 → 目标{GKMEIICPEMB.AEBGIGLHENM}" : "追踪清除", BDNEIAJJCCF: false);
	}

	private static void PNFOKGDADFO(uint JIIPEPEMJPO)
	{
		CFAGEAGKLIM(JIIPEPEMJPO, "自动接取完成(服务器确认)", BDNEIAJJCCF: false);
	}

	public static PKBHOBGDDHE JJLKHOLEHOL(MKHGICGKFKH PAPJDGEPNMB, int OHONBAIHFMB)
	{
		if (PAPJDGEPNMB == MKHGICGKFKH.EsTargetStatusThreshold)
		{
			if (OHONBAIHFMB != 4)
			{
				return PKBHOBGDDHE.Unchecked;
			}
			return PKBHOBGDDHE.EnemyDepot;
		}
		if (OHONBAIHFMB != 1)
		{
			return PKBHOBGDDHE.Unchecked;
		}
		switch (PAPJDGEPNMB)
		{
		case MKHGICGKFKH.EsTargetEnemyKill:
		case MKHGICGKFKH.EsTargetEnemyHpFirstReach:
		case MKHGICGKFKH.EsTargetEnemyBuff:
			return PKBHOBGDDHE.EnemyDepot;
		case MKHGICGKFKH.EsTargetEnemyGroupAllDead:
			return PKBHOBGDDHE.SpawnGroup;
		case MKHGICGKFKH.EsTargetInteractSuccess:
		case MKHGICGKFKH.EsTargetInteractiveState:
			return PKBHOBGDDHE.InteractDepot;
		case MKHGICGKFKH.EsTargetInteractTemplateSuccess:
			return PKBHOBGDDHE.InteractTemplate;
		default:
			return PKBHOBGDDHE.Unchecked;
		}
	}

	private static void MGJCHKGPFOB(uint JIIPEPEMJPO)
	{
		CFAGEAGKLIM(JIIPEPEMJPO, "任务已接取(进入进行中)", BDNEIAJJCCF: false);
	}

	public static string JDIENICKLBN(List<HOADEOKMLCB> JNPKKNPHAOK, uint JBJGINICBNL = 0u)
	{
		JNPKKNPHAOK.Clear();
		BKMDJICAOOE bKMDJICAOOE = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>();
		APLPBDBPMJG aPLPBDBPMJG = JCFBEKBMEJI.DALEECININJ?.CPFACOEBHLF;
		if (!Application.isPlaying || bKMDJICAOOE == null || bKMDJICAOOE.ILBMFDOIADL == 0 || aPLPBDBPMJG == null)
		{
			return "请在当前关卡与任务配置加载后检测。";
		}
		KLECLBPCOCK kLECLBPCOCK = JCOAFEMBAFM(bKMDJICAOOE);
		HashSet<uint> hashSet = new HashSet<uint>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		foreach (GHCJGELIJML value in aPLPBDBPMJG.JBPDIDKHCFN.Values)
		{
			if (value.BFNMHCFDELN == PABGMDOBDPM.Doing)
			{
				num2++;
			}
			if ((JBJGINICBNL != 0) ? (value.NIGNAOPNOIE != JBJGINICBNL) : (value.BFNMHCFDELN != PABGMDOBDPM.Doing))
			{
				continue;
			}
			foreach (BAFGDOHJGHK item in value.CPKAEMIMMKK)
			{
				AOKOAENIODH dataById = LKPKEOCIFAI.NEEDPLDMGCG.GetDataById(item.AEBGIGLHENM);
				if (dataById == null)
				{
					num4++;
				}
				else if (!dataById.IEPJMIFCGBD)
				{
					num3++;
				}
				else
				{
					if (!HPHAECIGMFP(value.BFNMHCFDELN, value.NIGNAOPNOIE, JBJGINICBNL, dataById))
					{
						continue;
					}
					if (dataById.BKKAPDGPHJN != bKMDJICAOOE.ILBMFDOIADL)
					{
						num5++;
					}
					string mKFKIGOPDGB = $"配置关卡={dataById.BKKAPDGPHJN} / 当前={bKMDJICAOOE.ILBMFDOIADL}" + ((dataById.BKKAPDGPHJN == bKMDJICAOOE.ILBMFDOIADL) ? "（一致）" : "（不一致，仍核对本关 ID）");
					hashSet.Add(value.NIGNAOPNOIE);
					num++;
					OMIONEBGOJB dataById2 = LKPKEOCIFAI.DPDEIFLOINK.GetDataById(dataById.LOAHMCHNFJN);
					if (dataById2 == null)
					{
						JNPKKNPHAOK.Add(new HOADEOKMLCB
						{
							BJJDGJBHGNC = value.NIGNAOPNOIE,
							AEBGIGLHENM = item.AEBGIGLHENM,
							ODFNNDKHJOC = dataById.LOAHMCHNFJN,
							ACKBJCHJADL = $"{value.NIGNAOPNOIE}《{value.MOLMKCBPIAH}》",
							OKGDADKEBFL = "target_condition",
							MKFKIGOPDGB = mKFKIGOPDGB,
							DNKINNAGKKE = dataById.LOAHMCHNFJN.ToString(),
							HPJHGCMDJAB = "Condition",
							KNIKBGOADJF = "无法读取 param1/2/3/4",
							OMODCHEEAND = "es_target_condition 缺失",
							DGLIFMBFFAK = "—",
							BJLHMOBMAMJ = $"es_quest_target[{item.AEBGIGLHENM}].icon_show=true -> target_condition={dataById.LOAHMCHNFJN} 查不到记录。",
							AHGDAKGEIAK = true
						});
						continue;
					}
					POLFKFKIBFK pOLFKFKIBFK = new POLFKFKIBFK(dataById2.IHCHOJFOAAJ, dataById2.PAPJDGEPNMB, dataById2.CCFNJIAIHMB, new List<int>(dataById2.BGHNGDJOPPC), new List<int>(dataById2.MLFAICGELIL), new List<int>(dataById2.MOJFFFDCIOM), new List<int>(dataById2.BJLEOIPFPBO));
					string text = $"es_quest_target[{item.AEBGIGLHENM}].icon_show=true -> target_condition={pOLFKFKIBFK.BJHIGAPDGBP}\n" + $"Type={pOLFKFKIBFK.NLCEOGLCJCH} target_stage={dataById.BKKAPDGPHJN} stage_id={dataById.AKLDKDNDKIP} " + $"CurrentLevel={bKMDJICAOOE.ILBMFDOIADL} Finished={item.CHBHOPHEGHL}";
					List<int>[] array = new List<int>[4] { pOLFKFKIBFK.EIJHCFIFEOE, pOLFKFKIBFK.MOMDNMIEKKE, pOLFKFKIBFK.PNKOHEKIGCP, pOLFKFKIBFK.ICEANNMBOCO };
					int count = JNPKKNPHAOK.Count;
					for (int i = 0; i < array.Length; i++)
					{
						List<int> list = array[i];
						PKBHOBGDDHE pKBHOBGDDHE = JJLKHOLEHOL(pOLFKFKIBFK.NLCEOGLCJCH, i + 1);
						if (list == null || list.Count == 0)
						{
							bool flag = pOLFKFKIBFK.NLCEOGLCJCH == MKHGICGKFKH.EsTargetStatusThreshold && i == 3;
							JNPKKNPHAOK.Add(new HOADEOKMLCB
							{
								BJJDGJBHGNC = value.NIGNAOPNOIE,
								AEBGIGLHENM = item.AEBGIGLHENM,
								ODFNNDKHJOC = pOLFKFKIBFK.BJHIGAPDGBP,
								ACKBJCHJADL = $"{value.NIGNAOPNOIE}《{value.MOLMKCBPIAH}》",
								OKGDADKEBFL = "param" + (i + 1),
								DNKINNAGKKE = "(空)",
								HPJHGCMDJAB = pKBHOBGDDHE.ToString(),
								KNIKBGOADJF = (flag ? "玩家自身" : ((pKBHOBGDDHE == PKBHOBGDDHE.Unchecked) ? "—" : "引用为空")),
								OMODCHEEAND = "—",
								DGLIFMBFFAK = "—",
								BJLHMOBMAMJ = text,
								AHGDAKGEIAK = (!flag && pKBHOBGDDHE != PKBHOBGDDHE.Unchecked)
							});
							continue;
						}
						for (int j = 0; j < list.Count; j++)
						{
							string text2 = $"param{i + 1}[{j}]";
							PKBHOBGDDHE pKBHOBGDDHE2 = ((pOLFKFKIBFK.NLCEOGLCJCH != MKHGICGKFKH.EsTargetStatusThreshold || j == 0) ? pKBHOBGDDHE : PKBHOBGDDHE.Unchecked);
							if (list.get_Item(j) <= 0 || pKBHOBGDDHE2 == PKBHOBGDDHE.Unchecked)
							{
								JNPKKNPHAOK.Add(new HOADEOKMLCB
								{
									BJJDGJBHGNC = value.NIGNAOPNOIE,
									AEBGIGLHENM = item.AEBGIGLHENM,
									ODFNNDKHJOC = pOLFKFKIBFK.BJHIGAPDGBP,
									ACKBJCHJADL = $"{value.NIGNAOPNOIE}《{value.MOLMKCBPIAH}》",
									OKGDADKEBFL = text2,
									DNKINNAGKKE = list.get_Item(j).ToString(),
									HPJHGCMDJAB = pKBHOBGDDHE2.ToString(),
									KNIKBGOADJF = ((pKBHOBGDDHE2 == PKBHOBGDDHE.Unchecked) ? "不作关卡 ID 结论" : "无有效正数 ID"),
									OMODCHEEAND = "—",
									DGLIFMBFFAK = "—",
									BJLHMOBMAMJ = text + "\n" + MHBAAFIFOBD(pOLFKFKIBFK.NLCEOGLCJCH, i + 1),
									AHGDAKGEIAK = (pKBHOBGDDHE2 != PKBHOBGDDHE.Unchecked)
								});
							}
							else
							{
								HNEJHGCCIFP(JNPKKNPHAOK, kLECLBPCOCK, value, item, pOLFKFKIBFK.BJHIGAPDGBP, text2, (uint)list.get_Item(j), pKBHOBGDDHE2, text);
							}
						}
					}
					for (int k = count; k < JNPKKNPHAOK.Count; k++)
					{
						JNPKKNPHAOK.get_Item(k).MKFKIGOPDGB = mKFKIGOPDGB;
						JNPKKNPHAOK.get_Item(k).AHGDAKGEIAK |= dataById.BKKAPDGPHJN != bKMDJICAOOE.ILBMFDOIADL;
					}
				}
			}
		}
		int num6 = 0;
		foreach (HOADEOKMLCB item2 in JNPKKNPHAOK)
		{
			if (item2.AHGDAKGEIAK)
			{
				num6++;
			}
		}
		return $"Level={bKMDJICAOOE.ILBMFDOIADL} Difficulty={bKMDJICAOOE.BJHDNLKHMDJ} | 进行中任务 {num2} / 命中任务 {hashSet.Count} " + $"/ icon_show=true 的 Target {num} / 明细 {JNPKKNPHAOK.Count} / 需核对 {num6}\n" + $"跳过 icon_show=false: {num3}，Target 表记录缺失: {num4}；关卡不一致但已列出: {num5}\n" + "范围=" + ((JBJGINICBNL == 0) ? "全部 Doing 任务" : ("指定任务 " + JBJGINICBNL)) + " | 本关 SO 索引" + string.Format("{0} | {1:F1}s 快照", kLECLBPCOCK.LONLMPFAFCA ? "完整" : "不完整，缺失项只能标待确认", Time.realtimeSinceStartup);
	}
}
