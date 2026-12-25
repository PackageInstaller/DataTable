using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SystemClipboard;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.TeamCamp;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using FixMath.NET;
using IngameDebugConsole;
using Spine.Unity;
using UnityEngine;

namespace BlackJack.ProjectU.Other;

public class DebugGUI : MonoBehaviour
{
	private int FormulaReportW = 1024;

	private int FormulaReportH = 800;

	private AsyncOperation m_asyncOperation;

	private int m_LogRunningProcessClickIndex;

	private string m_testCampStr;

	private string m_enterSceneInputStr;

	private string m_enterSceneInputPrefKey = "DebugSceneInputStr";

	private string m_rootSwitchPrefKey = "DebugRootSwitch";

	private float m_timeScale = 1f;

	private static readonly float[] m_timeScales = new float[6] { 0.1f, 0.5f, 1f, 2f, 5f, 10f };

	private static readonly string[] m_timeScaleStrs = new string[6] { "0.2x", "0.5x", "1x", "2x", "5x", "10x" };

	private bool m_isShowFPS = true;

	private bool m_isShowTime;

	private static List<Rect> m_touchRectList = new List<Rect>();

	private static bool m_isRootOn;

	protected int m_unit;

	private bool m_showCombatReport;

	private bool m_showPropertyDetail;

	private bool m_showBattleInfoDetail;

	private bool m_showSkillProcess;

	private bool m_skipPerform;

	private PropertiesId m_showProperty;

	private PropertieDependency m_showPropNode;

	private int m_showformulaIdx;

	private int m_showskilltraceIdx;

	private BattleActorChar m_showActor;

	private Vector2 m_scrollpos;

	private bool m_bShowBuff;

	private bool m_bShowSoulStone;

	private bool m_bShowAccessory;

	private GUIStyle m_buttonStyle;

	private GUIStyle m_textFieldStyle;

	private GUIStyle m_textStyle;

	private GUIStyle m_textStyleGray;

	private GUIStyle m_textStyleSmall;

	private GUIStyle m_textStyleSmallGray;

	private GUIStyle m_textStyleSmallCenter;

	private GUIStyle m_textStyleSmall2;

	private int m_fabaoSlot;

	public static bool isRootOn
	{
		get
		{
			return m_isRootOn;
		}
		set
		{
			m_isRootOn = value;
		}
	}

	public static List<Rect> touchRectList => m_touchRectList;

	private void Awake()
	{
		m_enterSceneInputStr = PlayerPrefs.GetString(m_enterSceneInputPrefKey, "输入场景名或id");
		m_isRootOn = PlayerPrefs.GetInt(m_rootSwitchPrefKey, 0) == 1;
	}

	private void OnDisable()
	{
		m_touchRectList.Clear();
	}

	private void OnGUI()
	{
		int num = Screen.width / 50;
		int p = 0;
		int p2 = Screen.height - m_unit * 2;
		m_touchRectList.Clear();
		if (num != m_unit)
		{
			InitStyle(num);
		}
		bool flag = ToolToggle(ref p, p2, 2f, m_isRootOn ? ">" : "v", m_isRootOn);
		if (flag != m_isRootOn)
		{
			m_isRootOn = flag;
			PlayerPrefs.SetInt(m_rootSwitchPrefKey, m_isRootOn ? 1 : 0);
		}
		if (m_isRootOn)
		{
			p += m_unit / 2;
			ToolCommon(ref p, p2);
			if (CheckShowLobby())
			{
				ToolLobby(ref p, p2);
			}
			if (CheckShowBattle())
			{
				ToolBattle(ref p, p2);
			}
		}
	}

	private bool CheckShowLobby()
	{
		return !Singleton<BattleManager>.HasInstance;
	}

	private bool CheckShowBattle()
	{
		return Singleton<BattleManager>.HasInstance;
	}

