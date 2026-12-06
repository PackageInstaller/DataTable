using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_ActivityBossSup : UIBase
{
	private static readonly string _ACTIVITY_BOSS_FOLD = "ActivityBoss";

	private static readonly float _X_BUTTON_SWEEP = -145f;

	private static readonly float _X_BUTTON_FIGHT = 149.6f;

	private static readonly int CELL_WIDTH = 160;

	private static readonly int CELL_START = -30;

	[Header("背景")]
	public UITexture texture_bg;

	public UITexture texture_boss;

	public UITexture texture_bottomRight;

	public UITexture texture_bottomLeft;

	public UITexture texture_topRight;

	public UITexture texture_topLeft;

	[Header("剩余时间")]
	public UILabel uiLabel_rest;

	[Header("弱点")]
	public Transform trans_weakNode;

	public UI2DSprite sprite_weakBg;

	public UI2DSprite[] sprites_weakList = new UI2DSprite[4];

	public UIGrid grid_weak;

	[Header("关卡列表")]
	public UIPanel uiPanel_list;

	public UIGrid uiGrid_dungeon;

	public UINode_ActBossSelect uiNode_select;

	[Header("关卡奖励")]
	public GameObject uiObj_reward;

	public UIGrid grid_reward;

	public GameObject uiObj_score;

	public UILabel uiLabel_historyScore;

	[Header("快速作战")]
	public GameObject uiObj_bottom;

	public Transform trans_btnSweep;

	public Transform trans_btnFight;

	public GameObject uiObj_btnSweepActive;

	public GameObject uiObj_btnSweepInactive;

	[Header("未解锁")]
	public Transform trans_lockNode;

	public UILabel label_lockStr;

	[Header("消耗")]
	public UILabel uiLabel_cost;

	[Header("关卡环境")]
	public GameObject uiObj_env;

	public UILabel uiLabel_env;

	[Header("推荐等级")]
	public UILabel uiLabel_recommnedLevel;

	[Header("红点")]
	public Transform trans_taskRed;

	private List<UINode_ActBossSelect> _listSelect = new List<UINode_ActBossSelect>();

	private Ctrl_ActivityBossSup _ctrl;

	private UIComponent_DailyBossItem _currSelectItem;

	private long _deadlineTotal;

	private int _historyScore = -1;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Boss_RefreshDeadline>(CallBack_RefreshDeadline);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Boss_RefreshDungeonEnv>(CallBack_RefreshDungeonEnv);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Boss_RefreshCurrentDungeon>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Boss_RefreshDungeonList>(CallBack_RefreshDungeonList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Boss_RefreshDungeonSelect>(CallBack_RefreshSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Boss_RefreshDungeonTickets>(CallBack_RefreshCost);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_ActivityCharacterSup_DailyTaskRed>(CallBack_RefreshTaskRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_ActivityCharacterSup_AchievementRed>(CallBack_RefreshTaskRed);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityBossSup>();
		_deadlineTotal = 0L;
		_historyScore = -1;
		GLMisc.SetActive(uiObj_reward, in_enable: false);
		GLMisc.SetActive(uiObj_score, in_enable: false);
		GLMisc.SetActive(trans_btnSweep.gameObject, in_enable: false);
		GLMisc.SetActive(trans_btnFight.gameObject, in_enable: false);
		GLMisc.SetActive(uiLabel_cost.gameObject, in_enable: false);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_DaiBi_BossFight", PrefabName);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
		CallBack_RefreshTaskRed();
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		RefreshCountDown();
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		_ctrl.RP_BackRefreshUI();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Boss_RefreshDeadline>(CallBack_RefreshDeadline);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Boss_RefreshDungeonEnv>(CallBack_RefreshDungeonEnv);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Boss_RefreshCurrentDungeon>(CallBack_RefreshDungeonInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Boss_RefreshDungeonList>(CallBack_RefreshDungeonList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Boss_RefreshDungeonSelect>(CallBack_RefreshSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Boss_RefreshDungeonTickets>(CallBack_RefreshCost);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_ActivityCharacterSup_DailyTaskRed>(CallBack_RefreshTaskRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_ActivityCharacterSup_AchievementRed>(CallBack_RefreshTaskRed);
		for (int i = 0; i < _listSelect.Count; i++)
		{
			UnityEngine.Object.Destroy(_listSelect.get_Item(i).gameObject);
		}
		_listSelect.Clear();
	}

	public void CB_ClickBossDetails()
	{
		_ctrl.RP_OpenBossDetails();
	}

	public void CB_ClickEnterBtn()
	{
		_ctrl.RP_TryEnterBoss();
	}

	public void CB_ClickSweepBtn()
	{
		_ctrl.RP_SweepOverBoss();
	}

	public void CB_CheckEnv()
	{
		_ctrl.RP_Env();
	}

	public void CB_CheckRank()
	{
		_ctrl.RP_Rank();
	}

	public void CB_GotoShop()
	{
		_ctrl.RP_Shop();
	}

	public void CB_GotoTask()
	{
		_ctrl.RP_Task();
	}

	private void CallBack_OpenAnimEnd()
	{
		PlayAnim("UI_DailyBossEntrance_Loop", 1);
	}

	private void CallBack_RefreshDeadline(long deadlineTotal)
	{
		_deadlineTotal = deadlineTotal;
		RefreshCountDown();
	}

	private void CallBack_RefreshDungeonEnv(GameData_ActivityBossChallenge seasonData)
	{
		if (seasonData != null)
		{
			uiLabel_env.text = string.Format(Localization.Get("UI_AbyssText13"), seasonData.seasonEffectName);
		}
	}

	private void CallBack_RefreshDungeonInfo(GameData_DungeonGeneralActivity dungeonActData)
	{
		if (dungeonActData == null)
		{
			return;
		}
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonActData.ID);
		if (data != null)
		{
			string in_folder = $"{_ACTIVITY_BOSS_FOLD}/{dungeonActData.activityId}";
			GLMisc.SetUITexture(texture_bg, GLMisc.LoadUITexture("BossBg", in_folder));
			GLMisc.SetUITexture(texture_boss, GLMisc.LoadUITexture("BossColor", in_folder));
			GLMisc.SetUITexture(texture_bottomLeft, GLMisc.LoadUITexture("BottomLeft", in_folder));
			GLMisc.SetUITexture(texture_bottomRight, GLMisc.LoadUITexture("BottomRight", in_folder));
			GLMisc.SetUITexture(texture_topLeft, GLMisc.LoadUITexture("TopLeft", in_folder));
			GLMisc.SetUITexture(texture_topRight, GLMisc.LoadUITexture("TopRight", in_folder));
			if (!Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonActData.preDungeon))
			{
				GLMisc.SetActive(uiObj_bottom, in_enable: false);
				GLMisc.SetActive(trans_lockNode, in_enable: true);
				GLMisc.SetText(label_lockStr, GLMisc.StringText("UI_DailyBossText7"));
			}
			else
			{
				GLMisc.SetActive(uiObj_bottom, in_enable: true);
				GLMisc.SetActive(trans_lockNode, in_enable: false);
			}
			RefreshReward(dungeonActData, data);
			RefreshBossWeak(data);
			RefreshDungeonLevel(data);
			RefreshSweepButton(data);
		}
	}

	private void CallBack_RefreshDungeonList(List<GameData_DungeonGeneralActivity> listDungeonActData, int index)
	{
		if (listDungeonActData == null || listDungeonActData.Count == 0)
		{
			return;
		}
		if (_listSelect.Count < listDungeonActData.Count)
		{
			for (int i = 0; i < listDungeonActData.Count; i++)
			{
				if (i < _listSelect.Count)
				{
					UINode_ActBossSelect uINode_ActBossSelect = _listSelect.get_Item(i);
					uINode_ActBossSelect.RefreshData(listDungeonActData.get_Item(i), i, i == index);
					GLMisc.SetActive(uINode_ActBossSelect.gameObject, in_enable: true);
				}
				else
				{
					UINode_ActBossSelect uINode_ActBossSelect2 = UnityEngine.Object.Instantiate(uiNode_select, uiGrid_dungeon.transform);
					uINode_ActBossSelect2.RefreshData(listDungeonActData.get_Item(i), i, i == index);
					GLMisc.SetActive(uINode_ActBossSelect2.gameObject, in_enable: true);
					_listSelect.Add(uINode_ActBossSelect2);
				}
			}
		}
		else
		{
			for (int j = 0; j < _listSelect.Count; j++)
			{
				UINode_ActBossSelect uINode_ActBossSelect3 = _listSelect.get_Item(j);
				if (j < listDungeonActData.Count)
				{
					uINode_ActBossSelect3.RefreshData(listDungeonActData.get_Item(j), j, j == index);
					GLMisc.SetActive(uINode_ActBossSelect3.gameObject, in_enable: true);
				}
				else
				{
					GLMisc.SetActive(uINode_ActBossSelect3.gameObject, in_enable: false);
				}
			}
		}
		uiGrid_dungeon.Reposition();
		int num = 0;
		for (int num2 = listDungeonActData.Count - 1; num2 >= 0; num2--)
		{
			if (Singleton<DungeonDataManager>.Get().IsDungeonPassed(listDungeonActData.get_Item(num2).ID))
			{
				num = num2;
				break;
			}
		}
		if (num < _listSelect.Count)
		{
			Vector3 localPosition = uiPanel_list.transform.localPosition;
			localPosition.x = num * -CELL_WIDTH + CELL_START;
			localPosition.x = Mathf.Min(localPosition.x, CELL_START);
			localPosition.x = Mathf.Max(localPosition.x, (float)((_listSelect.Count - 1) * -CELL_WIDTH + CELL_START) + (uiPanel_list.width - (float)CELL_WIDTH));
			SpringPanel.Begin(uiPanel_list.gameObject, localPosition, 8f);
		}
	}

	private void CallBack_RefreshSelect(int index)
	{
		if (_listSelect != null)
		{
			for (int i = 0; i < _listSelect.Count; i++)
			{
				_listSelect.get_Item(i).RefreshSelect(i == index);
			}
		}
	}

	private void CallBack_RefreshCost(int tickets, int max)
	{
		uiLabel_cost.text = string.Format("{0}/{1}", string.Format(Localization.Get("UI_DaiBi_TicketCount"), tickets), max);
	}

	private void CallBack_RefreshTaskRed()
	{
		bool active = Singleton<RedManager>.Get().CheckActivityCharacterDailyTaskRed() || Singleton<RedManager>.Get().CheckActivityCharacterAchievementAllRed();
		GLMisc.SetRedPoint(trans_taskRed, active);
	}

	private void RefreshReward(GameData_DungeonGeneralActivity dataDungeon, GameData_Dungeon baseData)
	{
		if (baseData == null)
		{
			return;
		}
		if (baseData.subType == 21)
		{
			GLMisc.SetActive(uiObj_reward, in_enable: false);
			GLMisc.SetActive(uiObj_score, in_enable: true);
			GLMisc.SetActive(trans_btnSweep.gameObject, in_enable: false);
			GLMisc.SetActive(trans_btnFight.gameObject, in_enable: true);
			GLMisc.SetActive(uiLabel_cost.gameObject, in_enable: false);
			GLMisc.SetLocalX(trans_btnFight, 0f);
			if (_historyScore != -1)
			{
				return;
			}
			string url = Proto_CharacterActivity_Boss_History.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_CharacterActivity_Boss_History proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1 && proto.DATA != null)
				{
					_historyScore = proto.DATA.score;
					GLMisc.SetText(uiLabel_historyScore, GLMisc.StringText("UI_AbyssDungeonResultText12", _historyScore.ToString()));
				}
				else
				{
					Debug.LogError("Response error: " + errorOrText);
				}
			}, dataDungeon.activityId, dataDungeon.ID);
			return;
		}
		GLMisc.SetActive(uiObj_reward, in_enable: true);
		GLMisc.SetActive(uiObj_score, in_enable: false);
		GLMisc.SetActive(trans_btnSweep.gameObject, in_enable: true);
		GLMisc.SetActive(trans_btnFight.gameObject, in_enable: true);
		GLMisc.SetActive(uiLabel_cost.gameObject, in_enable: true);
		GLMisc.SetLocalX(trans_btnSweep, _X_BUTTON_SWEEP);
		GLMisc.SetLocalX(trans_btnFight, _X_BUTTON_FIGHT);
		Transform transform = grid_reward.transform;
		GLMisc.HideAllChild(transform);
		GLMisc.ReleaseChildItems(transform);
		bool gained = Singleton<DungeonDataManager>.Get().IsDungeonPassed(dataDungeon.ID);
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(dataDungeon.firstRewardShow);
		for (int num = 0; num < list.Count; num++)
		{
			int x = list.get_Item(num).x;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data != null)
			{
				UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, transform);
				uIComponent.RefreshData(data, list.get_Item(num).y, () =>
				{
					CommonUI.ShowCommonItemTips(data);
				});
				uIComponent.RefreshFirst(isFirstType: true);
				uIComponent.RefreshGained(gained);
			}
		}
		List<VecInt2> list2 = GLMisc.ParseMultiVec2FromStr_noCache(dataDungeon.rewardShow);
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			int x2 = list2.get_Item(num2).x;
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(x2);
			if (data2 != null)
			{
				UIComponent_RewardItem uIComponent2 = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, transform);
				uIComponent2.RefreshData(data2, list2.get_Item(num2).y, () =>
				{
					CommonUI.ShowCommonItemTips(data2);
				});
				uIComponent2.RefreshFirst(isFirstType: false);
			}
		}
		grid_reward.Reposition();
	}

	private void RefreshBossWeak(GameData_Dungeon dungeonBase)
	{
		List<int> dungeonWeak = dungeonBase.DungeonWeak;
		int num = 0;
		GLMisc.HideAllChild(grid_weak.transform);
		for (int i = 0; i < sprites_weakList.Length; i++)
		{
			if (dungeonWeak.Contains(i + 1))
			{
				GLMisc.SetActive(sprites_weakList[i], in_enable: true);
				num++;
			}
			else
			{
				GLMisc.SetActive(sprites_weakList[i], in_enable: false);
			}
		}
		grid_weak.Reposition();
		sprite_weakBg.width = 211 + num * 75;
		GLMisc.SetActive(trans_weakNode, num != 0);
	}

	private void RefreshDungeonLevel(GameData_Dungeon dungeonData)
	{
		if (dungeonData != null)
		{
			uiLabel_recommnedLevel.text = dungeonData.GetRecommendPlayerLevel.ToString();
		}
	}

	private void RefreshCountDown()
	{
		long num = _deadlineTotal - Misc.GetServerTime_tsSec();
		if (num > 0)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(num);
			if (timeSpan.TotalHours > 24.0)
			{
				uiLabel_rest.text = string.Format(Localization.Get("UI_MaiQi_CountDown"), timeSpan.Days, timeSpan.Hours);
			}
			else
			{
				uiLabel_rest.text = string.Format(Localization.Get("UI_MaiQi_CountDown2"), timeSpan.Hours, timeSpan.Minutes);
			}
		}
		else
		{
			uiLabel_rest.text = Localization.Get("UI_Activity_End");
		}
	}

	private void RefreshSweepButton(GameData_Dungeon dungeonData)
	{
		if (dungeonData != null)
		{
			if (Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonData.ID))
			{
				GLMisc.SetActive(uiObj_btnSweepActive, in_enable: true);
				GLMisc.SetActive(uiObj_btnSweepInactive, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_btnSweepActive, in_enable: false);
				GLMisc.SetActive(uiObj_btnSweepInactive, in_enable: true);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_btnSweepActive, in_enable: false);
			GLMisc.SetActive(uiObj_btnSweepInactive, in_enable: true);
		}
	}
}
