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

	public virtual void RegisterEvents(Action<ChatChannelType, ChatInfo> _1, Action<ChatChannelType, string, int> _1)
	{
		m_msgRecvCallBack = _1;
		m_msgSendCb = _1;
	}

	public virtual void UnRegisterEvents()
	{
		m_msgRecvCallBack = null;
		m_msgSendCb = null;
	}

	public abstract void SendChatMsg(ChatChannelType _1, ChatInfo _1, string _1 = "");

	public abstract bool CheckChatInChannel(ChatChannelType _1, out int _1);

	public abstract bool CanChangeChannel(ChatChannelType _1, bool _1);

	public abstract IEnumerable<ChatInfo> GetLocalChatInfo(ChatChannelType _1);

	public abstract bool IsVoiceEnable();

	protected void WorldChatMessageNetTask(ChatInfo _1)
	{
		WorldChatMessageSendNetTask worldChatMessageSendNetTask = new WorldChatMessageSendNetTask(_1);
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

	protected void WisperChatMessageNetTask(string _1, ChatInfo _1)
	{
		WisperChatMessageSendNetTask wisperChatMessageSendNetTask = new WisperChatMessageSendNetTask(_1, _1);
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
					m_msgSendCb(ChatChannelType.Wisper, _1, wisperChatMessageSendNetTask2.Result);
				}
			}
		};
		wisperChatMessageSendNetTask.Start();
	}

	protected void GuideChatMessageNetTask(ChatInfo _1)
	{
		GuildChatMessageSendNetTask guildChatMessageSendNetTask = new GuildChatMessageSendNetTask(_1);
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

	protected void TeamChatMessageNetTask(ChatInfo _1)
	{
		TeamChatMessageSendNetTask teamChatMessageSendNetTask = new TeamChatMessageSendNetTask(_1);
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
