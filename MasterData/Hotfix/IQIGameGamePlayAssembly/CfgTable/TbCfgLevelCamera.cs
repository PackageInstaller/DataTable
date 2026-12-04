using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLevelCamera
{
	private readonly Dictionary<int, CfgLevelCamera> _dataMap;

	private readonly List<CfgLevelCamera> _dataList;

	public IReadOnlyDictionary<int, CfgLevelCamera> DataMap => _dataMap;

	public IReadOnlyList<CfgLevelCamera> DataList => _dataList;

	public static string TableFileName { get; } = "levelcamera";

	public TbCfgLevelCamera(ByteBuf _buf)
	{
		_TbCommonLevelCamera commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLevelCamera(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLevelCamera>(num * 3 / 2);
		_dataList = new List<CfgLevelCamera>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLevelCamera cfgLevelCamera = CfgLevelCamera.DeserializeCfgLevelCamera(_buf, commonData);
			_dataList.Add(cfgLevelCamera);
			_dataMap.Add(cfgLevelCamera.Id, cfgLevelCamera);
		}
	}

	public CfgLevelCamera Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLevelCamera] config not found,id:" + key);
		return null;
	}

	public CfgLevelCamera GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLevelCamera LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLevelCamera(loadFunc(TableFileName));
	}
}
