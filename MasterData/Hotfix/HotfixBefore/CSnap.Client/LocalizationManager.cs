using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using CSnap.Setting;
using Unity.Collections;
using UnityEngine;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class LocalizationManager : IDisposable
{
	private bool _inited;

	private NativeParallelHashMap<ulong, int> _indexMap;

	private Stream _readStream;

	private int _contentIndex;

	private byte[] _lengthBuffer = new byte[4];

	private byte[] _contentBuffer = new byte[1024];

	private char[] _charBuffer = new char[1024];

	private StringBuilder _stringBuilder = new StringBuilder(1024);

	private Encoding _encoding;

	private static LocalizationManager _instance;

	private bool _disposed;

	public static LocalizationManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LocalizationManager();
			}
			return _instance;
		}
	}

	public static string GetSystemSelectedLanguage()
	{
		string empty = string.Empty;
		switch (Application.systemLanguage)
		{
		case SystemLanguage.Belarusian:
		case SystemLanguage.Russian:
			empty = "ru";
			break;
		case SystemLanguage.Chinese:
		case SystemLanguage.ChineseSimplified:
		case SystemLanguage.ChineseTraditional:
			empty = "zh_cn";
			break;
		case SystemLanguage.Thai:
			empty = "thai";
			break;
		case SystemLanguage.Indonesian:
			empty = "indonesian";
			break;
		default:
			empty = "en";
			break;
		}
		if (!LanguageTypeEnum.languageList.Contains(empty))
		{
			empty = "en";
		}
		return empty;
	}

	public static SystemLanguage TransSelectedLanToSys(string selectLan)
	{
		return selectLan switch
		{
			"ru" => SystemLanguage.Russian, 
			"zh_cn" => SystemLanguage.Chinese, 
			"thai" => SystemLanguage.Thai, 
			"indonesian" => SystemLanguage.Indonesian, 
			_ => SystemLanguage.English, 
		};
	}

	public void Startup()
	{
		if (_inited)
		{
			return;
		}
		Debug.Log("=========LocalizationManager Startup========");
		if (RuntimeSetting<LocalizationSetting>.inst == null)
		{
			Debug.LogError("=========LocalizationManager LocalizationSetting.inst null========");
		}
		if (!PlayerPrefs.HasKey(RuntimeSetting<LocalizationSetting>.inst.languagePlayerPrefsName))
		{
			Debug.Log($"[LANGUAGE] NoPrefsLanguage CurSystemLanguage = {Application.systemLanguage}");
			string systemSelectedLanguage = GetSystemSelectedLanguage();
			if (!LanguageTypeEnum.languageList.Contains(systemSelectedLanguage))
			{
				RuntimeSetting<LocalizationSetting>.inst.languageSelectType = "en";
			}
			else
			{
				RuntimeSetting<LocalizationSetting>.inst.languageSelectType = systemSelectedLanguage;
			}
			Debug.Log("[LANGUAGE] Set Cur Language = " + RuntimeSetting<LocalizationSetting>.inst.languageSelectType);
		}
		else
		{
			int num = PlayerPrefs.GetInt(RuntimeSetting<LocalizationSetting>.inst.languagePlayerPrefsName);
			if (LanguageTypeEnum.languageList.Count > num)
			{
				RuntimeSetting<LocalizationSetting>.inst.languageSelectType = LanguageTypeEnum.languageList.get_Item(num);
			}
			else
			{
				RuntimeSetting<LocalizationSetting>.inst.languageSelectType = RuntimeSetting<LocalizationSetting>.inst.languageType;
			}
		}
		SetReadStream();
	}

	public void SwitchLanguage(string lan)
	{
		if (!(lan == RuntimeSetting<LocalizationSetting>.inst.languageSelectType) && LanguageTypeEnum.languageList.Contains(lan))
		{
			int value = LanguageTypeEnum.languageList.IndexOf(lan);
			PlayerPrefs.SetInt(RuntimeSetting<LocalizationSetting>.inst.languagePlayerPrefsName, value);
			RuntimeSetting<LocalizationSetting>.inst.languageSelectType = lan;
			if (_readStream != null)
			{
				_readStream.Close();
				_readStream.Dispose();
				_readStream = null;
			}
			if (_indexMap.IsCreated)
			{
				_indexMap.Dispose();
			}
			SetReadStream();
		}
	}

	private void ResetBuffers()
	{
		if (_stringBuilder != null)
		{
			_stringBuilder.Clear();
		}
		_charBuffer = new char[1024];
		_contentBuffer = new byte[1024];
	}

	private void ReleaseReadStream()
	{
		if (_readStream != null)
		{
			_readStream.Close();
			_readStream.Dispose();
			_readStream = null;
		}
		if (_indexMap.IsCreated)
		{
			_indexMap.Dispose();
		}
	}

	public void SetReadStream()
	{
		Debug.Log("[LANGUAGE] start SetReadStream");
		ReleaseReadStream();
		Debug.Log("[LANGUAGE] ReleaseReadStream");
		ResetBuffers();
		Debug.Log("[LANGUAGE] ResetBuffers");
		string text = Path.Combine(RuntimeSetting<LocalizationSetting>.inst.DynamicLanguagePath, RuntimeSetting<LocalizationSetting>.inst.languageSelectType + ".bytes");
		IUserAsset userAsset = AssetBundleManager.LoadAssetSync(text, typeof(TextAsset));
		if (userAsset.GetAssetObject<TextAsset>() == null)
		{
			text = Path.Combine(RuntimeSetting<LocalizationSetting>.inst.DynamicLanguagePath, "en.bytes");
			userAsset = AssetBundleManager.LoadAssetSync(text, typeof(TextAsset));
		}
		byte[] bytes = userAsset.GetAssetObject<TextAsset>().bytes;
		Debug.Log(text);
		Debug.Log("[LANGUAGE] bytes length=" + bytes.Length);
		if (_readStream != null)
		{
			_readStream.SetLength(0L);
		}
		_readStream = new MemoryStream(bytes);
		byte[] array = new byte[8];
		_readStream.Read(array, 0, 4);
		int capacity = BitConverter.ToInt32(array, 0);
		_readStream.Read(array, 0, 4);
		_contentIndex = BitConverter.ToInt32(array, 0) + 8;
		Debug.Log("[LANGUAGE] SetReadStream ------1--" + capacity);
		_indexMap = new NativeParallelHashMap<ulong, int>(capacity, Allocator.Persistent);
		Debug.Log("[LANGUAGE] SetReadStream ------2");
		while (_readStream.Position < _contentIndex)
		{
			_readStream.Read(array, 0, 8);
			ulong key = (ulong)BitConverter.ToInt64(array, 0);
			_readStream.Read(array, 0, 4);
			int item = BitConverter.ToInt32(array, 0);
			if (!_indexMap.IsCreated)
			{
				Debug.LogError("_indexMap 初始化失败");
				break;
			}
			if (!_indexMap.ContainsKey(key))
			{
				_indexMap.Add(key, item);
			}
			else
			{
				Debug.LogError("_indexMap.Add(id, index); exist" + key);
			}
		}
		Debug.Log("[LANGUAGE] SetReadStream ------3");
		_encoding = Encoding.UTF8;
		_inited = true;
		userAsset.Release();
	}

	public string PrintBytes(byte[] data)
	{
		if (data != null)
		{
			string text = "";
			foreach (byte b in data)
			{
				text = text + " " + b;
			}
			return text;
		}
		return "";
	}

	public void ShutDown()
	{
		Dispose(disposing: true);
	}

	public List<string> GetLanguageList()
	{
		return LanguageTypeEnum.languageChooseList.GetRange(0, LanguageTypeEnum.languageChooseList.Count);
	}

	public bool TryGetLanguage(ulong key, out string value)
	{
		if (!_indexMap.IsCreated)
		{
			value = "";
			return false;
		}
		if (_indexMap.TryGetValue(key, out var item))
		{
			item += _contentIndex;
			_readStream.Position = item;
			_readStream.Read(_lengthBuffer, 0, 4);
			int num = BitConverter.ToInt32(_lengthBuffer, 0);
			int num2 = _contentBuffer.Length;
			if (num > num2)
			{
				while (num2 < num)
				{
					num2 *= 2;
				}
				_contentBuffer = new byte[num2];
			}
			int num3 = _charBuffer.Length;
			if (num > num3)
			{
				while (num3 < num)
				{
					num3 *= 2;
				}
				_charBuffer = new char[num3];
			}
			_readStream.Position = item + 4;
			_readStream.Read(_contentBuffer, 0, num);
			int chars = _encoding.GetChars(_contentBuffer, 0, num, _charBuffer, 0);
			_stringBuilder.Clear();
			_stringBuilder.Append(_charBuffer, 0, chars);
			value = _stringBuilder.ToString();
			return true;
		}
		value = $"<color=#ff0000>error {key}</color>";
		return false;
	}

	public string GetLanguage(ulong key)
	{
		TryGetLanguage(key, out var value);
		return value;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		if (disposing)
		{
			if (_readStream != null)
			{
				_readStream.Close();
				_readStream.Dispose();
				_readStream = null;
			}
			if (_stringBuilder != null)
			{
				_stringBuilder.Clear();
			}
		}
		if (_indexMap.IsCreated)
		{
			_indexMap.Dispose();
		}
		_disposed = true;
		_inited = false;
	}

	~LocalizationManager()
	{
		Dispose(disposing: false);
	}
}
