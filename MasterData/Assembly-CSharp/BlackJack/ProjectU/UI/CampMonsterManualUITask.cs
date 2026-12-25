using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class CampMonsterManualUITask(string p1) : UITask(typeof(CampDiaryUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		UIModeChg,
		PlayerLevelUp,
		MissionUpdate
	}

	private List<BagItem> m_bagItems = new List<BagItem>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "CampDiaryUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampPrefab_ABS/CampDiaryUIPrefabNEW.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CampDiaryLevelUpUILayer",
			m_layerResPath = ConstDefine.m_diaryLevelUpUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[6]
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
			m_attachLayerName = "CampDiaryLevelUpUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampDiaryLevelUpUIController"),
			m_ctrlName = "CampDiaryLevelUpUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CampDiaryUILayer",
			m_attachPath = "./Detail/CharInfoGroup",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampDiaryCharInfoUIController"),
			m_ctrlName = "CampDiaryCharInfoUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CampDiaryUILayer",
			m_attachPath = "./Detail/DetailGroup/MemeryPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampDiaryMemoryUIController"),
			m_ctrlName = "CampDiaryMemoryUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CampDiaryUILayer",
			m_attachPath = "./MemeryListPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampDiaryMemoryListUIContrloller"),
			m_ctrlName = "CampDiaryMemoryListUIContrloller"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CampDiaryUILayer",
			m_attachPath = "./Detail/DetailGroup/AchScrollView",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampDiaryAchUIController"),
			m_ctrlName = "CampDiaryAchUIController"
		}
	};

	private CampDiaryUIController m_mainCtrl;

	private UISceneLayer m_levelUpUILayer;

	private CampDiaryLevelUpUIController m_levelUpCtrl;

	private CampDiaryCharInfoUIController m_campDiaryCharInfoCtrl;

	private CampDiaryMemoryUIController m_memoryCtrl;

	private CampDiaryMemoryListUIContrloller m_memoryListCtrl;

	private DiaryUIMode m_curMode;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CampMonsterManualUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(CampMonsterManualUITask).Name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is CampMonsterManualUITask result))
		{
			Debug.LogError("start CampMonsterManualUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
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
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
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
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CampDiaryUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.EventOnClose += CampDiaryUIController_OnClose;
				m_mainCtrl.EventOnShowPanel += CampDiaryUIController_ModeChange;
			}
			m_levelUpCtrl = m_uiCtrlArray[1] as CampDiaryLevelUpUIController;
			if (m_layerArray.Length > 1 && m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
			{
				m_levelUpUILayer = m_layerArray[1] as UISceneLayer;
			}
			m_campDiaryCharInfoCtrl = m_uiCtrlArray[2] as CampDiaryCharInfoUIController;
			if (m_campDiaryCharInfoCtrl != null)
			{
				m_campDiaryCharInfoCtrl.EventOnLevelUp += CampDiaryCharInfoUIController_OnLevelUp;
			}
			m_memoryCtrl = m_uiCtrlArray[3] as CampDiaryMemoryUIController;
			if (m_memoryCtrl != null)
			{
				m_memoryCtrl.EventOnShowList += CampDiaryMemoryUIController_ShowList;
			}
			m_memoryListCtrl = m_uiCtrlArray[4] as CampDiaryMemoryListUIContrloller;
			if (m_memoryListCtrl != null)
			{
				m_memoryListCtrl.EventOnItemClickCb += CampDiaryMemoryListUIContrloller_OnItemCb;
			}
			if (m_levelUpCtrl != null)
			{
				m_levelUpCtrl.EventOnClose += LevelUp_OnCloseCb;
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnClose -= CampDiaryUIController_OnClose;
			m_mainCtrl.EventOnShowPanel -= CampDiaryUIController_ModeChange;
		}
		if (m_campDiaryCharInfoCtrl != null)
		{
			m_campDiaryCharInfoCtrl.EventOnLevelUp -= CampDiaryCharInfoUIController_OnLevelUp;
		}
		if (m_memoryCtrl != null)
		{
			m_memoryCtrl.EventOnShowList -= CampDiaryMemoryUIController_ShowList;
		}
		if (m_memoryListCtrl != null)
		{
			m_memoryListCtrl.EventOnItemClickCb -= CampDiaryMemoryListUIContrloller_OnItemCb;
		}
		if (m_levelUpCtrl != null)
		{
			m_levelUpCtrl.EventOnClose -= LevelUp_OnCloseCb;
		}
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_campDiaryCharInfoCtrl.ShowView();
		if (m_curMode == DiaryUIMode.Chapter)
		{
			m_mainCtrl.UpdateView();
		}
		else if (m_curMode == DiaryUIMode.Memory)
		{
			m_memoryCtrl.UpdateView();
		}
		if (m_memoryListCtrl.gameObject.activeInHierarchy)
		{
			m_memoryListCtrl.UpateInfo();
		}
		UpdateRedPoint();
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
		RedPointComponent[] componentsInChildren = m_mainCtrl.GetComponentsInChildren<RedPointComponent>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i]._0024nPb();
		}
	}

	private void CampDiaryCharInfoUIController_OnLevelUp(List<BagItem> p1)
	{
		CampPlayerLevelUpNetTask campPlayerLevelUpNetTask = new CampPlayerLevelUpNetTask();
		campPlayerLevelUpNetTask.EventOnStop += (Task task) =>
		{
			CampPlayerLevelUpNetTask campPlayerLevelUpNetTask2 = task as CampPlayerLevelUpNetTask;
			if (campPlayerLevelUpNetTask2.Result == 0)
			{
				ShowLevelUpReward(p1);
				PlayUIProcess(m_campDiaryCharInfoCtrl.CreateShowUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
				{
					EnablePipelineStateMask(PipeLineStateMaskType.PlayerLevelUp);
					StartUpdatePipeLine();
				});
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(campPlayerLevelUpNetTask2.Result);
			}
		};
		campPlayerLevelUpNetTask.Start();
	}

	private void CampDiaryMemoryListUIContrloller_OnItemCb(CampDiaryMemoryItemUIController p1)
	{
		ConfigDataOperationInCamp inCampConf = p1.InCampConf;
		if (inCampConf.DialogueID > 0)
		{
			DialogUITask.StartDialogUITask(inCampConf.DialogueID, DialogCallType.Normal, (int num) =>
			{
				CampDiaryMemoryListUIContrloller_CampDialog(p1);
				m_mainCtrl.SetDialogBg(p1: false);
			});
			m_mainCtrl.SetDialogBg(p1: true);
		}
		else
		{
			CampDiaryMemoryListUIContrloller_CampDialog(p1);
		}
	}

	private void CampDiaryMemoryListUIContrloller_CampDialog(CampDiaryMemoryItemUIController p1)
	{
	}

	private void CampDiaryAch_MissionCompletedConfirmReq(int p1)
	{
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(p1);
		missionCompletedConfirmReqNetTask.EventOnStop += OnMissionCompletedConfirmAck;
		missionCompletedConfirmReqNetTask.Start();
	}

	private void OnMissionCompletedConfirmAck(Task p1)
	{
		if (!(p1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
		{
			Debug.LogError("ArenaOpponentAttackReqNetTask == null");
		}
		else if (missionCompletedConfirmReqNetTask.IsNetworkError)
		{
			Debug.LogError("ArenaOpponentAttackReqNetTask.IsNetworkError");
		}
		else if (missionCompletedConfirmReqNetTask.Result == 0)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.MissionUpdate);
			StartUpdatePipeLine();
			if (missionCompletedConfirmReqNetTask.Rewards.Count > 0)
			{
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask.Rewards);
			}
		}
	}

	private void CleanCache()
	{
		m_curMode = DiaryUIMode.Chapter;
		m_campDiaryCharInfoCtrl.ResetPercent();
	}

	private void CampDiaryUIController_OnClose()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			CleanCache();
			Pause();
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

	private void ShowLevelUpReward(List<BagItem> p1)
	{
		m_bagItems.Clear();
		m_bagItems.AddRange(p1);
		if (m_levelUpUILayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_levelUpUILayer);
		}
		m_levelUpCtrl.ShowView();
	}

	private void LevelUp_OnCloseCb()
	{
		if (m_bagItems.Count > 0)
		{
			ShowRewardUITask.StartUITask(m_bagItems);
		}
		if (m_levelUpUILayer != null && m_levelUpUILayer.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(m_levelUpUILayer);
		}
	}

	private void ShowLevelUpController()
	{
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
