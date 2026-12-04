#define LOG_PUBLISH
#define LOG_WARNING
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using CSnap.Math;
using CSnap.Performance;
using CSnap.Setting;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using Main.Client;
using UnityEngine;
using cfg.common;

namespace Model;

public class ModelSetting : ModelBase
{
	public static Dictionary<int, List<SettingWindowSubPageData>> AllConfigData = new Dictionary<int, List<SettingWindowSubPageData>>();

	private bool _settingConfigInitialized;

	public static string XGame_RepairOnlineData_Fail = "XGame_RepairOnlineData_Fail";

	private readonly List<string> _repair32664128List = new List<string> { "MiniMapPanelController", "SettingPanelController", "SpeakPanelController", "AudioPanelController", "OpenGuidePanelController", "BtnHUDChatPanelController" };

	private E_Room_Match_Type _matchType;

	public static readonly string OperationTypeKey = "XGame_OperationLayoutPlan_";

	private static Dictionary<string, OperationData> settingDict;

	private static int CurrentChoosePlan;

	private static string OperationVersion = "ver.1.0";

	private const string PosXString = "PosX";

	private const string PosYString = "PosY";

	private const string ScaleString = "Scale";

	private const string AlphaString = "Alpha";

	public void AllConfigInit()
	{
		ConfigurePageOperationData();
		ConfigurePageDisplayData();
		ConfigurePageAudioData();
		ConfigurePageAccountData();
		ConfigurePageOtherData();
		_settingConfigInitialized = true;
	}

	public void ConfigurePageOperationData()
	{
		if (!_settingConfigInitialized)
		{
			AllConfigData.set_Item(0, new SettingPageOperationConfig().Init());
		}
	}

	public void ConfigurePageDisplayData()
	{
		if (!_settingConfigInitialized)
		{
			AllConfigData.set_Item(1, new SettingPageDisplayConfig().Init());
		}
	}

	public void ConfigurePageAudioData()
	{
		if (!_settingConfigInitialized)
		{
			AllConfigData.set_Item(2, new SettingPageAudioConfig().Init());
		}
	}

