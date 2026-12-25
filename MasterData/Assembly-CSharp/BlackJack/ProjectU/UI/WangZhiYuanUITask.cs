using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using IngameDebugConsole;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class WangZhiYuanUITask(string p1) : UITask(typeof(WangZhiYuanUITask).Name)
{
	private int m_abyssReappearActivityId;

	private ConfigDataAbyssReappearContent m_abyssReappearContentConf;

	private AbyssReappearLevelInfo m_currLevelInfo;

	private readonly RankingListType m_rankingListType = RankingListType.RankingListType_AbyssReappearDamage;

	private RankingListInfo m_rankingListInfo;

	private readonly AbyssReappearLevelCompletedInfo m_emptyCompletedInfo = new AbyssReappearLevelCompletedInfo();

	private const string m_3dBossLayerName = "WangZhiYuan3DBossLayer";

	private WangZhiYuanUIController m_mainCtrl;

	private WangZhiYuanLevelUpUIController m_levelUpCtrl;

	private CharacterAssistTipUIController m_upHeroTipCtrl;

	private WangZhiYuanRankUIController m_rankCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[4]
	{
		new LayerDesc
		{
			m_layerName = "WangZhiYuanUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/WangZhiZhiYuanMainUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "WangZhiYuanLevelUpUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/WangZhiZhiYuanLevelUpUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "WangZhiYuanRankUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/AbyssOfSoulRankUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "WangZhiYuan3DBossLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/WangZhi01Series/Maps/WangZhiZY_ABS/WangZhiZY.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WangZhiYuanUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WangZhiYuanUIController"),
			m_ctrlName = "WangZhiYuanUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "WangZhiYuanLevelUpUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WangZhiYuanLevelUpUIController"),
			m_ctrlName = "WangZhiYuanLevelUpUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "WangZhiYuanRankUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WangZhiYuanRankUIController"),
			m_ctrlName = "WangZhiYuanRankUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	[ConsoleMethod("wangzhi", "打开妄执之渊UI", new string[] { })]
	public static WangZhiYuanUITask StartUITask(int p1, UIIntent p2 = null, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(WangZhiYuanUITask).Name);
		uIIntentReturnable.SetParam("abyssReappearActivityId", p1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) as WangZhiYuanUITask;
	}

	public static void UpdateRedPoint(int p1)
	{
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_WangZhi, 0);
		AbyssReappearLevelInfo abyssReappearLevelInfo = GameStaticVar.gamePlayer._0024MTd(p1);
		if (abyssReappearLevelInfo != null)
		{
			ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(abyssReappearLevelInfo.LevelId);
			for (int i = 0; i < configDataAbyssReappearLevelInfo.DamageRewards.Count; i++)
			{
				int index = i;
				AbyssReappearDamageReward abyssReappearDamageReward = configDataAbyssReappearLevelInfo.DamageRewards.get_Item(index);
				int evaluateValue = abyssReappearDamageReward.EvaluateValue;
				int p2 = ((i > abyssReappearLevelInfo.ClaimedTopRewardIndex && evaluateValue <= abyssReappearLevelInfo.RewardRelatedValue) ? 1 : 0);
				Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_WangZhi_Reward, p2, abyssReappearLevelInfo.LevelId, abyssReappearDamageReward.EvaluateValue);
			}
		}
	}

	private void ExtractParam(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_abyssReappearActivityId = uIIntentCustom.GetStructParam<int>("abyssReappearActivityId");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ExtractParam(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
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
		ShowOrHideLayer(p1: true, m_layerArray[3]);
		ExtractParam(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_currLevelInfo = GameStaticVar.gamePlayer._0024MTd(m_abyssReappearActivityId);
		m_abyssReappearContentConf = ConfigDataLoader.Instance.GetAllConfigDataAbyssReappearContent().LastOrDefault((KeyValuePair<int, ConfigDataAbyssReappearContent> p1) => p1.Value.ActivityId == m_abyssReappearActivityId).Value;
		if (m_currLevelInfo == null)
		{
			return;
		}
		ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(m_currLevelInfo.LevelId);
		if (configDataAbyssReappearLevelInfo != null && m_layerDescArray.Length != 0)
		{
			LayerDesc layerDesc = m_layerDescArray.FirstOrDefault((LayerDesc p1) => p1.m_layerName.Equals("WangZhiYuan3DBossLayer"));
			if (layerDesc != null)
			{
				layerDesc.m_layerResPath = configDataAbyssReappearLevelInfo.Boss3DPath;
			}
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as WangZhiYuanUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnCloseBtnClick = OnCloseBtnClick;
			m_mainCtrl.ActionOnQuickMenuClick = OnQuickMenuBtnClick;
			m_mainCtrl.ActionOnUpHeroBtnClick = OnUpHeroBtnClick;
			m_mainCtrl.ActionOnRankBtnClick = OnRankBtnClick;
			m_mainCtrl.ActionOnStartBattleClick = OnStartBattle;
			m_mainCtrl.ActionOnRewardBtnClick = OnRewardBtnClick;
			m_mainCtrl.ActionOnPeiZhuangBtnClick = OnPeiZhuangBtnClick;
		}
		m_levelUpCtrl = m_uiCtrlArray[1] as WangZhiYuanLevelUpUIController;
		if (m_levelUpCtrl != null)
		{
			m_levelUpCtrl.ActionOnBgBtnClick = HideLevelUpLayer;
		}
		m_rankCtrl = m_uiCtrlArray[2] as WangZhiYuanRankUIController;
		if (m_rankCtrl != null)
		{
			m_rankCtrl.ActionOnBackBtnClick = OnRankBackBtnClick;
			m_rankCtrl.ActionOnQueryLevelPassInfo = OnQueryCompletedInfo;
			m_rankCtrl.ActionOnPassHeroIconClick = OnPassHeroIconClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			WorldMapUtil.HideScene();
		}
		m_mainCtrl.ShowUI(m_abyssReappearContentConf, m_currLevelInfo);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		UpdateRedPoint(m_abyssReappearActivityId);
		EquipSeparatorWrapper.SendEnterEquipSeparator(m_abyssReappearActivityId);
	}

	private void OnCloseBtnClick()
	{
		m_mainCtrl.CloseUI(() =>
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				WorldMapUtil.ShowScene();
				ReturnPrevUITask();
				Stop();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		});
	}

	private void OnQuickMenuBtnClick()
	{
		SceneManager.Instance.PopLayer(m_layerArray[3]);
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnStartBattle(int p1)
	{
		new WangZhiYuanBattleStartNetTask(p1).Send((WangZhiYuanBattleStartNetTask wangZhiYuanBattleStartNetTask) =>
		{
			if (wangZhiYuanBattleStartNetTask.Result == 0)
			{
				ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(p1);
				if (configDataAbyssReappearLevelInfo != null)
				{
					Singleton<BattleManager>.Instance.StartBattle(configDataAbyssReappearLevelInfo.BattleSceneId);
				}
				else
				{
					Debug.LogError("levelConf is null: " + p1);
				}
			}
		});
	}

	private void OnUpHeroBtnClick(int p1, GameObject p2)
	{
		CharacterAssistTipUITask characterAssistTipUITask = CharacterAssistTipUITask.StartTask(p2, p1, null);
		characterAssistTipUITask.EventOnPause -= OnUpHeroTipClose;
		characterAssistTipUITask.EventOnPause += OnUpHeroTipClose;
		characterAssistTipUITask.EventOnStop -= OnUpHeroTipClose;
		characterAssistTipUITask.EventOnStop += OnUpHeroTipClose;
	}

	private void OnUpHeroTipClose(Task p1)
	{
		p1.EventOnPause -= OnUpHeroTipClose;
		p1.EventOnStop -= OnUpHeroTipClose;
		m_mainCtrl.SetAllUpHeroUnSelect();
	}

	private void OnRewardBtnClick(int p1, int p2, GameObject p3)
	{
		if (GameStaticVar.gamePlayer._0024hGD(p1, p2, out var p4))
		{
			new WangZhiYuanRewardReqNetTask(p1, p2).Send((WangZhiYuanRewardReqNetTask wangZhiYuanRewardReqNetTask) =>
			{
				if (wangZhiYuanRewardReqNetTask.Result == 0)
				{
					ShowRewardUITask.StartUITask(wangZhiYuanRewardReqNetTask.RewardItems, p2: false, OnRewardShowFinished);
				}
			});
		}
		else if (p4 == 14814 || p4 == 14813)
		{
			ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(m_currLevelInfo.LevelId);
			if (configDataAbyssReappearLevelInfo != null && p2 < configDataAbyssReappearLevelInfo.DamageRewards.Count)
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(configDataAbyssReappearLevelInfo.DamageRewards.get_Item(p2).DropId, out var p5);
				if (p5.Count > 0)
				{
					CommonUITask.Instance.ShowItemDescView(p5.get_Item(0).m_type, p5.get_Item(0).m_itemId, p3);
				}
			}
		}
		else
		{
			TipWindowUITask.ShowTipWindow(14810, TipWindowUITask.TipType.Normal);
		}
	}

	private void OnRankBtnClick()
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			SceneManager.Instance.BringLayerToTop(m_layerArray[2] as UISceneLayer);
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			UpdateRankingList();
		});
	}

	private void OnRankBackBtnClick()
	{
		SceneManager.Instance.PopLayer(m_layerArray[2] as UISceneLayer);
		m_rankCtrl.Close(() =>
		{
			m_mainCtrl.ShowUI(m_abyssReappearContentConf, m_currLevelInfo);
		});
	}

	private void UpdateRankingList(bool p1 = true)
	{
		string key = RankingListHelper._0024Elb(m_rankingListType, m_currLevelInfo.LevelId);
		m_rankingListInfo = GameStaticVar.gamePlayer._0024NaD(key);
		if (m_rankingListInfo != null)
		{
			m_rankCtrl.ShowRankingList(m_rankingListInfo, m_currLevelInfo, m_rankingListType, p1);
			return;
		}
		RankingListNetTask rankingListNetTask = new RankingListNetTask(m_rankingListType, m_currLevelInfo.LevelId);
		rankingListNetTask.EventOnStop += (Task task) =>
		{
			RankingListNetTask rankingListNetTask2 = task as RankingListNetTask;
			if (rankingListNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(rankingListNetTask2.Result);
			}
			else
			{
				m_rankingListInfo = GameStaticVar.gamePlayer._0024NaD(key);
				m_rankCtrl.ShowRankingList(m_rankingListInfo, m_currLevelInfo, m_rankingListType, p1);
			}
		};
		rankingListNetTask.Start();
	}

	private void OnPeiZhuangBtnClick()
	{
		EquipSeparatorMainUITask.StartUITask(m_abyssReappearActivityId, m_currIntent, (bool p1) =>
		{
			if (p1)
			{
				Pause();
			}
		});
	}

	private void OnRewardShowFinished()
	{
		AbyssReappearLevelInfo currLevelInfo = m_currLevelInfo;
		m_currLevelInfo = GameStaticVar.gamePlayer._0024MTd(m_abyssReappearActivityId);
		m_abyssReappearContentConf = ConfigDataLoader.Instance.GetAllConfigDataAbyssReappearContent().LastOrDefault((KeyValuePair<int, ConfigDataAbyssReappearContent> p1) => p1.Value.ActivityId == m_abyssReappearActivityId).Value;
		m_mainCtrl.ShowUI(m_abyssReappearContentConf, m_currLevelInfo, p3: false);
		UpdateRedPoint(m_abyssReappearActivityId);
		if (currLevelInfo == null || m_currLevelInfo == null)
		{
			Debug.Log("oldLevelInfo == null || m_currLevelInfo == null");
			return;
		}
		if (currLevelInfo.LevelId == m_currLevelInfo.LevelId)
		{
			Debug.Log("oldLevelInfo.LevelId == m_currLevelInfo.LevelId");
			return;
		}
		if (m_abyssReappearContentConf.LevelIdList.Contains(currLevelInfo.LevelId) ^ m_abyssReappearContentConf.LevelIdList.Contains(m_currLevelInfo.LevelId))
		{
			Debug.Log("m_abyssReappearContentConf.LevelIdList.Contains(oldLevelInfo.LevelId) ^ m_abyssReappearContentConf.LevelIdList.Contains(m_currLevelInfo.LevelId)");
			return;
		}
		ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(m_currLevelInfo.LevelId);
		if (configDataAbyssReappearLevelInfo.LevelType == AbyssReappearLevelType.AbyssReappearLevelType_ClimbTower)
		{
			SceneManager.Instance.BringLayerToTop(m_layerArray[1] as UISceneLayer);
			m_levelUpCtrl.ShowUI(WangZhiYuanLevelUpUIController.LevelUpStage.Stage1ToStage2);
		}
		else if (configDataAbyssReappearLevelInfo.LevelType == AbyssReappearLevelType.AbyssReappearLevelType_Endless)
		{
			SceneManager.Instance.BringLayerToTop(m_layerArray[1] as UISceneLayer);
			m_levelUpCtrl.ShowUI(WangZhiYuanLevelUpUIController.LevelUpStage.Stage2ToStateEndless);
		}
	}

	private void HideLevelUpLayer()
	{
		m_levelUpCtrl.CloseUI(() =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[1] as UISceneLayer);
		});
	}

	private void OnPassHeroIconClick(string p1, int p2)
	{
		CharacterSinlgeDetailUITask.ShowCharacterSingleDetailInfo(p1, p2);
	}

	private void OnQueryCompletedInfo(RankingListPlayerInfo p1, int p2)
	{
		if (p1 == null)
		{
			m_rankCtrl.ShowCompletedLevelInfo(m_emptyCompletedInfo);
			return;
		}
		WangZhiYuanChallengeCompletedInfoQueryNetTask queryNetTask = new WangZhiYuanChallengeCompletedInfoQueryNetTask(p1.UserSummary.UserId, p2);
		queryNetTask.EventOnStop += (Task task) =>
		{
			if (queryNetTask.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(queryNetTask.Result, TipWindowUITask.TipType.Normal);
			}
			else
			{
				m_rankCtrl.ShowCompletedLevelInfo(queryNetTask.CompletedInfo);
			}
		};
		queryNetTask.Start();
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Crisis_4");
	}
}
