using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgScene
{
	private readonly Dictionary<int, CfgScene> _dataMap;

	private readonly List<CfgScene> _dataList;

	public IReadOnlyDictionary<int, CfgScene> DataMap => _dataMap;

	public IReadOnlyList<CfgScene> DataList => _dataList;

	public static string TableFileName { get; } = "scene";

	public TbCfgScene(ByteBuf _buf)
	{
		_TbCommonScene commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonScene(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgScene>(num * 3 / 2);
		_dataList = new List<CfgScene>(num);
		for (int i = 0; i < num; i++)
		{
			CfgScene cfgScene = CfgScene.DeserializeCfgScene(_buf, commonData);
			_dataList.Add(cfgScene);
			_dataMap.Add(cfgScene.Id, cfgScene);
		}
	}

	public CfgScene Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgScene] config not found,id:" + key);
		return null;
	}

	public CfgScene GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgScene LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgScene(loadFunc(TableFileName));
	}
}
