#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Gameplay;
using Main.Client;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.client;

namespace CSnap.Client;

public class SettingInformationItemController : UILoopCell
{
	private static string ActiveSliderHandleAsset = "Assets/GameRes/UI/Common/Atlas/setting/Sli_Setting_Soundpiont.png";

	private static string DeActiveSliderHandleAsset = "Assets/GameRes/UI/Common/Atlas/setting/Sli_Setting_Soundpiont_1.png";

	public Transform transGroupTitle;

	public Transform transContent;

	public Transform transGroupLine;

	public UITextMeshPro txtDisableTips;

	public UITextMeshPro txtSettingName;

	public UITextMeshPro txtName;

	public UIButton btnTip;

	public UIButton btnResetDropDown;

	public UIDropDown dropdownType;

	public UIButton btnGo;

	public Transform transSliderGroup;

	public UISlider slider;

	public UITextMeshPro txtSliderNum;

	public Transform transToggleGroup;

	public Toggle toggleSwitchOff;

	public Toggle toggleSwitchOn;

	public GroupItemButtonController transButtonGroup;

	public GroupItemButton btnFirst;

	public GroupItemButton btnSecond;

	public GroupItemButton btnThird;

	public GroupItemButton btnFourth;

	public Transform transAudioSliderGroup;

	public UISlider audioSlider;

	public UITextMeshPro txtAudioSliderNum;

	public UIToggleEx toggleAudio;

	public CanvasGroup canvasGroupRoot;

	public GroupItemButtonController transVideoButtonGroup;

	[SerializeField]
	public SettingItemData settingData;

	private Action setDefaultFunc;

	private List<UIToggleEx> Toggles = new List<UIToggleEx>();

	private MonoSettingInformationItem _monoData;

	private Action refreshPage;

	private Dictionary<string, List<SettingChildItemBase>> _childInfoItemList = new Dictionary<string, List<SettingChildItemBase>>();

	private SettingMediaSkipItem _mediaSkipItem;

	private int itemDefaultValue;

	private int cachedTitleName;

	private bool currentShowReset;

	private const int needChooseRole = 30291;

	private const int needChooseCommon = 30292;

	public Transform transHorizontal
	{
		get
		{
			if (_monoData != null)
			{
				return _monoData.transHorizontal;
			}
			return null;
		}
	}

	public string playerPrefsName => settingData.PlayerPrefsName;

