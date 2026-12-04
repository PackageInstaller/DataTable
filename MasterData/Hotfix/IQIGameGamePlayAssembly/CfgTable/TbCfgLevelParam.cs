using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLevelParam
{
	private readonly Dictionary<int, CfgLevelParam> _dataMap;

	private readonly List<CfgLevelParam> _dataList;

	public IReadOnlyDictionary<int, CfgLevelParam> DataMap => _dataMap;

	public IReadOnlyList<CfgLevelParam> DataList => _dataList;

	public static string TableFileName { get; } = "levelparam";

	public TbCfgLevelParam(ByteBuf _buf)
	{
		_TbCommonLevelParam commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLevelParam(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLevelParam>(num * 3 / 2);
		_dataList = new List<CfgLevelParam>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLevelParam cfgLevelParam = CfgLevelParam.DeserializeCfgLevelParam(_buf, commonData);
			_dataList.Add(cfgLevelParam);
			_dataMap.Add(cfgLevelParam.Id, cfgLevelParam);
		}
	}

	public CfgLevelParam Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLevelParam] config not found,id:" + key);
		return null;
	}

	public CfgLevelParam GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLevelParam LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLevelParam(loadFunc(TableFileName));
	}
}
