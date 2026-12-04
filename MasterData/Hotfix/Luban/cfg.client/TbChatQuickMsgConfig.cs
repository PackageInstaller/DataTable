using System.Collections.Generic;
using Luban.Serialization;

namespace cfg.client;

public class TbChatQuickMsgConfig : BaseTable
{
	private readonly Dictionary<int, ChatQuickMsgConfig> _dataMap;

	private readonly List<ChatQuickMsgConfig> _dataList;

	public Dictionary<int, ChatQuickMsgConfig> DataMap => _dataMap;

	public List<ChatQuickMsgConfig> DataList => _dataList;

	public ChatQuickMsgConfig this[int key] => _dataMap[key];

	public TbChatQuickMsgConfig(ByteBuf _buf)
	{
		_dataMap = new Dictionary<int, ChatQuickMsgConfig>();
		_dataList = new List<ChatQuickMsgConfig>();
		for (int num = _buf.ReadSize(); num > 0; num--)
		{
			ChatQuickMsgConfig chatQuickMsgConfig = ChatQuickMsgConfig.DeserializeChatQuickMsgConfig(_buf);
			_dataList.Add(chatQuickMsgConfig);
			_dataMap.Add(chatQuickMsgConfig.Id, chatQuickMsgConfig);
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

	public ChatQuickMsgConfig GetOrDefault(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public ChatQuickMsgConfig Get(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (ChatQuickMsgConfig data in _dataList)
		{
			data.ResolveRef(tables);
		}
	}
}
