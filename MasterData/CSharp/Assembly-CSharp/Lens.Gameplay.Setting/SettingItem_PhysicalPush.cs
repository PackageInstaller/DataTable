using Lens.Framework.Core;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.Setting;

public class SettingItem_PhysicalPush : SettingItemBoolean
{
	public override void ApplyMobile()
	{
		Singleton<AppMessageFeedManager>.Instance.SetStaminaFeedDefaultLoginActive(value);
	}

	public override void RevertToDefault(bool isUI)
	{
		Singleton<AppMessageFeedManager>.Instance.GetAppPushRight(out var _, out var initPermit);
		if (initPermit)
		{
			base.RevertToDefault(isUI);
		}
	}

	public override void SetValueByPage(bool v)
	{
		Singleton<AppMessageFeedManager>.Instance.GetAppPushRight(out var _, out var initPermit);
		if (initPermit & v)
		{
			base.SetValueByPage(v: true);
		}
		else
		{
			base.SetValueByPage(v: false);
		}
		Singleton<AppMessageFeedManager>.Instance.SetStaminaFeedNotificationActive(v);
	}

	public void SetBaseValue(bool v)
	{
		base.SetValueByPage(v: true);
	}

	public void SyncDeniedFromSystem()
	{
		bool num = value || hasTemp;
		value = false;
		hasTemp = false;
		tempValue = false;
		SaveToLocal();
		if (num)
		{
			RefreshUI();
		}
	}

	public void SyncGrantedFromSystem()
	{
		value = true;
		hasTemp = false;
		tempValue = false;
		SaveToLocal();
		RefreshUI();
	}

	public override void SetValue(bool v)
	{
		Singleton<AppMessageFeedManager>.Instance.GetAppPushRight(out var _, out var initPermit);
		if (!initPermit)
		{
			v = false;
		}
		base.SetValue(v);
	}

	public override void LoadSaveData(string uid)
	{
		Singleton<AppMessageFeedManager>.Instance.GetAppPushRight(out var _, out var initPermit);
		if (!initPermit)
		{
			SyncDeniedFromSystem();
		}
		else
		{
			base.LoadSaveData(uid);
		}
	}
}
