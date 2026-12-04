using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgVoteEvent
{
	private readonly Dictionary<int, CfgVoteEvent> _dataMap;

	private readonly List<CfgVoteEvent> _dataList;

	public IReadOnlyDictionary<int, CfgVoteEvent> DataMap => _dataMap;

	public IReadOnlyList<CfgVoteEvent> DataList => _dataList;

	public static string TableFileName { get; } = "voteevent";

	public TbCfgVoteEvent(ByteBuf _buf)
	{
		_TbCommonVoteEvent commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonVoteEvent(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgVoteEvent>(num * 3 / 2);
		_dataList = new List<CfgVoteEvent>(num);
		for (int i = 0; i < num; i++)
		{
			CfgVoteEvent cfgVoteEvent = CfgVoteEvent.DeserializeCfgVoteEvent(_buf, commonData);
			_dataList.Add(cfgVoteEvent);
			_dataMap.Add(cfgVoteEvent.Id, cfgVoteEvent);
		}
	}

	public CfgVoteEvent Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgVoteEvent] config not found,id:" + key);
		return null;
	}

	public CfgVoteEvent GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgVoteEvent LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgVoteEvent(loadFunc(TableFileName));
	}
}
