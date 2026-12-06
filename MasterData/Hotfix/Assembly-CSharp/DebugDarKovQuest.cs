using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Sirenix.OdinInspector;
using UnityEngine;

public class DebugDarKovQuest : DarKovMonoDebugBase<DebugDarKovQuest>
{
	private enum KELGPENDAEE
	{
		全部,
		疑似卡住,
		锁定,
		可接取,
		进行中,
		可提交,
		已完成
	}

	private struct FALLNCGOLOP
	{
		public uint BJHIGAPDGBP;

		public string MOLMKCBPIAH;

		public string JGOFGBGIEGH;

		public PABGMDOBDPM BFNMHCFDELN;

		public string MMKIFHNIEBL;

		public bool JCAOALFMKNA;

		public bool BIGACLLMJJG;
	}

	[CompilerGenerated]
	private sealed class CCFEKANEKLO
	{
		public uint questId;

		internal void ICABCGCEJEB(int code)
		{
			NDKGGMLHMDI.ECBBCPNGCMB(questId, code);
		}

		public CCFEKANEKLO()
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
	private sealed class EBJMNFPOPDA
	{
		public uint questId;

		public EBJMNFPOPDA()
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

		internal void DJGBDEEHBMA(int code)
		{
			NDKGGMLHMDI.NAJHJNGGHKF(questId, $"提交回执 code={code}");
		}
	}

	private const string KFDOEDEKIDK = "场景标注(Gizmos,画当前诊断任务)";

	public bool drawGizmos = true;

	public bool drawConditionAreas = true;

	public bool drawTargetAreas = true;

	public bool drawInteractTargets = true;

	private List<NOIBENINIII> PBBACLMPBKK = new List<NOIBENINIII>();

	private const string CECECMINCFO = "icon_show=true 的 target → condition → param 对照";

	public bool paramOnlyIssues;

	public string paramSearch = string.Empty;

	private readonly List<NDKGGMLHMDI.HOADEOKMLCB> MALFFDOEIJK = new List<NDKGGMLHMDI.HOADEOKMLCB>();

	private string GIJLFCHAFLE = "点击核对，逐项查看 param 的 ID 是否配置在本关。";

	private uint ENJMLHKNACE;

	private int EKFEDCPJAHH;

	private Vector2 BIFHMHNKGIF;

	private int LANHJGGPHIK = -1;

	private const string HACADJBIMNN = "任务GM(纯客户端沙盒)";

	private const string IABMFNKFMCJ = "任务GM(纯客户端沙盒)/1 沙盒数据";

	private const string LDAEOACEHHM = "任务GM(纯客户端沙盒)/2 任务接取";

	private const string NNOABMEPPBB = "任务GM(纯客户端沙盒)/3 Target追踪与推进";

	private const string KBOHHHCGPCA = "任务GM(纯客户端沙盒)/4 交付与失败";

	public KLHLNPFLBCH gmQuestType = KLHLNPFLBCH.Main;

	public uint gmQuestId;

	public uint gmTargetId;

	public uint gmTargetAdvanceCount = 1u;

	[JDIMOFDFJIA]
	public string gmScenarioFeedback = "建议先点击“进入沙盒并清空全部任务”。";

	private const float EBJJKIDNCPP = 0.5f;

	private const string GLODLCGOJCJ = "任务总览(卡点一览)";

	public string searchText = string.Empty;

	private KELGPENDAEE ECHFDOODHNN;

	private const string LPMCMGAGCGB = "单任务诊断";

	public uint selectedQuestId;

	private const string DNGONPOGKAD = "接取链路时间轴";

	public bool timelineOnlyError;

	public bool timelineOnlySelected;

	private const string NHCFJDGAJCP = "干预操作(正常业务op,GM命令待服务器支持后接入)";

	public string actionFeedback = "-";

	private readonly List<FALLNCGOLOP> MPDKDKGDONF = new List<FALLNCGOLOP>();

	private readonly List<string> EPGIILLPDHG = new List<string>();

	private readonly List<NDKGGMLHMDI.CKLPCJJIAEH> IKAGIGDPMMH = new List<NDKGGMLHMDI.CKLPCJJIAEH>();

	private readonly HashSet<uint> BMLBAGNALCD = new HashSet<uint>();

	private readonly StringBuilder OFALMLOBDNJ = new StringBuilder(256);

	private float OKEMPCGCNIN;

	private int EFNAHJLGBMI;

	private int MDKLCOCONIM;

	private GUIStyle COAMOAJPKBM;

	private void MFFPIAIHECG()
	{
		GHCJGELIJML gHCJGELIJML = CANADCFJFGF();
		if (gHCJGELIJML == null)
		{
			return;
		}
		for (int i = 0; i < gHCJGELIJML.OHEPBOGNHNE.Count; i++)
		{
			if (PNIPONLFCAK.DOKFFFJFPCG(gHCJGELIJML.OHEPBOGNHNE.get_Item(i), out var OEKBDIEELED, out var _))
			{
				EECPEAAMEIC(OEKBDIEELED);
				return;
			}
		}
		actionFeedback = "该任务无位置类激活条件";
	}

	private void APMFLHIDANE()
	{
		LKPOBDHKNKA lKPOBDHKNKA = DCAJGJDMIPN();
		if (lKPOBDHKNKA != null)
		{
			gmScenarioFeedback = (lKPOBDHKNKA.PMGEEJHFOHF(gmQuestId, gmTargetId, out var PGJKIKKCAPJ) ? $"已在本地完成 Target {gmTargetId}。" : BHHBPDPHPME(PGJKIKKCAPJ));
		}
	}

	private void DEBLJPKGFLA(LKPOBDHKNKA GPCMDMHHFIH)
	{
		if (Time.realtimeSinceStartup < OKEMPCGCNIN)
		{
			return;
		}
		OKEMPCGCNIN = Time.realtimeSinceStartup + 0.5f;
		MPDKDKGDONF.Clear();
		EFNAHJLGBMI = 0;
		MDKLCOCONIM = 0;
		List<GHCJGELIJML> list = GPCMDMHHFIH.CPFACOEBHLF.CELHLAAMEDA();
		for (int i = 0; i < list.Count; i++)
		{
			GHCJGELIJML gHCJGELIJML = list.get_Item(i);
			EPGIILLPDHG.Clear();
			CCEMNHDKILF(GPCMDMHHFIH.CPFACOEBHLF, gHCJGELIJML, EPGIILLPDHG);
			FALLNCGOLOP item = new FALLNCGOLOP
			{
				BJHIGAPDGBP = gHCJGELIJML.NIGNAOPNOIE,
				MOLMKCBPIAH = gHCJGELIJML.MOLMKCBPIAH,
				JGOFGBGIEGH = HCGGNHLBJAE(gHCJGELIJML.NLCEOGLCJCH),
				BFNMHCFDELN = gHCJGELIJML.BFNMHCFDELN,
				BIGACLLMJJG = (EPGIILLPDHG.Count > 0)
			};
			FLINNCMGPFA(GPCMDMHHFIH, gHCJGELIJML, EPGIILLPDHG.Count, out item.MMKIFHNIEBL, out item.JCAOALFMKNA);
			if (item.BIGACLLMJJG)
			{
				EFNAHJLGBMI++;
			}
			if (item.JCAOALFMKNA || item.BIGACLLMJJG)
			{
				MDKLCOCONIM++;
			}
			MPDKDKGDONF.Add(item);
		}
		MPDKDKGDONF.Sort((FALLNCGOLOP a, FALLNCGOLOP b) =>
		{
			int num = ((!a.BIGACLLMJJG) ? (a.JCAOALFMKNA ? 1 : 2) : 0);
			int num2 = ((!b.BIGACLLMJJG) ? (b.JCAOALFMKNA ? 1 : 2) : 0);
			return (num != num2) ? num.CompareTo(num2) : a.BJHIGAPDGBP.CompareTo(b.BJHIGAPDGBP);
		});
	}

	private void LACDGFCMAKB(GHCJGELIJML NLNIODAMACF)
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		for (int i = 0; i < NLNIODAMACF.OHEPBOGNHNE.Count; i++)
		{
			OILMGFLEBNC oILMGFLEBNC = NLNIODAMACF.OHEPBOGNHNE.get_Item(i);
			if (PNIPONLFCAK.DOKFFFJFPCG(oILMGFLEBNC, out var OEKBDIEELED, out var KKLLNAOJDIL))
			{
				float num = ((nOIBENINIII != null) ? (nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI - OEKBDIEELED).magnitude : (-1f));
				bool flag = num >= 0f && num < KKLLNAOJDIL;
				Gizmos.color = (flag ? Color.green : Color.red);
				Gizmos.DrawWireSphere(OEKBDIEELED, KKLLNAOJDIL);
				Gizmos.DrawLine(OEKBDIEELED, OEKBDIEELED + Vector3.up * 4f);
				string text;
				if (num < 0f)
				{
					text = "玩家未创建";
				}
				else
				{
					text = (flag ? $"圈内(距{num:F1}m)" : $"圈外,还差{num - KKLLNAOJDIL:F1}m");
				}
				FMBGEHMHHAE(OEKBDIEELED + Vector3.up * 4.5f, $"《{NLNIODAMACF.MOLMKCBPIAH}》激活条件{oILMGFLEBNC.BJHIGAPDGBP} 半径{KKLLNAOJDIL:F1}m {text}");
			}
		}
	}

