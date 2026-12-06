using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using Sirenix.OdinInspector;
using UnityEngine;

public class DebugDarKovHallQuest : DarKovMonoDebugBase<DebugDarKovHallQuest>
{
	private enum NOJOGLOLKDD
	{
		全部,
		不可承接,
		可承接,
		进行中,
		可交付,
		已完成
	}

	private struct GEAKHFFBALK
	{
		public uint BJHIGAPDGBP;

		public string MOLMKCBPIAH;

		public string JGOFGBGIEGH;

		public GDFEHAAFFIP.OALJIMKFGNN BFNMHCFDELN;

		public string MMKIFHNIEBL;

		public bool JCAOALFMKNA;
	}

	[CompilerGenerated]
	private sealed class DDLLCPLABOE
	{
		public GDFEHAAFFIP quest;

		internal bool EEPMPIECNLB(MHFIKIPKGJJ q)
		{
			return q.BJJDGJBHGNC == quest.BJJDGJBHGNC;
		}

		public DDLLCPLABOE()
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

	[CompilerGenerated]
	private sealed class FDIDJDIAOCP
	{
		public uint questId;

		internal void ICABCGCEJEB(int code)
		{
			AOCOMELACNG.CFAGEAGKLIM($"[面板] 接取回执 quest={questId} code={code}", code != 0);
		}

		public FDIDJDIAOCP()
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

	[CompilerGenerated]
	private sealed class IDEMNDPDJOC
	{
		public uint questId;

		internal void GAAPOHPEKIB(int code)
		{
			AOCOMELACNG.CFAGEAGKLIM($"[面板] 完成回执 quest={questId} code={code}", code != 0);
		}

		public IDEMNDPDJOC()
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

	[CompilerGenerated]
	private sealed class LDIJAJNKEMM
	{
		public GDFEHAAFFIP quest;

		public LDIJAJNKEMM()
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

		internal bool IGKGAKKBLDK(MHFIKIPKGJJ q)
		{
			return q.BJJDGJBHGNC == quest.BJJDGJBHGNC;
		}
	}

	private const float EBJJKIDNCPP = 0.5f;

	private const string GLODLCGOJCJ = "任务总览(卡点一览)";

	public string searchText = string.Empty;

	private NOJOGLOLKDD ECHFDOODHNN;

	private const string LPMCMGAGCGB = "单任务诊断";

	public uint selectedQuestId;

	public uint manualQuestId;

	private const string FGACAPIFDDD = "协议流水(局外任务五协议收发)";

	public bool netLogOnlyError;

	private const string NHCFJDGAJCP = "干预操作(正常业务协议,与玩家操作同通道)";

	public string actionFeedback = "-";

	private readonly List<GEAKHFFBALK> MPDKDKGDONF = new List<GEAKHFFBALK>();

	private readonly List<AOCOMELACNG.GNALAGDLNCO> MIKBHENDDBF = new List<AOCOMELACNG.GNALAGDLNCO>();

	private readonly HashSet<uint> BMLBAGNALCD = new HashSet<uint>();

	private readonly StringBuilder OFALMLOBDNJ = new StringBuilder(256);

	private float OKEMPCGCNIN;

	private int BNKLFDPIBPJ;

	private int PMEBMKOCIPP;

	private int FOMBKEAGAKG;

	private GDFEHAAFFIP PCIFANCDBDD;

	private GUIStyle COAMOAJPKBM;

	private static void KKEOPAOHGOE(string EFAOABPGIJN, Color DEMILDDLMBN, float FGCMPAFPBJP)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		if (/*Error near IL_0001: ldloc 2 (out-of-bounds)*/ > /*Error near IL_0002: ldloc 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ > 5)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000e: Stack underflow*/ <= /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000e: Unknown opcode: 0xBE*/;
	}

