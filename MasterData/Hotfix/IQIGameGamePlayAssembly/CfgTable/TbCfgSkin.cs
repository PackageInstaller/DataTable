using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSkin
{
	private readonly Dictionary<int, CfgSkin> _dataMap;

	private readonly List<CfgSkin> _dataList;

	public IReadOnlyDictionary<int, CfgSkin> DataMap => _dataMap;

	public IReadOnlyList<CfgSkin> DataList => _dataList;

	public static string TableFileName { get; } = "skin";

	public TbCfgSkin(ByteBuf _buf)
	{
		_TbCommonSkin commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSkin(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSkin>(num * 3 / 2);
		_dataList = new List<CfgSkin>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSkin cfgSkin = CfgSkin.DeserializeCfgSkin(_buf, commonData);
			_dataList.Add(cfgSkin);
			_dataMap.Add(cfgSkin.Id, cfgSkin);
		}
	}

	public CfgSkin Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSkin] config not found,id:" + key);
		return null;
	}

	public CfgSkin GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSkin LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSkin(loadFunc(TableFileName));
	}
}
