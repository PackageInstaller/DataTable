using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgChatEmoji
{
	private readonly Dictionary<int, CfgChatEmoji> _dataMap;

	private readonly List<CfgChatEmoji> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyList<int>> emojiGroupMap { get; private set; }

	public IReadOnlyDictionary<int, CfgChatEmoji> DataMap => _dataMap;

	public IReadOnlyList<CfgChatEmoji> DataList => _dataList;

	public static string TableFileName { get; } = "chatemoji";

	public TbCfgChatEmoji(ByteBuf _buf)
	{
		_TbCommonChatEmoji commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonChatEmoji(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgChatEmoji>(num * 3 / 2);
		_dataList = new List<CfgChatEmoji>(num);
		for (int i = 0; i < num; i++)
		{
			CfgChatEmoji cfgChatEmoji = CfgChatEmoji.DeserializeCfgChatEmoji(_buf, commonData);
			_dataList.Add(cfgChatEmoji);
			_dataMap.Add(cfgChatEmoji.Id, cfgChatEmoji);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyList<int>> dictionary = (Dictionary<int, IReadOnlyList<int>>)(emojiGroupMap = new Dictionary<int, IReadOnlyList<int>>(num2 * 3 / 2));
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int num3 = _buf.ReadSize();
			int[] array = new int[num3];
			IReadOnlyList<int> value = array;
			for (int k = 0; k < num3; k++)
			{
				int num4 = _buf.ReadInt();
				array[k] = num4;
			}
			dictionary.Add(key, value);
		}
	}

	public CfgChatEmoji Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgChatEmoji] config not found,id:" + key);
		return null;
	}

	public CfgChatEmoji GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgChatEmoji LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgChatEmoji(loadFunc(TableFileName));
	}
}
