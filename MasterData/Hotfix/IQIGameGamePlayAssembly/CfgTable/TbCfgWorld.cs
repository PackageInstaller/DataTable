using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgWorld
{
	private readonly Dictionary<int, CfgWorld> _dataMap;

	private readonly List<CfgWorld> _dataList;

	public IReadOnlyDictionary<int, CfgWorld> DataMap => _dataMap;

	public IReadOnlyList<CfgWorld> DataList => _dataList;

	public static string TableFileName { get; } = "world";

	public TbCfgWorld(ByteBuf _buf)
	{
		_TbCommonWorld commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonWorld(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgWorld>(num * 3 / 2);
		_dataList = new List<CfgWorld>(num);
		for (int i = 0; i < num; i++)
		{
			CfgWorld cfgWorld = CfgWorld.DeserializeCfgWorld(_buf, commonData);
			_dataList.Add(cfgWorld);
			_dataMap.Add(cfgWorld.Id, cfgWorld);
		}
	}

	public CfgWorld Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgWorld] config not found,id:" + key);
		return null;
	}

	public CfgWorld GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgWorld LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgWorld(loadFunc(TableFileName));
	}
}
