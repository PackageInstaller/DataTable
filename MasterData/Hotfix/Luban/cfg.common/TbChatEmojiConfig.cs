using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.common;

public class TbChatEmojiConfig : BaseTable
{
	private readonly Dictionary<int, ChatEmojiConfig> _dataMap;

	private readonly List<ChatEmojiConfig> _dataList;

	public Dictionary<int, ChatEmojiConfig> DataMap => _dataMap;

	public List<ChatEmojiConfig> DataList => _dataList;

	public ChatEmojiConfig this[int key] => _dataMap[key];

	public TbChatEmojiConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ChatEmojiConfig>();
		_dataList = new List<ChatEmojiConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ChatEmojiConfig chatEmojiConfig = ChatEmojiConfig.DeserializeChatEmojiConfig(_buf);
			_dataList.Add(chatEmojiConfig);
			_dataMap.Add(chatEmojiConfig.Id, chatEmojiConfig);
		}
	}

	public void Release()
	{
		if (_dataMap != null)
		{
			_dataMap.Clear();
		}
		if (_dataList != null)
		{
			_dataList.Clear();
		}
	}

	public ChatEmojiConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ChatEmojiConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ChatEmojiConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
