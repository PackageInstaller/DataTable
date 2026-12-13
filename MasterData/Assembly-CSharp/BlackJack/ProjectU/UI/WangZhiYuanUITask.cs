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

public sealed class WangZhiYuanUITask(string _1) : UITask(typeof(WangZhiYuanUITask).Name)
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
	public static WangZhiYuanUITask StartUITask(int _1, UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(WangZhiYuanUITask).Name);
		uIIntentReturnable.SetParam("abyssReappearActivityId", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as WangZhiYuanUITask;
	}

	public static void UpdateRedPoint(int _1)
	{
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_WangZhi, 0);
		AbyssReappearLevelInfo abyssReappearLevelInfo = GameStaticVar.gamePlayer._0024God(_1);
		if (abyssReappearLevelInfo != null)
		{
			ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(abyssReappearLevelInfo.LevelId);
			for (int i = 0; i < configDataAbyssReappearLevelInfo.DamageRewards.Count; i++)
			{
				int index = i;
				AbyssReappearDamageReward abyssReappearDamageReward = configDataAbyssReappearLevelInfo.DamageRewards.get_Item(index);
				int evaluateValue = abyssReappearDamageReward.EvaluateValue;
				int num = ((i > abyssReappearLevelInfo.ClaimedTopRewardIndex && evaluateValue <= abyssReappearLevelInfo.RewardRelatedValue) ? 1 : 0);
				Singleton<RedPointSystem>.Instance._0024Npb(RedPointSystem.E_UIList.E_MAIN_WangZhi_Reward, num, abyssReappearLevelInfo.LevelId, abyssReappearDamageReward.EvaluateValue);
			}
		}
	}

	private void ExtractParam(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_abyssReappearActivityId = uIIntentCustom.GetStructParam<int>("abyssReappearActivityId");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractParam(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		ShowOrHideLayer(_1: true, m_layerArray[3]);
		ExtractParam(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_currLevelInfo = GameStaticVar.gamePlayer._0024God(m_abyssReappearActivityId);
		m_abyssReappearContentConf = ConfigDataLoader.Instance.GetAllConfigDataAbyssReappearContent().LastOrDefault((KeyValuePair<int, ConfigDataAbyssReappearContent> keyValuePair) => keyValuePair.Value.ActivityId == m_abyssReappearActivityId).Value;
		if (m_currLevelInfo == null)
		{
			return;
		}
		ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(m_currLevelInfo.LevelId);
		if (configDataAbyssReappearLevelInfo != null && m_layerDescArray.Length != 0)
		{
			LayerDesc layerDesc = m_layerDescArray.FirstOrDefault((LayerDesc layerDesc2) => layerDesc2.m_layerName.Equals("WangZhiYuan3DBossLayer"));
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

	private void OnStartBattle(int _1)
	{
		new WangZhiYuanBattleStartNetTask(_1).Send((WangZhiYuanBattleStartNetTask wangZhiYuanBattleStartNetTask) =>
		{
			if (wangZhiYuanBattleStartNetTask.Result == 0)
			{
				ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(_1);
				if (configDataAbyssReappearLevelInfo != null)
				{
					Singleton<BattleManager>.Instance.StartBattle(configDataAbyssReappearLevelInfo.BattleSceneId);
				}
				else
				{
					Debug.LogError("levelConf is null: " + _1);
				}
			}
		});
	}

	private void OnUpHeroBtnClick(int _1, GameObject _1)
	{
		CharacterAssistTipUITask characterAssistTipUITask = CharacterAssistTipUITask.StartTask(_1, _1, null);
		characterAssistTipUITask.EventOnPause -= OnUpHeroTipClose;
		characterAssistTipUITask.EventOnPause += OnUpHeroTipClose;
		characterAssistTipUITask.EventOnStop -= OnUpHeroTipClose;
		characterAssistTipUITask.EventOnStop += OnUpHeroTipClose;
	}

	private void OnUpHeroTipClose(Task _1)
	{
		_1.EventOnPause -= OnUpHeroTipClose;
		_1.EventOnStop -= OnUpHeroTipClose;
		m_mainCtrl.SetAllUpHeroUnSelect();
	}

	private void OnRewardBtnClick(int _1, int _1, GameObject _1)
	{
		if (GameStaticVar.gamePlayer._0024GAD(_1, _1, out var _2))
		{
			new WangZhiYuanRewardReqNetTask(_1, _1).Send((WangZhiYuanRewardReqNetTask wangZhiYuanRewardReqNetTask) =>
			{
				if (wangZhiYuanRewardReqNetTask.Result == 0)
				{
					ShowRewardUITask.StartUITask(wangZhiYuanRewardReqNetTask.RewardItems, _1: false, OnRewardShowFinished);
				}
			});
		}
		else if (_2 == 14814 || _2 == 14813)
		{
			ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(m_currLevelInfo.LevelId);
			if (configDataAbyssReappearLevelInfo != null && _1 < configDataAbyssReappearLevelInfo.DamageRewards.Count)
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(configDataAbyssReappearLevelInfo.DamageRewards.get_Item(_1).DropId, out var _3);
				if (_3.Count > 0)
				{
					CommonUITask.Instance.ShowItemDescView(_3.get_Item(0).m_type, _3.get_Item(0).m_itemId, _1);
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

	private void UpdateRankingList(bool _1 = true)
	{
		string key = RankingListHelper._0024vkb(m_rankingListType, m_currLevelInfo.LevelId);
		m_rankingListInfo = GameStaticVar.gamePlayer._0024BUd(key);
		if (m_rankingListInfo != null)
		{
			m_rankCtrl.ShowRankingList(m_rankingListInfo, m_currLevelInfo, m_rankingListType, _1);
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
				m_rankingListInfo = GameStaticVar.gamePlayer._0024BUd(key);
				m_rankCtrl.ShowRankingList(m_rankingListInfo, m_currLevelInfo, m_rankingListType, _1);
			}
		};
		rankingListNetTask.Start();
	}

	private void OnPeiZhuangBtnClick()
	{
		EquipSeparatorMainUITask.StartUITask(m_abyssReappearActivityId, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnRewardShowFinished()
	{
		AbyssReappearLevelInfo currLevelInfo = m_currLevelInfo;
		m_currLevelInfo = GameStaticVar.gamePlayer._0024God(m_abyssReappearActivityId);
		m_abyssReappearContentConf = ConfigDataLoader.Instance.GetAllConfigDataAbyssReappearContent().LastOrDefault((KeyValuePair<int, ConfigDataAbyssReappearContent> keyValuePair) => keyValuePair.Value.ActivityId == m_abyssReappearActivityId).Value;
		m_mainCtrl.ShowUI(m_abyssReappearContentConf, m_currLevelInfo, _1: false);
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

	private void OnPassHeroIconClick(string _1, int _1)
	{
		CharacterSinlgeDetailUITask.ShowCharacterSingleDetailInfo(_1, _1);
	}

	private void OnQueryCompletedInfo(RankingListPlayerInfo _1, int _1)
	{
		if (_1 == null)
		{
			m_rankCtrl.ShowCompletedLevelInfo(m_emptyCompletedInfo);
			return;
		}
		WangZhiYuanChallengeCompletedInfoQueryNetTask queryNetTask = new WangZhiYuanChallengeCompletedInfoQueryNetTask(_1.UserSummary.UserId, _1);
		queryNetTask.EventOnStop += delegate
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
