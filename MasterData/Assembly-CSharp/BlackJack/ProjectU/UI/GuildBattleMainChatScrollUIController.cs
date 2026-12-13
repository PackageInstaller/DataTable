using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleMainChatScrollUIController : MonoBehaviour
{
	public EmojiText m_detailTxt;

	public Text m_playerNameTxt;

	public ScrollRect m_detailScroll;

	public Transform m_tageState;

	private float m_showStartTime;

	private Queue<ChatInfo> m_showList = new Queue<ChatInfo>();

	private bool m_isShowing;

	private void Awake()
	{
		m_detailScroll = transform.Find("ScrollView").GetComponent<ScrollRect>();
		m_detailTxt = transform.Find("ScrollView/Viewport/Content/DetailText").GetComponent<EmojiText>();
		m_playerNameTxt = transform.Find("PlayerNameText").GetComponent<Text>();
		m_tageState = transform.Find("TagState");
		SmallExpressionParseDesc component = transform.GetComponent<SmallExpressionParseDesc>();
		Image component2 = transform.Find("Prefab/EmojiImageItem").GetComponent<Image>();
		m_detailTxt.Init(component, component2);
	}

	public void OnReceiveChatMsg(ChatInfo _1)
	{
		m_showList.Enqueue(_1);
		if (!m_isShowing)
		{
			RefreshChatText();
		}
	}

	public void ClearChatMsg()
	{
		m_showList.Clear();
	}

	private void OnEnable()
	{
		ClearChatMsg();
	}

	private void Update()
	{
		if (m_isShowing)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			int num = 3;
			float num2 = 3f;
			bool flag = m_detailScroll.viewport.rect.size.x < m_detailScroll.content.rect.size.x;
			int num3 = (flag ? 13 : 9);
			if (realtimeSinceStartup - m_showStartTime > (float)num3)
			{
				ShowEnd();
				RefreshChatText();
			}
			else if (((realtimeSinceStartup - m_showStartTime > (float)num) & flag) && m_detailScroll.horizontalNormalizedPosition < 1f)
			{
				m_detailScroll.horizontalNormalizedPosition = (realtimeSinceStartup - m_showStartTime - (float)num) / num2;
			}
		}
	}

	private void RefreshChatText()
	{
		if (m_showList.Count > 0)
		{
			ChatInfo chatInfo = m_showList.Dequeue();
			m_isShowing = true;
			m_showStartTime = Time.realtimeSinceStartup;
			string empty = string.Empty;
			if (chatInfo.m_contentType == ChatContentType.Text)
			{
				empty = (chatInfo as ChatContentText).m_text;
			}
			else
			{
				empty = ((chatInfo.m_contentType != ChatContentType.VoiceFile) ? ("error type: " + chatInfo.m_contentType) : (chatInfo as ChatContentVoiceFile).m_text);
			}
			m_detailTxt.SetActiveSafely(_1: true);
			m_detailTxt.SetContent(empty);
			m_tageState.SetActiveSafely(_1: true);
			m_playerNameTxt.text = chatInfo.m_playerInfo.Name + ":";
		}
	}

	private void ShowEnd()
	{
		m_detailScroll.horizontalNormalizedPosition = 0f;
		m_detailTxt.SetActiveSafely(_1: false);
		m_tageState.SetActiveSafely(_1: false);
		m_playerNameTxt.text = string.Empty;
		m_showStartTime = 0f;
		m_isShowing = false;
	}
}
