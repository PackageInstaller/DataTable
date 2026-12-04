using CSnap.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class SettingToggleItemController : SettingChildItemBase
{
	public Image imgName;

	public UITextMeshPro txtName;

	public UIButton btnTip;

	public ToggleGroup toggleGroup;

	public UIToggleEx toggleSwitchOff;

	public UITextMeshPro txtNormalOff;

	public UITextMeshPro txtOff;

	public UIToggleEx toggleSwitchOn;

	public UITextMeshPro txtNormalOn;

	public UITextMeshPro txtOn;

	private SettingToggleItemComData settingData;

	public override void Init(int index, SettingChildItemData childItemData, GameObject window)
	{
		settingData = childItemData as SettingToggleItemComData;
		if (settingData != null)
		{
			txtName.SetText(settingData.TitleName);
			if (settingData.ToggleShowStrs.Count > 0)
			{
				txtNormalOff.SetText(settingData.ToggleShowStrs.get_Item(0));
				txtOff.SetText(settingData.ToggleShowStrs.get_Item(0));
			}
			if (settingData.ToggleShowStrs.Count > 1)
			{
				txtNormalOn.SetText(settingData.ToggleShowStrs.get_Item(1));
				txtOn.SetText(settingData.ToggleShowStrs.get_Item(1));
			}
			UIUtils.SetActive(btnTip.gameObject, settingData.TipsName != 0);
			if (settingData.TipsName != 0)
			{
				btnTip.customOnClick = OnClickFunc;
			}
			else
			{
				btnTip.customOnClick = null;
			}
			int initialValue = settingData.GetInitialValue(getDefault: false);
			toggleSwitchOff.SetIsOnWithoutNotify(initialValue == 0);
			toggleSwitchOff.toggle.group = toggleGroup.GetComponent<ToggleGroup>();
			toggleSwitchOff.Reset();
			toggleSwitchOff.onValueChanged.RemoveListener(OnSwitchCallOff);
			toggleSwitchOff.onValueChanged.AddListener(OnSwitchCallOff);
			toggleSwitchOn.SetIsOnWithoutNotify(initialValue == 1);
			toggleSwitchOn.toggle.group = toggleGroup.GetComponent<ToggleGroup>();
			toggleSwitchOn.Reset();
			toggleSwitchOn.onValueChanged.RemoveListener(OnSwitchCallOn);
			toggleSwitchOn.onValueChanged.AddListener(OnSwitchCallOn);
		}
	}

	public void OnClickFunc(bool click)
	{
		Signals.Get<SettingShowTipsSignal>().Dispatch(btnTip.transform, settingData.TitleName, settingData.TipsName);
	}

	public override void Reset()
	{
	}

	private void OnSwitchCallOn(bool value)
	{
		bool flag = value;
		int num = PlayerPrefs.GetInt(settingData.PlayerPrefsName);
		if (num != (flag ? 1 : 0))
		{
			MonoSingleton<GameSettingManager>.Instance.DataAnalytics(settingData.SourcePlayerPrefsName, num, flag ? 1 : 0);
		}
		PlayerPrefs.SetInt(settingData.PlayerPrefsName, flag ? 1 : 0);
		settingData.OnValueChange?.Invoke(flag ? 1 : 0);
		settingData.OnToggleValueChange?.Invoke(settingData, flag);
		if (value)
		{
			settingData.ExclusiveActionSecond?.Invoke();
		}
	}

	private void OnSwitchCallOff(bool value)
	{
		bool flag = !value;
		int num = PlayerPrefs.GetInt(settingData.PlayerPrefsName);
		if (num != (flag ? 1 : 0))
		{
			MonoSingleton<GameSettingManager>.Instance.DataAnalytics(settingData.SourcePlayerPrefsName, num, flag ? 1 : 0);
		}
		PlayerPrefs.SetInt(settingData.PlayerPrefsName, flag ? 1 : 0);
		settingData.OnValueChange?.Invoke(flag ? 1 : 0);
		settingData.OnToggleValueChange?.Invoke(settingData, flag);
		if (value)
		{
			settingData.ExclusiveActionFirst?.Invoke();
		}
	}
}
