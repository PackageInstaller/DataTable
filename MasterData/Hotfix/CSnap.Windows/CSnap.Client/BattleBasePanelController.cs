#define LOG_WARNING
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class BattleBasePanelController : ABattlePanelController, IUICustomSettingLogic, ICustomSettingHost
{
	private IuiCustomSettingLogicLogic _settingLogicLogic;

	public RectTransform rectTransform { get; private set; }

	public string ActScreenID
	{
		get
		{
			return _settingLogicLogic.ActScreenID;
		}
		set
		{
			_settingLogicLogic.ActScreenID = value;
		}
	}

	public bool BUIHide
	{
		get
		{
			return _settingLogicLogic.BUIHide;
		}
		set
		{
			_settingLogicLogic.BUIHide = value;
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		rectTransform = GetComponent<RectTransform>();
		_settingLogicLogic = new IuiCustomSettingLogicLogic(this);
		_settingLogicLogic.HandleOnOpen();
		AddUpdate();
	}

	protected override void OnReset()
	{
		base.OnReset();
		_settingLogicLogic?.HandleOnReset();
	}

	protected override void OnClose()
	{
		base.OnClose();
		_settingLogicLogic?.HandleOnClose();
		RemoveUpdate();
	}

	protected override void OnShow()
	{
		base.OnShow();
		_settingLogicLogic?.HandleOnShow();
	}

	protected override void OnHide()
	{
		base.OnHide();
		_settingLogicLogic?.HandleOnHide();
	}

	public void InitOperationSetting(string screenIds, OperationData data)
	{
		_settingLogicLogic.InitOperationSetting(screenIds, data);
	}

	public void EnterOperationCustom()
	{
		_settingLogicLogic.EnterOperationCustom();
	}

	public virtual void ExistOperationCustom(bool save = false)
	{
		_settingLogicLogic.ExistOperationCustom(save);
	}

	public string GetTargetScreenID()
	{
		return _settingLogicLogic.GetTargetScreenID();
	}

	public virtual void OnSettingChange()
	{
	}

	public virtual void SetUpInputServiceArea(bool setEnable)
	{
		if (_settingLogicLogic == null)
		{
			Log.Warning("[BattleBasePanelController]:SetUpInputServiceArea but _settingLogicLogic is null");
		}
		_settingLogicLogic?.SetUpInputServiceArea(setEnable);
	}
}