	private void ODIHJIDMNIK()
	{
		OEMCCMOIHEK();
		AOCOMELACNG.AOKHNOKFMIC(MIKBHENDDBF);
		int num = 0;
		int num2 = MIKBHENDDBF.Count - 1;
		while (num2 >= 0 && num < 40)
		{
			AOCOMELACNG.GNALAGDLNCO gNALAGDLNCO = MIKBHENDDBF.get_Item(num2);
			if (!netLogOnlyError || gNALAGDLNCO.BEHJPHMPDJJ)
			{
				num++;
				string arg = (gNALAGDLNCO.BEHJPHMPDJJ ? "#ff5555" : "#bbbbbb");
				GUILayout.Label($"<color={arg}>[{gNALAGDLNCO.FJGEBJEBPJG:F1}s] {gNALAGDLNCO.ODABMLGKIBL}</color>", COAMOAJPKBM);
			}
			num2--;
		}
		if (num == 0)
		{
			GUILayout.Label($"(无记录,累计{MIKBHENDDBF.Count}条被筛掉或为空)");
		}
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	private unsafe static string ICBKIPKPJBP(GDFEHAAFFIP.OALJIMKFGNN DCNCKLOKFJM)
	{
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_0004: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			if ((double)/*Error near IL_0009: Stack underflow*/ > (double)(ulong)(long)/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
			{
				if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
				{
					if (/*Error near IL_000f: Stack underflow*/ > /*Error near IL_000f: Stack underflow*/)
					{
						if (/*Error near IL_0011: Stack underflow*/ != /*Error near IL_0011: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0011: Invalid branch target*/;
					}
					_ = *(short*)(nint)/*Error near IL_0041: Stack underflow*/;
					_ = 5;
					/*Error: End of method reached without returning.*/;
				}
				/*Error near IL_003d: Unknown opcode: 0xAC*/;
			}
			if (/*Error near IL_0041: Stack underflow*/ != /*Error near IL_0041: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}
		if (/*Error near IL_002d: Stack underflow*/ >= /*Error near IL_002d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_002f: Stack underflow*/ < /*Error near IL_002f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0035: Stack underflow*/ < 6)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_003b: Stack underflow*/ >= 5)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0041: Stack underflow*/ < 3)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private bool MFOOLICKPJK(GEAKHFFBALK MBGNAOPMGKG)
	{
		if (!string.IsNullOrEmpty(searchText) && !MBGNAOPMGKG.BJHIGAPDGBP.ToString().Contains(searchText) && (MBGNAOPMGKG.MOLMKCBPIAH == null || !MBGNAOPMGKG.MOLMKCBPIAH.Contains(searchText)))
		{
			return false;
		}
		return ECHFDOODHNN switch
		{
			NOJOGLOLKDD.不可承接 => MBGNAOPMGKG.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.NotAcceptable, 
			NOJOGLOLKDD.可承接 => MBGNAOPMGKG.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.Acceptable, 
			NOJOGLOLKDD.进行中 => MBGNAOPMGKG.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.InProgress, 
			NOJOGLOLKDD.可交付 => MBGNAOPMGKG.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit, 
			NOJOGLOLKDD.已完成 => MBGNAOPMGKG.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.Completed, 
			_ => true, 
		};
	}

	private static string HCGGNHLBJAE(uint PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			1u => "主线", 
			2u => "支线", 
			3u => "名枪", 
			4u => "周常", 
			5u => "评级", 
			_ => $"类型{PAPJDGEPNMB}", 
		};
	}

	private void KAHMPLPJLNJ(GDFEHAAFFIP JBMFNALODFH)
	{
		bool flag = ILAHBGFJOHN(JBMFNALODFH);
		HDLEJDGEEGH(flag, "第4站 目标进度", flag ? "必做目标全部完成 → 判定[可交付]" : "存在未完成目标 → 判定[进行中]");
		for (int i = 0; i < JBMFNALODFH.LJAGHNDEDCH.Count; i++)
		{
			MEOAHOMCCNH(JBMFNALODFH.LJAGHNDEDCH.get_Item(i), "初始");
		}
		for (int j = 0; j < JBMFNALODFH.BFANOJMOAPK.Count; j++)
		{
			MEOAHOMCCNH(JBMFNALODFH.BFANOJMOAPK.get_Item(j), $"后续组{JBMFNALODFH.BFANOJMOAPK.get_Item(j).MLCNICPDMMA + 1}");
		}
		if (flag && JBMFNALODFH.HNOBDDMAMNP.HHMAEAELOEM != 1)
		{
			GUILayout.Label("<color=#ffcc44>    ⚠ 交付方式=" + APHKDLEPOOB(JBMFNALODFH.HNOBDDMAMNP.HHMAEAELOEM) + ":大厅不可领,需按交付方式在局内完成</color>", COAMOAJPKBM);
		}
	}

	private void AFDILBLGFHG(FOPPEEBGHKL CCEDPPPHDFI, HADMJIALLOH OHOBGIGFMNL, int KABDNJFGKME, HashSet<uint> LGIDOBOFPCG)
	{
		if (KABDNJFGKME > 8 || !LGIDOBOFPCG.Add(OHOBGIGFMNL.IHCHOJFOAAJ))
		{
			return;
		}
		for (int i = 0; i < OHOBGIGFMNL.ALDHODIFIEJ.Count; i++)
		{
			uint num = OHOBGIGFMNL.ALDHODIFIEJ[i];
			GUILayout.BeginHorizontal();
			GUILayout.Space(KABDNJFGKME * 24);
			HADMJIALLOH dataById = LKPKEOCIFAI.KJPEADEJLAH.GetDataById(num);
			if (dataById == null)
			{
				GUILayout.Label($"<color=#ff66ff>✗ 前置{num}:配置不存在(es_quest_main 无此id)</color>", COAMOAJPKBM);
				GUILayout.EndHorizontal();
				continue;
			}
			bool flag = CCEDPPPHDFI.ONFNJBPPOMK(num);
			string text = (flag ? "<color=#66ff66>✓</color>" : "<color=#ff5555>✗</color>");
			GUILayout.Label(string.Format("{0} 《{1}》({2}) {3}", text, dataById.LOFOELMBDBM?.EFBNCCHMFCE, num, flag ? "已完成" : "未完成"), COAMOAJPKBM);
			if (!flag && GUILayout.Button("下钻诊断", GUILayout.Width(72f)))
			{
				selectedQuestId = num;
			}
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			AFDILBLGFHG(CCEDPPPHDFI, dataById, KABDNJFGKME + 1, LGIDOBOFPCG);
		}
	}

	private static Color IGDNCEDOALG(GDFEHAAFFIP.OALJIMKFGNN DCNCKLOKFJM)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			_ = (float)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0x77*/;
		}
		/*Error near IL_0025: Unknown opcode: 0xA9*/;
	}

