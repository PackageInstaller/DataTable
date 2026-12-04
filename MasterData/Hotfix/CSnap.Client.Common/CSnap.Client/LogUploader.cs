using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using CSnap.Core;
using CSnap.Gameplay.Service;
using ICSharpCode.SharpZipLib.Checksum;
using ICSharpCode.SharpZipLib.Zip;
using UnityEngine;

namespace CSnap.Client;

public static class LogUploader
{
	public static async Task<string> UploadCurLogFile(string url, string token = null)
	{
		string logFilePath = XSingleton<CSnapLogInstance>.Instance.LogFilePath;
		string logFilePath2 = XSingleton<CSnapBattleLogInstance>.Instance.LogFilePath;
		List<FileInfo> list = new List<FileInfo>();
		if (!File.Exists(logFilePath))
		{
			Debug.LogError("没有找到LogFilePath:" + logFilePath);
		}
		else
		{
			list.Add(new FileInfo(logFilePath));
		}
		if (!File.Exists(logFilePath2))
		{
			Debug.LogError("没有找到LogFilePath:" + logFilePath2);
		}
		else
		{
			list.Add(new FileInfo(logFilePath2));
		}
		Debug.Log("upload logfiles " + logFilePath + "   " + logFilePath2);
		return await UploadLogFiles(url, list, token);
	}

	public static async Task<string> UploadAllLogFiles(string url, string token = null)
	{
		string logFileFolderPath = XSingleton<CSnapLogInstance>.Instance.LogFileFolderPath;
		Debug.Log("start UploadAllLogFiles" + logFileFolderPath);
		if (!Directory.Exists(logFileFolderPath))
		{
			Debug.Log("没有找到LogFileFolder:" + logFileFolderPath);
			return null;
		}
		List<FileInfo> list = new List<FileInfo>();
		string[] files = Directory.GetFiles(logFileFolderPath);
		foreach (string text in files)
		{
			string extension = Path.GetExtension(text);
			if (extension.Equals("log") || extension.Equals(".log"))
			{
				list.Add(new FileInfo(text));
			}
		}
		return await UploadLogFiles(url, list, token);
	}

	public static async Task<string> UploadSpecifiedLogFiles(string url, DateTime beginDateTimeUtc, DateTime endDateTimeUtc, string token = null)
	{
		string logFileFolderPath = XSingleton<CSnapLogInstance>.Instance.LogFileFolderPath;
		if (!Directory.Exists(logFileFolderPath))
		{
			Debug.Log("没有找到LogFileFolder:" + logFileFolderPath);
			return null;
		}
		List<FileInfo> list = new List<FileInfo>();
		string[] files = Directory.GetFiles(logFileFolderPath);
		foreach (string fileName in files)
		{
			FileInfo fileInfo = new FileInfo(fileName);
			if (fileInfo.CreationTimeUtc >= beginDateTimeUtc && fileInfo.CreationTimeUtc <= endDateTimeUtc)
			{
				list.Add(new FileInfo(fileName));
			}
		}
		return await UploadLogFiles(url, list, token);
	}

	private static async Task<string> UploadLogFiles(string url, List<FileInfo> logFileInfos, string token = null)
	{
		_ = 2;
		try
		{
			string zipFilePath = XSingleton<CSnapLogInstance>.Instance.LogFileFolderPath + "/temp_log_package.zip";
			if (File.Exists(zipFilePath))
			{
				File.Delete(zipFilePath);
			}
			FileStream baseOutputStream = File.Open(zipFilePath, FileMode.CreateNew);
			ZipOutputStream zipStream = new ZipOutputStream(baseOutputStream);
			zipStream.SetLevel(9);
			Crc32 crc = new Crc32();
			foreach (FileInfo logFileInfo in logFileInfos)
			{
				try
				{
					FileStream fileStream = new FileStream(logFileInfo.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
					fileStream.Flush(flushToDisk: true);
					byte[] buffer = new byte[fileStream.Length];
					fileStream.Read(buffer, 0, buffer.Length);
					ZipEntry zipEntry = new ZipEntry(Path.GetFileName(logFileInfo.Name))
					{
						DateTime = logFileInfo.LastWriteTime,
						Size = fileStream.Length
					};
					fileStream.Close();
					crc.Reset();
					crc.Update(buffer);
					zipEntry.Crc = crc.Value;
					await zipStream.PutNextEntryAsync(zipEntry);
					zipStream.Write(buffer, 0, buffer.Length);
				}
				catch (Exception ex)
				{
					Debug.LogError(logFileInfo.FullName + " 压缩失败, " + ex.Message);
				}
			}
			zipStream.Finish();
			zipStream.Close();
			long num = (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
			int num2 = PlayerPrefs.GetInt("CurrentRoleId", 0);
			string newValue = $"{num2}_{num}";
			string text = zipFilePath.Replace("temp_log_package", newValue);
			File.Move(zipFilePath, text);
			using HttpClient httpClient = new HttpClient();
			using MultipartFormDataContent form = new MultipartFormDataContent();
			using FileStream fileStream2 = File.OpenRead(text);
			if (!string.IsNullOrEmpty(token))
			{
				httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
			}
			StreamContent content = new StreamContent(fileStream2);
			string fileName = Path.GetFileName(text);
			form.Add(content, "file", fileName);
			HttpResponseMessage httpResponseMessage = await httpClient.PostAsync(url, form);
			httpResponseMessage.EnsureSuccessStatusCode();
			string text2 = await httpResponseMessage.Content.ReadAsStringAsync();
			Debug.Log("File upload successfully! file name:" + fileName);
			Debug.Log("Response: " + text2);
			return fileName;
		}
		catch (Exception ex2)
		{
			Debug.LogError("File upload error! " + ex2.Message);
			throw;
		}
	}
}
