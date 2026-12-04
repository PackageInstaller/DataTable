using System;
using System.IO;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.HotUpdate;

public static class PatchLogicUtility
{
	public static PlayerPreferenceBool playerPrefsTestPackMode = new PlayerPreferenceBool("TestPackMode");

	public static bool ActivePatchLogic = true;

	public static bool ForceCheckUpdate = Debug.isDebugBuild;

	public static Version CurrResVersion;

	public const string VersionFileName = "version.txt";

	public const string PatchManfistRootPath = "patch";

	public const string PatchManfistFileName = "patch_manifest.bytes";

	public const string InstalledPatchManfistFileName = "installed_patch_manifest.bytes";

	public const string PatchManfistHashFileName = "patch_manifest.bytes.hash";

	public const string PatchManfistJsonFileName = "patch_manifest_text.json";

	public const string PatchUrlListFileName = "patch_url_list.txt";

	public const string DownloadCachePath = "patch/cache/";

	public static bool IsQuitting { get; private set; }

	public static bool RequiresRestart { get; private set; }

	public static async UniTask RequestRestart()
	{
		RequiresRestart = true;
		try
		{
			UpdateUIMgr.EnsureUI();
			await UpdateUIMgr.ShowAlert(UpdateUIMgr.i18nAset.Info_RestartRequired, UpdateUIMgr.i18nAset.TextButtonQuit);
		}
		finally
		{
			QuitGame();
		}
	}

	public static void QuitGame()
	{
		IsQuitting = true;
		Application.Quit();
	}

	public static string GetPatchManfistFileName(string version)
	{
		return version + "_patch_manifest.bytes";
	}

	public static string GetInstalledPatchManfistFileName(string version)
	{
		return version + "_installed_patch_manifest.bytes";
	}

	public static string GetPatchManfistHashFileName(string version)
	{
		return version + "_patch_manifest.bytes.hash";
	}

	public static string GetPatchManfistJsonFileName(string version)
	{
		return version + "_patch_manifest_text.json";
	}

	public static string GetPatchUrlListFileName(string version)
	{
		return version + "_patch_url_list.txt";
	}

	public static bool TryLoadLocalPatchManifestFile(string version, out PatchManifestData patchManifestData)
	{
		return TryLoadPatchManifestFile(GetPatchManfistFileName(version), out patchManifestData);
	}

	public static bool TryLoadInstalledPatchManifestFile(string version, out PatchManifestData patchManifestData)
	{
		return TryLoadPatchManifestFile(GetInstalledPatchManfistFileName(version), out patchManifestData);
	}

	public static void SaveInstalledPatchManifestFile(string version, PatchManifestData patchManifestData)
	{
		string persistentDataPath = Singleton<FilePathHelper>.Instance.GetPersistentDataPath("patch/" + GetInstalledPatchManfistFileName(version));
		string directoryName = Path.GetDirectoryName(persistentDataPath);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		using FileStream output = new FileStream(persistentDataPath, FileMode.Create);
		using BinaryWriter bw = new BinaryWriter(output);
		patchManifestData.Write2Binary(bw);
	}

	private static bool TryLoadPatchManifestFile(string fileName, out PatchManifestData patchManifestData)
	{
		patchManifestData = null;
		try
		{
			string persistentDataPath = Singleton<FilePathHelper>.Instance.GetPersistentDataPath("patch/" + fileName);
			if (!File.Exists(persistentDataPath))
			{
				return false;
			}
			using FileStream input = new FileStream(persistentDataPath, FileMode.Open);
			using BinaryReader br = new BinaryReader(input);
			patchManifestData = new PatchManifestData();
			patchManifestData.Read4Binary(br);
			return true;
		}
		catch (Exception arg)
		{
			patchManifestData = null;
			Debug.LogError(string.Format("[{0}|{1}] Exception: {2}", "PatchLogicUtility", "TryLoadPatchManifestFile", arg));
		}
		return false;
	}

	public static string GetUpdateAppUrl(string remoteVersion, string channelId, int imgId)
	{
		return FrameworkEntry.ProjectSetting.BuildInfo.UpdateAppUrl + "?version=" + remoteVersion + "&channelId=" + channelId + "&imgId=" + imgId + "&packageName=" + Application.identifier + "&time=" + DateTime.Now.Ticks;
	}

	public static string GetRequestVersionUrl()
	{
		string checkVersionUrl = FrameworkEntry.ProjectSetting.BuildInfo.CheckVersionUrl;
		string empty = string.Empty;
		empty = FilePathHelper.GetResPlatformName();
		if (playerPrefsTestPackMode.Value)
		{
			return checkVersionUrl + "/version-" + empty + "-test.txt";
		}
		return checkVersionUrl + "/version-" + empty + ".txt";
	}

	public static string GetGameUpdateUrl(string version)
	{
		string gameUpdateUrl = FrameworkEntry.ProjectSetting.BuildInfo.GameUpdateUrl;
		string empty = string.Empty;
		empty = FilePathHelper.GetResPlatformName();
		return gameUpdateUrl + "/" + empty + "/" + version;
	}
}
