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

public sealed class CampDiaryUITask(string p1) : UITask(typeof(CampDiaryUITask).Name)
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

	public static CampDiaryUITask StartUITask(UIIntent p1, DiaryUIMode p2 = DiaryUIMode.Chapter, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(CampDiaryUITask).Name);
		uIIntentReturnable.SetParam("DiaryUIMode", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) is CampDiaryUITask result))
		{
			Debug.LogError("start CampDiaryUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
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
		InitFromIntent(p1);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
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
		return base.OnNewIntent(p1, p2);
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
		int p = m_playerContext.GamePlayer._0024wmD();
		ConfigDataPlayerCampLevelInfo configDataPlayerCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerCampLevelInfo(p);
		if (configDataPlayerCampLevelInfo != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataPlayerCampLevelInfo.Reward, out var p2);
			UIUtility.CollectItemsSprite(p2, m_assets);
		}
		if (m_curMode == DiaryUIMode.Memory)
		{
			int num = m_playerContext.GamePlayer._0024NED();
			int count = ConfigDataLoader.Instance.GetAllConfigDataCampDiaryMemory().Values.Count;
			num = ((num > count) ? count : num);
			ConfigDataCampDiaryMemory configDataCampDiaryMemory = ConfigDataLoader.Instance.GetConfigDataCampDiaryMemory(num);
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

	private void AddCharHeadRes(List<int> p1, List<string> p2)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			string playerHeadIconImageName = UIUtility.GetPlayerHeadIconImageName(p1.get_Item(i));
			CollectSprite(p2, playerHeadIconImageName);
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
			m_mainCtrl.SetButtonClickListener("m_explainButton", (UIControllerBase p1) =>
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
		Singleton<EventManager>.Instance._0024wob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void UnregisterListener()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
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
			UIProcess p = m_mainCtrl.CreateUIProcess(p1: true);
			DelayPlayProcess(p, 0uL);
		}
		UpdateRedPoint();
		m_playerCurrency.SetActiveSafely(p2: false);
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
			m_playerCurrency.SetActiveSafely(p2: true);
		}
		if (m_memoryListCtrl.gameObject.activeInHierarchy)
		{
			m_memoryListCtrl.UpateInfo();
		}
	}

	private void InitFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentReturnable uIIntentReturnable)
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
			componentsInChildren[i]._0024nPb();
		}
	}

	private void CampDiaryMemoryListUIContrloller_OnItemCb(CampDiaryMemoryItemUIController p1)
	{
		ConfigDataOperationInCamp inCampConf = p1.InCampConf;
		if (inCampConf.DialogueID > 0)
		{
			DialogUITask.StartDialogUITask(inCampConf.DialogueID, DialogCallType.Normal, (int num) =>
			{
				CampDiaryMemoryListUIContrloller_CampDialog(p1.InCampConf);
				m_mainCtrl.SetDialogBg(p1: false);
			});
			m_mainCtrl.SetDialogBg(p1: true);
		}
	}

	public void CampDiaryMemoryListUIContrloller_CampDialog(ConfigDataOperationInCamp p1)
	{
		int iD = p1.ID;
		_ = p1.CharInCampId;
		if (m_playerContext.GamePlayer._0024CMD(iD))
		{
			m_mainCtrl.SetDialogBg(p1: true);
			DialogUITask.StartDialogUITask(p1.DialogueID, DialogCallType.Normal, (int num) =>
			{
				m_mainCtrl.SetDialogBg(p1: false);
			});
			return;
		}
		m_mainCtrl.SetDialogBg(p1: true);
		DialogUITask.StartDialogUITask(p1.DialogueID, DialogCallType.Normal, (int num) =>
		{
			CampDiaryCampDialogNet(p1);
			m_mainCtrl.SetDialogBg(p1: false);
		});
	}

	private void CampDiaryCampDialogNet(ConfigDataOperationInCamp p1)
	{
		CampDialogNetTask campDialogNetTask = new CampDialogNetTask(p1.ID, p1.CharInCampId);
		campDialogNetTask.EventOnStop += (Task task) =>
		{
			if ((task as CampDialogNetTask).Result == 0)
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.Cam_Diary_Exp_Add);
				EnablePipelineStateMask(PipeLineStateMaskType.OperationUpdate);
				StartUpdatePipeLine();
			}
		};
		campDialogNetTask.Start();
	}

	private void CampDiaryUIController_OnReceiveChapterReward(ConfigDataWayPointChapterInfo p1)
	{
		int p2 = 0;
		if (!m_playerContext.GamePlayer._0024IXD(p1.ID, out p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		CampChapterRewardNetTask campChapterRewardNetTask = new CampChapterRewardNetTask(p1.ID);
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
				Singleton<EventManager>.Instance._0024bOb(EventID.Cam_Diary_Exp_Add);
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

	private void CampDiaryUIController_OnReceiveGroupReward(ConfigDataCampDiaryScenarioGroup p1)
	{
		int p2 = 0;
		if (!m_playerContext.GamePlayer._0024FMD(p1.ID, out p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		CampGroupRewardNetTask campGroupRewardNetTask = new CampGroupRewardNetTask(p1.ID);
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
				Singleton<EventManager>.Instance._0024bOb(EventID.Cam_Diary_Exp_Add);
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

	public void CampDiaryUIController_ShowItemApproach(ItemType p1, int p2, int p3)
	{
		ItemGetApproachUITask.StartFromCurrency(p1, p2, m_currIntent);
	}

	private void CleanCache()
	{
		m_curMode = DiaryUIMode.Chapter;
		m_mainCtrl.CleanCache();
	}

	private void CampDiaryUIController_OnClose()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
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

	private void CampDiaryUIController_ModeChange(DiaryUIMode p1)
	{
		if (m_curMode != p1)
		{
			m_curMode = p1;
			EnablePipelineStateMask(PipeLineStateMaskType.UIModeChg);
			StartUpdatePipeLine();
		}
	}

	private void CampDiaryMemoryUIController_ShowList(List<ConfigDataOperationInCamp> p1, MemoryBtnType p2)
	{
		m_memoryListCtrl.ShowView(p1, p2);
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)p1);
	}
}
