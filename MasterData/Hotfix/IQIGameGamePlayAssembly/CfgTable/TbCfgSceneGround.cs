using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSceneGround
{
	private readonly Dictionary<int, CfgSceneGround> _dataMap;

	private readonly List<CfgSceneGround> _dataList;

	public IReadOnlyDictionary<int, CfgSceneGround> DataMap => _dataMap;

	public IReadOnlyList<CfgSceneGround> DataList => _dataList;

	public static string TableFileName { get; } = "sceneground";

	public TbCfgSceneGround(ByteBuf _buf)
	{
		_TbCommonSceneGround commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSceneGround(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSceneGround>(num * 3 / 2);
		_dataList = new List<CfgSceneGround>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSceneGround cfgSceneGround = CfgSceneGround.DeserializeCfgSceneGround(_buf, commonData);
			_dataList.Add(cfgSceneGround);
			_dataMap.Add(cfgSceneGround.Id, cfgSceneGround);
		}
	}

	public CfgSceneGround Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSceneGround] config not found,id:" + key);
		return null;
	}

	public CfgSceneGround GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSceneGround LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSceneGround(loadFunc(TableFileName));
	}
}