	private void FKMOLICHONE()
	{
		FOPPEEBGHKL fOPPEEBGHKL = Singleton<FOPPEEBGHKL>.Instance;
		OEMCCMOIHEK();
		GUILayout.Label("<color=#8fa8bf>范围:局外主线/支线(es_quest)。周常在赛季页、名枪独立解锁体系,不在此列。</color>", COAMOAJPKBM);
		if (fOPPEEBGHKL.DNEILMGMDOH.Count == 0)
		{
			GUILayout.Label("<color=#ff5555>任务列表为空:全量数据未拉取(登录链/大厅主面板会拉;可点干预区[拉取全量任务])</color>", COAMOAJPKBM);
			return;
		}
		DEBLJPKGFLA(fOPPEEBGHKL);
		GUILayout.Label($"共 {MPDKDKGDONF.Count} 条 | 可交付 {BNKLFDPIBPJ} | 可承接 {PMEBMKOCIPP} | 进行中 {FOMBKEAGAKG} | 服务器进行中数据 {fOPPEEBGHKL.KOABBIJMCAC.Count} 条", COAMOAJPKBM);
		int num = 0;
		for (int i = 0; i < MPDKDKGDONF.Count; i++)
		{
			GEAKHFFBALK mBGNAOPMGKG = MPDKDKGDONF.get_Item(i);
			if (MFOOLICKPJK(mBGNAOPMGKG))
			{
				num++;
				GUILayout.BeginHorizontal();
				KKEOPAOHGOE(ICBKIPKPJBP(mBGNAOPMGKG.BFNMHCFDELN), IGDNCEDOALG(mBGNAOPMGKG.BFNMHCFDELN), 84f);
				GUILayout.Label(mBGNAOPMGKG.BJHIGAPDGBP.ToString(), GUILayout.Width(70f));
				GUILayout.Label(mBGNAOPMGKG.MOLMKCBPIAH, GUILayout.Width(150f));
				GUILayout.Label(mBGNAOPMGKG.JGOFGBGIEGH, GUILayout.Width(44f));
				string text = (mBGNAOPMGKG.JCAOALFMKNA ? "#ff5555" : "#bbbbbb");
				GUILayout.Label("<color=" + text + ">" + mBGNAOPMGKG.MMKIFHNIEBL + "</color>", COAMOAJPKBM);
				if (GUILayout.Button("诊断", GUILayout.Width(44f)))
				{
					selectedQuestId = mBGNAOPMGKG.BJHIGAPDGBP;
				}
				GUILayout.EndHorizontal();
			}
		}
		if (num == 0)
		{
			GUILayout.Label("(筛选无结果)");
		}
	}

	private GDFEHAAFFIP JNJHJMPHBHC(uint JIIPEPEMJPO, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		GDFEHAAFFIP gDFEHAAFFIP = Singleton<FOPPEEBGHKL>.Instance.LIKDBGDOEIO(JIIPEPEMJPO);
		if (gDFEHAAFFIP != null)
		{
			PCIFANCDBDD = null;
			return gDFEHAAFFIP;
		}
		if (LKPKEOCIFAI.KJPEADEJLAH.GetDataById(JIIPEPEMJPO) == null)
		{
			PGJKIKKCAPJ = $"任务 {JIIPEPEMJPO} 在 es_quest_main 不存在";
			return null;
		}
		if (PCIFANCDBDD != null && PCIFANCDBDD.BJJDGJBHGNC == JIIPEPEMJPO)
		{
			return PCIFANCDBDD;
		}
		try
		{
			PCIFANCDBDD = new GDFEHAAFFIP(JIIPEPEMJPO);
		}
		catch (Exception ex)
		{
			PGJKIKKCAPJ = $"任务 {JIIPEPEMJPO} 构造失败(目标/条件配置缺失,先跑任务配置体检):{ex.Message}";
			PCIFANCDBDD = null;
			return null;
		}
		return PCIFANCDBDD;
	}

