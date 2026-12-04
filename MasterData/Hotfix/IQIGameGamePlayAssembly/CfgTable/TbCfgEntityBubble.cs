using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgEntityBubble
{
	private readonly Dictionary<int, CfgEntityBubble> _dataMap;

	private readonly List<CfgEntityBubble> _dataList;

	public IReadOnlyDictionary<int, CfgEntityBubble> DataMap => _dataMap;

	public IReadOnlyList<CfgEntityBubble> DataList => _dataList;

	public static string TableFileName { get; } = "entitybubble";

	public TbCfgEntityBubble(ByteBuf _buf)
	{
		_TbCommonEntityBubble commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonEntityBubble(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgEntityBubble>(num * 3 / 2);
		_dataList = new List<CfgEntityBubble>(num);
		for (int i = 0; i < num; i++)
		{
			CfgEntityBubble cfgEntityBubble = CfgEntityBubble.DeserializeCfgEntityBubble(_buf, commonData);
			_dataList.Add(cfgEntityBubble);
			_dataMap.Add(cfgEntityBubble.Id, cfgEntityBubble);
		}
	}

	public CfgEntityBubble Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgEntityBubble] config not found,id:" + key);
		return null;
	}

	public CfgEntityBubble GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgEntityBubble LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgEntityBubble(loadFunc(TableFileName));
	}
}
