using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgRank
{
	private readonly Dictionary<int, CfgRank> _dataMap;

	private readonly List<CfgRank> _dataList;

	public IReadOnlyDictionary<int, CfgRank> DataMap => _dataMap;

	public IReadOnlyList<CfgRank> DataList => _dataList;

	public static string TableFileName { get; } = "rank";

	public TbCfgRank(ByteBuf _buf)
	{
		_TbCommonRank commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonRank(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgRank>(num * 3 / 2);
		_dataList = new List<CfgRank>(num);
		for (int i = 0; i < num; i++)
		{
			CfgRank cfgRank = CfgRank.DeserializeCfgRank(_buf, commonData);
			_dataList.Add(cfgRank);
			_dataMap.Add(cfgRank.Id, cfgRank);
		}
	}

	public CfgRank Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgRank] config not found,id:" + key);
		return null;
	}

	public CfgRank GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgRank LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgRank(loadFunc(TableFileName));
	}
}
