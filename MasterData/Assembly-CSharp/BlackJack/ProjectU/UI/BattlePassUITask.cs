using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattlePassUITask(string _1) : UITask(_1)
{
	protected enum PipeLineStateMaskType
	{
		ChangeMode,
		ResetScrollView
	}

	private BattlePassUIController m_mainCtrl;

	private BattlePassMissionUIController m_missionCtrl;

	private BattlePassLevelPurchaseUIController m_levelPurchaseCtrl;

	private int m_battlePassId;

	private MissionType m_curMissionType;

	private List<MissionType> m_missionTypeList;

	private int m_curLevel;

	private ILBOperationalActivityBase m_activityInstance;

	private List<ConfigDataBattlePassLevelInfo> m_battlePassLevelInfo = new List<ConfigDataBattlePassLevelInfo>();

	private List<BagItem> m_curPurchaseLevelRewardList = new List<BagItem>();

	private readonly List<ILBGamePlayerProcessingMissionBase> m_processingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private readonly List<ConfigDataMissionInfo> m_completedMissionList = new List<ConfigDataMissionInfo>();

	private const string m_overviewMode = "OverviewMode";

	private const string m_missionPanelMode = "MissionPanel";

	private const string m_levelPurchasePanelMode = "LevelPurchasePanelMode";

	private static string ParamKey_MissionList = "MissionList";

	private static string ParamKey_BattlePassId = "BattlePassId";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattlePassUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePassPrefab_ABS/BattlePassUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattlePassUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattlePassUIController"),
			m_ctrlName = "BattlePassUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "BattlePassUILayer",
			m_attachPath = "./Component/MissionPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattlePassMissionUIController"),
			m_ctrlName = "BattlePassMissionUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "BattlePassUILayer",
			m_attachPath = "./Component/BuyLevelPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattlePassLevelPurchaseUIController"),
			m_ctrlName = "BattlePassLevelPurchaseUIController"
		}
	};

	public static string TaskName = "BattlePassUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void UpdateRedPoint()
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		List<int>  = new List<int>();
		int _2 = 0;
		obj.GamePlayer._0024nJD(out , out _2);
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_BATTLEPASS_GETREWARD, .Count);
		int battlePassMissionComCount = BattlePassUtil.GetBattlePassMissionComCount(MissionType.MissionType_BattlePassDaily);
		string text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_BATTLEPASS_MISSION_Tab), MissionType.MissionType_BattlePassDaily.ToString());
		Singleton<RedPointSystem>.Instance._0024ppb(text, battlePassMissionComCount);
		battlePassMissionComCount = BattlePassUtil.GetBattlePassMissionComCount(MissionType.MissionType_BattlePassWeekly);
		text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_BATTLEPASS_MISSION_Tab), MissionType.MissionType_BattlePassWeekly.ToString());
		Singleton<RedPointSystem>.Instance._0024ppb(text, battlePassMissionComCount);
		battlePassMissionComCount = BattlePassUtil.GetBattlePassMissionComCount(MissionType.MissionType_BattlePass);
		text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_BATTLEPASS_MISSION_Tab), MissionType.MissionType_BattlePass.ToString());
		Singleton<RedPointSystem>.Instance._0024ppb(text, battlePassMissionComCount);
	}

	public static void StartUITask(UIIntent _1, Action<bool> _1 = null)
	{
		List<MissionType> list = new List<MissionType>
		{
			MissionType.MissionType_BattlePassDaily,
			MissionType.MissionType_BattlePassWeekly,
			MissionType.MissionType_BattlePass
		};
		int curBattlePassId = BattlePassUtil.GetCurBattlePassId();
		if (!BattlePassUtil.IsBattlePassOpen())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			Debug.Log("BattlePassUITask.StartUITask BattlePass is not running");
			return;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam(ParamKey_MissionList, list);
		uIIntentReturnable.SetParam(ParamKey_BattlePassId, curBattlePassId);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) is BattlePassUITask))
		{
			Debug.LogError("BattlePassUITask.StartUITask start fail");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_buyLevelButton", null);
			m_mainCtrl.SetButtonClickListener("m_showMissionPanelButton", null);
			m_mainCtrl.SetButtonClickListener("m_activeButton", null);
			m_mainCtrl.SetButtonClickListener("m_getRewardButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.EventOnRewardIconClick -= OnBattlePassPurchaseButtonClick;
		}
		if (m_missionCtrl != null)
		{
			m_missionCtrl.SetButtonClickListener("m_backButton", null);
			m_missionCtrl.SetButtonClickListener("m_backBGButton", null);
			m_missionCtrl.EventOnGetRewardButtonClick -= OnGetMissionRewardButtonClick;
			m_missionCtrl.EventOnSwitchMissionType -= OnSwitchMissionType;
			m_missionCtrl.EventOnMissionItemGoToButtonClickCallBack -= OnMissionItemGoToButtonClickCallBack;
		}
		if (m_levelPurchaseCtrl != null)
		{
			m_levelPurchaseCtrl.SetButtonClickListener("m_backButton", null);
			m_levelPurchaseCtrl.EventOnConfirmButtonClick -= OnLevelPurchaseConfirmButtonClick;
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length >= 3)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BattlePassUIController;
			m_missionCtrl = m_uiCtrlArray[1] as BattlePassMissionUIController;
			m_levelPurchaseCtrl = m_uiCtrlArray[2] as BattlePassLevelPurchaseUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_buyLevelButton", OnBuyLevelButtonClick);
			m_mainCtrl.SetButtonClickListener("m_showMissionPanelButton", OnShowMissionPanelButtonClick);
			m_mainCtrl.SetButtonClickListener("m_activeButton", OnBattlePassPurchaseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_getRewardButton", OnGetAllRewardButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.EventOnRewardIconClick += OnBattlePassPurchaseButtonClick;
		}
		if (m_missionCtrl != null)
		{
			m_missionCtrl.SetButtonClickListener("m_backButton", OnMissionPanelBackButtonClick);
			m_missionCtrl.SetButtonClickListener("m_backBGButton", OnMissionPanelBackButtonClick);
			m_missionCtrl.SetButtonClickListener("m_allMissionCompButton", OnGetAllMissionRewardButtonClick);
			m_missionCtrl.EventOnGetRewardButtonClick += OnGetMissionRewardButtonClick;
			m_missionCtrl.EventOnSwitchMissionType += OnSwitchMissionType;
			m_missionCtrl.EventOnMissionItemGoToButtonClickCallBack += OnMissionItemGoToButtonClickCallBack;
			m_missionCtrl.InitTabListMissionType(m_missionTypeList);
		}
		if (m_levelPurchaseCtrl != null)
		{
			m_levelPurchaseCtrl.SetButtonClickListener("m_backButton", OnLevelPurchaseBackButtonClick);
			m_levelPurchaseCtrl.EventOnConfirmButtonClick += OnLevelPurchaseConfirmButtonClick;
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
		switch (m_currMode)
		{
		case "OverviewMode":
			CollectOverviewPanelDynamicRes(list);
			break;
		case "MissionPanel":
			CollectMissionPanelDynamicRes(list);
			break;
		case "LevelPurchasePanelMode":
			CollectLevelPurchasePanelDynamicRes(list);
			break;
		}
		return list;
	}

	private void CollectOverviewPanelDynamicRes(List<string> _1)
	{
		foreach (ConfigDataBattlePassLevelInfo item in m_battlePassLevelInfo)
		{
			foreach (ItemInfo levelRewardItem in BattlePassUtil.GetLevelRewardItemList(m_battlePassId, item, _1: false))
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(levelRewardItem.ItemId);
				_1.Add(configDataItemInfo.ItemIcon);
			}
		}
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(m_battlePassId);
		ConfigDataBattlePassActivationShowInfo configDataBattlePassActivationShowInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassActivationShowInfo(configDataBattlePassInfo.NormalActivationShowID);
		_1.Add(configDataBattlePassInfo.FreeActivationIcon);
		_1.Add(configDataBattlePassActivationShowInfo.Icon);
	}

	private void CollectMissionPanelDynamicRes(List<string> _1)
	{
		List<int> list = new List<int>();
		foreach (ILBGamePlayerProcessingMissionBase processingMission in m_processingMissions)
		{
			list.Add(processingMission._0024SHe());
		}
		foreach (ConfigDataMissionInfo completedMission in m_completedMissionList)
		{
			list.Add(completedMission.ID);
		}
		foreach (int item in list)
		{
			ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(GameStaticVar.gamePlayer._0024SXD(item));
			if (configDataDropGroupInfo == null)
			{
				continue;
			}
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataDropGroupInfo.ID, out var _2);
			foreach (BagItem item2 in _2)
			{
				_1.Add(UIUtility.GetItemIcon(item2.m_itemId, item2.m_type));
			}
		}
	}

	private void CollectLevelPurchasePanelDynamicRes(List<string> _1)
	{
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_battlePassLevelInfo.Clear();
			foreach (KeyValuePair<int, ConfigDataBattlePassLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBattlePassLevelInfo())
			{
				if (item.Value.BattlePassId == m_battlePassId)
				{
					m_battlePassLevelInfo.Add(item.Value);
				}
			}
			m_battlePassLevelInfo.Sort(LevelCompare);
			List<MissionType> list = new List<MissionType>();
			foreach (MissionType missionType in m_missionTypeList)
			{
				if (IsValidMissionType(missionType))
				{
					list.Add(missionType);
				}
			}
			m_missionTypeList = list;
			m_curMissionType = ((m_missionTypeList.Count == 0) ? MissionType.MissionType_BattlePass : list.get_Item(0));
		}
		switch (m_currMode)
		{
		case "OverviewMode":
			UpdateOverviewDataCache();
			break;
		case "MissionPanel":
			UpdateMissionPanelDataCache();
			break;
		case "LevelPurchasePanelMode":
			UpdateLevelPurchaseDataCache();
			break;
		}
	}

	private int LevelCompare(ConfigDataBattlePassLevelInfo _1, ConfigDataBattlePassLevelInfo _1)
	{
		return _1.Level - _1.Level;
	}

	private bool IsValidMissionType(MissionType _1)
	{
		HashSet<int> hashSet = new HashSet<int>(ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(m_battlePassId).MissionList);
		IEnumerable<ILBGamePlayerProcessingMissionBase> enumerable = m_playerContext.GamePlayer._0024lxD(_1);
		IEnumerable<int> enumerable2 = m_playerContext.GamePlayer._0024LxD();
		foreach (ILBGamePlayerProcessingMissionBase item in enumerable)
		{
			if (hashSet.Contains(item._0024SHe()))
			{
				return true;
			}
		}
		foreach (int item2 in enumerable2)
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item2);
			if (configDataMissionInfo != null && configDataMissionInfo.MissionType == _1 && hashSet.Contains(item2))
			{
				return true;
			}
		}
		return false;
	}

	private void UpdateOverviewDataCache()
	{
		m_curLevel = m_playerContext.GamePlayer._0024oJD();
	}

	private void UpdateMissionPanelDataCache()
	{
		HashSet<int> hashSet = new HashSet<int>(ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(m_battlePassId).MissionList);
		IEnumerable<ILBGamePlayerProcessingMissionBase> enumerable = m_playerContext.GamePlayer._0024lxD(m_curMissionType);
		IEnumerable<int> enumerable2 = m_playerContext.GamePlayer._0024LxD();
		List<ILBGamePlayerProcessingMissionBase> list = new List<ILBGamePlayerProcessingMissionBase>();
		List<ILBGamePlayerProcessingMissionBase> list2 = new List<ILBGamePlayerProcessingMissionBase>();
		Dictionary<int, ILBGamePlayerProcessingMissionBase> dictionary = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();
		Dictionary<int, ILBGamePlayerProcessingMissionBase> dictionary2 = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();
		m_processingMissions.Clear();
		m_completedMissionList.Clear();
		foreach (ILBGamePlayerProcessingMissionBase item in enumerable)
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024RHe();
			if (configDataMissionInfo == null || (!item._0024tHe() && configDataMissionInfo.IsClientHide) || !hashSet.Contains(item._0024SHe()))
			{
				continue;
			}
			if (item._0024tHe())
			{
				int groupId = configDataMissionInfo.GroupId;
				if (groupId != 0)
				{
					if (dictionary.ContainsKey(groupId))
					{
						if (dictionary.TryGetValue(groupId, out var value) && value._0024SHe() > configDataMissionInfo.ID)
						{
							dictionary.set_Item(groupId, item);
						}
					}
					else
					{
						dictionary.Add(groupId, item);
					}
				}
				else
				{
					list.Add(item);
				}
				continue;
			}
			int groupId2 = configDataMissionInfo.GroupId;
			if (groupId2 != 0)
			{
				if (dictionary2.ContainsKey(groupId2))
				{
					if (dictionary2.TryGetValue(groupId2, out var value2) && value2._0024SHe() > configDataMissionInfo.ID)
					{
						dictionary2.set_Item(groupId2, item);
					}
				}
				else
				{
					dictionary2.Add(groupId2, item);
				}
			}
			else
			{
				list2.Add(item);
			}
		}
		foreach (KeyValuePair<int, ILBGamePlayerProcessingMissionBase> item2 in dictionary)
		{
			list.Add(item2.Value);
		}
		foreach (KeyValuePair<int, ILBGamePlayerProcessingMissionBase> item3 in dictionary2)
		{
			list2.Add(item3.Value);
		}
		list.Sort(MissionCompare);
		list2.Sort(MissionCompare);
		m_processingMissions.AddRange(list);
		m_processingMissions.AddRange(list2);
		foreach (int item4 in enumerable2)
		{
			ConfigDataMissionInfo configDataMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item4);
			if (configDataMissionInfo2 != null && configDataMissionInfo2.MissionType == m_curMissionType && hashSet.Contains(item4))
			{
				m_completedMissionList.Add(configDataMissionInfo2);
			}
		}
	}

	private int MissionCompare(ILBGamePlayerProcessingMissionBase _1, ILBGamePlayerProcessingMissionBase _1)
	{
		return _1._0024RHe().SortId - _1._0024RHe().SortId;
	}

	private void UpdateLevelPurchaseDataCache()
	{
	}

	protected override void UpdateView()
	{
		UIProcess uIProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			uIProcess.AddChild(GetImmediatelyCloseUIProcess(m_currMode));
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeMode))
		{
			uIProcess.AddChild(GetModeChangeUIProcess(m_currMode));
		}
		switch (m_currMode)
		{
		case "OverviewMode":
			UpdateMainPanel();
			break;
		case "MissionPanel":
			UpdateMissionPanel();
			break;
		case "LevelPurchasePanelMode":
			UpdateLevelPurchasePanel();
			break;
		}
		UpdateRedPoint();
		if (uIProcess != null)
		{
			PlayUIProcess(uIProcess);
		}
	}

	protected override void UpdateViewEnd()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			int num = BattlePassUtil.GetActivityInfo()?._0024pIe() ?? 0;
			int  = 0;
			m_playerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BattlePass, 0, out );
			if ( != num)
			{
				OnBattlePassPurchaseButtonClick(null);
				m_playerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_BattlePass, 0);
				m_playerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_BattlePass, 0, num);
			}
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (!BattlePassUtil.IsBattlePassOpen())
		{
			TaskManager.Instance.FindTaskByName<BattlePassLevelUpUITask>(BattlePassLevelUpUITask.TaskName)?.Pause();
			TaskManager.Instance.FindTaskByName<BattlePassPurchaseUITask>(BattlePassPurchaseUITask.TaskName)?.Pause();
			OnBackButtonClick(null);
		}
		else if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateRewardPreview();
		}
	}

	private void UpdateMainPanel()
	{
		m_mainCtrl.UpdatePanel(m_battlePassId, m_curLevel, m_playerContext.GamePlayer._0024OJD(), m_battlePassLevelInfo, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ResetScrollView));
	}

	private void UpdateMissionPanel()
	{
		m_missionCtrl.UpdatePanel(m_curMissionType, m_missionTypeList, m_processingMissions, m_completedMissionList);
	}

	private void UpdateLevelPurchasePanel()
	{
		int level = m_battlePassLevelInfo.get_Item(m_battlePassLevelInfo.Count - 1).Level;
		m_levelPurchaseCtrl.UpdatePanel(m_curLevel, level, m_battlePassLevelInfo, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeMode));
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			List<MissionType> classParam = uIIntentCustom.GetClassParam<List<MissionType>>(ParamKey_MissionList);
			if (classParam != null && classParam.Count > 0)
			{
				m_missionTypeList = classParam;
				m_curMissionType = m_missionTypeList.get_Item(0);
			}
			m_battlePassId = uIIntentCustom.GetStructParam<int>(ParamKey_BattlePassId);
		}
		m_currMode = "OverviewMode";
		EnablePipelineStateMask(PipeLineStateMaskType.ChangeMode);
		EnablePipelineStateMask(PipeLineStateMaskType.ResetScrollView);
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}

	private void SwitchMode(string _1, bool _1 = false)
	{
		if (!(m_currMode == _1) || _1)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.ChangeMode);
			m_currMode = _1;
			StartUpdatePipeLine();
		}
	}

	private UIProcess GetModeChangeUIProcess(string _1)
	{
		switch (_1)
		{
		case "OverviewMode":
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				UIProcess showOrHideUIProcess = m_mainCtrl.GetShowOrHideUIProcess();
				showOrHideUIProcess.AddChild(m_mainCtrl.GetButtonGroupShowUIProcess());
				return showOrHideUIProcess;
			}
			return null;
		case "MissionPanel":
			return m_missionCtrl.GetShowOrHideUIProcess(true, false);
		case "LevelPurchasePanelMode":
			return m_levelPurchaseCtrl.GetShowOrHideUIProcess(true, false);
		default:
			return null;
		}
	}

	private UIProcess GetImmediatelyCloseUIProcess(string _1)
	{
		switch (_1)
		{
		case "OverviewMode":
		{
			UIProcess showOrHideUIProcess = m_missionCtrl.GetShowOrHideUIProcess(false, true);
			showOrHideUIProcess.AddChild(m_levelPurchaseCtrl.GetShowOrHideUIProcess(false, true));
			return showOrHideUIProcess;
		}
		case "MissionPanel":
			return m_levelPurchaseCtrl.GetShowOrHideUIProcess(false, true);
		case "LevelPurchasePanelMode":
			return m_missionCtrl.GetShowOrHideUIProcess(false, true);
		default:
			return null;
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_ShiZhiXi_0");
	}

	private void OnMissionItemGoToButtonClickCallBack(int _1)
	{
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
		if (configDataMissionInfo != null && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_DailyMission && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_None && WindowJump.CanOpenJumpFunction(configDataMissionInfo.GoToFunction, 0, 0, _1: true))
		{
			UIIntentReturnable prevIntent = m_currIntent as UIIntentReturnable;
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent
			{
				m_prevIntent = prevIntent
			};
			WindowJump.JumpTo(configDataMissionInfo.GoToFunction, windowJumpIntent, _1: true, Pause);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("BattlePassUITask.OnBackButtonClick");
		BattlePassPurchaseUITask.ClearAllSpine();
		ReturnPrevUITask();
		Pause();
	}

	private void OnLevelPurchaseBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("BattlePassUITask.OnLevelPurchaseBackButtonClick");
		PlayUIProcess(m_levelPurchaseCtrl.GetShowOrHideUIProcess(false, false));
		SwitchMode("OverviewMode");
	}

	private void OnMissionPanelBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("BattlePassUITask.OnMissionPanelBackButtonClick");
		PlayUIProcess(m_missionCtrl.GetShowOrHideUIProcess(false, false));
		SwitchMode("OverviewMode");
	}

	private void OnBuyLevelButtonClick(UIControllerBase _1)
	{
		Debug.Log("BattlePassUITask.OnBuyLevelButtonClick");
		if (m_playerContext.GamePlayer._0024oJD() < m_battlePassLevelInfo.get_Item(m_battlePassLevelInfo.Count - 1).Level)
		{
			SwitchMode("LevelPurchasePanelMode");
		}
	}

	private void OnShowMissionPanelButtonClick(UIControllerBase _1)
	{
		Debug.Log("BattlePassUITask.OnShowMissionPanelButtonClick");
		if (BattlePassUtil.IsBattlePassEnd())
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnchartedActivityEnded));
		}
		else
		{
			SwitchMode("MissionPanel");
		}
	}

	private void OnBattlePassPurchaseButtonClick(UIControllerBase _1)
	{
		Debug.Log("BattlePassUITask.OnBattlePassPurchaseButtonClick");
		BattlePassPurchaseUITask.StartUITask(m_currIntent, m_battlePassId, () =>
		{
			OpenLevelUpTask();
			SwitchMode("OverviewMode", _1: true);
		});
	}

	private void OnGetAllRewardButtonClick(UIControllerBase _1)
	{
		Debug.Log("BattlePassUITask.OnGetAllRewardButtonClick");
		int _2 = 0;
		if (BattlePassUtil.CanGetRewardButtonShow(out _2))
		{
			if (_2 == 3001)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BattlePassBagFullTip));
				return;
			}
			BattlePassGetRewardNetTask battlePassGetRewardNetTask = new BattlePassGetRewardNetTask();
			battlePassGetRewardNetTask.EventOnStop += (Task task) =>
			{
				if (task is BattlePassGetRewardNetTask battlePassGetRewardNetTask2)
				{
					if (battlePassGetRewardNetTask2.IsNetworkError)
					{
						Debug.LogError("BattlePassGetRewardNetTask.IsNetworkError");
					}
					else if (battlePassGetRewardNetTask2.Result == 0)
					{
						ShowRewardUITask.StartUITask(battlePassGetRewardNetTask2.RewardList);
						SwitchMode("OverviewMode");
						StartUpdatePipeLine();
					}
				}
			};
			battlePassGetRewardNetTask.Start();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
	}

	private void OnGetMissionRewardButtonClick(int _1)
	{
		Debug.Log("BattlePassUITask.OnGetMissionRewardButtonClick");
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = m_playerContext.GamePlayer._0024mxD(_1);
		if (iLBGamePlayerProcessingMissionBase._0024tHe() && iLBGamePlayerProcessingMissionBase._0024RHe().MissionType != MissionType.MissionType_BattlePass)
		{
			int totalWeeklyExp = BattlePassUtil.GetTotalWeeklyExp();
			int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_BattlePassMaxExpPerWeek);
			if (totalWeeklyExp >= num)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_BattlePassExpOutOfLimitTip);
				return;
			}
		}
		if (m_playerContext.GamePlayer._0024nXD(iLBGamePlayerProcessingMissionBase))
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip), () =>
			{
				MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = new MissionCompletedConfirmReqNetTask(_1);
				missionCompletedConfirmReqNetTask2.EventOnStop += OnMissionCompletedConfirmAck;
				missionCompletedConfirmReqNetTask2.Start();
			}, null);
		}
		else
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
			missionCompletedConfirmReqNetTask.EventOnStop += OnMissionCompletedConfirmAck;
			missionCompletedConfirmReqNetTask.Start();
		}
	}

	private void OnGetAllMissionRewardButtonClick(UIControllerBase _1)
	{
		Debug.Log("BattlePassUITask.OnGetAllMissionRewardButtonClick");
		MissionCompletedAllConfirmReqNetTask missionCompletedAllConfirmReqNetTask = new MissionCompletedAllConfirmReqNetTask(m_curMissionType);
		missionCompletedAllConfirmReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is MissionCompletedAllConfirmReqNetTask missionCompletedAllConfirmReqNetTask2))
			{
				Debug.LogError("MissionCompletedAllConfirmReqNetTask == null");
			}
			else if (missionCompletedAllConfirmReqNetTask2.IsNetworkError)
			{
				Debug.LogError("MissionCompletedAllConfirmReqNetTask.IsNetworkError");
			}
			else if (missionCompletedAllConfirmReqNetTask2.Result == 0)
			{
				if (missionCompletedAllConfirmReqNetTask2.Rewards.Count > 0)
				{
					ShowRewardUITask.StartUITask(missionCompletedAllConfirmReqNetTask2.Rewards, _1: false, () =>
					{
						OpenLevelUpTask();
					});
				}
				SwitchMode("MissionPanel", _1: true);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(missionCompletedAllConfirmReqNetTask2.Result);
			}
		};
		missionCompletedAllConfirmReqNetTask.Start();
	}

	private void OnSwitchMissionType(MissionType _1)
	{
		Debug.Log("BattlePassUITask.OnSwitchMissionType");
		if (!m_missionTypeList.Contains(_1))
		{
			Debug.LogError("BattlePassUITask.OnSwitchMissionType do not contain such missionType");
		}
		m_curMissionType = _1;
		SwitchMode("MissionPanel", _1: true);
	}

	private void OnLevelPurchaseConfirmButtonClick(int _1)
	{
		Debug.Log("BattlePassUITask.OnLevelPurchaseConfirmButtonClick");
		long _2 = 0L;
		int _3 = 0;
		if (!m_playerContext.GamePlayer._0024MJD(_1, out _2, out _3))
		{
			CommonUtility.ShowErrorCodeStringInfo(_3);
			if (_3 != 2008)
			{
				return;
			}
			ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, CurrencyType.CurrencyType_Crystal, m_currIntent, () =>
			{
				UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(TaskName, _1: false);
				if (uITaskBase != null && uITaskBase.State == TaskState.Running)
				{
					uITaskBase.Pause();
				}
			});
			return;
		}
		BattlePassLevelPurchaseNetTask battlePassLevelPurchaseNetTask = new BattlePassLevelPurchaseNetTask(_1);
		battlePassLevelPurchaseNetTask.EventOnStop += (Task task) =>
		{
			if (task is BattlePassLevelPurchaseNetTask battlePassLevelPurchaseNetTask2)
			{
				if (battlePassLevelPurchaseNetTask2.IsNetworkError)
				{
					Debug.LogError("BattlePassLevelPurchaseNetTask.IsNetworkError");
				}
				else if (battlePassLevelPurchaseNetTask2.Result == 0)
				{
					OpenLevelUpTask();
					PlayUIProcess(m_levelPurchaseCtrl.GetShowOrHideUIProcess(false, false));
				}
			}
		};
		battlePassLevelPurchaseNetTask.Start();
	}

	private bool IsAllMissionCompleted()
	{
		List<ILBGamePlayerProcessingMissionBase> list = new List<ILBGamePlayerProcessingMissionBase>();
		foreach (MissionType missionType in m_missionTypeList)
		{
			list.AddRange(m_playerContext.GamePlayer._0024lxD(missionType));
		}
		foreach (ILBGamePlayerProcessingMissionBase item in list)
		{
			if (item._0024tHe())
			{
				return false;
			}
		}
		return true;
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("BattlePassUITask.OnDescButtonClick");
		ILBOperationalActivityBase activityInfo = BattlePassUtil.GetActivityInfo();
		if (activityInfo != null)
		{
			ConfigDataOperationalActivityDescription configDataOperationalActivityDescription = ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(activityInfo._0024pIe());
			if (configDataOperationalActivityDescription != null)
			{
				FunctionDescUITask.StartTask(configDataOperationalActivityDescription);
			}
		}
	}

	private void OnMissionCompletedConfirmAck(Task _1)
	{
		if (!(_1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask == null");
		}
		else if (missionCompletedConfirmReqNetTask.IsNetworkError)
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask.IsNetworkError");
		}
		else if (missionCompletedConfirmReqNetTask.Result == 0)
		{
			if (missionCompletedConfirmReqNetTask.Rewards.Count > 0)
			{
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask.Rewards, _1: false, () =>
				{
					OpenLevelUpTask();
				});
			}
			SwitchMode("MissionPanel", _1: true);
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask.Result);
		}
	}

	private void OpenLevelUpTask()
	{
		if (m_curLevel >= m_playerContext.GamePlayer._0024oJD())
		{
			return;
		}
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(m_battlePassId);
		List<int> list = m_playerContext.GamePlayer._0024RJD(m_curLevel, m_playerContext.GamePlayer._0024oJD(), BattlePassUtil.IsPremiumPassActivated(m_battlePassId), m_curLevel);
		if (m_curLevel < configDataBattlePassInfo.LevelMax || (list != null && list.Count > 0))
		{
			BattlePassLevelUpUITask.StartUITask(m_currIntent, m_battlePassId, m_curLevel, m_playerContext.GamePlayer._0024oJD(), () =>
			{
				EnablePipelineStateMask(PipeLineStateMaskType.ResetScrollView);
				SwitchMode("OverviewMode", _1: true);
			});
		}
	}
}
