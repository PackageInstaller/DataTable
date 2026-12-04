using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgUniAnimResource
{
	private readonly Dictionary<int, CfgUniAnimResource> _dataMap;

	private readonly List<CfgUniAnimResource> _dataList;

	public IReadOnlyDictionary<int, CfgUniAnimResource> DataMap => _dataMap;

	public IReadOnlyList<CfgUniAnimResource> DataList => _dataList;

	public static string TableFileName { get; } = "unianimresource";

	public TbCfgUniAnimResource(ByteBuf _buf)
	{
		_TbCommonUniAnimResource commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonUniAnimResource(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgUniAnimResource>(num * 3 / 2);
		_dataList = new List<CfgUniAnimResource>(num);
		for (int i = 0; i < num; i++)
		{
			CfgUniAnimResource cfgUniAnimResource = CfgUniAnimResource.DeserializeCfgUniAnimResource(_buf, commonData);
			_dataList.Add(cfgUniAnimResource);
			_dataMap.Add(cfgUniAnimResource.Id, cfgUniAnimResource);
		}
	}

	public CfgUniAnimResource Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgUniAnimResource] config not found,id:" + key);
		return null;
	}

	public CfgUniAnimResource GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgUniAnimResource LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgUniAnimResource(loadFunc(TableFileName));
	}
}