	private ValueDropdownList<uint> EDHOBIFCPLJ()
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		List<GDFEHAAFFIP> list = Singleton<FOPPEEBGHKL>.Instance.DNEILMGMDOH;
		for (int i = 0; i < list.Count; i++)
		{
			GDFEHAAFFIP gDFEHAAFFIP = list.get_Item(i);
			if (gDFEHAAFFIP?.HNOBDDMAMNP != null)
			{
				valueDropdownList.Add($"{gDFEHAAFFIP.BJJDGJBHGNC} {gDFEHAAFFIP.HNOBDDMAMNP.LOFOELMBDBM?.EFBNCCHMFCE} [{ICBKIPKPJBP(gDFEHAAFFIP.BFNMHCFDELN)}]", gDFEHAAFFIP.BJJDGJBHGNC);
			}
		}
		return valueDropdownList;
	}

	private void NIDIJDLKHLN()
	{
		DDLLCPLABOE CS_0024_003C_003E8__locals11 = new DDLLCPLABOE();
		OEMCCMOIHEK();
		if (selectedQuestId == 0)
		{
			GUILayout.Label("未选择任务(总览行点「诊断」或上方下拉/手输选择)。");
			return;
		}
		CS_0024_003C_003E8__locals11.quest = JNJHJMPHBHC(selectedQuestId, out var PGJKIKKCAPJ);
		if (CS_0024_003C_003E8__locals11.quest == null)
		{
			GUILayout.Label("<color=#ff66ff>" + PGJKIKKCAPJ + "</color>", COAMOAJPKBM);
			return;
		}
		FOPPEEBGHKL fOPPEEBGHKL = Singleton<FOPPEEBGHKL>.Instance;
		HADMJIALLOH hNOBDDMAMNP = CS_0024_003C_003E8__locals11.quest.HNOBDDMAMNP;
		bool flag = fOPPEEBGHKL.LIKDBGDOEIO(selectedQuestId) != null;
		GUILayout.Label($"《{hNOBDDMAMNP.LOFOELMBDBM?.EFBNCCHMFCE}》({CS_0024_003C_003E8__locals11.quest.BJJDGJBHGNC})  {HCGGNHLBJAE(hNOBDDMAMNP.PAPJDGEPNMB)}  " + "接取=" + CNPEFPMGDEJ(hNOBDDMAMNP.MLBONCLPFGJ) + "  交付=" + APHKDLEPOOB(hNOBDDMAMNP.HHMAEAELOEM), COAMOAJPKBM);
		if (!flag)
		{
			GUILayout.Label("<color=#ffcc44>⚠ 该任务类型不进大厅任务列表(仅主线/支线进列表),以下为临时诊断视图</color>", COAMOAJPKBM);
		}
		GNDACLHHFBH(CS_0024_003C_003E8__locals11.quest.BFNMHCFDELN);
		GUILayout.Space(4f);
		bool flag2 = fOPPEEBGHKL.ONFNJBPPOMK(CS_0024_003C_003E8__locals11.quest.BJJDGJBHGNC);
		HDLEJDGEEGH(!flag2, "第1站 已完成集", flag2 ? "在已完成集中 → 判定[已完成],流程终点" : "不在已完成集,继续");
		bool flag3 = true;
		for (int i = 0; i < hNOBDDMAMNP.ALDHODIFIEJ.Count; i++)
		{
			if (!fOPPEEBGHKL.ONFNJBPPOMK(hNOBDDMAMNP.ALDHODIFIEJ[i]))
			{
				flag3 = false;
				break;
			}
		}
		bool iFNKOGPEFBM = flag3;
		string gLGNFCLLIKL;
		if (hNOBDDMAMNP.ALDHODIFIEJ.Count != 0)
		{
			gLGNFCLLIKL = (flag3 ? $"{hNOBDDMAMNP.ALDHODIFIEJ.Count} 个前置全部完成" : "存在未完成前置 → 判定[不可承接],卡点在下方红叉处:");
		}
		else
		{
			gLGNFCLLIKL = "无前置,直接通过";
		}
		HDLEJDGEEGH(iFNKOGPEFBM, "第2站 前置任务链", gLGNFCLLIKL);
		AFDILBLGFHG(fOPPEEBGHKL, hNOBDDMAMNP, 1, BMLBAGNALCD);
		BMLBAGNALCD.Clear();
		if (!flag2 & flag3)
		{
			bool flag4 = fOPPEEBGHKL.KOABBIJMCAC.Exists((MHFIKIPKGJJ q) => q.BJJDGJBHGNC == CS_0024_003C_003E8__locals11.quest.BJJDGJBHGNC);
			HDLEJDGEEGH(flag4, "第3站 服务器数据", flag4 ? "服务器有进行中数据 → 已接取" : "服务器无进行中数据 → 尚未接取,往下看接取通道");
			if (!flag4)
			{
				if (hNOBDDMAMNP.MLBONCLPFGJ == 1)
				{
					HDLEJDGEEGH(IFNKOGPEFBM: true, "  接取通道", "大厅接取型(1) → 判定[可承接],任务面板点接取(或干预区代发)");
				}
				else
				{
					HDLEJDGEEGH(IFNKOGPEFBM: false, "  接取通道", "局内接取型(" + CNPEFPMGDEJ(hNOBDDMAMNP.MLBONCLPFGJ) + ") → 大厅判定[不可承接]属正常,进局接取后回大厅可见进度");
				}
			}
			else
			{
				KAHMPLPJLNJ(CS_0024_003C_003E8__locals11.quest);
			}
		}
		GDFEHAAFFIP.OALJIMKFGNN oALJIMKFGNN = FBAAFICHELB(fOPPEEBGHKL, CS_0024_003C_003E8__locals11.quest);
		if (oALJIMKFGNN != CS_0024_003C_003E8__locals11.quest.BFNMHCFDELN)
		{
			GUILayout.Label("<color=#ff5555>⚠ 面板推导(" + ICBKIPKPJBP(oALJIMKFGNN) + ") 与实际状态(" + ICBKIPKPJBP(CS_0024_003C_003E8__locals11.quest.BFNMHCFDELN) + ") 不一致:业务缓存滞后(背包/协议变化后未重算),点干预区[强刷所选任务]再看;仍不一致请截图反馈</color>", COAMOAJPKBM);
		}
	}

