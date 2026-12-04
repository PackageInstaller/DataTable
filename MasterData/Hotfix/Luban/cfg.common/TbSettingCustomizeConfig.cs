using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbSettingCustomizeConfig : BaseTable
{
	private readonly Dictionary<string, SettingCustomizeConfig> _dataMap;

	private readonly List<SettingCustomizeConfig> _dataList;

	public Dictionary<string, SettingCustomizeConfig> DataMap => _dataMap;

	public List<SettingCustomizeConfig> DataList => _dataList;

	public SettingCustomizeConfig this[string key] => _dataMap[key];

	public TbSettingCustomizeConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<string, SettingCustomizeConfig>();
		_dataList = new List<SettingCustomizeConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			SettingCustomizeConfig settingCustomizeConfig = SettingCustomizeConfig.DeserializeSettingCustomizeConfig(_buf);
			_dataList.Add(settingCustomizeConfig);
			_dataMap.Add(settingCustomizeConfig.UIControlType, settingCustomizeConfig);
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

	public SettingCustomizeConfig GetOrDefault(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public SettingCustomizeConfig Get(string key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (SettingCustomizeConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