	private static string HCGGNHLBJAE(KLHLNPFLBCH PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			KLHLNPFLBCH.Main => "主线", 
			KLHLNPFLBCH.Side => "支线", 
			KLHLNPFLBCH.FamousGun => "名枪", 
			KLHLNPFLBCH.Weekly => "周常", 
			KLHLNPFLBCH.HunterRating => "评级", 
			_ => "未知", 
		};
	}

	private static string BHHBPDPHPME(string PGJKIKKCAPJ)
	{
		if (!string.IsNullOrEmpty(PGJKIKKCAPJ))
		{
			return PGJKIKKCAPJ;
		}
		return "操作失败，请检查任务、Target 和当前本地状态。";
	}

	private void ANLOFGMOPHN()
	{
		if (!Application.isPlaying)
		{
			gmScenarioFeedback = "请在运行游戏后预览任务完成提示。";
			return;
		}
		GHCJGELIJML gHCJGELIJML = DLCNIMCEOOJ();
		string text = ((gHCJGELIJML != null && gHCJGELIJML.NLCEOGLCJCH == KLHLNPFLBCH.FamousGun) ? gHCJGELIJML.MOLMKCBPIAH : "名枪任务完成提示测试");
		gmScenarioFeedback = (PDOCNHDPILG.DDKFNNNCHPN(new MDLJFHGGMJE(text, KLHLNPFLBCH.FamousGun)) ? ("已播放名枪任务完成提示：" + text + "。") : "名枪任务完成提示播放失败，请检查 UI 资源。");
	}

	private void FKMOLICHONE()
	{
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (lKPOBDHKNKA?.CPFACOEBHLF == null)
		{
			GUILayout.Label("任务系统未初始化(未进局)。");
			return;
		}
		DEBLJPKGFLA(lKPOBDHKNKA);
		OEMCCMOIHEK();
		GUILayout.Label($"共 {MPDKDKGDONF.Count} 条 | 配置异常 {EFNAHJLGBMI} | 疑似卡住 {MDKLCOCONIM}", COAMOAJPKBM);
		int num = 0;
		for (int i = 0; i < MPDKDKGDONF.Count; i++)
		{
			FALLNCGOLOP mBGNAOPMGKG = MPDKDKGDONF.get_Item(i);
			if (MFOOLICKPJK(mBGNAOPMGKG))
			{
				num++;
				GUILayout.BeginHorizontal();
				KKEOPAOHGOE(NDKGGMLHMDI.ICBKIPKPJBP(mBGNAOPMGKG.BFNMHCFDELN), IGDNCEDOALG(mBGNAOPMGKG.BFNMHCFDELN), 96f);
				GUILayout.Label(mBGNAOPMGKG.BJHIGAPDGBP.ToString(), GUILayout.Width(70f));
				GUILayout.Label(mBGNAOPMGKG.MOLMKCBPIAH, GUILayout.Width(150f));
				GUILayout.Label(mBGNAOPMGKG.JGOFGBGIEGH, GUILayout.Width(44f));
				string text;
				if (mBGNAOPMGKG.BIGACLLMJJG)
				{
					text = "#ff66ff";
				}
				else
				{
					text = (mBGNAOPMGKG.JCAOALFMKNA ? "#ff5555" : "#bbbbbb");
				}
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

	private void MCCMEKEMJJK()
	{
		LKPOBDHKNKA lKPOBDHKNKA = DCAJGJDMIPN();
		if (lKPOBDHKNKA != null)
		{
			gmScenarioFeedback = (lKPOBDHKNKA.JKLLDDLLKFJ(gmQuestId, gmTargetId, out var PGJKIKKCAPJ) ? $"已本地提交物品并完成 Target {gmTargetId}；未检查或扣除真实背包物品。" : BHHBPDPHPME(PGJKIKKCAPJ));
		}
	}

	private void DPAFGICFKNB()
	{
		BIAKICGPHCB(0u);
	}

	private static Color IGDNCEDOALG(PABGMDOBDPM DCNCKLOKFJM)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			_ = (float)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0x77*/;
		}
		/*Error near IL_0025: Unknown opcode: 0xA9*/;
	}

	private void GFPOHJDKABJ(LKPOBDHKNKA GPCMDMHHFIH, GHCJGELIJML NLNIODAMACF, out string EFAOABPGIJN, out bool MPJHDFEHPPA)
	{
		MPJHDFEHPPA = false;
		if (NLNIODAMACF.KAEHEKEHHOM == 3)
		{
			if (GPCMDMHHFIH.LBEDPLBDNME(NLNIODAMACF.NIGNAOPNOIE))
			{
				EFAOABPGIJN = "本局已放弃,不再自动接取";
				return;
			}
			if (!GPCMDMHHFIH.HPOPPHBFMNO)
			{
				EFAOABPGIJN = "卡:HUD未就绪,自动接取门未开";
				MPJHDFEHPPA = true;
				return;
			}
			IReadOnlyList<OILMGFLEBNC> readOnlyList = NLNIODAMACF.OHEPBOGNHNE;
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				DJBOAAOECFO dJBOAAOECFO = PNIPONLFCAK.MLHKAJMOIDA(readOnlyList.get_Item(i));
				if (!dJBOAAOECFO.FMHHEHFIOLK)
				{
					string text = PNIPONLFCAK.EAHNGIEMEHA(readOnlyList.get_Item(i).NLCEOGLCJCH);
					EFAOABPGIJN = (dJBOAAOECFO.LMNMEKNNMCG ? ("卡:条件[" + text + "]配置格式错") : ("待条件:[" + text + "] " + dJBOAAOECFO.DDJNMIDFOMD));
					MPJHDFEHPPA = dJBOAAOECFO.LMNMEKNNMCG;
					return;
				}
			}
			int JENJHNLHGFO;
			if (GPCMDMHHFIH.JAKPGLIOKCM(NLNIODAMACF.NIGNAOPNOIE))
			{
				EFAOABPGIJN = "已发接取,等服务器回执";
			}
			else if (NDKGGMLHMDI.NDNPNGPFMML(NLNIODAMACF.NIGNAOPNOIE, out JENJHNLHGFO) && JENJHNLHGFO != 0)
			{
				EFAOABPGIJN = $"卡:服务器拒绝接取 code={JENJHNLHGFO}(自动重试中)";
				MPJHDFEHPPA = true;
			}
			else
			{
				EFAOABPGIJN = "条件已满足,等下一轮自动接取(≤1s)";
			}
		}
		else if (NLNIODAMACF.KAEHEKEHHOM == 2)
		{
			EFAOABPGIJN = $"待NPC交互接取(目标{NLNIODAMACF.IAIBHKIGMGF})";
		}
		else
		{
			EFAOABPGIJN = "待手动接取";
		}
	}

	private void AFDILBLGFHG(APLPBDBPMJG MBBHKLONBBA, GHCJGELIJML NLNIODAMACF, int KABDNJFGKME, HashSet<uint> LGIDOBOFPCG)
	{
		if (KABDNJFGKME > 8 || !LGIDOBOFPCG.Add(NLNIODAMACF.NIGNAOPNOIE))
		{
			return;
		}
		for (int i = 0; i < NLNIODAMACF.LNJFCHCCFOF.Count; i++)
		{
			uint num = NLNIODAMACF.LNJFCHCCFOF.get_Item(i);
			GUILayout.BeginHorizontal();
			GUILayout.Space(KABDNJFGKME * 24);
			if (!MBBHKLONBBA.BDBFECLFMJG(num, out var NLNIODAMACF2))
			{
				GUILayout.Label($"<color=#ff66ff>✗ 前置{num}:配置不存在(es_quest_main 无此id)</color>", COAMOAJPKBM);
				GUILayout.EndHorizontal();
				continue;
			}
			bool flag = MBBHKLONBBA.CHBHOPHEGHL(num);
			string text = (flag ? "<color=#66ff66>✓</color>" : "<color=#ff5555>✗</color>");
			GUILayout.Label($"{text} 《{NLNIODAMACF2.MOLMKCBPIAH}》({num}) {NDKGGMLHMDI.ICBKIPKPJBP(NLNIODAMACF2.BFNMHCFDELN)}", COAMOAJPKBM);
			if (!flag && GUILayout.Button("下钻诊断", GUILayout.Width(72f)))
			{
				selectedQuestId = num;
			}
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			AFDILBLGFHG(MBBHKLONBBA, NLNIODAMACF2, KABDNJFGKME + 1, LGIDOBOFPCG);
		}
	}

	private void DEOOBKJJBAI(LKPOBDHKNKA GPCMDMHHFIH, GHCJGELIJML NLNIODAMACF)
	{
		if (GPCMDMHHFIH.MFFODKEPICM)
		{
			GUILayout.Label("<color=#ffcc44>⚠ 任务沙盒激活中:自动接取停跑,真实op回包被暂存到退出沙盒</color>", COAMOAJPKBM);
		}
		if (NLNIODAMACF.KAEHEKEHHOM == 3)
		{
			GUILayout.Label("<b>接取通道:自动接取(1s轮询)</b>", COAMOAJPKBM);
			if (GPCMDMHHFIH.LBEDPLBDNME(NLNIODAMACF.NIGNAOPNOIE))
			{
				HDLEJDGEEGH(IFNKOGPEFBM: false, "  门0 放弃拦截", "本局已放弃该任务,自动接取不再尝试(服务器重同步前保持)");
			}
			bool flag = GPCMDMHHFIH.HPOPPHBFMNO;
			HDLEJDGEEGH(flag, "  门1 HUD就绪", flag ? "主任务HUD已就绪" : "HUD未就绪,自动接取整体不跑(进局初期属正常)");
			bool flag2 = true;
			IReadOnlyList<OILMGFLEBNC> readOnlyList = NLNIODAMACF.OHEPBOGNHNE;
			if (readOnlyList.Count == 0)
			{
				HDLEJDGEEGH(IFNKOGPEFBM: true, "  门2 激活条件", "无条件,直接通过");
			}
			else
			{
				for (int i = 0; i < readOnlyList.Count; i++)
				{
					DJBOAAOECFO dJBOAAOECFO = PNIPONLFCAK.MLHKAJMOIDA(readOnlyList.get_Item(i));
					flag2 &= dJBOAAOECFO.FMHHEHFIOLK;
					string text = PNIPONLFCAK.EAHNGIEMEHA(readOnlyList.get_Item(i).NLCEOGLCJCH);
					string text2 = (dJBOAAOECFO.LMNMEKNNMCG ? "(配置格式错!)" : string.Empty);
					HDLEJDGEEGH(dJBOAAOECFO.FMHHEHFIOLK, "  门2 条件[" + text + "]" + text2, "期望:" + dJBOAAOECFO.LMKCPOKACKF + " | 实际:" + dJBOAAOECFO.DDJNMIDFOMD);
				}
			}
			int JENJHNLHGFO;
			if (GPCMDMHHFIH.JAKPGLIOKCM(NLNIODAMACF.NIGNAOPNOIE))
			{
				HDLEJDGEEGH(IFNKOGPEFBM: true, "  门3 请求在途", "接取请求已发出,等服务器回执/推送(长时间停留=回包丢失,干预区[清在途集])");
			}
			else if (NDKGGMLHMDI.NDNPNGPFMML(NLNIODAMACF.NIGNAOPNOIE, out JENJHNLHGFO) && JENJHNLHGFO != 0)
			{
				HDLEJDGEEGH(IFNKOGPEFBM: false, "  门3 服务器回执", $"上次接取被拒绝 code={JENJHNLHGFO}(拒绝已自动解卡,条件满足会再次尝试;反复拒绝看时间轴)");
			}
			else if (flag & flag2)
			{
				HDLEJDGEEGH(IFNKOGPEFBM: true, "  结论", "全部门通过 → 下一轮(≤1s)将自动发送接取;持续停留此态请看时间轴");
			}
		}
		else if (NLNIODAMACF.KAEHEKEHHOM == 2)
		{
			GUILayout.Label("<b>接取通道:NPC/交互物交互接取</b>", COAMOAJPKBM);
			NOIBENINIII nOIBENINIII = BDHGDJAMBFA(NLNIODAMACF.IAIBHKIGMGF);
			HDLEJDGEEGH(nOIBENINIII != null, $"  交互目标 {NLNIODAMACF.IAIBHKIGMGF}", (nOIBENINIII != null) ? $"场景中已找到(Inst={nOIBENINIII.DECAHODEMEC}),头顶应显示可接取气泡" : "场景中未找到该交互目标实体!(配置id错误/目标未刷出/已销毁)");
		}
		else
		{
			GUILayout.Label($"<b>接取通道:手动接取(AcceptType={NLNIODAMACF.KAEHEKEHHOM},任务面板发起)</b>", COAMOAJPKBM);
		}
	}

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

	private void COGNICFBMKN()
	{
		HFCBFMBEOFI(gmTargetId, gmTargetAdvanceCount);
	}

	private void EDAKGMGGBHB()
	{
		LKPOBDHKNKA lKPOBDHKNKA = GFEAKIHAMLK();
		if (lKPOBDHKNKA != null)
		{
			gmScenarioFeedback = (lKPOBDHKNKA.ALHLEINHINB(gmQuestId, out var PGJKIKKCAPJ) ? $"已在本地触发任务失败: {gmQuestId}。" : BHHBPDPHPME(PGJKIKKCAPJ));
		}
	}

	private void AACJKJNDGFA()
	{
		LKPOBDHKNKA lKPOBDHKNKA = GFEAKIHAMLK();
		if (lKPOBDHKNKA != null)
		{
			lKPOBDHKNKA.FAMNDGPEINP(gmQuestId);
			gmScenarioFeedback = $"已重置任务表现记录: {gmQuestId}。";
		}
	}

	private void JILAOOCIPAD()
	{
		EBJMNFPOPDA CS_0024_003C_003E8__locals5 = new EBJMNFPOPDA();
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (lKPOBDHKNKA?.CPFACOEBHLF == null || selectedQuestId == 0 || !lKPOBDHKNKA.CPFACOEBHLF.BDBFECLFMJG(selectedQuestId, out var NLNIODAMACF))
		{
			actionFeedback = "未选择任务或未进局";
			return;
		}
		BAFGDOHJGHK bAFGDOHJGHK = NLNIODAMACF.OBOPPMCEKLH();
		if (bAFGDOHJGHK == null)
		{
			actionFeedback = "该任务无当前目标";
			return;
		}
		CS_0024_003C_003E8__locals5.questId = selectedQuestId;
		lKPOBDHKNKA.IOBADGPMKDH(CS_0024_003C_003E8__locals5.questId, bAFGDOHJGHK.AEBGIGLHENM, (int code) =>
		{
			NDKGGMLHMDI.NAJHJNGGHKF(CS_0024_003C_003E8__locals5.questId, $"提交回执 code={code}");
		});
		NDKGGMLHMDI.NAJHJNGGHKF(CS_0024_003C_003E8__locals5.questId, $"手动提交目标{bAFGDOHJGHK.AEBGIGLHENM}");
		actionFeedback = $"已发送提交 quest={CS_0024_003C_003E8__locals5.questId} target={bAFGDOHJGHK.AEBGIGLHENM},回执看时间轴";
	}

	private void KAHMPLPJLNJ(GHCJGELIJML NLNIODAMACF)
	{
		for (int i = 0; i < NLNIODAMACF.CPKAEMIMMKK.Count; i++)
		{
			BAFGDOHJGHK bAFGDOHJGHK = NLNIODAMACF.CPKAEMIMMKK.get_Item(i);
			StringBuilder oFALMLOBDNJ = OFALMLOBDNJ;
			oFALMLOBDNJ.Clear();
			oFALMLOBDNJ.Append("    ").Append(bAFGDOHJGHK.CHBHOPHEGHL ? "<color=#66ff66>✓</color>" : "<color=#ffcc44>…</color>");
			oFALMLOBDNJ.Append(" 目标").Append(bAFGDOHJGHK.AEBGIGLHENM).Append(' ')
				.Append(bAFGDOHJGHK.MOLMKCBPIAH);
			oFALMLOBDNJ.Append("  ").Append(bAFGDOHJGHK.NAEJIDJEDKH.IGGCGCNCHBD).Append('/')
				.Append(bAFGDOHJGHK.NAEJIDJEDKH.HDHPJINHOMO);
			oFALMLOBDNJ.Append("(服务器进度=").Append(bAFGDOHJGHK.JNJADJHHPID).Append(')');
			if (bAFGDOHJGHK.BFCPKCNHCAK)
			{
				oFALMLOBDNJ.Append(" [可选]");
			}
			if (bAFGDOHJGHK.EBCOLLOBEGN)
			{
				oFALMLOBDNJ.Append(bAFGDOHJGHK.ECOLHPDDCMJ ? " <color=#ff5555>[限时:已超时]</color>" : $" [限时:剩{bAFGDOHJGHK.HAICJICEAGG()}s]");
				oFALMLOBDNJ.Append("(服务器计时进度:").Append(bAFGDOHJGHK.FPMMFNNBHCI - (uint)bAFGDOHJGHK.HAICJICEAGG()).Append('/')
					.Append(bAFGDOHJGHK.FPMMFNNBHCI)
					.Append(')');
			}
			GUILayout.Label(oFALMLOBDNJ.ToString(), COAMOAJPKBM);
		}
	}

	private void BICADGIACAE(GHCJGELIJML NLNIODAMACF)
	{
		if (NLNIODAMACF.KAEHEKEHHOM == 2)
		{
			NOIBENINIII nOIBENINIII = BDHGDJAMBFA(NLNIODAMACF.IAIBHKIGMGF);
			if (nOIBENINIII != null)
			{
				Gizmos.color = Color.cyan;
				Vector3 vector = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
				Gizmos.DrawWireSphere(vector, 1f);
				FMBGEHMHHAE(vector + Vector3.up * 2.5f, $"接取目标(id={NLNIODAMACF.IAIBHKIGMGF})《{NLNIODAMACF.MOLMKCBPIAH}》");
			}
		}
		if (NLNIODAMACF.FGDGPFKEDMD == 2)
		{
			NOIBENINIII nOIBENINIII2 = BDHGDJAMBFA(NLNIODAMACF.JGJAALBKNMA);
			if (nOIBENINIII2 != null)
			{
				Gizmos.color = Color.magenta;
				Vector3 vector2 = nOIBENINIII2.COAJIAIFHLN.NNIKPDKALCI;
				Gizmos.DrawWireSphere(vector2, 1.2f);
				FMBGEHMHHAE(vector2 + Vector3.up * 3f, $"提交目标(id={NLNIODAMACF.JGJAALBKNMA})《{NLNIODAMACF.MOLMKCBPIAH}》");
			}
		}
	}

	private void HGLMDPJKOPA()
	{
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		bool flag = lKPOBDHKNKA != null && selectedQuestId != 0 && lKPOBDHKNKA.HJPFFNLOEJO(selectedQuestId);
		actionFeedback = (flag ? $"已追踪 quest={selectedQuestId}" : "追踪失败(未进局/任务不可追踪)");
	}

	private NOIBENINIII BDHGDJAMBFA(uint MKCJOCBBDMM)
	{
		if (MKCJOCBBDMM == 0)
		{
			return null;
		}
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (gMHPHGGHCAL == null)
		{
			return null;
		}
		PBBACLMPBKK.Clear();
		gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.NpcEntity, ref PBBACLMPBKK);
		NOIBENINIII nOIBENINIII = NDDGJBKJCEF(MKCJOCBBDMM);
		if (nOIBENINIII != null)
		{
			return nOIBENINIII;
		}
		PBBACLMPBKK.Clear();
		gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.InterationEntity, ref PBBACLMPBKK);
		return NDDGJBKJCEF(MKCJOCBBDMM);
	}

	private GHCJGELIJML CANADCFJFGF()
	{
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (lKPOBDHKNKA?.CPFACOEBHLF == null || selectedQuestId == 0 || !lKPOBDHKNKA.CPFACOEBHLF.BDBFECLFMJG(selectedQuestId, out var NLNIODAMACF))
		{
			return null;
		}
		return NLNIODAMACF;
	}

	private ValueDropdownList<uint> MPGDIAMFDCK()
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		GHCJGELIJML gHCJGELIJML = DLCNIMCEOOJ();
		if (gHCJGELIJML == null)
		{
			return valueDropdownList;
		}
		for (int i = 0; i < gHCJGELIJML.CPKAEMIMMKK.Count; i++)
		{
			BAFGDOHJGHK bAFGDOHJGHK = gHCJGELIJML.CPKAEMIMMKK.get_Item(i);
			string text = ((bAFGDOHJGHK.AMAINBNGKAK != null) ? bAFGDOHJGHK.AMAINBNGKAK.NLCEOGLCJCH.ToString() : "NoCondition");
			string text2 = (bAFGDOHJGHK.BFCPKCNHCAK ? "可选" : "必做");
			valueDropdownList.Add($"{bAFGDOHJGHK.AEBGIGLHENM} {bAFGDOHJGHK.MOLMKCBPIAH} [{text2}/{text}] " + $"{bAFGDOHJGHK.NAEJIDJEDKH.IGGCGCNCHBD}/{bAFGDOHJGHK.NAEJIDJEDKH.HDHPJINHOMO}", bAFGDOHJGHK.AEBGIGLHENM);
		}
		return valueDropdownList;
	}

	private LKPOBDHKNKA BAGFKGFBJDO()
	{
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (lKPOBDHKNKA == null)
		{
			gmScenarioFeedback = "任务系统未初始化，请先进入暗区。";
		}
		return lKPOBDHKNKA;
	}

	private void OGLNKLCIIOF()
	{
		LKPOBDHKNKA lKPOBDHKNKA = GFEAKIHAMLK();
		if (lKPOBDHKNKA != null)
		{
			gmScenarioFeedback = (lKPOBDHKNKA.HMIAOCLHLEB(gmQuestId, NCGNIKLDPKJ: false, out var PGJKIKKCAPJ) ? $"已在本地接取任务 {gmQuestId}；AcceptType={DLCNIMCEOOJ()?.KAEHEKEHHOM ?? 0}。" : BHHBPDPHPME(PGJKIKKCAPJ));
		}
	}

	private ValueDropdownList<uint> EDHOBIFCPLJ()
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (lKPOBDHKNKA?.CPFACOEBHLF == null)
		{
			return valueDropdownList;
		}
		List<GHCJGELIJML> list = lKPOBDHKNKA.CPFACOEBHLF.CELHLAAMEDA();
		for (int i = 0; i < list.Count; i++)
		{
			GHCJGELIJML gHCJGELIJML = list.get_Item(i);
			valueDropdownList.Add($"{gHCJGELIJML.NIGNAOPNOIE} {gHCJGELIJML.MOLMKCBPIAH} [{NDKGGMLHMDI.ICBKIPKPJBP(gHCJGELIJML.BFNMHCFDELN)}]", gHCJGELIJML.NIGNAOPNOIE);
		}
		return valueDropdownList;
	}

	private void HFCBFMBEOFI(uint MDGKPNMCALN, uint ADJPNLHAAGF)
	{
		LKPOBDHKNKA lKPOBDHKNKA = DCAJGJDMIPN();
		if (lKPOBDHKNKA != null)
		{
			gmScenarioFeedback = (lKPOBDHKNKA.HPGAICJGEOH(gmQuestId, MDGKPNMCALN, ADJPNLHAAGF, out var EDLOJDGCNOB, out var PGJKIKKCAPJ) ? $"Target {MDGKPNMCALN} 已推进 {ADJPNLHAAGF}，当前本地进度={EDLOJDGCNOB}。" : BHHBPDPHPME(PGJKIKKCAPJ));
		}
	}

	private void BIAKICGPHCB(uint JIIPEPEMJPO)
	{
		GIJLFCHAFLE = NDKGGMLHMDI.JDIENICKLBN(MALFFDOEIJK, JIIPEPEMJPO);
		BKMDJICAOOE bKMDJICAOOE = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>();
		ENJMLHKNACE = bKMDJICAOOE?.ILBMFDOIADL ?? 0;
		EKFEDCPJAHH = bKMDJICAOOE?.BJHDNLKHMDJ ?? (-1);
		BIFHMHNKGIF = Vector2.zero;
		LANHJGGPHIK = -1;
		paramOnlyIssues = false;
		paramSearch = string.Empty;
	}

	private void OKJGBOMIDLB()
	{
		LKPOBDHKNKA lKPOBDHKNKA = DCAJGJDMIPN();
		if (lKPOBDHKNKA != null)
		{
			gmScenarioFeedback = (lKPOBDHKNKA.EIIGDJCMLPE(gmQuestId, gmTargetId, out var PGJKIKKCAPJ) ? $"任务 {gmQuestId} 已重置为本地进行中，并追踪 Target {gmTargetId}。" : BHHBPDPHPME(PGJKIKKCAPJ));
		}
	}

	private void IAMLBBGCKOD()
	{
		LKPOBDHKNKA lKPOBDHKNKA = GFEAKIHAMLK();
		if (lKPOBDHKNKA != null)
		{
			gmScenarioFeedback = (lKPOBDHKNKA.HMIAOCLHLEB(gmQuestId, NCGNIKLDPKJ: true, out var PGJKIKKCAPJ) ? $"已本地触发自动接取任务 {gmQuestId}，接取面板和 HUD 表现已入队。" : BHHBPDPHPME(PGJKIKKCAPJ));
		}
	}

	private void BBHPDIBLNIA()
	{
		NDKGGMLHMDI.NIJCKENBIHJ();
	}

	private void FNMJFHFJOOJ()
	{
		LKPOBDHKNKA lKPOBDHKNKA = BAGFKGFBJDO();
		if (lKPOBDHKNKA != null)
		{
			gmScenarioFeedback = (lKPOBDHKNKA.OEONFEBAOON(out var PGJKIKKCAPJ) ? "已保存原任务快照并清空本地任务数据；所有后续操作都不会发送任务协议。" : BHHBPDPHPME(PGJKIKKCAPJ));
		}
	}

	private ValueDropdownList<uint> OFBANKKDAPD()
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		List<GHCJGELIJML> list = JCFBEKBMEJI.DALEECININJ?.CPFACOEBHLF?.CELHLAAMEDA();
		if (list == null)
		{
			return valueDropdownList;
		}
		list.Sort(JLMMBKBOCMB.LHLHEADHNPO);
		for (int i = 0; i < list.Count; i++)
		{
			GHCJGELIJML gHCJGELIJML = list.get_Item(i);
			if (gHCJGELIJML != null && gHCJGELIJML.NLCEOGLCJCH == gmQuestType)
			{
				valueDropdownList.Add($"{gHCJGELIJML.NIGNAOPNOIE} {gHCJGELIJML.MOLMKCBPIAH} [{gHCJGELIJML.BFNMHCFDELN}] A={gHCJGELIJML.KAEHEKEHHOM} F={gHCJGELIJML.FGDGPFKEDMD}", gHCJGELIJML.NIGNAOPNOIE);
			}
		}
		return valueDropdownList;
	}

	private void HFKHPAOEBOA()
	{
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (lKPOBDHKNKA == null)
		{
			actionFeedback = "未进局";
			return;
		}
		lKPOBDHKNKA.CBCMDGMEMMK();
		actionFeedback = "已强刷一轮";
	}

	private void OEFPILOOGHO(PABGMDOBDPM HPFIIAAENEO, PABGMDOBDPM JOCLPKEJGPM)
	{
		Color dEMILDDLMBN = ((HPFIIAAENEO == JOCLPKEJGPM) ? IGDNCEDOALG(HPFIIAAENEO) : new Color(0.35f, 0.35f, 0.35f));
		KKEOPAOHGOE(NDKGGMLHMDI.ICBKIPKPJBP(HPFIIAAENEO), dEMILDDLMBN, 96f);
	}

	private ValueDropdownList<KLHLNPFLBCH> PKOIOKFJJPI()
	{
		return new ValueDropdownList<KLHLNPFLBCH>
		{
			{
				"主线",
				KLHLNPFLBCH.Main
			},
			{
				"支线",
				KLHLNPFLBCH.Side
			},
			{
				"名枪",
				KLHLNPFLBCH.FamousGun
			},
			{
				"周常",
				KLHLNPFLBCH.Weekly
			}
		};
	}

	private NOIBENINIII NDDGJBKJCEF(uint MKCJOCBBDMM)
	{
		for (int i = 0; i < PBBACLMPBKK.Count; i++)
		{
			NOIBENINIII nOIBENINIII = PBBACLMPBKK.get_Item(i);
			if (nOIBENINIII != null && nOIBENINIII.EJNJEKKMDMC == MKCJOCBBDMM)
			{
				return nOIBENINIII;
			}
		}
		return null;
	}

	public override string NFOHNMBCPAM()
	{
		return "任务GM";
	}

	private void JBCLLNPAGII()
	{
		GHCJGELIJML gHCJGELIJML = DLCNIMCEOOJ();
		if (gHCJGELIJML == null || gHCJGELIJML.CPKAEMIMMKK.Count == 0)
		{
			gmScenarioFeedback = "所选任务没有 Target。";
			return;
		}
		for (int i = 0; i < gHCJGELIJML.CPKAEMIMMKK.Count; i++)
		{
			BAFGDOHJGHK bAFGDOHJGHK = gHCJGELIJML.CPKAEMIMMKK.get_Item(i);
			if (!bAFGDOHJGHK.CHBHOPHEGHL)
			{
				gmTargetId = bAFGDOHJGHK.AEBGIGLHENM;
				HFCBFMBEOFI(gmTargetId, 1u);
				return;
			}
		}
		gmScenarioFeedback = "所选任务的 Target 均已完成。";
	}

	private void IEJPEBABEGN()
	{
		LKPOBDHKNKA lKPOBDHKNKA = DCAJGJDMIPN();
		if (lKPOBDHKNKA != null)
		{
			gmScenarioFeedback = (lKPOBDHKNKA.KDPBHFHNJEK(gmQuestId, gmTargetId, out var PGJKIKKCAPJ) ? $"当前 HUD 已切换追踪 Target {gmTargetId}。" : BHHBPDPHPME(PGJKIKKCAPJ));
		}
	}

	private void JPGAHCLMJAA()
	{
		if (selectedQuestId == 0)
		{
			actionFeedback = "请先选择诊断任务";
		}
		else
		{
			BIAKICGPHCB(selectedQuestId);
		}
	}

	private LKPOBDHKNKA DCAJGJDMIPN()
	{
		LKPOBDHKNKA lKPOBDHKNKA = GFEAKIHAMLK();
		if (lKPOBDHKNKA != null && gmTargetId == 0)
		{
			gmScenarioFeedback = "请先选择 Target。";
			return null;
		}
		return lKPOBDHKNKA;
	}

	private void CODNHHNFBNL()
	{
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (lKPOBDHKNKA == null)
		{
			actionFeedback = "未进局";
		}
		else
		{
			actionFeedback = $"已清空在途集({lKPOBDHKNKA.OAGJJMECOOH()}条),下一轮自动接取将重试";
		}
	}

	private void HDLEJDGEEGH(bool IFNKOGPEFBM, string FGEANDDHBBM, string GLGNFCLLIKL)
	{
		string text = (IFNKOGPEFBM ? "<color=#66ff66>✓</color>" : "<color=#ff5555>✗</color>");
		GUILayout.Label(text + " <b>" + FGEANDDHBBM + "</b>  " + GLGNFCLLIKL, COAMOAJPKBM);
	}

	private void OnDrawGizmos()
	{
		if (!drawGizmos || !Application.isPlaying)
		{
			return;
		}
		GHCJGELIJML gHCJGELIJML = CANADCFJFGF();
		if (gHCJGELIJML != null)
		{
			if (drawConditionAreas)
			{
				LACDGFCMAKB(gHCJGELIJML);
			}
			if (drawTargetAreas)
			{
				BEKMMJDLBBI(gHCJGELIJML);
			}
			if (drawInteractTargets)
			{
				BICADGIACAE(gHCJGELIJML);
			}
		}
	}

	private void BEKMMJDLBBI(GHCJGELIJML NLNIODAMACF)
	{
		for (int i = 0; i < NLNIODAMACF.CPKAEMIMMKK.Count; i++)
		{
			BAFGDOHJGHK bAFGDOHJGHK = NLNIODAMACF.CPKAEMIMMKK.get_Item(i);
			if (!(bAFGDOHJGHK.CHNEFAODPAD == Vector3.zero))
			{
				Gizmos.color = (bAFGDOHJGHK.CHBHOPHEGHL ? Color.green : Color.yellow);
				if (bAFGDOHJGHK.EHCHHOIGONO == 2 && bAFGDOHJGHK.FONDHDHFNKD != Vector2.zero)
				{
					Gizmos.DrawWireCube(bAFGDOHJGHK.CHNEFAODPAD, new Vector3(bAFGDOHJGHK.FONDHDHFNKD.x, 2f, bAFGDOHJGHK.FONDHDHFNKD.y));
				}
				else
				{
					float radius = ((bAFGDOHJGHK.FONDHDHFNKD.x > 0f) ? bAFGDOHJGHK.FONDHDHFNKD.x : 1f);
					Gizmos.DrawWireSphere(bAFGDOHJGHK.CHNEFAODPAD, radius);
				}
				FMBGEHMHHAE(bAFGDOHJGHK.CHNEFAODPAD + Vector3.up * 2.5f, $"目标{bAFGDOHJGHK.AEBGIGLHENM}《{bAFGDOHJGHK.MOLMKCBPIAH}》{bAFGDOHJGHK.NAEJIDJEDKH.IGGCGCNCHBD}/{bAFGDOHJGHK.NAEJIDJEDKH.HDHPJINHOMO}");
			}
		}
	}

	private void GGAEFGELLPK()
	{
		CCFEKANEKLO CS_0024_003C_003E8__locals5 = new CCFEKANEKLO();
		if (selectedQuestId == 0)
		{
			actionFeedback = "未选择任务";
			return;
		}
		CS_0024_003C_003E8__locals5.questId = selectedQuestId;
		KBLIJBKPLNC kBLIJBKPLNC = IFDFPIGHBAG.LBNEBCGOFEG<KBLIJBKPLNC>();
		if (kBLIJBKPLNC == null)
		{
			actionFeedback = "局外:同步系统未创建,无法发送";
			return;
		}
		kBLIJBKPLNC.FEFCMDCNIAL(CS_0024_003C_003E8__locals5.questId, (int code) =>
		{
			NDKGGMLHMDI.ECBBCPNGCMB(CS_0024_003C_003E8__locals5.questId, code);
		}).KACFPBGMEPG();
		NDKGGMLHMDI.NAJHJNGGHKF(CS_0024_003C_003E8__locals5.questId, "手动发送接取");
		actionFeedback = $"已发送接取 quest={CS_0024_003C_003E8__locals5.questId},回执看时间轴";
	}

	private void IAPHBDMMBKC()
	{
		LKPOBDHKNKA lKPOBDHKNKA = BAGFKGFBJDO();
		if (lKPOBDHKNKA != null)
		{
			lKPOBDHKNKA.FLJHNGLPBOG();
			gmScenarioFeedback = "已恢复进入沙盒前的任务快照，并退出本地任务沙盒。";
		}
	}

	private static void CCEMNHDKILF(APLPBDBPMJG MBBHKLONBBA, GHCJGELIJML NLNIODAMACF, List<string> PIDKCNDGKEF)
	{
		for (int i = 0; i < NLNIODAMACF.LNJFCHCCFOF.Count; i++)
		{
			if (!MBBHKLONBBA.BDBFECLFMJG(NLNIODAMACF.LNJFCHCCFOF.get_Item(i), out var _))
			{
				PIDKCNDGKEF.Add($"前置任务 {NLNIODAMACF.LNJFCHCCFOF.get_Item(i)} 在 es_quest_main 不存在");
			}
		}
		IReadOnlyList<OILMGFLEBNC> readOnlyList = NLNIODAMACF.OHEPBOGNHNE;
		for (int j = 0; j < readOnlyList.Count; j++)
		{
			OILMGFLEBNC oILMGFLEBNC = readOnlyList.get_Item(j);
			string PGJKIKKCAPJ;
			if (oILMGFLEBNC.NLCEOGLCJCH == KNILGICBDAN.None)
			{
				PIDKCNDGKEF.Add($"激活条件 {oILMGFLEBNC.BJHIGAPDGBP} 在 es_quest_condition 不存在(建组时已占位)");
			}
			else if (!PNIPONLFCAK.ODNGJMNICPA(oILMGFLEBNC.NLCEOGLCJCH, oILMGFLEBNC.EIJHCFIFEOE, oILMGFLEBNC.MOMDNMIEKKE, out PGJKIKKCAPJ))
			{
				PIDKCNDGKEF.Add($"激活条件 {oILMGFLEBNC.BJHIGAPDGBP}:{PGJKIKKCAPJ}");
			}
		}
		for (int k = 0; k < NLNIODAMACF.CPKAEMIMMKK.Count; k++)
		{
			BAFGDOHJGHK bAFGDOHJGHK = NLNIODAMACF.CPKAEMIMMKK.get_Item(k);
			if (bAFGDOHJGHK.AMAINBNGKAK == null || bAFGDOHJGHK.AMAINBNGKAK.NLCEOGLCJCH == MKHGICGKFKH.None)
			{
				PIDKCNDGKEF.Add($"目标 {bAFGDOHJGHK.AEBGIGLHENM} 的条件 {bAFGDOHJGHK.AMAINBNGKAK?.BJHIGAPDGBP ?? 0} 在 es_target_condition 不存在或类型为空");
			}
			else if (bAFGDOHJGHK.AMAINBNGKAK.NLCEOGLCJCH == MKHGICGKFKH.EsTargetItemSubmit)
			{
				if (bAFGDOHJGHK.AMAINBNGKAK.EIJHCFIFEOE == null || bAFGDOHJGHK.AMAINBNGKAK.EIJHCFIFEOE.Count != 1)
				{
					PIDKCNDGKEF.Add($"目标 {bAFGDOHJGHK.AEBGIGLHENM} 提交道具类 param1 须恰好1个道具id,当前{bAFGDOHJGHK.AMAINBNGKAK.EIJHCFIFEOE?.Count ?? 0}个(CanSubmitQuest 恒 false)");
				}
				if (bAFGDOHJGHK.AMAINBNGKAK.MNNAJCJBGPO == 0)
				{
					PIDKCNDGKEF.Add($"目标 {bAFGDOHJGHK.AEBGIGLHENM} 提交道具类 param2 缺数量(提交界面道具项不显示)");
				}
			}
		}
	}

	private static string CNPEFPMGDEJ(uint CKGFDDHHOGO)
	{
		return CKGFDDHHOGO switch
		{
			2u => "2(NPC交互)", 
			3u => "3(自动接取)", 
			_ => $"{CKGFDDHHOGO}(手动)", 
		};
	}

	private void NIDIJDLKHLN()
	{
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (lKPOBDHKNKA?.CPFACOEBHLF == null)
		{
			GUILayout.Label("任务系统未初始化(未进局)。");
			return;
		}
		if (selectedQuestId == 0 || !lKPOBDHKNKA.CPFACOEBHLF.BDBFECLFMJG(selectedQuestId, out var NLNIODAMACF))
		{
			GUILayout.Label("未选择任务(总览行点「诊断」或上方下拉选择)。");
			return;
		}
		OEMCCMOIHEK();
		GUILayout.Label($"《{NLNIODAMACF.MOLMKCBPIAH}》({NLNIODAMACF.NIGNAOPNOIE})  {HCGGNHLBJAE(NLNIODAMACF.NLCEOGLCJCH)}  " + $"接取方式={CNPEFPMGDEJ(NLNIODAMACF.KAEHEKEHHOM)}  提交方式={NLNIODAMACF.FGDGPFKEDMD}(目标{NLNIODAMACF.JGJAALBKNMA})", COAMOAJPKBM);
		GNDACLHHFBH(NLNIODAMACF.BFNMHCFDELN);
		GUILayout.Space(4f);
		EPGIILLPDHG.Clear();
		CCEMNHDKILF(lKPOBDHKNKA.CPFACOEBHLF, NLNIODAMACF, EPGIILLPDHG);
		if (EPGIILLPDHG.Count > 0)
		{
			HDLEJDGEEGH(IFNKOGPEFBM: false, "第0站 配置体检", $"发现 {EPGIILLPDHG.Count} 处配置异常:");
			for (int i = 0; i < EPGIILLPDHG.Count; i++)
			{
				GUILayout.Label("<color=#ff66ff>    ✗ " + EPGIILLPDHG.get_Item(i) + "</color>", COAMOAJPKBM);
			}
		}
		else
		{
			HDLEJDGEEGH(IFNKOGPEFBM: true, "第0站 配置体检", "引用ID与参数格式检查通过");
		}
		bool flag = lKPOBDHKNKA.CPFACOEBHLF.CHBHOPHEGHL(NLNIODAMACF.NIGNAOPNOIE);
		HDLEJDGEEGH(!flag, "第1站 已完成集", flag ? "在已完成集中 → 判定[已完成],流程终点" : "不在已完成集,继续");
		bool flag2 = true;
		for (int j = 0; j < NLNIODAMACF.LNJFCHCCFOF.Count; j++)
		{
			if (!lKPOBDHKNKA.CPFACOEBHLF.CHBHOPHEGHL(NLNIODAMACF.LNJFCHCCFOF.get_Item(j)))
			{
				flag2 = false;
				break;
			}
		}
		bool iFNKOGPEFBM = flag2;
		string gLGNFCLLIKL;
		if (NLNIODAMACF.LNJFCHCCFOF.Count != 0)
		{
			gLGNFCLLIKL = (flag2 ? $"{NLNIODAMACF.LNJFCHCCFOF.Count} 个前置全部完成" : "存在未完成前置 → 判定[锁定],卡点在下方红叉处:");
		}
		else
		{
			gLGNFCLLIKL = "无前置,直接通过";
		}
		HDLEJDGEEGH(iFNKOGPEFBM, "第2站 前置任务链", gLGNFCLLIKL);
		AFDILBLGFHG(lKPOBDHKNKA.CPFACOEBHLF, NLNIODAMACF, 1, BMLBAGNALCD);
		BMLBAGNALCD.Clear();
		if (!flag & flag2)
		{
			bool flag3 = lKPOBDHKNKA.CPFACOEBHLF.IJLGCHCEAHK(NLNIODAMACF.NIGNAOPNOIE);
			HDLEJDGEEGH(flag3, "第3站 服务器数据", flag3 ? "服务器有进行中数据 → 已接取" : "服务器无进行中数据 → 判定[可接取](尚未接取)");
			if (!flag3)
			{
				DEOOBKJJBAI(lKPOBDHKNKA, NLNIODAMACF);
			}
			else
			{
				bool flag4 = NLNIODAMACF.ILAHBGFJOHN();
				HDLEJDGEEGH(flag4, "第4站 目标进度", flag4 ? "目标全部完成 → 判定[可提交]" : "存在未完成目标 → 判定[进行中]");
				KAHMPLPJLNJ(NLNIODAMACF);
			}
		}
		PABGMDOBDPM pABGMDOBDPM = (flag ? PABGMDOBDPM.Finished : ((!flag2) ? PABGMDOBDPM.Locked : ((!lKPOBDHKNKA.CPFACOEBHLF.IJLGCHCEAHK(NLNIODAMACF.NIGNAOPNOIE)) ? PABGMDOBDPM.CanAccept : (NLNIODAMACF.ILAHBGFJOHN() ? PABGMDOBDPM.CanFinish : PABGMDOBDPM.Doing))));
		if (pABGMDOBDPM != NLNIODAMACF.BFNMHCFDELN)
		{
			GUILayout.Label("<color=#ff5555>⚠ 面板推导(" + NDKGGMLHMDI.ICBKIPKPJBP(pABGMDOBDPM) + ") 与实际状态(" + NDKGGMLHMDI.ICBKIPKPJBP(NLNIODAMACF.BFNMHCFDELN) + ") 不一致:刷新滞后或排查面板有bug,请截图反馈</color>", COAMOAJPKBM);
		}
	}

	private static string JBDMPFIDBDC(APLPBDBPMJG MBBHKLONBBA, GHCJGELIJML NLNIODAMACF)
	{
		for (int i = 0; i < NLNIODAMACF.LNJFCHCCFOF.Count; i++)
		{
			uint num = NLNIODAMACF.LNJFCHCCFOF.get_Item(i);
			if (!MBBHKLONBBA.CHBHOPHEGHL(num))
			{
				if (!MBBHKLONBBA.BDBFECLFMJG(num, out var NLNIODAMACF2))
				{
					return $"卡:前置{num}配置不存在";
				}
				return $"卡:前置《{NLNIODAMACF2.MOLMKCBPIAH}》({num})未完成";
			}
		}
		return "锁定(前置已全完成?点[诊断]核对)";
	}

	private void MEIGBDGPAGM()
	{
		StringBuilder stringBuilder = new StringBuilder(GIJLFCHAFLE);
		stringBuilder.AppendLine("\nQuest\tTarget\ttarget_condition\tStage\tParam\tValue\tKind\t本关配置\t当前难度导出表\tRuntime");
		foreach (NDKGGMLHMDI.HOADEOKMLCB item in MALFFDOEIJK)
		{
			stringBuilder.AppendLine($"{item.ACKBJCHJADL}\t{item.AEBGIGLHENM}\t{item.ODFNNDKHJOC}\t{item.MKFKIGOPDGB}\t{item.OKGDADKEBFL}\t{item.DNKINNAGKKE}\t{item.HPJHGCMDJAB}\t" + item.KNIKBGOADJF + "\t" + item.OMODCHEEAND + "\t" + item.DGLIFMBFFAK);
			stringBuilder.AppendLine(item.BJLHMOBMAMJ);
		}
		GUIUtility.systemCopyBuffer = stringBuilder.ToString();
		actionFeedback = $"已复制 {MALFFDOEIJK.Count} 条 param 对照明细";
	}

	private void MOFANMOGLBK(string JBMFNALODFH, string OHONBAIHFMB, string KAAFGNGLFGL, string JJDBINEHHEK, string KCFPHCCKLHD, string EEPGILDJNCD)
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label(JBMFNALODFH, COAMOAJPKBM, GUILayout.Width(235f));
		GUILayout.Label(OHONBAIHFMB, COAMOAJPKBM, GUILayout.Width(175f));
		GUILayout.Label(KAAFGNGLFGL, COAMOAJPKBM, GUILayout.Width(135f));
		GUILayout.Label(JJDBINEHHEK, COAMOAJPKBM, GUILayout.Width(210f));
		GUILayout.Label(KCFPHCCKLHD, COAMOAJPKBM, GUILayout.Width(175f));
		GUILayout.Label(EEPGILDJNCD, COAMOAJPKBM, GUILayout.Width(150f));
		GUILayout.EndHorizontal();
	}

	private void GLELLPEKAGG()
	{
		LKPOBDHKNKA lKPOBDHKNKA = GFEAKIHAMLK();
		if (lKPOBDHKNKA != null)
		{
			gmScenarioFeedback = (lKPOBDHKNKA.AHJLEPKEKLP(gmQuestId, out var PGJKIKKCAPJ) ? $"任务 {gmQuestId} 的全部必做 Target 已本地完成，应进入 CanFinish 并播放完成表现。" : BHHBPDPHPME(PGJKIKKCAPJ));
		}
	}

	private void LLCIKCPCNJK()
	{
		LKPOBDHKNKA lKPOBDHKNKA = GFEAKIHAMLK();
		if (lKPOBDHKNKA != null)
		{
			gmScenarioFeedback = (lKPOBDHKNKA.NEBGBLIGIMB(gmQuestId, out var PGJKIKKCAPJ) ? $"已在本地完成任务 {gmQuestId}；未发奖励、未切换下一追踪。" : BHHBPDPHPME(PGJKIKKCAPJ));
		}
	}

	private void NAEEBGGOCBD()
	{
		LKPOBDHKNKA lKPOBDHKNKA = GFEAKIHAMLK();
		if (lKPOBDHKNKA != null)
		{
			gmScenarioFeedback = (lKPOBDHKNKA.JKNKLJELDKI(gmQuestId, out var PGJKIKKCAPJ) ? $"已本地模拟 NPC 交付任务 {gmQuestId}，并按列表规则追踪下一任务。" : BHHBPDPHPME(PGJKIKKCAPJ));
		}
	}

	private void NBIDCANEDFO()
	{
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (lKPOBDHKNKA != null && lKPOBDHKNKA.MFFODKEPICM)
		{
			OEMCCMOIHEK();
			GUILayout.Label("<color=#ffcc44>⚠ 任务沙盒激活中:此处按钮发的是真实op,回包会被暂存到退出沙盒才生效;沙盒内请用「任务GM(纯客户端沙盒)」组</color>", COAMOAJPKBM);
		}
	}

	private void FLINNCMGPFA(LKPOBDHKNKA GPCMDMHHFIH, GHCJGELIJML NLNIODAMACF, int EEKIFFNPLPJ, out string EFAOABPGIJN, out bool MPJHDFEHPPA)
	{
		MPJHDFEHPPA = false;
		if (EEKIFFNPLPJ > 0)
		{
			EFAOABPGIJN = $"配置异常×{EEKIFFNPLPJ},点[诊断]看明细";
			MPJHDFEHPPA = true;
			return;
		}
		switch (NLNIODAMACF.BFNMHCFDELN)
		{
		case PABGMDOBDPM.Finished:
			EFAOABPGIJN = "—";
			break;
		case PABGMDOBDPM.Locked:
			EFAOABPGIJN = JBDMPFIDBDC(GPCMDMHHFIH.CPFACOEBHLF, NLNIODAMACF);
			break;
		case PABGMDOBDPM.CanAccept:
			GFPOHJDKABJ(GPCMDMHHFIH, NLNIODAMACF, out EFAOABPGIJN, out MPJHDFEHPPA);
			break;
		case PABGMDOBDPM.Doing:
		{
			BAFGDOHJGHK bAFGDOHJGHK = NLNIODAMACF.OBOPPMCEKLH();
			if (bAFGDOHJGHK != null && bAFGDOHJGHK.ECOLHPDDCMJ)
			{
				EFAOABPGIJN = $"目标{bAFGDOHJGHK.AEBGIGLHENM}《{bAFGDOHJGHK.MOLMKCBPIAH}》已超时";
				MPJHDFEHPPA = true;
			}
			else
			{
				EFAOABPGIJN = ((bAFGDOHJGHK != null) ? $"进行中:{bAFGDOHJGHK.MOLMKCBPIAH} {bAFGDOHJGHK.NAEJIDJEDKH.IGGCGCNCHBD}/{bAFGDOHJGHK.NAEJIDJEDKH.HDHPJINHOMO}" : "进行中(无当前目标)");
			}
			break;
		}
		case PABGMDOBDPM.CanFinish:
			EFAOABPGIJN = $"可提交(方式{NLNIODAMACF.FGDGPFKEDMD},目标{NLNIODAMACF.JGJAALBKNMA})";
			break;
		default:
			EFAOABPGIJN = "无状态(未推导?)";
			MPJHDFEHPPA = true;
			break;
		}
	}

	private LKPOBDHKNKA GFEAKIHAMLK()
	{
		LKPOBDHKNKA lKPOBDHKNKA = BAGFKGFBJDO();
		if (lKPOBDHKNKA != null && gmQuestId == 0)
		{
			gmScenarioFeedback = "请先选择任务。";
			return null;
		}
		return lKPOBDHKNKA;
	}

	private static void FMBGEHMHHAE(Vector3 OPADFCOKLIM, string EFAOABPGIJN)
	{
	}

	private void ODBIKJIAEJF()
	{
		GHCJGELIJML gHCJGELIJML = CANADCFJFGF();
		if (gHCJGELIJML != null)
		{
			NOIBENINIII nOIBENINIII = BDHGDJAMBFA(gHCJGELIJML.IAIBHKIGMGF);
			if (nOIBENINIII == null)
			{
				actionFeedback = $"场景中未找到接取交互目标(id={gHCJGELIJML.IAIBHKIGMGF})";
			}
			else
			{
				EECPEAAMEIC(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI);
			}
		}
	}

	private void EECPEAAMEIC(Vector3 OPADFCOKLIM)
	{
		actionFeedback = "仅编辑器支持聚焦";
	}

	private void KBODMAHGECL()
	{
		OEMCCMOIHEK();
		GUILayout.Label(GIJLFCHAFLE, COAMOAJPKBM);
		GUILayout.Label("只展示 es_quest_target.icon_show=true：沿 target_condition 读取 es_target_condition 的 param1/2/3/4 原值。默认取全部 Doing 任务，逐项对照当前关卡；target_stage 不一致仍展示。param 下标从 0 开始。", COAMOAJPKBM);
		GUILayout.Label("重点看“本关配置”列：表中存在 ≠ 本关配置；本关有配置 + Runtime 未创建 ≠ ID 缺失。本关 SO 包含非常态刷新对象；没有 SO 时不把怪物全局表记录当成本关配置。", COAMOAJPKBM);
		BKMDJICAOOE bKMDJICAOOE = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>();
		if (MALFFDOEIJK.Count > 0 && (bKMDJICAOOE?.ILBMFDOIADL != ENJMLHKNACE || bKMDJICAOOE?.BJHDNLKHMDJ != EKFEDCPJAHH))
		{
			GUILayout.Label("关卡/难度已变化，请重新核对。", COAMOAJPKBM);
		}
		BIFHMHNKGIF = GUILayout.BeginScrollView(BIFHMHNKGIF, GUILayout.MaxHeight(550f));
		GUILayout.BeginVertical(GUILayout.MinWidth(1130f));
		MOFANMOGLBK("任务 / Target", "param = 值", "引用类型", "本关配置", "当前难度导出表", "Runtime");
		int num = 0;
		for (int i = 0; i < MALFFDOEIJK.Count; i++)
		{
			NDKGGMLHMDI.HOADEOKMLCB hOADEOKMLCB = MALFFDOEIJK.get_Item(i);
			if (paramOnlyIssues && !hOADEOKMLCB.AHGDAKGEIAK)
			{
				continue;
			}
			string text = hOADEOKMLCB.ACKBJCHJADL + " " + hOADEOKMLCB.AEBGIGLHENM + " " + hOADEOKMLCB.ODFNNDKHJOC + " " + hOADEOKMLCB.OKGDADKEBFL + " " + hOADEOKMLCB.DNKINNAGKKE + " " + hOADEOKMLCB.BJLHMOBMAMJ;
			if (string.IsNullOrEmpty(paramSearch) || text.IndexOf(paramSearch, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				num++;
				GUILayout.BeginVertical("box");
				string text2 = (hOADEOKMLCB.AHGDAKGEIAK ? "#ffcc44" : "#66dd88");
				MOFANMOGLBK($"{hOADEOKMLCB.ACKBJCHJADL}\nTarget={hOADEOKMLCB.AEBGIGLHENM} → Condition={hOADEOKMLCB.ODFNNDKHJOC}\n{hOADEOKMLCB.MKFKIGOPDGB}", hOADEOKMLCB.OKGDADKEBFL + " = " + hOADEOKMLCB.DNKINNAGKKE, hOADEOKMLCB.HPJHGCMDJAB, "<color=" + text2 + ">" + hOADEOKMLCB.KNIKBGOADJF + "</color>", hOADEOKMLCB.OMODCHEEAND, hOADEOKMLCB.DGLIFMBFFAK);
				GUILayout.BeginHorizontal();
				if (GUILayout.Button((LANHJGGPHIK == i) ? "收起来源" : "查看配置来源 / param 说明", GUILayout.Width(210f)))
				{
					LANHJGGPHIK = ((LANHJGGPHIK == i) ? (-1) : i);
				}
				if (GUILayout.Button("诊断任务", GUILayout.Width(90f)))
				{
					selectedQuestId = hOADEOKMLCB.BJJDGJBHGNC;
				}
				if (hOADEOKMLCB.IGPHADGBGBG && GUILayout.Button("Scene 定位", GUILayout.Width(90f)))
				{
					EECPEAAMEIC(hOADEOKMLCB.BMPKMJAHGJB);
				}
				GUILayout.EndHorizontal();
				if (LANHJGGPHIK == i)
				{
					GUILayout.Label(hOADEOKMLCB.BJLHMOBMAMJ, COAMOAJPKBM);
				}
				GUILayout.EndVertical();
			}
		}
		if (num == 0)
		{
			GUILayout.Label("当前筛选下无明细，可关闭筛选或选择一个任务后单独核对。");
		}
		GUILayout.EndVertical();
		GUILayout.EndScrollView();
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	private void GNDACLHHFBH(PABGMDOBDPM JOCLPKEJGPM)
	{
		GUILayout.BeginHorizontal();
		OEFPILOOGHO(PABGMDOBDPM.Locked, JOCLPKEJGPM);
		OEFPILOOGHO(PABGMDOBDPM.CanAccept, JOCLPKEJGPM);
		OEFPILOOGHO(PABGMDOBDPM.Doing, JOCLPKEJGPM);
		OEFPILOOGHO(PABGMDOBDPM.CanFinish, JOCLPKEJGPM);
		OEFPILOOGHO(PABGMDOBDPM.Finished, JOCLPKEJGPM);
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
	}

	private void FCMKMDLLJCJ()
	{
		OEMCCMOIHEK();
		NDKGGMLHMDI.AOKHNOKFMIC(IKAGIGDPMMH);
		int num = 0;
		int num2 = IKAGIGDPMMH.Count - 1;
		while (num2 >= 0 && num < 120)
		{
			NDKGGMLHMDI.CKLPCJJIAEH cKLPCJJIAEH = IKAGIGDPMMH.get_Item(num2);
			if ((!timelineOnlyError || cKLPCJJIAEH.BEHJPHMPDJJ) && (!timelineOnlySelected || selectedQuestId == 0 || cKLPCJJIAEH.BJJDGJBHGNC == selectedQuestId))
			{
				num++;
				string arg = (cKLPCJJIAEH.BEHJPHMPDJJ ? "#ff5555" : "#bbbbbb");
				GUILayout.Label($"<color={arg}>[{cKLPCJJIAEH.FJGEBJEBPJG:F1}s] {cKLPCJJIAEH.ODABMLGKIBL}</color>", COAMOAJPKBM);
			}
			num2--;
		}
		if (num == 0)
		{
			GUILayout.Label($"(无记录,累计{IKAGIGDPMMH.Count}条被筛掉或为空)");
		}
	}

	private bool MFOOLICKPJK(FALLNCGOLOP MBGNAOPMGKG)
	{
		if (!string.IsNullOrEmpty(searchText) && !MBGNAOPMGKG.BJHIGAPDGBP.ToString().Contains(searchText) && (MBGNAOPMGKG.MOLMKCBPIAH == null || !MBGNAOPMGKG.MOLMKCBPIAH.Contains(searchText)))
		{
			return false;
		}
		switch (ECHFDOODHNN)
		{
		case KELGPENDAEE.疑似卡住:
			if (!MBGNAOPMGKG.JCAOALFMKNA)
			{
				return MBGNAOPMGKG.BIGACLLMJJG;
			}
			return true;
		case KELGPENDAEE.锁定:
			return MBGNAOPMGKG.BFNMHCFDELN == PABGMDOBDPM.Locked;
		case KELGPENDAEE.可接取:
			return MBGNAOPMGKG.BFNMHCFDELN == PABGMDOBDPM.CanAccept;
		case KELGPENDAEE.进行中:
			return MBGNAOPMGKG.BFNMHCFDELN == PABGMDOBDPM.Doing;
		case KELGPENDAEE.可提交:
			return MBGNAOPMGKG.BFNMHCFDELN == PABGMDOBDPM.CanFinish;
		case KELGPENDAEE.已完成:
			return MBGNAOPMGKG.BFNMHCFDELN == PABGMDOBDPM.Finished;
		default:
			return true;
		}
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

	private GHCJGELIJML DLCNIMCEOOJ()
	{
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (lKPOBDHKNKA == null || !lKPOBDHKNKA.KMPCABJPFMF(gmQuestId, out var NLNIODAMACF))
		{
			return null;
		}
		return NLNIODAMACF;
	}
}
