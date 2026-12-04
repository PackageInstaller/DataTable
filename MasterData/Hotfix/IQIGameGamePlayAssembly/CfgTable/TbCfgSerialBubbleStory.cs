using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSerialBubbleStory
{
	private readonly Dictionary<int, CfgSerialBubbleStory> _dataMap;

	private readonly List<CfgSerialBubbleStory> _dataList;

	public IReadOnlyDictionary<int, CfgSerialBubbleStory> DataMap => _dataMap;

	public IReadOnlyList<CfgSerialBubbleStory> DataList => _dataList;

	public static string TableFileName { get; } = "serialbubblestory";

	public TbCfgSerialBubbleStory(ByteBuf _buf)
	{
		_TbCommonSerialBubbleStory commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSerialBubbleStory(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSerialBubbleStory>(num * 3 / 2);
		_dataList = new List<CfgSerialBubbleStory>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSerialBubbleStory cfgSerialBubbleStory = CfgSerialBubbleStory.DeserializeCfgSerialBubbleStory(_buf, commonData);
			_dataList.Add(cfgSerialBubbleStory);
			_dataMap.Add(cfgSerialBubbleStory.Id, cfgSerialBubbleStory);
		}
	}

	public CfgSerialBubbleStory Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSerialBubbleStory] config not found,id:" + key);
		return null;
	}

	public CfgSerialBubbleStory GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSerialBubbleStory LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSerialBubbleStory(loadFunc(TableFileName));
	}
}
