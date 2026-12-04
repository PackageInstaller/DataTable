using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgTailingBubble
{
	private readonly Dictionary<int, CfgTailingBubble> _dataMap;

	private readonly List<CfgTailingBubble> _dataList;

	public IReadOnlyDictionary<int, CfgTailingBubble> DataMap => _dataMap;

	public IReadOnlyList<CfgTailingBubble> DataList => _dataList;

	public static string TableFileName { get; } = "tailingbubble";

	public TbCfgTailingBubble(ByteBuf _buf)
	{
		_TbCommonTailingBubble commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonTailingBubble(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgTailingBubble>(num * 3 / 2);
		_dataList = new List<CfgTailingBubble>(num);
		for (int i = 0; i < num; i++)
		{
			CfgTailingBubble cfgTailingBubble = CfgTailingBubble.DeserializeCfgTailingBubble(_buf, commonData);
			_dataList.Add(cfgTailingBubble);
			_dataMap.Add(cfgTailingBubble.Id, cfgTailingBubble);
		}
	}

	public CfgTailingBubble Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgTailingBubble] config not found,id:" + key);
		return null;
	}

	public CfgTailingBubble GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgTailingBubble LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgTailingBubble(loadFunc(TableFileName));
	}
}
