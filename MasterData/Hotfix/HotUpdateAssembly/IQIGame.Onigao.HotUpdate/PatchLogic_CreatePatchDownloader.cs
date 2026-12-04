using System;
using System.IO;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.HotUpdate;

internal class PatchLogic_CreatePatchDownloader : IPatchLogic, IDisposable
{
	public UniTask Run(PatchLogicContext patchContext)
	{
		patchContext.needDownloadFiles.Clear();
		bool needsStage2UpdateAfterPatch = false;
		foreach (PatchFileInfo fileInfo in patchContext.latestPatchManifest.fileInfoList)
		{
			bool flag;
			if (patchContext.existResourceFiles.TryGetValue(fileInfo.filePath, out var value))
			{
				patchContext.existResourceFiles.Remove(fileInfo.filePath);
				flag = value.fileMd5 != fileInfo.fileMd5 || !IsLocalFileSizeMatch(fileInfo);
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				if (patchContext.IsInUpdateScope(fileInfo.tags))
				{
					patchContext.needDownloadFiles.Add(fileInfo);
				}
				else if (fileInfo.tags.Contains(2))
				{
					needsStage2UpdateAfterPatch = true;
				}
			}
		}
		patchContext.needsStage2UpdateAfterPatch = needsStage2UpdateAfterPatch;
		Debug.Log("[PatchLogic_CreatePatchDownloader] updateTags:" + patchContext.UpdateTagsDesc() + " create downloader count:" + patchContext.needDownloadFiles.Count);
		return patchContext.RunPatchLogic<PatchLogic_DownloadPatchFiles>();
	}

	private static bool IsLocalFileSizeMatch(PatchFileInfo fileInfo)
	{
		if (TryGetLocalFileLength(Singleton<FilePathHelper>.Instance.GetPersistentDataPath(fileInfo.filePath), out var length))
		{
			return length == fileInfo.fileSize;
		}
		if (TryGetLocalFileLength(Singleton<FilePathHelper>.Instance.GetStreamingPath(fileInfo.filePath), out length))
		{
			return length == fileInfo.fileSize;
		}
		return true;
	}

	private static bool TryGetLocalFileLength(string filePath, out long length)
	{
		length = 0L;
		try
		{
			FileInfo fileInfo = new FileInfo(filePath);
			if (!fileInfo.Exists)
			{
				return false;
			}
			length = fileInfo.Length;
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public void Dispose()
	{
	}
}
