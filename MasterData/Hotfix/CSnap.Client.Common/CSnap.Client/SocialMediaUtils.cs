#define LOG_PUBLISH
using System;
using CSnap.Core;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public static class SocialMediaUtils
{
	private class OnSkipConfirmListener : AndroidJavaProxy
	{
		private Action<bool, string, string> _callback;

		public OnSkipConfirmListener(Action<bool, string, string> callback)
			: base("com.blackt.share.OnSkipConfirmListener")
		{
			_callback = callback;
		}

		private void onConfirm(bool skip, string appName, string packageName)
		{
			_callback?.Invoke(skip, appName, packageName);
		}
	}

	public const ulong SkipAppConfirmationId = 2310uL;

	public static void JumpToSocialMedia(int socialMediaId)
	{
		SocialMediaDefine socialMediaDefine = PbConfigManager.GetTables().TbSocialMediaDefine.Get(socialMediaId);
		if (socialMediaDefine == null)
		{
			CSnapLogInstance.Error($"[JumpToSocialMedia]socialMediaId={socialMediaId}, config is null");
		}
		else
		{
			Application.OpenURL(socialMediaDefine.Url);
		}
	}

	public static bool CheckPackageInstalled(int socialMediaId)
	{
		SocialMediaDefine socialMediaDefine = PbConfigManager.GetTables().TbSocialMediaDefine.Get(socialMediaId);
		if (socialMediaDefine == null)
		{
			CSnapLogInstance.Error($"[CheckPackageInstalled]socialMediaId={socialMediaId}, config is null");
			return false;
		}
		using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		using AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		using AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getPackageManager", Array.Empty<object>());
		using AndroidJavaObject androidJavaObject3 = androidJavaObject2.Call<AndroidJavaObject>("getLaunchIntentForPackage", new object[1] { socialMediaDefine.PackageName });
		return androidJavaObject3 != null;
	}

	public static void OpenSkipOtherAppPopupWindow(int socialMediaId, Action<bool, string, string> callback)
	{
		SocialMediaDefine socialMediaDefine = PbConfigManager.GetTables().TbSocialMediaDefine.Get(socialMediaId);
		if (socialMediaDefine == null)
		{
			CSnapLogInstance.Error($"[OpenSkipOtherAppPopupWindow]socialMediaId={socialMediaId}, config is null");
			return;
		}
		using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.blackt.share.Utils");
		using AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		using AndroidJavaObject androidJavaObject = androidJavaClass2.GetStatic<AndroidJavaObject>("currentActivity");
		string language = LocalizationManager.Instance.GetLanguage(2310uL);
		androidJavaClass.CallStatic("ShowSkipAppConfirmation", androidJavaObject, socialMediaDefine.PackageName, language, new OnSkipConfirmListener(callback));
	}
}
