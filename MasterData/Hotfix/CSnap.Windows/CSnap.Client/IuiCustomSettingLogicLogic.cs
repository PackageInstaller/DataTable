#define LOG_PUBLISH
using CSnap.Core;
using Model;
using cfg.common;

namespace CSnap.Client;

public class IuiCustomSettingLogicLogic : IUICustomSettingLogic
{
	private readonly ICustomSettingHost _host;

	private float _settingAlpha = 1f;

	public string ActScreenID { get; set; }

	public bool BUIHide { get; set; }

	public IuiCustomSettingLogicLogic(ICustomSettingHost host)
	{
		_host = host;
	}

	public void HandleOnOpen()
	{
		Signals.Get<OperationSettingChangeBackSignal>().AddListener(InitOperationSetting);
		Signals.Get<OperationSettingSaveSignal>().AddListener(ChangeSetting);
	}

	public void HandleOnClose()
	{
		Signals.Get<OperationSettingChangeBackSignal>().RemoveListener(InitOperationSetting);
		Signals.Get<OperationSettingSaveSignal>().RemoveListener(ChangeSetting);
	}

	public void HandleOnReset()
	{
		Signals.Get<OperationSettingChangeSignal>().Dispatch(GetTargetScreenID());
	}

	public void HandleOnShow()
	{
		BaseSettingPanelUtil.SetFade(_settingAlpha, GetTargetScreenID(), _host.gameObject);
		BUIHide = false;
	}

	public void HandleOnHide()
	{
		BUIHide = true;
	}

	private void ChangeSetting()
	{
		OperationData settingDict = ModelSetting.GetSettingDict(GetTargetScreenID());
		InitOperationSetting(GetTargetScreenID(), settingDict);
	}

	public void InitOperationSetting(string screenIds, OperationData data)
	{
		if (!(screenIds != GetTargetScreenID()) && !(_host.gameObject == null) && data != null)
		{
			_host.gameObject.SetActive(!data.Hide);
			BaseSettingPanelUtil.SetPivot(data.Pivot, _host.rectTransform);
			BaseSettingPanelUtil.UpdateAnchor(data.AnchorTypeEnum, _host.rectTransform);
			BaseSettingPanelUtil.SetPosition(data.PosX, data.PosY, GetTargetScreenID(), _host.rectTransform);
			_settingAlpha = data.Alpha;
			if (_host.IsShow)
			{
				BaseSettingPanelUtil.SetFade(_settingAlpha, GetTargetScreenID(), _host.gameObject);
			}
			BaseSettingPanelUtil.SetScale(data.Scale, GetTargetScreenID(), _host.gameObject);
			_host.OnSettingChange();
		}
	}

	public void EnterOperationCustom()
	{
		string text = _host.ScreenId ?? GetTargetScreenID();
		if (string.IsNullOrEmpty(text))
		{
			CSnapLogInstance.Error("[Setting] Target Panel " + _host.gameObject.name + " Setting didn't have ScreenID");
			return;
		}
		SettingCustomizeConfig settingCustomizeConfig = PbConfigManager.GetTables().TbSettingCustomizeConfig.Get(text);
		if (settingCustomizeConfig != null)
		{
			SettingLayoutConfig currentChooseDefaultConfig = ModelSetting.GetCurrentChooseDefaultConfig(text);
			_host.gameObject.SetActive(!settingCustomizeConfig.CanInvisible || !currentChooseDefaultConfig.IsInvisible);
		}
	}

	public virtual void ExistOperationCustom(bool save = false)
	{
		if (save)
		{
			Signals.Get<OperationSettingChangeSignal>().Dispatch(GetTargetScreenID());
		}
	}

	public string GetTargetScreenID()
	{
		return _host.ScreenId;
	}

	public void OnSettingChange()
	{
		_host.OnSettingChange();
	}

	public virtual void SetUpInputServiceArea(bool setEnable)
	{
	}
}
