using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public class ChatChannel : IChatChannel
{
	protected int m_unreadMsgCount;

	protected Queue<ChatInfo> m_chatInfoQueue = new Queue<ChatInfo>();

	protected ChatChannelType m_channelType;

	protected string m_ownerUserId;

	public ChatChannel(ChatChannelType p1, string p2)
	{
		m_channelType = p1;
		m_ownerUserId = p2;
	}

	public void _0024BVd(ChatInfo p1, bool p2 = true)
	{
		int num = _0024pIB(m_channelType);
		if (m_chatInfoQueue.Count >= num)
		{
			m_chatInfoQueue.Dequeue();
		}
		if (m_channelType == ChatChannelType.Wisper)
		{
			foreach (ChatInfo item in m_chatInfoQueue)
			{
				if (!(item.m_playerInfo.UserId != p1.m_playerInfo.UserId))
				{
					if (item.m_playerInfo.HeadIcon == p1.m_playerInfo.HeadIcon && item.m_playerInfo.Name == p1.m_playerInfo.Name)
					{
						break;
					}
					item.m_playerInfo.HeadIcon = p1.m_playerInfo.HeadIcon;
					item.m_playerInfo.Name = p1.m_playerInfo.Name;
					item.m_playerInfo.BattleShowIcon = p1.m_playerInfo.BattleShowIcon;
				}
			}
		}
		m_chatInfoQueue.Enqueue(p1);
		if (p2 && p1.m_playerInfo != null && p1.m_playerInfo.UserId != m_ownerUserId)
		{
			m_unreadMsgCount++;
			if (m_unreadMsgCount >= 200)
			{
				m_unreadMsgCount = 200;
			}
		}
	}

	public static int _0024pIB(ChatChannelType p1)
	{
		return p1 switch
		{
			ChatChannelType.Wisper => ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WisperChatMsgQueueMaxSize), 
			ChatChannelType.Team => ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TeamChatMsgQueueMaxSize), 
			ChatChannelType.Guild => ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildChatMsgQueueMaxSize), 
			ChatChannelType.World => ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatMsgQueueMaxSize), 
			ChatChannelType.System => ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SystemChatMsgQueueMaxSize), 
			_ => 200, 
		};
	}

	public void _0024cVd()
	{
		m_chatInfoQueue.Clear();
		m_unreadMsgCount = 0;
	}

	public virtual void _0024CVd()
	{
		m_unreadMsgCount = 0;
	}

	public virtual int _0024dVd()
	{
		return m_unreadMsgCount;
	}

	public IEnumerable<ChatInfo> _0024DVd()
	{
		return m_chatInfoQueue;
	}

	public int _0024eVd()
	{
		return m_chatInfoQueue.Count;
	}

	public ChatChannelType _0024EVd()
	{
		return m_channelType;
	}

	public void _0024fVd(int p1)
	{
		if (m_chatInfoQueue.Count < p1)
		{
			p1 = m_chatInfoQueue.Count;
		}
		if (p1 > 0)
		{
			while (p1 > 0)
			{
				m_chatInfoQueue.Dequeue();
				p1--;
			}
		}
	}
}
