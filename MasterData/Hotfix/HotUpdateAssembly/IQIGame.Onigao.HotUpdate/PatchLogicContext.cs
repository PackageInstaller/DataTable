using System;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.HotUpdate;

public class PatchLogicContext : IDisposable
{
	public PatchRemoteVersion remoteVersion;

	public Version localAppVersion;

	public GameVersionInfo localVersionInfo;

	public PatchManifestData installedPatchManifest;

	public PatchManifestData latestPatchManifest;

	public bool needUpdateLocalVersionInfo;

	internal bool needsStage2UpdateAfterPatch = true;

	public HashSet<int> updateTags;

	public readonly Dictionary<string, PatchFileInfo> existResourceFiles = new Dictionary<string, PatchFileInfo>();

	public readonly List<PatchFileInfo> needDownloadFiles = new List<PatchFileInfo>();

	private PatchController patchController;

	public void SetUpdateTags(int[] tags)
	{
		PatchFileInfo.ValidateTags(tags, "SetUpdateTags");
		updateTags = ((tags == null || tags.Length == 0) ? null : new HashSet<int>(tags));
	}

	public bool IsInUpdateScope(List<int> fileTags)
	{
		PatchFileInfo.ValidateTags(fileTags, "IsInUpdateScope");
		if (updateTags == null)
		{
			return true;
		}
		if (fileTags == null || fileTags.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < fileTags.Count; i++)
		{
			if (updateTags.Contains(fileTags.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public string UpdateTagsDesc()
	{
		if (updateTags != null)
		{
			return string.Join(",", updateTags);
		}
		return "all";
	}

	public PatchLogicContext(PatchController patchController)
	{
		this.patchController = patchController;
		localAppVersion = new Version(Application.version);
	}

	public void Dispose()
	{
	}

	public UniTask RunPatchLogic<T>() where T : IPatchLogic
	{
		return patchController.RunPatchLogic<T>();
	}

	public string GetPatchFileDownloadCachePath(string filePath)
	{
		string text = HashUtility.StringMD5(filePath) + "_" + Path.GetFileName(filePath);
		return Singleton<FilePathHelper>.Instance.GetPersistentDataPath("patch/cache/" + text);
	}
}
