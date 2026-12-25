using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MoziRoadUITask(string p1) : UITask(p1)
{
	public enum StartUIType
	{
		Default,
		Story,
		Boss
	}

	public static int s_moziActivityId = 28;

	public static int s_moziContentId = 1;

	public static MoziType m_type;

	private List<MoziRoadStoryLevelItemData> m_levelDatas = new List<MoziRoadStoryLevelItemData>();

	private MoziRoadMainUIController m_mainCtrl;

	private MoziRoadLevelInfoUIController m_levelInfoCtrl;

	private MoziRoadSelectSkillUIController m_selectSkillCtrl;

	private MoziRoadGotUnitUIController m_gotUnitCtrl;

	private PlayerCurrencyUIController m_playerCurrencyCtrl;

	private int m_storyLevelId;

	private int m_bossInfoId;

	private List<int> m_tempIntList = new List<int>();

	private List<int> m_selectSkills = new List<int>();

	private List<int> m_optionalSkills = new List<int>();

	private List<int> m_unlockedSkills = new List<int>();

	private List<int> m_optionalCores = new List<int>();

	private int[] m_slotIDs = new int[4];

	private const string s_paramStartUIType = "startUIType";

	private const string s_paramStoryLevelId = "storyLevelId";

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[5]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MoziRoadUILayer",
			m_attachPath = "./",
			m_ctrlName = "MoziRoadMainUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MoziRoadMainUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "MoziRoadLevelInfoUILayer",
			m_attachPath = "./",
			m_ctrlName = "MoziRoadLevelInfoUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MoziRoadLevelInfoUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "MoziRoadUILayer",
			m_attachPath = "./PlayerCurrency",
			m_ctrlName = "PlayerCurrencyUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "MoziRoadSelectSkillUILayer",
			m_attachPath = "./",
			m_ctrlName = "MoziRoadSelectSkillUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MoziRoadSelectSkillUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "MoziRoadGotUnitUILayer",
			m_attachPath = "./",
			m_ctrlName = "MoziRoadGotUnitUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MoziRoadGotUnitUIController")
		}
	};

	private static MoziRoadInfoData[] s_infoDatas = new MoziRoadInfoData[4]
	{
		new MoziRoadInfoData
		{
			m_contentId = 1,
			m_activity = 28,
			m_layerDesc = new LayerDesc[4]
			{
				new LayerDesc
				{
					m_layerName = "MoziRoadUILayer",
					m_layerResPath = ConstDefine.m_moziRoadResPath,
					m_isUILayer = true
				},
				new LayerDesc
				{
					m_layerName = "MoziRoadLevelInfoUILayer",
					m_layerResPath = ConstDefine.m_moziRoadLevelInfoResPath,
					m_isUILayer = true
				},
				new LayerDesc
				{
					m_layerName = "MoziRoadSelectSkillUILayer",
					m_layerResPath = ConstDefine.m_moziRoadSelectSkillResPath,
					m_isUILayer = true
				},
				new LayerDesc
				{
					m_layerName = "MoziRoadGotUnitUILayer",
					m_layerResPath = ConstDefine.m_moziRoadGotUnitResPath,
					m_isUILayer = true
				}
			}
		},
		new MoziRoadInfoData
		{
			m_contentId = 2,
			m_activity = 210903,
			m_layerDesc = new LayerDesc[4]
			{
				new LayerDesc
				{
					m_layerName = "MoziRoadUILayer",
					m_layerResPath = ConstDefine.m_xuanHaiYaoResPath,
					m_isUILayer = true
				},
				new LayerDesc
				{
					m_layerName = "MoziRoadLevelInfoUILayer",
					m_layerResPath = ConstDefine.m_xuanHaiYaoLevelInfoResPath,
					m_isUILayer = true
				},
				new LayerDesc
				{
					m_layerName = "MoziRoadSelectSkillUILayer",
					m_layerResPath = ConstDefine.m_xuanHaiYaoSelectSkillResPath,
					m_isUILayer = true
				},
				new LayerDesc
				{
					m_layerName = "MoziRoadGotUnitUILayer",
					m_layerResPath = ConstDefine.m_xuanHaiYaoGotUnitResPath,
					m_isUILayer = true
				}
			}
		},
		new MoziRoadInfoData
		{
			m_contentId = 3,
			m_activity = 221202,
			m_layerDesc = new LayerDesc[4]
			{
				new LayerDesc
				{
					m_layerName = "MoziRoadUILayer",
					m_layerResPath = ConstDefine.m_tianJingShaResPath,
					m_isUILayer = true
				},
				new LayerDesc
				{
					m_layerName = "MoziRoadLevelInfoUILayer",
					m_layerResPath = ConstDefine.m_tianJingShaLevelInfoResPath,
					m_isUILayer = true
				},
				new LayerDesc
				{
					m_layerName = "MoziRoadSelectSkillUILayer",
					m_layerResPath = ConstDefine.m_tianJingShaSelectSkillResPath,
					m_isUILayer = true
				},
				new LayerDesc
				{
					m_layerName = "MoziRoadGotUnitUILayer",
					m_layerResPath = ConstDefine.m_tianJingShaGotUnitResPath,
					m_isUILayer = true
				}
			}
		},
		new MoziRoadInfoData
		{
			m_contentId = 3,
			m_activity = 221202,
			m_layerDesc = new LayerDesc[4]
			{
				new LayerDesc
				{
					m_layerName = "MoziRoadUILayer",
					m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/YunNi_ABS/YunNiMainUIPrefab.prefab",
					m_isUILayer = true
				},
				new LayerDesc
				{
					m_layerName = "MoziRoadLevelInfoUILayer",
					m_layerResPath = ConstDefine.m_tianJingShaLevelInfoResPath,
					m_isUILayer = true
				},
				new LayerDesc
				{
					m_layerName = "MoziRoadSelectSkillUILayer",
					m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/YunNi_ABS/YunNiItemDescUIPrefab.prefab",
					m_isUILayer = true
				},
				new LayerDesc
				{
					m_layerName = "MoziRoadGotUnitUILayer",
					m_layerResPath = ConstDefine.m_tianJingShaGotUnitResPath,
					m_isUILayer = true
				}
			}
		}
	};

	private int selectCore
	{
		get
		{
			return m_slotIDs[0];
		}
		set
		{
			m_slotIDs[0] = value;
		}
	}

	protected override LayerDesc[] LayerDescArray => s_infoDatas[(int)(m_type - 1)].m_layerDesc;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void EnterMoziRoad(UIIntent p1, Action p2, StartUIType p3 = StartUIType.Default, int p4 = 0)
	{
		if (!InitMoziRoadInfo(p4))
		{
			return;
		}
		MoziRoadUtils.PlayOpenDialog(p1: true, (int num) =>
		{
			if (CommonUITask.Instance != null)
			{
				CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
				{
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				}, FadeStyle.Black, 0f, 0.5f);
				StartTask(p1, p3, 0, null, null, p4);
				if (p2 != null)
				{
					p2();
				}
			}
		});
	}

	public static MoziRoadUITask StartTask(UIIntent p1, StartUIType p2 = StartUIType.Default, int p3 = 0, Action p4 = null, Action<bool> p5 = null, int p6 = 0)
	{
		if (!InitMoziRoadInfo(p6))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(MoziRoadUITask).Name);
		uIIntentReturnable.SetParam("startUIType", (int)p2);
		uIIntentReturnable.SetParam("storyLevelId", p3);
		MoziRoadUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p4, p5) as MoziRoadUITask;
		if (obj == null)
		{
			Debug.LogError("MoziRoadUITask start failed!");
		}
		EquipSeparatorWrapper.SendEnterEquipSeparator(p6);
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseParam(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseParam(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseParam(p1 as UIIntentCustom);
		return base.OnNewIntent(p1, p2);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
		Dispose();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		AddLogicEventListener();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		RemoveLogicEventListener();
		base.UnregisterPlayerContextEvents();
	}

	private void AnalyseParam(UIIntentCustom p1)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic(ConfigDataLoader.Instance.GetConfigDataMoziContent(s_moziContentId).BGM);
		if (p1 == null)
		{
			Debug.Log("PlotChallengeUITask.AnalyseParam: param == null");
		}
		else
		{
			m_storyLevelId = p1.GetStructParam<int>("storyLevelId");
		}
	}

	private void AddLogicEventListener()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.MoziRoad_LevelComplete, OnStoryLevelComplete);
		Singleton<EventManager>.Instance._0024wob(EventID.MoziRoad_RefreshRedPoint, OnRefreshRedPoint);
	}

	private void RemoveLogicEventListener()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.MoziRoad_LevelComplete, OnStoryLevelComplete);
		Singleton<EventManager>.Instance._0024Yob(EventID.MoziRoad_RefreshRedPoint, OnRefreshRedPoint);
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as MoziRoadMainUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_rankBtn", OnRankBtnClick);
			m_mainCtrl.SetButtonClickListener("m_rankBtn2", OnRankBtnClick);
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnBackBtnClick);
			m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
			m_mainCtrl.SetButtonClickListener("m_missionBtn", OnMissionBtnClick);
			m_mainCtrl.SetButtonClickListener("m_rewardBtn", OnRewardBtnClick);
			m_mainCtrl.SetButtonClickListener("m_changeStoryBtn", OnChangeToStoryBtnClick);
			m_mainCtrl.SetButtonClickListener("m_changeChallengeBtn", OnChangeToChallengeBtnClick);
			m_mainCtrl.SetButtonClickListener("m_attackBtn", OnBossChallengeBtnClick);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", OnEquipSeparatorBtnClick);
			m_mainCtrl.ItemClickCallback = OnLevelItemClick;
			m_mainCtrl.ItemSelectCallback = OnLevelItemSelect;
			m_mainCtrl.SlotClickCallback = OnSlotClick;
		}
		m_levelInfoCtrl = m_uiCtrlArray[1] as MoziRoadLevelInfoUIController;
		if ((bool)m_levelInfoCtrl)
		{
			m_levelInfoCtrl.SetButtonClickListener("m_blackBGBtn", OnLevelInfoCloseBtnClick);
			m_levelInfoCtrl.EventOnAttackBtnClick = OnLevelInfoAttackBtnClick;
		}
		m_playerCurrencyCtrl = m_uiCtrlArray[2] as PlayerCurrencyUIController;
		if ((bool)m_playerCurrencyCtrl)
		{
			m_playerCurrencyCtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
			m_playerCurrencyCtrl.m_belongTask = this;
		}
		m_selectSkillCtrl = m_uiCtrlArray[3] as MoziRoadSelectSkillUIController;
		if ((bool)m_selectSkillCtrl)
		{
			m_selectSkillCtrl.EventOnCloseBtnClick = OnSelectSkillClose;
			m_selectSkillCtrl.EventOnChangeID = OnSlotIDChange;
		}
		m_gotUnitCtrl = m_uiCtrlArray[4] as MoziRoadGotUnitUIController;
		if ((bool)m_gotUnitCtrl)
		{
			m_gotUnitCtrl.SetButtonClickListener("m_closeBtn", OnGotUnitCloseBtnClick);
		}
	}

	private void RemoveUIEventListener()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.ItemClickCallback = null;
			m_mainCtrl.ItemSelectCallback = null;
			m_mainCtrl.SlotClickCallback = null;
		}
		if ((bool)m_levelInfoCtrl)
		{
			m_levelInfoCtrl.EventOnAttackBtnClick = null;
		}
		if ((bool)m_selectSkillCtrl)
		{
			m_selectSkillCtrl.EventOnCloseBtnClick = null;
			m_selectSkillCtrl.EventOnChangeID = null;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateDatas();
	}

	protected override void UpdateView()
	{
		bool flag = false;
		bool flag2 = true;
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (!MoziRoadUtils.IsOpenDialogHavePlayed())
			{
				flag = true;
				flag2 = true;
			}
			else
			{
				flag2 = IsIntentOpenStory();
			}
		}
		else
		{
			flag2 = IsIntentOpenStory();
		}
		if (flag)
		{
			m_mainCtrl.Freeze();
			MoziRoadUtils.PlayOpenDialog(p1: false, (int p1) =>
			{
				m_mainCtrl.UnFreeze();
				PlayUIProcess(m_mainCtrl.GetOpenProcess(p1: true, p2: false));
			});
			MoziRoadUtils.SaveOpenDialogHavePlayed(p1: true);
		}
		else if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetOpenProcess(flag2, p2: false));
		}
		else
		{
			PlayUIProcess(m_mainCtrl.GetOpenProcess(flag2, p2: true));
		}
		if (flag2)
		{
			m_mainCtrl.UpdateStoryView(m_levelDatas, m_storyLevelId);
		}
		else
		{
			m_mainCtrl.UpdateChallengeView(m_slotIDs, p2: false);
		}
		if ((bool)m_playerCurrencyCtrl)
		{
			m_playerCurrencyCtrl.UpdatePlayerResource();
		}
		CheckAndShowGotUnit();
	}

	private void OnBackBtnClick(UIControllerBase p1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(s_moziActivityId));
	}

	private void OnMissionBtnClick(UIControllerBase p1)
	{
		MoziRoadMissionUITask.StartTask(m_currIntent);
	}

	private void OnRewardBtnClick(UIControllerBase p1)
	{
		MoziRoadRewardUITask.StartTask(m_currIntent, s_moziContentId);
	}

	private void OnRankBtnClick(UIControllerBase p1)
	{
		Debug.Log("MoziRoadUITask.OnRankBtnClick");
		if (OperateActivityUIUtil.GetActivityInfo(s_moziActivityId)._0024Fke().IsResident)
		{
			return;
		}
		CommonActivityRankUITask.StartUITask(m_currIntent, RankingListType.RankingListType_MozidaoChallengeTotalScore, s_moziContentId, null, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnChangeToStoryBtnClick(UIControllerBase p1)
	{
		if (!m_mainCtrl.isShowStory)
		{
			m_mainCtrl.SwitchView(p1: true);
			m_mainCtrl.UpdateStoryView(m_levelDatas, m_storyLevelId);
			(m_currIntent as UIIntentCustom).SetParam("startUIType", StartUIType.Story);
		}
	}

	private void OnChangeToChallengeBtnClick(UIControllerBase p1)
	{
		if (!MoziRoadUtils.IsBossChallengeUnlock(s_moziContentId))
		{
			TipWindowUITask.ShowTipWindow(GetBossUnlockTip());
			m_mainCtrl.PlayCantChange();
		}
		else if (m_mainCtrl.isShowStory)
		{
			m_mainCtrl.SwitchView(p1: false);
			m_mainCtrl.UpdateChallengeView(m_slotIDs, p2: false);
			(m_currIntent as UIIntentCustom).SetParam("startUIType", StartUIType.Boss);
		}
	}

	private void OnLevelItemClick(MoziRoadStoryLevelItemData p1)
	{
		if (p1 == null || p1.levelConfig == null)
		{
			return;
		}
		m_storyLevelId = p1.levelConfig.ID;
		if (MoziRoadUtils.IsActivityOngoing(s_moziActivityId))
		{
			if (!MoziRoadUtils.IsTimeReach(p1.unlockTime))
			{
				TipWindowUITask.ShowTipWindow(GetTimeUnlockTip(p1.unlockTime));
			}
			else if (!p1.isLevelUnlock)
			{
				TipWindowUITask.ShowTipWindow(GetLevelUnlockTip(p1.levelConfig.ID));
			}
			else if (p1.levelConfig.CheckUI == 0)
			{
				SceneManager.Instance.PushLayer(m_layerArray[1]);
				UIUtility.SetLayerProperty(m_layerArray[1], 100);
				PlayUIProcess(m_levelInfoCtrl.GetUIProcess(p1: true));
				m_levelInfoCtrl.Refresh(p1);
			}
			else if (!p1.isCompleted && !m_playerContext.GamePlayer._0024BJD(p1.levelConfig.FirstEnergySuccess))
			{
				TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
				BuyEnergyUITask.StartUITask();
			}
			else
			{
				EnterStoryLevel(p1);
			}
		}
	}

	private void EnterStoryLevel(MoziRoadStoryLevelItemData p1)
	{
		if (p1 == null || p1.levelConfig == null)
		{
			return;
		}
		if (p1.levelConfig.BattleSceneId > 0)
		{
			Debug.Log("开始战斗关卡：" + p1.levelConfig.ID);
			Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_MoziScenario, p1.levelConfig.ID);
			return;
		}
		Debug.Log("开始纯剧情关卡：" + p1.levelConfig.ID);
		int levelId = p1.levelConfig.ID;
		int postDialogId = p1.levelConfig.DialogAfterId;
		Action onShowRewardsEnd = () =>
		{
			if (postDialogId > 0)
			{
				DialogUITask.StartDialogUITask(postDialogId, DialogCallType.Normal, (int num) =>
				{
					StartUpdatePipeLine();
				});
			}
			else
			{
				StartUpdatePipeLine();
			}
		};
		Action<int> action = (int num) =>
		{
			new MoziRoadStoryBattleStartNetTask(levelId).Send((MoziRoadStoryBattleStartNetTask moziRoadStoryBattleStartNetTask) =>
			{
				if (moziRoadStoryBattleStartNetTask.Result == 0)
				{
					if (moziRoadStoryBattleStartNetTask.Rewards != null && moziRoadStoryBattleStartNetTask.Rewards.Count > 0)
					{
						ShowRewardUITask.StartUITask(moziRoadStoryBattleStartNetTask.Rewards, p2: true, onShowRewardsEnd);
					}
					else
					{
						onShowRewardsEnd();
					}
				}
			});
		};
		if (p1.levelConfig.DialogBeforeId > 0)
		{
			DialogUITask.StartDialogUITask(p1.levelConfig.DialogBeforeId, DialogCallType.Normal, action, p4: true);
		}
		else
		{
			action(0);
		}
	}

	private void OnLevelItemSelect(MoziRoadStoryLevelItemData p1)
	{
		if (p1 != null && p1.levelConfig != null)
		{
			m_storyLevelId = p1.levelConfig.ID;
		}
	}

	private void OnLevelInfoCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_levelInfoCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[1]);
		});
	}

	private void OnGotUnitCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_gotUnitCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[3]);
		});
	}

	private void OnLevelInfoAttackBtnClick(MoziRoadStoryLevelItemData p1)
	{
		if (p1 != null && p1.levelConfig != null && MoziRoadUtils.IsActivityOngoing(s_moziActivityId) && p1.isUnlock)
		{
			if (!p1.isCompleted && !m_playerContext.GamePlayer._0024BJD(p1.levelConfig.FirstEnergySuccess))
			{
				TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
				BuyEnergyUITask.StartUITask();
			}
			else
			{
				OnLevelInfoCloseBtnClick(null);
				EnterStoryLevel(p1);
			}
		}
	}

	private void OnSlotClick(int p1, MoziRoadMainUISlotController p2)
	{
		if (p2.isLock)
		{
			if (p1 > 0)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziSkillUnlockInfo), ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataMoziContent(s_moziContentId).CoreTitleStrKey)));
			}
			return;
		}
		PlayUIProcess(m_mainCtrl.GetSlotFocusProcess(p1, p2: true), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SceneManager.Instance.PushLayer(m_layerArray[2]);
			UIUtility.SetLayerProperty(m_layerArray[2], 100);
			if (p1 == 0)
			{
				PlayUIProcess(m_selectSkillCtrl.GetShowUIProcess(p1: true));
				m_selectSkillCtrl.ChooseCore(selectCore, p1, m_optionalCores);
			}
			else
			{
				PlayUIProcess(m_selectSkillCtrl.GetShowUIProcess(p1: false));
				int num = ((p1 > 0 && p1 < m_slotIDs.Length) ? m_slotIDs[p1] : 0);
				if (m_selectSkills.Contains(num))
				{
					m_tempIntList.Clear();
					m_tempIntList.AddRange(m_selectSkills);
					m_tempIntList.Remove(num);
					MoziRoadSkillTree.ResolveMapid(s_moziContentId, selectCore, m_tempIntList, m_optionalSkills);
					m_selectSkillCtrl.ChooseSkill(num, p1, selectCore, m_tempIntList, m_optionalSkills, m_unlockedSkills);
				}
				else
				{
					MoziRoadSkillTree.ResolveMapid(s_moziContentId, selectCore, m_selectSkills, m_optionalSkills);
					m_selectSkillCtrl.ChooseSkill(num, p1, selectCore, m_selectSkills, m_optionalSkills, m_unlockedSkills);
				}
			}
		});
	}

	private void OnSelectSkillClose(int p1)
	{
		PlayUIProcess(m_selectSkillCtrl.GetCloseUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[2]);
			PlayUIProcess(m_mainCtrl.GetSlotFocusProcess(p1, p2: false));
		});
	}

	private void OnSlotIDChange(bool p1, int p2, int p3, int p4)
	{
		if (p1)
		{
			int num = ((p4 > 0) ? ConfigDataLoader.Instance.GetConfigDataMoziCoreUnit(p4) : null)?.BossSkillNum ?? 0;
			m_selectSkills.Clear();
			for (int i = 1; i < Mathf.Min(num + 1, m_slotIDs.Length); i++)
			{
				if (m_slotIDs[i] > 0)
				{
					m_selectSkills.Add(m_slotIDs[i]);
				}
			}
			m_bossInfoId = MoziRoadSkillTree.ChangeCore(s_moziContentId, p4, m_selectSkills, m_optionalSkills);
			m_tempIntList.Clear();
			m_tempIntList.AddRange(m_selectSkills);
			m_slotIDs[0] = p4;
			for (int j = 1; j < m_slotIDs.Length; j++)
			{
				if (m_slotIDs[j] > 0 && m_tempIntList.Contains(m_slotIDs[j]))
				{
					m_tempIntList.Remove(m_slotIDs[j]);
				}
				else
				{
					m_slotIDs[j] = 0;
				}
			}
		}
		else
		{
			if (p2 > 0 && p2 < m_slotIDs.Length)
			{
				m_slotIDs[p2] = p4;
			}
			m_selectSkills.Clear();
			for (int k = 1; k < m_slotIDs.Length; k++)
			{
				if (m_slotIDs[k] > 0)
				{
					m_selectSkills.Add(m_slotIDs[k]);
				}
			}
			m_bossInfoId = MoziRoadSkillTree.ResolveMapid(s_moziContentId, selectCore, m_selectSkills, m_optionalSkills);
		}
		SaveSlotID();
		m_mainCtrl.UpdateChallengeView(m_slotIDs, p2: true);
		PlayUIProcess(m_selectSkillCtrl.GetCloseUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[2]);
			PlayUIProcess(m_mainCtrl.GetSlotFocusProcess(p2, p2: false));
			m_mainCtrl.PlayMaxScoreAnim();
		});
	}

	private void OnEquipSeparatorBtnClick(UIControllerBase p1)
	{
		EquipSeparatorMainUITask.StartUITask(s_moziActivityId, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnBossChallengeBtnClick(UIControllerBase p1)
	{
		if (!MoziRoadUtils.IsActivityOngoing(s_moziActivityId))
		{
			return;
		}
		if (MoziRoadUtils.IsNeedTicket(s_moziContentId) && MoziRoadUtils.GetUsedTicket(s_moziContentId) >= MoziRoadUtils.GetMaxTicket(s_moziContentId))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziChallengeLimit));
			return;
		}
		if (selectCore <= 0)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziNoCore), ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataMoziContent(s_moziContentId).CoreTitleStrKey)));
			return;
		}
		m_bossInfoId = MoziRoadSkillTree.ResolveMapid(s_moziContentId, selectCore, m_selectSkills, m_optionalSkills);
		ConfigDataMoziBossInfo bossInfoConfig = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(m_bossInfoId);
		if (bossInfoConfig != null)
		{
			Debug.Log("可进入：" + m_bossInfoId);
			if (!m_playerContext.GamePlayer._0024BJD(bossInfoConfig.EnergySuccess))
			{
				TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
				BuyEnergyUITask.StartUITask();
				return;
			}
			new MoziRoadBossBattleStartNetTask(m_bossInfoId).Send((MoziRoadBossBattleStartNetTask moziRoadBossBattleStartNetTask) =>
			{
				if (moziRoadBossBattleStartNetTask.Result == 0)
				{
					PlayUIProcess(m_mainCtrl.GetGoChallengeProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
					{
						CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
						{
							Singleton<BattleManager>.Instance.StartBattle(bossInfoConfig.BattleSceneId);
							CommonUITask.Instance.HideFadeOutLoadingFadeIn();
						});
					});
				}
			});
		}
		else
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziNoSkillEnum));
		}
	}

	private void OnStoryLevelComplete()
	{
		Debug.Log("墨子道： OnStoryLevelComplete");
		StartUpdatePipeLine();
	}

	private void OnRefreshRedPoint()
	{
		m_mainCtrl.UpdateRedPoints();
	}

	private static bool InitMoziRoadInfo(int p1)
	{
		int num = 0;
		if (OperateActivityUIUtil.IsValidActivity(OperateActivityUIUtil.GetActivityInfo(p1)))
		{
			num = MoziRoadUtils.GetMoziContentByActivityId(p1);
			if (num != s_moziContentId)
			{
				UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(MoziRoadUITask).Name);
				if (uITaskBase != null && uITaskBase.State != TaskState.Stopped)
				{
					uITaskBase.Stop();
				}
			}
			ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(num);
			s_infoDatas[(int)(configDataMoziContent.Type - 1)].m_contentId = configDataMoziContent.ID;
			s_infoDatas[(int)(configDataMoziContent.Type - 1)].m_activity = configDataMoziContent.ActivityId;
			m_type = configDataMoziContent.Type;
			s_moziContentId = s_infoDatas[(int)(m_type - 1)].m_contentId;
			s_moziActivityId = s_infoDatas[(int)(m_type - 1)].m_activity;
			return true;
		}
		return false;
	}

	private void Dispose()
	{
		PlayerPrefs.Save();
		MoziRoadSkillTree.Dispose();
		m_tempIntList.Clear();
		m_selectSkills.Clear();
		m_optionalSkills.Clear();
		m_optionalCores.Clear();
		m_unlockedSkills.Clear();
		m_levelDatas.Clear();
	}

	private bool IsIntentOpenStory()
	{
		StartUIType startUIType = ((m_currIntent is UIIntentCustom uIIntentCustom) ? uIIntentCustom.GetStructParam<StartUIType>("startUIType") : StartUIType.Default);
		if (startUIType == StartUIType.Boss || startUIType == StartUIType.Default)
		{
			return !MoziRoadUtils.IsBossChallengeUnlock(s_moziContentId);
		}
		return true;
	}

	private void UpdateDatas()
	{
		int num = m_playerContext.GamePlayer._0024gAe(s_moziContentId);
		int num2 = Mathf.Max(ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(num)?.Next ?? MoziRoadUtils.GetFirstLevelId(s_moziContentId), num);
		if (m_levelDatas.Count <= 0)
		{
			foreach (ConfigDataMoziBattleSectionInfo value in ConfigDataLoader.Instance.GetAllConfigDataMoziBattleSectionInfo().Values)
			{
				if (value.ContentId == s_moziContentId)
				{
					MoziRoadStoryLevelItemData moziRoadStoryLevelItemData = new MoziRoadStoryLevelItemData();
					moziRoadStoryLevelItemData.levelConfig = value;
					m_levelDatas.Add(moziRoadStoryLevelItemData);
				}
			}
		}
		DateTime activityStartTime = MoziRoadUtils.GetActivityStartTime(s_moziActivityId);
		for (int i = 0; i < m_levelDatas.Count; i++)
		{
			MoziRoadStoryLevelItemData moziRoadStoryLevelItemData2 = m_levelDatas.get_Item(i);
			moziRoadStoryLevelItemData2.isLevelUnlock = moziRoadStoryLevelItemData2.levelConfig.ID <= num2;
			moziRoadStoryLevelItemData2.isCompleted = moziRoadStoryLevelItemData2.levelConfig.ID <= num;
			moziRoadStoryLevelItemData2.unlockTime = activityStartTime + new TimeSpan(moziRoadStoryLevelItemData2.levelConfig.DaysSinceFuncOpen, 0, 0, 0);
		}
		if (m_storyLevelId <= 0)
		{
			m_storyLevelId = num2;
		}
		m_unlockedSkills.Clear();
		m_optionalCores.Clear();
		List<MoziBossUnitUnlockInfo> list = m_playerContext.GamePlayer._0024hAe(s_moziContentId);
		if (list != null)
		{
			for (int j = 0; j < list.Count; j++)
			{
				MoziBossUnitUnlockInfo moziBossUnitUnlockInfo = list.get_Item(j);
				if (moziBossUnitUnlockInfo.UnitType == MoziBossUnitType.MoziBossUnitType_Core)
				{
					m_optionalCores.Add(moziBossUnitUnlockInfo.Param1);
				}
				else if (moziBossUnitUnlockInfo.UnitType == MoziBossUnitType.MoziBossUnitType_Skill)
				{
					m_unlockedSkills.Add(moziBossUnitUnlockInfo.Param1);
				}
			}
		}
		m_bossInfoId = 0;
		m_selectSkills.Clear();
		m_optionalSkills.Clear();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			string text = PlayerPrefs.GetString(GetSlotIDSaveKey(), string.Empty);
			if (string.IsNullOrEmpty(text))
			{
				selectCore = 0;
			}
			else
			{
				string[] array = text.Split('-');
				for (int k = 0; k < array.Length; k++)
				{
					if (int.TryParse(array[k], out var result))
					{
						m_slotIDs[k] = result;
					}
				}
				if (m_optionalCores.Contains(selectCore))
				{
					for (int l = 1; l < m_slotIDs.Length; l++)
					{
						if (!m_unlockedSkills.Contains(m_slotIDs[l]))
						{
							m_slotIDs[l] = 0;
						}
					}
				}
				else
				{
					selectCore = 0;
				}
			}
		}
		if (selectCore > 0)
		{
			for (int m = 1; m < m_slotIDs.Length; m++)
			{
				if (m_slotIDs[m] > 0)
				{
					m_selectSkills.Add(m_slotIDs[m]);
				}
			}
			m_bossInfoId = MoziRoadSkillTree.ResolveMapid(s_moziContentId, selectCore, m_selectSkills, m_optionalSkills);
		}
		else
		{
			for (int n = 1; n < m_slotIDs.Length; n++)
			{
				m_slotIDs[n] = 0;
			}
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			MoziRoadUtils.SaveTodayHasCheckMoziRoad(s_moziContentId);
		}
	}

	private void CheckAndShowGotUnit()
	{
		int num = m_playerContext.GamePlayer._0024gAe(s_moziContentId);
		if (num <= 0)
		{
			return;
		}
		string passLevelSaveKey = GetPassLevelSaveKey();
		int num2 = PlayerPrefs.GetInt(passLevelSaveKey, 0);
		if (num != num2 + 1)
		{
			if (num2 != num)
			{
				PlayerPrefs.SetInt(passLevelSaveKey, num);
			}
			return;
		}
		PlayerPrefs.SetInt(passLevelSaveKey, num);
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(num);
		if (configDataMoziBattleSectionInfo == null)
		{
			return;
		}
		MoziBossUnitType moziBossUnitType = MoziBossUnitType.MoziBossUnitType_None;
		int num3 = 0;
		for (int i = 0; i < configDataMoziBattleSectionInfo.UnlockUnits.Count; i++)
		{
			if (configDataMoziBattleSectionInfo.UnlockUnits.get_Item(i).UnitType == MoziBossUnitType.MoziBossUnitType_Core)
			{
				moziBossUnitType = MoziBossUnitType.MoziBossUnitType_Core;
				num3 = configDataMoziBattleSectionInfo.UnlockUnits.get_Item(i).Param1;
				break;
			}
			if (configDataMoziBattleSectionInfo.UnlockUnits.get_Item(i).UnitType == MoziBossUnitType.MoziBossUnitType_Skill)
			{
				moziBossUnitType = MoziBossUnitType.MoziBossUnitType_Skill;
				num3 = configDataMoziBattleSectionInfo.UnlockUnits.get_Item(i).Param1;
				break;
			}
		}
		if (moziBossUnitType != MoziBossUnitType.MoziBossUnitType_None && num3 > 0)
		{
			SceneManager.Instance.PushLayer(m_layerArray[3]);
			UIUtility.SetLayerProperty(m_layerArray[3], 100);
			PlayUIProcess(m_gotUnitCtrl.GetUIProcess(p1: true));
			m_gotUnitCtrl.UpdateView(moziBossUnitType, num3);
		}
	}

	private void SaveSlotID()
	{
		string slotIDSaveKey = GetSlotIDSaveKey();
		string value = $"{m_slotIDs[0]}-{m_slotIDs[1]}-{m_slotIDs[2]}-{m_slotIDs[3]}";
		PlayerPrefs.SetString(slotIDSaveKey, value);
	}

	private void ClearSavedSlotID()
	{
		PlayerPrefs.DeleteKey(GetSlotIDSaveKey());
	}

	private string GetSlotIDSaveKey()
	{
		return string.Format(MoziRoadUtils.s_playerPrefsMoziRoadSlotIDArr, m_playerContext.GamePlayer._0024qkD(), s_moziContentId);
	}

	private string GetPassLevelSaveKey()
	{
		return string.Format(MoziRoadUtils.s_playerPrefsMoziRoadPassLevel, m_playerContext.GamePlayer._0024qkD(), s_moziContentId);
	}

	private string GetTimeUnlockTip(DateTime p1)
	{
		TimeSpan timeSpan = p1 - m_playerContext.GetCurrServerTime();
		if (timeSpan.Days > 0)
		{
			return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziUnlockTimeInfo1), timeSpan.Days, timeSpan.Hours);
		}
		if (timeSpan.Hours > 0)
		{
			return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziUnlockTimeInfo2), timeSpan.Hours, timeSpan.Minutes);
		}
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziUnlockTimeInfo3), Mathf.Max(1, timeSpan.Minutes));
	}

	private string GetLevelUnlockTip(int p1)
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(s_moziContentId);
		if (configDataMoziContent == null)
		{
			return string.Empty;
		}
		for (int i = 0; i < m_levelDatas.Count; i++)
		{
			if (m_levelDatas.get_Item(i).levelConfig.Next == p1)
			{
				return string.Format(ConfigDataUtils._0024Shb(configDataMoziContent.MoziBattleSectionUnlockDescStrKey), ConfigDataUtils._0024Shb(m_levelDatas.get_Item(i).levelConfig.NameStrKey));
			}
		}
		return string.Empty;
	}

	private string GetBossUnlockTip()
	{
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(s_moziContentId);
		if (configDataMoziContent == null)
		{
			return string.Empty;
		}
		ConfigDataMoziBattleSectionInfo configDataMoziBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleSectionInfo(configDataMoziContent.BossUnlock);
		if (configDataMoziBattleSectionInfo == null)
		{
			return string.Format(ConfigDataUtils._0024Shb(configDataMoziContent.MoziBossUnlockDescStrKey), configDataMoziContent.BossUnlock);
		}
		return string.Format(ConfigDataUtils._0024Shb(configDataMoziContent.MoziBossUnlockDescStrKey), ConfigDataUtils._0024Shb(configDataMoziBattleSectionInfo.NameStrKey));
	}
}
