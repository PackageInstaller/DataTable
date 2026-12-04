using CSnap.Core;
using Model;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class SettingKeyLayoutItemController : SettingChildItemBase
{
	public UITextMeshPro txtKeyLayoutName;

	public UIButton btnGo;

	public GameObject goSelect;

	private Toggle _toggle;

	private GameObject _window;

	private ToggleGroup _toggleGroup;

	private int _toggleIndex;

	private SettingOperationLayoutItemData operationItemData;

	private bool _init;

	public override void Init(int index, SettingChildItemData childItemData, GameObject window)
	{
		_window = window;
		_toggleGroup = _window.GetComponent<ToggleGroup>();
		if (_toggleGroup == null)
		{
			_toggleGroup = _window.gameObject.AddComponent<ToggleGroup>();
		}
		operationItemData = childItemData as SettingOperationLayoutItemData;
		if (operationItemData != null)
		{
			_toggleIndex = operationItemData.layOutIndex;
			bool flag = PlayerPrefs.GetInt(MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(XGameSettingDefine.KXOperationLayoutPlanPrefs)) == _toggleIndex;
			if (TryGetComponent<Toggle>(out _toggle))
			{
				_toggle.isOn = flag;
				_toggle.group = _toggleGroup;
				_toggle.onValueChanged.AddListener(OnToggleChange);
			}
			txtKeyLayoutName.SetText(LocalizationManager.Instance.GetLanguage(operationItemData.contentStr));
			btnGo.gameObject.SetActive(_toggleIndex < 0);
			UIUtils.SetActive(goSelect, flag);
			btnGo.onClick.AddListener(OnBtnCustom);
			_init = true;
		}
	}

	public override void Reset()
	{
		if ((bool)_toggle)
		{
			_toggle.onValueChanged.RemoveListener(OnToggleChange);
		}
		btnGo.onClick.RemoveAllListeners();
		operationItemData = null;
		_init = false;
	}

	public void SetToggle()
	{
		_toggle.isOn = true;
		UIUtils.SetActive(goSelect, flag: true);
	}

	private void OnToggleChange(bool arg)
	{
		if (_init)
		{
			UIUtils.SetActive(goSelect, arg);
			if (arg)
			{
				ModelFacade4All.GetModel<ModelSetting>().ChangeOperationPlan(_toggleIndex);
				operationItemData.BooleanValue = true;
			}
		}
	}

	private void OnBtnCustom()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("SettingWindowController");
		ModelSetting model = ModelFacade4All.GetModel<ModelSetting>();
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingBaseLayoutPanelController");
		model.ChangeOperationPlan(_toggleIndex);
		operationItemData.BooleanValue = true;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SettingTopTipPanelController", null, isImmediate: true);
		model.AllOperationPanelEnterSetup();
	}
}
