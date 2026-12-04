using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GameAOT;

public class GameLauncher : MonoBehaviour
{
	[Serializable]
	private class StartupVersionInfo
	{
		public string appVersion;
	}

	private const string StartupBundlePath = "res/10_dlls.ab";

	private const string StartupVersionFileName = "version.txt";

	private void Start()
	{
		if (!Debug.isDebugBuild)
		{
			Debug.unityLogger.filterLogType = LogType.Warning;
		}
		CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		LanguageGlobal.InitLanguage();
		FrameworkEntry.Instance.Init();
		bool usePersistent = ShouldUsePersistentStartupBundles();
		LoadHotDlls.LoadMetadataForAOTAssemblies(ShouldUsePersistentStartupBundles("res/10_dlls/aotmetadata.ab"));
		Assembly assembly = LoadHotUpdateAssemblyFromCodeDll("IQIGameUSDKAssembly", usePersistent);
		Assembly assembly2 = LoadHotUpdateAssemblyFromCodeDll("HotUpdateAssembly", usePersistent);
		if (assembly == null || assembly2 == null)
		{
			LogGame.LogError("load HotUpdate Assembly failed!");
			return;
		}
		Type type = assembly2.GetType("IQIGame.Onigao.HotUpdate.HotUpdateEntry");
		if (type != null)
		{
			type.InvokeMember("Init", BindingFlags.InvokeMethod, null, null, null);
		}
		else
		{
			LogGame.LogError("Not find type HotUpdateEntry Init");
		}
		Screen.sleepTimeout = -1;
		UnityEngine.Object.DontDestroyOnLoad(this);
	}

	private static bool ShouldUsePersistentStartupBundles(string bundleName = "res/10_dlls.ab")
	{
		FilePathHelper instance = Singleton<FilePathHelper>.Instance;
		Version version = new Version(Application.version);
		string persistentDataPath = instance.GetPersistentDataPath("version.txt");
		string persistentDataPath2 = instance.GetPersistentDataPath("bundles/" + bundleName);
		if (!File.Exists(persistentDataPath))
		{
			if (File.Exists(persistentDataPath2))
			{
				LogGame.LogWarning($"启动热更版本记录缺失，使用包内程序集。path:{persistentDataPath}, appVersion:{version}");
			}
			return false;
		}
		try
		{
			StartupVersionInfo startupVersionInfo = JsonUtility.FromJson<StartupVersionInfo>(File.ReadAllText(persistentDataPath));
			if (startupVersionInfo == null || !Version.TryParse(startupVersionInfo.appVersion, out var result))
			{
				throw new InvalidDataException("启动热更版本记录无效。path:" + persistentDataPath);
			}
			return result.Major == version.Major && result.Minor == version.Minor && File.Exists(persistentDataPath2);
		}
		catch (Exception arg)
		{
			LogGame.LogError($"读取启动热更版本失败，使用包内程序集。path:{persistentDataPath}, appVersion:{version}, exception:{arg}");
			return false;
		}
	}

	private static Assembly LoadHotUpdateAssemblyFromCodeDll(string dllName, bool usePersistent)
	{
		AssetBundle assetBundle = LoadABUtility.LoadFromFile("res/10_dlls.ab", usePersistent);
		try
		{
			return Assembly.Load(assetBundle.LoadAsset<TextAsset>("Assets/Res/10_Dlls/" + dllName + ".dll.bytes").bytes);
		}
		finally
		{
			assetBundle.Unload(unloadAllLoadedObjects: true);
		}
	}
}
