using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSmallTheater
{
	private readonly Dictionary<int, CfgSmallTheater> _dataMap;

	private readonly List<CfgSmallTheater> _dataList;

	public IReadOnlyDictionary<int, CfgSmallTheater> DataMap => _dataMap;

	public IReadOnlyList<CfgSmallTheater> DataList => _dataList;

	public static string TableFileName { get; } = "smalltheater";

	public TbCfgSmallTheater(ByteBuf _buf)
	{
		_TbCommonSmallTheater commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSmallTheater(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSmallTheater>(num * 3 / 2);
		_dataList = new List<CfgSmallTheater>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSmallTheater cfgSmallTheater = CfgSmallTheater.DeserializeCfgSmallTheater(_buf, commonData);
			_dataList.Add(cfgSmallTheater);
			_dataMap.Add(cfgSmallTheater.Id, cfgSmallTheater);
		}
	}

	public CfgSmallTheater Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSmallTheater] config not found,id:" + key);
		return null;
	}

	public CfgSmallTheater GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSmallTheater LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSmallTheater(loadFunc(TableFileName));
	}
}
