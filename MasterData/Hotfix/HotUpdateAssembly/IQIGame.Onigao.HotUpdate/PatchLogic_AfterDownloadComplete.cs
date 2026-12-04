using System;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.HotUpdate;

internal class PatchLogic_AfterDownloadComplete : IPatchLogic, IDisposable
{
	public async UniTask Run(PatchLogicContext patchContext)
	{
		try
		{
			Debug.LogWarning($"Start Move Files count = {patchContext.needDownloadFiles.Count}");
			foreach (PatchFileInfo needDownloadFile in patchContext.needDownloadFiles)
			{
				string patchFileDownloadCachePath = patchContext.GetPatchFileDownloadCachePath(needDownloadFile.filePath);
				string persistentDataPath = Singleton<FilePathHelper>.Instance.GetPersistentDataPath(needDownloadFile.filePath);
				string directoryName = Path.GetDirectoryName(persistentDataPath);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				if (File.Exists(persistentDataPath))
				{
					File.Replace(patchFileDownloadCachePath, persistentDataPath, null);
				}
				else
				{
					File.Move(patchFileDownloadCachePath, persistentDataPath);
				}
			}
			Debug.LogWarning("End Move Files");
		}
		catch (Exception arg)
		{
			Singleton<EventLogUtil>.Instance.TrackHotUpdate(patchContext, 202, 2, "move err");
			LogGame.LogError(string.Format("[{0}|{1}] move patch file  Exception: {2}", "PatchLogic_AfterDownloadComplete", "Run", arg));
			await ShowWriteFailureAndQuit();
			return;
		}
		try
		{
			foreach (KeyValuePair<string, PatchFileInfo> existResourceFile in patchContext.existResourceFiles)
			{
				string persistentDataPath2 = Singleton<FilePathHelper>.Instance.GetPersistentDataPath(existResourceFile.Value.filePath);
				if (File.Exists(persistentDataPath2))
				{
					File.Delete(persistentDataPath2);
				}
			}
			string persistentDataPath3 = Singleton<FilePathHelper>.Instance.GetPersistentDataPath("patch/cache/");
			if (Directory.Exists(persistentDataPath3))
			{
				HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
				foreach (PatchFileInfo fileInfo in patchContext.latestPatchManifest.fileInfoList)
				{
					hashSet.Add(Path.GetFileName(patchContext.GetPatchFileDownloadCachePath(fileInfo.filePath)));
				}
				foreach (string item in Directory.EnumerateFiles(persistentDataPath3))
				{
					if (!hashSet.Contains(Path.GetFileName(item)))
					{
						File.Delete(item);
					}
				}
			}
		}
		catch (Exception arg2)
		{
			LogGame.LogWarning(string.Format("[{0}|{1}] delete patch file  Exception: {2}", "PatchLogic_AfterDownloadComplete", "Run", arg2));
		}
		try
		{
			SaveInstalledPatchManifest(patchContext);
			PatchLogicUtility.CurrResVersion = patchContext.remoteVersion.resVersion;
			if (patchContext.needUpdateLocalVersionInfo)
			{
				GameVersionInfo gameVersionInfo = new GameVersionInfo
				{
					appVersionObject = patchContext.remoteVersion.appVersion,
					resVersionObject = patchContext.remoteVersion.resVersion
				};
				gameVersionInfo.InitWrite();
				string persistentDataPath4 = Singleton<FilePathHelper>.Instance.GetPersistentDataPath("version.txt");
				string contents = JsonUtility.ToJson(gameVersionInfo);
				File.WriteAllText(persistentDataPath4, contents);
				string persistentDataPath5 = Singleton<FilePathHelper>.Instance.GetPersistentDataPath("patch");
				HashSet<string> excludePath = new HashSet<string>
				{
					Path.GetFileName("patch/cache/".TrimEnd('/')),
					PatchLogicUtility.GetPatchManfistFileName(patchContext.remoteVersion.resVersion.ToString()),
					PatchLogicUtility.GetInstalledPatchManfistFileName(patchContext.remoteVersion.resVersion.ToString()),
					PatchLogicUtility.GetPatchManfistFileName(patchContext.localAppVersion.ToString())
				};
				FilePathHelper.DeleteDir(persistentDataPath5, includeSrcPath: false, excludePath);
			}
		}
		catch (Exception arg3)
		{
			Singleton<EventLogUtil>.Instance.TrackHotUpdate(patchContext, 202, 2, "write err");
			LogGame.LogError(string.Format("[{0}|{1}] write version file Exception: {2}", "PatchLogic_AfterDownloadComplete", "Run", arg3));
			await ShowWriteFailureAndQuit();
			return;
		}
		await patchContext.RunPatchLogic<PatchLogic_FinishPatchDone>();
	}

	private static async UniTask ShowWriteFailureAndQuit()
	{
		try
		{
			UpdateUIMgr.EnsureUI();
			await UpdateUIMgr.ShowAlert(UpdateUIMgr.i18nAset.ERR_FILE_WRITE_FAIL, UpdateUIMgr.i18nAset.TextButtonConform);
		}
		finally
		{
			PatchLogicUtility.QuitGame();
		}
	}

	private void SaveInstalledPatchManifest(PatchLogicContext patchContext)
	{
		if (patchContext.latestPatchManifest == null)
		{
			return;
		}
		Dictionary<string, PatchFileInfo> dictionary = new Dictionary<string, PatchFileInfo>();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (PatchFileInfo fileInfo2 in patchContext.latestPatchManifest.fileInfoList)
		{
			hashSet.Add(fileInfo2.filePath);
		}
		if (patchContext.installedPatchManifest != null)
		{
			foreach (PatchFileInfo fileInfo3 in patchContext.installedPatchManifest.fileInfoList)
			{
				if (hashSet.Contains(fileInfo3.filePath))
				{
					FileInfo fileInfo = new FileInfo(Singleton<FilePathHelper>.Instance.GetPersistentDataPath(fileInfo3.filePath));
					if (fileInfo.Exists && fileInfo.Length == fileInfo3.fileSize)
					{
						dictionary.set_Item(fileInfo3.filePath, fileInfo3);
					}
				}
			}
		}
		foreach (PatchFileInfo needDownloadFile in patchContext.needDownloadFiles)
		{
			dictionary.set_Item(needDownloadFile.filePath, needDownloadFile);
		}
		PatchManifestData patchManifestData = new PatchManifestData
		{
			version = patchContext.latestPatchManifest.version,
			patchVersion = patchContext.latestPatchManifest.patchVersion
		};
		foreach (PatchFileInfo fileInfo4 in patchContext.latestPatchManifest.fileInfoList)
		{
			if (dictionary.TryGetValue(fileInfo4.filePath, out var value))
			{
				patchManifestData.fileInfoList.Add(value);
			}
		}
		patchContext.installedPatchManifest = patchManifestData;
		PatchLogicUtility.SaveInstalledPatchManifestFile(patchContext.remoteVersion.resVersion.ToString(), patchManifestData);
	}

	public void Dispose()
	{
	}
}
