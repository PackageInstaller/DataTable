using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSettingDefaultConfig : BaseTable
{
	private readonly Dictionary<string, SettingDefaultConfig> _dataMap;

	private readonly List<SettingDefaultConfig> _dataList;

	public Dictionary<string, SettingDefaultConfig> DataMap => _dataMap;

	public List<SettingDefaultConfig> DataList => _dataList;

	public SettingDefaultConfig this[string key] => _dataMap[key];

	public TbSettingDefaultConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<string, SettingDefaultConfig>();
		_dataList = new List<SettingDefaultConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SettingDefaultConfig settingDefaultConfig = SettingDefaultConfig.DeserializeSettingDefaultConfig(_buf);
			_dataList.Add(settingDefaultConfig);
			_dataMap.Add(settingDefaultConfig.OptionName, settingDefaultConfig);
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

	public SettingDefaultConfig GetOrDefault(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SettingDefaultConfig Get(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SettingDefaultConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
