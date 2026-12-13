using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using IngameDebugConsole;

namespace BlackJack.ProjectU.UI;

public sealed class XianJianChallengeUITask(string _1) : UITask(typeof(XianJianChallengeUITask).Name)
{
	public enum ChallengeUIMode
	{
		None,
		Infos,
		Detail
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "XianJianChallengeUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XianJianQiXia_ABS/XianJianBossChallengesPrefab.prefab"
		}
	};

	private readonly LayerDesc[] m_layerDescSimpleArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "XianJianChallengeUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XianJianQiXia_ABS/SanguoBossChallengesPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XianJianChallengeUI",
			m_attachPath = "/",
			m_ctrlName = "XianJianChallengeUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XianJianChallengeUIController")
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescSimpleArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XianJianChallengeUI",
			m_attachPath = "/",
			m_ctrlName = "XianJianChallengeSimpleUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XianJianChallengeSimpleUIController")
		}
	};

	private XianJianChallengeUIController m_mainCtrl;

	private int m_nodeId;

	private ChallengeUIMode m_uiMode;

	private int m_afterDialogId;

	private const string m_afterDialogIdKey = "p1";

	protected override LayerDesc[] LayerDescArray
	{
		get
		{
			ConfigDataBossChallengeEntryInfo bossChallengeConf = XianJianChallengeUtils.GetBossChallengeConf();
			if ((bossChallengeConf == null || !bossChallengeConf.IsChineseStyle()) && 0 == 0)
			{
				return m_layerDescArray;
			}
			return m_layerDescSimpleArray;
		}
	}

	protected override UIControllerDesc[] UICtrlDescArray
	{
		get
		{
			ConfigDataBossChallengeEntryInfo bossChallengeConf = XianJianChallengeUtils.GetBossChallengeConf();
			if ((bossChallengeConf == null || !bossChallengeConf.IsChineseStyle()) && 0 == 0)
			{
				return m_uiCtrlDescArray;
			}
			return m_uiCtrlDescSimpleArray;
		}
	}

	[ConsoleMethod("xianjianchallenge", "打开仙剑首领挑战UITask", new string[] { })]
	public static XianJianChallengeUITask StartUITask(UIIntent _1, ChallengeUIMode _1 = ChallengeUIMode.Infos, int _1 = 0, int _1 = 0)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XianJianChallengeUITask).Name);
		uIIntentReturnable.SetParam("NodeId", _1);
		uIIntentReturnable.SetParam("ChallengeUIMode", _1);
		uIIntentReturnable.SetParam("p1", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is XianJianChallengeUITask result))
		{
			Debug.LogError("start XianJianChallengeUITask error!");
			return null;
		}
		EquipSeparatorType curEntryEquipSeparatorType = XianJianChallengeUtils.GetCurEntryEquipSeparatorType();
		if (curEntryEquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			EquipSeparatorWrapper.SendEnterEquipSeparator(curEntryEquipSeparatorType);
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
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
		InitIntent(_1 as UIIntentCustom);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		List<ConfigDataBossChallengeInfo>  = new List<ConfigDataBossChallengeInfo>();
		XianJianChallengeUtils.GetChallengeInfo(ref );
		foreach (ConfigDataBossChallengeInfo item in )
		{
			CollectSprite(m_assets, item.BgImageStr);
		}
		return m_assets;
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
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as XianJianChallengeUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_backButton", OnBackCb);
				m_mainCtrl.SetButtonClickListener("m_achievementButton", OnRewardCb);
				m_mainCtrl.SetButtonClickListener("m_ruleButton", OnRankCb);
				m_mainCtrl.SetButtonClickListener("m_storeButton", OnStoreCb);
				m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainCb);
				m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", OnEquipSeparatorBtnClick);
				m_mainCtrl.EventOnEnter += OnEventEnter;
				m_mainCtrl.EventOnReset += OnResetCb;
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnEnter -= OnEventEnter;
			m_mainCtrl.EventOnReset -= OnResetCb;
		}
	}

	protected override void UpdateView()
	{
		if (!(m_currIntent is UIIntentCustom))
		{
			Debug.LogError(" in UpdateView, intent is null !!!");
			return;
		}
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_uiMode, m_nodeId);
		XianJianChallengeUtils.AddExchangeItemNew();
	}

	protected override void PostUpdateView()
	{
		if (!XianJianChallengeUtils.IsDialogOrScenePlayed(m_afterDialogId, BossPerformanceEnum.After_Dialog))
		{
			DialogUITask.StartDialogUITask(m_afterDialogId);
			XianJianChallengeUtils.SetDialogOrSceneIsPlayed(m_afterDialogId, BossPerformanceEnum.After_Dialog);
		}
	}

	private void OnBackCb(UIControllerBase _1)
	{
		if (m_mainCtrl.m_curMode == ChallengeUIMode.Infos)
		{
			m_mainCtrl.CleanCache();
			Stop();
			ReturnPrevUITask();
		}
		else
		{
			m_uiMode = ChallengeUIMode.Infos;
			m_nodeId = 0;
			m_mainCtrl.UpdateView();
		}
	}

	private void OnRankCb(UIControllerBase _1)
	{
		int entryId = XianJianChallengeUtils.GetEntryId();
		if (entryId == 0)
		{
			Debug.LogError("in OnRankCb, entryId is zero !!");
			return;
		}
		ResetIntent();
		CommonActivityRankUITask.StartUITask(m_currIntent, RankingListType.RankingListType_BossChallengeTotalScore, entryId, null, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnStoreCb(UIControllerBase _1)
	{
		int entryId = XianJianChallengeUtils.GetEntryId();
		ConfigDataBossChallengeEntryInfo configDataBossChallengeEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeEntryInfo(entryId);
		if (configDataBossChallengeEntryInfo == null)
		{
			Debug.LogError("in OnStoreCb, entryId is error !!");
			return;
		}
		int storeID = configDataBossChallengeEntryInfo.StoreID;
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(storeID);
		if (configDataStoreInfo == null)
		{
			Debug.LogError("in OnStoreCb, storeId is error !!");
		}
		else if (configDataStoreInfo.ActivityID <= 0 || OperateActivityUIUtil.IsActivityOpen(configDataStoreInfo.ActivityID, _1: true))
		{
			ActivityStoreExchangeUITask.StartTask(storeID, m_currIntent);
		}
	}

	private void OnRewardCb(UIControllerBase _1)
	{
		XianJianChallengeRewardUITask.StartUITask(m_currIntent);
	}

	private void OnExplainCb(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BossChallengeBattle);
	}

	private void OnEquipSeparatorBtnClick(UIControllerBase _1)
	{
		Debug.Log("XianJianChallengeUITask.OnEquipSeparatorBtnClick");
		EquipSeparatorType curEntryEquipSeparatorType = XianJianChallengeUtils.GetCurEntryEquipSeparatorType();
		if (curEntryEquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return;
		}
		EquipSeparatorMainUITask.StartUITask(curEntryEquipSeparatorType, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_nodeId = _1.GetStructParam<int>("NodeId");
			m_uiMode = _1.GetStructParam<ChallengeUIMode>("ChallengeUIMode");
			m_afterDialogId = _1.GetStructParam<int>("p1");
			_1.RemoveParam("p1");
		}
	}

	private void ResetIntent()
	{
		if (!(m_currIntent is UIIntentCustom uIIntentCustom))
		{
			Debug.LogError(" in UpdateView, intent is null !!!");
			return;
		}
		uIIntentCustom.SetParam("NodeId", 0);
		uIIntentCustom.SetParam("ChallengeUIMode", ChallengeUIMode.Infos);
	}

	private void OnEventEnter(ConfigDataBossChallengeLevelInfo _1)
	{
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024TJD(_1.ID, out _2))
		{
			WorldMapUtil.HanleEnterLevelError(_2);
			return;
		}
		BossChallengeBattleStartNetTask bossChallengeBattleStartNetTask = new BossChallengeBattleStartNetTask(_1.ID);
		bossChallengeBattleStartNetTask.EventOnStop += (Task task) =>
		{
			if (task is BossChallengeBattleStartNetTask bossChallengeBattleStartNetTask2)
			{
				if (bossChallengeBattleStartNetTask2.Result != 0)
				{
					WorldMapUtil.HanleEnterLevelError(bossChallengeBattleStartNetTask2.Result);
				}
				else
				{
					BattleStaticVar.PreIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
					ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.BattleSceneID);
					bool flag = XianJianChallengeUtils.IsDialogOrScenePlayed(configDataBattleSceneInfo.PreBattleSceneId, BossPerformanceEnum.Before_Scene);
					bool flag2 = XianJianChallengeUtils.IsDialogOrScenePlayed(configDataBattleSceneInfo.PreBattleSceneId, BossPerformanceEnum.After_Scene);
					if (!XianJianChallengeUtils.IsDialogOrScenePlayed(_1.DeforeDialogueId, BossPerformanceEnum.Before_Dialog))
					{
						ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(_1.DeforeDialogueId);
						BattleType battleType = GameStaticVar.gamePlayer._0024iJd();
						Singleton<HappeningManager>.Instance.StartHappening(battleType, _1.BattleSceneID, configDataDialogueInfo, 0, flag, flag2);
						XianJianChallengeUtils.SetDialogOrSceneIsPlayed(_1.DeforeDialogueId, BossPerformanceEnum.Before_Dialog);
					}
					else
					{
						Singleton<BattleManager>.Instance.StartBattle(_1.BattleSceneID, flag, _1: true, flag2);
					}
				}
			}
		};
		bossChallengeBattleStartNetTask.Start();
	}

	private void OnResetCb(ConfigDataBossChallengeInfo _1)
	{
		MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BossChallengeTip1), () =>
		{
			StartResetNetTask(_1);
		}, null);
	}

	private void StartResetNetTask(ConfigDataBossChallengeInfo _1)
	{
		BossChallengeResetNetTask bossChallengeResetNetTask = new BossChallengeResetNetTask(_1.ID);
		bossChallengeResetNetTask.EventOnStop += (Task task) =>
		{
			if (task is BossChallengeResetNetTask bossChallengeResetNetTask2)
			{
				if (bossChallengeResetNetTask2.Result != 0)
				{
					WorldMapUtil.HanleEnterLevelError(bossChallengeResetNetTask2.Result);
				}
				else
				{
					m_uiMode = ChallengeUIMode.Infos;
					m_nodeId = 0;
					StartUpdatePipeLine();
				}
			}
		};
		bossChallengeResetNetTask.Start();
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JinYu");
	}
}
