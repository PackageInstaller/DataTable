using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Tick;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WorldMapChatUIController : UIControllerBase
{
	private int m_showNoticeTimeId;

	private List<ChatShowInfo> m_waitingChatNotices = new List<ChatShowInfo>(50);

	private bool m_isShowChatNotice;

	private Vector3 m_noticeTextInitPos;

	private Vector3 m_noticeTextInitShowPos;

	private float m_noticeTextInitWidth;

	private TweenPos m_noticeMoveTween;

	private const float NoticeTweenSpeed = 100f;

	private const float ShowNoticeInterval = 2f;

	private float ShowNoticeTime = 1f;

	[AutoBind("./TagState", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_tagStateCtrl;

	[AutoBind("./Mask/Text", AutoBindAttribute.InitState.NotInit, false)]
	public EmojiText m_text;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected SmallExpressionParseDesc m_smallExpressionDesc;

	[AutoBind("./Prefab/EmojiImageItem", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_emojiImageItem;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public void AddChatMsg(ChatInfo _1, ChatChannelType _1)
	{
		if (_1.m_contentType == ChatContentType.Text || _1.m_contentType == ChatContentType.VoiceFile)
		{
			if (m_waitingChatNotices.Count > 50)
			{
				m_waitingChatNotices.RemoveAt(0);
			}
			ChatShowInfo item = new ChatShowInfo
			{
				m_chatInfo = _1,
				m_channelType = _1
			};
			m_waitingChatNotices.Add(item);
			if (!m_isShowChatNotice)
			{
				m_noticeMoveTween.AddFinishAction(OnNoticeMoveTweenFinished);
				ShowChatNotice();
			}
		}
	}

	private void ShowChatNotice()
	{
		if (m_waitingChatNotices.Count != 0)
		{
			SetTextActive(_1: true);
			ChatShowInfo chatShowInfo = m_waitingChatNotices.get_Item(0);
			m_waitingChatNotices.RemoveAt(0);
			UpdateChatContent(chatShowInfo);
			NoticeShowTween();
			m_isShowChatNotice = true;
		}
	}

	private void UpdateChatContent(ChatShowInfo _1)
	{
		if (_1 == null || _1.m_chatInfo == null)
		{
			return;
		}
		string text = string.Empty;
		if (_1.m_chatInfo.m_contentType == ChatContentType.Text)
		{
			text = ((ChatContentText)_1.m_chatInfo).m_text;
		}
		else if (_1.m_chatInfo.m_contentType == ChatContentType.VoiceFile)
		{
			text = ((ChatContentVoiceFile)_1.m_chatInfo).m_text;
		}
		string text2 = string.Empty;
		if (_1.m_chatInfo.m_playerInfo != null)
		{
			text2 = _1.m_chatInfo.m_playerInfo.Name;
			if (_1.m_chatInfo.m_playerInfo.UserId == m_playerContext.GamePlayer._0024PeD())
			{
				text2 = $"<color=green>{text2}</color>";
			}
		}
		if (_1.m_channelType == ChatChannelType.Wisper)
		{
			text = text2 + ":" + text;
			m_tagStateCtrl.SetToUIStateExtra("Siliao");
		}
		else if (_1.m_channelType == ChatChannelType.World)
		{
			text = text2 + ":" + text;
			m_tagStateCtrl.SetToUIStateExtra("Shijie");
		}
		else if (_1.m_channelType == ChatChannelType.Guild)
		{
			text = text2 + ":" + text;
			m_tagStateCtrl.SetToUIStateExtra("Fushu");
		}
		else if (_1.m_channelType == ChatChannelType.System)
		{
			m_tagStateCtrl.SetToUIStateExtra("Xitong");
		}
		else
		{
			m_tagStateCtrl.SetToUIStateExtra("Xitong");
		}
		m_text.SetContent(text);
		m_text.rectTransform.localPosition = m_noticeTextInitPos;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_text.Init(m_smallExpressionDesc, m_emojiImageItem);
		m_noticeTextInitPos = m_text.rectTransform.localPosition;
		m_noticeTextInitShowPos = m_noticeTextInitPos;
		m_noticeTextInitWidth = (m_text.transform.parent as RectTransform).rect.width;
		ShowNoticeTime = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_WorldMapChatInterval);
		TweenPos[] components = m_text.GetComponents<TweenPos>();
		m_noticeMoveTween = components[0];
	}

	private void NoticeShowTween()
	{
		float num = m_text.preferredWidth - m_noticeTextInitWidth;
		if (num <= 0f)
		{
			Singleton<TimerManager>.Instance.Start(2f, DelayHideNotice);
			return;
		}
		m_noticeMoveTween.delay = 1f;
		m_noticeMoveTween.duration = num / 100f;
		m_noticeMoveTween.from = (m_noticeMoveTween.to = m_noticeTextInitPos);
		m_noticeMoveTween.to.x -= num;
		m_noticeMoveTween.ResetToBeginning();
		m_noticeMoveTween.Play();
	}

	protected void OnNoticeMoveTweenFinished()
	{
		Singleton<TimerManager>.Instance.Start(2f, DelayHideNotice);
	}

	protected void DelayHideNotice()
	{
		m_isShowChatNotice = false;
		if (m_waitingChatNotices.Count > 0)
		{
			ShowChatNotice();
			return;
		}
		if (m_showNoticeTimeId != 0)
		{
			Singleton<TimerManager>.Instance.Stop(m_showNoticeTimeId);
			m_showNoticeTimeId = 0;
		}
		m_showNoticeTimeId = Singleton<TimerManager>.Instance.Start(ShowNoticeTime, () =>
		{
			SetTextActive(_1: false);
		});
	}

	public void SetTextActive(bool _1)
	{
		m_tagStateCtrl.SetActiveSafely(_1);
		m_text.SetActiveSafely(_1);
	}
}
