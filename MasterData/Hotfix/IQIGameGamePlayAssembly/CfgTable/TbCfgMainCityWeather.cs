using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgMainCityWeather
{
	private readonly Dictionary<int, CfgMainCityWeather> _dataMap;

	private readonly List<CfgMainCityWeather> _dataList;

	public IReadOnlyDictionary<int, CfgMainCityWeather> DataMap => _dataMap;

	public IReadOnlyList<CfgMainCityWeather> DataList => _dataList;

	public static string TableFileName { get; } = "maincityweather";

	public TbCfgMainCityWeather(ByteBuf _buf)
	{
		_TbCommonMainCityWeather commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonMainCityWeather(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgMainCityWeather>(num * 3 / 2);
		_dataList = new List<CfgMainCityWeather>(num);
		for (int i = 0; i < num; i++)
		{
			CfgMainCityWeather cfgMainCityWeather = CfgMainCityWeather.DeserializeCfgMainCityWeather(_buf, commonData);
			_dataList.Add(cfgMainCityWeather);
			_dataMap.Add(cfgMainCityWeather.Id, cfgMainCityWeather);
		}
	}

	public CfgMainCityWeather Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgMainCityWeather] config not found,id:" + key);
		return null;
	}

	public CfgMainCityWeather GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgMainCityWeather LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgMainCityWeather(loadFunc(TableFileName));
	}
}
