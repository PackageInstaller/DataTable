using System;
using System.Collections;
using System.Text;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using EZ_Pooling;
using Google.Protobuf;
using UnityEngine;

public class CommandLineModuleResourceManager : CommandLineModule
{
	private Coroutine m_gcCoroutine;

	private void Start()
	{
		commands.Add("bundlecache", BundleCache);
		commands.Add("unloadab", UnloadAB);
		commands.Add("loadedab", ShowLoadedAB);
		commands.Add("lowmemory", LowMemory);
		commands.Add("opencollectlog", OpenCollectResLog);
		commands.Add("resinfo", PrintCurResInfo);
		commands.Add("swallowmemory", SwallowMemory);
		commands.Add("handlelowmemory", HandleLowMemory);
		commands.Add("newreleasememory", NewReleaseMemory);
		commands.Add("enablememoryoptimize", EnableMemoryOptimize);
		commands.Add("motionslowmemory", EnableMotionsLowMemory);
		commands.Add("clearbattledata", ClearBattleData);
		commands.Add("cleardeadactor", ClearDeadActor);
		commands.Add("enableanimloader", EnableAnimLoader);
		commands.Add("clearstringcache", ClearStringBytesCache);
		commands.Add("deepgc", DeepGc);
		commands.Add("disablelog", DisableLog);
	}

	public override void Help()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("bundlecache");
		stringBuilder.AppendLine("unloadab");
		stringBuilder.AppendLine("loadedab");
		stringBuilder.AppendLine("lowmemory");
		stringBuilder.AppendLine("swallowmemory");
		stringBuilder.AppendLine("handlelowmemory");
		stringBuilder.AppendLine("newreleasememory");
		stringBuilder.AppendLine("enablememoryoptimize");
		CommandLineCore.Print(stringBuilder.ToString());
	}

	private void BundleCache(string[] _1)
	{
		CommandLineCore.Print(ResourceManager.Instance.PrintBundleCache());
	}

	private void UnloadAB(string[] _1)
	{
		ResourceManager.Instance.UnloadAllBundle("CommondLine.UnloadAB");
		ResourceManager.Instance.UnloadUnusedResourceAll();
	}

	private void ShowLoadedAB(string[] _1)
	{
		switch (int.Parse(_1[2]))
		{
		case 0:
			ResourceManager.Instance.ClearLoadedBundle();
			break;
		case 1:
			ResourceManager.Instance.PrintLoadedBundle();
			break;
		}
	}

	private void LowMemory(string[] _1)
	{
		PDSDK.Instance.onMemoryWarning("123");
	}

	private void OpenCollectResLog(string[] _1)
	{
		if (ResourceManager.Instance != null)
		{
			int num = int.Parse(_1[2]);
			ResourceManager.Instance.CollectResourceLogOpen = num == 1;
			PlayerPrefs.SetInt("opencollectlog", num);
			PlayerPrefs.Save();
		}
	}

	private void PrintCurResInfo(string[] _1)
	{
		if (_1.Length != 0)
		{
			Debug.Log("ResInfo Tag: " + _1[0]);
		}
		ResourceManager.Instance.OutputCachedAssetInfo();
		UIManager.Instance.OutputUITaskInfo();
	}

	private void SwallowMemory(string[] _1)
	{
	}

	private void HandleLowMemory(string[] _1)
	{
		if (ResourceManager.Instance != null)
		{
			ResourceManager.Instance.LowMemoryCallBack();
		}
	}

	private void NewReleaseMemory(string[] _1)
	{
		if (ResourceManager.Instance != null)
		{
			ResourceManager.Instance.useLegacyReleaseMemory = _1.Length < 3 || _1[2] != "1";
		}
	}

	private void EnableMemoryOptimize(string[] _1)
	{
		bool flag = _1.Length > 2 && _1[2] == "1";
		CommandLineCore.Print("EnableMemoryOptimize:" + flag);
		if (flag)
		{
			if (ResourceManager.Instance != null)
			{
				ResourceManager.Instance.useLegacyReleaseMemory = false;
				ResourceManager.Instance.handleLowMemoryWarningTimeIntervalSeconds = 10.0;
			}
			WorldMapLoadState.s_enableReleaseMemory = true;
		}
		else
		{
			if (ResourceManager.Instance != null)
			{
				ResourceManager.Instance.useLegacyReleaseMemory = true;
				ResourceManager.Instance.handleLowMemoryWarningTimeIntervalSeconds = 60.0;
			}
			WorldMapLoadState.s_enableReleaseMemory = false;
		}
	}

	private void EnableMotionsLowMemory(string[] _1)
	{
		CharacterMotionsSetting.m_lowMemory = !CharacterMotionsSetting.m_lowMemory;
		CommandLineCore.Print("EnableMotionsLowMemory:" + CharacterMotionsSetting.m_lowMemory);
	}

	private void ClearBattleData(string[] _1)
	{
		if (Singleton<AnimClipLoader>.HasInstance)
		{
			Singleton<AnimClipLoader>.Instance.ReleaseUnusedClips();
		}
		Singleton<ClassPoolManager>.Instance.Clear();
		if (Singleton<EZ_PoolManager>.HasInstance)
		{
			Singleton<EZ_PoolManager>.Instance.ClearUnusedPool();
		}
		GC.Collect();
		GC.Collect();
		ResourceManager.Instance.CleanUnusedAssetsCache();
		ResourceManager.Instance.UnloadUnusedResourceAll();
		CommandLineCore.Print("ClearBattleData finished");
	}

	private void ClearDeadActor(string[] _1)
	{
		CharacterMotionsSetting.m_clearDeadActor = !CharacterMotionsSetting.m_clearDeadActor;
		CommandLineCore.Print("ClearDeadActor:" + CharacterMotionsSetting.m_clearDeadActor);
	}

	private void EnableAnimLoader(string[] _1)
	{
		Singleton<AnimClipLoader>.Instance.SetLoaderEnable(!Singleton<AnimClipLoader>.Instance.IsUseLoader);
		CommandLineCore.Print("EnableAnimLoader:" + Singleton<AnimClipLoader>.Instance.IsUseLoader);
	}

	private void ClearStringBytesCache(string[] _1)
	{
		StringCacheFinder.ClearCache();
		CommandLineCore.Print("ClearStringBytesCache finished");
	}

	private void DeepGc(string[] _1)
	{
		if (_1.Length >= 3)
		{
			if (int.TryParse(_1[2], out var _))
			{
				if (m_gcCoroutine != null)
				{
					StopCoroutine(m_gcCoroutine);
				}
				m_gcCoroutine = StartCoroutine("GcClear");
			}
		}
		else
		{
			for (int i = 0; i < 6; i++)
			{
				GC.Collect();
			}
			CommandLineCore.Print("DeepGc finished gc调用6次 释放托管堆");
		}
	}

	private IEnumerator GcClear()
	{
		GC.Collect();
		AsyncOperation operation = Resources.UnloadUnusedAssets();
		while (!operation.isDone)
		{
			yield return null;
		}
		GC.Collect();
		Resources.UnloadUnusedAssets();
		CommandLineCore.Print("DeepGc finished gc");
	}

	private void DisableLog(string[] _1)
	{
		if (_1.Length > 2)
		{
			if (_1[2] == "1")
			{
				Debug.DisableLog(_1: true);
				CommandLineCore.Print("禁用Log开启");
			}
			else
			{
				Debug.DisableLog(_1: false);
				CommandLineCore.Print("禁用Log关闭");
			}
		}
	}
}
