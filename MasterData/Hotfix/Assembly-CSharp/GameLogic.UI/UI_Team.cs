using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UI_Team : UIBase
{
	private enum PanelType
	{
		TeamSetting,
		Main,
		Rogue,
		Abyss,
		Rotation
	}

	public static readonly string ENEMY_ELEMENT = "element";

	private static readonly Vector3 ELEMENT_POS_WITH_RECOMAND_LEVEL = new Vector3(155f, 809f, 0f);

	private static readonly Vector3 ELEMENT_POS_WITHOUT_RECOMAND_LEVEL = new Vector3(396f, 809f, 0f);

	private static readonly Vector3 PREVIEW_TEAM_TWEEN_LEFT = new Vector3(-80f, 0f, 0f);

	private static readonly Vector3 PREVIEW_TEAM_TWEEN_RIGHT = new Vector3(80f, 0f, 0f);

	private static readonly Vector3 PREVIEW_TEAM_TWEEN_END = new Vector3(0f, 0f, 0f);

	private static readonly Vector3 ADJUST_TEAM_TWEEN_LEFT = new Vector3(-60f, 535f, 0f);

	private static readonly Vector3 ADJUST_TEAM_TWEEN_RIGHT = new Vector3(60f, 535f, 0f);

	private static readonly Vector3 ADJUST_TEAM_TWEEN_END = new Vector3(0f, 535f, 0f);

	private static readonly Vector3 BTN_ADJUST_ORI = new Vector3(-171f, -743f, 0f);

	private static readonly Vector3 BTN_FIGHT_ORI = new Vector3(126f, -743f, 0f);

	private static readonly Vector3 BTN_MIDDLE = new Vector3(0f, -743f, 0f);

	private readonly int WEAK_WIDTH_START = 308;

	private readonly int WEAK_WIDTH_INTERVAL = 82;

	[Header("编队切页")]
	public GameObject uiObj_pagePreview;

	public GameObject uiObj_pageAdjust;

	[Header("怪物弱点")]
	public GameObject uiObj_weak;

	public UI2DSprite uiSprite_weakBg;

	public GameObject uiObj_noWeak;

	public TeamElementAnim[] arrScript_weakAnim = new TeamElementAnim[3];

	public GameObject uiObj_weakFull;

	public GameObject uiObj_weakNone;

	[Header("推荐等级")]
	public GameObject uiObj_recLevel;

	public UILabel uiLabel_level;

	public Transform uiTrans_elementCheck;

	[Header("队伍列表")]
	public GameObject uiObj_TeamNode;

	public TeamTouchSwitch uiTouch_team;

	public UICtrl_TeammateList uiCtrl_teammateList;

	[Header("队伍切换")]
	public DEffect_Toggle de_toggleSwitch;

	[Header("队伍调整")]
	public UICtrl_SingleTeamSmall uiCtrl_teamAdjust;

	[Header("战斗按钮")]
	public Transform uiTran_btnFight;

	public Transform uiTran_btnQuickAdjust;

	public GameObject uiObj_btnAutoInner;

	[Header("排序")]
	public UIInst_Sort uiInst_sort;

	[Header("弱点提示")]
	public GameObject uiObj_tip;

	[Header("关卡环境")]
	public GameObject uiObj_env;

	public UI2DSprite[] arrSprite_buff = new UI2DSprite[3];

	[Header("深渊")]
	public UILabel label_effectName;

	public GameObject uiObj_btnHome;

	public Transform trans_btnTest;

	public UILabel uiLabel_dungeonId;

	public UIInput uiInput_dungeonId;

	public UIController uIController;

	private Ctrl_Team _ctrl_team;

	private bool _direct;

	public static int NeedFulfill = 0;

	public static int HaveFulfill = 0;

	private Action _refreshAction;

	private VecInt2 _autoTeamAdjustOperation = VecInt2.zero;

	private PanelType _currType;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_UpdateMainLineInfo>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_UpdateDramaActivityInfo>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_UpdateDailyActivityInfo>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_UpdateRogueInfo>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_UpdateAbyssInfo>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_UpdateBountyEventInfo>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_UpdateRotationInfo>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_UpdateSwitch>(CallBack_RefreshSwitch);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_UpdateTeam>(CallBack_RefreshTeam);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SwipeTeammateList>(CallBack_SwipeTeam);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_UpdateSelectList>(CallBack_RefreshSelectList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_UpdateInTeam>(CallBack_RefreshInTeam);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_UpdateSelect>(CallBack_RefreshSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_UpdateStandingsState>(CallBack_RefreshReplace);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_OpenAdjustPage>(CallBack_OpenAdjustPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_UpdateAdjustTeam>(CallBack_RefreshAdjustTeam);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Team_BackPage>(CallBack_BackPage);
		_ctrl_team = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Team>();
		ShowPreview(enabled: true, hideSwitch: false);
		uiObj_btnHome.SetActive(GLMisc.InCity());
		GLMisc.SetActive(trans_btnTest, in_enable: false);
		_autoTeamAdjustOperation = VecInt2.zero;
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_team.RP_RequestBaseData();
		_ctrl_team.RP_RequestFilter((List<SortType> sortTypes, List<string> titles) =>
		{
			uiInst_sort.Init(sortTypes, titles, (SortType type, SortOrder order) =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Team_SetSortType>()?.Invoke(type, order);
			}, SortOrder.Descend);
		});
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		_ctrl_team.RP_RefreshTitle();
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		_ctrl_team.RP_BackRefreshUI();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_UpdateMainLineInfo>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_UpdateDramaActivityInfo>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_UpdateDailyActivityInfo>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_UpdateRogueInfo>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_UpdateAbyssInfo>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_UpdateBountyEventInfo>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_UpdateRotationInfo>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_UpdateSwitch>(CallBack_RefreshSwitch);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_UpdateTeam>(CallBack_RefreshTeam);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SwipeTeammateList>(CallBack_SwipeTeam);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_UpdateSelectList>(CallBack_RefreshSelectList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_UpdateInTeam>(CallBack_RefreshInTeam);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_UpdateSelect>(CallBack_RefreshSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_UpdateStandingsState>(CallBack_RefreshReplace);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_OpenAdjustPage>(CallBack_OpenAdjustPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_UpdateAdjustTeam>(CallBack_RefreshAdjustTeam);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Team_BackPage>(CallBack_BackPage);
		_refreshAction = null;
	}

	public void AnimEvent_ShowBuddy()
	{
		uiCtrl_teammateList.ShowComponent();
	}

	public void CB_WeakIntro()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_TeamWeakIntro });
	}

	public void CB_Fight()
	{
		_ctrl_team.RP_EnterDungeon();
	}

	public void CB_Switch1()
	{
		_ctrl_team.RP_SwitchTeam(1);
	}

	public void CB_Switch2()
	{
		_ctrl_team.RP_SwitchTeam(2);
	}

	public void CB_Switch3()
	{
		_ctrl_team.RP_SwitchTeam(3);
	}

	public void CB_Switch4()
	{
		_ctrl_team.RP_SwitchTeam(4);
	}

	public void CB_Switch5()
	{
		_ctrl_team.RP_SwitchTeam(5);
	}

	public void CB_SwitchPre()
	{
		_ctrl_team.RP_SwitchPre();
	}

	public void CB_SwitchNext()
	{
		_ctrl_team.RP_SwitchNext();
	}

	public void CB_Filt()
	{
		_ctrl_team.RP_OpenFilter();
	}

	public void CB_Order()
	{
		_ctrl_team.RP_Order();
	}

	public void CB_AutoAdjust()
	{
		_ctrl_team.RP_AutoAdjust();
		SSReport.ssReportDungeon.useAutoTeam = true;
		_autoTeamAdjustOperation.x = 1;
	}

	public void CB_Adjust()
	{
		if (_ctrl_team.RP_isTeamChanged())
		{
			_autoTeamAdjustOperation.y = 1;
		}
		_ctrl_team.RP_SaveAdjust(() =>
		{
			CallBack_BackPage();
		});
	}

	public void CB_Back()
	{
		if (GLMisc.GetActive(uiObj_pageAdjust))
		{
			_ctrl_team.RP_CancelAdjust();
		}
		else
		{
			closeMe();
		}
	}

	public void CB_EnterTestDungeon()
	{
		string value = uiInput_dungeonId.value;
		int dungeonId = 1004;
		if (!value.IsNullOrEmpty())
		{
			dungeonId = value.ToInt();
		}
		_ctrl_team.RP_EnterTestDungeon(dungeonId);
	}

	public void CB_AbyssEffectViewBtn()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AbyssEffect });
		GameData_AbyssSeason abyssSeasonData = Singleton<AbyssManager>.Get().AbyssSeasonData;
		if (abyssSeasonData != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssEnvPop_RefreshData>()?.Invoke(abyssSeasonData.EffectName, abyssSeasonData.EffectDesc);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssEnvPop_RefreshData>()?.Invoke(string.Empty, string.Empty);
		}
	}

	public void CB_AbyssTeamInfoBtn()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_AbyssAreaRank });
		Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssAreaRank_RefreshData>()?.Invoke(EnumRankType.Abyss);
	}

	public void CB_CheckElement()
	{
		_ctrl_team.RP_CheckElement();
	}

	public void CB_CheckEnv()
	{
		_ctrl_team.RP_CheckEnv();
	}

	public void Anim_AutoAdjust()
	{
		_refreshAction?.Invoke();
	}

	private void CallBack_RefreshDungeonInfo(GameData_Dungeon baseData, GameData_DungeonDrama dungeonData, bool limited)
	{
		if (baseData != null && dungeonData != null)
		{
			GLMisc.SetActive(uiTran_btnFight, in_enable: true);
			GLMisc.SetActive(uiTran_btnQuickAdjust, in_enable: true);
			GLMisc.SetActive(uiObj_btnAutoInner, in_enable: true);
			GLMisc.SetActive(uiObj_weak, in_enable: true);
			GLMisc.SetActive(uiObj_env, in_enable: true);
			GLMisc.SetActive(uiObj_recLevel, in_enable: true);
			uiTran_btnQuickAdjust.localPosition = BTN_ADJUST_ORI;
			uiTran_btnFight.localPosition = BTN_FIGHT_ORI;
			uIController.Switch(0);
			uiLabel_level.text = baseData.GetRecommendPlayerLevel.ToString();
			GLMisc.SetActive(de_toggleSwitch.gameObject, !limited);
			_currType = PanelType.Main;
			RefreshDungeonEnv(baseData);
		}
		else
		{
			uIController.Switch(0);
			_currType = PanelType.TeamSetting;
			GLMisc.SetActive(uiTran_btnFight, in_enable: false);
			GLMisc.SetActive(uiTran_btnQuickAdjust, in_enable: true);
			GLMisc.SetActive(uiObj_btnAutoInner, in_enable: true);
			GLMisc.SetActive(uiObj_weak, in_enable: false);
			GLMisc.SetActive(uiObj_env, in_enable: false);
			GLMisc.SetActive(uiObj_recLevel, in_enable: false);
			uiTran_btnQuickAdjust.localPosition = BTN_MIDDLE;
			RefreshDungeonEnv(null);
		}
		ShowTestDungeonBtn();
		SetElementCheckPos(show: true);
	}

	private void CallBack_RefreshDungeonInfo(GameData_Dungeon baseData, GameData_DungeonDramaActivity dungeonData, bool limited)
	{
		if (baseData != null && dungeonData != null)
		{
			GLMisc.SetActive(uiTran_btnFight, in_enable: true);
			GLMisc.SetActive(uiTran_btnQuickAdjust, in_enable: true);
			GLMisc.SetActive(uiObj_btnAutoInner, in_enable: true);
			GLMisc.SetActive(uiObj_weak, in_enable: true);
			GLMisc.SetActive(uiObj_env, in_enable: true);
			GLMisc.SetActive(uiObj_recLevel, in_enable: true);
			uiTran_btnQuickAdjust.localPosition = BTN_ADJUST_ORI;
			uiTran_btnFight.localPosition = BTN_FIGHT_ORI;
			uIController.Switch(0);
			uiLabel_level.text = baseData.GetRecommendPlayerLevel.ToString();
			GLMisc.SetActive(de_toggleSwitch.gameObject, !limited);
			_currType = PanelType.Main;
			RefreshDungeonEnv(baseData);
		}
		else
		{
			uIController.Switch(0);
			_currType = PanelType.TeamSetting;
			GLMisc.SetActive(uiTran_btnFight, in_enable: false);
			GLMisc.SetActive(uiTran_btnQuickAdjust, in_enable: true);
			GLMisc.SetActive(uiObj_btnAutoInner, in_enable: true);
			GLMisc.SetActive(uiObj_weak, in_enable: false);
			GLMisc.SetActive(uiObj_env, in_enable: false);
			GLMisc.SetActive(uiObj_recLevel, in_enable: false);
			uiTran_btnQuickAdjust.localPosition = BTN_MIDDLE;
			RefreshDungeonEnv(null);
		}
		ShowTestDungeonBtn();
		SetElementCheckPos(show: true);
	}

	private void CallBack_RefreshDungeonInfo(GameData_Dungeon baseData, bool limited)
	{
		if (baseData != null)
		{
			GLMisc.SetActive(uiTran_btnFight, in_enable: true);
			GLMisc.SetActive(uiTran_btnQuickAdjust, in_enable: true);
			GLMisc.SetActive(uiObj_btnAutoInner, in_enable: true);
			GLMisc.SetActive(uiObj_weak, in_enable: true);
			GLMisc.SetActive(uiObj_env, in_enable: true);
			GLMisc.SetActive(uiObj_recLevel, in_enable: true);
			uiTran_btnQuickAdjust.localPosition = BTN_ADJUST_ORI;
			uiTran_btnFight.localPosition = BTN_FIGHT_ORI;
			uIController.Switch(0);
			uiLabel_level.text = baseData.GetRecommendPlayerLevel.ToString();
			GLMisc.SetActive(de_toggleSwitch.gameObject, !limited);
			RefreshDungeonEnv(baseData);
		}
		else
		{
			uIController.Switch(0);
			GLMisc.SetActive(uiTran_btnFight, in_enable: false);
			GLMisc.SetActive(uiTran_btnQuickAdjust, in_enable: true);
			GLMisc.SetActive(uiObj_btnAutoInner, in_enable: true);
			GLMisc.SetActive(uiObj_weak, in_enable: false);
			GLMisc.SetActive(uiObj_env, in_enable: false);
			GLMisc.SetActive(uiObj_recLevel, in_enable: false);
			uiTran_btnQuickAdjust.localPosition = BTN_MIDDLE;
			RefreshDungeonEnv(null);
		}
		SetElementCheckPos(show: true);
	}

	private void CallBack_RefreshDungeonInfo(GameData_Dungeon baseData, ProtoData_BountyEvent protoData, bool limited)
	{
		if (baseData != null)
		{
			GLMisc.SetActive(uiTran_btnFight, in_enable: true);
			GLMisc.SetActive(uiTran_btnQuickAdjust, in_enable: true);
			GLMisc.SetActive(uiObj_btnAutoInner, in_enable: true);
			GLMisc.SetActive(uiObj_weak, in_enable: true);
			GLMisc.SetActive(uiObj_env, in_enable: true);
			GLMisc.SetActive(uiObj_recLevel, in_enable: true);
			uiTran_btnQuickAdjust.localPosition = BTN_ADJUST_ORI;
			uiTran_btnFight.localPosition = BTN_FIGHT_ORI;
			uIController.Switch(0);
			if (protoData != null)
			{
				GameData_WantedDungeon data = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(protoData.wantedId);
				if (data != null)
				{
					int level = Singleton<PlayerManager>.Get().Master.Level;
					GameData_WantedDifficultyReward wantedDifficultyReward = DataMisc.GetWantedDifficultyReward(data.OutputType, level);
					if (wantedDifficultyReward != null)
					{
						int wantedDifficultyGradeLevel = DataMisc.GetWantedDifficultyGradeLevel(wantedDifficultyReward, protoData.grade);
						GLMisc.SetText(uiLabel_level, wantedDifficultyGradeLevel.ToString());
					}
				}
			}
			GLMisc.SetActive(de_toggleSwitch.gameObject, !limited);
			RefreshBountyEventEnv(protoData);
		}
		else
		{
			uIController.Switch(0);
			GLMisc.SetActive(uiTran_btnFight, in_enable: false);
			GLMisc.SetActive(uiTran_btnQuickAdjust, in_enable: true);
			GLMisc.SetActive(uiObj_btnAutoInner, in_enable: true);
			GLMisc.SetActive(uiObj_weak, in_enable: false);
			GLMisc.SetActive(uiObj_env, in_enable: false);
			GLMisc.SetActive(uiObj_recLevel, in_enable: false);
			uiTran_btnQuickAdjust.localPosition = BTN_MIDDLE;
			RefreshBountyEventEnv(null);
		}
		SetElementCheckPos(show: true);
	}

	private void CallBack_RefreshDungeonInfo(GameData_Rogue baseData)
	{
		if (baseData != null)
		{
			_currType = PanelType.Rogue;
			GLMisc.SetActive(uiTran_btnFight, in_enable: true);
			GLMisc.SetActive(uiTran_btnQuickAdjust, in_enable: false);
			GLMisc.SetActive(uiObj_btnAutoInner, in_enable: false);
			GLMisc.SetActive(uiObj_weak, in_enable: true);
			GLMisc.SetActive(uiObj_env, in_enable: true);
			GLMisc.SetActive(uiObj_recLevel, in_enable: true);
			uiTran_btnFight.localPosition = BTN_MIDDLE;
			uIController.Switch(0);
			uiLabel_level.text = baseData.SuggestLevel.ToString();
			GLMisc.SetActive(de_toggleSwitch.gameObject, in_enable: false);
			RefreshDungeonEnv(null);
		}
		else
		{
			uIController.Switch(0);
			GLMisc.SetActive(uiTran_btnFight, in_enable: false);
			GLMisc.SetActive(uiTran_btnQuickAdjust, in_enable: false);
			GLMisc.SetActive(uiObj_btnAutoInner, in_enable: false);
			GLMisc.SetActive(uiObj_weak, in_enable: false);
			GLMisc.SetActive(uiObj_env, in_enable: false);
			GLMisc.SetActive(uiObj_recLevel, in_enable: false);
			RefreshDungeonEnv(null);
		}
		SetElementCheckPos(show: true);
	}

	private void CallBack_RefreshDungeonInfo(GameData_AbyssStage abyssStage)
	{
		if (abyssStage != null)
		{
			_currType = PanelType.Abyss;
			GLMisc.SetActive(uiTran_btnFight, in_enable: true);
			GLMisc.SetActive(uiTran_btnQuickAdjust, in_enable: false);
			GLMisc.SetActive(uiObj_btnAutoInner, in_enable: false);
			GLMisc.SetActive(uiObj_weak, in_enable: true);
			GLMisc.SetActive(uiObj_env, in_enable: true);
			GLMisc.SetActive(uiObj_recLevel, in_enable: false);
			uiTran_btnFight.localPosition = BTN_MIDDLE;
			if (Singleton<AbyssManager>.Get().AbyssSeasonData != null)
			{
				GLMisc.SetText(label_effectName, GLMisc.StringText("UI_AbyssText13", Singleton<AbyssManager>.Get().AbyssSeasonData.EffectName));
			}
			else
			{
				GLMisc.SetText(label_effectName, "");
			}
			uIController.Switch(1);
			GLMisc.SetActive(de_toggleSwitch.gameObject, in_enable: false);
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(abyssStage.DungeonId);
			RefreshDungeonEnv(data);
		}
		else
		{
			uIController.Switch(0);
			GLMisc.SetActive(uiTran_btnFight, in_enable: false);
			GLMisc.SetActive(uiTran_btnQuickAdjust, in_enable: false);
			GLMisc.SetActive(uiObj_btnAutoInner, in_enable: false);
			GLMisc.SetActive(uiObj_weak, in_enable: false);
			GLMisc.SetActive(uiObj_env, in_enable: false);
			GLMisc.SetActive(uiObj_recLevel, in_enable: false);
			RefreshDungeonEnv(null);
		}
		SetElementCheckPos(show: false);
	}

	private void CallBack_RefreshDungeonInfo(GameData_RotationDungeon rotationDungeon)
	{
		if (rotationDungeon != null)
		{
			_currType = PanelType.Rotation;
			GLMisc.SetActive(uiTran_btnFight, in_enable: true);
			GLMisc.SetActive(uiTran_btnQuickAdjust, in_enable: false);
			GLMisc.SetActive(uiObj_btnAutoInner, in_enable: false);
			GLMisc.SetActive(uiObj_weak, in_enable: true);
			GLMisc.SetActive(uiObj_env, in_enable: true);
			GLMisc.SetActive(uiObj_recLevel, in_enable: true);
			uiTran_btnQuickAdjust.localPosition = BTN_ADJUST_ORI;
			uiTran_btnFight.localPosition = BTN_FIGHT_ORI;
			uIController.Switch(0);
			uiLabel_level.text = rotationDungeon.Level.ToString();
			GLMisc.SetActive(de_toggleSwitch.gameObject, in_enable: false);
			int dungeonId = rotationDungeon.GetDungeonId(0);
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonId);
			RefreshDungeonEnv(data);
		}
		else
		{
			uIController.Switch(0);
			GLMisc.SetActive(uiTran_btnFight, in_enable: false);
			GLMisc.SetActive(uiTran_btnQuickAdjust, in_enable: true);
			GLMisc.SetActive(uiObj_btnAutoInner, in_enable: true);
			GLMisc.SetActive(uiObj_weak, in_enable: false);
			GLMisc.SetActive(uiObj_env, in_enable: false);
			GLMisc.SetActive(uiObj_recLevel, in_enable: false);
			uiTran_btnQuickAdjust.localPosition = BTN_MIDDLE;
			RefreshDungeonEnv(null);
		}
		SetElementCheckPos(show: false);
	}

	private void CallBack_RefreshSwitch(int seat)
	{
		de_toggleSwitch.SwitchTo(seat - 1);
	}

	private void CallBack_RefreshTeam(CompTeammateData[] arrCompData, List<int> listWeak, bool reach, bool adapted, bool auto)
	{
		_refreshAction = () =>
		{
			uiTouch_team.RefreshTeam(arrCompData, listWeak);
			List<int> list = new List<int>();
			for (int i = 0; i < arrCompData.Length; i++)
			{
				int num = i;
				int result = 0;
				if (num < arrCompData.Length && arrCompData[num].buddy != null && int.TryParse(arrCompData[num].buddy.ElementType, out result))
				{
					list.Add(result);
				}
				bool adapted2 = false;
				if (arrCompData[i].Valid() && listWeak != null)
				{
					for (int j = 0; j < listWeak.Count; j++)
					{
						if (result == listWeak.get_Item(j))
						{
							adapted2 = true;
							break;
						}
					}
				}
				uiCtrl_teamAdjust.RefreshTeamMate(num, arrCompData[num], adapted2);
			}
			if (_currType == PanelType.Rogue)
			{
				bool flag = true;
				CompTeammateData[] array = arrCompData;
				foreach (CompTeammateData compTeammateData in array)
				{
					if (compTeammateData.Valid())
					{
						flag = false;
					}
				}
				GLMisc.SetActive(uiTran_btnFight, !flag);
			}
			if (reach)
			{
				uiLabel_level.color = CommonColor.C_BLACK;
			}
			else
			{
				uiLabel_level.color = CommonColor.C_FF0000;
			}
			NeedFulfill = 0;
			HaveFulfill = 0;
			if (listWeak != null && listWeak.Count > 0)
			{
				NeedFulfill = listWeak.Count;
				uiSprite_weakBg.width = WEAK_WIDTH_START + listWeak.Count * WEAK_WIDTH_INTERVAL;
				GLMisc.SetActive(uiObj_noWeak, in_enable: false);
				for (int l = 0; l < arrScript_weakAnim.Length; l++)
				{
					if (l < listWeak.Count)
					{
						GLMisc.SetActive(arrScript_weakAnim[l].gameObject, in_enable: true);
						bool flag2 = list.Contains(listWeak.get_Item(l));
						if (flag2)
						{
							HaveFulfill++;
							list.Remove(listWeak.get_Item(l));
						}
						arrScript_weakAnim[l].Refresh(listWeak.get_Item(l), flag2);
					}
					else
					{
						GLMisc.SetActive(arrScript_weakAnim[l].gameObject, in_enable: false);
					}
				}
			}
			else
			{
				uiSprite_weakBg.width = WEAK_WIDTH_START + WEAK_WIDTH_INTERVAL;
				GLMisc.SetActive(uiObj_noWeak, in_enable: true);
				for (int m = 0; m < arrScript_weakAnim.Length; m++)
				{
					GLMisc.SetActive(arrScript_weakAnim[m].gameObject, in_enable: false);
				}
			}
			if (NeedFulfill == 0 || HaveFulfill == 0)
			{
				GLMisc.SetActive(uiObj_weakFull, in_enable: false);
				GLMisc.SetActive(uiObj_weakNone, in_enable: true);
				GLMisc.SetActive(uiObj_tip, NeedFulfill > 0 && HaveFulfill < NeedFulfill);
				for (int n = 0; n < arrScript_weakAnim.Length; n++)
				{
					if (n < listWeak.Count)
					{
						arrScript_weakAnim[n].Active(allActive: false);
					}
				}
			}
			else if (HaveFulfill == NeedFulfill)
			{
				GLMisc.SetActive(uiObj_weakFull, in_enable: true);
				GLMisc.SetActive(uiObj_weakNone, in_enable: false);
				GLMisc.SetActive(uiObj_tip, in_enable: false);
				for (int num2 = 0; num2 < arrScript_weakAnim.Length; num2++)
				{
					if (num2 < listWeak.Count)
					{
						arrScript_weakAnim[num2].Active(allActive: true);
					}
				}
			}
			else
			{
				GLMisc.SetActive(uiObj_weakFull, in_enable: false);
				GLMisc.SetActive(uiObj_weakNone, in_enable: true);
				GLMisc.SetActive(uiObj_tip, in_enable: true);
				for (int num3 = 0; num3 < arrScript_weakAnim.Length; num3++)
				{
					if (num3 < listWeak.Count)
					{
						arrScript_weakAnim[num3].Active(allActive: false);
					}
				}
			}
		};
		if (auto)
		{
			PlayAnim("UI_Team_Formation", 1);
		}
		else
		{
			Anim_AutoAdjust();
		}
	}

	private void CallBack_SwipeTeam(ESwipeDir dir, int index)
	{
		if (GLMisc.GetActive(uiObj_pagePreview))
		{
			Vector3 pos = ((dir == ESwipeDir.Left) ? PREVIEW_TEAM_TWEEN_LEFT : PREVIEW_TEAM_TWEEN_RIGHT);
			Vector3 stPos = ((dir == ESwipeDir.Left) ? PREVIEW_TEAM_TWEEN_RIGHT : PREVIEW_TEAM_TWEEN_LEFT);
			TweenPosition tweenPosition = TweenPosition.Begin(uiObj_TeamNode, 0.2f, pos);
			TweenAlpha.Begin(uiObj_TeamNode, 0.2f, 0f);
			tweenPosition.SetOnFinished(() =>
			{
				uiObj_TeamNode.transform.localPosition = stPos;
				TweenPosition.Begin(uiObj_TeamNode, 0.2f, PREVIEW_TEAM_TWEEN_END);
				TweenAlpha.Begin(uiObj_TeamNode, 0.2f, 1f);
				_ctrl_team.RP_ChangeTeam(index);
			});
		}
		else if (GLMisc.GetActive(uiObj_pageAdjust))
		{
			Vector3 pos2 = ((dir == ESwipeDir.Left) ? ADJUST_TEAM_TWEEN_LEFT : ADJUST_TEAM_TWEEN_RIGHT);
			Vector3 stPos2 = ((dir == ESwipeDir.Left) ? ADJUST_TEAM_TWEEN_RIGHT : ADJUST_TEAM_TWEEN_LEFT);
			TweenPosition tweenPosition2 = TweenPosition.Begin(uiCtrl_teamAdjust.gameObject, 0.2f, pos2);
			TweenAlpha.Begin(uiCtrl_teamAdjust.gameObject, 0.2f, 0f);
			tweenPosition2.SetOnFinished(() =>
			{
				uiCtrl_teamAdjust.gameObject.transform.localPosition = stPos2;
				TweenPosition.Begin(uiCtrl_teamAdjust.gameObject, 0.2f, ADJUST_TEAM_TWEEN_END);
				TweenAlpha.Begin(uiCtrl_teamAdjust.gameObject, 0.2f, 1f);
				_ctrl_team.RP_ChangeTeam(index);
			});
		}
	}

	private void CallBack_RefreshSelectList(List<Buddy> buddys, List<int> listLock, List<int> listUsed, bool show)
	{
		uiCtrl_teammateList.RefreshData(buddys, listLock, listUsed);
		if (show)
		{
			uiCtrl_teammateList.ShowComponent();
		}
		else
		{
			uiCtrl_teammateList.HideComponent();
		}
	}

	private void CallBack_RefreshInTeam(Buddy[] standings)
	{
		uiCtrl_teammateList.InTeam(standings);
	}

	private void CallBack_RefreshReplace(bool replace)
	{
		uiCtrl_teamAdjust.ShowReplace(replace);
	}

	private void CallBack_RefreshSelect(Buddy select)
	{
		uiCtrl_teammateList.Select(select);
	}

	private void CallBack_OpenAdjustPage(bool direct, bool hideSwitch)
	{
		_direct = direct;
		ShowPreview(enabled: false, hideSwitch);
	}

	private void CallBack_RefreshAdjustTeam(CompTeammateData[] compData, List<int> listWeak)
	{
		for (int i = 0; i < compData.Length; i++)
		{
			bool adapted = false;
			if (compData[i].Valid() && listWeak != null)
			{
				for (int j = 0; j < listWeak.Count; j++)
				{
					if (compData[i].buddy.ElementType.ToInt() == listWeak.get_Item(j))
					{
						adapted = true;
						break;
					}
				}
			}
			uiCtrl_teamAdjust.RefreshTeamMate(i, compData[i], adapted);
		}
		uiCtrl_teamAdjust.ShowReplace(enabled: false);
	}

	private void CallBack_BackPage()
	{
		if (_direct)
		{
			closeMe();
		}
		else
		{
			ShowPreview(enabled: true, !GLMisc.GetActive(de_toggleSwitch.gameObject));
		}
	}

	private void CallBack_HideSwitchToggle(bool isHide)
	{
		GLMisc.SetActive(de_toggleSwitch.gameObject, !isHide);
	}

	private void ShowPreview(bool enabled, bool hideSwitch)
	{
		GLMisc.SetActive(uiObj_pagePreview, enabled);
		GLMisc.SetActive(uiObj_pageAdjust, !enabled);
		if (!enabled)
		{
			SSReport.ssReportDungeon.viewTeamAdjust = true;
		}
		if (hideSwitch)
		{
			GLMisc.SetActive(de_toggleSwitch.gameObject, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(de_toggleSwitch.gameObject, in_enable: true);
		}
		if (enabled)
		{
			SetAnimState("Adjust", val: false);
			uiCtrl_teammateList.HideComponent();
		}
		else
		{
			SetAnimState("Adjust", val: true);
		}
	}

	private void RefreshDungeonEnv(GameData_Dungeon dungeonData)
	{
		if (dungeonData != null)
		{
			string[] array = dungeonData.startBuffGroupPlayer.Split('|');
			string[] array2 = dungeonData.startBuffGroupMonster.Split('|');
			List<int> list = new List<int>();
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					int.TryParse(array[i], out var result);
					list.Add(result);
				}
			}
			for (int j = 0; j < array2.Length; j++)
			{
				if (!string.IsNullOrEmpty(array2[j]))
				{
					int.TryParse(array2[j], out var result2);
					list.Add(result2);
				}
			}
			for (int k = 0; k < arrSprite_buff.Length; k++)
			{
				arrSprite_buff[k].sprite2D = null;
			}
			int num = 0;
			for (int l = 0; l < list.Count; l++)
			{
				GameData_BuffGroupEx data = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(l));
				if (data != null && !string.IsNullOrEmpty(data.groupEffect) && num < arrSprite_buff.Length)
				{
					arrSprite_buff[num].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Buff.GetSprite(data.icon);
					num++;
				}
			}
		}
		else
		{
			for (int m = 0; m < arrSprite_buff.Length; m++)
			{
				arrSprite_buff[m].sprite2D = null;
			}
		}
	}

	private void RefreshBountyEventEnv(ProtoData_BountyEvent protoData)
	{
		if (protoData != null)
		{
			List<int> list = new List<int>();
			int[] traits = protoData.traits;
			for (int i = 0; i < traits.Length; i++)
			{
				GameData_WantedTraits data = Singleton<DataHub>.Get().GetData<GameData_WantedTraits>(traits[i]);
				if (data != null)
				{
					string[] array = data.StartBuffGroup.Split('|');
					for (int j = 0; j < array.Length; j++)
					{
						int.TryParse(array[j], out var result);
						list.Add(result);
					}
				}
			}
			for (int k = 0; k < arrSprite_buff.Length; k++)
			{
				arrSprite_buff[k].sprite2D = null;
			}
			int num = 0;
			for (int l = 0; l < list.Count; l++)
			{
				GameData_BuffGroupEx data2 = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(l));
				if (data2 != null && !string.IsNullOrEmpty(data2.groupEffect) && num < arrSprite_buff.Length)
				{
					arrSprite_buff[num].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Buff.GetSprite(data2.icon);
					num++;
				}
			}
		}
		else
		{
			for (int m = 0; m < arrSprite_buff.Length; m++)
			{
				arrSprite_buff[m].sprite2D = null;
			}
		}
	}

	private void SetElementCheckPos(bool show)
	{
		if (show)
		{
			GLMisc.SetActive(uiTrans_elementCheck.gameObject, in_enable: true);
			if (GLMisc.GetActive(uiObj_recLevel))
			{
				uiTrans_elementCheck.localPosition = ELEMENT_POS_WITH_RECOMAND_LEVEL;
			}
			else
			{
				uiTrans_elementCheck.localPosition = ELEMENT_POS_WITHOUT_RECOMAND_LEVEL;
			}
		}
		else
		{
			GLMisc.SetActive(uiTrans_elementCheck.gameObject, in_enable: false);
		}
	}

	private void ShowTestDungeonBtn()
	{
	}
}
