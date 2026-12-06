using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace behaviac;

public class FileManager
{
	private static FileManager ms_instance;

	public static FileManager Instance
	{
		get
		{
			if (ms_instance == null)
			{
				ms_instance = new FileManager();
			}
			return ms_instance;
		}
	}

	public FileManager()
	{
		ms_instance = this;
	}

	public virtual byte[] FileOpen(string filePath, string ext)
	{
		try
		{
			if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXEditor)
			{
				if (ext == ".bson")
				{
					ext += ".bytes";
				}
				filePath += ext;
				return File.ReadAllBytes(filePath);
			}
			if (ext == ".bson")
			{
				filePath += ext;
			}
			int num = filePath.IndexOf("Resources");
			if (num != -1)
			{
				num += 10;
				TextAsset textAsset = Resources.Load(filePath.Substring(num)) as TextAsset;
				if (textAsset == null)
				{
					_ = $"FileManager::FileOpen failed:'{filePath}' not loaded";
					return null;
				}
				return textAsset.bytes;
			}
			_ = $"FileManager::FileOpen failed:'{filePath}' should be in /Resources";
		}
		catch (Exception)
		{
			_ = $"FileManager::FileOpen exception:'{filePath}'";
		}
		return null;
	}

	public virtual void FileClose(string filePath, string ext, byte[] pBuffer)
	{
	}

	public virtual List<byte[]> DirOpen(string szDir, string ext)
	{
		List<byte[]> list = new List<byte[]>();
		try
		{
			if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXEditor)
			{
				string searchPattern = ((ext == ".bson") ? "*.bson.bytes" : "*.xml");
				string[] files = Directory.GetFiles(szDir, searchPattern, SearchOption.TopDirectoryOnly);
				foreach (string filePath in files)
				{
					byte[] item = FileOpen(filePath, "");
					list.Add(item);
				}
				return list;
			}
			int num = szDir.IndexOf("Resources");
			if (num != -1)
			{
				TextAsset[] array = Resources.LoadAll<TextAsset>(szDir.Substring(num + 10));
				foreach (TextAsset textAsset in array)
				{
					if (!string.IsNullOrEmpty(textAsset.name))
					{
						bool flag = textAsset.name.IndexOf(".bson") > -1;
						bool flag2 = ext == ".bson";
						if ((flag & flag2) || (!flag && !flag2))
						{
							byte[] bytes = textAsset.bytes;
							list.Add(bytes);
						}
					}
				}
				return list;
			}
		}
		catch (Exception)
		{
			_ = $"FileManager::DirOpen exception:'{szDir}'";
		}
		return null;
	}

	public virtual bool FileExist(string filePath, string ext)
	{
		return File.Exists(filePath + ext);
	}
}
