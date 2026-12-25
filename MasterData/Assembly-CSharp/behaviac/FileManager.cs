using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace behaviac;

public class FileManager
{
	private static FileManager _0024Hb;

	public static FileManager Instance
	{
		get
		{
			if (_0024Hb == null)
			{
				_0024Hb = new FileManager();
			}
			return _0024Hb;
		}
	}

	public FileManager()
	{
		_0024Hb = this;
	}

	public virtual byte[] _0024Ezc(string p1, string p2)
	{
		try
		{
			if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXEditor)
			{
				if (p2 == ".bson")
				{
					p2 += ".bytes";
				}
				p1 += p2;
				return File.ReadAllBytes(p1);
			}
			if (p2 == ".bson")
			{
				p1 += p2;
			}
			int num = p1.IndexOf("Resources");
			if (num != -1)
			{
				num += 10;
				TextAsset textAsset = Resources.Load(p1.Substring(num)) as TextAsset;
				if (textAsset == null)
				{
					Debug._0024tC($"FileManager::FileOpen failed:'{p1}' not loaded");
					return null;
				}
				return textAsset.bytes;
			}
			Debug._0024tC($"FileManager::FileOpen failed:'{p1}' should be in /Resources");
		}
		catch (Exception ex)
		{
			Debug._0024tC($"FileManager::FileOpen exception:'{p1}'" + ex.Message + ex.StackTrace);
		}
		return null;
	}

	public virtual void _0024fzc(string p1, string p2, byte[] p3)
	{
	}

	public virtual List<byte[]> _0024Fzc(string p1, string p2)
	{
		List<byte[]> list = new List<byte[]>();
		try
		{
			if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXEditor)
			{
				string searchPattern = ((p2 == ".bson") ? "*.bson.bytes" : "*.xml");
				string[] files = Directory.GetFiles(p1, searchPattern, SearchOption.TopDirectoryOnly);
				foreach (string p3 in files)
				{
					byte[] item = _0024Ezc(p3, "");
					list.Add(item);
				}
				return list;
			}
			int num = p1.IndexOf("Resources");
			if (num != -1)
			{
				TextAsset[] array = Resources.LoadAll<TextAsset>(p1.Substring(num + 10));
				foreach (TextAsset textAsset in array)
				{
					if (!string.IsNullOrEmpty(textAsset.name))
					{
						bool flag = textAsset.name.IndexOf(".bson") > -1;
						bool flag2 = p2 == ".bson";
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
		catch (Exception ex)
		{
			Debug._0024tC($"FileManager::DirOpen exception:'{p1}'" + ex.Message + ex.StackTrace);
		}
		return null;
	}

	public virtual bool _0024gzc(string p1, string p2)
	{
		return File.Exists(p1 + p2);
	}
}
