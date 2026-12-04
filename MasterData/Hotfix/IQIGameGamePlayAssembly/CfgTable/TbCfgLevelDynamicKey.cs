using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLevelDynamicKey
{
	private readonly Dictionary<int, CfgLevelDynamicKey> _dataMap;

	private readonly List<CfgLevelDynamicKey> _dataList;

	public IReadOnlyDictionary<int, CfgLevelDynamicKey> DataMap => _dataMap;

	public IReadOnlyList<CfgLevelDynamicKey> DataList => _dataList;

	public static string TableFileName { get; } = "leveldynamickey";

	public TbCfgLevelDynamicKey(ByteBuf _buf)
	{
		_TbCommonLevelDynamicKey commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLevelDynamicKey(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLevelDynamicKey>(num * 3 / 2);
		_dataList = new List<CfgLevelDynamicKey>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLevelDynamicKey cfgLevelDynamicKey = CfgLevelDynamicKey.DeserializeCfgLevelDynamicKey(_buf, commonData);
			_dataList.Add(cfgLevelDynamicKey);
			_dataMap.Add(cfgLevelDynamicKey.Id, cfgLevelDynamicKey);
		}
	}

	public CfgLevelDynamicKey Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLevelDynamicKey] config not found,id:" + key);
		return null;
	}

	public CfgLevelDynamicKey GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLevelDynamicKey LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLevelDynamicKey(loadFunc(TableFileName));
	}
}
