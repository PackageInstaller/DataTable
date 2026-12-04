using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgFunctionType
{
	private readonly Dictionary<int, CfgFunctionType> _dataMap;

	private readonly List<CfgFunctionType> _dataList;

	public IReadOnlyDictionary<int, CfgFunctionType> DataMap => _dataMap;

	public IReadOnlyList<CfgFunctionType> DataList => _dataList;

	public static string TableFileName { get; } = "functiontype";

	public TbCfgFunctionType(ByteBuf _buf)
	{
		_TbCommonFunctionType commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonFunctionType(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgFunctionType>(num * 3 / 2);
		_dataList = new List<CfgFunctionType>(num);
		for (int i = 0; i < num; i++)
		{
			CfgFunctionType cfgFunctionType = CfgFunctionType.DeserializeCfgFunctionType(_buf, commonData);
			_dataList.Add(cfgFunctionType);
			_dataMap.Add(cfgFunctionType.Id, cfgFunctionType);
		}
	}

	public CfgFunctionType Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgFunctionType] config not found,id:" + key);
		return null;
	}

	public CfgFunctionType GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgFunctionType LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgFunctionType(loadFunc(TableFileName));
	}
}
