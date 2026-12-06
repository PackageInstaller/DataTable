using System;
using System.Collections.Generic;
using LogEngine;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class DarKovNpcGM : DarKovMonoDebugBase<DarKovNpcGM>
{
	private enum NLLOLLEMCOI
	{
		全部,
		配置显示,
		配置隐藏,
		主控列表中存在,
		缓存不一致
	}

	private sealed class EKLKLECCLCG
	{
		public uint DECAHODEMEC;

		public string FOAOBKCPCCJ;

		public string BFNMHCFDELN;

		public string DAMCOCEBPJB;

		public readonly List<MLJGOEMOOOH> FCNDKEFIBKO = new List<MLJGOEMOOOH>();
	}

	private sealed class MLJGOEMOOOH
	{
		public ulong OMLJOLDNBOE;

		public uint JODGEBBLBDG;

		public string MOLMKCBPIAH;

		public string AMAINBNGKAK;

		public string MMPOODBFDHA;

		public string MAAHNFPPCKM;

		public string AJNEJGFMAND;

		public bool GHBBPPICJHA;

		public bool OMOHBLECHME;

		public bool IBLJPGODJKE;

		public bool GFPMNGMJNPE;

		public bool JDCJGCAICCH;

		public KJFMEJDLHDM.MIHJFIFKHNI BJKDKKNAFHC;

		public MLJGOEMOOOH()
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

	[Serializable]
	public sealed class NpcDebugDialogOption
	{
		public HLMIIOLGMIA EffectType = HLMIIOLGMIA.OpenQuestUi;

		public string VisibleCondition = string.Empty;

		public string EffectParam = string.Empty;

		public NpcDebugDialogOption()
		{
		}

		public NpcDebugDialogOption(HLMIIOLGMIA OMDPMFDBGBO)
		{
			EffectType = OMDPMFDBGBO;
		}
	}

	private const string GLODLCGOJCJ = "运行时 NPC 按钮显示检查";

	private const float LDHENOGOIJJ = 0.5f;

	public bool autoRefresh = true;

	public string searchText = string.Empty;

	private NLLOLLEMCOI DHNCOLFOPNJ;

	private List<NOIBENINIII> AILKGDCLKJB = new List<NOIBENINIII>();

	private readonly List<EKLKLECCLCG> MPDKDKGDONF = new List<EKLKLECCLCG>();

	private readonly HashSet<ulong> DGOJEJBNCKC = new HashSet<ulong>();

	private float IIMBFIPJDFH = -1f;

	private string EAKHMFHAJLD = "未检查";

	private int OCIEJOHAIOA;

	private int HLONOCIGKOL;

	private int IJHOEBAFKPD;

	private GUIStyle OJMDOBOKLEJ;

	private GUIStyle COAMOAJPKBM;

	private const int BGDAFOKMHLP = 500;

	private const int PDJKEALAIPH = 5;

	private const uint GHFNCCPOCNP = 999001u;

	private const uint EIMAFGNEEGK = 90001u;

	private const string AFJABOJFCGK = "交互NPC";

	public uint npcInteractConfigId;

	public uint npcEnemyCfgId;

	public int npcDialogOptionCount = 1;

	public List<NpcDebugDialogOption> npcDialogOptions = new List<NpcDebugDialogOption>
	{
		new NpcDebugDialogOption(HLMIIOLGMIA.OpenQuestUi)
	};

	public uint npcTestQuestId;

	public uint npcTestTargetId = 1u;

	public float npcSpawnDistance = 3f;

	[JDIMOFDFJIA]
	public string npcSpawnResult = "本地测试 NPC：任务 UI / 提交 UI / 技能可测试；依赖 Server 的效果仅检查按钮显示。";

	private readonly List<NOIBENINIII> AGEEMLPDDNC = new List<NOIBENINIII>();

	private void KAHLDBDBGJP(MLJGOEMOOOH MBGNAOPMGKG)
	{
		GUILayout.BeginVertical(GUI.skin.box);
		GUILayout.Label(string.Format("{0}  {1} | DialogId={2}", IOAGMPDHOMG(MBGNAOPMGKG.GHBBPPICJHA, "配置显示", "配置隐藏"), MBGNAOPMGKG.MOLMKCBPIAH, MBGNAOPMGKG.JODGEBBLBDG), COAMOAJPKBM);
		GUILayout.Label("PickItem：" + IOAGMPDHOMG(MBGNAOPMGKG.OMOHBLECHME, "有", "无") + " | 主控列表：" + (MBGNAOPMGKG.IBLJPGODJKE ? IOAGMPDHOMG(MBGNAOPMGKG.GFPMNGMJNPE, "有", "无") : "未知") + (MBGNAOPMGKG.JDCJGCAICCH ? " | <color=#ffcb66>缓存不一致，检查刷新链路 / Component 初始化</color>" : string.Empty), COAMOAJPKBM);
		GUILayout.Label(MBGNAOPMGKG.MAAHNFPPCKM, OJMDOBOKLEJ);
		string text;
		if (MBGNAOPMGKG.BJKDKKNAFHC == null)
		{
			text = "（配置缺失）";
		}
		else
		{
			text = (string.IsNullOrWhiteSpace(MBGNAOPMGKG.AMAINBNGKAK) ? "（空，直接通过）" : MBGNAOPMGKG.AMAINBNGKAK);
		}
		GUILayout.Label("VisibleCondition: " + text, OJMDOBOKLEJ);
		bool flag = GUILayout.Toggle(DGOJEJBNCKC.Contains(MBGNAOPMGKG.OMLJOLDNBOE), "展开状态匹配逻辑", GUI.skin.button);
		if (flag)
		{
			DGOJEJBNCKC.Add(MBGNAOPMGKG.OMLJOLDNBOE);
		}
		else
		{
			DGOJEJBNCKC.Remove(MBGNAOPMGKG.OMLJOLDNBOE);
		}
		if (flag)
		{
			EAIIMCNDGEJ(MBGNAOPMGKG);
		}
		GUILayout.EndVertical();
	}

	private static string IOAGMPDHOMG(bool OBFHHPNHBCP, string LOJAMMKBAEM, string ONIFPOFFDEJ)
	{
		if (!OBFHHPNHBCP)
		{
			return "<color=#f08080>" + ONIFPOFFDEJ + "</color>";
		}
		return "<color=#70d58b>" + LOJAMMKBAEM + "</color>";
	}

	private bool MFOOLICKPJK(MLJGOEMOOOH MBGNAOPMGKG, bool HHOFEHNLOMG)
	{
		if (!HHOFEHNLOMG && !BKEJENGDFAC(MBGNAOPMGKG.AJNEJGFMAND))
		{
			return false;
		}
		return DHNCOLFOPNJ switch
		{
			NLLOLLEMCOI.配置显示 => MBGNAOPMGKG.GHBBPPICJHA, 
			NLLOLLEMCOI.配置隐藏 => !MBGNAOPMGKG.GHBBPPICJHA, 
			NLLOLLEMCOI.主控列表中存在 => MBGNAOPMGKG.GFPMNGMJNPE, 
			NLLOLLEMCOI.缓存不一致 => MBGNAOPMGKG.JDCJGCAICCH, 
			_ => true, 
		};
	}

	private static MLJGOEMOOOH FDKIFNNGIDK(NOIBENINIII DKCCIKDMMLJ, NOIBENINIII IIPBFMBCHIO, uint FOOPLJMAJNO, int JFDBEBMJNEE)
	{
		GDAAKJNLGEB gDAAKJNLGEB = GOAIDBIOMNI.JLMICOGNMBA(DKCCIKDMMLJ, FOOPLJMAJNO);
		MLJGOEMOOOH mLJGOEMOOOH = new MLJGOEMOOOH
		{
			OMLJOLDNBOE = (((ulong)DKCCIKDMMLJ.DECAHODEMEC << 32) | (uint)JFDBEBMJNEE),
			JODGEBBLBDG = FOOPLJMAJNO,
			MOLMKCBPIAH = (string.IsNullOrEmpty(gDAAKJNLGEB?.DHIGMFKMCOD?.EFBNCCHMFCE) ? $"Dialog {FOOPLJMAJNO}" : gDAAKJNLGEB.DHIGMFKMCOD.EFBNCCHMFCE),
			AMAINBNGKAK = gDAAKJNLGEB?.DELICBJCBLC,
			IBLJPGODJKE = (IIPBFMBCHIO?.KGEIICEKNJL?.OPNAHLDCHJL != null)
		};
		GDLIBMKHKOO gDLIBMKHKOO = AGFIEOAIEML(DKCCIKDMMLJ.LAGNECEFGEM?.MIFDHNPBDKI, DKCCIKDMMLJ, FOOPLJMAJNO, JFDBEBMJNEE);
		GDLIBMKHKOO gDLIBMKHKOO2 = AGFIEOAIEML(IIPBFMBCHIO?.KGEIICEKNJL?.OPNAHLDCHJL?.FJCKKPPFOEF, DKCCIKDMMLJ, FOOPLJMAJNO, JFDBEBMJNEE);
		mLJGOEMOOOH.OMOHBLECHME = gDLIBMKHKOO != null;
		mLJGOEMOOOH.GFPMNGMJNPE = gDLIBMKHKOO2 != null;
		if (gDAAKJNLGEB == null)
		{
			mLJGOEMOOOH.MAAHNFPPCKM = ((FOOPLJMAJNO == 0) ? "DialogId=0，业务跳过此项" : "DialogTreeData 缺失，业务跳过此项");
			mLJGOEMOOOH.MMPOODBFDHA = "配置缺失，未判定 ActivateType / VisibleCondition";
		}
		else
		{
			PANLIJLPDPN pANLIJLPDPN = JCFBEKBMEJI.KPCHLEACNCP;
			bool flag = pANLIJLPDPN?.PNFHMBMMCCI(FOOPLJMAJNO) ?? false;
			bool flag2 = gDAAKJNLGEB.GADIGGGKFGK == 1 || !flag;
			ref string mMPOODBFDHA = ref mLJGOEMOOOH.MMPOODBFDHA;
			string text = string.Format("ActivateType={0} | Finished={1} | ", gDAAKJNLGEB.GADIGGGKFGK, (pANLIJLPDPN == null) ? "未知（DialogProxy 未初始化）" : flag.ToString());
			string text2;
			if (gDAAKJNLGEB.GADIGGGKFGK == 1)
			{
				text2 = "允许重复，完成后仍保留";
			}
			else if (pANLIJLPDPN == null)
			{
				text2 = "业务未拦截完成记录";
			}
			else
			{
				text2 = (flag2 ? "完成记录通过" : "已完成且不可重复，隐藏");
			}
			mMPOODBFDHA = text + text2;
			mLJGOEMOOOH.BJKDKKNAFHC = KJFMEJDLHDM.MLHKAJMOIDA(gDAAKJNLGEB.DELICBJCBLC);
			mLJGOEMOOOH.GHBBPPICJHA = (!DKCCIKDMMLJ.PCEENLDJAOB & flag2) && mLJGOEMOOOH.BJKDKKNAFHC.FMHHEHFIOLK;
			ref string mAAHNFPPCKM = ref mLJGOEMOOOH.MAAHNFPPCKM;
			string text3;
			if (DKCCIKDMMLJ.PCEENLDJAOB)
			{
				text3 = "NPC 等待 Release，业务不生成按钮";
			}
			else if (flag2)
			{
				text3 = ((!mLJGOEMOOOH.BJKDKKNAFHC.FMHHEHFIOLK) ? "VisibleCondition 不匹配（展开查看期望 / 实际）" : "完成记录和 VisibleCondition 均通过");
			}
			else
			{
				text3 = "对话已完成且 ActivateType != 1";
			}
			mAAHNFPPCKM = text3;
		}
		mLJGOEMOOOH.JDCJGCAICCH = mLJGOEMOOOH.GHBBPPICJHA != mLJGOEMOOOH.OMOHBLECHME || (mLJGOEMOOOH.GFPMNGMJNPE && gDLIBMKHKOO2 != gDLIBMKHKOO);
		mLJGOEMOOOH.AJNEJGFMAND = $"{FOOPLJMAJNO} {mLJGOEMOOOH.MOLMKCBPIAH} {mLJGOEMOOOH.AMAINBNGKAK}";
		return mLJGOEMOOOH;
	}

	private void MLPAIHFJDEL()
	{
		IIMBFIPJDFH = -1f;
	}

	private static string COHLPGDEBHF(HLMIIOLGMIA OMDPMFDBGBO)
	{
		return OMDPMFDBGBO switch
		{
			HLMIIOLGMIA.OpenQuestUi => "打开任务", 
			HLMIIOLGMIA.RemoveItem => "移除物品", 
			HLMIIOLGMIA.UnlockCharacter => "解锁人形", 
			HLMIIOLGMIA.OpenStoreUi => "打开商店", 
			HLMIIOLGMIA.EquipSp => "装备SP", 
			HLMIIOLGMIA.TeleportLevel => "传送关卡", 
			HLMIIOLGMIA.SpawnEnemy => "生成敌人", 
			HLMIIOLGMIA.RemoveEnemy => "移除敌人", 
			HLMIIOLGMIA.GiveReward => "发放奖励", 
			HLMIIOLGMIA.ResetLevel => "重置关卡", 
			HLMIIOLGMIA.CastSkill => "释放技能", 
			HLMIIOLGMIA.PlayTimeline => "播放演出", 
			HLMIIOLGMIA.OpenSubmitUi => "提交任务物品", 
			_ => OMDPMFDBGBO.ToString(), 
		};
	}

	public void EEHFPEDBFKL()
	{
		AGEEMLPDDNC.Clear();
		npcSpawnResult = "已清理本面板生成的 NPC。";
		MLPAIHFJDEL();
	}

	private HLMIIOLGMIA KPAOOPPJFPJ(int JFDBEBMJNEE)
	{
		if (npcDialogOptions == null || JFDBEBMJNEE < 0 || JFDBEBMJNEE >= npcDialogOptions.Count || npcDialogOptions.get_Item(JFDBEBMJNEE) == null || npcDialogOptions.get_Item(JFDBEBMJNEE).EffectType == HLMIIOLGMIA.None)
		{
			return BHDMFOHKHFN(JFDBEBMJNEE);
		}
		return npcDialogOptions.get_Item(JFDBEBMJNEE).EffectType;
	}

	private static bool EFIDOLBMNNE(HLMIIOLGMIA OMDPMFDBGBO)
	{
		if (OMDPMFDBGBO != HLMIIOLGMIA.OpenQuestUi)
		{
			return OMDPMFDBGBO == HLMIIOLGMIA.OpenSubmitUi;
		}
		return true;
	}

	private static GDLIBMKHKOO AGFIEOAIEML(List<EEMLEKMCKEM> FJCKKPPFOEF, NOIBENINIII DKCCIKDMMLJ, uint FOOPLJMAJNO, int JFDBEBMJNEE)
	{
		if (FJCKKPPFOEF == null)
		{
			return null;
		}
		foreach (EEMLEKMCKEM item in FJCKKPPFOEF)
		{
			if (item is GDLIBMKHKOO gDLIBMKHKOO && gDLIBMKHKOO.LAGNECEFGEM == DKCCIKDMMLJ.LAGNECEFGEM && gDLIBMKHKOO.FCILFNOMKLC == FOOPLJMAJNO && gDLIBMKHKOO.OCMHMBMOHJI == JFDBEBMJNEE)
			{
				return gDLIBMKHKOO;
			}
		}
		return null;
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Read out of bounds.*/;
	}

	private void EMDJMNFGBPC()
	{
		IIMBFIPJDFH = Time.realtimeSinceStartup;
		EAKHMFHAJLD = DateTime.Now.ToString("HH:mm:ss");
		MPDKDKGDONF.Clear();
		AILKGDCLKJB.Clear();
		OCIEJOHAIOA = (HLONOCIGKOL = (IJHOEBAFKPD = 0));
		DMAIBPDOCDD.DDIEJIKCEEN.LKOGPJGLDIF(GAOIAFMJJNA.NpcEntity, ref AILKGDCLKJB);
		NOIBENINIII iIPBFMBCHIO = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		foreach (NOIBENINIII item in AILKGDCLKJB)
		{
			if (item == null)
			{
				continue;
			}
			POHFKDOAKPA aBFIBOMEJBN = item.ABFIBOMEJBN;
			string text = item.EECLMFDFDOC?.AKFBPHIKGDJ?.LOFOELMBDBM?.EFBNCCHMFCE ?? item.LCJGEJKPIFD?.AKFBPHIKGDJ?.LOFOELMBDBM?.EFBNCCHMFCE ?? "NPC";
			EKLKLECCLCG eKLKLECCLCG = new EKLKLECCLCG();
			eKLKLECCLCG.DECAHODEMEC = item.DECAHODEMEC;
			eKLKLECCLCG.FOAOBKCPCCJ = $"{text} | NpcId={aBFIBOMEJBN?.OIOGIAAKIGN ?? 0} | InstanceId={item.DECAHODEMEC} | TemplateId={aBFIBOMEJBN?.JPLPGLAMCNK ?? 0}" + (GOAIDBIOMNI.IBJEAHIJELJ(item) ? " | 本地测试 NPC" : string.Empty);
			eKLKLECCLCG.BFNMHCFDELN = $"State={aBFIBOMEJBN?.BFNMHCFDELN} | Alive={item.IGIGMFBACPM} | ExitAOI={item.ILBCCJGNAGL} | Hostile={aBFIBOMEJBN?.LPIMLEKMGJH} | NeedRelease={item.PCEENLDJAOB}";
			eKLKLECCLCG.DAMCOCEBPJB = GIDAKFLCOOA(item, iIPBFMBCHIO);
			EKLKLECCLCG eKLKLECCLCG2 = eKLKLECCLCG;
			MPDKDKGDONF.Add(eKLKLECCLCG2);
			if (aBFIBOMEJBN == null)
			{
				continue;
			}
			for (int i = 0; i < aBFIBOMEJBN.OPBOGMHCCMA.Count; i++)
			{
				MLJGOEMOOOH mLJGOEMOOOH = FDKIFNNGIDK(item, iIPBFMBCHIO, aBFIBOMEJBN.OPBOGMHCCMA.get_Item(i), i);
				eKLKLECCLCG2.FCNDKEFIBKO.Add(mLJGOEMOOOH);
				OCIEJOHAIOA++;
				if (mLJGOEMOOOH.GHBBPPICJHA)
				{
					HLONOCIGKOL++;
				}
				if (mLJGOEMOOOH.JDCJGCAICCH)
				{
					IJHOEBAFKPD++;
				}
			}
		}
		AILKGDCLKJB.Clear();
		MPDKDKGDONF.Sort((EKLKLECCLCG a, EKLKLECCLCG b) => a.DECAHODEMEC.CompareTo(b.DECAHODEMEC));
	}

	private bool ABJAJLFMKFI()
	{
		for (int i = 0; i < npcDialogOptionCount; i++)
		{
			HLMIIOLGMIA hLMIIOLGMIA = KPAOOPPJFPJ(i);
			if (EFIDOLBMNNE(hLMIIOLGMIA) && npcTestQuestId == 0)
			{
				npcSpawnResult = $"选项 {i + 1}（{hLMIIOLGMIA}）需要选择测试任务 ID。";
				LoggerHelper.Error($"[DebugNpc] Option {i + 1} ({hLMIIOLGMIA}) requires a quest ID.");
				return false;
			}
			if (hLMIIOLGMIA == HLMIIOLGMIA.OpenSubmitUi && npcTestTargetId == 0)
			{
				npcSpawnResult = "提交选项需要填写测试 Target ID。";
				return false;
			}
		}
		return true;
	}

	private void FKMOLICHONE()
	{
		if (!Application.isPlaying || DMAIBPDOCDD.DDIEJIKCEEN == null)
		{
			MPDKDKGDONF.Clear();
			DGOJEJBNCKC.Clear();
			IIMBFIPJDFH = -1f;
			GUILayout.Label("进入 DarKov 运行时场景后，检查所有已加载 NPC 的配置按钮。");
			return;
		}
		if (Event.current.type == EventType.Layout && (IIMBFIPJDFH < 0f || (autoRefresh && Time.realtimeSinceStartup - IIMBFIPJDFH >= 0.5f)))
		{
			EMDJMNFGBPC();
		}
		if (OJMDOBOKLEJ == null)
		{
			OJMDOBOKLEJ = new GUIStyle(GUI.skin.label)
			{
				wordWrap = true
			};
			COAMOAJPKBM = new GUIStyle(OJMDOBOKLEJ)
			{
				richText = true
			};
		}
		GUILayout.Label($"NPC {MPDKDKGDONF.Count} | 按钮 {OCIEJOHAIOA} | <color=#70d58b>配置显示 {HLONOCIGKOL}</color> | " + $"<color=#f08080>配置隐藏 {OCIEJOHAIOA - HLONOCIGKOL}</color> | <color=#ffcb66>缓存不一致 {IJHOEBAFKPD}</color>", COAMOAJPKBM);
		GUILayout.Label("最近检查 " + EAKHMFHAJLD + " | " + (autoRefresh ? "自动刷新" : "已暂停，仅显示快照") + "\n配置显示 = 完成记录 + VisibleCondition 通过；PickItem = NPC 已生成的按钮。\n主控列表读取交互 UI 的数据源 SortInteractive，不包含整个 HUD 被隐藏等 UI 状态。", OJMDOBOKLEJ);
		int num = 0;
		foreach (EKLKLECCLCG item in MPDKDKGDONF)
		{
			bool flag = BKEJENGDFAC(item.FOAOBKCPCCJ);
			bool flag2 = ((item.FCNDKEFIBKO.Count == 0) & flag) && DHNCOLFOPNJ == NLLOLLEMCOI.全部;
			foreach (MLJGOEMOOOH item2 in item.FCNDKEFIBKO)
			{
				flag2 |= MFOOLICKPJK(item2, flag);
			}
			if (!flag2)
			{
				continue;
			}
			num++;
			GUILayout.BeginVertical(GUI.skin.box);
			GUILayout.Label(item.FOAOBKCPCCJ, OJMDOBOKLEJ);
			GUILayout.Label(item.BFNMHCFDELN, OJMDOBOKLEJ);
			GUILayout.Label(item.DAMCOCEBPJB, OJMDOBOKLEJ);
			if (item.FCNDKEFIBKO.Count == 0)
			{
				GUILayout.Label("无运行时 DialogTreeIds（或 NpcData 缺失）。", OJMDOBOKLEJ);
			}
			foreach (MLJGOEMOOOH item3 in item.FCNDKEFIBKO)
			{
				if (MFOOLICKPJK(item3, flag))
				{
					KAHLDBDBGJP(item3);
				}
			}
			GUILayout.EndVertical();
		}
		if (num == 0)
		{
			GUILayout.Label((MPDKDKGDONF.Count == 0) ? "当前场景没有已加载的 NPC。" : "筛选无结果。");
		}
	}

	private string PJOHFCMAHDP(HLMIIOLGMIA OMDPMFDBGBO)
	{
		return OMDPMFDBGBO switch
		{
			HLMIIOLGMIA.OpenQuestUi => $"quest_id={npcTestQuestId}", 
			HLMIIOLGMIA.RemoveItem => "item_id=1;item_count=1", 
			HLMIIOLGMIA.UnlockCharacter => "character_id=1", 
			HLMIIOLGMIA.OpenSubmitUi => "1:1", 
			_ => string.Empty, 
		};
	}

	public override string NFOHNMBCPAM()
	{
		return "交互NPC测试";
	}

	public void FDMPCLGAMBC()
	{
		npcSpawnResult = "当前 Build 不支持生成测试 NPC。";
	}

	private void EAIIMCNDGEJ(MLJGOEMOOOH MBGNAOPMGKG)
	{
		GUILayout.Label(MBGNAOPMGKG.MMPOODBFDHA, OJMDOBOKLEJ);
		if (MBGNAOPMGKG.BJKDKKNAFHC == null)
		{
			return;
		}
		GUILayout.Label("12 = QuestGroup：CanAccept→0，Doing / CanFinish→1，Finished→2，其余→0。\n13 = Target：IsFinished→1，其余→0；不存在的 QuestGroup / Target 均失败。\n同组 & 为 AND，组间 | 为 OR；任一组全部通过即可。以下展开所有分支（含业务短路跳过的条件）。", OJMDOBOKLEJ);
		if (MBGNAOPMGKG.BJKDKKNAFHC.JBPDIDKHCFN.Count == 0)
		{
			GUILayout.Label(MBGNAOPMGKG.BJKDKKNAFHC.FMHHEHFIOLK ? "空条件，直接通过。" : "没有有效 OR 条件组，判定失败。", OJMDOBOKLEJ);
		}
		for (int i = 0; i < MBGNAOPMGKG.BJKDKKNAFHC.JBPDIDKHCFN.Count; i++)
		{
			KJFMEJDLHDM.HIAMLFIEGDM hIAMLFIEGDM = MBGNAOPMGKG.BJKDKKNAFHC.JBPDIDKHCFN.get_Item(i);
			GUILayout.Label(string.Format("OR 组 {0}：{1}（组内 AND）", i + 1, IOAGMPDHOMG(hIAMLFIEGDM.FMHHEHFIOLK, "通过", "失败")), COAMOAJPKBM);
			if (hIAMLFIEGDM.BCFFJAPFJGK.Count == 0)
			{
				GUILayout.Label("空 AND 条件组，判定失败。", OJMDOBOKLEJ);
			}
			foreach (KJFMEJDLHDM.GJDHMOHBOCG item in hIAMLFIEGDM.BCFFJAPFJGK)
			{
				GUILayout.Label("  " + IOAGMPDHOMG(item.FMHHEHFIOLK, "通过", "失败") + "  " + item.CPDICJMKIHI, COAMOAJPKBM);
				GUILayout.Label("  期望：" + item.LMKCPOKACKF + "\n  实际：" + item.DDJNMIDFOMD, OJMDOBOKLEJ);
			}
		}
	}

	private void MNDFODJAMIE()
	{
		npcDialogOptionCount = Mathf.Clamp(npcDialogOptionCount, 1, 5);
		if (npcDialogOptions == null)
		{
			npcDialogOptions = new List<NpcDebugDialogOption>();
		}
		while (npcDialogOptions.Count < npcDialogOptionCount)
		{
			npcDialogOptions.Add(new NpcDebugDialogOption(BHDMFOHKHFN(npcDialogOptions.Count)));
		}
		while (npcDialogOptions.Count > npcDialogOptionCount)
		{
			npcDialogOptions.RemoveAt(npcDialogOptions.Count - 1);
		}
		for (int i = 0; i < npcDialogOptions.Count; i++)
		{
			if (npcDialogOptions.get_Item(i) == null)
			{
				npcDialogOptions.set_Item(i, new NpcDebugDialogOption(BHDMFOHKHFN(i)));
			}
			if (npcDialogOptions.get_Item(i).EffectType == HLMIIOLGMIA.None)
			{
				npcDialogOptions.get_Item(i).EffectType = BHDMFOHKHFN(i);
			}
		}
	}

	private bool BKEJENGDFAC(string IMBDBDFDNLH)
	{
		if (!string.IsNullOrWhiteSpace(searchText))
		{
			return IMBDBDFDNLH.IndexOf(searchText.Trim(), StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private static HLMIIOLGMIA BHDMFOHKHFN(int JFDBEBMJNEE)
	{
		return JFDBEBMJNEE switch
		{
			0 => HLMIIOLGMIA.OpenQuestUi, 
			1 => HLMIIOLGMIA.RemoveItem, 
			2 => HLMIIOLGMIA.UnlockCharacter, 
			_ => HLMIIOLGMIA.OpenQuestUi, 
		};
	}

	private void OnDestroy()
	{
		EEHFPEDBFKL();
	}

	private static string GIDAKFLCOOA(NOIBENINIII DKCCIKDMMLJ, NOIBENINIII IIPBFMBCHIO)
	{
		if (!(DKCCIKDMMLJ.LAGNECEFGEM?.HAHCEGNLBLL is HOPAKMKLGAO hOPAKMKLGAO))
		{
			return "NpcBePickContext 未就绪";
		}
		if (!hOPAKMKLGAO.HCOJCCLALEF(IIPBFMBCHIO))
		{
			return "NPC 交互不开放：要求未 Release、未退出 AOI、Alive、非 Hostile 且 State=Ai";
		}
		if (BFHNJOHEMDK.GPINJKGCFKN(DKCCIKDMMLJ))
		{
			return "NPC 被 Guide 交互限制拦截";
		}
		if (DKCCIKDMMLJ.HFPBLLKMPLC == null || !DKCCIKDMMLJ.HFPBLLKMPLC.JHPBPHNNDNB)
		{
			return "交互搜索 Component 缺失或未 Enable";
		}
		return "NPC 交互状态通过；主控列表还受交互范围和最近目标筛选影响";
	}
}
