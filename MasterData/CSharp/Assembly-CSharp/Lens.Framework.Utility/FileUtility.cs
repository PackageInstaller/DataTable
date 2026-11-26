using System;
using System.IO;
using Azur.Gameplay.Log;
using XLua;

namespace Lens.Framework.Utility;

public class FileUtility
{
	public static void CopyEntireDir(string sourcePath, string destPath)
	{
		try
		{
			string[] directories = Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories);
			for (int i = 0; i < directories.Length; i++)
			{
				Directory.CreateDirectory(directories[i].Replace(sourcePath, destPath));
			}
			directories = Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories);
			foreach (string obj in directories)
			{
				File.Copy(obj, obj.Replace(sourcePath, destPath), overwrite: true);
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString());
		}
	}

	public static void CopyFile(string sourceFile, string destPath, bool overwrite)
	{
		FileInfo fileInfo = new FileInfo(destPath);
		if (!fileInfo.Directory.Exists)
		{
			fileInfo.Directory.Create();
		}
		File.Copy(sourceFile, destPath, overwrite);
	}

	public static void WriteFile(string path, byte[] bytes)
	{
		FileInfo fileInfo = new FileInfo(path);
		if (!fileInfo.Directory.Exists)
		{
			fileInfo.Directory.Create();
		}
		File.WriteAllBytes(path, bytes);
	}

	public static void WriteTextFile(string path, string content)
	{
		WriteTextFile(path, content, withLog: false);
	}

	[BlackList]
	public static void WriteTextFile(string path, string content, bool withLog)
	{
		try
		{
			FileInfo fileInfo = new FileInfo(path);
			if (!fileInfo.Directory.Exists)
			{
				fileInfo.Directory.Create();
			}
			File.WriteAllText(path, content);
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex);
		}
	}

	public static void MoveFile(string srcFilePath, string destDir)
	{
		try
		{
			FileInfo fileInfo = new FileInfo(srcFilePath);
			if (!fileInfo.Exists)
			{
				MJLog.LogError("Failed to move. Source is missing: {0}.", srcFilePath);
				return;
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(destDir);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			string destFileName = Path.Combine(directoryInfo.FullName, fileInfo.Name);
			fileInfo.MoveTo(destFileName);
		}
		catch (Exception ex)
		{
			MJLog.LogError("Failed to move. {0}.", ex.Message);
		}
	}

	public static bool RenameFile(string srcFilePath, string destFilePath, bool rethrowException)
	{
		try
		{
			FileInfo fileInfo = new FileInfo(destFilePath);
			if (!fileInfo.Directory.Exists)
			{
				fileInfo.Directory.Create();
			}
			File.Move(srcFilePath, destFilePath);
			return true;
		}
		catch (Exception ex)
		{
			MJLog.LogError("移动文件失败：{0} -> {1}", srcFilePath, destFilePath);
			if (rethrowException)
			{
				throw ex;
			}
			MJLog.LogError(ex.ToString());
			return false;
		}
	}
}