	private void PBNAIKJEJLN()
	{
		IDEMNDPDJOC CS_0024_003C_003E8__locals5 = new IDEMNDPDJOC();
		if (selectedQuestId == 0)
		{
			actionFeedback = "未选择任务";
			return;
		}
		CS_0024_003C_003E8__locals5.questId = selectedQuestId;
		Singleton<FOPPEEBGHKL>.Instance.LMLCEHKLHEL(CS_0024_003C_003E8__locals5.questId, (int code) =>
		{
			AOCOMELACNG.CFAGEAGKLIM($"[面板] 完成回执 quest={CS_0024_003C_003E8__locals5.questId} code={code}", code != 0);
		});
		AOCOMELACNG.CFAGEAGKLIM($"[面板] 已发送完成 quest={CS_0024_003C_003E8__locals5.questId}");
		actionFeedback = $"已发送完成 quest={CS_0024_003C_003E8__locals5.questId},回执看协议流水";
	}

	private void FHLEGIMFMEG()
	{
		GDFEHAAFFIP gDFEHAAFFIP = JNJHJMPHBHC(selectedQuestId, out var PGJKIKKCAPJ);
		if (gDFEHAAFFIP == null)
		{
			actionFeedback = (string.IsNullOrEmpty(PGJKIKKCAPJ) ? "未选择任务" : PGJKIKKCAPJ);
			return;
		}
		gDFEHAAFFIP.JLECCHDJNKL();
		actionFeedback = $"已强刷 quest={gDFEHAAFFIP.BJJDGJBHGNC},当前状态={ICBKIPKPJBP(gDFEHAAFFIP.BFNMHCFDELN)}";
	}

	private void AKDCLCMOIJC()
	{
		AOCOMELACNG.NIJCKENBIHJ();
	}

	private void OEMCCMOIHEK()
	{
		if (COAMOAJPKBM == null)
		{
			COAMOAJPKBM = new GUIStyle(GUI.skin.label)
			{
				richText = true
			};
		}
	}

	private static string CNPEFPMGDEJ(uint CKGFDDHHOGO)
	{
		return CKGFDDHHOGO switch
		{
			1u => "1(大厅接取)", 
			2u => "2(局内NPC交互)", 
			3u => "3(局内自动)", 
			_ => $"{CKGFDDHHOGO}(未知)", 
		};
	}

	private void GGAEFGELLPK()
	{
		FDIDJDIAOCP CS_0024_003C_003E8__locals5 = new FDIDJDIAOCP();
		if (selectedQuestId == 0)
		{
			actionFeedback = "未选择任务";
			return;
		}
		CS_0024_003C_003E8__locals5.questId = selectedQuestId;
		Singleton<FOPPEEBGHKL>.Instance.LHNNGAJCGKE(CS_0024_003C_003E8__locals5.questId, (int code) =>
		{
			AOCOMELACNG.CFAGEAGKLIM($"[面板] 接取回执 quest={CS_0024_003C_003E8__locals5.questId} code={code}", code != 0);
		});
		AOCOMELACNG.CFAGEAGKLIM($"[面板] 已发送接取 quest={CS_0024_003C_003E8__locals5.questId}");
		actionFeedback = $"已发送接取 quest={CS_0024_003C_003E8__locals5.questId},回执看协议流水";
	}

