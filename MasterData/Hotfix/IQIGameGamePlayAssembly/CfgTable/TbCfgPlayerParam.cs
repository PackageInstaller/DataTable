using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPlayerParam
{
	private readonly Dictionary<int, CfgPlayerParam> _dataMap;

	private readonly List<CfgPlayerParam> _dataList;

	public IReadOnlyDictionary<int, CfgPlayerParam> DataMap => _dataMap;

	public IReadOnlyList<CfgPlayerParam> DataList => _dataList;

	public static string TableFileName { get; } = "playerparam";

	public TbCfgPlayerParam(ByteBuf _buf)
	{
		_TbCommonPlayerParam commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPlayerParam(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPlayerParam>(num * 3 / 2);
		_dataList = new List<CfgPlayerParam>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPlayerParam cfgPlayerParam = CfgPlayerParam.DeserializeCfgPlayerParam(_buf, commonData);
			_dataList.Add(cfgPlayerParam);
			_dataMap.Add(cfgPlayerParam.Id, cfgPlayerParam);
		}
	}

	public CfgPlayerParam Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPlayerParam] config not found,id:" + key);
		return null;
	}

	public CfgPlayerParam GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPlayerParam LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPlayerParam(loadFunc(TableFileName));
	}
}
