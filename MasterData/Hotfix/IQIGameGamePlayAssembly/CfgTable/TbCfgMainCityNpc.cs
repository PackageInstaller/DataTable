using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgMainCityNpc
{
	private readonly Dictionary<int, CfgMainCityNpc> _dataMap;

	private readonly List<CfgMainCityNpc> _dataList;

	public IReadOnlyDictionary<int, CfgMainCityNpc> DataMap => _dataMap;

	public IReadOnlyList<CfgMainCityNpc> DataList => _dataList;

	public static string TableFileName { get; } = "maincitynpc";

	public TbCfgMainCityNpc(ByteBuf _buf)
	{
		_TbCommonMainCityNpc commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonMainCityNpc(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgMainCityNpc>(num * 3 / 2);
		_dataList = new List<CfgMainCityNpc>(num);
		for (int i = 0; i < num; i++)
		{
			CfgMainCityNpc cfgMainCityNpc = CfgMainCityNpc.DeserializeCfgMainCityNpc(_buf, commonData);
			_dataList.Add(cfgMainCityNpc);
			_dataMap.Add(cfgMainCityNpc.Id, cfgMainCityNpc);
		}
	}

	public CfgMainCityNpc Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgMainCityNpc] config not found,id:" + key);
		return null;
	}

	public CfgMainCityNpc GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgMainCityNpc LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgMainCityNpc(loadFunc(TableFileName));
	}
}