	private void FLINNCMGPFA(FOPPEEBGHKL CCEDPPPHDFI, GDFEHAAFFIP JBMFNALODFH, out string EFAOABPGIJN, out bool MPJHDFEHPPA)
	{
		MPJHDFEHPPA = false;
		switch (JBMFNALODFH.BFNMHCFDELN)
		{
		case GDFEHAAFFIP.OALJIMKFGNN.Completed:
			EFAOABPGIJN = "—";
			break;
		case GDFEHAAFFIP.OALJIMKFGNN.NotAcceptable:
		{
			HADMJIALLOH hNOBDDMAMNP = JBMFNALODFH.HNOBDDMAMNP;
			for (int i = 0; i < hNOBDDMAMNP.ALDHODIFIEJ.Count; i++)
			{
				uint num = hNOBDDMAMNP.ALDHODIFIEJ[i];
				if (!CCEDPPPHDFI.ONFNJBPPOMK(num))
				{
					HADMJIALLOH dataById = LKPKEOCIFAI.KJPEADEJLAH.GetDataById(num);
					EFAOABPGIJN = ((dataById != null) ? $"卡:前置《{dataById.LOFOELMBDBM?.EFBNCCHMFCE}》({num})未完成" : $"卡:前置{num}配置不存在");
					MPJHDFEHPPA = dataById == null;
					return;
				}
			}
			EFAOABPGIJN = ((hNOBDDMAMNP.MLBONCLPFGJ != 1) ? $"局内接取型({hNOBDDMAMNP.MLBONCLPFGJ}),大厅不可接属正常" : "不可承接(前置已全完成?点[诊断]核对)");
			MPJHDFEHPPA = hNOBDDMAMNP.MLBONCLPFGJ == 1;
			break;
		}
		case GDFEHAAFFIP.OALJIMKFGNN.Acceptable:
			EFAOABPGIJN = "可接取,任务面板点接取(或干预区代发)";
			break;
		case GDFEHAAFFIP.OALJIMKFGNN.InProgress:
		{
			for (int j = 0; j < JBMFNALODFH.LJAGHNDEDCH.Count; j++)
			{
				HGMFEIEDOKA hGMFEIEDOKA = JBMFNALODFH.LJAGHNDEDCH.get_Item(j);
				if (hGMFEIEDOKA.HNOBDDMAMNP.PBIPMMHIDBI == 0 && !hGMFEIEDOKA.ANCLLGMIGPE())
				{
					EFAOABPGIJN = $"进行中:目标{hGMFEIEDOKA.AEBGIGLHENM} {Mathf.Max(0, hGMFEIEDOKA.NAEJIDJEDKH)}/{hGMFEIEDOKA.AAPHKFHNEPB?.CCFNJIAIHMB ?? 0}";
					return;
				}
			}
			for (int k = 0; k < JBMFNALODFH.BFANOJMOAPK.Count; k++)
			{
				HGMFEIEDOKA hGMFEIEDOKA2 = JBMFNALODFH.BFANOJMOAPK.get_Item(k);
				if (!hGMFEIEDOKA2.ANCLLGMIGPE())
				{
					EFAOABPGIJN = $"进行中:后续目标{hGMFEIEDOKA2.AEBGIGLHENM} {Mathf.Max(0, hGMFEIEDOKA2.NAEJIDJEDKH)}/{hGMFEIEDOKA2.AAPHKFHNEPB?.CCFNJIAIHMB ?? 0}";
					return;
				}
			}
			EFAOABPGIJN = "进行中(目标已全完成?点干预区[强刷]重算)";
			MPJHDFEHPPA = true;
			break;
		}
		case GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit:
			EFAOABPGIJN = ((JBMFNALODFH.HNOBDDMAMNP.HHMAEAELOEM == 1) ? "可交付:任务面板领奖(或干预区代发)" : $"可交付,但交付方式={JBMFNALODFH.HNOBDDMAMNP.HHMAEAELOEM} 需局内交付");
			break;
		default:
			EFAOABPGIJN = "未定义状态(表缺失/数据未初始化)";
			MPJHDFEHPPA = true;
			break;
		}
	}

	private void HNKMOCNKECE()
	{
		Singleton<FOPPEEBGHKL>.Instance.BJIDIKFBHHG((int code) =>
		{
			AOCOMELACNG.CFAGEAGKLIM($"[面板] 全量拉取回执 code={code}", code != 0);
		});
		AOCOMELACNG.CFAGEAGKLIM("[面板] 已发送全量拉取 GetQuests");
		actionFeedback = "已发送全量拉取,结果看协议流水";
	}

	private static int KNFKGOFGENJ(GDFEHAAFFIP.OALJIMKFGNN DCNCKLOKFJM)
	{
		return DCNCKLOKFJM switch
		{
			GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit => 0, 
			GDFEHAAFFIP.OALJIMKFGNN.Acceptable => 1, 
			GDFEHAAFFIP.OALJIMKFGNN.InProgress => 2, 
			GDFEHAAFFIP.OALJIMKFGNN.NotAcceptable => 3, 
			GDFEHAAFFIP.OALJIMKFGNN.Completed => 4, 
			_ => 5, 
		};
	}

