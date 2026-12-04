using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class FilePathHelper : Singleton<FilePathHelper>
{
	public const string EditorAssetPathHead = "Assets/";

	public string StreamingAssetsPath { get; private set; }

	public string StreamingAssetsPathForWWW { get; private set; }

	public string PersistentDataPath { get; private set; }

	public string PersistentDataPathForWWW { get; private set; }

	private FilePathHelper()
	{
		StreamingAssetsPathForWWW = $"jar:file://{Application.dataPath}!/assets/";
		StreamingAssetsPath = $"{Application.dataPath}!/assets/";
		StreamingAssetsPath = Application.streamingAssetsPath + "/";
		PersistentDataPathForWWW = $"file://{Application.persistentDataPath}/";
		PersistentDataPath = Application.persistentDataPath + "/";
	}

	public string GetBundlePath(string bundlePath, out ResPathType pathType)
	{
		string text = PersistentDataPath + "bundles/" + bundlePath;
		if (File.Exists(text))
		{
			pathType = ResPathType.Persistent;
		}
		else
		{
			pathType = ResPathType.StreamingAssets;
			text = StreamingAssetsPath + "bundles/" + bundlePath;
		}
		return text;
	}

	public string GetBundlePathForWWW(string bundlePath)
	{
		return StreamingAssetsPathForWWW + "bundles/" + bundlePath;
	}

	public string GetStreamingPath(string path)
	{
		return StreamingAssetsPath + path;
	}

	public string GetStreamingPathForWWW(string path)
	{
		return StreamingAssetsPathForWWW + path;
	}

	public string GetPersistentDataPath(string path)
	{
		return PersistentDataPath + path;
	}

	public string GetPersistentDataPathForWWW(string path)
	{
		return PersistentDataPathForWWW + path;
	}

	public string GetAssetNameInBundle(string assetPath)
	{
		return "Assets/" + assetPath;
	}

	public string GetEditorAssetPath(string assetPath)
	{
		return "Assets/" + assetPath;
	}

	public static string GetResPlatformName()
	{
		return "Android";
	}

	public static bool DirectoryCopy(string sourceDirName, string destDirName, bool copySubDirs, Action<FileInfo> afterCopyFileAction = null)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(sourceDirName);
		if (!directoryInfo.Exists)
		{
			Debug.LogError("Source directory doesn't exist");
			return false;
		}
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		if (!Directory.Exists(destDirName))
		{
			Directory.CreateDirectory(destDirName);
		}
		FileInfo[] files = directoryInfo.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			string destFileName = Path.Combine(destDirName, fileInfo.Name);
			FileInfo obj = fileInfo.CopyTo(destFileName, overwrite: true);
			afterCopyFileAction?.Invoke(obj);
		}
		if (copySubDirs)
		{
			DirectoryInfo[] array = directories;
			foreach (DirectoryInfo directoryInfo2 in array)
			{
				string destDirName2 = Path.Combine(destDirName, directoryInfo2.Name);
				DirectoryCopy(directoryInfo2.FullName, destDirName2, copySubDirs: true, afterCopyFileAction);
			}
		}
		return true;
	}

	public static bool CopyFile(string srcPath, string tarPath)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(tarPath);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			else if (File.Exists(tarPath))
			{
				File.Delete(tarPath);
			}
			File.Copy(srcPath, tarPath);
		}
		catch (Exception message)
		{
			Debug.LogError(message);
			return false;
		}
		return true;
	}

	public static bool MoveDir(string srcPath, string tarPath)
	{
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(srcPath);
			if (!directoryInfo.Exists)
			{
				Debug.LogError("Source directory doesn't exist");
				return false;
			}
			if (!Directory.Exists(tarPath))
			{
				Directory.CreateDirectory(tarPath);
			}
			FileInfo[] files = directoryInfo.GetFiles();
			foreach (FileInfo fileInfo in files)
			{
				string tarPath2 = Path.Combine(tarPath, fileInfo.Name);
				MoveFile(fileInfo.FullName, tarPath2, includeMeta: false);
			}
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			foreach (DirectoryInfo directoryInfo2 in directories)
			{
				string tarPath3 = Path.Combine(tarPath, directoryInfo2.Name);
				MoveDir(directoryInfo2.FullName, tarPath3);
			}
			TryMoveMeta(srcPath, tarPath);
			Directory.Delete(srcPath, recursive: true);
		}
		catch (Exception message)
		{
			Debug.LogError(message);
			return false;
		}
		return true;
	}

	public static bool MoveFile(string srcPath, string tarPath, bool includeMeta)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(tarPath);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			else if (File.Exists(tarPath))
			{
				File.Delete(tarPath);
			}
			File.Move(srcPath, tarPath);
			if (includeMeta)
			{
				TryMoveMeta(srcPath, tarPath);
			}
		}
		catch (Exception message)
		{
			Debug.LogError(message);
			return false;
		}
		return true;
	}

	public static void TryMoveMeta(string srcPath, string tarPath)
	{
		string text = srcPath + ".meta";
		if (File.Exists(text))
		{
			string tarPath2 = tarPath + ".meta";
			MoveFile(text, tarPath2, includeMeta: false);
		}
	}

	public static bool DeleteDir(string srcPath, bool includeSrcPath = true, HashSet<string> excludePath = null)
	{
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(srcPath);
			if (!directoryInfo.Exists)
			{
				return true;
			}
			FileSystemInfo[] fileSystemInfos = directoryInfo.GetFileSystemInfos();
			foreach (FileSystemInfo fileSystemInfo in fileSystemInfos)
			{
				if (excludePath != null && excludePath.Contains(fileSystemInfo.Name))
				{
					continue;
				}
				if (fileSystemInfo is DirectoryInfo)
				{
					if (includeSrcPath || !(fileSystemInfo.FullName == srcPath))
					{
						new DirectoryInfo(fileSystemInfo.FullName).Delete(recursive: true);
					}
				}
				else
				{
					File.Delete(fileSystemInfo.FullName);
				}
			}
		}
		catch (Exception message)
		{
			Debug.LogError(message);
			return false;
		}
		return true;
	}
}
