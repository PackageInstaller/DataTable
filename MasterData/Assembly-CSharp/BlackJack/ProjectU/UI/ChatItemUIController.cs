using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ChatItemUIController : UIControllerBase
{
	protected ChatInfo m_chatInfo;

	public Action<UserSummary> EventOnShowPlayerDetailInfo;

	public Action<LinkTextType, object> EventOnLinkTextClick;

	[AutoBind("./Time", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_timeRoot;

	[AutoBind("./Time/FrameImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_time;

	[AutoBind("./Info/DetailGroup/DialogText", AutoBindAttribute.InitState.NotInit, false)]
	public EmojiLinkText m_contentText;

	public bool IsInit { get; private set; }

	public virtual void Init(SmallExpressionParseDesc p1, Image p2)
	{
		IsInit = true;
		m_contentText.Init(p1, p2);
	}

	public override void Clear()
	{
		base.Clear();
		IsInit = false;
	}

	public virtual void UpdateView(ChatInfo p1, bool p2, ChatChannelType p3)
	{
		m_chatInfo = p1;
		ShowOrHideTimeState(p2);
		UpdateChatInfoWithContentType();
	}

	public virtual void UpdateHeadIcon(UserSummary p1)
	{
	}

	protected virtual void UpdateChatInfoWithContentType()
	{
		m_contentText.SetContent(((ChatContentText)m_chatInfo).m_text);
	}

	protected void ShowOrHideTimeState(bool p1)
	{
		m_timeRoot.SetActiveSafely(p1);
		if (p1)
		{
			m_time.text = $"[{m_chatInfo.m_sendTime.Hour:00}:{m_chatInfo.m_sendTime.Minute:00}]";
		}
	}

	protected void OnClick2ShowDetailInfo()
	{
		if (EventOnShowPlayerDetailInfo != null)
		{
			EventOnShowPlayerDetailInfo(m_chatInfo.m_playerInfo);
		}
	}
}