	private void HDLEJDGEEGH(bool IFNKOGPEFBM, string FGEANDDHBBM, string GLGNFCLLIKL)
	{
		string text = (IFNKOGPEFBM ? "<color=#66ff66>✓</color>" : "<color=#ff5555>✗</color>");
		GUILayout.Label(text + " <b>" + FGEANDDHBBM + "</b>  " + GLGNFCLLIKL, COAMOAJPKBM);
	}

	private static bool ILAHBGFJOHN(GDFEHAAFFIP JBMFNALODFH)
	{
		for (int i = 0; i < JBMFNALODFH.LJAGHNDEDCH.Count; i++)
		{
			HGMFEIEDOKA hGMFEIEDOKA = JBMFNALODFH.LJAGHNDEDCH.get_Item(i);
			if (hGMFEIEDOKA.HNOBDDMAMNP.PBIPMMHIDBI == 0 && !hGMFEIEDOKA.ANCLLGMIGPE())
			{
				return false;
			}
		}
		for (int j = 0; j < JBMFNALODFH.BFANOJMOAPK.Count; j++)
		{
			if (!JBMFNALODFH.BFANOJMOAPK.get_Item(j).ANCLLGMIGPE())
			{
				return false;
			}
		}
		return true;
	}

	public override string NFOHNMBCPAM()
	{
		return "大厅任务排查";
	}

	private void OEFPILOOGHO(GDFEHAAFFIP.OALJIMKFGNN HPFIIAAENEO, GDFEHAAFFIP.OALJIMKFGNN JOCLPKEJGPM)
	{
		Color dEMILDDLMBN = ((HPFIIAAENEO == JOCLPKEJGPM) ? IGDNCEDOALG(HPFIIAAENEO) : new Color(0.35f, 0.35f, 0.35f));
		KKEOPAOHGOE(ICBKIPKPJBP(HPFIIAAENEO), dEMILDDLMBN, 84f);
	}

	private void DEBLJPKGFLA(FOPPEEBGHKL CCEDPPPHDFI)
	{
		if (Time.realtimeSinceStartup < OKEMPCGCNIN)
		{
			return;
		}
		OKEMPCGCNIN = Time.realtimeSinceStartup + 0.5f;
		MPDKDKGDONF.Clear();
		BNKLFDPIBPJ = 0;
		PMEBMKOCIPP = 0;
		FOMBKEAGAKG = 0;
		List<GDFEHAAFFIP> list = CCEDPPPHDFI.DNEILMGMDOH;
		for (int i = 0; i < list.Count; i++)
		{
			GDFEHAAFFIP gDFEHAAFFIP = list.get_Item(i);
			if (gDFEHAAFFIP?.HNOBDDMAMNP != null)
			{
				GEAKHFFBALK item = new GEAKHFFBALK
				{
					BJHIGAPDGBP = gDFEHAAFFIP.BJJDGJBHGNC,
					MOLMKCBPIAH = gDFEHAAFFIP.HNOBDDMAMNP.LOFOELMBDBM?.EFBNCCHMFCE,
					JGOFGBGIEGH = HCGGNHLBJAE(gDFEHAAFFIP.HNOBDDMAMNP.PAPJDGEPNMB),
					BFNMHCFDELN = gDFEHAAFFIP.BFNMHCFDELN
				};
				FLINNCMGPFA(CCEDPPPHDFI, gDFEHAAFFIP, out item.MMKIFHNIEBL, out item.JCAOALFMKNA);
				switch (gDFEHAAFFIP.BFNMHCFDELN)
				{
				case GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit:
					BNKLFDPIBPJ++;
					break;
				case GDFEHAAFFIP.OALJIMKFGNN.Acceptable:
					PMEBMKOCIPP++;
					break;
				case GDFEHAAFFIP.OALJIMKFGNN.InProgress:
					FOMBKEAGAKG++;
					break;
				}
				MPDKDKGDONF.Add(item);
			}
		}
		MPDKDKGDONF.Sort((GEAKHFFBALK a, GEAKHFFBALK b) =>
		{
			int num = ((!a.JCAOALFMKNA) ? 1 : 0);
			int num2 = ((!b.JCAOALFMKNA) ? 1 : 0);
			if (num != num2)
			{
				return num.CompareTo(num2);
			}
			int num3 = KNFKGOFGENJ(a.BFNMHCFDELN);
			int num4 = KNFKGOFGENJ(b.BFNMHCFDELN);
			return (num3 != num4) ? num3.CompareTo(num4) : a.BJHIGAPDGBP.CompareTo(b.BJHIGAPDGBP);
		});
	}

