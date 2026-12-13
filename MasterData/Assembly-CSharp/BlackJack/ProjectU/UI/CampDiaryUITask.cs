using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public sealed class CampDiaryUITask(string _1) : UITask(typeof(CampDiaryUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		UIModeChg,
		PlayerLevelUp,
		ReceiveChapterReward,
		ReceiveGroupReward,
		MissionUpdate,
		OperationUpdate
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CampDiaryUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampPrefab_ABS/DiaryBookInfoUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[4]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CampDiaryUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampDiaryUIController"),
			m_ctrlName = "CampDiaryUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CampDiaryUILayer",
			m_attachPath = "./DetailGroup/Detail/MemeryPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampDiaryMemoryUIController"),
			m_ctrlName = "CampDiaryMemoryUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CampDiaryUILayer",
			m_attachPath = "./MemeryListUIPrefab",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampDiaryMemoryListUIContrloller"),
			m_ctrlName = "CampDiaryMemoryListUIContrloller"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CampDiaryUILayer",
			m_attachPath = "./PlayerCurrency",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController"),
			m_ctrlName = "PlayerCurrencyUIController"
		}
	};

	private CampDiaryUIController m_mainCtrl;

	private PlayerCurrencyUIController m_playerCurrency;

	private CampDiaryMemoryUIController m_memoryCtrl;

	private CampDiaryMemoryListUIContrloller m_memoryListCtrl;

	private DiaryUIMode m_curMode;

	private CampBookBottomUIController m_bottomCtrl;

	private List<BagItem> m_bagItems = new List<BagItem>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CampDiaryUITask StartUITask(UIIntent _1, DiaryUIMode _1 = DiaryUIMode.Chapter, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CampDiaryUITask).Name);
		uIIntentReturnable.SetParam("DiaryUIMode", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is CampDiaryUITask result))
		{
			Debug.LogError("start CampDiaryUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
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
		InitFromIntent(_1);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnNewIntent(_1, _1);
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
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		int num = m_playerContext.GamePlayer._0024VgD();
		ConfigDataPlayerCampLevelInfo configDataPlayerCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerCampLevelInfo(num);
		if (configDataPlayerCampLevelInfo != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataPlayerCampLevelInfo.Reward, out var );
			UIUtility.CollectItemsSprite(, m_assets);
		}
		if (m_curMode == DiaryUIMode.Memory)
		{
			int num2 = m_playerContext.GamePlayer._0024oYd();
			int count = ConfigDataLoader.Instance.GetAllConfigDataCampDiaryMemory().Values.Count;
			num2 = ((num2 > count) ? count : num2);
			ConfigDataCampDiaryMemory configDataCampDiaryMemory = ConfigDataLoader.Instance.GetConfigDataCampDiaryMemory(num2);
			if (configDataCampDiaryMemory != null)
			{
				AddCharHeadRes(configDataCampDiaryMemory.MainRoleIds, m_assets);
				AddCharHeadRes(configDataCampDiaryMemory.HeroIds, m_assets);
				AddCharHeadRes(configDataCampDiaryMemory.ScenarioIds, m_assets);
				AddCharHeadRes(configDataCampDiaryMemory.PassengerIds, m_assets);
				AddCharHeadRes(configDataCampDiaryMemory.memoryIds, m_assets);
			}
		}
		m_assets.Add("Assets/GameProject/RuntimeAssets/UI/UIImage/WorldImage_ABS/Pattern_EmptyHero.png@Pattern_EmptyHero");
		return m_assets;
	}

	private void AddCharHeadRes(List<int> _1, List<string> _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			string playerHeadIconImageName = UIUtility.GetPlayerHeadIconImageName(_1.get_Item(i));
			CollectSprite(_1, playerHeadIconImageName);
		}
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
		if (m_uiCtrlArray.Length == 0)
		{
			return;
		}
		m_mainCtrl = m_uiCtrlArray[0] as CampDiaryUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose += CampDiaryUIController_OnClose;
			m_mainCtrl.EventOnShowPanel += CampDiaryUIController_ModeChange;
			m_mainCtrl.EventOnReceiveChapterReward += CampDiaryUIController_OnReceiveChapterReward;
			m_mainCtrl.EventOnReceiveScenarioGroupReward += CampDiaryUIController_OnReceiveGroupReward;
			m_mainCtrl.EventScenarioGroupOnOperationCb += CampDiaryMemoryListUIContrloller_CampDialog;
			m_mainCtrl.EventShowItemApproach += CampDiaryUIController_ShowItemApproach;
			m_mainCtrl.SetButtonClickListener("m_explainButton", delegate
			{
				FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Diary);
			});
		}
		m_memoryCtrl = m_uiCtrlArray[1] as CampDiaryMemoryUIController;
		if (m_memoryCtrl != null)
		{
			m_memoryCtrl.EventOnShowList += CampDiaryMemoryUIController_ShowList;
		}
		m_memoryListCtrl = m_uiCtrlArray[2] as CampDiaryMemoryListUIContrloller;
		if (m_memoryListCtrl != null)
		{
			m_memoryListCtrl.EventOnItemClickCb += CampDiaryMemoryListUIContrloller_OnItemCb;
		}
		m_playerCurrency = m_uiCtrlArray[3] as PlayerCurrencyUIController;
		if (m_playerCurrency != null)
		{
			m_playerCurrency.InitCurrencyInfo(ShowCurrencyType.OldWorldCoin2);
			m_playerCurrency.m_belongTask = this;
		}
		RegisterListener();
	}

	protected override void ClearAllContextAndRes()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnClose -= CampDiaryUIController_OnClose;
			m_mainCtrl.EventOnShowPanel -= CampDiaryUIController_ModeChange;
			m_mainCtrl.EventOnReceiveChapterReward -= CampDiaryUIController_OnReceiveChapterReward;
			m_mainCtrl.EventOnReceiveScenarioGroupReward -= CampDiaryUIController_OnReceiveGroupReward;
			m_mainCtrl.EventScenarioGroupOnOperationCb -= CampDiaryMemoryListUIContrloller_CampDialog;
			m_mainCtrl.EventShowItemApproach -= CampDiaryUIController_ShowItemApproach;
		}
		if (m_memoryCtrl != null)
		{
			m_memoryCtrl.EventOnShowList -= CampDiaryMemoryUIController_ShowList;
		}
		if (m_memoryListCtrl != null)
		{
			m_memoryListCtrl.EventOnItemClickCb -= CampDiaryMemoryListUIContrloller_OnItemCb;
		}
		UnregisterListener();
		base.ClearAllContextAndRes();
	}

	private void RegisterListener()
	{
		Singleton<EventManager>.Instance._0024MNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void UnregisterListener()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void OnReconnectPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			UpdateRedPoint();
			if (m_curMode == DiaryUIMode.Chapter)
			{
				m_mainCtrl.UpdateChapterDetail();
			}
			else if (m_curMode == DiaryUIMode.Scenario)
			{
				m_mainCtrl.UpdateScenarioDetail();
			}
			else if (m_curMode == DiaryUIMode.Memory)
			{
				m_memoryCtrl.UpdateView();
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			UIProcess uIProcess = m_mainCtrl.CreateUIProcess(_1: true);
			DelayPlayProcess(uIProcess, 0uL);
		}
		UpdateRedPoint();
		m_playerCurrency.SetActiveSafely(_1: false);
		m_mainCtrl.InitMode(m_curMode);
		if (m_curMode == DiaryUIMode.Chapter || m_curMode == DiaryUIMode.Scenario)
		{
			if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ReceiveChapterReward))
			{
				m_mainCtrl.UpdateChapterDetail();
			}
			else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.OperationUpdate) || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ReceiveGroupReward))
			{
				m_mainCtrl.UpdateScenarioDetail();
			}
			else
			{
				m_mainCtrl.UpdateView();
			}
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				m_mainCtrl.ChapterOrStoryFirstOpen();
			}
		}
		else if (m_curMode == DiaryUIMode.Memory)
		{
			m_memoryCtrl.UpdateView();
			m_playerCurrency.SetActiveSafely(_1: true);
		}
		if (m_memoryListCtrl.gameObject.activeInHierarchy)
		{
			m_memoryListCtrl.UpateInfo();
		}
	}

	private void InitFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentReturnable uIIntentReturnable)
		{
			m_curMode = uIIntentReturnable.GetStructParam<DiaryUIMode>("DiaryUIMode");
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void UpdateRedPoint()
	{
		CampDiaryUtils.UpdateRedPoint();
		RedPointComponent[] componentsInChildren = m_mainCtrl.GetComponentsInChildren<RedPointComponent>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i]._0024cpb();
		}
	}

	private void CampDiaryMemoryListUIContrloller_OnItemCb(CampDiaryMemoryItemUIController _1)
	{
		ConfigDataOperationInCamp inCampConf = _1.InCampConf;
		if (inCampConf.DialogueID > 0)
		{
			DialogUITask.StartDialogUITask(inCampConf.DialogueID, DialogCallType.Normal, delegate
			{
				CampDiaryMemoryListUIContrloller_CampDialog(_1.InCampConf);
				m_mainCtrl.SetDialogBg(_1: false);
			});
			m_mainCtrl.SetDialogBg(_1: true);
		}
	}

	public void CampDiaryMemoryListUIContrloller_CampDialog(ConfigDataOperationInCamp _1)
	{
		int iD = _1.ID;
		_ = _1.CharInCampId;
		if (m_playerContext.GamePlayer._0024cGD(iD))
		{
			m_mainCtrl.SetDialogBg(_1: true);
			DialogUITask.StartDialogUITask(_1.DialogueID, DialogCallType.Normal, delegate
			{
				m_mainCtrl.SetDialogBg(_1: false);
			});
			return;
		}
		m_mainCtrl.SetDialogBg(_1: true);
		DialogUITask.StartDialogUITask(_1.DialogueID, DialogCallType.Normal, delegate
		{
			CampDiaryCampDialogNet(_1);
			m_mainCtrl.SetDialogBg(_1: false);
		});
	}

	private void CampDiaryCampDialogNet(ConfigDataOperationInCamp _1)
	{
		CampDialogNetTask campDialogNetTask = new CampDialogNetTask(_1.ID, _1.CharInCampId);
		campDialogNetTask.EventOnStop += (Task task) =>
		{
			if ((task as CampDialogNetTask).Result == 0)
			{
				Singleton<EventManager>.Instance._0024RNb(EventID.Cam_Diary_Exp_Add);
				EnablePipelineStateMask(PipeLineStateMaskType.OperationUpdate);
				StartUpdatePipeLine();
			}
		};
		campDialogNetTask.Start();
	}

	private void CampDiaryUIController_OnReceiveChapterReward(ConfigDataWayPointChapterInfo _1)
	{
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024prD(_1.ID, out _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		CampChapterRewardNetTask campChapterRewardNetTask = new CampChapterRewardNetTask(_1.ID);
		campChapterRewardNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is CampChapterRewardNetTask campChapterRewardNetTask2))
			{
				Debug.LogError("CampChapterRewardNetTask == null");
			}
			else if (campChapterRewardNetTask2.Result == 0)
			{
				if (campChapterRewardNetTask2.m_rewardItems.Count > 0)
				{
					ShowRewardUITask.StartUITask(campChapterRewardNetTask2.m_rewardItems);
				}
				Singleton<EventManager>.Instance._0024RNb(EventID.Cam_Diary_Exp_Add);
				EnablePipelineStateMask(PipeLineStateMaskType.ReceiveChapterReward);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(campChapterRewardNetTask2.Result);
			}
		};
		campChapterRewardNetTask.Start();
	}

	private void CampDiaryUIController_OnReceiveGroupReward(ConfigDataCampDiaryScenarioGroup _1)
	{
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024fGD(_1.ID, out _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		CampGroupRewardNetTask campGroupRewardNetTask = new CampGroupRewardNetTask(_1.ID);
		campGroupRewardNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is CampGroupRewardNetTask campGroupRewardNetTask2))
			{
				Debug.LogError("ArenaOpponentAttackReqNetTask == null");
			}
			else if (campGroupRewardNetTask2.Result == 0)
			{
				if (campGroupRewardNetTask2.m_rewardItems.Count > 0)
				{
					ShowRewardUITask.StartUITask(campGroupRewardNetTask2.m_rewardItems);
				}
				Singleton<EventManager>.Instance._0024RNb(EventID.Cam_Diary_Exp_Add);
				EnablePipelineStateMask(PipeLineStateMaskType.ReceiveGroupReward);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(campGroupRewardNetTask2.Result);
			}
		};
		campGroupRewardNetTask.Start();
	}

	public void CampDiaryUIController_ShowItemApproach(ItemType _1, int _1, int _1)
	{
		ItemGetApproachUITask.StartFromCurrency(_1, _1, m_currIntent);
	}

	private void CleanCache()
	{
		m_curMode = DiaryUIMode.Chapter;
		m_mainCtrl.CleanCache();
	}

	private void CampDiaryUIController_OnClose()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			CleanCache();
			Pause();
			if (CampBookUITask.Instance != null)
			{
				CampBookUITask.Instance.Pause();
			}
			ReturnPrevUITask();
		});
	}

	private void CampDiaryUIController_ModeChange(DiaryUIMode _1)
	{
		if (m_curMode != _1)
		{
			m_curMode = _1;
			EnablePipelineStateMask(PipeLineStateMaskType.UIModeChg);
			StartUpdatePipeLine();
		}
	}

	private void CampDiaryMemoryUIController_ShowList(List<ConfigDataOperationInCamp> _1, MemoryBtnType _1)
	{
		m_memoryListCtrl.ShowView(_1, _1);
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}
}
