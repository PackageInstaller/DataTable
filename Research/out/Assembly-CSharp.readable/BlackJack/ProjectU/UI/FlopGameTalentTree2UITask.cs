using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FlopGameTalentTree2UITask(string p1) : UITask(typeof(FlopGameTalentTree2UITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		ChangeMode,
		RefreshCurMode
	}

	private FlopGameTalentTree2UIController m_mainCtrl;

	private int m_curFaBaoId;

	private int m_curMissionId;

	private int m_curGainId;

	private int m_curLevel;

	private int m_curLevelId;

	private List<int> m_faBaoIdList = new List<int>();

	private List<int> m_levelList = new List<int>();

	private List<int> m_missionList = new List<int>();

	private List<int> m_gainList = new List<int>();

	public const string m_mainMode = "Main";

	public const string m_levelMode = "Level";

	public const string m_missionMode = "Mission";

	public const string m_gainMode = "Gain";

	private const string m_bgResPath = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Slzm_ABS/Scene_Slzm_Graphic_Prefab.prefab";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FlopGameTalentTree2UILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTear2Prefab_ABS/DoorWithoutTears2MainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameTalentTree2UILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameTalentTree2UIController"),
			m_ctrlName = "FlopGameTalentTree2UIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FlopGameTalentTree2UITask StartUITask(UIIntent p1)
	{
		int p2 = 0;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_YunShan, out p2))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_YunShan);
			return null;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_YunShan, p2: false))
		{
			return null;
		}
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(FlopGameTalentTree2UITask).Name);
		FlopGameTalentTree2UITask obj = UIManager.Instance.StartUITask(p3, p2: true) as FlopGameTalentTree2UITask;
		if (obj == null)
		{
			Debug.LogError("start FlopGameTalentTree2UITask failed.");
		}
		return obj;
	}

	public override void InitlizeBeforeManagerStartIt()
	{
		base.InitlizeBeforeManagerStartIt();
		RegisterModesDefine("Main", "Main", "Level", "Mission", "Gain");
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_missionTab", null);
			m_mainCtrl.SetButtonClickListener("m_gainTab", null);
			m_mainCtrl.SetButtonClickListener("m_centerButton", null);
			m_mainCtrl.SetButtonClickListener("m_funcButton", null);
			m_mainCtrl.SetButtonClickListener("m_shiLianButton", null);
			m_mainCtrl.SetButtonClickListener("m_faBaoTaskButton", null);
			m_mainCtrl.EventOnFaBaoClick -= OnFaBaoButtonClick;
			m_mainCtrl.EventOnLevelRewardButtonClick -= OnLevelRewardClick;
			m_mainCtrl.EventOnFaBaoListItemClick -= OnFaBaoListItemClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FlopGameTalentTree2UIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_missionTab", OnMissionButtonClick);
			m_mainCtrl.SetButtonClickListener("m_gainTab", OnGainButtonClick);
			m_mainCtrl.SetButtonClickListener("m_centerButton", OnCenterButtonClick);
			m_mainCtrl.SetButtonClickListener("m_funcButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_shiLianButton", OnShiLianButtonClick);
			m_mainCtrl.SetButtonClickListener("m_faBaoTaskButton", OnFaBaoTaskButtonClick);
			m_mainCtrl.EventOnFaBaoClick += OnFaBaoButtonClick;
			m_mainCtrl.EventOnLevelRewardButtonClick += OnLevelRewardClick;
			m_mainCtrl.EventOnFaBaoListItemClick += OnFaBaoListItemClick;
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
		List<string> list = new List<string>();
		if (m_currPipeLineCtx.m_isInitPipeLine)
		{
			list.Add("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Slzm_ABS/Scene_Slzm_Graphic_Prefab.prefab");
		}
		foreach (ConfigDataFaBaoInfo value in ConfigDataLoader.Instance.GetAllConfigDataFaBaoInfo().Values)
		{
			list.Add(value.Spine);
		}
		return list;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_currMode = "Main";
			m_curLevel = GameStaticVar.gamePlayer._0024Mde();
			m_levelList.Clear();
			m_levelList.AddRange(ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo().Keys);
			m_levelList.Sort((int p1, int p2) => p2 - p1);
			m_curLevelId = (m_levelList.Any() ? m_levelList.Last() : 0);
			foreach (int level in m_levelList)
			{
				if (m_curLevel >= level)
				{
					m_curLevelId = level;
					break;
				}
			}
			m_faBaoIdList.Clear();
			m_faBaoIdList.AddRange(ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFaBaoFacultyInfo().Keys);
			EnablePipelineStateMask(PipeLineStateMaskType.ChangeMode);
		}
		if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeMode) && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshCurMode))
		{
			return;
		}
		if (m_currMode == "Mission")
		{
			m_missionList.Clear();
			ConfigDataTearlessGateFaBaoFacultyInfo configDataTearlessGateFaBaoFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(m_curFaBaoId);
			if (configDataTearlessGateFaBaoFacultyInfo == null)
			{
				return;
			}
			List<ConfigDataMissionInfo> list = new List<ConfigDataMissionInfo>();
			List<ConfigDataMissionInfo> list2 = new List<ConfigDataMissionInfo>();
			foreach (int missionId in configDataTearlessGateFaBaoFacultyInfo.MissionIds)
			{
				ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(missionId);
				if (configDataMissionInfo != null)
				{
					if (GameStaticVar.gamePlayer._0024oyD(missionId) != null)
					{
						list.Add(configDataMissionInfo);
					}
					else
					{
						list2.Add(configDataMissionInfo);
					}
				}
			}
			list.Sort((ConfigDataMissionInfo p1, ConfigDataMissionInfo p2) => p2.SortId - p1.SortId);
			list2.Sort((ConfigDataMissionInfo p1, ConfigDataMissionInfo p2) => p2.SortId - p1.SortId);
			foreach (ConfigDataMissionInfo item in list2)
			{
				m_missionList.Add(item.ID);
			}
			foreach (ConfigDataMissionInfo item2 in list)
			{
				m_missionList.Add(item2.ID);
			}
			m_curMissionId = (m_missionList.Any() ? m_missionList.get_Item(m_missionList.Count - 1) : 0);
		}
		else
		{
			if (!(m_currMode == "Gain"))
			{
				return;
			}
			m_gainList.Clear();
			m_curGainId = 0;
			int num = GameStaticVar.gamePlayer._0024YtD(m_curFaBaoId)._0024QOC();
			foreach (ConfigDataTearlessGateFaBaoLevelEffectInfo value in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFaBaoLevelEffectInfo().Values)
			{
				if (value.FaBaoId == m_curFaBaoId)
				{
					m_gainList.Add(value.ID);
				}
			}
			m_gainList.Sort((int p1, int p2) => p2 - p1);
			foreach (int gain in m_gainList)
			{
				ConfigDataTearlessGateFaBaoLevelEffectInfo configDataTearlessGateFaBaoLevelEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoLevelEffectInfo(gain);
				if (num >= configDataTearlessGateFaBaoLevelEffectInfo.Level)
				{
					m_curGainId = gain;
					break;
				}
			}
			if (m_curGainId == 0)
			{
				m_curGainId = (m_gainList.Any() ? m_gainList.get_Item(m_gainList.Count - 1) : 0);
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel(m_faBaoIdList, "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Slzm_ABS/Scene_Slzm_Graphic_Prefab.prefab");
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeMode))
		{
			m_mainCtrl.SwitchPanelState(m_currMode, IsCurFaBaoUnlock());
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshCurMode))
		{
			m_mainCtrl.RefreshPanelState(m_currMode, IsCurFaBaoUnlock());
		}
		switch (m_currMode)
		{
		case "Level":
			m_mainCtrl.UpdateLevelPanel(m_curLevel, m_levelList);
			break;
		case "Mission":
			m_mainCtrl.UpdateMissionPanel(m_curFaBaoId, m_curMissionId, m_missionList, IsCurFaBaoUnlock());
			break;
		case "Gain":
			m_mainCtrl.UpdateGainPanel(m_curFaBaoId, m_curGainId, m_gainList, IsCurFaBaoUnlock());
			break;
		default:
			m_mainCtrl.UpdateMainPanel(m_curLevel);
			break;
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true, m_currMode));
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeMode))
		{
			UIProcess modeChangeUIProcess = m_mainCtrl.GetModeChangeUIProcess(m_currMode);
			if (modeChangeUIProcess != null)
			{
				PlayUIProcess(modeChangeUIProcess);
			}
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("FlopGameTalentTree2UITask.OnBackButtonClick");
		if (m_currMode != "Main")
		{
			SwitchMode("Main");
			return;
		}
		m_mainCtrl.CloseAllPanel();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("FlopGameTalentTree2UITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_TearlessGateTalent2);
	}

	private void OnMissionButtonClick(UIControllerBase p1)
	{
		Debug.Log("FlopGameTalentTree2UITask.OnMissionButtonClick");
		SwitchMode("Mission");
	}

	private void OnGainButtonClick(UIControllerBase p1)
	{
		Debug.Log("FlopGameTalentTree2UITask.OnMissionButtonClick");
		SwitchMode("Gain");
	}

	private void OnCenterButtonClick(UIControllerBase p1)
	{
		Debug.Log("FlopGameTalentTree2UITask.OnMissionButtonClick");
		SwitchMode("Level");
	}

	private void OnFaBaoButtonClick(int p1)
	{
		Debug.Log("FlopGameTalentTree2UITask.OnFaBaoButtonClick");
		if (!m_faBaoIdList.Contains(p1))
		{
			Debug.Log("FlopGameTalentTree2UITask.OnFaBaoButtonClick not contain faBaoId : {0}", p1);
		}
		m_curFaBaoId = p1;
		SelectFaBao(p1);
		SwitchMode("Mission");
	}

	private void OnFaBaoListItemClick(int p1)
	{
		Debug.Log("FlopGameTalentTree2UITask.OnFaBaoListItemClick");
		if (!m_currPipeLineCtx.m_isRuning && m_curFaBaoId != p1)
		{
			m_curFaBaoId = p1;
			SelectFaBao(p1);
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshCurMode);
			StartUpdatePipeLine();
		}
	}

	private void OnLevelRewardClick(int p1, GameObject p2)
	{
		Debug.Log("FlopGameTalentTree2UITask.OnLevelRewardClick");
		int totalLevelRewardDropId = FlopGameTalentTree2Util.GetTotalLevelRewardDropId(p1);
		if (totalLevelRewardDropId == 0)
		{
			return;
		}
		if (m_curLevel < p1)
		{
			List<ItemInfo> list = new List<ItemInfo>();
			UIUtility.AddItemInfoToListByDropGroup(totalLevelRewardDropId, list);
			ItemInfo itemInfo = ((list != null && list.Count > 0) ? list.get_Item(0) : null);
			if (itemInfo != null)
			{
				CommonItemIconUIController.ShowDefaultItemClickDesc(itemInfo.ItemType, itemInfo.ItemId, p2);
			}
			return;
		}
		ProcessRewardReceiveNetTask processRewardReceiveNetTask = new ProcessRewardReceiveNetTask(FlopGameTalentTree2Util.GetTotalLevelProgressRewardId(p1), p1);
		processRewardReceiveNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ProcessRewardReceiveNetTask processRewardReceiveNetTask2))
			{
				Debug.LogError($"FlopGameTalentTree2UITask networkError {task.GetType().Name}");
			}
			else if (processRewardReceiveNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(processRewardReceiveNetTask2.RewardItems);
				StartUpdatePipeLine();
			}
		};
		processRewardReceiveNetTask.Start();
	}

	private void OnShiLianButtonClick(UIControllerBase p1)
	{
		Debug.Log("FlopGameTalentTree2UITask.OnShiLianButtonClick");
		int p2 = 0;
		GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_TearlessGateTalent2, 0, out p2);
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(p2);
		if (configDataFaBaoInfo == null)
		{
			configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo((m_faBaoIdList.Count > 0) ? m_faBaoIdList.get_Item(0) : 0);
		}
		if (configDataFaBaoInfo != null)
		{
			OnFaBaoButtonClick(configDataFaBaoInfo.ID);
		}
	}

	private void OnFaBaoTaskButtonClick(UIControllerBase p1)
	{
		Debug.Log("FlopGameTalentTree2UITask.OnFaBaoTaskButtonClick");
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FaBao))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			FaBaoMainUITask.StartUITask(m_currIntent, () =>
			{
				Pause();
				UIUtility.UITaskLoadAllResCompleted(typeof(FaBaoMainUITask));
			});
		});
	}

	private bool IsCurFaBaoUnlock()
	{
		return GameStaticVar.gamePlayer._0024YtD(m_curFaBaoId)?._0024rOC() ?? false;
	}

	private void SelectFaBao(int p1)
	{
		GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_TearlessGateTalent2, 0);
		GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_TearlessGateTalent2, 0, p1);
	}

	private void SwitchMode(string p1, bool p2 = false)
	{
		if (!(m_currMode == p1) || p2)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.ChangeMode);
			m_currMode = p1;
			StartUpdatePipeLine();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}
}
