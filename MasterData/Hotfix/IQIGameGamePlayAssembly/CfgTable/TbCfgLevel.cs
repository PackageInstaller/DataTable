using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLevel
{
	private readonly Dictionary<int, CfgLevel> _dataMap;

	private readonly List<CfgLevel> _dataList;

	public IReadOnlyDictionary<int, CfgLevel> DataMap => _dataMap;

	public IReadOnlyList<CfgLevel> DataList => _dataList;

	public static string TableFileName { get; } = "level";

	public TbCfgLevel(ByteBuf _buf)
	{
		_TbCommonLevel commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLevel(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLevel>(num * 3 / 2);
		_dataList = new List<CfgLevel>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLevel cfgLevel = CfgLevel.DeserializeCfgLevel(_buf, commonData);
			_dataList.Add(cfgLevel);
			_dataMap.Add(cfgLevel.Id, cfgLevel);
		}
	}

	public CfgLevel Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLevel] config not found,id:" + key);
		return null;
	}

	public CfgLevel GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLevel LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLevel(loadFunc(TableFileName));
	}
}
