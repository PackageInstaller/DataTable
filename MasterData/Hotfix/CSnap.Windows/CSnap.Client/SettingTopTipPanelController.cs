#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Main.Client;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class SettingTopTipPanelController : APanelController
{
	private MonoSettingTopTipPanelController monoData;

	private bool _isNoCollapse;

	private BaseSettingPanelController _basePanelController;

	private Vector3 _localScale;

	private float _localAlpha;

	private CanvasGroup _localCanvasGroup;

	private ModelSetting _setting;

	private Dictionary<string, BaseSettingPanelController> _operationPanelDict;

	private bool isChange;

	protected override void OnOpen()
	{
		InitializeUI();
		SetupSignals();
		SetupPanels();
		Signals.Get<OperationSettingSelectSignal>().Dispatch("FirePanelController");
		SetInputEnable(enable: false);
		monoData.content.GetComponent<RectTransform>().anchoredPosition = Vector3.zero;
	}

	protected override void OnClose()
	{
		CleanupSignals();
		CleanupUI();
		SetInputEnable(enable: true);
		isChange = false;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void InitializeUI()
	{
		_isNoCollapse = true;
		UpdateCollapseUI();
		isChange = false;
		_basePanelController = null;
		_localScale = Vector3.zero;
		_localAlpha = 0f;
	}

	private void SetupSignals()
	{
		Signals.Get<OperationSettingSelectSignal>().AddListener(RefreshBeSelect);
		Signals.Get<OperationSettingChangeBackSignal>().AddListener(ResetSlider);
		Signals.Get<OperationSettingBroadcastChange>().AddListener(OnSettingPanelChange);
	}

	private void SetupPanels()
	{
		_setting = ModelFacade4All.GetModel<ModelSetting>();
		_operationPanelDict = _setting.GetGameSettingInOperationPanelDict();
	}

	private void CleanupSignals()
	{
		Signals.Get<OperationSettingSelectSignal>().RemoveListener(RefreshBeSelect);
		Signals.Get<OperationSettingChangeBackSignal>().RemoveListener(ResetSlider);
		Signals.Get<OperationSettingBroadcastChange>().RemoveListener(OnSettingPanelChange);
	}

	private void CleanupUI()
	{
		SettingWindowParameterData param = new SettingWindowParameterData(0, 2);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingWindowController", param);
		Signals.Get<InGameSettingSignal>().Dispatch(arg1: false);
		if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SettingBaseLayoutPanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("SettingBaseLayoutPanelController");
		}
	}

	private void OnSettingPanelChange(bool state)
	{
		if (!isChange & state)
		{
			isChange = true;
		}
	}

	private void ResetSlider(string screenId, OperationData data)
	{
		RefreshBeSelect();
	}

	private void RefreshBeSelect(string screenId = null)
	{
		if (screenId == null)
		{
			ResetSliderToDefault();
		}
		else
		{
			UpdateSelectedPanel(screenId);
		}
	}

	private void ResetSliderToDefault()
	{
		monoData.sliderScale.value = 100f;
		monoData.sliderAlpha.value = 100f;
		_basePanelController = null;
		_localCanvasGroup = null;
	}

	private void UpdateSliderRanges(SettingCustomizeConfig data)
	{
		monoData.sliderScale.minValue = data.SizeRangeX;
		monoData.sliderScale.maxValue = data.SizeRangeY;
		monoData.sliderAlpha.minValue = data.AlphaRangeX;
		monoData.sliderAlpha.maxValue = data.AlphaRangeY;
	}

	private void UpdateSelectedPanel(string screenId)
	{
		if (!_operationPanelDict.TryGetValue(screenId, out _basePanelController))
		{
			CSnapLogInstance.Error("[SettingTopTipPanelController] BeSelectPanel is not Exist!!!!");
			return;
		}
		SettingCustomizeConfig settingCustomizeConfig = PbConfigManager.GetTables().TbSettingCustomizeConfig.Get(screenId);
		if (settingCustomizeConfig == null)
		{
			CSnapLogInstance.Error("[SettingTopTipPanelController] BeSelectPanel:" + screenId + " config is not Exist!!!!");
			return;
		}
		float value = _basePanelController.transform.localScale.x * 100f;
		UpdateSliderRanges(settingCustomizeConfig);
		monoData.sliderScale.value = value;
		_localCanvasGroup = _basePanelController.transform.GetComponent<CanvasGroup>();
		monoData.sliderAlpha.value = 100f * ((_localCanvasGroup != null) ? _localCanvasGroup.alpha : 1f);
	}

	private void OnBtnExitClick()
	{
		Signals.Get<OperationSettingIsChangeSignal>().Dispatch();
		if (isChange && !PlayerPrefsManager.IsTodayNoTips("SettingCustomOperation_Notice"))
		{
			ShowExitConfirmationDialog();
		}
		else
		{
			BtnExitClick();
		}
	}

	private void ShowExitConfirmationDialog()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageBox(LocalizationManager.Instance.GetLanguage(30065uL), LocalizationManager.Instance.GetLanguage(30064uL), 4, () =>
		{
			BtnExitClick();
		}, () =>
		{
			isChange = false;
		}, null, (bool isOn) =>
		{
			if (isOn)
			{
				PlayerPrefsManager.SetTodayNoTips("SettingCustomOperation_Notice");
			}
		});
	}

	private void BtnExitClick(bool save = false)
	{
		CleanupPanels(save);
		CloseRelatedScreens();
	}

	private void CleanupPanels(bool save)
	{
		foreach (KeyValuePair<string, BaseSettingPanelController> item in _operationPanelDict)
		{
			BaseSettingPanelUtil.ExistOperationCustom(item.Value.ScreenId, save);
		}
		_operationPanelDict.Clear();
		_operationPanelDict = null;
	}

	private void CloseRelatedScreens()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 6)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("InGameWindowController");
		}
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("SettingTopTipPanelController");
	}

	private void OnBtnResetClick()
	{
		if (!PlayerPrefsManager.IsTodayNoTips("SettingCustomOperation_Notice"))
		{
			ShowResetConfirmationDialog();
		}
		else
		{
			ModelSetting.ResetAllSetting();
		}
	}

	private void ShowResetConfirmationDialog()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageBox(LocalizationManager.Instance.GetLanguage(30063uL), LocalizationManager.Instance.GetLanguage(30064uL), 4, ModelSetting.ResetAllSetting, null, null, (bool isOn) =>
		{
			if (isOn)
			{
				PlayerPrefsManager.SetTodayNoTips("SettingCustomOperation_Notice");
			}
		});
	}

	private void OnBtnSaveClick()
	{
		Signals.Get<OperationSettingIsChangeSignal>().Dispatch();
		if (isChange && !PlayerPrefsManager.IsTodayNoTips("SettingCustomOperation_Notice"))
		{
			ShowSaveConfirmationDialog();
		}
		else
		{
			SaveAndExit();
		}
	}

	private void ShowSaveConfirmationDialog()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageBox(LocalizationManager.Instance.GetLanguage(30072uL), LocalizationManager.Instance.GetLanguage(30064uL), 4, SaveAndExit, () =>
		{
			isChange = false;
		}, null, (bool isOn) =>
		{
			if (isOn)
			{
				PlayerPrefsManager.SetTodayNoTips("SettingCustomOperation_Notice");
			}
		});
	}

	private void SaveAndExit()
	{
		BtnSaveClick();
		BtnExitClick(save: true);
	}

	private void BtnSaveClick()
	{
		ModelSetting.SaveAllSetting();
		_setting.InitOperation();
		foreach (KeyValuePair<string, BaseSettingPanelController> item in _operationPanelDict)
		{
			BaseSettingPanelUtil.ExistOperationCustom(item.Value.ScreenId, save: true);
		}
	}

	private void OnBtnLeftClick()
	{
		BaseSettingPanelUtil.SetPositionOffset(-1, 0, _basePanelController.rectTransform, _basePanelController.ScreenId);
	}

	private void OnBtnLongPressLeftClick(bool isGray)
	{
		if (!isGray)
		{
			OnBtnLeftClick();
		}
	}

	private void OnBtnRightClick()
	{
		BaseSettingPanelUtil.SetPositionOffset(1, 0, _basePanelController.rectTransform, _basePanelController.ScreenId);
	}

	private void OnBtnLongPressRightClick(bool isGray)
	{
		if (!isGray)
		{
			OnBtnRightClick();
		}
	}

	private void OnBtnTopClick()
	{
		BaseSettingPanelUtil.SetPositionOffset(0, 1, _basePanelController.rectTransform, _basePanelController.ScreenId);
	}

	private void OnBtnLongPressTopClick(bool isGray)
	{
		if (!isGray)
		{
			OnBtnTopClick();
		}
	}

	private void OnBtnDownClick()
	{
		BaseSettingPanelUtil.SetPositionOffset(0, -1, _basePanelController.rectTransform, _basePanelController.ScreenId);
	}

	private void OnBtnLongPressDownClick(bool isGray)
	{
		if (!isGray)
		{
			OnBtnDownClick();
		}
	}

	private void OnBtnCollapseClick()
	{
		_isNoCollapse = !_isNoCollapse;
		UpdateCollapseUI();
	}

	private void UpdateCollapseUI()
	{
		monoData.transContent.gameObject.SetActive(_isNoCollapse);
		UIUtils.SetActive(monoData.transArrowUp.gameObject, _isNoCollapse);
		UIUtils.SetActive(monoData.transArrowDown.gameObject, !_isNoCollapse);
	}

	private void OnScaleSliderValueChange(float value)
	{
		monoData.txtScale.SetText($"{value}%");
		_localScale.Set(value / 100f, value / 100f, 1f);
		if ((bool)_basePanelController)
		{
			_basePanelController.transform.localScale = _localScale;
		}
	}

	private void OnAlphaSliderValueChange(float value)
	{
		monoData.txtAlpha.SetText($"{value}%");
		_localAlpha = value / 100f;
		if ((bool)_localCanvasGroup)
		{
			_localCanvasGroup.alpha = _localAlpha;
		}
	}

	private void SetInputEnable(bool enable)
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IInputService>(EServiceType.Input).ChangeInputServiceState(enable);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSettingTopTipPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnExit.onClick.AddListener(OnBtnExitClick);
		monoData.btnReset.onClick.AddListener(OnBtnResetClick);
		monoData.btnSave.onClick.AddListener(OnBtnSaveClick);
		monoData.btnLeft.onClick.AddListener(OnBtnLeftClick);
		monoData.btnRight.onClick.AddListener(OnBtnRightClick);
		monoData.btnTop.onClick.AddListener(OnBtnTopClick);
		monoData.btnDown.onClick.AddListener(OnBtnDownClick);
		monoData.btnCollapse.onClick.AddListener(OnBtnCollapseClick);
		UIButton btnLeft = monoData.btnLeft;
		btnLeft.longPressOnClick = (Action<bool>)Delegate.Combine(btnLeft.longPressOnClick, new Action<bool>(OnBtnLongPressLeftClick));
		UIButton btnRight = monoData.btnRight;
		btnRight.longPressOnClick = (Action<bool>)Delegate.Combine(btnRight.longPressOnClick, new Action<bool>(OnBtnLongPressRightClick));
		UIButton btnTop = monoData.btnTop;
		btnTop.longPressOnClick = (Action<bool>)Delegate.Combine(btnTop.longPressOnClick, new Action<bool>(OnBtnLongPressTopClick));
		UIButton btnDown = monoData.btnDown;
		btnDown.longPressOnClick = (Action<bool>)Delegate.Combine(btnDown.longPressOnClick, new Action<bool>(OnBtnLongPressDownClick));
		monoData.sliderScale.onValueChanged.AddListener(OnScaleSliderValueChange);
		monoData.sliderAlpha.onValueChanged.AddListener(OnAlphaSliderValueChange);
	}

	protected override void RemoveListeners()
	{
		monoData.btnExit.onClick.RemoveListener(OnBtnExitClick);
		monoData.btnReset.onClick.RemoveListener(OnBtnResetClick);
		monoData.btnSave.onClick.RemoveListener(OnBtnSaveClick);
		monoData.btnLeft.onClick.RemoveListener(OnBtnLeftClick);
		monoData.btnRight.onClick.RemoveListener(OnBtnRightClick);
		monoData.btnTop.onClick.RemoveListener(OnBtnTopClick);
		monoData.btnDown.onClick.RemoveListener(OnBtnDownClick);
		monoData.btnCollapse.onClick.RemoveListener(OnBtnCollapseClick);
		UIButton btnLeft = monoData.btnLeft;
		btnLeft.longPressOnClick = (Action<bool>)Delegate.Remove(btnLeft.longPressOnClick, new Action<bool>(OnBtnLongPressLeftClick));
		UIButton btnRight = monoData.btnRight;
		btnRight.longPressOnClick = (Action<bool>)Delegate.Remove(btnRight.longPressOnClick, new Action<bool>(OnBtnLongPressRightClick));
		UIButton btnTop = monoData.btnTop;
		btnTop.longPressOnClick = (Action<bool>)Delegate.Remove(btnTop.longPressOnClick, new Action<bool>(OnBtnLongPressTopClick));
		UIButton btnDown = monoData.btnDown;
		btnDown.longPressOnClick = (Action<bool>)Delegate.Remove(btnDown.longPressOnClick, new Action<bool>(OnBtnLongPressDownClick));
		monoData.sliderScale.onValueChanged.RemoveListener(OnScaleSliderValueChange);
		monoData.sliderAlpha.onValueChanged.RemoveListener(OnAlphaSliderValueChange);
	}
}
