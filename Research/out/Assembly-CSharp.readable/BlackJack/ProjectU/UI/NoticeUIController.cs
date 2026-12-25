using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class NoticeUIController : UIControllerBase
{
	private List<string> m_waitingNotices = new List<string>();

	private NoticeTextUIController m_noticeTextCtrl;

	private List<string> m_waitingChatNotices = new List<string>();

	private NoticeTextUIController m_noticeChatTextCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BigNoticPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bigNoticeObj;

	[AutoBind("./SmallNoticPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_smallNoticeObj;

	public void ShowMarquee(string p1, bool p2 = false)
	{
		if (string.IsNullOrEmpty(p1) || (p2 && m_waitingNotices.Contains(p1)))
		{
			return;
		}
		m_waitingNotices.Add(p1);
		if (!m_noticeTextCtrl.IsShowNotice || !m_noticeTextCtrl.gameObject.activeInHierarchy)
		{
			m_noticeTextCtrl.ClearText();
			m_stateCtrl.SetToUIStateExtra("ShowBig", p2: false, p3: true, (bool flag) =>
			{
				m_noticeTextCtrl.ShowNoticeText(p1);
			});
		}
	}

	public void ShowChatNotice(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return;
		}
		if (m_waitingChatNotices.Count > 20)
		{
			m_waitingChatNotices.RemoveAt(0);
		}
		m_waitingChatNotices.Add(p1);
		if (!m_noticeChatTextCtrl.IsShowNotice || !m_noticeChatTextCtrl.gameObject.activeInHierarchy)
		{
			m_noticeChatTextCtrl.ClearText();
			m_stateCtrl.SetToUIStateExtra("ShowSmall", p2: false, p3: true, (bool flag) =>
			{
				m_noticeChatTextCtrl.ShowNoticeText(p1);
			});
		}
	}

	public void ClearChatNotice()
	{
		m_waitingChatNotices.Clear();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bigNoticeObj.SetActive(value: false);
		m_noticeTextCtrl = GameObjectUtility.AddControllerToGameObject<NoticeTextUIController>(m_bigNoticeObj);
		NoticeTextUIController noticeTextCtrl = m_noticeTextCtrl;
		noticeTextCtrl.EventOnFinished = (Action)Delegate.Combine(noticeTextCtrl.EventOnFinished, new Action(OnMarqueeTextFinished));
		NoticeTextUIController noticeTextCtrl2 = m_noticeTextCtrl;
		noticeTextCtrl2.EventOnStart = (Action)Delegate.Combine(noticeTextCtrl2.EventOnStart, new Action(OnMarqueeTextStart));
		m_noticeTextCtrl.SetNoticeInterVal(3.5f);
		m_smallNoticeObj.SetActive(value: false);
		m_noticeChatTextCtrl = GameObjectUtility.AddControllerToGameObject<NoticeTextUIController>(m_smallNoticeObj);
		NoticeTextUIController noticeChatTextCtrl = m_noticeChatTextCtrl;
		noticeChatTextCtrl.EventOnFinished = (Action)Delegate.Combine(noticeChatTextCtrl.EventOnFinished, new Action(OnChatTextFinished));
		NoticeTextUIController noticeChatTextCtrl2 = m_noticeChatTextCtrl;
		noticeChatTextCtrl2.EventOnStart = (Action)Delegate.Combine(noticeChatTextCtrl2.EventOnStart, new Action(OnChatTextStart));
	}

	private void OnMarqueeTextFinished()
	{
		if (m_waitingNotices.Count != 0)
		{
			string p = m_waitingNotices.get_Item(0);
			m_noticeTextCtrl.ShowNoticeText(p);
		}
		else
		{
			m_noticeTextCtrl.m_isTotalEnd = true;
			m_noticeTextCtrl.SetActiveSafely(p2: false);
			m_noticeTextCtrl.ClearText();
		}
	}

	private void OnMarqueeTextStart()
	{
		if (m_waitingNotices.Count > 0)
		{
			m_waitingNotices.RemoveAt(0);
		}
	}

	private void OnChatTextFinished()
	{
		if (m_waitingChatNotices.Count != 0)
		{
			string p = m_waitingChatNotices.get_Item(0);
			m_noticeChatTextCtrl.ShowNoticeText(p);
		}
		else
		{
			m_noticeChatTextCtrl.m_isTotalEnd = true;
			m_noticeChatTextCtrl.SetActiveSafely(p2: false);
			m_noticeChatTextCtrl.ClearText();
		}
	}

	private void OnChatTextStart()
	{
		if (m_waitingChatNotices.Count > 0)
		{
			m_waitingChatNotices.RemoveAt(0);
		}
	}
}
