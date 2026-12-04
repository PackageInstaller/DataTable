using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLandmark
{
	private readonly Dictionary<int, CfgLandmark> _dataMap;

	private readonly List<CfgLandmark> _dataList;

	public IReadOnlyDictionary<int, CfgLandmark> DataMap => _dataMap;

	public IReadOnlyList<CfgLandmark> DataList => _dataList;

	public static string TableFileName { get; } = "landmark";

	public TbCfgLandmark(ByteBuf _buf)
	{
		_TbCommonLandmark commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLandmark(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLandmark>(num * 3 / 2);
		_dataList = new List<CfgLandmark>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLandmark cfgLandmark = CfgLandmark.DeserializeCfgLandmark(_buf, commonData);
			_dataList.Add(cfgLandmark);
			_dataMap.Add(cfgLandmark.Id, cfgLandmark);
		}
	}

	public CfgLandmark Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLandmark] config not found,id:" + key);
		return null;
	}

	public CfgLandmark GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLandmark LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLandmark(loadFunc(TableFileName));
	}
}
