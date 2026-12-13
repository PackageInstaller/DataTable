using System.Text;
using UnityEngine;

namespace BlackJack.ProjectU.WinPlatform;

public class WinPlatformHelper
{
	public static bool TryGetCursorPos(out WinLibsWrapper.Point _1)
	{
		if (WinLibsWrapper.GetCursorPos(out _1))
		{
			return true;
		}
		return false;
	}

	public static string GetDebugString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("DPI:{0}\n", Screen.dpi);
		stringBuilder.AppendFormat("Screen resolution: {0}x{1}   w/h={2}\n", Screen.width, Screen.height, (float)Screen.width / (float)Screen.height);
		Singleton<WinPlatWindow>.Instance.TryGetWindowRect(out var );
		stringBuilder.AppendFormat("WindowRect:{0}\n", );
		Singleton<WinPlatWindow>.Instance.TryGetClientRect(out var _2);
		stringBuilder.AppendFormat("ClientRect:{0}\n", _2);
		stringBuilder.AppendFormat("Win-Client Offset w:{0} h:{1}\n", .GetWidth() - _2.GetWidth(), .GetHeight() - _2.GetHeight());
		if (TryGetCursorPos(out var _3))
		{
			stringBuilder.AppendFormat("Cursor pos:{0}\n", _3.ToString());
		}
		stringBuilder.AppendFormat("window rect:{0}\n", Singleton<WinPlatWindow>.Instance.GetDesktopResolution());
		stringBuilder.AppendFormat("window rect ratio:{0}\n", Singleton<WinPlatWindow>.Instance.GetDesktopResolutionRatio());
		return stringBuilder.ToString();
	}
}
