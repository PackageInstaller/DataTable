using UPRProfiler.OverdrawMonitor;
using UnityEngine;

namespace UPRProfiler;

public class PackageLoad : MonoBehaviour
{
	public static bool useLua;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
	public static void OnStartGame()
	{
		_ = UPROverdrawMonitor.Instance;
		GameObject gameObject = new GameObject("UPRGameObject")
		{
			name = "UPRProfiler",
			hideFlags = HideFlags.HideAndDontSave
		};
		Object.DontDestroyOnLoad(gameObject);
		gameObject.AddComponent<InnerPackageS>();
		NetworkServer.ConnectTcpPort(56000);
		Application.wantsToQuit += Quit;
	}

	private static bool Quit()
	{
		NetworkServer.Quit();
		return true;
	}
}