	private void ToolLobby(ref int p1, int p2)
	{
		m_enterSceneInputStr = ToolTextField(ref p1, p2, 6f, m_enterSceneInputStr);
		if (ToolButton(ref p1, p2, 1f, "x"))
		{
			m_enterSceneInputStr = string.Empty;
			PlayerPrefs.SetString(m_enterSceneInputPrefKey, m_enterSceneInputStr);
		}
		m_skipPerform = ToolToggle(ref p1, p2, 1f, "s", m_skipPerform);
		if (ToolButton(ref p1, p2, 3f, "开始战斗"))
		{
			if (m_enterSceneInputStr.Contains(".bin") || m_enterSceneInputStr.Contains(".json"))
			{
				new AutoPlayRecordSequenceTask(m_enterSceneInputStr, m_skipPerform).Start();
			}
			else if (IsBattleScene(m_enterSceneInputStr))
			{
				StartBattle(m_enterSceneInputStr);
			}
			else if (CheckActivityIdStr(m_enterSceneInputStr))
			{
				OpenActivity(m_enterSceneInputStr);
			}
			else
			{
				PlayRemoteRecordTask(m_enterSceneInputStr);
			}
			PlayerPrefs.SetString(m_enterSceneInputPrefKey, m_enterSceneInputStr);
		}
		if (ToolButton(ref p1, p2, 2f, "GM"))
		{
			GmUITask.StartTask();
			PlayerPrefs.SetString(m_enterSceneInputPrefKey, m_enterSceneInputStr);
		}
		if (ToolButton(ref p1, p2, 1.5f, "ID"))
		{
			if (GameStaticVar.gamePlayer == null)
			{
				TipWindowUITask.ShowTipWindow("Can not get user ID now!");
			}
			else
			{
				string text = (Clipboard.Text = (GUIUtility.systemCopyBuffer = $"ID：{GameStaticVar.gamePlayer._0024qkD()}\nName：{GameStaticVar.gamePlayer._0024vjD()}"));
				Debug.Log($"<color=#009900>{text}</color>");
				TipWindowUITask.ShowTipWindow("已复制\n" + text);
			}
		}
		if (ToolButton(ref p1, p2, 3f, "Relogin"))
		{
			Relogin();
			PlayerPrefs.SetString(m_enterSceneInputPrefKey, m_enterSceneInputStr);
		}
		if (ToolButton(ref p1, p2, 2f, "PVP"))
		{
			TestUITask.StartUITask();
		}
		if (ToolButton(ref p1, p2, 5f, "配置表"))
		{
			GmConfigDataUITask.StartTask();
		}
		p1 = 0;
		p2 -= m_unit * 4;
		bool flag = PlayerPrefs.HasKey("SkipBagFullTip");
		if (ToolButton(ref p1, p2, 4f, "背包满 " + (flag ? "关" : "开")))
		{
			if (flag)
			{
				PlayerPrefs.DeleteKey("SkipBagFullTip");
			}
			else
			{
				PlayerPrefs.SetInt("SkipBagFullTip", 1);
			}
		}
		if (ToolButton(ref p1, p2, 6f, "重新加载配置"))
		{
			GMConfigDataReloadUtility._0024FOb(() =>
			{
				Relogin();
				PlayerPrefs.SetString(m_enterSceneInputPrefKey, m_enterSceneInputStr);
			});
		}
		if (Singleton<BattleSceneGridManager>.HasInstance)
		{
			int p3 = p1 - m_unit * 5;
			int p4 = p2 - m_unit * 2;
			if (ToolButton(ref p3, p4, -2f, "格子"))
			{
				Singleton<BattleSceneGridManager>.Instance.SwitchShowPositionText();
			}
		}
		if (CampMapTask.IsActive)
		{
			int p5 = 0;
			int p6 = p2 - m_unit * 4;
			m_testCampStr = ToolTextField(ref p5, p6, 7f, m_testCampStr);
			if (ToolButton(ref p5, p6, 7f, "TestTimeLine"))
			{
				int result = 0;
				if (int.TryParse(m_testCampStr, out result))
				{
					CampMapTask.Instance.TestStartTimeLineCouroutine(result);
				}
			}
			if (ToolButton(ref p5, p6, 7f, "TestCamp"))
			{
				int result2 = 0;
				if (int.TryParse(m_testCampStr, out result2))
				{
					CommonUITask.s_itestCampID = result2;
				}
			}
			if (ToolButton(ref p5, p6, 7f, "TestCampOpe"))
			{
				int result3 = 0;
				if (int.TryParse(m_testCampStr, out result3))
				{
					CampMapTask.Instance.TestOperation(result3);
				}
			}
			if (ToolButton(ref p5, p6, 7f, "RefreshCamp"))
			{
				CampMapTask.Instance.QuestRefreshCamp(p1: true);
			}
			if (ToolButton(ref p5, p6, 7f, "PlayVideo"))
			{
				int result4 = 0;
				if (int.TryParse(m_testCampStr, out result4))
				{
					ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(result4);
					if (configDataCutInVideo != null)
					{
						CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, null);
					}
				}
			}
			if (ToolButton(ref p5, p6, 7f, "ClearMtLRedPt"))
			{
				GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024yaD(GameFunctionType.GameFunctionType_MonthCard);
			}
			if (ToolButton(ref p5, p6, 7f, "NewFuncTest"))
			{
				EnScrollDrawUITask.StartTask(null, 221201);
			}
		}
		if (!WorldMapTask.IsActive && !XianJianMapTask.IsActive)
		{
			return;
		}
		int p7 = 150;
		int p8 = p2 - m_unit * 4;
		if (ToolButton(ref p7, p8, 5f, "ShowWayPointId"))
		{
			if (WorldMapTask.IsActive)
			{
				WorldMapTask.Instance().SwitchShowPositionText();
			}
			else if (XianJianMapTask.IsActive)
			{
				XianJianMapTask.Instance().SwitchShowPositionText();
			}
		}
		if (ToolButton(ref p7, p8, 5f, "ShowOffset"))
		{
			TipWindowUITask.ShowTipWindow($"offsetx :{Singleton<SDKProxy>.Instance.GetSafeAreaX()},offsetY: {Singleton<SDKProxy>.Instance.GetSafeAreaY()} ");
		}
	}

	private void ToolBattle(ref int p1, int p2)
	{
		if (ToolButton(ref p1, p2, 2f, "格子") && Singleton<BattleSceneGridManager>.HasInstance)
		{
			Singleton<BattleSceneGridManager>.Instance.SwitchShowPositionText();
		}
		if (ToolButton(ref p1, p2, 2f, "重开"))
		{
			InvokeBattleAction(() =>
			{
				Singleton<BattleWithdrawManager>.Instance.StartWithdraw();
				Singleton<BattleWithdrawManager>.Instance.FirstStep(p1: true);
				Singleton<BattleWithdrawManager>.Instance.EndWithdraw();
			});
		}
		if (ToolButton(ref p1, p2, 2f, "重选"))
		{
			InvokeBattleAction(() =>
			{
				Singleton<BattleManager>.Instance.RestartBattle(p1: true);
			});
		}
		if (ToolButton(ref p1, p2, 2f, "战前"))
		{
			InvokeBattleAction(() =>
			{
				Singleton<BattleManager>.Instance.RestartBattle();
			});
		}
		if (ToolButton(ref p1, p2, 2f, "重放"))
		{
			InvokeBattleAction(() =>
			{
				Singleton<BattleWithdrawManager>.Instance.StartWithdraw();
				Singleton<BattleWithdrawManager>.Instance.ResetStep(p1: false);
				Singleton<BattleWithdrawManager>.Instance.EndWithdraw();
			});
		}
		if (ToolButton(ref p1, p2, 2f, "赢"))
		{
			SendWinLose(p1: true);
		}
		if (ToolButton(ref p1, p2, 2f, "输"))
		{
			SendWinLose(p1: false);
		}
		int p3 = p1;
		if (ToolButton(ref p1, p2, 4f, "战斗报告"))
		{
			m_showCombatReport = !m_showCombatReport;
			if (m_showCombatReport)
			{
				BattleTrace battleTrace = Singleton<BattleManager>.Instance.curBattle._0024IDd();
				if (battleTrace != null && battleTrace.SkillTraceLst.Count > 0)
				{
					m_showskilltraceIdx = battleTrace.SkillTraceLst.Count - 1;
				}
			}
		}
		if (ToolButton(ref p1, p2, 4f, "详细属性"))
		{
			m_showPropertyDetail = !m_showPropertyDetail;
			if (m_showPropertyDetail)
			{
				BattleActorInfo actionActor = Singleton<BattleModeHandler>.Instance.ActionActor;
				if (actionActor != null)
				{
					m_showActor = actionActor.BattleActor;
				}
			}
			foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActor())
			{
				if (Grid2D._0024hFb(item._0024Wub()._0024DH(), Singleton<BattleModeHandler>.Instance.m_preClickGridForDebugGUI))
				{
					m_showActor = item.BattleActor;
					if (item._0024Fub() == SceneActorType.Character)
					{
						break;
					}
				}
			}
		}
		if (ToolButton(ref p3, p2 - 70, 4f, "战场信息"))
		{
			m_showBattleInfoDetail = !m_showBattleInfoDetail;
		}
		if (ToolButton(ref p3, p2 - 70, 4f, "技能时序"))
		{
			m_showSkillProcess = !m_showSkillProcess;
		}
		int p4 = 0;
		int p5 = p2 - 70;
		if (ToolButton(ref p4, p5, 4f, "释放技能"))
		{
			GMAutoCaskSkillUITask.StartTask();
		}
		if (m_showCombatReport)
		{
			if (Singleton<BattleManager>.HasInstance && !Singleton<BattleManager>.Instance.isBusy)
			{
				FormulaReportW = Screen.width - 200;
				FormulaReportH = Screen.height - 100;
				GUI.Window(100, new Rect(new Vector2(100f, 50f), new Vector2(FormulaReportW, FormulaReportH)), CombatReportWnd, "BattleReport");
			}
		}
		else if (m_showPropertyDetail && m_showActor != null)
		{
			FormulaReportW = Screen.width - 200;
			FormulaReportH = Screen.height - 100;
			GUI.Window(100, new Rect(new Vector2(100f, 50f), new Vector2(FormulaReportW, FormulaReportH)), PropertyWnd, "PropertyDetail");
		}
		else if (m_showBattleInfoDetail)
		{
			GUI.Window(100, new Rect(new Vector2(Screen.width - 550, 150f), new Vector2(500f, 500f)), BattleInfoWnd, "BattleInfo");
		}
		else if (m_showSkillProcess)
		{
			FormulaReportW = Screen.width - 200;
			FormulaReportH = Screen.height - 100;
			GUI.Window(100, new Rect(new Vector2(100f, 50f), new Vector2(FormulaReportW, FormulaReportH)), SkillProcessWnd, "SkillProcess");
		}
	}

	private void InvokeBattleAction(Action p1)
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			Singleton<BattleManager>.Instance.ResetBattle(p1);
		}
	}

	private void CombatReportWnd(int p1)
	{
		BattleTrace battleTrace = Singleton<BattleManager>.Instance.curBattle._0024IDd();
		if (battleTrace == null || battleTrace.SkillTraceLst.Count <= 0)
		{
			return;
		}
		GUILayout.BeginHorizontal();
		if (m_showskilltraceIdx > 0 && GUILayout.Button("上个技能", m_buttonStyle))
		{
			m_showskilltraceIdx--;
			m_showformulaIdx = 0;
		}
		if (m_showskilltraceIdx < battleTrace.SkillTraceLst.Count - 1 && GUILayout.Button("下个技能", m_buttonStyle))
		{
			m_showskilltraceIdx++;
			m_showformulaIdx = 0;
		}
		m_showskilltraceIdx = Mathf.Clamp(m_showskilltraceIdx, 0, battleTrace.SkillTraceLst.Count - 1);
		SkillTrace skillTrace = battleTrace.SkillTraceLst.get_Item(m_showskilltraceIdx);
		GUILayout.TextArea("技能ID", m_textFieldStyle);
		GUILayout.TextArea(skillTrace.SkillID.ToString(), m_textFieldStyle);
		FormulaTrace formulaTrace = null;
		if (skillTrace.FormulaTraceLst.Count > 0)
		{
			if (m_showformulaIdx > 0 && GUILayout.Button("上个公式", m_buttonStyle))
			{
				m_showformulaIdx--;
			}
			if (m_showformulaIdx < skillTrace.FormulaTraceLst.Count - 1 && GUILayout.Button("下个公式", m_buttonStyle))
			{
				m_showformulaIdx++;
			}
			m_showformulaIdx = Mathf.Clamp(m_showformulaIdx, 0, skillTrace.FormulaTraceLst.Count - 1);
			formulaTrace = skillTrace.FormulaTraceLst.get_Item(m_showformulaIdx);
			GUILayout.TextArea("攻击者:" + formulaTrace.m_strCastName, m_textFieldStyle);
			GUILayout.TextArea("受击者:" + formulaTrace.m_strTargetName, m_textFieldStyle);
		}
		GUILayout.EndHorizontal();
		if (formulaTrace == null)
		{
			return;
		}
		m_scrollpos = GUILayout.BeginScrollView(m_scrollpos);
		GUILayout.BeginHorizontal();
		int num = 0;
		bool flag = false;
		foreach (KeyValuePair<string, Fix64> item in formulaTrace.FormulaContext)
		{
			if (num == 0)
			{
				GUILayout.BeginVertical();
				flag = true;
			}
			GUILayout.TextArea(item.Key, m_textFieldStyle);
			GUILayout.TextArea(item.Value.ToString(), m_textFieldStyle);
			num++;
			if (num == 10)
			{
				GUILayout.EndVertical();
				flag = false;
				num = 0;
			}
		}
		if (flag)
		{
			GUILayout.EndVertical();
		}
		GUILayout.EndHorizontal();
		GUILayout.EndScrollView();
	}

	private void PropertyWnd(int p1)
	{
		BattleTrace battleTrace = Singleton<BattleManager>.Instance.curBattle._0024IDd();
		if (battleTrace == null)
		{
			return;
		}
		GUILayout.BeginVertical();
		GUILayout.BeginHorizontal();
		string arg = ConfigDataUtils._0024Shb(m_showActor._0024EI().NameStrKey);
		string text = $"角色:{arg},(char:{m_showActor._0024IJC()},actor:{m_showActor._0024wgC()})";
		if (m_showActor._0024gJC() && m_showActor is BattleActorFaBao battleActorFaBao)
		{
			text = $"角色:{arg},(fabao:{battleActorFaBao._0024Hj()},actor:{m_showActor._0024wgC()})";
		}
		GUILayout.TextArea(text, m_textFieldStyle);
		if (GUILayout.Button("物攻", m_buttonStyle))
		{
			m_showProperty = PropertiesId.PropertiesId_Attack_F;
		}
		if (GUILayout.Button("魔攻", m_buttonStyle))
		{
			m_showProperty = PropertiesId.PropertiesId_Spirit_F;
		}
		if (GUILayout.Button("物防", m_buttonStyle))
		{
			m_showProperty = PropertiesId.PropertiesId_PhysicDefend_F;
		}
		if (GUILayout.Button("魔防", m_buttonStyle))
		{
			m_showProperty = PropertiesId.PropertiesId_MagicDefend_F;
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("暴击", m_buttonStyle))
		{
			m_showProperty = PropertiesId.PropertiesId_CriticalRate_F;
		}
		if (GUILayout.Button("最大生命", m_buttonStyle))
		{
			m_showProperty = PropertiesId.PropertiesId_HpMax_F;
		}
		if (GUILayout.Button("最大移动力", m_buttonStyle))
		{
			m_showProperty = PropertiesId.PropertiesId_MovePointMax_F;
		}
		int showProperty = (int)m_showProperty;
		string s = GUILayout.TextField(showProperty.ToString(), m_textFieldStyle);
		int result = 0;
		if (int.TryParse(s, out result))
		{
			m_showProperty = (PropertiesId)result;
		}
		if (GUILayout.Button("计算", m_buttonStyle) && m_showProperty != PropertiesId.PropertiesId_Level && Enum.IsDefined(typeof(PropertiesId), m_showProperty))
		{
			battleTrace.PropertyTrace._0024NzA(m_showProperty);
			battleTrace.PropertyTrace.PropertieCaculateTree.TraceDetail = true;
			battleTrace.PropertyTrace.PropertieCaculateTree.PropValue = m_showActor._0024LGC(m_showProperty, battleTrace.PropertyTrace.PropertieCaculateTree);
			m_showPropNode = battleTrace.PropertyTrace.PropertieCaculateTree;
		}
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("法宝", m_buttonStyle) && m_showActor._0024cGC() is BattleTeamPlayer battleTeamPlayer)
		{
			int p2 = battleTeamPlayer._0024FIA(m_fabaoSlot, out var p3);
			m_fabaoSlot = p3;
			BattleActorFaBao battleActorFaBao2 = battleTeamPlayer._0024wIA(p2);
			if (battleActorFaBao2 != null)
			{
				m_showActor = battleActorFaBao2;
			}
		}
		if (GUILayout.Button("Buff", m_buttonStyle))
		{
			m_bShowBuff = !m_bShowBuff;
			m_bShowSoulStone = false;
			m_bShowAccessory = false;
		}
		if (GUILayout.Button("魂石", m_buttonStyle))
		{
			m_bShowSoulStone = !m_bShowSoulStone;
			m_bShowBuff = false;
			m_bShowAccessory = false;
		}
		if (GUILayout.Button("饰品", m_buttonStyle))
		{
			m_bShowAccessory = !m_bShowAccessory;
			m_bShowBuff = false;
			m_bShowSoulStone = false;
		}
		GUILayout.EndHorizontal();
		if (m_bShowBuff)
		{
			m_scrollpos = GUILayout.BeginScrollView(m_scrollpos);
			GUILayout.BeginVertical();
			foreach (ActorBufBase item in m_showActor._0024LhC())
			{
				GUILayout.Label(item.ToString(), m_textFieldStyle);
			}
			GUILayout.EndVertical();
			GUILayout.EndScrollView();
		}
		if (m_bShowSoulStone)
		{
			m_scrollpos = GUILayout.BeginScrollView(m_scrollpos);
			GUILayout.BeginVertical();
			CharInstanceInfo charInstanceInfo = m_showActor._0024mI();
			if (charInstanceInfo != null && charInstanceInfo.m_weapon != null)
			{
				SoulItemInfo[] soulItemInfos = charInstanceInfo.m_weapon.SoulItemInfos;
				for (int i = 0; i < soulItemInfos.Length; i++)
				{
					SoulItemInfo soulItemInfo = soulItemInfos[i];
					if (soulItemInfo == null)
					{
						GUILayout.Label($"槽位[{i}]: 空", m_textFieldStyle);
						continue;
					}
					ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(soulItemInfo.Config.SoulNameId);
					if (configDataSoulSuitInfo == null)
					{
						GUILayout.Label($"槽位[{i}]: 空", m_textFieldStyle);
						continue;
					}
					string text2 = ((soulItemInfo.Config != null) ? ConfigDataUtils._0024Shb(configDataSoulSuitInfo.NameStrKey) : "Unknown");
					GUILayout.Label($"槽位[{i}]: {text2} (ID:{soulItemInfo.m_itemId}, Lv:{soulItemInfo.Level}, {soulItemInfo.ToString()})", m_textFieldStyle);
				}
			}
			else
			{
				GUILayout.Label("无魂石数据", m_textFieldStyle);
			}
			GUILayout.EndVertical();
			GUILayout.EndScrollView();
		}
		if (m_bShowAccessory)
		{
			m_scrollpos = GUILayout.BeginScrollView(m_scrollpos);
			GUILayout.BeginVertical();
			CharInstanceInfo charInstanceInfo2 = m_showActor._0024mI();
			if (charInstanceInfo2 != null && charInstanceInfo2.m_equips != null)
			{
				foreach (CharacterEquipInstanceInfo equip in charInstanceInfo2.m_equips)
				{
					string arg2 = "无";
					if (equip.m_scrollInfo != null)
					{
						ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(equip.m_scrollInfo.m_itemId);
						string arg3 = ((configDataItemInfo != null) ? ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey) : "Unknown");
						arg2 = $"{arg3} (ID:{equip.m_scrollInfo.m_itemId}, InstId:{equip.m_scrollInfo.InstanceId})";
					}
					GUILayout.Label($"{equip.m_equipType} (阶:{equip.m_section}) - 饰品:{arg2}", m_textFieldStyle);
				}
			}
			else
			{
				GUILayout.Label("无饰品数据", m_textFieldStyle);
			}
			GUILayout.EndVertical();
			GUILayout.EndScrollView();
		}
		if (m_showPropNode != null)
		{
			m_scrollpos = GUILayout.BeginScrollView(m_scrollpos);
			ShowPropertieNode(m_showPropNode);
			GUILayout.EndScrollView();
		}
	}

	private void ShowPropertieNode(PropertieDependency p1)
	{
		GUILayout.BeginHorizontal();
		GUILayout.BeginVertical();
		GUILayout.Label(p1.MainProperty.ToString().Substring(13), m_textFieldStyle);
		GUILayout.Label(p1.PropValue.ToString(), m_textFieldStyle);
		foreach (PropertieResult property in p1.Properties)
		{
			GUILayout.Label(property.PropProvider.GetType().ToString(), m_textFieldStyle);
			Fix64 propValue = property.PropValue;
			GUILayout.Label(propValue.ToString(), m_textFieldStyle);
		}
		GUILayout.EndVertical();
		GUILayout.BeginVertical();
		foreach (PropertieDependency dependProperty in p1.DependProperties)
		{
			GUILayout.Label(dependProperty.MainProperty.ToString().Substring(13), m_textFieldStyle);
			GUILayout.Label(dependProperty.PropValue.ToString(), m_textFieldStyle);
			if ((dependProperty.DependProperties.Count > 0 || dependProperty.Properties.Count > 0) && GUILayout.Button("展开", m_buttonStyle))
			{
				m_showPropNode = dependProperty;
			}
		}
		GUILayout.EndVertical();
		if (p1.ParentNode != null && GUILayout.Button("上一层", m_buttonStyle))
		{
			m_showPropNode = p1.ParentNode;
		}
		GUILayout.EndHorizontal();
	}

	private void BattleInfoWnd(int p1)
	{
		m_scrollpos = GUILayout.BeginScrollView(m_scrollpos);
		GUILayout.BeginVertical();
		IBattleCompStat battleCompStat = Singleton<BattleManager>.Instance.curBattle._0024Bed();
		foreach (BattleTeamBase item in Singleton<BattleManager>.Instance.curBattle._0024kVC())
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			foreach (BattleActorBase item2 in item._0024yHA())
			{
				if (item2 is BattleActorFacilitie)
				{
					num2++;
				}
				else if (item2 is BattleActorGroundBuf)
				{
					num3++;
				}
				else if (item2 is BattleActorWeatherBuf)
				{
					num4++;
				}
				else if (item2 is BattleActorChar)
				{
					num++;
				}
			}
			if (num2 > 0 || num3 > 0 || num > 0 || num4 > 0)
			{
				GUILayout.BeginVertical();
				GUILayout.TextArea("队伍类型:" + item._0024VHA().ToString() + " ID:" + item._0024vHA(), m_textFieldStyle);
				GUILayout.TextArea("单位:" + num + " 机关:" + num2 + " 地形:" + num3 + " 天气:" + num4, m_textFieldStyle);
				GUILayout.EndVertical();
			}
		}
		GUILayout.BeginVertical();
		int num5 = battleCompStat._0024Shd(BattleTeamType.TeamA, p2: false);
		if (num5 > 0)
		{
			GUILayout.TextArea($"TeamA: 死亡：{num5}", m_textFieldStyle);
		}
		num5 = battleCompStat._0024Shd(BattleTeamType.TeamANpc, p2: false);
		if (num5 > 0)
		{
			GUILayout.TextArea($"TeamANpc: 死亡：{num5}", m_textFieldStyle);
		}
		num5 = battleCompStat._0024Shd(BattleTeamType.TeamB, p2: false);
		if (num5 > 0)
		{
			GUILayout.TextArea($"TeamB: 死亡：{num5}", m_textFieldStyle);
		}
		num5 = battleCompStat._0024Shd(BattleTeamType.TeamBNpc, p2: false);
		if (num5 > 0)
		{
			GUILayout.TextArea(string.Format("TeamBNpc: 死亡：{0}", num5, false), m_textFieldStyle);
		}
		num5 = battleCompStat._0024Shd(BattleTeamType.TeamC, p2: false);
		if (num5 > 0)
		{
			GUILayout.TextArea($"TeamC: 死亡：{num5}", m_textFieldStyle);
		}
		num5 = battleCompStat._0024Shd(BattleTeamType.TeamCNpc, p2: false);
		if (num5 > 0)
		{
			GUILayout.TextArea($"TeamCNpc: 死亡：{num5}", m_textFieldStyle);
		}
		num5 = battleCompStat._0024Shd(BattleTeamType.Env, p2: false);
		if (num5 > 0)
		{
			GUILayout.TextArea($"Env: 死亡：{num5}", m_textFieldStyle);
		}
		GUILayout.EndVertical();
		SouShenBattleDebugInfo();
		GUILayout.EndVertical();
		GUILayout.EndScrollView();
	}

	private void SouShenBattleDebugInfo()
	{
		GUILayout.BeginVertical();
		GUILayout.TextArea("牌库信息", m_textFieldStyle);
		GUILayout.TextArea("我方", m_textFieldStyle);
		ShowCardInDeck(ControllerId.ControllerId_AttackPlayer0);
		GUILayout.TextArea("敌方", m_textFieldStyle);
		ShowCardInDeck(ControllerId.ControllerId_DefendPlayer0);
		GUILayout.TextArea("手牌信息", m_textFieldStyle);
		GUILayout.TextArea("我方", m_textFieldStyle);
		ShowHandCard(ControllerId.ControllerId_AttackPlayer0);
		GUILayout.TextArea("敌方", m_textFieldStyle);
		ShowHandCard(ControllerId.ControllerId_DefendPlayer0);
		GUILayout.TextArea("卡牌buff信息", m_textFieldStyle);
		GUILayout.TextArea("我方", m_textFieldStyle);
		ShowCardBuff(ControllerId.ControllerId_AttackPlayer0);
		GUILayout.TextArea("敌方", m_textFieldStyle);
		ShowCardBuff(ControllerId.ControllerId_DefendPlayer0);
		GUILayout.EndVertical();
	}

	private void ShowCardInDeck(ControllerId p1)
	{
		IEnumerable<SouShenCardDebugInfo> enumerable = BattleStaticVar.mainBattle._0024jWC(p1);
		GUILayout.BeginVertical();
		foreach (SouShenCardDebugInfo item in enumerable)
		{
			GUILayout.TextArea($"InstanceId:{item.Card._0024imA()} ID:{item.Card._0024hmA()} Cost:{item.Cost}", m_textFieldStyle);
		}
		GUILayout.EndVertical();
	}

	private void ShowHandCard(ControllerId p1)
	{
		IEnumerable<SouShenCardDebugInfo> enumerable = BattleStaticVar.mainBattle._0024IWC(p1);
		GUILayout.BeginVertical();
		foreach (SouShenCardDebugInfo item in enumerable)
		{
			GUILayout.TextArea($"InstanceId:{item.Card._0024imA()} ID:{item.Card._0024hmA()} Cost:{item.Cost}", m_textFieldStyle);
		}
		GUILayout.EndVertical();
	}

	private void ShowCardBuff(ControllerId p1)
	{
		IEnumerable<int> enumerable = BattleStaticVar.mainBattle._0024JWC(p1);
		GUILayout.BeginVertical();
		foreach (int item in enumerable)
		{
			GUILayout.TextArea($"buffId:{item} ", m_textFieldStyle);
		}
		GUILayout.EndVertical();
	}

	private void SkillProcessWnd(int p1)
	{
		BattleBase curBattle = Singleton<BattleManager>.Instance.curBattle;
		if (curBattle == null)
		{
			return;
		}
		GUILayout.BeginVertical();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("清除", m_buttonStyle))
		{
			curBattle._0024syA();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("复制", m_buttonStyle))
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string item in curBattle._0024SyA())
			{
				stringBuilder.Append(item).AppendLine();
			}
			string text = $"{Application.persistentDataPath}/Log/battleTraceLog_{DateTime.Now:yyyy_MMdd_HHmm_ss}.txt";
			File.WriteAllText(text, stringBuilder.ToString());
			Debug.Log($"复制目录:{text}");
		}
		GUILayout.EndHorizontal();
		m_scrollpos = GUILayout.BeginScrollView(m_scrollpos);
		GUILayout.BeginVertical();
		foreach (string item2 in curBattle._0024SyA())
		{
			GUILayout.TextField(item2, m_textFieldStyle);
		}
		GUILayout.EndVertical();
		GUILayout.EndScrollView();
		GUILayout.EndVertical();
	}

	private void ToolCommon(ref int p1, int p2)
	{
		for (int i = 0; i < m_timeScales.Length; i++)
		{
			if (ToolToggle(ref p1, p2, 1.5f, m_timeScaleStrs[i], Mathf.Abs(m_timeScales[i] - m_timeScale) < 0.0001f) && Mathf.Abs(m_timeScales[i] - m_timeScale) > 0.0001f)
			{
				m_timeScale = m_timeScales[i];
				Singleton<TimeScaleManager>.Instance.SetStaticTimeScale(ETimeScaleId.GM, m_timeScale);
			}
		}
		if (ToolButton(ref p1, p2, 2f, "解锁"))
		{
			SendSetAllFuncOpen();
		}
		if (ToolButton(ref p1, p2, 2.5f, "跳引导"))
		{
			SkipGuide();
		}
		if (ToolButton(ref p1, p2, 2.5f, "查卡死"))
		{
			LogRunningProcess();
		}
		if (ToolButton(ref p1, p2, 2.5f, "Spine\nCheck"))
		{
			CheckSpine();
		}
		if (ToolButton(ref p1, p2, 2.5f, "引导gm"))
		{
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(GuideGMUITask).Name);
			if (uITaskBase == null || uITaskBase.State == Task.TaskState.Paused || uITaskBase.State == Task.TaskState.Stopped)
			{
				GuideGMUITask.StartTask();
			}
			else
			{
				Singleton<GuideManager>.Instance.SetBlockEnableInput(p1: false);
				uITaskBase.Pause();
			}
		}
		TimelineSceneTask timelineSceneTask = TaskManager.Instance.FindTaskByName<TimelineSceneTask>("OpSceneTask");
		if (timelineSceneTask != null && ToolButton(ref p1, p2, 3f, "Skiltm"))
		{
			timelineSceneTask._0024Zqb();
		}
		if (BattleStaticVar.isInCutSceneState && ToolButton(ref p1, p2, 3f, "跳剧情") && Singleton<BattleManager>.Instance.curBattleState is ProcessHandlerState processHandlerState)
		{
			processHandlerState.TryClearClip();
			ProcessClip p3 = Singleton<ClassPoolManager>.Instance.Fetch<SkipCutSceneProcessClip>();
			processHandlerState.StartProcessClip(p3);
		}
		if (ToolToggle(ref p1, p2, 1.5f, "FPS", m_isShowFPS) ^ m_isShowFPS)
		{
			m_isShowFPS = !m_isShowFPS;
			GMManager.Instance._0024KOb(m_isShowFPS);
		}
		if (m_isShowTime = ToolToggle(ref p1, p2, 2.5f, "Time", m_isShowTime))
		{
			int p4 = m_unit * 5;
			int p5 = m_unit * 5;
			TextLine(p4, ref p5, $"Time.time {Time.time}");
			TextLine(p4, ref p5, $"Time.unscaledTime {Time.unscaledTime}");
			TextLine(p4, ref p5, $"Time.realtimeSinceStartup {Time.realtimeSinceStartup}");
			TextLine(p4, ref p5, $"Time.timeSinceLevelLoad {Time.timeSinceLevelLoad}");
			TextLine(p4, ref p5, $"Time.deltaTime {Time.deltaTime}");
			TextLine(p4, ref p5, $"Time.unscaledDeltaTime {Time.unscaledDeltaTime}");
			TextLine(p4, ref p5, $"Time.smoothDeltaTime {Time.smoothDeltaTime}");
			TextLine(p4, ref p5, $"Time.timeScale {Time.timeScale}");
			TextLine(p4, ref p5, $"DateTime.Now {DateTime.Now}");
			if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
			{
				TextLine(p4, ref p5, $"PlayerContext.GetServerTime {projectUPlayerContext.GetCurrServerTime()}");
			}
		}
	}

	protected bool ToolButton(ref int p1, int p2, float p3, string p4)
	{
		int num = (int)((float)m_unit * p3);
		int num2 = m_unit * 2;
		bool result = GUI.Button(new Rect(p1, p2, Math.Abs(num), num2), p4, m_buttonStyle);
		AddTouchRect(p1, p2, Math.Abs(num), num2);
		p1 += num;
		return result;
	}

	protected bool ToolToggle(ref int p1, int p2, float p3, string p4, bool p5)
	{
		int num = (int)((float)m_unit * p3);
		int num2 = m_unit * 2;
		bool result = GUI.Toggle(new Rect(p1, p2, num, num2), p5, p4, m_buttonStyle);
		AddTouchRect(p1, p2, num, num2);
		p1 += num;
		return result;
	}

	private string ToolTextField(ref int p1, int p2, float p3, string p4)
	{
		int num = (int)((float)m_unit * p3);
		int num2 = m_unit * 2;
		string result = GUI.TextField(new Rect(p1, p2, num, num2), p4, m_textFieldStyle);
		AddTouchRect(p1, p2, num, num2);
		p1 += num;
		return result;
	}

	private void TextLine(int p1, ref int p2, string p3)
	{
		GUI.Label(new Rect(p1, p2, p3.Length * m_unit, m_unit), p3, m_textStyle);
		p2 += m_unit;
	}

	private void TextLine(ref int p1, int p2, string p3)
	{
		GUI.Label(new Rect(p1, p2, p3.Length * m_unit, m_unit), p3, m_textStyle);
		p1 += m_unit;
	}

	private void AddTouchRect(float p1, float p2, float p3, float p4)
	{
		float y = (float)Screen.height - p2;
		m_touchRectList.Add(new Rect(p1, y, p3, p4));
	}

	protected void InitStyle(int p1)
	{
		m_unit = p1;
		m_buttonStyle = new GUIStyle(GUI.skin.button);
		m_buttonStyle.fontSize = p1 * 7 / 10;
		m_buttonStyle.padding = new RectOffset();
		m_textFieldStyle = new GUIStyle(GUI.skin.textField);
		m_textFieldStyle.fontSize = p1 * 7 / 10;
		m_textFieldStyle.alignment = TextAnchor.MiddleLeft;
		m_textFieldStyle.padding = new RectOffset((int)((float)m_unit * 0.5f), (int)((float)m_unit * 0.5f), 0, 0);
		m_textStyle = new GUIStyle(GUI.skin.label);
		m_textStyle.normal.textColor = Color.white;
		m_textStyle.fontSize = p1 * 7 / 10;
		m_textStyle.padding = new RectOffset();
		m_textStyleGray = new GUIStyle(GUI.skin.label);
		m_textStyleGray.normal.textColor = new Color(0.7f, 0.7f, 0.7f);
		m_textStyleGray.fontSize = p1 * 7 / 10;
		m_textStyleGray.padding = new RectOffset();
		m_textStyleSmall = new GUIStyle(GUI.skin.label);
		m_textStyleSmall.normal.textColor = Color.white;
		m_textStyleSmall.fontSize = p1 * 7 / 10;
		m_textStyleSmall.padding = new RectOffset();
		m_textStyleSmallGray = new GUIStyle(GUI.skin.label);
		m_textStyleSmallGray.normal.textColor = new Color(0.7f, 0.7f, 0.7f);
		m_textStyleSmallGray.fontSize = p1 * 7 / 10;
		m_textStyleSmallGray.padding = new RectOffset();
		m_textStyleSmallCenter = new GUIStyle(GUI.skin.label);
		m_textStyleSmallCenter.normal.textColor = Color.white;
		m_textStyleSmallCenter.fontSize = p1 * 7 / 10;
		m_textStyleSmallCenter.padding = new RectOffset();
		m_textStyleSmallCenter.alignment = TextAnchor.UpperCenter;
		m_textStyleSmall2 = new GUIStyle(GUI.skin.label);
		m_textStyleSmall2.normal.textColor = Color.white;
		m_textStyleSmall2.fontSize = p1 * 5 / 10;
		m_textStyleSmall2.padding = new RectOffset();
	}

	private void SendSetAllFuncOpen()
	{
		CommandLineModuleNet.GMCmd.SendGMCmdReq("SetAllGameFuncOpen", (int p1) =>
		{
			if (p1 == 0 && UIManager.Instance.FindUITaskWithName(typeof(WorldMapUITask).Name) is WorldMapUITask worldMapUITask)
			{
				worldMapUITask.RefreshWithFunctionOpen();
			}
		});
	}

	private void SkipDialog()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(DialogUITask).Name) is DialogUITask dialogUITask)
		{
			dialogUITask.ManualSkipCurDialog();
		}
	}

	private void SkipGuide()
	{
		Singleton<GuideManager>.Instance.SkipCurGuide();
	}

	private void LogRunningProcess()
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.BattleStateLogRunningProcess);
		Singleton<GuideManager>.Instance.LogRunningGuideId();
		if (!Singleton<BattleManager>.HasInstance)
		{
			return;
		}
		ProcessHandlerState processHandlerState = Singleton<BattleManager>.Instance.curBattleState as ProcessHandlerState;
		if (processHandlerState == null)
		{
			return;
		}
		m_LogRunningProcessClickIndex++;
		if (m_LogRunningProcessClickIndex >= 3)
		{
			m_LogRunningProcessClickIndex = 0;
			MessageBox.Show("是否解除战斗卡死？", () =>
			{
				processHandlerState.TryClearClip();
				TipWindowUITask.ShowTipWindow("解除成功");
			}, null);
		}
	}

	private void CheckSpine()
	{
		int num = 0;
		TextAsset textAsset = Resources.Load<TextAsset>("SpinePathList");
		if (textAsset != null)
		{
			string[] array = textAsset.text.Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>(text);
				if (gameObject == null)
				{
					Debug.LogError($"Spine路径不存在：{text}");
					continue;
				}
				GameObject gameObject2 = null;
				try
				{
					gameObject2 = UnityEngine.Object.Instantiate(gameObject);
				}
				catch (Exception)
				{
				}
				if (gameObject2 == null)
				{
					Debug.LogError($"Spine生成失败：{text}");
				}
				SkeletonGraphic componentInChildren = gameObject2.GetComponentInChildren<SkeletonGraphic>();
				if (componentInChildren == null)
				{
					Debug.LogError($"Spine文件没有SkeletonGraphic脚本：{text}");
				}
				else if (componentInChildren.AnimationState == null)
				{
					Debug.LogError($"Spine文件没有AnimationState：{text}");
				}
				else if (componentInChildren.AnimationState.Data == null)
				{
					Debug.LogError($"Spine文件没有AnimationStateData：{text}");
				}
				UnityEngine.Object.Destroy(gameObject2);
				num++;
				if (num > 20)
				{
					num = 0;
					ResourceManager.Instance.UnloadUnusedResourceAll();
				}
			}
		}
		Debug.LogError("Spine文件检查完毕");
	}

	private void SendWinLose(bool p1)
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_ArenaAttack)
		{
			TipWindowUITask.ShowTipWindow("竞技场不能使用GM命令输赢！");
			return;
		}
		Debug.LogError("BattleStaticVar.battleType is " + BattleStaticVar.battleType);
		CommandLineModuleNet.GMCmd.SendGMCmdReq("completebattle " + (p1 ? "win" : "lose"), (int num) =>
		{
			Singleton<BattleManager>.Instance.mainBattle._0024yEd(p1);
		});
	}

	private bool IsBattleScene(string p1)
	{
		if (!int.TryParse(p1, out var result))
		{
			foreach (KeyValuePair<int, ConfigDataBattleSceneInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBattleSceneInfo())
			{
				string text = ConfigDataUtils._0024Shb(item.Value.SceneNameStrKey);
				if (text == p1 || (result <= 0 && text.Contains(p1)))
				{
					result = item.Value.ID;
					if (text == p1)
					{
						break;
					}
				}
			}
		}
		if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(result) == null)
		{
			return false;
		}
		return true;
	}

	public static void StartBattle(string p1)
	{
		if (!int.TryParse(p1, out var sceneId))
		{
			foreach (KeyValuePair<int, ConfigDataBattleSceneInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBattleSceneInfo())
			{
				string text = ConfigDataUtils._0024Shb(item.Value.SceneNameStrKey);
				if (text == p1 || (sceneId <= 0 && text.Contains(p1)))
				{
					sceneId = item.Value.ID;
					if (text == p1)
					{
						break;
					}
				}
			}
		}
		ConfigDataBattleSceneInfo battleInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(sceneId);
		if (battleInfo == null)
		{
			MessageBox.Show($"找不到场景:{p1}");
			return;
		}
		MessageBox.Show($"是否进入场景:{ConfigDataUtils._0024Shb(battleInfo.SceneNameStrKey)}", () =>
		{
			if (battleInfo.AttackStaticActorPoolId > 0)
			{
				int p2 = GameStaticVar.gamePlayer._0024jld(battleInfo);
				if (!GameStaticVar.gamePlayer._0024GND(battleInfo.AttackStaticActorPoolId, p2)._0024sQd(out var p3))
				{
					p3 = EquipSeparatorType.EquipSeparatorType_Unknow;
				}
				if (p3 == EquipSeparatorType.EquipSeparatorType_PeakArenaPVP && !GameStaticVar.gamePlayer._0024HWd(p3))
				{
					p3 = EquipSeparatorType.EquipSeparatorType_Unknow;
				}
				EquipSeparatorWrapper.SendEnterEquipSeparator(p3, (EquipSeparatorEnterReqNetTask equipSeparatorEnterReqNetTask) =>
				{
					Singleton<BattleManager>.Instance.StartBattle(sceneId);
				});
			}
			else
			{
				Singleton<BattleManager>.Instance.StartBattle(sceneId);
			}
		}, null);
	}

	private void PlayRemoteRecordTask(string p1)
	{
		if (!ulong.TryParse(p1, out var result))
		{
			return;
		}
		bool isArenaBattleReport = false;
		bool isPeakArenaBattleReport = false;
		ArenaBattleReportPlayBackDataReqNetTask arenaBattleReportPlayBackDataReqNetTask = new ArenaBattleReportPlayBackDataReqNetTask(result);
		arenaBattleReportPlayBackDataReqNetTask.EventOnStop += (Task task) =>
		{
			ArenaBattleReportPlayBackDataReqNetTask arenaBattleReportPlayBackDataReqNetTask2 = task as ArenaBattleReportPlayBackDataReqNetTask;
			if (arenaBattleReportPlayBackDataReqNetTask2.Result == 0)
			{
				isArenaBattleReport = true;
				ArenaHelper._0024keb(arenaBattleReportPlayBackDataReqNetTask2.Report, p2: true);
			}
		};
		arenaBattleReportPlayBackDataReqNetTask.Start();
		if (isArenaBattleReport)
		{
			return;
		}
		PeakArenaBattleReportBattleDataReqNetTask peakArenaBattleReportBattleDataReqNetTask = new PeakArenaBattleReportBattleDataReqNetTask(result);
		peakArenaBattleReportBattleDataReqNetTask.EventOnStop += (Task task) =>
		{
			PeakArenaBattleReportBattleDataReqNetTask peakArenaBattleReportBattleDataReqNetTask2 = task as PeakArenaBattleReportBattleDataReqNetTask;
			if (peakArenaBattleReportBattleDataReqNetTask2.Result == 0)
			{
				isPeakArenaBattleReport = true;
				PeakArenaUtils.PlayBackReport(peakArenaBattleReportBattleDataReqNetTask2.BattleReport, PeakArenaBattleReportPlaybackSource.ReportPanel);
			}
		};
		peakArenaBattleReportBattleDataReqNetTask.Start();
	}

	private bool CheckActivityIdStr(string p1)
	{
		return GetActivityInfoByIdStr(p1) != null;
	}

	private void OpenActivity(string p1)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		CommandLineModuleNet.GMCmd.SendGMCmdReq($"removeactivity {p1}", null);
		CommandLineModuleNet.GMCmd.SendGMCmdReq(string.Format("addactivity {0} {1};{2}", p1, currServerTime.AddDays(-15.0).ToString("yyyy-MM-ddTHH:mm:ss"), currServerTime.AddDays(15.0).ToString("yyyy-MM-ddTHH:mm:ss")), (int num) =>
		{
			if (num == 0)
			{
				TipWindowUITask.ShowTipWindow("活动开启成功");
			}
			else
			{
				TipWindowUITask.ShowTipWindow(num, TipWindowUITask.TipType.Normal);
			}
		});
	}

	private ConfigDataOperationalActivityInfo GetActivityInfoByIdStr(string p1)
	{
		if (int.TryParse(p1, out var result))
		{
			return ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(result);
		}
		return null;
	}

	private void ResetGuide(string p1)
	{
		if (int.TryParse(p1, out var result))
		{
			Singleton<GuideManager>.Instance.ResetGuideGroup(result, p2: true);
		}
	}

	[ConsoleMethod("Relogin", "重新登陆游戏", new string[] { })]
	public static void Relogin()
	{
		XianJianMapTask.StopTask();
		WorldMapTask.StopTask();
		CampMapTask.StopTask();
		BaoQingTianMapTask.StopTask();
		TeamCampSceneTask.StopTask();
		ActivityCampMapTask.StopTask();
		CaveRaidSceneTask.StopTask();
		XuanYuanSwordMainSceneTask.StopTask();
		WorldMapStrangeMapTask.StopTask();
		TaskManager.Instance.StopTaskWithTaskName("MultiplexLinearActivityMapTask");
		Singleton<BattleManager>.DestroyInstance();
		LoginUITask.ReturnToLoginAndSwitchUser();
		if (UIUtility.FindUITaskWithType(typeof(LoginUITask)) is LoginUITask loginUITask)
		{
			loginUITask.DelaySecondsToEnterGame(1f);
		}
	}
}
