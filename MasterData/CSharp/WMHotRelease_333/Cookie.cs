using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class Cookie
{
	private static string _publicId = null;

	private static string _privateId = null;

	private static Dictionary<string, Dictionary<string, string>> _allCookies = new Dictionary<string, Dictionary<string, string>>();

	private static StringBuilder _sb = new StringBuilder();

	private static bool _isModified = false;

	public static void Clear()
	{
		_publicId = null;
		_privateId = null;
		_allCookies.Clear();
		_allCookies = null;
		PlayerPrefs.DeleteAll();
		PlayerPrefs.Save();
		InitCookiesPublic();
	}

	public static void InitCookiesPublic()
	{
		InitCookies(isPublic: true);
	}

	public static void InitCookiesPrivate(string privateId)
	{
		_privateId = privateId;
		InitCookies(isPublic: false);
	}

	private static void InitCookies(bool isPublic)
	{
		_isModified = true;
		string text = ((!isPublic) ? GetPrivateId() : GetPublicId());
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError("error! cookieId：" + text);
			return;
		}
		if (!_allCookies.ContainsKey(text))
		{
			_allCookies.set_Item(text, new Dictionary<string, string>());
		}
		string text2 = PlayerPrefs.GetString(text + "#indexs", string.Empty);
		string[] array = text2.Split(',');
		foreach (string text3 in array)
		{
			if (!string.IsNullOrEmpty(text3))
			{
				_allCookies.get_Item(text).set_Item(text3, PlayerPrefs.GetString(text + "#" + text3, string.Empty));
			}
		}
	}

	private static void SaveKey(bool isPublic, string key, string value)
	{
		try
		{
			string text = ((!isPublic) ? GetPrivateId() : GetPublicId());
			if (string.IsNullOrEmpty(text))
			{
				Debug.LogError("error! cookieId：" + text);
				return;
			}
			if (!_allCookies.ContainsKey(text))
			{
				_allCookies.set_Item(text, new Dictionary<string, string>());
			}
			if (_allCookies.get_Item(text).ContainsKey(key) && _allCookies.get_Item(text).get_Item(key) == value)
			{
				return;
			}
			_isModified = true;
			_allCookies.get_Item(text).set_Item(key, value);
			foreach (KeyValuePair<string, string> item in _allCookies.get_Item(text))
			{
				string key2 = item.Key;
				_sb.Append(key2);
				if (key2 != string.Empty)
				{
					_sb.Append(",");
				}
			}
			PlayerPrefs.SetString(text + "#" + key, value);
			PlayerPrefs.SetString(text + "#indexs", _sb.ToString());
			PlayerPrefs.Save();
			_sb.Clear();
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
			PlayerPrefs.DeleteAll();
			PlayerPrefs.Save();
		}
	}

	private static string GetValue(bool isPublic, string k)
	{
		try
		{
			string cookieId = GetCookieId(isPublic);
			if (string.IsNullOrEmpty(cookieId))
			{
				return string.Empty;
			}
			string result = string.Empty;
			if (_allCookies.ContainsKey(cookieId) && _allCookies.get_Item(cookieId).ContainsKey(k))
			{
				result = _allCookies.get_Item(cookieId).get_Item(k);
			}
			return result;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
			PlayerPrefs.DeleteAll();
			PlayerPrefs.Save();
			return string.Empty;
		}
	}

	private static string GetCookieId(bool isPublic)
	{
		string text = ((!isPublic) ? GetPrivateId() : GetPublicId());
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError("error! cookieId：" + text);
			return null;
		}
		if (!_allCookies.ContainsKey(text))
		{
			Debug.LogError("cookie还未初始化！isPublic:" + isPublic + ", cookieId:" + text);
			return null;
		}
		return text;
	}

	public static void SetPrivate(string k, string v)
	{
		SaveKey(isPublic: false, k, v);
	}

	public static void SetPublic(string k, string v)
	{
		SaveKey(isPublic: true, k, v);
	}

	public static bool ExistPrivate(string k)
	{
		string cookieId = GetCookieId(isPublic: false);
		if (string.IsNullOrEmpty(cookieId))
		{
			return false;
		}
		return _allCookies.ContainsKey(cookieId) && _allCookies.get_Item(cookieId).ContainsKey(k);
	}

	public static bool ExistPublic(string k)
	{
		string cookieId = GetCookieId(isPublic: true);
		if (string.IsNullOrEmpty(cookieId))
		{
			return false;
		}
		return _allCookies.ContainsKey(cookieId) && _allCookies.get_Item(cookieId).ContainsKey(k);
	}

	public static string GetPrivate(string k, string defaultIfNull = null)
	{
		if (!ExistPrivate(k))
		{
			return defaultIfNull;
		}
		return GetValue(isPublic: false, k);
	}

	public static string GetPublic(string k, string defaultIfNull = null)
	{
		if (!ExistPublic(k))
		{
			return defaultIfNull;
		}
		return GetValue(isPublic: true, k);
	}

	public static Dictionary<string, Dictionary<string, string>> GetAll()
	{
		return _allCookies;
	}

	public static bool JudgeModified()
	{
		bool isModified = _isModified;
		_isModified = false;
		return isModified;
	}

	private static string GetPrivateId()
	{
		if (string.IsNullOrEmpty(_privateId))
		{
			Debug.LogError("err! 还没有设置uid!");
		}
		return _privateId;
	}

	private static string GetPublicId()
	{
		if (_publicId == null)
		{
			if (WMUtilPlatform.IsEditor)
			{
				_publicId = WMUtils.GetProjectKey();
			}
			else
			{
				_publicId = "common";
			}
		}
		return _publicId;
	}
}
