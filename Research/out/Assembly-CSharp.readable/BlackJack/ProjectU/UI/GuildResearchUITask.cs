using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal class GuildResearchUITask(string p1) : UITask(typeof(GuildResearchUITask).Name)
{
	private GuildResearchUIController m_mainController;

	private DonationData m_donationInfo;

	private GuildTitle m_guildTitle;

	private List<GuildResearchNodeInfo> m_nodeInfos = new List<GuildResearchNodeInfo>();

	private GuildResearchNodeInfo m_sellectNodeInfo;

	private GuildResearchNodeInfo m_lastLockedNodeInfo;

	private ConfigDataItemInfo m_weekDonationItem;

	private int m_weekDonationItemTimes;

	private int m_weekDonationItemMaxTimes;

	private int m_weekDonationItemNum;

	private int m_weekDonationItemProcessedNum;

	private int m_weekDonationItemGetExperience;

	private CurrencyType m_currencyType = CurrencyType.CurrencyType_Crystal;

	private int m_currencyCount;

	private int m_currencyGetExperience;

	private int m_currencyTimes;

	private long m_currencyProcessedNum;

	private int m_currencyMaxTimes;

	private static string s_playerSelectedTalentId = "Player:{0}_Selected_Talent_ID";

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "UnionBattleResearch",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/UnionResearchPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UnionBattleResearch",
			m_attachPath = "./",
			m_ctrlName = "GuildBuildTeamMainUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildResearchUIController")
		}
	};

	private ProjectUPlayerContext playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	private IGuild Guild
	{
		get
		{
			if (playerContext != null && playerContext.GamePlayer != null && playerContext.GamePlayer._0024oyd() != null)
			{
				return playerContext.GamePlayer._0024oyd();
			}
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBeKickoutHint), () =>
			{
				OnBackButtonClick(null);
			});
			return null;
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartTaskAndClosePrev(UIIntent p1 = null)
	{
		if (GuildBattleMainUIUtil.IsGuildResearchValid())
		{
			UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(GuildResearchUITask).Name);
			UIManager.Instance.StartUITaskWithPrepare(p2, null, p3: true, null, PipLineOnLoadAllResCompleted);
		}
	}

	protected static void PipLineOnLoadAllResCompleted()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(GuildResearchUITask).Name);
		UIIntentReturnable uIIntentReturnable = uITaskBase.CurrentIntent as UIIntentReturnable;
		uITaskBase.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		if (uIIntentReturnable != null && uIIntentReturnable.PrevTaskIntent != null)
		{
			UIManager.Instance.PauseUITask(uIIntentReturnable.PrevTaskIntent.TargetTaskName);
		}
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		if (playerContext == null || playerContext.GamePlayer == null || Guild == null)
		{
			p2(obj: false);
		}
		else if (playerContext.GetCurrServerTime() >= Guild.GetTalentTodayItemNextRefreshTime())
		{
			GuildResearchGetTodayItemReqNetTask guildResearchGetTodayItemReqNetTask = new GuildResearchGetTodayItemReqNetTask();
			guildResearchGetTodayItemReqNetTask.EventOnStop += (Task task) =>
			{
				GuildResearchGetTodayItemReqNetTask guildResearchGetTodayItemReqNetTask2 = task as GuildResearchGetTodayItemReqNetTask;
				if (guildResearchGetTodayItemReqNetTask2.Result != 0 && p2 != null)
				{
					CommonUtility.ShowErrorCodeStringInfo(guildResearchGetTodayItemReqNetTask2.Result);
					p2(obj: false);
				}
				if (p2 != null)
				{
					p2(obj: true);
				}
			};
			guildResearchGetTodayItemReqNetTask.Start();
		}
		else
		{
			p2(obj: true);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnStart(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		base.UpdateDataCache();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			GetCurrentPlayerDonationInformation();
		}
		if (m_nodeInfos.Count <= 0)
		{
			foreach (KeyValuePair<int, ConfigDataGuildTalentTree> item in ConfigDataLoader.Instance.GetAllConfigDataGuildTalentTree())
			{
				GuildResearchNodeInfo guildResearchNodeInfo = new GuildResearchNodeInfo(item.Value);
				m_nodeInfos.Add(guildResearchNodeInfo);
				ref GuildResearchNodeInfo lastLockedNodeInfo = ref m_lastLockedNodeInfo;
				GuildResearchNodeInfo guildResearchNodeInfo2;
				if (m_lastLockedNodeInfo != null)
				{
					guildResearchNodeInfo2 = m_lastLockedNodeInfo;
				}
				else
				{
					guildResearchNodeInfo2 = ((guildResearchNodeInfo.m_statusType == GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.Open) ? guildResearchNodeInfo : null);
				}
				lastLockedNodeInfo = guildResearchNodeInfo2;
				m_sellectNodeInfo = (guildResearchNodeInfo.m_isRecommend ? guildResearchNodeInfo : m_sellectNodeInfo);
			}
		}
		else
		{
			foreach (GuildResearchNodeInfo nodeInfo in m_nodeInfos)
			{
				if (nodeInfo.m_statusType != GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.FullLevel)
				{
					nodeInfo.UpdateType();
				}
			}
		}
		m_currencyType = (CurrencyType)ConfigDataLoader.Instance.GetConfigDataConfigableConst(391).Value;
		m_guildTitle = GuildUIUtil.GetTitleByUserId(playerContext.GamePlayer._0024qkD());
		if (Guild != null)
		{
			m_weekDonationItemTimes = Guild._0024ACC(playerContext.GamePlayer._0024qkD()).WeekDonationItem;
			m_currencyTimes = Guild._0024ACC(playerContext.GamePlayer._0024qkD()).WeekDonationCrystal;
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		foreach (GuildResearchNodeInfo nodeInfo in m_nodeInfos)
		{
			CollectSprite(m_assets, nodeInfo.m_configDataInfo.IconPath);
		}
		return m_assets;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		for (int i = 0; i < m_layerArray.Length; i++)
		{
			UIUtility.SetLayerProperty(m_layerArray[i], 100);
		}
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

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			string key = string.Format(s_playerSelectedTalentId, playerContext.GamePlayer._0024qkD());
			int selectedId = PlayerPrefs.GetInt(key);
			GuildResearchNodeInfo guildResearchNodeInfo = m_nodeInfos.Find((GuildResearchNodeInfo p1) => p1.m_nodeId == selectedId);
			guildResearchNodeInfo = ((guildResearchNodeInfo == null) ? m_nodeInfos.get_Item(0) : guildResearchNodeInfo);
			m_sellectNodeInfo = guildResearchNodeInfo;
			m_mainController.UpdateCurrencyTag(ShowCurrencyType.Gold, ShowCurrencyType.Crystal, this);
		}
		m_mainController.UpdateResearchNodes(m_nodeInfos);
		m_mainController.UpdateGiftPanel(m_sellectNodeInfo, m_guildTitle);
		switch (m_sellectNodeInfo.m_statusType)
		{
		case GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.Open:
		case GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.CanOpen:
			m_mainController.UpdateNodeRightInfoGroup(m_currencyType, m_currencyTimes, m_currencyMaxTimes, m_currencyProcessedNum, m_currencyCount, m_currencyGetExperience, m_weekDonationItem, m_weekDonationItemTimes, m_weekDonationItemMaxTimes, m_weekDonationItemNum, m_weekDonationItemProcessedNum, m_weekDonationItemGetExperience);
			break;
		case GuildResearchNodeInfo.GuildResearchSkillTreeItemStateType.NotOpen:
			m_mainController.UpdateUnlockedPanel(m_sellectNodeInfo.m_configDataInfo);
			break;
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainController.UIControllerShowOrHide(p1: true));
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayerPrefs.SetInt(string.Format(s_playerSelectedTalentId, playerContext.GamePlayer._0024qkD()), m_sellectNodeInfo.m_nodeId);
		PlayUIProcess(m_mainController.UIControllerShowOrHide(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnDonateCrystalButtonClick(UIControllerBase p1)
	{
		if (playerContext == null || playerContext.GamePlayer == null || !GameStaticVar.gamePlayer._0024RkD(m_currencyType, m_currencyCount))
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_SelectCardCrystalLack), () =>
			{
				Pause();
				StoreUITask.StartUITask(StoreId.StoreId_Recharge, null, m_currIntent);
			}, () =>
			{
			});
			return;
		}
		int p2 = 0;
		if (m_sellectNodeInfo != null && Guild != null && Guild._0024scC(playerContext.GamePlayer._0024qkD(), m_sellectNodeInfo.m_nodeId, p3: false, out p2))
		{
			int level = m_sellectNodeInfo.CurrentLevel;
			GuildResearchDonateReqNetTask guildResearchDonateReqNetTask = new GuildResearchDonateReqNetTask(m_sellectNodeInfo.m_nodeId, p2: false);
			guildResearchDonateReqNetTask.EventOnStop += (Task task) =>
			{
				if (task is GuildResearchDonateReqNetTask guildResearchDonateReqNetTask2)
				{
					if (guildResearchDonateReqNetTask2.Result == 0)
					{
						if (Guild != null && level < Guild._0024RcC(m_sellectNodeInfo.m_nodeId).m_level)
						{
							PlayUIProcess(m_mainController.GetItemCtrlByNodeLocation(m_sellectNodeInfo.m_configDataInfo.NodeLocation).ActivateEffectUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
							{
								StartUpdatePipeLine();
							});
						}
						else
						{
							StartUpdatePipeLine();
						}
					}
					else
					{
						CommonUtility.ShowErrorCodeStringInfo(guildResearchDonateReqNetTask2.Result);
						StartUpdatePipeLine();
					}
				}
				else
				{
					Debug.LogError("DonateCryStalButton Net Task is null");
				}
			};
			guildResearchDonateReqNetTask.Start();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
		}
	}

	private void OnDonateItemButtonClick(UIControllerBase p1)
	{
		if (playerContext == null || playerContext.GamePlayer == null || playerContext.GamePlayer._0024Sud(m_weekDonationItem.ID, m_weekDonationItem.ItemType) < m_weekDonationItemNum)
		{
			return;
		}
		int p2 = 0;
		if (m_sellectNodeInfo != null && Guild != null && Guild._0024scC(playerContext.GamePlayer._0024qkD(), m_sellectNodeInfo.m_nodeId, p3: true, out p2))
		{
			int level = m_sellectNodeInfo.CurrentLevel;
			GuildResearchDonateReqNetTask guildResearchDonateReqNetTask = new GuildResearchDonateReqNetTask(m_sellectNodeInfo.m_nodeId, p2: true);
			guildResearchDonateReqNetTask.EventOnStop += (Task task) =>
			{
				if (task is GuildResearchDonateReqNetTask guildResearchDonateReqNetTask2)
				{
					if (guildResearchDonateReqNetTask2.Result == 0)
					{
						if (Guild != null && level < Guild._0024RcC(m_sellectNodeInfo.m_nodeId).m_level)
						{
							PlayUIProcess(m_mainController.GetItemCtrlByNodeLocation(m_sellectNodeInfo.m_configDataInfo.NodeLocation).ActivateEffectUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
							{
								StartUpdatePipeLine();
							});
						}
						else
						{
							StartUpdatePipeLine();
						}
					}
					else
					{
						CommonUtility.ShowErrorCodeStringInfo(guildResearchDonateReqNetTask2.Result);
						StartUpdatePipeLine();
					}
				}
				else
				{
					Debug.LogError("DonateCryStalButton Net Task is null");
				}
			};
			guildResearchDonateReqNetTask.Start();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
		}
	}

	private void OnItemNodeClick(GuildResearchSkillTreeItemUIController p1)
	{
		m_sellectNodeInfo = p1.NodeInfo;
		StartUpdatePipeLine(m_currIntent);
	}

	private void OnRecommendItemButtonClick(UIControllerBase p1)
	{
		if (m_sellectNodeInfo.m_isRecommend)
		{
			int p2 = 0;
			if (Guild != null && !Guild._0024TcC(playerContext.GamePlayer._0024qkD(), out p2))
			{
				Debug.LogError("RecommendItemButtonClick check canCancelTalentRecommendation error : " + p2);
				return;
			}
			GuildResearchCancelRecommendationReqNetTask guildResearchCancelRecommendationReqNetTask = new GuildResearchCancelRecommendationReqNetTask();
			guildResearchCancelRecommendationReqNetTask.EventOnStop += (Task task) =>
			{
				if (task is GuildResearchCancelRecommendationReqNetTask { Result: 0 })
				{
					StartUpdatePipeLine();
				}
			};
			guildResearchCancelRecommendationReqNetTask.Start();
			return;
		}
		int p3 = 0;
		if (Guild != null && !Guild._0024tcC(playerContext.GamePlayer._0024qkD(), m_sellectNodeInfo.m_nodeId, out p3))
		{
			Debug.LogError("RecommendItemButtonClick check canSetTalentRecommendation error : " + p3);
			return;
		}
		GuildResearchRecommendationReqNetTask guildResearchRecommendationReqNetTask = new GuildResearchRecommendationReqNetTask(m_sellectNodeInfo.m_nodeId);
		guildResearchRecommendationReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is GuildResearchRecommendationReqNetTask { Result: 0 })
			{
				StartUpdatePipeLine();
			}
		};
		guildResearchRecommendationReqNetTask.Start();
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void AddUIEventListener()
	{
		m_mainController = m_uiCtrlArray[0] as GuildResearchUIController;
		if (m_mainController != null)
		{
			m_mainController.SetButtonClickListener("m_backButtonEx", OnBackButtonClick);
			m_mainController.SetButtonClickListener("m_blueButtonEx", OnDonateItemButtonClick);
			m_mainController.SetButtonClickListener("m_pinkButtonEx", OnDonateCrystalButtonClick);
			m_mainController.SetButtonClickListener("m_checkBoxButtonEx", OnRecommendItemButtonClick);
			m_mainController.EventSkillNodeClick = OnItemNodeClick;
		}
	}

	private void RemoveUIEventListener()
	{
		if (m_mainController != null)
		{
			m_mainController.EventSkillNodeClick = null;
		}
	}

	private void AddLogicEventListener()
	{
	}

	private void RemoveLogicEventListener()
	{
	}

	private void GetCurrentPlayerDonationInformation()
	{
		int p = 1;
		foreach (KeyValuePair<int, ConfigDataGuildDonation> item in ConfigDataLoader.Instance.GetAllConfigDataGuildDonation())
		{
			if (item.Value.ID >= playerContext.GamePlayer._0024wjD())
			{
				break;
			}
			p = item.Value.ID;
		}
		ConfigDataGuildDonation configDataGuildDonation = ConfigDataLoader.Instance.GetConfigDataGuildDonation(p);
		if (Guild == null)
		{
			return;
		}
		int talentTodayItem = Guild.GetTalentTodayItem();
		foreach (DonationData getExp in configDataGuildDonation.GetExpList)
		{
			if (getExp.ItemID == talentTodayItem)
			{
				m_weekDonationItem = ConfigDataLoader.Instance.GetConfigDataItemInfo(getExp.ItemID);
				m_weekDonationItemGetExperience = getExp.Experience;
				m_weekDonationItemNum = getExp.Consume;
				m_weekDonationItemProcessedNum = playerContext.GamePlayer._0024Sud(m_weekDonationItem.ID, m_weekDonationItem.ItemType);
				m_weekDonationItemMaxTimes = ConfigDataLoader.Instance.GetConfigDataConfigableConst(395).Value;
				break;
			}
		}
		m_currencyType = (CurrencyType)ConfigDataLoader.Instance.GetConfigDataConfigableConst(391).Value;
		m_currencyCount = ConfigDataLoader.Instance.GetConfigDataConfigableConst(392).Value;
		m_currencyGetExperience = ConfigDataLoader.Instance.GetConfigDataConfigableConst(393).Value;
		m_currencyMaxTimes = ConfigDataLoader.Instance.GetConfigDataConfigableConst(394).Value;
		m_currencyProcessedNum = playerContext.GamePlayer._0024ckD(m_currencyType);
	}
}
