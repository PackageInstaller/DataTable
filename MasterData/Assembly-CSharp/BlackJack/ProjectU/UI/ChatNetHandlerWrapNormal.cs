using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ChatNetHandlerWrapNormal : ChatNetHandlerWrapBase
{
	public override void RegisterEvents(Action<ChatChannelType, ChatInfo> _1, Action<ChatChannelType, string, int> _1)
	{
		GameStaticVar.playerContext.EventOnReceiveChatMsg += OnReceiveChatMsg;
		base.RegisterEvents(_1, _1);
	}

	public override void UnRegisterEvents()
	{
		GameStaticVar.playerContext.EventOnReceiveChatMsg -= OnReceiveChatMsg;
		base.UnRegisterEvents();
	}

	public override void SendChatMsg(ChatChannelType _1, ChatInfo _1, string _1 = "")
	{
		switch (_1)
		{
		case ChatChannelType.World:
			WorldChatMessageNetTask(_1);
			break;
		case ChatChannelType.Wisper:
			WisperChatMessageNetTask(_1, _1);
			break;
		case ChatChannelType.Guild:
			GuideChatMessageNetTask(_1);
			break;
		case ChatChannelType.Team:
			TeamChatMessageNetTask(_1);
			break;
		}
	}

	public override IEnumerable<ChatInfo> GetLocalChatInfo(ChatChannelType _1)
	{
		switch (_1)
		{
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
		case ChatChannelType.Recruit:
			return GameStaticVar.gamePlayer._0024Cqd(_1);
		case ChatChannelType.Wisper:
		{
			UserSummary userSummary = GameStaticVar.gamePlayer._0024eqd();
			if (userSummary != null)
			{
				return GameStaticVar.gamePlayer._0024Cqd(ChatChannelType.Wisper, userSummary.UserId);
			}
			break;
		}
		}
		return m_emptyList;
	}

	public override bool CheckChatInChannel(ChatChannelType _1, out int _1)
	{
		return GameStaticVar.gamePlayer._0024HID(_1, out _1);
	}

	public override bool CanChangeChannel(ChatChannelType _1, bool _1)
	{
		bool flag = true;
		switch (_1)
		{
		case ChatChannelType.Team:
			flag = GameStaticVar.gamePlayer._0024VSD() || BattleStaticVar.isTeamUpMode;
			if (!flag & _1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ChatOfNoTeam);
			}
			break;
		case ChatChannelType.Guild:
			flag = GameStaticVar.gamePlayer._0024YSD();
			if (!flag & _1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ChatOfNoGuide);
			}
			break;
		}
		return flag;
	}

	public override bool IsVoiceEnable()
	{
		return true;
	}

	private void OnReceiveChatMsg(ChatChannelType _1, ChatInfo _1)
	{
		if (m_msgRecvCallBack != null)
		{
			m_msgRecvCallBack(_1, _1);
		}
	}
}
