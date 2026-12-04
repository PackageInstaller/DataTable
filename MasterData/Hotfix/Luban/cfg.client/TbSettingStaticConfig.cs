using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbSettingStaticConfig : BaseTable
{
	private readonly Dictionary<string, SettingStaticConfig> _dataMap;

	private readonly List<SettingStaticConfig> _dataList;

	public Dictionary<string, SettingStaticConfig> DataMap => _dataMap;

	public List<SettingStaticConfig> DataList => _dataList;

	public SettingStaticConfig this[string key] => _dataMap[key];

	public TbSettingStaticConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<string, SettingStaticConfig>();
		_dataList = new List<SettingStaticConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SettingStaticConfig settingStaticConfig = SettingStaticConfig.DeserializeSettingStaticConfig(_buf);
			_dataList.Add(settingStaticConfig);
			_dataMap.Add(settingStaticConfig.Key, settingStaticConfig);
		}
	}

	public void Release()
	{
		if (_dataMap != null)
		{
			_dataMap.Clear();
		}
		if (_dataList != null)
		{
			_dataList.Clear();
		}
	}

	public SettingStaticConfig GetOrDefault(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SettingStaticConfig Get(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SettingStaticConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
