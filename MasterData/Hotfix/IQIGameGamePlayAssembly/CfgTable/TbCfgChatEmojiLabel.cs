using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgChatEmojiLabel
{
	private readonly Dictionary<int, CfgChatEmojiLabel> _dataMap;

	private readonly List<CfgChatEmojiLabel> _dataList;

	public IReadOnlyDictionary<int, CfgChatEmojiLabel> DataMap => _dataMap;

	public IReadOnlyList<CfgChatEmojiLabel> DataList => _dataList;

	public static string TableFileName { get; } = "chatemojilabel";

	public TbCfgChatEmojiLabel(ByteBuf _buf)
	{
		_TbCommonChatEmojiLabel commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonChatEmojiLabel(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgChatEmojiLabel>(num * 3 / 2);
		_dataList = new List<CfgChatEmojiLabel>(num);
		for (int i = 0; i < num; i++)
		{
			CfgChatEmojiLabel cfgChatEmojiLabel = CfgChatEmojiLabel.DeserializeCfgChatEmojiLabel(_buf, commonData);
			_dataList.Add(cfgChatEmojiLabel);
			_dataMap.Add(cfgChatEmojiLabel.Id, cfgChatEmojiLabel);
		}
	}

	public CfgChatEmojiLabel Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgChatEmojiLabel] config not found,id:" + key);
		return null;
	}

	public CfgChatEmojiLabel GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgChatEmojiLabel LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgChatEmojiLabel(loadFunc(TableFileName));
	}
}
