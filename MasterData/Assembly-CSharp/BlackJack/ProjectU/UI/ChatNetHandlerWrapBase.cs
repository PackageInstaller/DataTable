using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public abstract class ChatNetHandlerWrapBase : Task
{
	protected Action<ChatChannelType, ChatInfo> m_msgRecvCallBack;

	protected Action<ChatChannelType, string, int> m_msgSendCb;

	protected List<ChatInfo> m_emptyList = new List<ChatInfo>();

	public ChatNetHandlerWrapBase()
		: base(null)
	{
	}

	public virtual void RegisterEvents(Action<ChatChannelType, ChatInfo> p1, Action<ChatChannelType, string, int> p2)
	{
		m_msgRecvCallBack = p1;
		m_msgSendCb = p2;
	}

	public virtual void UnRegisterEvents()
	{
		m_msgRecvCallBack = null;
		m_msgSendCb = null;
	}

	public abstract void SendChatMsg(ChatChannelType p1, ChatInfo p2, string p3 = "");

	public abstract bool CheckChatInChannel(ChatChannelType p1, out int p2);

	public abstract bool CanChangeChannel(ChatChannelType p1, bool p2);

	public abstract IEnumerable<ChatInfo> GetLocalChatInfo(ChatChannelType p1);

	public abstract bool IsVoiceEnable();

	protected void WorldChatMessageNetTask(ChatInfo p1)
	{
		WorldChatMessageSendNetTask worldChatMessageSendNetTask = new WorldChatMessageSendNetTask(p1);
		worldChatMessageSendNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is WorldChatMessageSendNetTask worldChatMessageSendNetTask2))
			{
				Debug.LogError("ChatMessageSendNetTask == null");
			}
			else
			{
				if (worldChatMessageSendNetTask2.IsNetworkError)
				{
					TipWindowUITask.ShowTipWindow(worldChatMessageSendNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				if (m_msgSendCb != null)
				{
					m_msgSendCb(ChatChannelType.World, string.Empty, worldChatMessageSendNetTask2.Result);
				}
			}
		};
		worldChatMessageSendNetTask.Start();
	}

	protected void WisperChatMessageNetTask(string p1, ChatInfo p2)
	{
		WisperChatMessageSendNetTask wisperChatMessageSendNetTask = new WisperChatMessageSendNetTask(p1, p2);
		wisperChatMessageSendNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is WisperChatMessageSendNetTask wisperChatMessageSendNetTask2))
			{
				Debug.LogError("ChatMessageSendNetTask == null");
			}
			else
			{
				if (wisperChatMessageSendNetTask2.IsNetworkError)
				{
					TipWindowUITask.ShowTipWindow(wisperChatMessageSendNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				if (m_msgSendCb != null)
				{
					m_msgSendCb(ChatChannelType.Wisper, p1, wisperChatMessageSendNetTask2.Result);
				}
			}
		};
		wisperChatMessageSendNetTask.Start();
	}

	protected void GuideChatMessageNetTask(ChatInfo p1)
	{
		GuildChatMessageSendNetTask guildChatMessageSendNetTask = new GuildChatMessageSendNetTask(p1);
		guildChatMessageSendNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is GuildChatMessageSendNetTask guildChatMessageSendNetTask2))
			{
				Debug.LogError("GuildChatMessageSendNetTask == null");
			}
			else
			{
				if (guildChatMessageSendNetTask2.IsNetworkError)
				{
					TipWindowUITask.ShowTipWindow(guildChatMessageSendNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				if (m_msgSendCb != null)
				{
					m_msgSendCb(ChatChannelType.Guild, string.Empty, guildChatMessageSendNetTask2.Result);
				}
			}
		};
		guildChatMessageSendNetTask.Start();
	}

	protected void TeamChatMessageNetTask(ChatInfo p1)
	{
		TeamChatMessageSendNetTask teamChatMessageSendNetTask = new TeamChatMessageSendNetTask(p1);
		teamChatMessageSendNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is TeamChatMessageSendNetTask teamChatMessageSendNetTask2))
			{
				Debug.LogError("TeamChatMessageSendNetTask == null");
			}
			else
			{
				if (teamChatMessageSendNetTask2.IsNetworkError)
				{
					TipWindowUITask.ShowTipWindow(teamChatMessageSendNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				if (m_msgSendCb != null)
				{
					m_msgSendCb(ChatChannelType.Team, string.Empty, teamChatMessageSendNetTask2.Result);
				}
			}
		};
		teamChatMessageSendNetTask.Start();
	}
}
