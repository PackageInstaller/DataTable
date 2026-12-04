using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace CSnap.Gameplay;

public class CSnapConfig
{
	private readonly Dictionary<string, Dictionary<string, string>> _sections = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

	public void Load(string filePath)
	{
		if (!File.Exists(filePath))
		{
			Debug.LogError("[CSnapConfig]:INI file not found: " + filePath);
		}
		else
		{
			LoadFromString(File.ReadAllText(filePath));
		}
	}

	public void LoadFromString(string iniString)
	{
		_sections.Clear();
		string text = null;
		string[] array = iniString.Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
		Regex regex = new Regex("^\\s*\\[\\s*([^\\]]+)\\s*\\]\\s*$");
		Regex regex2 = new Regex("^\\s*([^=]+?)\\s*=\\s*(.*?)\\s*$");
		Regex regex3 = new Regex("^\\s*[;#]");
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string text2 = array2[i].Trim();
			if (string.IsNullOrEmpty(text2) || regex3.IsMatch(text2))
			{
				continue;
			}
			Match match = regex.Match(text2);
			if (match.Success)
			{
				text = match.Groups.get_Item(1).Value.Trim();
				if (!_sections.ContainsKey(text))
				{
					_sections.set_Item(text, new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));
				}
			}
			else if (text != null)
			{
				Match match2 = regex2.Match(text2);
				if (match2.Success)
				{
					string key = match2.Groups.get_Item(1).Value.Trim();
					string value = match2.Groups.get_Item(2).Value.Trim();
					_sections.get_Item(text).set_Item(key, value);
				}
			}
		}
	}

	public string GetValue(string section, string key, string defaultValue = null)
	{
		if (_sections.TryGetValue(section, out var value) && value.TryGetValue(key, out var value2))
		{
			return value2;
		}
		return defaultValue;
	}

	public int GetInt(string section, string key, int defaultValue = 0)
	{
		if (!int.TryParse(GetValue(section, key), out var result))
		{
			return defaultValue;
		}
		return result;
	}

	public bool GetBool(string section, string key, bool defaultValue = false)
	{
		string value = GetValue(section, key);
		if (value == null)
		{
			return defaultValue;
		}
		switch (value.ToLowerInvariant())
		{
		case "true":
		case "1":
		case "yes":
		case "on":
			return true;
		case "false":
		case "0":
		case "no":
		case "off":
			return false;
		default:
			return defaultValue;
		}
	}

	public float GetFloat(string section, string key, float defaultValue = 0f)
	{
		if (!float.TryParse(GetValue(section, key), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			return defaultValue;
		}
		return result;
	}

	public string[] GetStringArray(string section, string key, char separator = ',', string[] defaultValue = null)
	{
		string value = GetValue(section, key);
		if (value == null)
		{
			return defaultValue ?? Array.Empty<string>();
		}
		return value.Split(separator);
	}
}
