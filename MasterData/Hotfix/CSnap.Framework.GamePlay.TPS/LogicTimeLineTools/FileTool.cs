using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using UnityEngine;

namespace LogicTimeLineTools;

public static class FileTool
{
	public static void OpenDir(string path, bool isAssetPath = false)
	{
	}

	public static string CheckUpperDir(string path)
	{
		if (Directory.Exists(path))
		{
			return path;
		}
		path = path.Substring(0, path.LastIndexOf("/") + 1);
		return path;
	}

	public static void CheckDirOrCreat(string checkDir)
	{
		if (checkDir != null && !Directory.Exists(checkDir))
		{
			Directory.CreateDirectory(checkDir);
		}
	}

	public static void WriteToFile(byte[] by, string filePath, string checkDir = null)
	{
		if (checkDir != null && !Directory.Exists(checkDir))
		{
			Directory.CreateDirectory(checkDir);
		}
		File.WriteAllBytes(filePath, by);
	}

	public static void WriteToFile(string str, string filePath)
	{
		using StreamWriter streamWriter = new StreamWriter(filePath, append: false, Encoding.UTF8);
		streamWriter.Write(str);
		streamWriter.Close();
	}

	public static void WriteToFile(List<string> strList, string filePath)
	{
		string tempFileName = Path.GetTempFileName();
		using (StreamWriter streamWriter = new StreamWriter(tempFileName))
		{
			foreach (string str in strList)
			{
				streamWriter.WriteLine(str);
			}
		}
		File.Copy(tempFileName, filePath, overwrite: true);
		if (File.Exists(tempFileName))
		{
			File.Delete(tempFileName);
		}
	}

	public static byte[] ReadByte(string filePath)
	{
		return File.ReadAllBytes(filePath);
	}

	public static List<string> ReadFileLines(string filePath)
	{
		List<string> list = new List<string>();
		try
		{
			using StreamReader streamReader = new StreamReader(filePath);
			while (!streamReader.EndOfStream)
			{
				list.Add(streamReader.ReadLine());
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	public static string ReadFileString(string filePath)
	{
		StreamReader streamReader = null;
		try
		{
			streamReader = File.OpenText(filePath);
		}
		catch (Exception)
		{
			return "";
		}
		return streamReader.ReadToEnd();
	}

	public static string ReadFileWebUrl(string url)
	{
		byte[] bytes = new WebClient().DownloadData(new Uri(url));
		return Encoding.UTF8.GetString(bytes);
	}

	public static string DownloadUrlText(string url, string localfilePath)
	{
		string text = ReadFileWebUrl(url);
		WriteToFile(text, localfilePath);
		return text;
	}

	public static bool IsFileExist(string path)
	{
		return File.Exists(path);
	}

	public static void DeleteDirectory(string path)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		if (directoryInfo.Exists)
		{
			directoryInfo.Delete(recursive: true);
		}
	}

	public static Texture2D LoadTexture(string path, int w = 180, int h = 180)
	{
		if (!IsFileExist(path))
		{
			return null;
		}
		FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
		fileStream.Seek(0L, SeekOrigin.Begin);
		byte[] array = new byte[fileStream.Length];
		fileStream.Read(array, 0, (int)fileStream.Length);
		fileStream.Close();
		fileStream.Dispose();
		Texture2D texture2D = new Texture2D(w, h);
		texture2D.LoadImage(array);
		return texture2D;
	}
}