	protected override void OnInit()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoSettingInformationItem>();
		}
	}

	public void Reset()
	{
		dropdownType.onValueChanged.RemoveAllListeners();
		btnGo.onClick.RemoveAllListeners();
		btnTip.onClick.RemoveAllListeners();
		slider.onValueChanged.RemoveAllListeners();
		toggleSwitchOff.onValueChanged.RemoveListener(OnSwitchCallOff);
		toggleSwitchOn.onValueChanged.RemoveListener(OnSwitchCallOn);
		audioSlider.onValueChanged.RemoveAllListeners();
		toggleAudio.onValueChanged.RemoveListener(OnAudioSwitchCall);
		_monoData.btnResetToggles.onClick.RemoveAllListeners();
		_monoData.btnResetToggle.onClick.RemoveAllListeners();
		_monoData.btnResetSlider.onClick.RemoveAllListeners();
		btnResetDropDown.onClick.RemoveAllListeners();
		btnFirst.OnReset();
		btnSecond.OnReset();
		btnThird.OnReset();
		btnFourth.OnReset();
		setDefaultFunc = null;
		ResetCommunityJumeItem();
	}

	private void InitItemDefaultValue()
	{
		itemDefaultValue = UIUtils.GetItemDefaultValue(settingData);
		CheckShowReset(isInit: true);
	}

	public void Draw(SettingItemData data)
	{
		SetEnable(data.enable);
		settingData = data;
		refreshPage = null;
		transGroupTitle.gameObject.SetActive(settingData.Type == SettingItemType.TitleName);
		transGroupLine.gameObject.SetActive(settingData.Type == SettingItemType.GroupLine);
		transContent.gameObject.SetActive(settingData.Type != SettingItemType.TitleName && settingData.Type != SettingItemType.GroupLine && settingData.Type != SettingItemType.Video && settingData.Type != SettingItemType.HLayout && settingData.Type != SettingItemType.EndHorizontal && settingData.Type != SettingItemType.CommunityJump);
		UIUtils.SetActive(_monoData.transVideo.gameObject, settingData.Type == SettingItemType.Video);
		UIUtils.SetActive(_monoData.transHorizontal.gameObject, settingData.Type == SettingItemType.HLayout);
		UIUtils.SetActive(_monoData.imgName.gameObject, flag: false);
		UIUtils.SetActive(_monoData.transCommunityJump.gameObject, settingData.Type == SettingItemType.CommunityJump);
		if (settingData.Type == SettingItemType.TitleName)
		{
			txtSettingName.SetText(settingData.TitleName);
		}
		else
		{
			if (settingData.Type == SettingItemType.GroupLine)
			{
				return;
			}
			if (settingData.Type == SettingItemType.HLayout)
			{
				SettingLayOutDataItemData layOutData = (SettingLayOutDataItemData)settingData;
				RefreshPageItem(layOutData.baseDataList);
				transVideoButtonGroup.InitButtonController();
				int initialValue = layOutData.GetInitialValue(getDefault: false);
				PlayerPrefs.SetInt(layOutData.PlayerPrefsName, initialValue);
				transVideoButtonGroup.SetValueWithNotify(initialValue, layOutData.SourcePlayerPrefsName);
				setDefaultFunc = () =>
				{
					int initialValue5 = layOutData.GetInitialValue(getDefault: true);
					transVideoButtonGroup.SetValueWithNotify(initialValue5, layOutData.SourcePlayerPrefsName);
					PlayerPrefs.SetInt(layOutData.PlayerPrefsName, initialValue5);
				};
			}
			else
			{
				if (settingData.Type == SettingItemType.Video)
				{
					return;
				}
				if (settingData.Type == SettingItemType.OperationLayoutList)
				{
					CSnapLogInstance.Error("[SettingInformationItem]OperationLayoutList只出现在HLayout里，单独出现的未开发 " + settingData.SourcePlayerPrefsName);
					return;
				}
				if (settingData.Type == SettingItemType.CommunityJump)
				{
					AddCommunityJumpItem();
					return;
				}
				switch (settingData.Type)
				{
				case SettingItemType.DropDown:
				case SettingItemType.Slider:
				case SettingItemType.Toggle:
				case SettingItemType.AudioSlider:
				case SettingItemType.ButtonGroup:
					InitItemDefaultValue();
					break;
				}
				if (settingData.SourcePlayerPrefsName != null)
				{
					SettingStaticConfig settingStaticConfig = PbConfigManager.GetTables().TbSettingStaticConfig.Get(settingData.SourcePlayerPrefsName);
					if (settingStaticConfig == null)
					{
						CSnapLogInstance.Error("[SettingInformationItem]缺少配置 " + settingData.SourcePlayerPrefsName);
						return;
					}
					settingData.MaxValue = settingStaticConfig.MaxValue;
					settingData.TipsName = (ulong)settingStaticConfig.TipsName.GetValueOrDefault();
					if (settingStaticConfig.IsControlOther)
					{
						refreshPage = RefreshControlItem;
					}
					if (settingStaticConfig.TitleName.HasValue)
					{
						cachedTitleName = settingStaticConfig.TitleName.Value;
						SetTextName();
					}
					else
					{
						cachedTitleName = 0;
						SetTextName();
						CSnapLogInstance.Error("[SettingInformationItem]缺少配置TitleName: " + settingData.SourcePlayerPrefsName);
					}
				}
				else
				{
					cachedTitleName = (int)settingData.TitleName;
					SetTextName();
				}
				btnTip.gameObject.SetActive(settingData.TipsName != 0);
				if (settingData.TipsName != 0L)
				{
					btnTip.onClick.AddListener(OnTipsClick);
				}
				else
				{
					btnTip.onClick.RemoveListener(OnTipsClick);
				}
				switch (settingData.SettingItemStatus)
				{
				case ESettingItemStatus.Disable:
				case ESettingItemStatus.Hide:
					DisableItem();
					return;
				case ESettingItemStatus.Enable:
					EnableItem();
					break;
				}
				switch (settingData.Type)
				{
				case SettingItemType.DropDown:
					btnResetDropDown.onClick.AddListener(ResetDropDown);
					dropdownType.ClearOptions();
					dropdownType.AddOptions(settingData.GetDropDownList());
					dropdownType.value = settingData.GetInitialValue(getDefault: false);
					dropdownType.onValueChanged.RemoveListener(OnDropDownCall);
					dropdownType.onValueChanged.AddListener(OnDropDownCall);
					setDefaultFunc = ResetDropDown;
					break;
				case SettingItemType.BtnGo:
					if (settingData.btnStr != 0)
					{
						_monoData.txtBtn.SetText(settingData.btnStr);
					}
					else if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 6)
					{
						if (!ModelFacade4Lobby.GetModel<ModelInvite>().HasBindPlayer())
						{
							_monoData.txtBtn.SetText(8491uL);
						}
						else
						{
							_monoData.txtBtn.SetText(ModelFacade4Lobby.GetModel<ModelInvite>().GetBinderCode());
						}
					}
					UIUtils.SetActive(_monoData.imgRedPoint.gameObject, settingData.redCheckFunc?.Invoke() ?? false);
					btnGo.onClick.AddListener(OnBtnGoCall);
					break;
				case SettingItemType.Slider:
				{
					_monoData.btnResetSlider.onClick.AddListener(ResetSlider);
					slider.onValueChanged.RemoveListener(OnSliderCall);
					slider.onValueChanged.AddListener(OnSliderCall);
					int initialValue2 = settingData.GetInitialValue(getDefault: false);
					slider.maxValue = settingData.MaxValue;
					slider.value = initialValue2;
					SetSliderNum(initialValue2);
					setDefaultFunc = ResetSlider;
					break;
				}
				case SettingItemType.Toggle:
				{
					bool flag = false;
					_monoData.btnResetToggle.onClick.AddListener(ResetToggle);
					int initialValue3 = settingData.GetInitialValue(getDefault: false);
					if (toggleSwitchOff.TryGetComponent<UIToggleEx>(out var component))
					{
						component.SetIsOnWithoutNotify(initialValue3 == 0);
						if (!flag)
						{
							flag = component.GetIsOn();
						}
						component.toggle.group = transToggleGroup.GetComponent<ToggleGroup>();
						component.toggle.group.allowSwitchOff = false;
						component.Reset();
						component.onValueChanged.RemoveListener(OnSwitchCallOff);
						component.onValueChanged.AddListener(OnSwitchCallOff);
					}
					if (toggleSwitchOn.TryGetComponent<UIToggleEx>(out var component2))
					{
						component2.SetIsOnWithoutNotify(initialValue3 == 1);
						if (!flag)
						{
							flag = component2.GetIsOn();
						}
						component2.toggle.group = transToggleGroup.GetComponent<ToggleGroup>();
						component2.toggle.group.allowSwitchOff = false;
						component2.Reset();
						component2.onValueChanged.RemoveListener(OnSwitchCallOn);
						component2.onValueChanged.AddListener(OnSwitchCallOn);
					}
					if (!flag)
					{
						Log.Error($"[SettingInformationItemController] ToggleSwitch 设置默认值错误，toggle没初始值 toggleValue：{initialValue3} playerPrefsName:{playerPrefsName}");
					}
					setDefaultFunc = ResetToggle;
					break;
				}
				case SettingItemType.ButtonGroup:
				{
					_monoData.btnResetToggles.onClick.AddListener(ResetButtonGroup);
					SettingToggleItemData settingToggleItemData = (SettingToggleItemData)settingData;
					List<ulong> toggleShowStrs = settingToggleItemData.ToggleShowStrs;
					SettingUtility.CheckButtonCountAndBind(settingToggleItemData.buttonGroupCount, 1, btnFirst, ExclusiveActionFirst, toggleShowStrs);
					SettingUtility.CheckButtonCountAndBind(settingToggleItemData.buttonGroupCount, 2, btnSecond, ExclusiveActionSecond, toggleShowStrs);
					SettingUtility.CheckButtonCountAndBind(settingToggleItemData.buttonGroupCount, 3, btnThird, ExclusiveActionThird, toggleShowStrs);
					SettingUtility.CheckButtonCountAndBind(settingToggleItemData.buttonGroupCount, 4, btnFourth, ExclusiveActionFourth, toggleShowStrs);
					int initialValue4 = settingToggleItemData.GetInitialValue(getDefault: false);
					transButtonGroup.SetValueWithNotify(initialValue4, settingToggleItemData.SourcePlayerPrefsName);
					setDefaultFunc = ResetButtonGroup;
					break;
				}
				case SettingItemType.AudioSlider:
				{
					_monoData.btnResetVolume.onClick.RemoveListener(ResetAudioSlider);
					_monoData.btnResetVolume.onClick.AddListener(ResetAudioSlider);
					audioSlider.onValueChanged.RemoveListener(OnAudioSliderCall);
					audioSlider.onValueChanged.AddListener(OnAudioSliderCall);
					toggleAudio.onValueChanged.RemoveListener(OnAudioSwitchCall);
					toggleAudio.onValueChanged.AddListener(OnAudioSwitchCall);
					int num = (settingData.BooleanValue ? settingData.GetInitialValue(getDefault: false) : 0);
					txtAudioSliderNum.SetText(IntToStringCache.ToStringCached(num));
					audioSlider.SetValueWithoutNotify(num);
					toggleAudio.SetIsOnWithoutNotify(settingData.BooleanValue);
					setDefaultFunc = ResetAudioSlider;
					break;
				}
				case SettingItemType.ContentTxt:
				{
					SettingContentTxtItemData settingContentTxtItemData = (SettingContentTxtItemData)settingData;
					_monoData.txtEnd.SetText(settingContentTxtItemData.endStr);
					_monoData.txtContent.SetText(settingContentTxtItemData.contentStr);
					if (string.IsNullOrEmpty(settingContentTxtItemData.endImgPath))
					{
						UIUtils.SetActive(_monoData.imgEnd.gameObject, flag: false);
					}
					else
					{
						Sprite sprite = AssetFacadeAdapter.LoadSprite(settingContentTxtItemData.endImgPath);
						UIUtils.SetActive(_monoData.imgEnd.gameObject, sprite != null);
						if (sprite != null)
						{
							_monoData.imgEnd.sprite = sprite;
							_monoData.imgEnd.SetNativeSize();
						}
					}
					if (string.IsNullOrEmpty(settingContentTxtItemData.titleImgPath))
					{
						UIUtils.SetActive(_monoData.imgName.gameObject, flag: false);
						break;
					}
					Sprite sprite2 = AssetFacadeAdapter.LoadSprite(settingContentTxtItemData.titleImgPath);
					UIUtils.SetActive(_monoData.imgName.gameObject, sprite2 != null);
					if (sprite2 != null)
					{
						_monoData.imgName.sprite = sprite2;
					}
					break;
				}
				case SettingItemType.OperationLayoutList:
				case SettingItemType.GroupLine:
				case SettingItemType.Video:
					break;
				case SettingItemType.HLayout:
					break;
				}
			}
		}
	}

	public void DisableItem()
	{
		dropdownType.gameObject.SetActive(value: false);
		btnGo.gameObject.SetActive(value: false);
		transSliderGroup.gameObject.SetActive(value: false);
		transToggleGroup.gameObject.SetActive(value: false);
		transButtonGroup.gameObject.SetActive(value: false);
		transAudioSliderGroup.gameObject.SetActive(value: false);
		UIUtils.SetActive(_monoData.goDisPreset, flag: true);
		int value = ((settingData.currentSelectedRoleId == 0) ? 30291 : 30292);
		txtDisableTips.SetText(UIUtils.GetLanguageText(value));
		UIUtils.SetActive(_monoData.transTxt.gameObject, flag: false);
	}

	public void EnableItem()
	{
		dropdownType.gameObject.SetActive(settingData.Type == SettingItemType.DropDown);
		btnGo.gameObject.SetActive(settingData.Type == SettingItemType.BtnGo);
		transSliderGroup.gameObject.SetActive(settingData.Type == SettingItemType.Slider);
		transToggleGroup.gameObject.SetActive(settingData.Type == SettingItemType.Toggle);
		transButtonGroup.gameObject.SetActive(settingData.Type == SettingItemType.ButtonGroup);
		transAudioSliderGroup.gameObject.SetActive(settingData.Type == SettingItemType.AudioSlider);
		UIUtils.SetActive(_monoData.goDisPreset, flag: false);
		UIUtils.SetActive(_monoData.transTxt.gameObject, settingData.Type == SettingItemType.ContentTxt);
	}

	private void CheckShowReset(bool isInit = false)
	{
		bool flag = false;
		int num = 0;
		if (isInit)
		{
			num = settingData.GetInitialValue(getDefault: false);
		}
		switch (settingData.Type)
		{
		default:
			return;
		case SettingItemType.DropDown:
			if (!isInit)
			{
				num = dropdownType.value;
			}
			flag = num != itemDefaultValue;
			UIUtils.SetActive(btnResetDropDown.gameObject, flag);
			break;
		case SettingItemType.Slider:
			if (!isInit)
			{
				num = (int)slider.value;
			}
			flag = num != itemDefaultValue;
			UIUtils.SetActive(_monoData.btnResetSlider.gameObject, flag);
			break;
		case SettingItemType.Toggle:
			if (!isInit)
			{
				num = (toggleSwitchOn.isOn ? 1 : 0);
			}
			flag = num != itemDefaultValue;
			UIUtils.SetActive(_monoData.btnResetToggle.gameObject, flag);
			break;
		case SettingItemType.ButtonGroup:
			if (!isInit)
			{
				num = settingData.GetInitialValue(getDefault: false);
			}
			flag = num != itemDefaultValue;
			UIUtils.SetActive(_monoData.btnResetToggles.gameObject, flag);
			break;
		case SettingItemType.AudioSlider:
			if (!isInit)
			{
				num = (int)audioSlider.value;
			}
			flag = num != itemDefaultValue;
			if (!flag)
			{
				string audioBindPrefs = GetAudioBindPrefs();
				if (!string.IsNullOrEmpty(audioBindPrefs))
				{
					flag = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(audioBindPrefs, getDefault: false) != CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(audioBindPrefs, getDefault: true);
				}
				else
				{
					CSnapLogInstance.Error("[Setting]" + settingData.SourcePlayerPrefsName + "Audio slider 没有绑定的mute按钮？");
				}
			}
			UIUtils.SetActive(_monoData.btnResetVolume.gameObject, flag);
			break;
		case SettingItemType.BtnGo:
		case SettingItemType.OperationLayoutList:
		case SettingItemType.GroupLine:
			return;
		}
		bool flag2 = flag != currentShowReset;
		currentShowReset = flag;
		if (!isInit & flag2)
		{
			SetTextName();
			Signals.Get<SettingShowResetStatusChange>().Dispatch(null);
		}
	}

	private void SetTextName()
	{
		string text = (currentShowReset ? (UIUtils.GetLanguageText(cachedTitleName) + " *") : UIUtils.GetLanguageText(cachedTitleName));
		txtName.SetText(text);
	}

	private string GetAudioBindPrefs()
	{
		if (settingData is AudioSliderSettingItemData audioSliderSettingItemData)
		{
			return audioSliderSettingItemData.AudioBindPlayerPrefsName;
		}
		return null;
	}

	private void OnBtnGroupValueChange(int index)
	{
		GameSettingManager.SetPlayerPrefsValue(settingData.PlayerPrefsName, index);
		CheckShowReset();
	}

	public void SetEnable(bool bValue)
	{
		if (canvasGroupRoot != null)
		{
			canvasGroupRoot.interactable = bValue;
			canvasGroupRoot.alpha = (bValue ? 1f : 0.1f);
		}
	}

	private void OnDropDownCall(int value)
	{
		int num = PlayerPrefs.GetInt(settingData.PlayerPrefsName);
		if (num != value)
		{
			CSnap.Core.MonoSingleton<GameSettingManager>.Instance.DataAnalytics(settingData.SourcePlayerPrefsName, num, value);
		}
		GameSettingManager.SetPlayerPrefsValue(settingData.PlayerPrefsName, value);
		settingData.OnValueChange?.Invoke(value);
		CheckShowReset();
		refreshPage?.Invoke();
	}

	private void ResetSlider()
	{
		int num = UIUtils.GetItemDefaultValue(settingData);
		slider.value = num;
		OnSliderCall(num);
	}

	private void ResetAudioSlider()
	{
		string audioBindPrefs = GetAudioBindPrefs();
		int settingInitialValue = CSnap.Core.MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(audioBindPrefs, getDefault: true);
		PlayerPrefs.SetInt(GetAudioBindPrefs(), settingInitialValue);
		OnAudioSwitchCall(value: true);
		toggleAudio.toggle.isOn = true;
		int num = (settingData.BooleanValue ? UIUtils.GetItemDefaultValue(settingData) : 0);
		audioSlider.SetValueWithoutNotify(num);
		OnAudioSliderCall(num);
	}

	private void ResetToggle()
	{
		int num = UIUtils.GetItemDefaultValue(settingData);
		if (toggleSwitchOff.TryGetComponent<UIToggleEx>(out var component))
		{
			component.SetIsOn(num == 0);
		}
		if (toggleSwitchOn.TryGetComponent<UIToggleEx>(out var component2))
		{
			component2.SetIsOn(num == 1);
		}
		OnSwitchCallOn(num == 1);
	}

	private void ResetButtonGroup()
	{
		SettingToggleItemData settingToggleItemData = (SettingToggleItemData)settingData;
		int num = UIUtils.GetItemDefaultValue(settingData);
		transButtonGroup.SetValueWithNotify(num, settingToggleItemData.SourcePlayerPrefsName);
		GameSettingManager.SetPlayerPrefsValue(settingToggleItemData.PlayerPrefsName, num);
		CheckShowReset();
		refreshPage?.Invoke();
	}

	private void ResetDropDown()
	{
		int value = UIUtils.GetItemDefaultValue(settingData);
		dropdownType.value = value;
		OnDropDownCall(value);
	}

	private void OnBtnGoCall()
	{
		settingData.OnValueChange?.Invoke(0);
		refreshPage?.Invoke();
		UIUtils.SetActive(_monoData.imgRedPoint.gameObject, settingData.redCheckFunc?.Invoke() ?? false);
	}

	private void OnSliderCall(float value)
	{
		int num = PlayerPrefs.GetInt(settingData.PlayerPrefsName);
		if (num != (int)value)
		{
			CSnap.Core.MonoSingleton<GameSettingManager>.Instance.DataAnalytics(settingData.SourcePlayerPrefsName, num, (int)value);
		}
		GameSettingManager.SetPlayerPrefsValue(settingData.PlayerPrefsName, (int)value);
		SetSliderNum(value);
		settingData.OnValueChange?.Invoke((int)value);
		CheckShowReset();
		refreshPage?.Invoke();
	}

	private void SetSliderNum(float value)
	{
		string text = null;
		string text2 = null;
		if (value > 0f)
		{
			text = GetActiveTextColor(IntToStringCache.ToStringCached((int)value));
			text2 = ActiveSliderHandleAsset;
		}
		else
		{
			text = GetDeActiveTextColor(IntToStringCache.ToStringCached((int)value));
			text2 = DeActiveSliderHandleAsset;
		}
		UIUtils.SetImageAsync(text2, _monoData.imgSliderHandle);
		txtSliderNum.SetText(text);
	}

	private void OnSwitchCallOn(bool value)
	{
		bool flag = value;
		int num = PlayerPrefs.GetInt(settingData.PlayerPrefsName);
		int num2 = (flag ? 1 : 0);
		if (num != num2)
		{
			CSnap.Core.MonoSingleton<GameSettingManager>.Instance.DataAnalytics(settingData.SourcePlayerPrefsName, num, num2);
		}
		GameSettingManager.SetPlayerPrefsValue(settingData.PlayerPrefsName, num2);
		settingData.OnValueChange?.Invoke(flag ? 1 : 0);
		settingData.OnToggleValueChange?.Invoke(settingData, flag);
		CheckShowReset();
		refreshPage?.Invoke();
	}

	private void OnSwitchCallOff(bool value)
	{
		bool flag = !value;
		int num = PlayerPrefs.GetInt(settingData.PlayerPrefsName);
		int num2 = (flag ? 1 : 0);
		if (num != num2)
		{
			CSnap.Core.MonoSingleton<GameSettingManager>.Instance.DataAnalytics(settingData.SourcePlayerPrefsName, num, num2);
		}
		GameSettingManager.SetPlayerPrefsValue(settingData.PlayerPrefsName, num2);
		settingData.OnValueChange?.Invoke(flag ? 1 : 0);
		settingData.OnToggleValueChange?.Invoke(settingData, flag);
		CheckShowReset();
		refreshPage?.Invoke();
	}

	private void OnAudioSliderCall(float value)
	{
		int num = PlayerPrefs.GetInt(settingData.SourcePlayerPrefsName);
		if (num != (int)value)
		{
			CSnap.Core.MonoSingleton<GameSettingManager>.Instance.DataAnalytics(settingData.SourcePlayerPrefsName, num, (int)value);
		}
		GameSettingManager.SetPlayerPrefsValue(settingData.SourcePlayerPrefsName, (int)value);
		if (!toggleAudio.GetIsOn() && value > 0f)
		{
			toggleAudio.SetIsOn(isOn: true);
			OnAudioSwitchCall(value: true);
		}
		txtAudioSliderNum.SetText(((int)value).ToString());
		settingData.OnValueChange?.Invoke((int)value);
		CheckShowReset();
		refreshPage?.Invoke();
	}

	private void OnAudioSwitchCall(bool value)
	{
		float valueWithoutNotify = (value ? settingData.GetInitialValue(getDefault: false) : 0);
		audioSlider.SetValueWithoutNotify(valueWithoutNotify);
		txtAudioSliderNum.SetText(valueWithoutNotify.ToString());
		settingData.BooleanValue = value;
		settingData.OnToggleValueChange?.Invoke(settingData, value);
		if (value)
		{
			txtAudioSliderNum.SetText(GetActiveTextColor(txtAudioSliderNum.text));
			UIUtils.SetImageAsync(ActiveSliderHandleAsset, _monoData.imgAudioSliderHandle);
		}
		else
		{
			txtAudioSliderNum.SetText(GetDeActiveTextColor(txtAudioSliderNum.text));
			UIUtils.SetImageAsync(DeActiveSliderHandleAsset, _monoData.imgAudioSliderHandle);
		}
		CheckShowReset();
		refreshPage?.Invoke();
	}

	private void SetTextLanguageIDByRoot(UIToggleEx root, ulong languageID)
	{
		UILanguageText languageText = root.normalText?.GetComponent<UILanguageText>();
		UILanguageText languageText2 = root.isOnText?.GetComponent<UILanguageText>();
		SetTextLanguageID(languageText, languageID);
		SetTextLanguageID(languageText2, languageID);
	}

	private void SetTextLanguageID(UILanguageText languageText, ulong languageID)
	{
		if (languageText != null)
		{
			languageText.textId = languageID;
		}
	}

	public void BtnDefault()
	{
		setDefaultFunc?.Invoke();
	}

	private void RefreshControlItem()
	{
		Signals.Get<SettingItemShowHideSignal>().Dispatch();
	}

	private void AddCommunityJumpItem()
	{
		ResetCommunityJumeItem();
		Transform transCommunityJump = _monoData.transCommunityJump;
		GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject("SettingMediaSkipItem", transCommunityJump);
		if (gameObject != null && gameObject.GetComponent<SettingMediaSkipItem>() != null)
		{
			_mediaSkipItem = gameObject.GetComponent<SettingMediaSkipItem>();
		}
	}

	private void ResetCommunityJumeItem()
	{
		if (_mediaSkipItem != null)
		{
			UnityEngine.Object.Destroy(_mediaSkipItem.gameObject);
		}
	}

	private void RefreshPageItem(List<SettingItemData> itemDataList)
	{
		Transform parent = _monoData.transHorizontal;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		for (int i = 0; i < itemDataList.Count; i++)
		{
			if (!(itemDataList.get_Item(i) is SettingChildItemData settingChildItemData))
			{
				CSnapLogInstance.Error("[SettingInformationItemController] 子界面继承错误，检查SettingItemType.HLayout类型里所有配置继承 SettingChildItemData ");
				continue;
			}
			if (_childInfoItemList.TryGetValue(settingChildItemData.UsePrefab, out var value))
			{
				if (value.Count <= i)
				{
					if (settingChildItemData.UsePrefab == null)
					{
						continue;
					}
					GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject(settingChildItemData.UsePrefab, parent);
					if (gameObject != null)
					{
						SettingChildItemBase component = gameObject.GetComponent<SettingChildItemBase>();
						if (component == null)
						{
							CSnapLogInstance.Error("[SettingInformationItemController] 继承错误：" + settingChildItemData.UsePrefab + "，必须继承 SettingChildItemBase ");
							UnityEngine.Object.Destroy(gameObject);
							return;
						}
						value.Add(component);
					}
				}
			}
			else
			{
				if (settingChildItemData.UsePrefab == null)
				{
					continue;
				}
				GameObject gameObject2 = AssetFacadeAdapter.InstantiateGameObject(settingChildItemData.UsePrefab, parent);
				if (gameObject2 != null)
				{
					SettingChildItemBase component2 = gameObject2.GetComponent<SettingChildItemBase>();
					if (component2 == null)
					{
						CSnapLogInstance.Error("[SettingInformationItemController] 继承错误：" + settingChildItemData.UsePrefab + "，必须继承 SettingChildItemBase ");
						UnityEngine.Object.Destroy(gameObject2);
						return;
					}
					_childInfoItemList.Add(settingChildItemData.UsePrefab, new List<SettingChildItemBase> { component2 });
				}
			}
			SettingChildItemBase settingChildItemBase;
			if (dictionary.TryGetValue(settingChildItemData.UsePrefab, out var value2))
			{
				settingChildItemBase = _childInfoItemList.get_Item(settingChildItemData.UsePrefab).get_Item(value2);
				dictionary.get_Item(settingChildItemData.UsePrefab)++;
			}
			else
			{
				settingChildItemBase = _childInfoItemList.get_Item(settingChildItemData.UsePrefab).get_Item(0);
				dictionary.Add(settingChildItemData.UsePrefab, 1);
			}
			settingChildItemBase.transform.SetParent(parent);
			settingChildItemBase.Reset();
			settingChildItemBase.Init(i, settingChildItemData, base.gameObject);
			settingChildItemBase.gameObject.SetActive(value: true);
			settingChildItemBase.transform.SetSiblingIndex(i);
		}
		foreach (KeyValuePair<string, List<SettingChildItemBase>> item in _childInfoItemList.ToList())
		{
			if (dictionary.TryGetValue(item.Key, out var value3))
			{
				for (int num = item.Value.Count - 1; num >= value3; num--)
				{
					UnityEngine.Object.Destroy(item.Value.get_Item(num).gameObject);
					item.Value.RemoveAt(num);
				}
				continue;
			}
			foreach (SettingChildItemBase item2 in item.Value)
			{
				UnityEngine.Object.Destroy(item2.gameObject);
			}
			_childInfoItemList.Remove(item.Key);
		}
	}

	private void OnTipsClick()
	{
		Signals.Get<SettingShowTipsSignal>().Dispatch(btnTip.transform, settingData.TitleName, settingData.TipsName);
	}

	private static string GetActiveTextColor(string sourceText)
	{
		return "<color=#2C2C2CFF>" + sourceText + "</color>";
	}

	private static string GetDeActiveTextColor(string sourceText)
	{
		return "<color=#687077>" + sourceText + "</color>";
	}

	private bool ExclusiveActionFirst()
	{
		OnBtnGroupValueChange(0);
		return ((SettingToggleItemData)settingData).ExclusiveActionFirst();
	}

	private bool ExclusiveActionSecond()
	{
		OnBtnGroupValueChange(1);
		return ((SettingToggleItemData)settingData).ExclusiveActionSecond();
	}

	private bool ExclusiveActionThird()
	{
		OnBtnGroupValueChange(2);
		return ((SettingToggleItemData)settingData).ExclusiveActionThird();
	}

	private bool ExclusiveActionFourth()
	{
		OnBtnGroupValueChange(3);
		return ((SettingToggleItemData)settingData).ExclusiveActionFourth();
	}
}
