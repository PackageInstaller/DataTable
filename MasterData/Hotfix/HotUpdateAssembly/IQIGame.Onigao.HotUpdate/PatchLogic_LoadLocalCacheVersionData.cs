using System;
using System.IO;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.HotUpdate;

internal class PatchLogic_LoadLocalCacheVersionData : IPatchLogic, IDisposable
{
	public async UniTask Run(PatchLogicContext patchContext)
	{
		bool flag = patchContext.remoteVersion == null;
		if (TryLoadSandboxVersionInfo(out var versionInfo))
		{
			patchContext.localVersionInfo = versionInfo;
			if (flag)
			{
				patchContext.remoteVersion = new PatchRemoteVersion
				{
					appVersion = versionInfo.appVersionObject,
					resVersion = versionInfo.resVersionObject
				};
			}
			if (PatchLogicUtility.TryLoadInstalledPatchManifestFile(patchContext.localVersionInfo.resVersion, out var patchManifestData))
			{
				patchContext.installedPatchManifest = patchManifestData;
			}
			if (versionInfo.appVersionObject == patchContext.localAppVersion && versionInfo.resVersionObject == patchContext.remoteVersion.resVersion)
			{
				if (PatchLogicUtility.TryLoadLocalPatchManifestFile(patchContext.localVersionInfo.resVersion, out var patchManifestData2))
				{
					patchContext.latestPatchManifest = patchManifestData2;
				}
			}
			else
			{
				patchContext.needUpdateLocalVersionInfo = true;
			}
		}
		else
		{
			if (flag)
			{
				Singleton<EventLogUtil>.Instance.TrackHotUpdate(patchContext, 202, 2, "local version info not found");
				LogGame.LogError("[PatchLogic_LoadLocalCacheVersionData] local version info not found.");
				throw new Exception("local version info not found");
			}
			patchContext.needUpdateLocalVersionInfo = true;
		}
		if (patchContext.latestPatchManifest != null)
		{
			PatchLogicUtility.CurrResVersion = versionInfo.resVersionObject;
			if (!PatchLogicUtility.ForceCheckUpdate || flag)
			{
				await patchContext.RunPatchLogic<PatchLogic_VerifyExistResourceFiles>();
			}
			else
			{
				await patchContext.RunPatchLogic<PatchLogic_RequestPatchManifest>();
			}
			return;
		}
		if (flag)
		{
			Singleton<EventLogUtil>.Instance.TrackHotUpdate(patchContext, 202, 2, "local patch manifest not found");
			LogGame.LogError(string.Format("[{0}] local patch manifest not found. version:{1}", "PatchLogic_LoadLocalCacheVersionData", patchContext.remoteVersion.resVersion));
			throw new Exception("local patch manifest not found");
		}
		await patchContext.RunPatchLogic<PatchLogic_RequestPatchManifest>();
	}

	public bool TryLoadSandboxVersionInfo(out GameVersionInfo versionInfo)
	{
		versionInfo = null;
		try
		{
			string persistentDataPath = Singleton<FilePathHelper>.Instance.GetPersistentDataPath("version.txt");
			if (!File.Exists(persistentDataPath))
			{
				return false;
			}
			string json = File.ReadAllText(persistentDataPath);
			versionInfo = JsonUtility.FromJson<GameVersionInfo>(json);
			if (versionInfo != null)
			{
				versionInfo.InitRead();
				return true;
			}
			return false;
		}
		catch (Exception arg)
		{
			LogGame.LogError(string.Format("[{0}|{1}] Exception: {2}", "PatchLogic_LoadLocalCacheVersionData", "TryLoadSandboxVersionInfo", arg));
			return false;
		}
	}

	public void Dispose()
	{
	}
}
