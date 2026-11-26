using Lens.Framework.Core;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI.WebView;

public static class WebViewEngineThrottle
{
	private static bool s_throttled;

	private static int s_savedVSyncCount;

	public static bool IsThrottled => s_throttled;

	public static void Apply()
	{
		if (!s_throttled)
		{
			FrameRateManager instance = SingletonMono<FrameRateManager>.Instance;
			if (!(instance == null))
			{
				s_savedVSyncCount = QualitySettings.vSyncCount;
				s_throttled = true;
				QualitySettings.vSyncCount = 0;
				instance.SetDynamicFrameRateEnable(EDynamicFrameRateType.WebView, enable: true);
			}
		}
	}

	public static bool Restore()
	{
		if (!s_throttled)
		{
			return false;
		}
		s_throttled = false;
		FrameRateManager instance = SingletonMono<FrameRateManager>.Instance;
		if (instance != null)
		{
			instance.SetDynamicFrameRateEnable(EDynamicFrameRateType.WebView, enable: false);
		}
		QualitySettings.vSyncCount = s_savedVSyncCount;
		return true;
	}
}
