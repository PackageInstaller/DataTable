using System;
using System.Runtime.CompilerServices;
using Azur.Gameplay.Log;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace SpaceNavigation;

public static class ProjectHelper
{
	public const string DefaultDataPath = "Assets/ResourcesAssets/NewNavData";

	public const string ChunkSceneManifestFileName = "SpaceChunkManifest.bytes";

	public static string GetChunkSceneManifestPath(string folder, string sceneName)
	{
		return GetChunkSceneManifestPath(folder + "/" + sceneName);
	}

	public static string GetChunkSceneManifestPath(string sceneFolder)
	{
		return ResolveRawFilePath(sceneFolder + "/SpaceChunkManifest.bytes");
	}

	public static string GetChunkPackPath(string folder, string sceneName, string packFile)
	{
		return GetChunkPackPath(folder + "/" + sceneName, packFile);
	}

	public static string GetChunkPackPath(string sceneFolder, string packFile)
	{
		if (string.IsNullOrEmpty(packFile) || packFile.IndexOf('/') >= 0 || packFile.IndexOf('\\') >= 0)
		{
			throw new ArgumentException("Invalid Chunk pack file name", "packFile");
		}
		return ResolveRawFilePath(sceneFolder + "/" + packFile);
	}

	public static string GetMetaFilePath(string folder, string sceneName)
	{
		string text = folder + "/" + sceneName + "/SpaceMeta.bytes";
		if (!Application.isPlaying)
		{
			return text;
		}
		text = text.Replace('\\', '/');
		if (!AzurAssets.CheckRawLocationValid(text))
		{
			return null;
		}
		RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(text);
		if (rawFileHandle.Status == EOperationStatus.Succeed)
		{
			string rawFilePath = rawFileHandle.GetRawFilePath();
			rawFileHandle.Release();
			return rawFilePath;
		}
		rawFileHandle.Release();
		return null;
	}

	public static string GetBakedFilePath(string folder, string areaName, string sceneName)
	{
		string text = folder + "/" + sceneName + "/Space" + areaName + ".bytes";
		if (!Application.isPlaying)
		{
			return text;
		}
		text = text.Replace('\\', '/');
		if (!AzurAssets.CheckRawLocationValid(text))
		{
			return null;
		}
		RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(text);
		if (rawFileHandle.Status == EOperationStatus.Succeed)
		{
			string rawFilePath = rawFileHandle.GetRawFilePath();
			rawFileHandle.Release();
			return rawFilePath;
		}
		rawFileHandle.Release();
		return null;
	}

	private static string ResolveRawFilePath(string fullPath)
	{
		string text = fullPath.Replace('\\', '/');
		if (text.StartsWith("Assets/ResourcesAssets/", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring("Assets/ResourcesAssets/".Length);
		}
		if (!AzurAssets.CheckRawLocationValid(text))
		{
			return null;
		}
		RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(text);
		if (rawFileHandle.Status == EOperationStatus.Succeed)
		{
			string rawFilePath = rawFileHandle.GetRawFilePath();
			rawFileHandle.Release();
			return rawFilePath;
		}
		rawFileHandle.Release();
		return null;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static void Log(string message)
	{
	}

	[MethodImpl((MethodImplOptions)256)]
	public static void LogWarning(string message)
	{
	}

	[MethodImpl((MethodImplOptions)256)]
	public static void LogError(string message)
	{
		MJLog.LogError(message);
	}
}
