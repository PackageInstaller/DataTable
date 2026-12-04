using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgChatFrame
{
	private readonly Dictionary<int, CfgChatFrame> _dataMap;

	private readonly List<CfgChatFrame> _dataList;

	public IReadOnlyDictionary<int, CfgChatFrame> DataMap => _dataMap;

	public IReadOnlyList<CfgChatFrame> DataList => _dataList;

	public static string TableFileName { get; } = "chatframe";

	public TbCfgChatFrame(ByteBuf _buf)
	{
		_TbCommonChatFrame commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonChatFrame(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgChatFrame>(num * 3 / 2);
		_dataList = new List<CfgChatFrame>(num);
		for (int i = 0; i < num; i++)
		{
			CfgChatFrame cfgChatFrame = CfgChatFrame.DeserializeCfgChatFrame(_buf, commonData);
			_dataList.Add(cfgChatFrame);
			_dataMap.Add(cfgChatFrame.Id, cfgChatFrame);
		}
	}

	public CfgChatFrame Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgChatFrame] config not found,id:" + key);
		return null;
	}

	public CfgChatFrame GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgChatFrame LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgChatFrame(loadFunc(TableFileName));
	}
}
