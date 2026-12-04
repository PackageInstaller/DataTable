using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using CSnap.Client;
using CSnap.Hotfix.UI;
using Com.CSnapHotfix.Subpackage;
using HybridCLR.Entry;
using UnityEngine;
using com.csnap.framework.asset;
using com.csnap.framework.assetcore;

public class HotfixStart
{
	private static Hotfix hotfix;

	private const ulong CurVerId = 9164uL;

	private const ulong ResVerId = 9165uL;

	public static void Run(CodeLoader codeLoader, string FirstAssembly)
	{
		Application.runInBackground = true;
		Debug.Log("HotfixStart ---- run");
		CSnapAssetMain.Instance.StartCoroutine(StartHotfix(codeLoader, FirstAssembly));
	}

	private static string GetText(ulong ulongID)
	{
		LocalizationManager.Instance.TryGetLanguage(ulongID, out var value);
		return value;
	}

	private static IEnumerator StartHotfix(CodeLoader codeLoader, string FirstAssembly)
	{
		LocalizationManager.Instance.Startup();
		GameObject gameObject = GameObject.Find("Canvas");
		IUserAsset userAsset = AssetBundleManager.LoadAssetSync("Assets/GameRes/Hotfix/HotfixLoading.prefab");
		GameObject hotfixLoadingObj = AssetBundleManager.Instantiate(userAsset, gameObject.transform).obj;
		HotfixLoading hotfixLoading = hotfixLoadingObj.GetComponent<HotfixLoading>();
		userAsset.Release();
		IUserAsset userAsset2 = AssetBundleManager.LoadAssetSync("Assets/GameRes/Hotfix/HotfixMessageBoxController.prefab");
		GameObject hotfixConfirmObj = AssetBundleManager.Instantiate(userAsset2, gameObject.transform).obj;
		HotfixMessageBoxController component = hotfixConfirmObj.GetComponent<HotfixMessageBoxController>();
		userAsset2.Release();
		hotfix = new Hotfix(hotfixLoading, component);
		GetResVersion();
		hotfixLoading.version.text = Application.version ?? "";
		yield return hotfix.Execute();
		LocalizationManager.Instance.ShutDown();
		LocalizationManager.Instance.Startup();
		if (hotfix.ResVersion != null)
		{
			_ = hotfix.ResVersion.ResVersion;
		}
		hotfixLoading.version.text = Application.version ?? "";
		SubpackageService.Instance.Init();
		Debug.Log("[HybridCLR] start delay Read ");
		PathMapper.LoadPathMapperAsset();
		if (hotfix.ResVersion != null)
		{
			Debug.Log("hotfix success, latest version = " + hotfix.ResVersion.ResVersion);
		}
		codeLoader.asHelper.Dispose();
		CustomHybridCLRSettings config = codeLoader.asHelper.GetHyBridUpdateConfig();
		if (config.Enabled)
		{
			yield return codeLoader.asHelper.LoadHotUpdateAssemblies(config.Dlls, null);
			Assembly assembly = null;
			int num = 0;
			for (int i = 0; i < config.AssemblyDefinitions.Length; i++)
			{
				if (config.AssemblyDefinitions[i] == config.HotfixLaunch)
				{
					num = i;
				}
			}
			for (int j = num; j < config.AssemblyDefinitions.Length; j++)
			{
				if (!(config.AssemblyDefinitions[j] == config.HotfixLaunch))
				{
					if (config.AssemblyDefinitions[j] == config.FirstAssembly)
					{
						assembly = codeLoader.asHelper.LoadHotUpdateAssembly(config.AssemblyDefinitions[j]);
					}
					else
					{
						codeLoader.asHelper.LoadHotUpdateAssembly(config.AssemblyDefinitions[j]);
					}
				}
			}
			if (codeLoader.AssemblyStartCallback != null)
			{
				codeLoader.AssemblyStartCallback(assembly);
			}
		}
		else
		{
			Assembly assembly2 = AppDomain.CurrentDomain.GetAssemblies().First((Assembly a) => a.GetName().Name == FirstAssembly);
			if (codeLoader.AssemblyStartCallback != null)
			{
				codeLoader.AssemblyStartCallback(assembly2);
			}
		}
		UnityEngine.Object.Destroy(hotfixConfirmObj);
		UnityEngine.Object.Destroy(hotfixLoadingObj);
	}

	public static string GetResVersion()
	{
		Hotfix hotfix = HotfixStart.hotfix;
		if (hotfix != null && hotfix.ResVersion != null)
		{
			return HotfixStart.hotfix.ResVersion.ResVersion;
		}
		if (HotfixStart.hotfix != null)
		{
			return HotfixStart.hotfix.LocalConfig.Version;
		}
		return "-1";
	}
}