	public void ConfigurePageAccountData()
	{
		AllConfigData.set_Item(3, new SettingPageAccountConfig().Init());
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.PlayerGuestRed);
	}

	public void ConfigurePageOtherData()
	{
		if (!_settingConfigInitialized)
		{
			AllConfigData.set_Item(4, new SettingPageLanguageConfig().Init());
		}
	}

	public void RepairOnlineData()
	{
		CSnapLogInstance.Publish("[ModelSetting] RepairOnlineData Active!");
		RepairMapBtn_SettingBtn_VoiceBtn_MicBtn_TipsBtn_ChatBtn();
	}

	private void RepairMapBtn_SettingBtn_VoiceBtn_MicBtn_TipsBtn_ChatBtn()
	{
		CSnapLogInstance.Publish("[ModelSetting] RepairOnlineData RepairMapBtn_SettingBtn_VoiceBtn_MicBtn_TipsBtn_ChatBtn");
		List<int> source = PbConfigManager.GetTables().TbSettingLayoutConfig.DataList.Select((SettingLayoutConfig data) => data.GroupId).Distinct().ToList();
		foreach (SettingCustomizeConfig data in PbConfigManager.GetTables().TbSettingCustomizeConfig.DataList)
		{
			string uIControlType = data.UIControlType;
			bool flag = _repair32664128List.Contains(uIControlType);
			foreach (int item in source.Where((int p) => p < 0))
			{
				if (flag)
				{
					SettingLayoutConfig settingLayoutConfig = PbConfigManager.GetTables().TbSettingLayoutConfig.Get(uIControlType, item);
					MigratePlayerPref(uIControlType, item, "PosX", settingLayoutConfig.PosX);
					MigratePlayerPref(uIControlType, item, "PosY", settingLayoutConfig.PosY);
					MigratePlayerPref(uIControlType, item, "Scale", settingLayoutConfig.Scale);
					MigratePlayerPref(uIControlType, item, "Alpha", settingLayoutConfig.Alpha);
				}
				else
				{
					MigratePlayerPref(uIControlType, item, "PosX");
					MigratePlayerPref(uIControlType, item, "PosY");
					MigratePlayerPref(uIControlType, item, "Scale");
					MigratePlayerPref(uIControlType, item, "Alpha");
				}
			}
		}
	}

	private void MigratePlayerPref(string panelName, int plan, string settingKey, float? defaultValue = null)
	{
		string playerPrefsWithUserId = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId($"{panelName}{plan}_{settingKey}");
		string operationPrefName = GetOperationPrefName(panelName, plan, settingKey);
		if (!(playerPrefsWithUserId == operationPrefName) && PlayerPrefs.HasKey(playerPrefsWithUserId))
		{
			float value = defaultValue ?? PlayerPrefs.GetFloat(playerPrefsWithUserId);
			PlayerPrefs.SetFloat(operationPrefName, value);
			PlayerPrefs.DeleteKey(playerPrefsWithUserId);
		}
	}

	protected override void Ctor()
	{
		Init();
	}

	protected override void Dtor()
	{
		DeInit();
	}

	protected override void OnReset()
	{
		_matchType = E_Room_Match_Type.Match;
	}

	public void SetMatchType(E_Room_Match_Type matchType)
	{
		_matchType = matchType;
	}

	public E_Room_Match_Type GetMatchType()
	{
		return _matchType;
	}

	public void Init()
	{
		Signals.Get<LoginWindowCustomerServiceNewMsg>().AddListener(OnCustomerServiceNewMsg);
		Signals.Get<AimModeChangeSignal>().AddListener(AimModeChange);
	}

	public void DeInit()
	{
		DeInitOperation();
		_settingConfigInitialized = false;
		Signals.Get<LoginWindowCustomerServiceNewMsg>().RemoveListener(OnCustomerServiceNewMsg);
		Signals.Get<AimModeChangeSignal>().RemoveListener(AimModeChange);
	}

	private void OnCustomerServiceNewMsg()
	{
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.CustomerServiceRed);
	}

	public static OperationData GetSettingDict(string screenId)
	{
		if (settingDict.TryGetValue(screenId, out var value))
		{
			return value;
		}
		return null;
	}

	public void DeInitOperation()
	{
		Signals.Get<OperationSettingChangeSignal>().RemoveListener(AddRegisterPanel);
		Signals.Get<NotifySettingControlInGameWindowChildPanel>().RemoveListener(HideInGameWindowControllerChildPanelByScreenId);
	}

	public void InitOperation()
	{
		if (settingDict == null)
		{
			settingDict = new Dictionary<string, OperationData>();
		}
		else
		{
			settingDict.Clear();
		}
		Signals.Get<OperationSettingChangeSignal>().AddListener(AddRegisterPanel);
		Signals.Get<NotifySettingControlInGameWindowChildPanel>().AddListener(HideInGameWindowControllerChildPanelByScreenId);
		CurrentChoosePlan = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(XGameSettingDefine.KXOperationLayoutPlanPrefs, getDefault: false);
		if (CurrentChoosePlan == 0)
		{
			using (List<SettingLayoutConfig>.Enumerator enumerator = PbConfigManager.GetTables().TbSettingLayoutConfig.DataList.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					CurrentChoosePlan = enumerator.Current.GroupId;
				}
			}
			PlayerPrefs.SetInt(CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(XGameSettingDefine.KXOperationLayoutPlanPrefs), CurrentChoosePlan);
		}
		bool flag = CurrentChoosePlan < 0;
		foreach (SettingCustomizeConfig data in PbConfigManager.GetTables().TbSettingCustomizeConfig.DataList)
		{
			string uIControlType = data.UIControlType;
			SettingLayoutConfig settingLayoutConfig = PbConfigManager.GetTables().TbSettingLayoutConfig.Get(uIControlType, CurrentChoosePlan);
			if (settingLayoutConfig != null)
			{
				SettingCustomizeConfig settingCustomizeConfig = PbConfigManager.GetTables().TbSettingCustomizeConfig.Get(uIControlType);
				float posX = settingLayoutConfig.PosX;
				float posY = settingLayoutConfig.PosY;
				float scale = settingLayoutConfig.Scale;
				float alpha = settingLayoutConfig.Alpha;
				bool hide = settingLayoutConfig.IsInvisible || settingCustomizeConfig.CanInvisible;
				int layer = data.Layer;
				if (flag)
				{
					string operationPrefName = GetOperationPrefName(uIControlType, CurrentChoosePlan, "PosX");
					if (PlayerPrefs.HasKey(operationPrefName))
					{
						posX = PlayerPrefs.GetFloat(operationPrefName);
					}
					operationPrefName = GetOperationPrefName(uIControlType, CurrentChoosePlan, "PosY");
					if (PlayerPrefs.HasKey(operationPrefName))
					{
						posY = PlayerPrefs.GetFloat(operationPrefName);
					}
					operationPrefName = GetOperationPrefName(uIControlType, CurrentChoosePlan, "Scale");
					if (PlayerPrefs.HasKey(operationPrefName))
					{
						scale = PlayerPrefs.GetFloat(operationPrefName);
					}
					operationPrefName = GetOperationPrefName(uIControlType, CurrentChoosePlan, "Alpha");
					if (PlayerPrefs.HasKey(operationPrefName))
					{
						alpha = PlayerPrefs.GetFloat(operationPrefName);
					}
				}
				settingDict.Add(uIControlType, new OperationData
				{
					Hide = hide,
					PosX = posX,
					PosY = posY,
					Scale = scale,
					Alpha = alpha,
					Layer = layer,
					Pivot = new Vector2(settingLayoutConfig.RealPivot.get_Item(0), settingLayoutConfig.RealPivot.get_Item(1)),
					AnchorTypeEnum = settingLayoutConfig.AnchorType
				});
			}
			else
			{
				CSnapLogInstance.Warning($"[SettingOperation] 该客制化界面没有对应的SettingLayoutConfig默认配置，界面名称为:{uIControlType} 当前CurrentChoosePlan：{CurrentChoosePlan}");
			}
		}
		if (CurrentChoosePlan >= 0)
		{
			return;
		}
		foreach (SettingLayoutConfig data2 in PbConfigManager.GetTables().TbSettingLayoutConfig.DataList)
		{
			if (data2.GroupId == CurrentChoosePlan && PbConfigManager.GetTables().TbSettingCustomizeConfig.Get(data2.UIControlType) == null)
			{
				CSnapLogInstance.Error("[SettingOperation] 该客制化界面存在对应的默认配置，但是没有对应的SettingCustomizeConfig客制化限制，界面名称为:" + data2.UIControlType);
			}
		}
	}

	public static string GetOperationPrefName(string panelName, int plan, string settingKey)
	{
		if (OperationVersion == "")
		{
			Debug.LogError("[ModelSetting] OperationVersion 为空字符串，如果不是为了测试，请检查代码！！！");
			return CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId($"{panelName}{plan}_{settingKey}");
		}
		return CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId($"{panelName}{plan}_{settingKey}_{OperationVersion}");
	}

	public static SettingLayoutConfig GetCurrentChooseDefaultConfig(string panelName)
	{
		return PbConfigManager.GetTables().TbSettingLayoutConfig.Get(panelName, CurrentChoosePlan);
	}

	public static void ResetAllSetting()
	{
		Signals.Get<OperationSettingResetSignal>().Dispatch(CurrentChoosePlan);
		Signals.Get<OperationSettingSelectSignal>().Dispatch("FirePanelController");
	}

	public static void SaveAllSetting()
	{
		List<SettingCustomizeConfig> dataList = PbConfigManager.GetTables().TbSettingCustomizeConfig.DataList;
		List<string> list = new List<string>();
		foreach (SettingCustomizeConfig item in dataList)
		{
			list.Add(item.UIControlType);
		}
		APanelController aPanelController = (APanelController)CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetPanelInstanceByScreenId("SettingBaseLayoutPanelController");
		if ((bool)aPanelController)
		{
			BaseSettingPanelController[] componentsInChildren = aPanelController.transform.GetComponentsInChildren<BaseSettingPanelController>();
			foreach (BaseSettingPanelController baseSettingPanelController in componentsInChildren)
			{
				string screenId = baseSettingPanelController.ScreenId;
				if (list.Contains(screenId))
				{
					PlayerPrefs.SetFloat(GetOperationPrefName(screenId, CurrentChoosePlan, "PosX"), baseSettingPanelController.transform.GetComponent<RectTransform>().anchoredPosition.x);
					PlayerPrefs.SetFloat(GetOperationPrefName(screenId, CurrentChoosePlan, "PosY"), baseSettingPanelController.transform.GetComponent<RectTransform>().anchoredPosition.y);
					PlayerPrefs.SetFloat(GetOperationPrefName(screenId, CurrentChoosePlan, "Scale"), baseSettingPanelController.transform.localScale.x);
					PlayerPrefs.SetFloat(GetOperationPrefName(screenId, CurrentChoosePlan, "Alpha"), baseSettingPanelController.transform.GetComponent<CanvasGroup>().alpha);
				}
			}
		}
		else
		{
			CSnapLogInstance.Error("Save Custom Operation Layout failed,InGameWindowController is not exist!");
		}
		Signals.Get<OperationSettingSaveSignal>().Dispatch();
	}

	public void AddRegisterPanel(string screenId)
	{
		if (settingDict.TryGetValue(screenId, out var value))
		{
			Signals.Get<OperationSettingChangeBackSignal>().Dispatch(screenId, value);
		}
	}

	public OperationData GetRegisterPanel(string screenId)
	{
		if (settingDict.TryGetValue(screenId, out var value))
		{
			return value;
		}
		return null;
	}

	public int ChangeOperationPlan(int plan)
	{
		CurrentChoosePlan = plan;
		PlayerPrefs.SetInt(CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(XGameSettingDefine.KXOperationLayoutPlanPrefs), CurrentChoosePlan);
		InitOperation();
		foreach (KeyValuePair<string, OperationData> item in settingDict)
		{
			Signals.Get<OperationSettingChangeBackSignal>().Dispatch(item.Key, item.Value);
		}
		return CurrentChoosePlan;
	}

	public Dictionary<string, BaseSettingPanelController> GetGameSettingInOperationPanelDict()
	{
		APanelController aPanelController = (APanelController)CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetPanelInstanceByScreenId("SettingBaseLayoutPanelController");
		if ((bool)aPanelController)
		{
			Dictionary<string, BaseSettingPanelController> dictionary = new Dictionary<string, BaseSettingPanelController>();
			BaseSettingPanelController[] componentsInChildren = aPanelController.transform.GetComponentsInChildren<BaseSettingPanelController>();
			foreach (BaseSettingPanelController baseSettingPanelController in componentsInChildren)
			{
				if (baseSettingPanelController.ScreenId == null)
				{
					Log.Error("[CustomOperation] 界面screenId == null!");
				}
				else if (!dictionary.TryAdd(baseSettingPanelController.ScreenId, baseSettingPanelController))
				{
					Log.Error("[CustomOperation] 界面重复添加：" + baseSettingPanelController.ScreenId);
				}
			}
			return dictionary;
		}
		return null;
	}

	public Dictionary<string, APanelController> GetGameInOperationPanelDict()
	{
		AUIScreenController<WindowProperties> aUIScreenController = (AUIScreenController<WindowProperties>)CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetPanelInstanceByScreenId("InGameWindowController");
		if ((bool)aUIScreenController)
		{
			Dictionary<string, APanelController> dictionary = new Dictionary<string, APanelController>();
			{
				foreach (APanelController childPanel in aUIScreenController.ChildPanels)
				{
					APanelController componentInChildren = childPanel.transform.GetComponentInChildren<APanelController>();
					if (childPanel.ScreenId != "SettingBaseLayoutPanelController" && !dictionary.TryAdd(componentInChildren.ScreenId, componentInChildren))
					{
						CSnapLogInstance.Error("[自定义设置界面] 界面：" + componentInChildren.ScreenId + " 多次添加，请检查是否重复添加该界面为子界面，否则就是InGameWindowController列表有脏数据！");
					}
				}
				return dictionary;
			}
		}
		return null;
	}

	public LobbyBasePanelController GetGameInOperationPanelById(string panelId)
	{
		AUIScreenController<WindowProperties> aUIScreenController = (AUIScreenController<WindowProperties>)CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetPanelInstanceByScreenId("InGameWindowController");
		if ((bool)aUIScreenController)
		{
			foreach (APanelController childPanel in aUIScreenController.ChildPanels)
			{
				LobbyBasePanelController lobbyBasePanelController = childPanel as LobbyBasePanelController;
				if (lobbyBasePanelController?.ScreenId == panelId)
				{
					return lobbyBasePanelController;
				}
			}
			return null;
		}
		return null;
	}

	public void AllOperationPanelEnterSetup()
	{
		APanelController aPanelController = (APanelController)CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetPanelInstanceByScreenId("SettingBaseLayoutPanelController");
		if ((bool)aPanelController)
		{
			LobbyBasePanelController[] componentsInChildren = aPanelController.transform.GetComponentsInChildren<LobbyBasePanelController>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].EnterOperationCustom();
			}
		}
	}

	public void HideInGameWindowControllerChildPanelByScreenId(List<string> childIdList, bool flag)
	{
		AUIScreenController<WindowProperties> aUIScreenController = (AUIScreenController<WindowProperties>)CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetPanelInstanceByScreenId("InGameWindowController");
		if (!aUIScreenController)
		{
			return;
		}
		foreach (APanelController childPanel in aUIScreenController.ChildPanels)
		{
			if (childIdList.Contains(childPanel.ScreenId))
			{
				if (flag)
				{
					childPanel.Show();
					(childPanel as IUICustomSettingLogic)?.SetUpInputServiceArea(setEnable: true);
				}
				else
				{
					childPanel.Hide();
					(childPanel as IUICustomSettingLogic)?.SetUpInputServiceArea(setEnable: false);
				}
			}
		}
	}

	public void OnValueChange_KXGame_ForbiddenFireEndReload(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_ForbiddenFireEndReload, out var prefsValue) && Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null)
			{
				AbilityUtils.SetAbilityForbiddenFireEndReloadSetting(world, prefsValue != 0);
			}
		}
	}

	public void OnValueChange_KXGame_SprintEndReload(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_SprintEndReload, out var prefsValue) && Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null)
			{
				AbilityUtils.SetAbilitySprintEndReloadSetting(world, prefsValue != 0);
			}
		}
	}

	public void OnValueChange_KXGame_BlockInputArea(int value)
	{
		if (!CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_BlockInputArea, out var prefsValue))
		{
			return;
		}
		bool flag = CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SettingWindowController");
		if (HudConfig.BlockInputAreaCache != prefsValue)
		{
			HudConfig.BlockInputAreaCache = prefsValue;
			if (flag)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("BlockInputAreaTipPanelController", "SettingWindowController");
				Signals.Get<OperationSettingBlockAreaTipSignal>().Dispatch();
			}
		}
	}

	public void OnValueChange_KXGame_BlockInputAreaB(int value)
	{
		if (!CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_BlockInputAreaB, out var prefsValue))
		{
			return;
		}
		bool flag = CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SettingWindowController");
		if (HudConfig.BlockInputAreaBCache != prefsValue)
		{
			HudConfig.BlockInputAreaBCache = prefsValue;
			if (flag)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("BlockInputAreaTipPanelController", "SettingWindowController");
				Signals.Get<OperationSettingBlockAreaTipSignal>().Dispatch();
			}
		}
	}

	public void OnValueChange_KXGame_BlockInputEnabled(int value)
	{
		if (!CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_BlockInputEnabled, out var prefsValue))
		{
			return;
		}
		if (prefsValue != 0)
		{
			bool flag = CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SettingWindowController");
			if (HudConfig.BlockInputEnableCache != prefsValue)
			{
				HudConfig.BlockInputEnableCache = prefsValue;
				if (flag)
				{
					CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("BlockInputAreaTipPanelController", "SettingWindowController");
				}
			}
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("BlockInputPanelController");
			Signals.Get<OperationSettingBlockAreaTipSignal>().Dispatch();
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("BlockInputPanelController");
		}
	}

	public void OnValueChange_KXGame_XAxisSensitivity(int value)
	{
		if (!CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_XAxisSensitivity, out var prefsValue))
		{
			return;
		}
		GameSettingManager.GetDefaultSettingData();
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			IInputService service = world.GetService<IInputService>(EServiceType.Input);
			if (service != null && CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_YAxisSensitivity, out var prefsValue2))
			{
				float2 newValue = new float2((float)prefsValue * 0.01f, (float)prefsValue2 * 0.01f);
				service.SetInputSensitivity(newValue, EInputSensitivityType.Common);
			}
		}
	}

	public void OnValueChange_KXGame_YAxisSensitivity(int value)
	{
		if (!CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_YAxisSensitivity, out var prefsValue))
		{
			return;
		}
		SettingDefaultConfig defaultSettingData = GameSettingManager.GetDefaultSettingData();
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			IInputService service = world.GetService<IInputService>(EServiceType.Input);
			if (service != null)
			{
				float num = PlayerPrefs.GetInt(CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetCurrentRolePlayerPrefsWithUserId(XGameSettingDefine.KXGame_XAxisSensitivity), defaultSettingData.XAxisSensitivity);
				float2 newValue = new float2(num * 0.01f, (float)prefsValue * 0.01f);
				service.SetInputSensitivity(newValue, EInputSensitivityType.Common);
			}
		}
	}

	public void OnValueChange_KXGame_AimSensitivity(int value)
	{
		if (!CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AimSensitivity, out var prefsValue))
		{
			return;
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			IInputService service = world.GetService<IInputService>(EServiceType.Input);
			if (service != null)
			{
				float num = (float)prefsValue * 0.01f;
				float2 newValue = new float2(num, num);
				service.SetInputSensitivity(newValue, EInputSensitivityType.Zoom);
			}
		}
	}

	public void OnValueChange_KXGame_MirrorLookSensitivity(int value)
	{
		if (!CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_MirrorLookSensitivity, out var prefsValue))
		{
			return;
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			IInputService service = world.GetService<IInputService>(EServiceType.Input);
			if (service != null)
			{
				float num = (float)prefsValue * 0.01f;
				float2 newValue = new float2(num, num);
				service.SetInputSensitivity(newValue, EInputSensitivityType.OpenMirror);
			}
		}
	}

	public void OnValueChange_KXGame_PerspectiveRotationAccelerationX(float value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationX, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null && CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationType, out var prefsValue2))
			{
				SettingDefaultConfig defaultSettingData = GameSettingManager.GetDefaultSettingData();
				string currentRolePlayerPrefsWithUserId = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetCurrentRolePlayerPrefsWithUserId(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationY);
				float num = PlayerPrefs.GetInt(prefsValue2 + currentRolePlayerPrefsWithUserId, defaultSettingData.TouchAccSensitivityY);
				float2 newValue = new float2((float)prefsValue * 0.01f, num * 0.01f);
				world.GetService<IInputService>(EServiceType.Input)?.SetInputSensitivity(newValue, EInputSensitivityType.SpeedModeCoe);
			}
		}
	}

	public void OnValueChange_KXGame_PerspectiveRotationAccelerationY(float value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationY, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null && CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationType, out var prefsValue2))
			{
				SettingDefaultConfig defaultSettingData = GameSettingManager.GetDefaultSettingData();
				string currentRolePlayerPrefsWithUserId = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetCurrentRolePlayerPrefsWithUserId(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationX);
				float num = PlayerPrefs.GetInt(prefsValue2 + currentRolePlayerPrefsWithUserId, defaultSettingData.TouchAccSensitivityX);
				float2 newValue = new float2(num * 0.01f, (float)prefsValue * 0.01f);
				world.GetService<IInputService>(EServiceType.Input)?.SetInputSensitivity(newValue, EInputSensitivityType.SpeedModeCoe);
			}
		}
	}

	public void OnValueChange_KXGame_PerspectiveRotationAccelerationType(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationType, out var prefsValue))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IInputService>(EServiceType.Input)?.SetInputRotationMode((ERotationInputAccType)prefsValue);
		}
	}

	public void OnValueChange_KXGame_GyroEnabled(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_GyroEnabled, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
			{
				inputService_Mobile.SetGyroInputOpen(prefsValue != 0);
			}
		}
	}

	public void OnValueChange_KXGame_GyroXSensitivity(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_GyroXSensitivity, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null)
			{
				IInputService service = world.GetService<IInputService>(EServiceType.Input);
				float2 newValue = new float2((float)prefsValue * 0.01f, -1f);
				service?.SetInputSensitivity(newValue, EInputSensitivityType.GyroscopeSensitivity);
			}
		}
	}

	public void OnValueChange_KXGame_GyroYSensitivity(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_GyroYSensitivity, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null)
			{
				IInputService service = world.GetService<IInputService>(EServiceType.Input);
				float2 newValue = new float2(-1f, (float)prefsValue * 0.01f);
				service?.SetInputSensitivity(newValue, EInputSensitivityType.GyroscopeSensitivity);
			}
		}
	}

	public void OnValueChange_KXGame_GyroXReverse(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_GyroXReverse, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
			{
				inputService_Mobile.SetGyroXReverse(prefsValue != 0);
			}
		}
	}

	public void OnValueChange_KXGame_GyroYReverse(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_GyroYReverse, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
			{
				inputService_Mobile.SetGyroYReverse(prefsValue != 0);
			}
		}
	}

	public void OnValueChange_KXGame_GyroSmooth(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_GyroSmooth, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
			{
				inputService_Mobile.SetGyroSmooth((float)prefsValue / 100f);
			}
		}
	}

	public void OnValueChange_KXGame_GyroDeadZone(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_GyroDeadZone, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
			{
				inputService_Mobile.SetGyroDeadZone((float)prefsValue / 100f);
			}
		}
	}

	public void OnValueChange_KXGame_GyroWpTypeEnabled(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_GyroWpTypeEnabled, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
			{
				inputService_Mobile.SetGyroWpTypeEnabled(prefsValue != 0);
			}
		}
	}

	public void OnValueChange_KXGame_GyroSensAR(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_GyroSensAR, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
			{
				inputService_Mobile.SetInputGyroSubSensitivity((float)prefsValue / 100f, MainWeaponSubType2.RifleGun);
			}
		}
	}

	public void OnValueChange_KXGame_GyroSensSMG(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_GyroSensSMG, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
			{
				inputService_Mobile.SetInputGyroSubSensitivity((float)prefsValue / 100f, MainWeaponSubType2.SubMachineGun);
			}
		}
	}

	public void OnValueChange_KXGame_GyroSensSG(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_GyroSensSG, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
			{
				inputService_Mobile.SetInputGyroSubSensitivity((float)prefsValue / 100f, MainWeaponSubType2.ShotGun);
			}
		}
	}

	public void OnValueChange_KXGame_GyroSensMG(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_GyroSensMG, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
			{
				inputService_Mobile.SetInputGyroSubSensitivity((float)prefsValue / 100f, MainWeaponSubType2.MachineGun);
			}
		}
	}

	public void OnValueChange_KXGame_GyroSensP(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_GyroSensP, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
			{
				inputService_Mobile.SetInputGyroSubSensitivity((float)prefsValue / 100f, MainWeaponSubType2.Pistol);
			}
		}
	}

	public void OnValueChange_KXGame_GyroSensSR(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_GyroSensSR, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
			{
				inputService_Mobile.SetInputGyroSubSensitivity((float)prefsValue / 100f, MainWeaponSubType2.SniperGun);
			}
		}
	}

	public void OnValueChange_KXGame_PlayerHudEnabled(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_PlayerHudEnabled, out var _) && Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			Signals.Get<OnPlayerHudSettingChange>().Dispatch();
		}
	}

	public void OnValueChange_KXGame_BDStoreRecommandEnabled(int value)
	{
		CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_BDStoreRecommandEnabled, out var _);
		Signals.Get<SettingRefreshByPlayerPrefsValue>().Dispatch();
	}

	public void OnValueChange_KXGame_BDStoreQuickBuyEnabled(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_BDStoreQuickBuyEnabled, out var _) && Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			Signals.Get<BattleStoreQuickBuySwitchSignal>().Dispatch();
		}
	}

	public void OnValueChange_KXGame_BDStoreDoubleClickEnabled(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_BDStoreDoubleClickEnabled, out var _) && Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			ModelFacade4Battle.GetModel<ModelBattleStore>()?.OnDoubleClickSwitch();
		}
	}

	private AutoReloadComponent SafeGetAutoReloadComponent()
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			return world.GetSingletonComponent<AutoReloadComponent>();
		}
		return null;
	}

	public bool OnValueChange_KXGame_AutoReloadMode(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoReloadMode, out var prefsValue))
		{
			AutoReloadComponent autoReloadComponent = SafeGetAutoReloadComponent();
			if (autoReloadComponent != null)
			{
				if (prefsValue != 0)
				{
					if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoReloadCustom != 0)
					{
						autoReloadComponent.AutoReloadMode = AutoReloadComponent.AutoReloadModes.CustomByWeaponType;
					}
					else
					{
						autoReloadComponent.AutoReloadMode = AutoReloadComponent.AutoReloadModes.EnabledForAll;
					}
				}
				else
				{
					autoReloadComponent.AutoReloadMode = AutoReloadComponent.AutoReloadModes.Disabled;
				}
			}
		}
		return true;
	}

	public bool OnValueChange_KXGame_AutoReloadCustom(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoReloadCustom, out var prefsValue))
		{
			AutoReloadComponent autoReloadComponent = SafeGetAutoReloadComponent();
			if (autoReloadComponent != null)
			{
				if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoReloadMode != 0)
				{
					if (prefsValue != 0)
					{
						autoReloadComponent.AutoReloadMode = AutoReloadComponent.AutoReloadModes.CustomByWeaponType;
					}
					else
					{
						autoReloadComponent.AutoReloadMode = AutoReloadComponent.AutoReloadModes.EnabledForAll;
					}
				}
				else
				{
					autoReloadComponent.AutoReloadMode = AutoReloadComponent.AutoReloadModes.Disabled;
				}
			}
		}
		return true;
	}

	public void OnValueChange_KXGame_AutoReloadAmmoPercent(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoReloadAmmoPercent, out var prefsValue))
		{
			AutoReloadComponent autoReloadComponent = SafeGetAutoReloadComponent();
			if (autoReloadComponent != null)
			{
				autoReloadComponent.ClipAmmoCountThresholdPercentage = (float)prefsValue / 100f;
			}
		}
	}

	public void OnValueChange_KXGame_SafeAutoReloadDelay(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_SafeAutoReloadDelay, out var prefsValue))
		{
			Debug.Log($"KXGame_SafeAutoReloadDelay {prefsValue}");
			HudConfig.s_SafeAutoReloadDelay = prefsValue;
		}
	}

	public void OnValueChange_KXGame_AutoReload_AR(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoReload_AR, out var prefsValue))
		{
			HudConfig.s_AutoReload_AR = prefsValue == 1;
		}
	}

	public void OnValueChange_KXGame_AutoReload_SMG(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoReload_SMG, out var prefsValue))
		{
			HudConfig.s_AutoReload_SMG = prefsValue == 1;
		}
	}

	public void OnValueChange_KXGame_AutoReload_SG(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoReload_SG, out var prefsValue))
		{
			HudConfig.s_AutoReload_SG = prefsValue == 1;
		}
	}

	public void OnValueChange_KXGame_AutoReload_MG(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoReload_MG, out var prefsValue))
		{
			HudConfig.s_AutoReload_MG = prefsValue == 1;
		}
	}

	public void OnValueChange_KXGame_AutoReload_SR(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoReload_SR, out var prefsValue))
		{
			HudConfig.s_AutoReload_SR = prefsValue == 1;
		}
	}

	public void OnValueChange_KXGame_AutoReload_P(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoReload_P, out var prefsValue))
		{
			HudConfig.s_AutoReload_P = prefsValue == 1;
		}
	}

	public void OnValueChange_KXGame_AutoAimFireMix(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoAimFireMix, out var prefsValue))
		{
			Debug.Log($"[Setting]{XGameSettingDefine.KXGame_AutoAimFireMix} : {prefsValue}");
			HudConfig.MixFireAimEnable = prefsValue == 1;
			Signals.Get<OperationAimMixIsChangeSignal>().Dispatch();
			if (!HudConfig.MixFireAimEnable)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetMixAimFireUI(value: false);
			}
		}
	}

	private void OnAutoAimFireChange(bool val)
	{
		if (!HudConfig.MixFireAimEnable || !val)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetMixAimFireUI(value: false);
		}
	}

	public void OnValueChange_KXGame_AutoAimFire_AR(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoAimFire_AR, out var prefsValue))
		{
			HudConfig.s_AutoAimFire_AR = prefsValue == 1;
			Debug.Log($"[Setting]{XGameSettingDefine.KXGame_AutoAimFire_AR} : {prefsValue}");
		}
	}

	public bool AutoAimFire_AR_AimFire()
	{
		CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_AR = 1;
		Debug.Log("[Setting]" + XGameSettingDefine.KXGame_AutoAimFire_AR + " : AimFire");
		HudConfig.s_AutoAimFire_AR = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_AR == 1;
		EventDispatch();
		OnAutoAimFireChange(val: true);
		return true;
	}

	public bool AutoAimFire_AR_HipFire()
	{
		CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_AR = 0;
		Debug.Log("[Setting]" + XGameSettingDefine.KXGame_AutoAimFire_AR + " : HipFire");
		HudConfig.s_AutoAimFire_AR = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_AR == 1;
		EventDispatch();
		OnAutoAimFireChange(val: false);
		return true;
	}

	public void OnValueChange_KXGame_AutoAimFire_SMG(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoAimFire_SMG, out var prefsValue))
		{
			HudConfig.s_AutoAimFire_SMG = prefsValue == 1;
			Debug.Log($"[Setting]{XGameSettingDefine.KXGame_AutoAimFire_SMG} : {prefsValue}");
		}
	}

	public bool AutoAimFire_SMG_AimFire()
	{
		CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SMG = 1;
		Debug.Log("[Setting]" + XGameSettingDefine.KXGame_AutoAimFire_SMG + " : AimFire");
		HudConfig.s_AutoAimFire_SMG = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SMG == 1;
		EventDispatch();
		OnAutoAimFireChange(val: true);
		return true;
	}

	public bool AutoAimFire_SMG_HipFire()
	{
		CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SMG = 0;
		Debug.Log("[Setting]" + XGameSettingDefine.KXGame_AutoAimFire_SMG + " : HipFire");
		HudConfig.s_AutoAimFire_SMG = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SMG == 1;
		EventDispatch();
		OnAutoAimFireChange(val: false);
		return true;
	}

	public void OnValueChange_KXGame_AutoAimFire_SG(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoAimFire_SG, out var prefsValue))
		{
			HudConfig.s_AutoAimFire_SG = prefsValue == 1;
			Debug.Log($"[Setting]{XGameSettingDefine.KXGame_AutoAimFire_SG} : {prefsValue}");
		}
	}

	public bool AutoAimFire_SG_AimFire()
	{
		CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SG = 1;
		Debug.Log("[Setting]" + XGameSettingDefine.KXGame_AutoAimFire_SG + " : AimFire");
		HudConfig.s_AutoAimFire_SG = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SG == 1;
		EventDispatch();
		OnAutoAimFireChange(val: true);
		return true;
	}

	public bool AutoAimFire_SG_HipFire()
	{
		CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SG = 0;
		Debug.Log("[Setting]" + XGameSettingDefine.KXGame_AutoAimFire_SG + " : HipFire");
		HudConfig.s_AutoAimFire_SG = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SG == 1;
		EventDispatch();
		OnAutoAimFireChange(val: false);
		return true;
	}

	public bool OnSkillReleasePosChange()
	{
		return true;
	}

	public void OnValueChange_KXGame_AutoAimFire_MG(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoAimFire_MG, out var prefsValue))
		{
			HudConfig.s_AutoAimFire_MG = prefsValue == 1;
			Debug.Log($"[Setting]{XGameSettingDefine.KXGame_AutoAimFire_MG} : {prefsValue}");
		}
	}

	public bool AutoAimFire_MG_AimFire()
	{
		CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_MG = 1;
		Debug.Log("[Setting]" + XGameSettingDefine.KXGame_AutoAimFire_MG + " : AimFire");
		HudConfig.s_AutoAimFire_MG = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_MG == 1;
		EventDispatch();
		OnAutoAimFireChange(val: true);
		return true;
	}

	public bool AutoAimFire_MG_HipFire()
	{
		CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_MG = 0;
		Debug.Log("[Setting]" + XGameSettingDefine.KXGame_AutoAimFire_MG + " : HipFire");
		HudConfig.s_AutoAimFire_MG = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_MG == 1;
		EventDispatch();
		OnAutoAimFireChange(val: false);
		return true;
	}

	private void EventDispatch()
	{
		Signals.Get<OperationAimMixIsChangeSignal>().Dispatch();
	}

	public void OnValueChange_KXGame_AutoAimFire_SR(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoAimFire_SR, out var prefsValue))
		{
			HudConfig.s_AutoAimFire_SR = prefsValue == 1;
			Debug.Log($"[Setting]{XGameSettingDefine.KXGame_AutoAimFire_SR} : {prefsValue}");
		}
	}

	public bool AutoAimFire_SR_AimFire()
	{
		CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SR = 1;
		Debug.Log("[Setting]" + XGameSettingDefine.KXGame_AutoAimFire_SR + " : AimFire");
		HudConfig.s_AutoAimFire_SR = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SR == 1;
		EventDispatch();
		OnAutoAimFireChange(val: true);
		return true;
	}

	public bool AutoAimFire_SR_HipFire()
	{
		CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SR = 0;
		Debug.Log("[Setting]" + XGameSettingDefine.KXGame_AutoAimFire_SR + " : HipFire");
		HudConfig.s_AutoAimFire_SR = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SR == 1;
		EventDispatch();
		OnAutoAimFireChange(val: false);
		return true;
	}

	public void OnValueChange_KXGame_AutoAimFire_P(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoAimFire_P, out var prefsValue))
		{
			HudConfig.s_AutoAimFire_P = prefsValue == 1;
			Debug.Log($"[Setting]{XGameSettingDefine.KXGame_AutoAimFire_P} : {prefsValue}");
		}
	}

	public bool AutoAimFire_P_AimFire()
	{
		CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_P = 1;
		Debug.Log("[Setting]" + XGameSettingDefine.KXGame_AutoAimFire_P + " : AimfFire");
		HudConfig.s_AutoAimFire_P = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_P == 1;
		EventDispatch();
		OnAutoAimFireChange(val: true);
		return true;
	}

	public bool AutoAimFire_P_HipFire()
	{
		CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_P = 0;
		Debug.Log("[Setting]" + XGameSettingDefine.KXGame_AutoAimFire_P + " : HipFire");
		HudConfig.s_AutoAimFire_P = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_P == 1;
		EventDispatch();
		OnAutoAimFireChange(val: false);
		return true;
	}

	public void OnValueChange_KXGame_SubBtnFire(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_SubBtnFire, out var prefsValue) && Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			if (prefsValue == 1)
			{
				if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("LeftFirePanelController"))
				{
					CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("LeftFirePanelController");
				}
			}
			else
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("LeftFirePanelController");
			}
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IInputService>(EServiceType.Input)?.SetSubBtnFire(prefsValue != 0);
		}
		Signals.Get<SettingRefreshByPlayerPrefsValue>().Dispatch();
	}

	public void OnValueChange_KXGame_AutomaticCrossing(int value)
	{
		if (!CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutomaticCrossing, out var prefsValue))
		{
			return;
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity != null)
		{
			SpecialMoveComponent component = entity.GetComponent<SpecialMoveComponent, Game>();
			if (component != null)
			{
				component.AutoVault = prefsValue == 1;
			}
		}
	}

	public void OnValueChange_KXGame_GuideMode(int value)
	{
		if (!CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_GuideMode, out var _))
		{
			return;
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			Entity entity = PawnUtil.LocalPlayerEntity(world);
			if (entity != null)
			{
				LevelUtilityCommon.GuideLineActionSet(entity, needChange: true);
			}
		}
	}

	public void OnValueChange_KXGame_QualitySetting(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_QualitySetting, out var prefsValue))
		{
			CSnap.Core.MonoSingleton<QualityManager>.Instance.SetQualityLevel((CSnap.Performance.QualityLevel)prefsValue);
		}
	}

	public void OnValueChange_KXGame_FrameSetting(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_FrameSetting, out var prefsValue))
		{
			CSnap.Core.MonoSingleton<QualityManager>.Instance.SetFPSDirty(prefsValue);
		}
	}

	public void OnValueChange_KXMasterVolumeVPrefs(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXMasterVolumeVPrefs, out var prefsValue))
		{
			GameSettingManager.MasterVolumeV = prefsValue;
		}
	}

	public void OnToggleValueChange_KXMasterVolumeVPrefs(SettingItemData data, bool value)
	{
		GameSettingManager.SetMasterAudioSoundMuteState(!value);
	}

	public void OnValueChange_KXBGMVolumeVPrefs(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXBGMVolumeVPrefs, out var prefsValue))
		{
			GameSettingManager.BgmVolumeV = prefsValue;
		}
	}

	public void OnToggleValueChange_KXBGMVolumeVPrefs(SettingItemData data, bool value)
	{
		GameSettingManager.SetBGMSoundMuteState(!value);
	}

	public void OnValueChange_KXVfxVolumeVPrefs(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXVfxVolumeVPrefs, out var prefsValue))
		{
			GameSettingManager.VfxVolumeV = prefsValue;
		}
	}

	public void OnToggleValueChange_KXVfxVolumeVPrefs(SettingItemData data, bool value)
	{
		GameSettingManager.SetVFXSoundMuteState(!value);
	}

	public void OnValueChange_KXVoxVolumeVPrefs(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXVoxVolumeVPrefs, out var prefsValue))
		{
			GameSettingManager.VoxVolumeV = prefsValue;
		}
	}

	public void OnToggleValueChange_KXVoxVolumeVPrefs(SettingItemData data, bool value)
	{
		GameSettingManager.SetVoxSoundMuteState(!value);
	}

	public void OnValueChange_KXTrumpetVolumeVPrefs(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXTrumpetVolumeVPrefs, out var prefsValue))
		{
			GameSettingManager.TrumpetVolumeV = prefsValue;
		}
	}

	public void OnToggleValueChange_KXTrumpetVolumeVPrefs(SettingItemData data, bool value)
	{
		GameSettingManager.SetTrumpetSoundMuteState(!value);
	}

	public void OnValueChange_KXMicrophoneVolumeVPrefs(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXMicrophoneVolumeVPrefs, out var prefsValue))
		{
			GameSettingManager.MicrophoneVolumeV = prefsValue;
		}
	}

	public void OnToggleValueChange_KXMicrophoneVolumeVPrefs(SettingItemData data, bool value)
	{
		GameSettingManager.SetMicrophoneSoundMuteState(!value);
	}

	public void OnValueChange_KXGamePlayerTextLanguage(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGamePlayerTextLanguage, out var prefsValue))
		{
			OnDropDownSwitchLanClick(prefsValue);
		}
	}

	public bool ExclusiveAction_KXGame_SubBtnFireMode()
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_SubBtnFireMode, out var prefsValue))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IInputService>(EServiceType.Input)?.SetSubBtnFireMode(prefsValue);
		}
		return true;
	}

	public void OnSubBtnFireRotViewValueChange(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_SubBtnFireRotView, out var prefsValue))
		{
			Debug.Log($"[Setting]{XGameSettingDefine.KXGame_SubBtnFireRotView} : {prefsValue}");
		}
	}

	public void OnPriorityNonPlayerFireBtnValueChange(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_PriorityNonPlayerFireBtn, out var prefsValue))
		{
			Debug.Log($"[Setting]{XGameSettingDefine.KXGame_PriorityNonPlayerFireBtn} : {prefsValue}");
			CheckSubFireBtnVisible();
		}
	}

	public bool OnAutoAimFireValueChange()
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoAimFire, out var prefsValue))
		{
			Debug.Log($"[Setting]{XGameSettingDefine.KXGame_AutoAimFire} : {(GameSettingManager.EAutoAimFireType)prefsValue}");
			if (prefsValue == 0)
			{
				HudConfig.s_AutoAimFire_AR = false;
				HudConfig.s_AutoAimFire_SMG = false;
				HudConfig.s_AutoAimFire_SG = false;
				HudConfig.s_AutoAimFire_MG = false;
				HudConfig.s_AutoAimFire_SR = true;
				HudConfig.s_AutoAimFire_P = false;
				HudConfig.MixFireAimEnable = false;
			}
			else
			{
				HudConfig.s_AutoAimFire_AR = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_AR == 1;
				HudConfig.s_AutoAimFire_SMG = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SMG == 1;
				HudConfig.s_AutoAimFire_SG = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SG == 1;
				HudConfig.s_AutoAimFire_MG = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_MG == 1;
				HudConfig.s_AutoAimFire_SR = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_SR == 1;
				HudConfig.s_AutoAimFire_P = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.s_AutoAimFire_P == 1;
				HudConfig.MixFireAimEnable = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.AutoAimFireMix == 1;
			}
		}
		Signals.Get<SettingRefreshByPlayerPrefsValue>().Dispatch();
		Signals.Get<OperationAimMixIsChangeSignal>().Dispatch();
		return true;
	}

	public void OnClickPolicyBtn(int index)
	{
		if (!RuntimeSetting<GameSetting>.inst.EnterLocalDS)
		{
			GameSetting.HttpServer curHttpServer = ModelFacade4All.GetModel<ModelLogin>().CurHttpServer;
			if (curHttpServer != null)
			{
				PlatformAPI.OpenWeb(curHttpServer.policyUrl);
			}
		}
	}

	public void OnClickServiceBtn(int index)
	{
		if (!RuntimeSetting<GameSetting>.inst.EnterLocalDS)
		{
			GameSetting.HttpServer curHttpServer = ModelFacade4All.GetModel<ModelLogin>().CurHttpServer;
			if (curHttpServer != null)
			{
				PlatformAPI.OpenWeb(curHttpServer.serviceUrl);
			}
		}
	}

	public void OnClickFontPolicyBtn(int index)
	{
		if (!RuntimeSetting<GameSetting>.inst.EnterLocalDS)
		{
			GameSetting.HttpServer curHttpServer = ModelFacade4All.GetModel<ModelLogin>().CurHttpServer;
			if (curHttpServer != null)
			{
				PlatformAPI.OpenWeb(curHttpServer.fontPolicyUrl);
			}
		}
	}

	public void OnClickCDKBtn(int index)
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("CDKWindowController");
	}

	public void OnClickBindInviteBtn(int index)
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 6)
		{
			if (!ModelFacade4Lobby.GetModel<ModelActivity>().IsActivityTypeOpen(ActivityPlay.AT_SOCIAL_FISSION))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(468uL);
			}
			else if (ModelFacade4Lobby.GetModel<ModelInvite>().HasBindPlayer())
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(30086uL);
			}
			else
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("ServerLaunchInviteCodePopPanelController");
			}
		}
	}

	public bool OnAimModeChanged()
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AimingMode, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world == null)
			{
				return true;
			}
			AimHelperSystemUtil.FreeSettingAimingMode(world.GetSingletonComponent<AimHelperDataComponent>(), prefsValue);
			AimModeUIChange((GameSettingManager.HelpAimModeEnum)prefsValue);
			Debug.Log($"[Setting]{XGameSettingDefine.KXGame_AimingMode} : {(GameSettingManager.HelpAimModeEnum)prefsValue}");
		}
		Signals.Get<SettingRefreshByPlayerPrefsValue>().Dispatch();
		return true;
	}

	public void OnValueChange_KXGame_AimingMode(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AimingMode, out var prefsValue))
		{
			switch ((GameSettingManager.HelpAimModeEnum)prefsValue)
			{
			case GameSettingManager.HelpAimModeEnum.NormalAim:
				AimModeToNormal();
				break;
			case GameSettingManager.HelpAimModeEnum.HelpAim:
				AimModeToAssisted();
				break;
			case GameSettingManager.HelpAimModeEnum.AutoAim:
				AimModeToAutoAim();
				break;
			case GameSettingManager.HelpAimModeEnum.SmartAim:
				AimModeToSmartAim();
				break;
			}
		}
	}

	public bool AimModeToNormal(bool forceChangeGlobalSetting = false)
	{
		Debug.Log($"[Setting]{XGameSettingDefine.KXGame_AimingMode} : {GameSettingManager.HelpAimModeEnum.NormalAim}");
		InGameAimModeChangeBroadCast(GameSettingManager.HelpAimModeEnum.NormalAim, forceChangeGlobalSetting);
		Signals.Get<SettingRefreshByPlayerPrefsValue>().Dispatch();
		AimModeUIChange(GameSettingManager.HelpAimModeEnum.NormalAim);
		return true;
	}

	public bool AimModeToAssisted(bool forceChangeGlobalSetting = false)
	{
		Debug.Log($"[Setting]{XGameSettingDefine.KXGame_AimingMode} : {GameSettingManager.HelpAimModeEnum.HelpAim}");
		InGameAimModeChangeBroadCast(GameSettingManager.HelpAimModeEnum.HelpAim, forceChangeGlobalSetting);
		Signals.Get<SettingRefreshByPlayerPrefsValue>().Dispatch();
		AimModeUIChange(GameSettingManager.HelpAimModeEnum.HelpAim);
		return true;
	}

	public void AimModeChange(GameSettingManager.HelpAimModeEnum modeEnum, bool forceChangeGlobalSetting)
	{
		InGameAimModeChangeBroadCast(modeEnum, forceChangeGlobalSetting);
		AimModeUIChange(modeEnum);
	}

	public bool AimModeToAutoAim(bool forceChangeGlobalSetting = false)
	{
		Debug.Log($"[Setting]{XGameSettingDefine.KXGame_AimingMode} : {GameSettingManager.HelpAimModeEnum.AutoAim}");
		InGameAimModeChangeBroadCast(GameSettingManager.HelpAimModeEnum.AutoAim, forceChangeGlobalSetting);
		Signals.Get<SettingRefreshByPlayerPrefsValue>().Dispatch();
		AimModeUIChange(GameSettingManager.HelpAimModeEnum.AutoAim);
		return true;
	}

	public bool AimModeToSmartAim(bool forceChangeGlobalSetting = false)
	{
		Debug.Log($"[Setting]{XGameSettingDefine.KXGame_AimingMode} : {GameSettingManager.HelpAimModeEnum.SmartAim}");
		InGameAimModeChangeBroadCast(GameSettingManager.HelpAimModeEnum.SmartAim, forceChangeGlobalSetting);
		Signals.Get<SettingRefreshByPlayerPrefsValue>().Dispatch();
		AimModeUIChange(GameSettingManager.HelpAimModeEnum.SmartAim);
		return true;
	}

	private void InGameAimModeChangeBroadCast(GameSettingManager.HelpAimModeEnum modeType, bool forceChangeGlobalSetting = false)
	{
		CSnap.Core.MonoSingleton<GameSettingManager>.Instance.SetAimingMode((int)modeType, forceChangeGlobalSetting);
		Signals.Get<SettingRefreshByPlayerPrefsValue>().Dispatch();
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			AimHelperSystemUtil.FreeSettingAimingMode(world.GetSingletonComponent<AimHelperDataComponent>(), (int)modeType);
		}
	}

	public void OnSmartFireTargetValueChange(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_SmartFireTarget, out var prefsValue))
		{
			Debug.Log($"[Setting] {XGameSettingDefine.KXGame_SmartFireTarget} : {prefsValue}");
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
			{
				world.GetSingletonComponent<AimHelperDataComponent>().SmartAimRotateOnFire = prefsValue != 0;
			}
		}
		Signals.Get<SettingRefreshByPlayerPrefsValue>().Dispatch();
	}

	public bool OnSmartSwitchTargetModeSpeed()
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_SmartSwitchTargetMode, out var prefsValue))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<AimHelperDataComponent>().SmartAimFireEscapeCondition = (uint)prefsValue;
		}
		Signals.Get<SettingRefreshByPlayerPrefsValue>().Dispatch();
		return true;
	}

	public void OnSmartAimNonPlayerValueChange(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_SmartAimNonPlayer, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
			{
				AimHelperDataComponent singletonComponent = world.GetSingletonComponent<AimHelperDataComponent>();
				AimHelperSystemUtil.SetSmartAimNonPlayer(singletonComponent, prefsValue);
				AimHelperSystemUtil.SetAutoAimNonPlayer(singletonComponent, prefsValue);
				AimHelperSystemUtil.SetAssistAimNonPlayer(singletonComponent, prefsValue);
			}
			Debug.Log($"[Setting] {XGameSettingDefine.KXGame_SmartAimNonPlayer} : {prefsValue}");
		}
	}

	public void OnSmartAimAutoFireValueChange(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_SmartAimAutoFire, out var prefsValue))
		{
			Debug.Log($"[Setting]{XGameSettingDefine.KXGame_SmartAimAutoFire} : {prefsValue}");
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
			{
				AimHelperSystemUtil.SetAutoFireType_SmartAim(world.GetSingletonComponent<AimHelperDataComponent>(), prefsValue);
			}
		}
	}

	public void OnSmartAimAutoFireDelayValueChange(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_SmartAimAutoFireDelay, out var prefsValue))
		{
			Debug.Log($"[Setting]{XGameSettingDefine.KXGame_SmartAimAutoFireDelay} : {prefsValue}");
		}
	}

	public void OnAutoAimNonPlayerValueChange(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoAimNonPlayer, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
			{
				AimHelperSystemUtil.SetAutoAimNonPlayer(world.GetSingletonComponent<AimHelperDataComponent>(), prefsValue);
			}
			Debug.Log($"[Setting] {XGameSettingDefine.KXGame_AutoAimNonPlayer} : {prefsValue}");
		}
	}

	public bool OnSmartQueueValueChange()
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_SmartAimQueueEnable, out var prefsValue))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<AimHelperDataComponent>().SmartAimQueueEnable = (SmartAimSwitchTargetOnFiring)prefsValue;
		}
		Signals.Get<SettingRefreshByPlayerPrefsValue>().Dispatch();
		return true;
	}

	public void OnAutoAimYSensitivityValueChange(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoAimYSensitivity, out var prefsValue))
		{
			Debug.Log($"[Setting]{XGameSettingDefine.KXGame_AutoAimYSensitivity} : {prefsValue}");
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
			{
				world.GetSingletonComponent<AimHelperDataComponent>().AutoAimVecRate = prefsValue;
			}
		}
	}

	public void OnAssistAimNonPlayerValueChange(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AssistAimNonPlayer, out var prefsValue))
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
			{
				AimHelperSystemUtil.SetAssistAimNonPlayer(world.GetSingletonComponent<AimHelperDataComponent>(), prefsValue);
			}
			Debug.Log($"[Setting] {XGameSettingDefine.KXGame_AssistAimNonPlayer} : {prefsValue}");
		}
	}

	public void OnAssistAimAutoFireValueChange(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AssistAimAutoFire, out var prefsValue))
		{
			Debug.Log($"[Setting]{XGameSettingDefine.KXGame_AssistAimAutoFire} : {prefsValue}");
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
			{
				AimHelperSystemUtil.SetAutoFireType_AssistAim(world.GetSingletonComponent<AimHelperDataComponent>(), prefsValue);
			}
		}
	}

	public void OnAssistAimAutoFireDelayValueChange(int value)
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AssistAimAutoFireDelay, out var prefsValue))
		{
			Debug.Log($"[Setting]{XGameSettingDefine.KXGame_AssistAimAutoFireDelay} : {prefsValue}");
		}
	}

	public void CheckSubFireBtnVisible()
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.SubFireBtnVisible(CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld()))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("SubFirePanelController");
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("SubFirePanelController");
		}
	}

	private void AimModeUIChange(GameSettingManager.HelpAimModeEnum modeType)
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 6)
		{
			return;
		}
		CheckSubFireBtnVisible();
		if (modeType == GameSettingManager.HelpAimModeEnum.AutoAim)
		{
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6 && !CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("AutoAimPanelController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("AutoAimPanelController");
			}
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("AutoAimPanelController");
		}
		if (modeType == GameSettingManager.HelpAimModeEnum.SmartAim)
		{
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6 && !CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SmartAimPanelController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("SmartAimPanelController");
			}
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("SmartAimPanelController");
		}
	}

	public bool OnSmartAimLockPriorityChanged()
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_SmartAimLockPriority, out var prefsValue))
		{
			SetSmartAimPriority((EPvpAimHelperTargetStrategyType_V2)prefsValue);
		}
		return true;
	}

	public bool SetSmartAimPriority(EPvpAimHelperTargetStrategyType_V2 type)
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null)
			{
				AimHelperSystemUtil.SetPvpSmartAimTargetStrategy(world, type);
			}
		}
		return true;
	}

	public bool OnAutoAimPriorityChanged()
	{
		if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.TryGetCurrentRolePrefsValue(XGameSettingDefine.KXGame_AutoAimLockPriority, out var prefsValue))
		{
			SetAutoAimPriority((EPvpAimHelperTargetStrategyType_V2)prefsValue);
		}
		return true;
	}

	public bool SetAutoAimPriority(EPvpAimHelperTargetStrategyType_V2 type)
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null)
			{
				AimHelperSystemUtil.SetPvpAutoAimTargetStrategy(world, type);
			}
		}
		return true;
	}

	public void OnDropDownSwitchLanClick(int index)
	{
		int lastIndex = LanguageTypeEnum.languageList.IndexOf(RuntimeSetting<LocalizationSetting>.inst.languageSelectType);
		string lanKey = LanguageTypeEnum.languageList.get_Item(index);
		if (lanKey.Equals("ru"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageBox(110165uL, 30062uL, 2, () =>
			{
				RestoreDefaultLanguage(lastIndex);
			}, null, null, null, 0uL);
		}
		else if (!PlayerPrefsManager.IsTodayNoTips("TodayNoTips_Language"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageBox(string.Format(LocalizationManager.Instance.GetLanguage(30061uL), LanguageTypeEnum.languageChooseList.get_Item(index)), LocalizationManager.Instance.GetLanguage(30062uL), 4, () =>
			{
				ChangeLanguage(lanKey);
			}, () =>
			{
				RestoreDefaultLanguage(lastIndex);
			}, null, (bool isOn) =>
			{
				if (isOn)
				{
					PlayerPrefsManager.SetTodayNoTips("TodayNoTips_Language");
				}
			});
		}
		else
		{
			ChangeLanguage(lanKey);
		}
	}

	private void ChangeLanguage(string lanKey)
	{
		int settingInitialValue = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(XGameSettingDefine.KXGamePlayerTextLanguage, getDefault: false);
		LanguageTypeEnum.languageList.get_Item(settingInitialValue);
		LocalizationManager.Instance.SwitchLanguage(lanKey);
		CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.ChangeSDKLanguage(lanKey);
		Util.ResetStaticStr();
		LocalicationUserStatus.ResetUserStatusLanguageDict();
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SwitchCacheScreensLanguage();
		Signals.Get<LanguageSwitchSignal>().Dispatch();
		ModelFacade4Lobby.GetModel<ModelAnnouncement>().RefreshRedDot();
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ClearAllCache();
		if (CSnap.Core.MonoSingleton<LobbyFactory>.Instance != null)
		{
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.ClearDecoration();
		}
	}

	private void RestoreDefaultLanguage(int lastIndex)
	{
		string playerPrefsWithUserId = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(XGameSettingDefine.KXGamePlayerTextLanguage);
		Signals.Get<SettingDropItemCancelChoose>().Dispatch(playerPrefsWithUserId, lastIndex);
	}
}
