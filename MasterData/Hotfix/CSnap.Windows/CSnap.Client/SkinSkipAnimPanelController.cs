using System;
using CSnap.Core;
using CSnap.UIFramework;

namespace CSnap.Client;

public class SkinSkipAnimPanelController : APanelController
{
	private MonoSkinSkipAnimPanelController monoData;

	private SkinSkipParamData _skipData;

	protected override void OnOpen()
	{
		UIButton btnClick = monoData.btnClick;
		btnClick.doubleClickCb = (Action)Delegate.Combine(btnClick.doubleClickCb, new Action(OnBtnDoubleClick));
		Signals.Get<SetRoleSkinUIShow>().AddListener(CloseScreen);
		if (Data != null)
		{
			_skipData = Data as SkinSkipParamData;
		}
	}

	protected override void OnClose()
	{
		UIButton btnClick = monoData.btnClick;
		btnClick.doubleClickCb = (Action)Delegate.Remove(btnClick.doubleClickCb, new Action(OnBtnDoubleClick));
		Signals.Get<SetRoleSkinUIShow>().RemoveListener(CloseScreen);
	}

	protected override void OnReset()
	{
		RefreshToggle();
	}

	private void RefreshToggle()
	{
		string key = ((_skipData._uiType == 0) ? XGameSettingDefine.KXGame_RoleSkinAnim : XGameSettingDefine.KXGame_WeaponSkinAnim);
		bool isOnWithoutNotify = MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(key, getDefault: false) == 1;
		monoData.toggleAnim.SetIsOnWithoutNotify(isOnWithoutNotify);
	}

	private void OnBtnDoubleClick()
	{
		if (_skipData._uiType == 0)
		{
			RoleDetailsGoController.Instance.StopRoleTimeline();
		}
		else
		{
			RoleDetailsGoController.Instance.StopWeaponStageEffect();
		}
	}

	private void OnAnimToggle(bool isOn)
	{
		GameSettingManager.SetPlayerPrefsValue(MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId((_skipData._uiType == 0) ? XGameSettingDefine.KXGame_RoleSkinAnim : XGameSettingDefine.KXGame_WeaponSkinAnim), isOn ? 1 : 0);
		if (isOn)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(2242uL);
		}
	}

	private void CloseScreen()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("SkinSkipAnimPanelController");
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSkinSkipAnimPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.toggleAnim.onValueChanged.AddListener(OnAnimToggle);
	}

	protected override void RemoveListeners()
	{
		monoData.toggleAnim.onValueChanged.RemoveListener(OnAnimToggle);
	}
}
