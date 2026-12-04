#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Setting;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using Main.Client;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class SettingWindowController : AWindowController
{
	public static int PanelSelectedCharacterForCustomSettings;

	private MonoSettingWindowController monoData;

	private List<SettingInformationItemController> _infoItemList = new List<SettingInformationItemController>();

	private int currentPageId;

	private int currentSubPageId;

	[SerializeField]
	private RawImage imgRole;

	private static readonly Dictionary<int, string> SettingPageData = new Dictionary<int, string>
	{
		{ 0, "SettingPageBaseItem" },
		{ 1, "SettingPageBaseItem" },
		{ 2, "SettingPageBaseItem" },
		{ 3, "SettingPageBaseItem" },
		{ 4, "SettingPageBaseItem" }
	};

	private Dictionary<int, GameObject> _pageDict;

	private List<SettingWindowPageData> _pageTabList;

	private List<CommonTabData> _pageBaseTabList;

	public static HashSet<int> NeedShowResetRoleList = new HashSet<int>();

	public ToggleGroup roleShowPanelToggleGroup;

	private bool inGame;

	private int cachedGameSelectedCharacter;

	private bool mUpdateJammingBtn;

	private bool mJammingBtnLastState;

	private bool mJammingBtnInCd;

	private float mJammingCdTotal = -1f;

	private bool mShouldTickJammingBtn;

	public int SourceRoleId;

	public int TargetRoleId;

	public string cachedString;

	private bool isDefaulting;

	protected override void OnOpen()
	{
		inGame = Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6;
		GameSettingManager.IsOpenSettingWindowsPanel = true;
		InitRoleSelect();
		AddUpdate();
		InitializePageData();
		currentPageId = -1;
		currentSubPageId = -1;
		if (Data != null)
		{
			SettingWindowParameterData settingWindowParameterData = (SettingWindowParameterData)Data;
			currentPageId = settingWindowParameterData.mainPage;
			currentSubPageId = settingWindowParameterData.subPage;
			Draw(noChangePage: false, currentPageId);
		}
		else
		{
			Draw();
		}
		InitRoleShowPanel();
		RegisterSignals();
		SetupExitButton();
		SetupZoneName();
		InitJammingBtn();
	}

	private void InitializePageData()
	{
		if (inGame)
		{
			InitializeInGamePageData();
		}
		else
		{
			InitializeOutGamePageData();
		}
	}

	private void InitializeInGamePageData()
	{
		_pageBaseTabList = new List<CommonTabData>
		{
			CreateCommonTabData(30001uL, "Assets/GameRes/UI/Common/Atlas/home/com_icon_23.png"),
			CreateCommonTabData(30035uL, "Assets/GameRes/UI/Common/Atlas/home/com_icon_24.png"),
			CreateCommonTabData(30046uL, "Assets/GameRes/UI/Common/Atlas/home/com_icon_25.png")
		};
		_pageTabList = new List<SettingWindowPageData>
		{
			CreateSettingWindowPageData(SettingWindowPageEnum.Page1),
			CreateSettingWindowPageData(SettingWindowPageEnum.Page2),
			CreateSettingWindowPageData(SettingWindowPageEnum.Page3)
		};
	}

	private void InitializeOutGamePageData()
	{
		_pageBaseTabList = new List<CommonTabData>
		{
			CreateCommonTabData(30001uL, "Assets/GameRes/UI/Common/Atlas/home/com_icon_23.png"),
			CreateCommonTabData(30035uL, "Assets/GameRes/UI/Common/Atlas/home/com_icon_24.png"),
			CreateCommonTabData(30046uL, "Assets/GameRes/UI/Common/Atlas/home/com_icon_25.png"),
			CreateCommonTabData(30057uL, "Assets/GameRes/UI/Common/Atlas/home/com_icon_13.png", "MAIN_SETTING/PAGE_ACCOUNT"),
			CreateCommonTabData(30054uL, "Assets/GameRes/UI/Common/Atlas/home/com_icon_26.png")
		};
		_pageTabList = new List<SettingWindowPageData>
		{
			CreateSettingWindowPageData(SettingWindowPageEnum.Page1),
			CreateSettingWindowPageData(SettingWindowPageEnum.Page2),
			CreateSettingWindowPageData(SettingWindowPageEnum.Page3),
			CreateSettingWindowPageData(SettingWindowPageEnum.Page4, showZoneName: true, needDefault: false),
			CreateSettingWindowPageData(SettingWindowPageEnum.Page5)
		};
	}

	private CommonTabData CreateCommonTabData(ulong titleTxt, string iconPath, string redDot = null)
	{
		return new CommonTabData
		{
			titleTxt = titleTxt,
			iconPath = iconPath,
			redDot = redDot
		};
	}

	private SettingWindowPageData CreateSettingWindowPageData(SettingWindowPageEnum page, bool showZoneName = false, bool needDefault = true)
	{
		return new SettingWindowPageData
		{
			needDefault = needDefault,
			showZoneName = showZoneName,
			pageDataList = ModelSetting.AllConfigData.get_Item((int)page)
		};
	}

	private void RegisterSignals()
	{
		Signals.Get<LanguageSwitchSignal>().AddListener(LanguageReDraw);
		Signals.Get<SettingChangeSelectedRoleSignal>().AddListener(OnChangeSelectRole);
		Signals.Get<SettingItemShowHideSignal>().AddListener(CreateOrShowPageById);
		Signals.Get<SettingItemShowHideByIndexSignal>().AddListener(ToggleThreeItemShowHide);
		Signals.Get<SettingDropItemCancelChoose>().AddListener(DropDownReturnSelect);
		Signals.Get<RefreshLobbyPlayerData>().AddListener(RefreshPlayerLevel);
		Signals.Get<SettingRefreshByPlayerPrefsValue>().AddListener(CreateOrShowPageById);
		Signals.Get<BinderInviteRefreshSignal>().AddListener(BinderCodeReDraw);
		Signals.Get<SettingShowResetStatusChange>().AddListener(OnShowResetStatusChange);
	}

	private void SetupExitButton()
	{
		ulong num = (ulong)(inGame ? 797 : 304);
		UILanguageText component = monoData.txtExit.GetComponent<UILanguageText>();
		if ((bool)component)
		{
			component.textId = num;
		}
		else
		{
			monoData.txtExit.SetText(num);
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		bool flag = ModelFacade4All.GetModel<ModelSetting>().GetMatchType() == E_Room_Match_Type.NewMatch && GameModeUtils.IsPVPMode(LevelUtils.GetGameMode(world));
		monoData.btnExit.gameObject.SetActive(!inGame || (!flag && !LevelUtils.CheckGameMode(world, EGameMode.GM_PVE_LITE)));
	}

	private void SetupZoneName()
	{
		ModelLogin modelLogin = ModelFacade4All.GetModel<ModelLogin>();
		ulong num = 0uL;
		List<RegisterRegions> dataList = PbConfigManager.GetTables().TbRegisterRegions.DataList;
		num = (ulong)(dataList.FirstOrDefault((RegisterRegions cfg) => cfg.ZONE == modelLogin.LocalZoneId)?.ZoneName ?? dataList.FirstOrDefault((RegisterRegions cfg) => cfg.ZONE == 1)?.ZoneName ?? 0);
		monoData.txtZoneName.SetText(num);
	}

	protected override void OnClose()
	{
		GameSettingManager.IsOpenSettingWindowsPanel = false;
		UIUtils.ClearCachedSyncKeyList();
		ResetRoleSelect();
		RemoveUpdate();
		Signals.Get<SettingChangeSignal>().Dispatch();
		UnregisterSignals();
		foreach (SettingInformationItemController infoItem in _infoItemList)
		{
			infoItem.Reset();
			Object.Destroy(infoItem.gameObject);
		}
		_infoItemList.Clear();
		_pageTabList.Clear();
	}

	private void UnregisterSignals()
	{
		Signals.Get<LanguageSwitchSignal>().RemoveListener(LanguageReDraw);
		Signals.Get<SettingChangeSelectedRoleSignal>().RemoveListener(OnChangeSelectRole);
		Signals.Get<SettingItemShowHideSignal>().RemoveListener(CreateOrShowPageById);
		Signals.Get<SettingItemShowHideByIndexSignal>().RemoveListener(ToggleThreeItemShowHide);
		Signals.Get<SettingDropItemCancelChoose>().RemoveListener(DropDownReturnSelect);
		Signals.Get<RefreshLobbyPlayerData>().RemoveListener(RefreshPlayerLevel);
		Signals.Get<SettingRefreshByPlayerPrefsValue>().RemoveListener(CreateOrShowPageById);
		Signals.Get<BinderInviteRefreshSignal>().RemoveListener(BinderCodeReDraw);
		Signals.Get<SettingShowResetStatusChange>().RemoveListener(OnShowResetStatusChange);
	}

	protected override void OnHide()
	{
		if (_pageDict == null)
		{
			return;
		}
		foreach (KeyValuePair<int, GameObject> item in _pageDict)
		{
			Object.Destroy(item.Value);
		}
		CollectionPool<Dictionary<int, GameObject>, KeyValuePair<int, GameObject>>.Release(_pageDict);
		_pageDict = null;
	}

	private void LanguageReDraw()
	{
		Draw(noChangePage: false, 4);
		SetupZoneName();
	}

	private void BinderCodeReDraw()
	{
		Draw(noChangePage: false, 3);
	}

	private void Draw(bool noChangePage = false, int index = 0)
	{
		monoData.ComTitleBar.ClearSelect();
		monoData.ComTitleBar.SetSelectChangeCallback(OnClickTab);
		if (noChangePage || Data != null)
		{
			monoData.ComTitleBar.UpdateScrollView(_pageBaseTabList, currentPageId);
			RefreshPage(currentPageId);
		}
		else
		{
			monoData.ComTitleBar.UpdateScrollView(_pageBaseTabList, index);
			RefreshPage(currentPageId);
		}
	}

	private void OnClickTab(int oldIndex, int newIndex)
	{
		OnClickTab(newIndex);
	}

	private void OnClickTab(int index)
	{
		if (currentPageId != index)
		{
			currentSubPageId = 0;
			RefreshPage(index);
		}
	}

	private void RefreshPage(int index)
	{
		SettingWindowPageData settingWindowPageData = _pageTabList.get_Item(index);
		if (settingWindowPageData == null)
		{
			CSnapLogInstance.Error("SettingWindowController page index error!!!!");
			return;
		}
		currentPageId = index;
		bool flag = settingWindowPageData.pageDataList.Count > 0;
		monoData.goComLeftBtnGrpItem.gameObject.SetActive(flag);
		if (flag)
		{
			List<CommonTabData> list = new List<CommonTabData>();
			for (int i = 0; i < settingWindowPageData.pageDataList.Count; i++)
			{
				SettingWindowSubPageData settingWindowSubPageData = settingWindowPageData.pageDataList.get_Item(i);
				CommonTabData commonTabData = new CommonTabData(i, settingWindowSubPageData.subPageName);
				commonTabData.iconPath = settingWindowSubPageData.iconPath;
				commonTabData.refreshRedDotFunc = settingWindowSubPageData.refreshRedDotFunc;
				commonTabData.redDot = settingWindowSubPageData.redDot;
				commonTabData.redParam = settingWindowSubPageData.redParam;
				commonTabData.redCustomRefreshFunc = settingWindowSubPageData.redCustomRefreshFunc;
				list.Add(commonTabData);
			}
			monoData.scrollLeftTab.SetSelectChangeCallback((int oldIndex, int newIndex) =>
			{
				if (newIndex >= 0)
				{
					ChangePageDetail(list.get_Item(newIndex).index);
				}
			});
			monoData.scrollLeftTab.UpdateScrollView(list, currentSubPageId);
		}
		ChangePageDetail(currentSubPageId, force: true);
	}

	private void InitJammingBtn()
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (inGame && LevelUtils.ChecKWorldValid(world) && GameModeUtils.IsPVEMode(world) && !GameModeUtils.IsMatchGameMode(world, EGameMode.GM_PVE_LITE))
		{
			mJammingCdTotal = (world.GetService<IPbConfigService>(EServiceType.PbConfig) as PbConfigService).GetTables().TbGameConst.Get(60010)?.IntData ?? (-1);
			mShouldTickJammingBtn = true;
			RefreshJammingBtnCdLeft();
			RefreshJammingBtnState();
		}
		else
		{
			mShouldTickJammingBtn = false;
			mJammingBtnLastState = mJammingBtnInCd;
			UIUtils.SetActive(monoData.btnJamming.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnJammingDisable.gameObject, flag: false);
		}
	}

	private void RefreshJammingBtnState()
	{
		mJammingBtnLastState = mJammingBtnInCd;
		UIUtils.SetActive(monoData.btnJamming.gameObject, !mJammingBtnLastState);
		UIUtils.SetActive(monoData.btnJammingDisable.gameObject, mJammingBtnLastState);
	}

	private void RefreshJammingBtnCdLeft()
	{
		if (!mShouldTickJammingBtn)
		{
			return;
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		PVEGameFaceDataComponent singletonComponent = world.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		int num = 0;
		if (singletonComponent.LastJammingTime <= 0f || mJammingCdTotal <= 0f)
		{
			mJammingBtnInCd = false;
		}
		else
		{
			float num2 = world.CommandFrameTime - singletonComponent.LastJammingTime;
			float num3 = mJammingCdTotal - num2;
			if (num3 > 0f)
			{
				mJammingBtnInCd = true;
				num = (int)num3;
			}
			else
			{
				mJammingBtnInCd = false;
			}
		}
		if (mJammingBtnLastState != mJammingBtnInCd)
		{
			RefreshJammingBtnState();
		}
		if (mJammingBtnInCd)
		{
			monoData.txtJammingDisable.SetText(30185uL, num);
		}
		else
		{
			monoData.txtJamming.SetText(30184uL);
		}
	}

	private void RefreshSurrender()
	{
		if (inGame)
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world.IsOBMode)
			{
				return;
			}
			BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(world);
			if (curModeConfigData != null && curModeConfigData.AllowSurrender)
			{
				GameSurrenderComponent singletonComponent = world.GetSingletonComponent<GameSurrenderComponent>(createNew: false);
				Entity entity = PawnUtil.LocalPlayerEntity(world);
				uint num = 1u;
				if (entity != null)
				{
					num = TeamUtils.GetTeamGroupId(world, entity);
				}
				uint num2 = num - 1;
				if (singletonComponent != null && num2 >= 0 && num2 < singletonComponent.TeamSurrenderStateList.Count)
				{
					switch (singletonComponent.TeamSurrenderStateList.get_Item((int)num2))
					{
					case EGameSurrenderState.CannotSurrender:
						monoData.btnSurrender.gameObject.SetActive(value: false);
						monoData.btnSurrender.gameObject.SetActive(value: false);
						break;
					case EGameSurrenderState.WaitOpen:
					{
						monoData.btnSurrender.gameObject.SetActive(value: false);
						monoData.btnSurrenderDisable.gameObject.SetActive(value: true);
						int num4 = (((int)num2 < singletonComponent.TeamSurrenderTimeList.Count) ? ((int)singletonComponent.TeamSurrenderTimeList.get_Item((int)num2)) : 0);
						num4 = (int)((float)num4 - world.CommandFrameTime);
						monoData.txtSurrenderDisable.SetText(18120uL, IntToStringCache.ToStringCached(num4));
						break;
					}
					case EGameSurrenderState.SurrenderVoting:
					case EGameSurrenderState.SurrenderCd:
					{
						monoData.btnSurrender.gameObject.SetActive(value: false);
						monoData.btnSurrenderDisable.gameObject.SetActive(value: true);
						int num3 = (((int)num2 < singletonComponent.TeamSurrenderTimeList.Count) ? ((int)singletonComponent.TeamSurrenderTimeList.get_Item((int)num2)) : 0);
						num3 = (int)((float)(num3 + curModeConfigData.SurrenderCD) - world.CommandFrameTime);
						monoData.txtSurrenderDisable.SetText(18120uL, IntToStringCache.ToStringCached(num3));
						break;
					}
					case EGameSurrenderState.CanSurrender:
						monoData.btnSurrender.gameObject.SetActive(value: true);
						monoData.btnSurrenderDisable.gameObject.SetActive(value: false);
						break;
					case EGameSurrenderState.SurrenderGetRet:
						break;
					}
					return;
				}
			}
		}
		monoData.btnSurrender.gameObject.SetActive(value: false);
		monoData.btnSurrender.gameObject.SetActive(value: false);
	}

	public void ChangePageDetail(int subPageId = 0, bool force = false)
	{
		currentSubPageId = subPageId;
		RefreshRoleShowPanel();
		CreateOrShowPageById(needRefresh: true);
		UIUtils.SetActive(monoData.btnDefault.gameObject, _pageTabList.get_Item(currentPageId).needDefault);
		UIUtils.SetActive(monoData.transZoneId.gameObject, _pageTabList.get_Item(currentPageId).showZoneName);
	}

	private void ReturnToLoginScene()
	{
		ModelLogin model = ModelFacade4All.GetModel<ModelLogin>();
		if (ModelFacade4All.GetModel<ModelPlayer>().IsGuest)
		{
			model.ReturnToLoginState();
		}
		else
		{
			model.SignOutSDK(model.ReturnToLoginState);
		}
	}

	private void CreateOrShowPageById()
	{
		CreateOrShowPageById(needRefresh: false);
	}

	private void CreateOrShowPageById(bool needRefresh)
	{
		if (isDefaulting)
		{
			return;
		}
		if (_pageDict == null)
		{
			_pageDict = CollectionPool<Dictionary<int, GameObject>, KeyValuePair<int, GameObject>>.Get();
		}
		foreach (KeyValuePair<int, GameObject> item in _pageDict)
		{
			if (currentPageId != item.Key)
			{
				item.Value.GetComponent<SettingPageBaseItem>().HidePage();
			}
		}
		string value2;
		if (_pageDict.TryGetValue(currentPageId, out var value))
		{
			SettingPageBaseItem component = value.GetComponent<SettingPageBaseItem>();
			if (component != null)
			{
				component.gameObject.SetActive(value: true);
				component.ShowPage(currentSubPageId, needRefresh);
			}
		}
		else if (SettingPageData.TryGetValue(currentPageId, out value2))
		{
			GameObject gameObject = LoadGoAsset(value2);
			if (gameObject != null)
			{
				gameObject.GetComponent<SettingPageBaseItem>().SetParent(monoData.contentLayout.transform);
				gameObject.GetComponent<SettingPageBaseItem>().Open(currentPageId, currentSubPageId, monoData.transTipsBg);
				gameObject.name = $"SettingPageBaseItem{currentPageId}_{currentSubPageId}";
				_pageDict.Add(currentPageId, gameObject);
			}
		}
		else
		{
			CSnapLogInstance.Error($"[SettingWindowController] {currentPageId} config is null, please check!");
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		RefreshJammingBtnCdLeft();
		RefreshSurrender();
	}

	private void OnJammingBtnClock()
	{
		if (!inGame || mJammingBtnInCd)
		{
			return;
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		Entity entity = PawnUtil.LocalPlayerEntity(world);
		if (entity != null)
		{
			if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("CommonConfirmBoxPanelController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("CommonConfirmBoxPanelController");
			}
			Signals.Get<PosIllegalInfoSignal>().Dispatch();
		}
	}

	private void OnBtnExitClick()
	{
		if (inGame)
		{
			if (!PlayerPrefsManager.IsTodayNoTips("BattleExit_Notice"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageBox(30071uL, 104uL, 4, BtnExitBattleClick, null, null, (bool isOn) =>
				{
					if (isOn)
					{
						PlayerPrefsManager.SetTodayNoTips("BattleExit_Notice");
					}
				}, 0uL);
			}
			else
			{
				BtnExitBattleClick();
			}
		}
		else if (!PlayerPrefsManager.IsTodayNoTips("TodayNoTips_SignOutTips"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageBox(LocalizationManager.Instance.GetLanguage(30068uL), LocalizationManager.Instance.GetLanguage(30069uL), 4, ReturnToLoginScene, null, null, (bool isOn) =>
			{
				if (isOn)
				{
					PlayerPrefsManager.SetTodayNoTips("TodayNoTips_SignOutTips");
				}
			});
		}
		else
		{
			ReturnToLoginScene();
		}
	}

	private void BtnExitBattleClick()
	{
		CommonClientEntryBase.QuitGame();
		if (RuntimeSetting<GameSetting>.inst.EnterLocalDS)
		{
			PlatformAPI.Restart();
			return;
		}
		if (ModelLogin.IsLogined)
		{
			ModelFacade4All.GetModel<ModelBattle>().CS_LeaveBattleRoom(quitRoom: false);
		}
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_ExitGameLoading>();
		Close();
	}

	private void OnBtnDefaultClick()
	{
		if (!PlayerPrefsManager.IsTodayNoTips("SettingDefaultButton_Notice"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageBox(LocalizationManager.Instance.GetLanguage(30070uL), LocalizationManager.Instance.GetLanguage(104uL), 4, BtnDefaultClick, null, null, (bool isOn) =>
			{
				if (isOn)
				{
					PlayerPrefsManager.SetTodayNoTips("SettingDefaultButton_Notice");
				}
			});
		}
		else
		{
			BtnDefaultClick();
		}
	}

	private void BtnDefaultClick()
	{
		isDefaulting = true;
		if (_pageDict.TryGetValue(currentPageId, out var value))
		{
			SettingPageBaseItem component = value.GetComponent<SettingPageBaseItem>();
			if (component != null)
			{
				component.BtnDefault();
			}
		}
		isDefaulting = false;
		CreateOrShowPageById();
	}

	private void CollectAllRoleNeedShowReset()
	{
		NeedShowResetRoleList.Clear();
		foreach (RoleBaseConfig data in PbConfigManager.GetTables().TbRoleBase.DataList)
		{
			int id = data.Id;
			if (CheckRoleNeedShowReset(id))
			{
				NeedShowResetRoleList.Add(id);
			}
		}
	}

	private bool CheckRoleNeedShowReset(int roleId)
	{
		if (roleId == 0)
		{
			CSnapLogInstance.Error("CheckRoleNeedShowReset不应该检查0");
			return false;
		}
		foreach (SettingWindowSubPageData item in ModelSetting.AllConfigData.get_Item(0))
		{
			foreach (SettingItemData itemData in item.itemDataList)
			{
				if (!string.IsNullOrEmpty(itemData.SourcePlayerPrefsName) && GameSettingManager.RoleHasPrefsConfig(itemData.SourcePlayerPrefsName))
				{
					int settingInitialValue = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(itemData.SourcePlayerPrefsName, getDefault: false, 0);
					if (CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(itemData.SourcePlayerPrefsName, getDefault: false, roleId) != settingInitialValue)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private void OnShowResetStatusChange(List<int> roleIdList)
	{
		if (roleIdList == null)
		{
			int num = PlayerPrefs.GetInt(XGameSettingDefine.KXGame_SelectedCharacterForCustomSettings, 0);
			if (num != 0)
			{
				CheckShowResetStatus(num);
			}
			return;
		}
		foreach (int roleId in roleIdList)
		{
			if (roleId != 0)
			{
				CheckShowResetStatus(roleId);
			}
		}
	}

	private void CheckShowResetStatus(int roleId)
	{
		if (roleId == 0)
		{
			return;
		}
		if (CheckRoleNeedShowReset(roleId))
		{
			if (NeedShowResetRoleList.Add(roleId))
			{
				InitRoleSelectedInfo(onlyName: true);
			}
		}
		else if (NeedShowResetRoleList.Remove(roleId))
		{
			InitRoleSelectedInfo(onlyName: true);
		}
	}

	private void OnButtonSurrenderClick()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SendSurrendMsg(EGameSurrenderValueEnum.Agree);
		CloseUI();
	}

	private void ToggleThreeItemShowHide(List<string> playerPrefsList, bool value, bool isOn)
	{
		if (_pageDict.TryGetValue(currentPageId, out var value2))
		{
			SettingPageBaseItem component = value2.GetComponent<SettingPageBaseItem>();
			if (component != null)
			{
				component.ToggleThreeItemShowHide(playerPrefsList, value, isOn);
			}
		}
	}

	private void DropDownReturnSelect(string playerPrefName, int lastIndex)
	{
		if (_pageDict.TryGetValue(currentPageId, out var value))
		{
			SettingPageBaseItem component = value.GetComponent<SettingPageBaseItem>();
			if (component != null)
			{
				component.DropDownReturnSelect(playerPrefName, lastIndex);
			}
		}
	}

	private void RefreshPlayerLevel()
	{
		Draw(noChangePage: true);
	}

	private GameObject LoadGoAsset(string path)
	{
		GameObject gameObject = AssetFacadeAdapter.LoadAsset<GameObject>(path);
		if (!(gameObject != null))
		{
			return null;
		}
		return Object.Instantiate(gameObject);
	}

	private void RefreshRoleShowPanel()
	{
		bool activeInHierarchy = monoData.goRoleShow.gameObject.activeInHierarchy;
		bool subPageNeedRoleShowPanel = _pageTabList.get_Item(currentPageId).pageDataList.get_Item(currentSubPageId).subPageNeedRoleShowPanel;
		if (subPageNeedRoleShowPanel != activeInHierarchy)
		{
			UIUtils.SetActive(monoData.goRoleShow.gameObject, subPageNeedRoleShowPanel);
			if (!subPageNeedRoleShowPanel)
			{
				PlayerPrefs.SetInt(XGameSettingDefine.KXGame_SelectedCharacterForCustomSettings, 0);
			}
			else if (monoData.toggleRole.GetIsOn())
			{
				OnSwitchToggleRole(value: true);
			}
			else
			{
				OnSwitchToggleCom(value: true);
			}
			RefreshBatchApplyBtn();
		}
	}

	private void RefreshBatchApplyBtn()
	{
		bool flag = monoData.toggleRole.IsActive() && monoData.toggleRole.GetIsOn();
		UIUtils.SetActive(monoData.btnUse.gameObject, flag);
	}

	private void OnBatchApplyBtnClick()
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SettingRoleSelPopPanelController"))
		{
			PlayerPrefs.SetInt(XGameSettingDefine.KXGame_RoleSelPanelPopType, 1);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingRoleSelPopPanelController");
		}
	}

	private void InitRoleShowPanel()
	{
		roleShowPanelToggleGroup.allowSwitchOff = false;
		monoData.toggleCom.toggle.group = roleShowPanelToggleGroup;
		monoData.toggleRole.toggle.group = roleShowPanelToggleGroup;
		if (PlayerPrefs.GetInt(XGameSettingDefine.KXGame_SelectedCharacterForCustomSettings, 0) == 0)
		{
			monoData.toggleCom.SetIsOn(isOn: true);
			OnSwitchToggleCom(value: true);
		}
		else
		{
			monoData.toggleRole.SetIsOn(isOn: true);
			OnSwitchToggleRole(value: true);
		}
	}

	private void OnSwitchToggleCom(bool value)
	{
		if (value)
		{
			UIUtils.SetActive(monoData.imgRoleAll.gameObject, flag: true);
			UIUtils.SetActive(monoData.goRoleSel, flag: false);
			UIUtils.RefreshCachedSyncKeyDict();
			RefreshBatchApplyBtn();
			PlayerPrefs.SetInt(XGameSettingDefine.KXGame_SelectedCharacterForCustomSettings, 0);
			CreateOrShowPageById();
		}
	}

	private void OnSwitchToggleRole(bool value)
	{
		if (value)
		{
			UIUtils.SetActive(monoData.imgRoleAll.gameObject, flag: false);
			UIUtils.SetActive(monoData.goRoleSel, flag: true);
			CollectAllRoleNeedShowReset();
			RefreshBatchApplyBtn();
			InitRoleSelectedInfo();
			PlayerPrefs.SetInt(XGameSettingDefine.KXGame_SelectedCharacterForCustomSettings, PanelSelectedCharacterForCustomSettings);
			CreateOrShowPageById();
		}
	}

	private void OnChangeSelectRole()
	{
		InitRoleSelectedInfo();
		PlayerPrefs.SetInt(XGameSettingDefine.KXGame_SelectedCharacterForCustomSettings, PanelSelectedCharacterForCustomSettings);
		CreateOrShowPageById();
	}

	private void InitRoleSelectedInfo(bool onlyName = false)
	{
		int panelSelectedCharacterForCustomSettings = PanelSelectedCharacterForCustomSettings;
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(panelSelectedCharacterForCustomSettings);
		if (roleBaseConfig == null)
		{
			CSnapLogInstance.Error($"[SettingWindowController] tbRoleAvatar is null, {panelSelectedCharacterForCustomSettings} ！");
			return;
		}
		bool flag = NeedShowResetRoleList.Contains(panelSelectedCharacterForCustomSettings);
		monoData.txtName.text = (flag ? (UIUtils.GetLanguageText(roleBaseConfig.Name) + " *") : UIUtils.GetLanguageText(roleBaseConfig.Name));
		if (!onlyName)
		{
			RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
			if (roleAvatarConfig == null)
			{
				CSnapLogInstance.Error($"[SettingWindowController] tbRoleAvatar is null, {panelSelectedCharacterForCustomSettings} ！");
			}
			else
			{
				UIUtils.SetImageAsync(roleAvatarConfig.RoleCard, imgRole);
			}
			RoleType roleType = PbConfigManager.GetTables().TbRoleType.Get(roleBaseConfig.CareerName);
			if (roleType == null)
			{
				CSnapLogInstance.Error($"[SettingWindowController] roleTypeConfig is null, {roleBaseConfig.Id} ！");
			}
			else
			{
				UIUtils.SetImageAsync(roleType.TypeIcon, monoData.imgIcon);
			}
		}
	}

	private void InitRoleSelect()
	{
		if (inGame)
		{
			cachedGameSelectedCharacter = PlayerPrefs.GetInt(XGameSettingDefine.KXGame_SelectedCharacterForCustomSettings, 0);
		}
		else
		{
			cachedGameSelectedCharacter = 0;
		}
		PlayerPrefs.SetInt(XGameSettingDefine.KXGame_SelectedCharacterForCustomSettings, 0);
		int panelSelectedCharacterForCustomSettings = 0;
		if (inGame)
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			uint localRoleEntityId = PawnUtil.GetLocalRoleEntityId(world);
			Entity entity = world.GetEntity(localRoleEntityId);
			if (entity != null)
			{
				RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent, Game>();
				if (component != null)
				{
					panelSelectedCharacterForCustomSettings = (int)component.m_PlayerRoleId;
				}
			}
		}
		else
		{
			ModelTroop model = ModelFacade4All.GetModel<ModelTroop>();
			TroopUserData troop = model.GetTroop(model.CurTroopOutIndex);
			if (troop.aryTroopInfo.Length != 0)
			{
				int skinId = troop.aryTroopInfo[0].skinId;
				RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(skinId);
				if (roleSkin != null)
				{
					panelSelectedCharacterForCustomSettings = roleSkin.RoleId;
				}
			}
		}
		PanelSelectedCharacterForCustomSettings = panelSelectedCharacterForCustomSettings;
	}

	private void ResetRoleSelect()
	{
		PlayerPrefs.SetInt(XGameSettingDefine.KXGame_SelectedCharacterForCustomSettings, cachedGameSelectedCharacter);
		PanelSelectedCharacterForCustomSettings = 0;
		cachedGameSelectedCharacter = 0;
	}

	private void OnRoleSwitchBtnClick()
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SettingRoleSelPopPanelController"))
		{
			PlayerPrefs.SetInt(XGameSettingDefine.KXGame_RoleSelPanelPopType, 0);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingRoleSelPopPanelController");
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSettingWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnDefault.onClick.AddListener(OnBtnDefaultClick);
		monoData.btnExit.onClick.AddListener(OnBtnExitClick);
		monoData.btnJamming.onClick.AddListener(OnJammingBtnClock);
		monoData.btnSurrender.onClick.AddListener(OnButtonSurrenderClick);
		monoData.btnSwitch.onClick.AddListener(OnRoleSwitchBtnClick);
		monoData.btnUse.onClick.AddListener(OnBatchApplyBtnClick);
		monoData.toggleCom.onValueChanged.AddListener(OnSwitchToggleCom);
		monoData.toggleRole.onValueChanged.AddListener(OnSwitchToggleRole);
	}

	protected override void RemoveListeners()
	{
		monoData.btnDefault.onClick.RemoveListener(OnBtnDefaultClick);
		monoData.btnExit.onClick.RemoveListener(OnBtnExitClick);
		monoData.btnJamming.onClick.RemoveListener(OnJammingBtnClock);
		monoData.btnSurrender.onClick.RemoveListener(OnButtonSurrenderClick);
		monoData.btnUse.onClick.RemoveListener(OnBatchApplyBtnClick);
		monoData.btnSwitch.onClick.RemoveListener(OnRoleSwitchBtnClick);
		monoData.toggleCom.onValueChanged.RemoveListener(OnSwitchToggleCom);
		monoData.toggleRole.onValueChanged.RemoveListener(OnSwitchToggleRole);
	}
}
