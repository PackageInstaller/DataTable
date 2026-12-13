using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public class ChatChannel : IChatChannel
{
	protected int m_unreadMsgCount;

	protected Queue<ChatInfo> m_chatInfoQueue = new Queue<ChatInfo>();

	protected ChatChannelType m_channelType;

	protected string m_ownerUserId;

	public ChatChannel(ChatChannelType _1, string _1)
	{
		m_channelType = _1;
		m_ownerUserId = _1;
	}

	public void _0024VPd(ChatInfo _1, bool _1 = true)
	{
		int num = _0024vhB(m_channelType);
		if (m_chatInfoQueue.Count >= num)
		{
			m_chatInfoQueue.Dequeue();
		}
		if (m_channelType == ChatChannelType.Wisper)
		{
			foreach (ChatInfo item in m_chatInfoQueue)
			{
				if (!(item.m_playerInfo.UserId != _1.m_playerInfo.UserId))
				{
					if (item.m_playerInfo.HeadIcon == _1.m_playerInfo.HeadIcon && item.m_playerInfo.Name == _1.m_playerInfo.Name)
					{
						break;
					}
					item.m_playerInfo.HeadIcon = _1.m_playerInfo.HeadIcon;
					item.m_playerInfo.Name = _1.m_playerInfo.Name;
					item.m_playerInfo.BattleShowIcon = _1.m_playerInfo.BattleShowIcon;
				}
			}
		}
		m_chatInfoQueue.Enqueue(_1);
		if (_1 && _1.m_playerInfo != null && _1.m_playerInfo.UserId != m_ownerUserId)
		{
			m_unreadMsgCount++;
			if (m_unreadMsgCount >= 200)
			{
				m_unreadMsgCount = 200;
			}
		}
	}

	public static int _0024vhB(ChatChannelType _1)
	{
		return _1 switch
		{
			ChatChannelType.Wisper => ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WisperChatMsgQueueMaxSize), 
			ChatChannelType.Team => ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TeamChatMsgQueueMaxSize), 
			ChatChannelType.Guild => ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildChatMsgQueueMaxSize), 
			ChatChannelType.World => ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatMsgQueueMaxSize), 
			ChatChannelType.System => ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SystemChatMsgQueueMaxSize), 
			_ => 200, 
		};
	}

	public void _0024wPd()
	{
		m_chatInfoQueue.Clear();
		m_unreadMsgCount = 0;
	}

	public virtual void _0024WPd()
	{
		m_unreadMsgCount = 0;
	}

	public virtual int _0024xPd()
	{
		return m_unreadMsgCount;
	}

	public IEnumerable<ChatInfo> _0024XPd()
	{
		return m_chatInfoQueue;
	}

	public int _0024yPd()
	{
		return m_chatInfoQueue.Count;
	}

	public ChatChannelType _0024YPd()
	{
		return m_channelType;
	}

	public void _0024zPd(int _1)
	{
		if (m_chatInfoQueue.Count < _1)
		{
			_1 = m_chatInfoQueue.Count;
		}
		if (_1 > 0)
		{
			while (_1 > 0)
			{
				m_chatInfoQueue.Dequeue();
				_1--;
			}
		}
	}
}
