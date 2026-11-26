using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Log;
using Unity.SharpZipLib.Zip;

namespace Azur.Gameplay.Utility;

public static class LogFileZipper
{
	public const long MAX_ZIP_SIZE_BYTES = 10485760L;

	private const int PACK_LOG_FILE_COUNT = 2;

	private const string LOG_FILE_PREFIX = "MJLog_";

	private const string LOG_FILE_PATTERN = "MJLog_*";

	private const int MIN_COMPRESSION_LEVEL = 0;

	private const int MAX_COMPRESSION_LEVEL = 9;

	private const int COPY_BUFFER_SIZE = 65536;

	private const int INITIAL_MEMORY_CAPACITY = 524288;

	public static LogZipResult ZipLatestLogs(int compressionLevel, string outputZipPath = null)
	{
		string logPath = AzurLogManager.LogPath;
		string text = null;
		try
		{
			if (!Directory.Exists(logPath))
			{
				return LogZipResult.Fail("日志目录不存在: " + logPath, null, 0L);
			}
			List<FileInfo> latestLogFiles = GetLatestLogFiles(logPath, 2);
			if (latestLogFiles.Count <= 0)
			{
				return LogZipResult.Fail("日志目录下没有找到 MJLog_*: " + logPath, null, 0L);
			}
			int num = ClampCompressionLevel(compressionLevel);
			text = (string.IsNullOrEmpty(outputZipPath) ? Path.Combine(logPath, $"MJLogPack_{DateTime.Now:yyyy_MMdd_HHmm_ss}.zip") : outputZipPath);
			EnsureParentDirectory(text);
			WriteZip(text, latestLogFiles, num);
			FileInfo fileInfo = new FileInfo(text);
			if (!fileInfo.Exists)
			{
				return LogZipResult.Fail("zip 文件写入后不存在: " + text, null, 0L);
			}
			long length = fileInfo.Length;
			if (length > 10485760)
			{
				TryDeleteFile(text);
				return LogZipResult.Fail($"zip 大小 {length} 字节超过上限 {10485760L} 字节（压缩等级 {num}），已删除产物", text, length);
			}
			return LogZipResult.Ok(text, length, latestLogFiles.Count);
		}
		catch (Exception ex)
		{
			if (!string.IsNullOrEmpty(text))
			{
				TryDeleteFile(text);
			}
			return LogZipResult.Fail("压缩日志失败: " + ex.Message, null, 0L);
		}
	}

	public static byte[] ZipLatestLogsToBytes(int compressionLevel)
	{
		LogZipResult result;
		return ZipLatestLogsToBytes(compressionLevel, out result);
	}

	public static byte[] ZipLatestLogsToBytes(int compressionLevel, out LogZipResult result)
	{
		string logPath = AzurLogManager.LogPath;
		try
		{
			if (!Directory.Exists(logPath))
			{
				result = LogZipResult.Fail("日志目录不存在: " + logPath, null, 0L);
				return null;
			}
			List<FileInfo> latestLogFiles = GetLatestLogFiles(logPath, 2);
			if (latestLogFiles.Count <= 0)
			{
				result = LogZipResult.Fail("日志目录下没有找到 MJLog_*: " + logPath, null, 0L);
				return null;
			}
			int num = ClampCompressionLevel(compressionLevel);
			using MemoryStream memoryStream = new MemoryStream(524288);
			WriteZipTo(memoryStream, latestLogFiles, num);
			long length = memoryStream.Length;
			if (length > 10485760)
			{
				result = LogZipResult.Fail($"zip 大小 {length} 字节超过上限 {10485760L} 字节（压缩等级 {num}）", null, length);
				return null;
			}
			byte[] array = memoryStream.ToArray();
			result = LogZipResult.Ok(string.Empty, array.LongLength, latestLogFiles.Count);
			return array;
		}
		catch (Exception ex)
		{
			result = LogZipResult.Fail("压缩日志到内存失败: " + ex.Message, null, 0L);
			return null;
		}
	}

	private static List<FileInfo> GetLatestLogFiles(string logDir, int count)
	{
		List<FileInfo> list = new List<FileInfo>(count);
		FileInfo[] files = new DirectoryInfo(logDir).GetFiles("MJLog_*", SearchOption.TopDirectoryOnly);
		Array.Sort(files, (FileInfo a, FileInfo b) =>
		{
			int num2 = b.LastWriteTimeUtc.CompareTo(a.LastWriteTimeUtc);
			return (num2 == 0) ? string.CompareOrdinal(b.Name, a.Name) : num2;
		});
		for (int num = 0; num < files.Length; num++)
		{
			if (list.Count >= count)
			{
				break;
			}
			if (files[num].Length > 0)
			{
				list.Add(files[num]);
			}
		}
		return list;
	}

	private static void WriteZip(string zipPath, List<FileInfo> targets, int level)
	{
		using FileStream output = File.Create(zipPath);
		WriteZipTo(output, targets, level);
	}

	private static void WriteZipTo(Stream output, List<FileInfo> targets, int level)
	{
		byte[] array = new byte[65536];
		using ZipOutputStream zipOutputStream = new ZipOutputStream(output);
		zipOutputStream.IsStreamOwner = false;
		zipOutputStream.SetLevel(level);
		for (int i = 0; i < targets.Count; i++)
		{
			FileInfo fileInfo = targets.get_Item(i);
			ZipEntry entry = new ZipEntry(fileInfo.Name)
			{
				DateTime = fileInfo.LastWriteTime
			};
			zipOutputStream.PutNextEntry(entry);
			using (FileStream fileStream = new FileStream(fileInfo.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 65536))
			{
				int count;
				while ((count = fileStream.Read(array, 0, array.Length)) > 0)
				{
					zipOutputStream.Write(array, 0, count);
				}
			}
			zipOutputStream.CloseEntry();
		}
		zipOutputStream.Finish();
	}

	private static int ClampCompressionLevel(int level)
	{
		if (level < 0)
		{
			return 0;
		}
		if (level > 9)
		{
			return 9;
		}
		return level;
	}

	private static void EnsureParentDirectory(string filePath)
	{
		string directoryName = Path.GetDirectoryName(filePath);
		if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
	}

	private static void TryDeleteFile(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
	}
}