	private void MEOAHOMCCNH(HGMFEIEDOKA IEELGIJIDAL, string PBIABODJLPL)
	{
		StringBuilder oFALMLOBDNJ = OFALMLOBDNJ;
		oFALMLOBDNJ.Clear();
		if (IEELGIJIDAL.AAPHKFHNEPB == null)
		{
			GUILayout.Label($"<color=#ff66ff>    ✗ [{PBIABODJLPL}] 目标{IEELGIJIDAL.AEBGIGLHENM} 条件配置缺失(es_target_condition),先跑任务配置体检</color>", COAMOAJPKBM);
			return;
		}
		bool flag = IEELGIJIDAL.NAEJIDJEDKH >= 0 && IEELGIJIDAL.ANCLLGMIGPE();
		oFALMLOBDNJ.Append("    ").Append(flag ? "<color=#66ff66>✓</color>" : "<color=#ffcc44>…</color>");
		oFALMLOBDNJ.Append(" [").Append(PBIABODJLPL).Append("] 目标")
			.Append(IEELGIJIDAL.AEBGIGLHENM)
			.Append(' ')
			.Append(IEELGIJIDAL.HNOBDDMAMNP.NJMEEHFJBDF?.EFBNCCHMFCE);
		if (IEELGIJIDAL.NAEJIDJEDKH < 0)
		{
			oFALMLOBDNJ.Append("  <color=#8fa8bf>进度未初始化(服务器未下发过该目标进度,按0算)</color>");
		}
		else
		{
			oFALMLOBDNJ.Append("  ").Append(IEELGIJIDAL.NAEJIDJEDKH).Append('/')
				.Append(IEELGIJIDAL.AAPHKFHNEPB.CCFNJIAIHMB);
		}
		if (IEELGIJIDAL.HNOBDDMAMNP.PBIPMMHIDBI == 1)
		{
			oFALMLOBDNJ.Append(" [可选,不阻塞交付]");
		}
		if (IEELGIJIDAL.NLCEOGLCJCH == MKHGICGKFKH.EsTargetItemGet)
		{
			oFALMLOBDNJ.Append(" <color=#8fa8bf>(收集类:进度实时取局外背包数量)</color>");
		}
		GUILayout.Label(oFALMLOBDNJ.ToString(), COAMOAJPKBM);
	}

	private static GDFEHAAFFIP.OALJIMKFGNN FBAAFICHELB(FOPPEEBGHKL CCEDPPPHDFI, GDFEHAAFFIP JBMFNALODFH)
	{
		LDIJAJNKEMM CS_0024_003C_003E8__locals7 = new LDIJAJNKEMM();
		CS_0024_003C_003E8__locals7.quest = JBMFNALODFH;
		if (CCEDPPPHDFI.ONFNJBPPOMK(CS_0024_003C_003E8__locals7.quest.BJJDGJBHGNC))
		{
			return GDFEHAAFFIP.OALJIMKFGNN.Completed;
		}
		for (int i = 0; i < CS_0024_003C_003E8__locals7.quest.HNOBDDMAMNP.ALDHODIFIEJ.Count; i++)
		{
			if (!CCEDPPPHDFI.ONFNJBPPOMK(CS_0024_003C_003E8__locals7.quest.HNOBDDMAMNP.ALDHODIFIEJ[i]))
			{
				return GDFEHAAFFIP.OALJIMKFGNN.NotAcceptable;
			}
		}
		if (CCEDPPPHDFI.KOABBIJMCAC.Exists((MHFIKIPKGJJ q) => q.BJJDGJBHGNC == CS_0024_003C_003E8__locals7.quest.BJJDGJBHGNC))
		{
			if (!ILAHBGFJOHN(CS_0024_003C_003E8__locals7.quest))
			{
				return GDFEHAAFFIP.OALJIMKFGNN.InProgress;
			}
			return GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit;
		}
		if (CS_0024_003C_003E8__locals7.quest.HNOBDDMAMNP.MLBONCLPFGJ != 1)
		{
			return GDFEHAAFFIP.OALJIMKFGNN.NotAcceptable;
		}
		return GDFEHAAFFIP.OALJIMKFGNN.Acceptable;
	}

	private static string APHKDLEPOOB(uint HIBIJIINAPJ)
	{
		return HIBIJIINAPJ switch
		{
			1u => "1(大厅交付)", 
			2u => "2(局内NPC交付)", 
			_ => $"{HIBIJIINAPJ}(未知)", 
		};
	}

	private void KAANKBDHIHL()
	{
		selectedQuestId = manualQuestId;
	}

	private void GNDACLHHFBH(GDFEHAAFFIP.OALJIMKFGNN JOCLPKEJGPM)
	{
		GUILayout.BeginHorizontal();
		OEFPILOOGHO(GDFEHAAFFIP.OALJIMKFGNN.NotAcceptable, JOCLPKEJGPM);
		OEFPILOOGHO(GDFEHAAFFIP.OALJIMKFGNN.Acceptable, JOCLPKEJGPM);
		OEFPILOOGHO(GDFEHAAFFIP.OALJIMKFGNN.InProgress, JOCLPKEJGPM);
		OEFPILOOGHO(GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit, JOCLPKEJGPM);
		OEFPILOOGHO(GDFEHAAFFIP.OALJIMKFGNN.Completed, JOCLPKEJGPM);
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
	}
}
