using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgErrorCode
{
	private readonly Dictionary<int, CfgErrorCode> _dataMap;

	private readonly List<CfgErrorCode> _dataList;

	public IReadOnlyDictionary<int, CfgErrorCode> DataMap => _dataMap;

	public IReadOnlyList<CfgErrorCode> DataList => _dataList;

	public static string TableFileName { get; } = "errorcode";

	public TbCfgErrorCode(ByteBuf _buf)
	{
		_TbCommonErrorCode commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonErrorCode(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgErrorCode>(num * 3 / 2);
		_dataList = new List<CfgErrorCode>(num);
		for (int i = 0; i < num; i++)
		{
			CfgErrorCode cfgErrorCode = CfgErrorCode.DeserializeCfgErrorCode(_buf, commonData);
			_dataList.Add(cfgErrorCode);
			_dataMap.Add(cfgErrorCode.Id, cfgErrorCode);
		}
	}

	public CfgErrorCode Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgErrorCode] config not found,id:" + key);
		return null;
	}

	public CfgErrorCode GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgErrorCode LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgErrorCode(loadFunc(TableFileName));
	}
}
