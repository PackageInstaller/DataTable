using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Model;

public class GMModel : IDataModel
{
	public static float HoldUpDebug;

	public GMEntry[] GetGMByType(GMType type)
	{
		return null;
	}

	public void Dispose()
	{
	}

	public void Reset()
	{
	}

	public static void OnPaySuccess(string payInfo)
	{
		Singleton<PayManager>.Get().OnPaySuccess(payInfo);
	}

	public static void OnPayCancel()
	{
		Singleton<PayManager>.Get().OnPayCancel();
	}

	public static void OnPayFailed()
	{
		Singleton<PayManager>.Get().OnPayFailed();
	}

	public static bool ProcessGmCommandInDevelop(string content)
	{
		if (content.Contains("gm:"))
		{
			return true;
		}
		return false;
	}
}
