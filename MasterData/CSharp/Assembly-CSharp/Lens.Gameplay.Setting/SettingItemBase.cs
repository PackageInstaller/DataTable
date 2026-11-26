using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using UnityEngine.Events;

namespace Lens.Gameplay.Setting;

public abstract class SettingItemBase : ISettingItem
{
	private SettingType _settingType;

	private TDOptionData config;

	public UnityEvent RefreshUIHandler = new UnityEvent();

	public SettingType settingType => _settingType;

	public TDOptionData Config
	{
		get
		{
			if (config == default(TDOptionData))
			{
				config = TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData((int)settingType);
			}
			return config;
		}
	}

	public virtual bool GetIsBlock()
	{
		return false;
	}

	public virtual bool GetCanShow()
	{
		return true;
	}

	public virtual void GetCanShowAsync(Action<bool> callback)
	{
		callback?.Invoke(GetCanShow());
	}

	public virtual bool GetHasRedDot()
	{
		return false;
	}

	public virtual void OnInit()
	{
	}

	public virtual void OnDestroy()
	{
	}

	~SettingItemBase()
	{
		OnDestroy();
	}

	public void Apply()
	{
		ApplyCommon();
		EAppPlatform uIPlatform = AppConfigManager.UIPlatform;
		switch (uIPlatform)
		{
		case EAppPlatform.Standalone:
			ApplyPC();
			break;
		case EAppPlatform.Android:
			ApplyMobile();
			ApplyAndroid();
			break;
		case EAppPlatform.IOS:
			ApplyMobile();
			ApplyIOS();
			break;
		case EAppPlatform.Harmony:
			ApplyMobile();
			break;
		default:
			MJLog.LogError("未定义的Platform {0}", uIPlatform);
			break;
		}
	}

	public virtual void ApplyCommon()
	{
	}

	public virtual void ApplyPC()
	{
	}

	public virtual void ApplyMobile()
	{
	}

	public virtual void ApplyAndroid()
	{
	}

	public virtual void ApplyIOS()
	{
	}

	public void RefreshUI()
	{
		RefreshUIHandler?.Invoke();
		if (this is SettingItem_ChangeKey || this is SettingItem_ChangeKeyGamepad)
		{
			GameSettingManager.RequestShortcutIconRefresh();
		}
	}

	public void SetType(SettingType type)
	{
		_settingType = type;
	}
}
