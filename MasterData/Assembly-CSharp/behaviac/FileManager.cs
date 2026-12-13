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

	public virtual byte[] _0024Jyc(string _1, string _1)
	{
		try
		{
			if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXEditor)
			{
				if (_1 == ".bson")
				{
					_1 += ".bytes";
				}
				_1 += _1;
				return File.ReadAllBytes(_1);
			}
			if (_1 == ".bson")
			{
				_1 += _1;
			}
			int num = _1.IndexOf("Resources");
			if (num != -1)
			{
				num += 10;
				TextAsset textAsset = Resources.Load(_1.Substring(num)) as TextAsset;
				if (textAsset == null)
				{
					Debug._0024tC($"FileManager::FileOpen failed:'{_1}' not loaded");
					return null;
				}
				return textAsset.bytes;
			}
			Debug._0024tC($"FileManager::FileOpen failed:'{_1}' should be in /Resources");
		}
		catch (Exception ex)
		{
			Debug._0024tC($"FileManager::FileOpen exception:'{_1}'" + ex.Message + ex.StackTrace);
		}
		return null;
	}

	public virtual void _0024kyc(string _1, string _1, byte[] _1)
	{
	}

	public virtual List<byte[]> _0024Kyc(string _1, string _1)
	{
		List<byte[]> list = new List<byte[]>();
		try
		{
			if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXEditor)
			{
				string searchPattern = ((_1 == ".bson") ? "*.bson.bytes" : "*.xml");
				string[] files = Directory.GetFiles(_1, searchPattern, SearchOption.TopDirectoryOnly);
				foreach (string text in files)
				{
					byte[] item = _0024Jyc(text, "");
					list.Add(item);
				}
				return list;
			}
			int num = _1.IndexOf("Resources");
			if (num != -1)
			{
				TextAsset[] array = Resources.LoadAll<TextAsset>(_1.Substring(num + 10));
				foreach (TextAsset textAsset in array)
				{
					if (!string.IsNullOrEmpty(textAsset.name))
					{
						bool flag = textAsset.name.IndexOf(".bson") > -1;
						bool flag2 = _1 == ".bson";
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
			Debug._0024tC($"FileManager::DirOpen exception:'{_1}'" + ex.Message + ex.StackTrace);
		}
		return null;
	}

	public virtual bool _0024lyc(string _1, string _1)
	{
		return File.Exists(_1 + _1);
	}
}
