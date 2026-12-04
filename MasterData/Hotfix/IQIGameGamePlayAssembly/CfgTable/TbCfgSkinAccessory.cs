using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSkinAccessory
{
	private readonly Dictionary<int, CfgSkinAccessory> _dataMap;

	private readonly List<CfgSkinAccessory> _dataList;

	public IReadOnlyDictionary<int, CfgSkinAccessory> DataMap => _dataMap;

	public IReadOnlyList<CfgSkinAccessory> DataList => _dataList;

	public static string TableFileName { get; } = "skinaccessory";

	public TbCfgSkinAccessory(ByteBuf _buf)
	{
		_TbCommonSkinAccessory commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSkinAccessory(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSkinAccessory>(num * 3 / 2);
		_dataList = new List<CfgSkinAccessory>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSkinAccessory cfgSkinAccessory = CfgSkinAccessory.DeserializeCfgSkinAccessory(_buf, commonData);
			_dataList.Add(cfgSkinAccessory);
			_dataMap.Add(cfgSkinAccessory.Id, cfgSkinAccessory);
		}
	}

	public CfgSkinAccessory Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSkinAccessory] config not found,id:" + key);
		return null;
	}

	public CfgSkinAccessory GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSkinAccessory LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSkinAccessory(loadFunc(TableFileName));
	}
}
