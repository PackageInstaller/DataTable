using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgResource
{
	private readonly Dictionary<int, CfgResource> _dataMap;

	private readonly List<CfgResource> _dataList;

	public IReadOnlyDictionary<int, CfgResource> DataMap => _dataMap;

	public IReadOnlyList<CfgResource> DataList => _dataList;

	public static string TableFileName { get; } = "resource";

	public TbCfgResource(ByteBuf _buf)
	{
		_TbCommonResource commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonResource(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgResource>(num * 3 / 2);
		_dataList = new List<CfgResource>(num);
		for (int i = 0; i < num; i++)
		{
			CfgResource cfgResource = CfgResource.DeserializeCfgResource(_buf, commonData);
			_dataList.Add(cfgResource);
			_dataMap.Add(cfgResource.Id, cfgResource);
		}
	}

	public CfgResource Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgResource] config not found,id:" + key);
		return null;
	}

	public CfgResource GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgResource LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgResource(loadFunc(TableFileName));
	}
}
