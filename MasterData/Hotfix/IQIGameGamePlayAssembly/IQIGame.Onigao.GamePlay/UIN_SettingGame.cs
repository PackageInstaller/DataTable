using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SettingGame : UIBaseNode
{
	protected class UIB_UIN_SettingGame
	{
		public ExToggleGroup toggleStoryDefaultName { get; protected set; }

		public ExToggleGroup toggleStoryAutoSpeed { get; protected set; }

		public ExToggleGroup toggleFrame { get; protected set; }

		public ExToggleGroup toggleBigSkillAnimation { get; protected set; }

		public ExToggleGroup toggleStoryPlayAuto { get; protected set; }

		public ExToggleGroup toggleQuality { get; protected set; }

		public ExToggleGroup toggleJoystick { get; protected set; }

		public GameObject group_Mobile_JoystickObj { get; protected set; }

		public GameObject group_PC_ScreenObj { get; protected set; }

		public GameObject group_PC_ResolutionObj { get; protected set; }

		public GameObject panel_SettingResolution { get; protected set; }

		public GameObject toggle_PC_Screen { get; protected set; }

		public ExText text_PC_Resolution { get; protected set; }

		public ExButton button_Edit { get; protected set; }

		public GameObject group_BattleAction { get; protected set; }

		public ExButton button_BattleGiveUp { get; protected set; }

		public GameObject group_BattleSkipCloseUp { get; protected set; }

		public GameObject toggle_BattleSkipCloseUp { get; protected set; }

		public ExButton button_BattleRestart { get; protected set; }

		public GameObject group_BattleLockPreview { get; protected set; }

		public GameObject toggle_BattleLockPreview { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggleGroup>("toggleStoryDefaultName", out var value);
			toggleStoryDefaultName = value;
			__binding.TryGetVariableValue<ExToggleGroup>("toggleStoryAutoSpeed", out var value2);
			toggleStoryAutoSpeed = value2;
			__binding.TryGetVariableValue<ExToggleGroup>("toggleFrame", out var value3);
			toggleFrame = value3;
			__binding.TryGetVariableValue<ExToggleGroup>("toggleBigSkillAnimation", out var value4);
			toggleBigSkillAnimation = value4;
			__binding.TryGetVariableValue<ExToggleGroup>("toggleStoryPlayAuto", out var value5);
			toggleStoryPlayAuto = value5;
			__binding.TryGetVariableValue<ExToggleGroup>("toggleQuality", out var value6);
			toggleQuality = value6;
			__binding.TryGetVariableValue<ExToggleGroup>("toggleJoystick", out var value7);
			toggleJoystick = value7;
			__binding.TryGetVariableValue<GameObject>("group_Mobile_JoystickObj", out var value8);
			group_Mobile_JoystickObj = value8;
			__binding.TryGetVariableValue<GameObject>("group_PC_ScreenObj", out var value9);
			group_PC_ScreenObj = value9;
			__binding.TryGetVariableValue<GameObject>("group_PC_ResolutionObj", out var value10);
			group_PC_ResolutionObj = value10;
			__binding.TryGetVariableValue<GameObject>("panel_SettingResolution", out var value11);
			panel_SettingResolution = value11;
			__binding.TryGetVariableValue<GameObject>("toggle_PC_Screen", out var value12);
			toggle_PC_Screen = value12;
			__binding.TryGetVariableValue<ExText>("text_PC_Resolution", out var value13);
			text_PC_Resolution = value13;
			__binding.TryGetVariableValue<ExButton>("button_Edit", out var value14);
			button_Edit = value14;
			__binding.TryGetVariableValue<GameObject>("group_BattleAction", out var value15);
			group_BattleAction = value15;
			__binding.TryGetVariableValue<ExButton>("button_BattleGiveUp", out var value16);
			button_BattleGiveUp = value16;
			__binding.TryGetVariableValue<GameObject>("group_BattleSkipCloseUp", out var value17);
			group_BattleSkipCloseUp = value17;
			__binding.TryGetVariableValue<GameObject>("toggle_BattleSkipCloseUp", out var value18);
			toggle_BattleSkipCloseUp = value18;
			__binding.TryGetVariableValue<ExButton>("button_BattleRestart", out var value19);
			button_BattleRestart = value19;
			__binding.TryGetVariableValue<GameObject>("group_BattleLockPreview", out var value20);
			group_BattleLockPreview = value20;
			__binding.TryGetVariableValue<GameObject>("toggle_BattleLockPreview", out var value21);
			toggle_BattleLockPreview = value21;
		}
	}

	private SettingGameData data;

	private UIN_SettingPCResolution _settingPCRecolution;

	private Resolution _currentResolution;

	private PCDisplayMode _currentDisplayMode;

	private PrearrangedListAdapter<UIN_CommonToggleOn> _pcScreenAdapter;

	private UIN_SettingToggle _battleBigSkillShow;

	private UIN_SettingToggle _battleLockPreview;

	private bool _showBattleButton;

	protected UIB_UIN_SettingGame ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SettingGame();
		ui.InitBinding(csObjBind);
		_settingPCRecolution = InitChildNode<UIN_SettingPCResolution>(ui.panel_SettingResolution);
		_pcScreenAdapter = InitPrearrangedList<UIN_CommonToggleOn>(ui.toggle_PC_Screen, OnPCScreenChanged);
		_pcScreenAdapter.InitSelector(UnitSelectType.ByExToggle, OnPCScreenSelected);
		_battleBigSkillShow = InitChildNode<UIN_SettingToggle>(ui.toggle_BattleSkipCloseUp, showFollowParent: true);
		_battleBigSkillShow.SetOnValueChanged(OnBattleSkipCloseUpChanged);
		_battleLockPreview = InitChildNode<UIN_SettingToggle>(ui.toggle_BattleLockPreview, showFollowParent: true);
		_battleLockPreview.SetOnValueChanged(OnBattleLockPreviewChanged);
	}

	protected override void OnInit()
	{
		bool active = DeviceInfoUtil.GetClientType() == ClientType.Windows;
		ui.group_PC_ResolutionObj.SetActive(active);
		ui.group_PC_ScreenObj.SetActive(active);
	}

	protected override void OnShow()
	{
		Refresh();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button_Edit.onClick.AddListener(OnBtnEdit);
		ui.button_BattleGiveUp.onClick.AddListener(OnBtnBattleGiveUp);
		ui.button_BattleRestart.onClick.AddListener(OnBtnBattleRestart);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Refresh()
	{
		RefreshBattleControls();
		PlayerData playerData = GameDataCenter.PlayerData;
		if (playerData != null)
		{
			data = playerData.setting.gameData;
			_currentResolution = Screen.currentResolution;
			_currentDisplayMode = playerData.setting.selectDisplayMode;
			Show();
			ShowQuality();
			ShowFrame();
			ShowJoystick();
			ShowResolution();
			ShowPCScreen();
		}
	}

	public void SetShowBattleButton(bool showBattleButton)
	{
		_showBattleButton = showBattleButton;
		if (isActive)
		{
			RefreshBattleControls();
		}
	}

	private void RefreshBattleControls()
	{
		ui.group_BattleAction.SetActive(_showBattleButton);
		ui.group_BattleSkipCloseUp.SetActive(_showBattleButton);
		ui.group_BattleLockPreview.SetActive(_showBattleButton);
		if (_showBattleButton)
		{
			BattleRenderContrller battleRenderContrller = Singleton<BattleManager>.Instance?.ctrl;
			bool value = !(battleRenderContrller?.data?.skipCloseUp ?? new PlayerPreferenceBool("Game_BattleSkipCloseUp").Value);
			_battleBigSkillShow.SetValue(value);
			long num = GameDataCenter.PlayerData?.pid ?? 0;
			bool value2 = battleRenderContrller?.lockPreviewEnabled ?? new PlayerPreferenceBool("Game_BattleLockPreview_" + num, defaultValue: true).Value;
			_battleLockPreview.SetValue(value2);
		}
	}

	private void OnBtnBattleGiveUp()
	{
		BattleManager instance = Singleton<BattleManager>.Instance;
		if (instance?.ctrl != null)
		{
			instance.GiveUp();
			CloseParentWindow();
		}
	}

	private void OnBtnBattleRestart()
	{
		BattleManager instance = Singleton<BattleManager>.Instance;
		if (instance?.ctrl != null)
		{
			instance.RequestRestart();
			CloseParentWindow();
		}
	}

	private void OnBattleSkipCloseUpChanged(bool bigSkillShow)
	{
		BattleRenderContrller battleRenderContrller = Singleton<BattleManager>.Instance?.ctrl;
		if (battleRenderContrller != null)
		{
			battleRenderContrller.SkipCloseUp(!bigSkillShow);
		}
		else
		{
			new PlayerPreferenceBool("Game_BattleSkipCloseUp").Value = !bigSkillShow;
		}
	}

	private void OnBattleLockPreviewChanged(bool lockPreviewEnabled)
	{
		BattleRenderContrller battleRenderContrller = Singleton<BattleManager>.Instance?.ctrl;
		if (battleRenderContrller != null)
		{
			battleRenderContrller.SetLockPreviewEnabled(lockPreviewEnabled);
		}
		else
		{
			new PlayerPreferenceBool("Game_BattleLockPreview_" + (GameDataCenter.PlayerData?.pid ?? 0), defaultValue: true).Value = lockPreviewEnabled;
		}
	}

	private void ShowQuality()
	{
		RefreshQualityOptions();
		ShowToggle(ui.toggleQuality, GetQualityIndex((int)data.quality));
	}

	private void ShowToggle(ToggleGroup group, int index)
	{
		if (group.transform.childCount != 0)
		{
			index = Mathf.Clamp(index, 0, group.transform.childCount - 1);
			group.transform.GetChild(index).GetComponent<ExToggle>().isOn = true;
		}
	}

	private void RefreshQualityOptions()
	{
		int qualityOptionCount = GetQualityOptionCount();
		for (int i = 0; i < ui.toggleQuality.transform.childCount; i++)
		{
			ui.toggleQuality.transform.GetChild(i).gameObject.SetActive(i < qualityOptionCount);
		}
	}

	private int GetQualityOptionCount()
	{
		return Mathf.Min(Singleton<SettingModule>.Instance.IsPcPattern() ? 4 : 3, ui.toggleQuality.transform.childCount);
	}

	private int GetQualityIndex(int index)
	{
		int qualityOptionCount = GetQualityOptionCount();
		if (qualityOptionCount <= 0)
		{
			return 0;
		}
		return Mathf.Clamp(index, 0, qualityOptionCount - 1);
	}

	private void ShowFrame()
	{
		ShowToggle(ui.toggleFrame, (int)data.highFrame);
	}

	private void ShowBigSkillAnimation()
	{
		ShowToggle(ui.toggleBigSkillAnimation, (int)data.bigSkillPlayModel);
	}

	private void ShowStoryDefaultName()
	{
		ShowToggle(ui.toggleStoryDefaultName, (int)data.storyDefaultName);
	}

	private void ShowStoryAutoPlay()
	{
		ShowToggle(ui.toggleStoryPlayAuto, (int)data.storyAutoPlay);
	}

	private void ShowStoryAutoSpeed()
	{
		ShowToggle(ui.toggleStoryAutoSpeed, (int)data.storyPlaySpeed);
	}

	private void ShowJoystick()
	{
		ShowToggle(ui.toggleJoystick, (int)data.freeJoystick);
	}

	private void ShowPCScreen()
	{
		if (ui.group_PC_ScreenObj.activeSelf)
		{
			int length = Enum.GetValues(typeof(PCDisplayMode)).Length;
			int currentDisplayMode = (int)_currentDisplayMode;
			_pcScreenAdapter.RefillCells(length, currentDisplayMode);
		}
		RefreshEditState();
	}

	private void ShowResolution()
	{
		ui.text_PC_Resolution.text = string.Format($"{_currentResolution.width}x{_currentResolution.height}");
	}

	public void Save()
	{
		PlayerData playerData = GameDataCenter.PlayerData;
		if (playerData != null)
		{
			int qualityIndex = GetQualityIndex(GetIndex(ui.toggleQuality, (int)data.quality));
			int index = GetIndex(ui.toggleFrame, (int)data.highFrame);
			int item = 0;
			int item2 = 0;
			int item3 = 0;
			int item4 = 0;
			int index2 = GetIndex(ui.toggleJoystick, (int)data.freeJoystick);
			data.Set(Tuple.Create(qualityIndex, index, item, item2, item3, item4, index2));
			playerData.setting.SaveGameData(data);
		}
	}

	private int GetIndex(ToggleGroup group, int defaultIndex)
	{
		Toggle firstActiveToggle = group.GetFirstActiveToggle();
		for (int i = 0; i < group.transform.childCount; i++)
		{
			if (firstActiveToggle != null && firstActiveToggle.transform == group.transform.GetChild(i))
			{
				return i;
			}
		}
		return defaultIndex;
	}

	private void OnPCScreenSelected(int index, UIN_CommonToggleOn node, bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		PlayerData playerData = GameDataCenter.PlayerData;
		if (playerData != null)
		{
			playerData.setting.selectDisplayMode = (PCDisplayMode)index;
			if (_currentDisplayMode == (PCDisplayMode)index)
			{
				RefreshEditState();
				ApplyResolution((PCDisplayMode)index, isRefresh: false);
			}
			else
			{
				_currentDisplayMode = (PCDisplayMode)index;
				RefreshResolution();
			}
		}
	}

	private void OnPCScreenChanged(UIN_CommonToggleOn cell, int index)
	{
		cell.Show(index);
	}

	private void RefreshResolution()
	{
		UpdateDisplayMode(_currentDisplayMode);
		RefreshEditState();
	}

	private void RefreshEditState()
	{
		ui.button_Edit.gameObject.SetActive(_currentDisplayMode == PCDisplayMode.Window);
	}

	private void OnBtnEdit()
	{
		if (_currentDisplayMode == PCDisplayMode.Window)
		{
			_settingPCRecolution.Show(Select);
		}
	}

	private void Select(Resolution select)
	{
		_currentResolution = select;
		ShowResolution();
		ApplyResolution(_currentDisplayMode, isRefresh: true);
	}

	private void UpdateDisplayMode(PCDisplayMode displayMode)
	{
		switch (displayMode)
		{
		case PCDisplayMode.FullScreen:
			Screen.fullScreen = true;
			Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
			break;
		case PCDisplayMode.Window:
			Screen.fullScreen = false;
			Screen.fullScreenMode = FullScreenMode.Windowed;
			break;
		case PCDisplayMode.BorderlessWindow:
			Screen.fullScreen = true;
			Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
			break;
		}
		ApplyResolution(displayMode, isRefresh: true);
	}

	private void ApplyResolution(PCDisplayMode displayMode, bool isRefresh)
	{
		if (displayMode == PCDisplayMode.FullScreen || displayMode == PCDisplayMode.BorderlessWindow)
		{
			_currentResolution = Screen.currentResolution;
			ShowResolution();
			if (isRefresh)
			{
				Screen.SetResolution(_currentResolution.width, _currentResolution.height, fullscreen: true);
			}
			return;
		}
		Resolution currentResolution = new Resolution
		{
			width = 0,
			height = 0
		};
		for (int i = 0; i < APIUISettings.PCResolutions.Count; i++)
		{
			Resolution resolution = APIUISettings.PCResolutions.get_Item(i);
			if (_currentResolution.width >= resolution.width && _currentResolution.height >= resolution.height)
			{
				currentResolution = resolution;
				break;
			}
		}
		if (currentResolution.width == 0 && currentResolution.height == 0)
		{
			currentResolution = _currentResolution;
		}
		_currentResolution = currentResolution;
		ShowResolution();
		if (isRefresh)
		{
			Screen.SetResolution(_currentResolution.width, _currentResolution.height, fullscreen: false);
		}
	}
}
