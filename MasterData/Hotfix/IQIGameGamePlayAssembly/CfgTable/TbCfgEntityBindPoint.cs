using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgEntityBindPoint
{
	private readonly Dictionary<int, CfgEntityBindPoint> _dataMap;

	private readonly List<CfgEntityBindPoint> _dataList;

	public IReadOnlyDictionary<int, CfgEntityBindPoint> DataMap => _dataMap;

	public IReadOnlyList<CfgEntityBindPoint> DataList => _dataList;

	public static string TableFileName { get; } = "entitybindpoint";

	public TbCfgEntityBindPoint(ByteBuf _buf)
	{
		_TbCommonEntityBindPoint commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonEntityBindPoint(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgEntityBindPoint>(num * 3 / 2);
		_dataList = new List<CfgEntityBindPoint>(num);
		for (int i = 0; i < num; i++)
		{
			CfgEntityBindPoint cfgEntityBindPoint = CfgEntityBindPoint.DeserializeCfgEntityBindPoint(_buf, commonData);
			_dataList.Add(cfgEntityBindPoint);
			_dataMap.Add(cfgEntityBindPoint.Id, cfgEntityBindPoint);
		}
	}

	public CfgEntityBindPoint Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgEntityBindPoint] config not found,id:" + key);
		return null;
	}

	public CfgEntityBindPoint GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgEntityBindPoint LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgEntityBindPoint(loadFunc(TableFileName));
	}
}
