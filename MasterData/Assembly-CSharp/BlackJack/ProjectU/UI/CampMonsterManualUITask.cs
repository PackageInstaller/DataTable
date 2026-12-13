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

public sealed class CampMonsterManualUITask(string _1) : UITask(typeof(CampDiaryUITask).Name)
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

	public static CampMonsterManualUITask StartUITask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CampMonsterManualUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is CampMonsterManualUITask result))
		{
			Debug.LogError("start CampMonsterManualUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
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
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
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
		int num = m_playerContext.GamePlayer._0024ulD();
		ConfigDataPlayerCampLevelInfo configDataPlayerCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerCampLevelInfo(num);
		if (configDataPlayerCampLevelInfo != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataPlayerCampLevelInfo.Reward, out var );
			UIUtility.CollectItemsSprite(, m_assets);
		}
		if (m_curMode == DiaryUIMode.Memory)
		{
			int num2 = m_playerContext.GamePlayer._0024LDD();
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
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
		RedPointComponent[] componentsInChildren = m_mainCtrl.GetComponentsInChildren<RedPointComponent>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i]._0024Fpb();
		}
	}

	private void CampDiaryCharInfoUIController_OnLevelUp(List<BagItem> _1)
	{
		CampPlayerLevelUpNetTask campPlayerLevelUpNetTask = new CampPlayerLevelUpNetTask();
		campPlayerLevelUpNetTask.EventOnStop += (Task task) =>
		{
			CampPlayerLevelUpNetTask campPlayerLevelUpNetTask2 = task as CampPlayerLevelUpNetTask;
			if (campPlayerLevelUpNetTask2.Result == 0)
			{
				ShowLevelUpReward(_1);
				PlayUIProcess(m_campDiaryCharInfoCtrl.CreateShowUIProcess(), _1: true, delegate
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

	private void CampDiaryMemoryListUIContrloller_OnItemCb(CampDiaryMemoryItemUIController _1)
	{
		ConfigDataOperationInCamp inCampConf = _1.InCampConf;
		if (inCampConf.DialogueID > 0)
		{
			DialogUITask.StartDialogUITask(inCampConf.DialogueID, DialogCallType.Normal, delegate
			{
				CampDiaryMemoryListUIContrloller_CampDialog(_1);
				m_mainCtrl.SetDialogBg(_1: false);
			});
			m_mainCtrl.SetDialogBg(_1: true);
		}
		else
		{
			CampDiaryMemoryListUIContrloller_CampDialog(_1);
		}
	}

	private void CampDiaryMemoryListUIContrloller_CampDialog(CampDiaryMemoryItemUIController _1)
	{
	}

	private void CampDiaryAch_MissionCompletedConfirmReq(int _1)
	{
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
		missionCompletedConfirmReqNetTask.EventOnStop += OnMissionCompletedConfirmAck;
		missionCompletedConfirmReqNetTask.Start();
	}

	private void OnMissionCompletedConfirmAck(Task _1)
	{
		if (!(_1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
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
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			CleanCache();
			Pause();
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

	private void ShowLevelUpReward(List<BagItem> _1)
	{
		m_bagItems.Clear();
		m_bagItems.AddRange(_1);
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

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}
}
