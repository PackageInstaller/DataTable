using System.Collections.Generic;
using UnityEngine;

public class ConfigSystem
{
	private static ConfigSystem _instance;

	private Dictionary<string, string> _dicConfig;

	public static ConfigSystem GetInstance()
	{
		if (_instance == null)
		{
			_instance = new ConfigSystem();
		}
		return _instance;
	}

	public static void Reset()
	{
		if (_instance != null)
		{
			_instance._dicConfig.Clear();
			_instance = null;
		}
	}

	public void InitConfig(Dictionary<string, string> config)
	{
		_dicConfig = config;
	}

	public string GetValueByKey(string key)
	{
		if (_dicConfig == null)
		{
			Debug.LogError("错误：配置表不存在！");
			return null;
		}
		if (!_dicConfig.ContainsKey(key))
		{
			Debug.LogError("config表中没有此key:" + key);
			return null;
		}
		return _dicConfig.get_Item(key).ToString();
	}

	public bool IsOpenTestButton()
	{
		return GetInstance().GetValueByKey("isOpenTestButton") == "1";
	}
}
