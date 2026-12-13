using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomChatUIController : UIControllerBase
{
	private int m_newMessageCount;

	private readonly List<ChatInfo> m_chatItemInfos = new List<ChatInfo>();

	private EmotionGroupUIController m_emotionGroupUIController;

	private bool m_inputFieldIsFocused;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected SmallExpressionParseDesc m_smallExpressionDesc;

	[AutoBind("./Detail/SafetyWarningTip", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_safetyWarningTip;

	[AutoBind("./Detail/SafetyWarningTip/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_safetyWarningCloseButton;

	[AutoBind("./Detail/NewMessageNotice", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_newMessageButton;

	[AutoBind("./Detail/NewMessageNotice/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_newMessageText;

	[AutoBind("./Prefabs/ChatItemManager", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_chatItemManagerPrefab;

	[AutoBind("./Prefabs/LeftChatItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_leftChatItemPrefab;

	[AutoBind("./Prefabs/RightChatItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_rightChatItemPrefab;

	[AutoBind("./Prefabs/SystemChatItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_systemChatItemPrefab;

	[AutoBind("./Prefabs/EmojiImageItem", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_emojiImageItem;

	[AutoBind("./Detail/InputGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_inputFieldGameObject;

	[AutoBind("./Detail/InputGroup/InputField", AutoBindAttribute.InitState.NotInit, false)]
	protected InputField m_inputField;

	[AutoBind("./Detail/InputGroup/SendButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_sendButton;

	[AutoBind("./Detail/InputGroup/EmotionButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_emotionButton;

	[AutoBind("./Detail/EmotionGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_emotionGroup;

	[AutoBind("./Detail/ChatListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_listItemPool;

	[AutoBind("./Detail/ChatListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected ChatLoopVerticalScrollRect m_loopScrollView;

	[AutoBind("./Detail/ChatListScrollView/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_viewportTransform;

	[AutoBind("./Detail/ChatListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_scrollViewItemContent;

	[AutoBind("./Detail/ChatListScrollView/NoneTip", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_noneTip;

	public event Action<UserSummary> EventOnShowPlayerDetail;

	public event Action<LinkTextType, object> EventOnLinkTextClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		PrefabControllerCreater.CreateAllControllers(m_chatItemManagerPrefab);
		PrefabControllerCreater.CreateAllControllers(m_leftChatItemPrefab);
		PrefabControllerCreater.CreateAllControllers(m_rightChatItemPrefab);
		m_emotionGroupUIController = GameObjectUtility.AddControllerToGameObject<EmotionGroupUIController>(m_emotionGroup);
		m_emotionGroupUIController.EventOnExpressionButtonClick += EventOnExpressionSelect;
		EventTriggerListener.Get(m_inputField.gameObject).onClick = OnInputFieldBtnClick;
		m_listItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool.CreatePools();
		SetButtonClickListener("m_newMessageButton", OnNewMessageButtonClick);
		SetButtonClickListener("m_emotionButton", OnEmotionButtonClick);
		SetButtonClickListener("m_safetyWarningCloseButton", OnSafetyTipCloseButtonClick);
	}

	public void ClearAndFocusInputField()
	{
		m_inputField.text = "";
		m_emotionGroupUIController.ShowOrHideExpressionPanel(_1: false);
	}

	public string GetChatMessage()
	{
		return m_inputField.text;
	}

	public void UpdateInfo(List<ChatInfo> _1, int _1, bool _1 = false)
	{
		bool num = _1 || IsScrollViewInEnd();
		m_chatItemInfos.Clear();
		m_chatItemInfos.AddRange(_1);
		m_loopScrollView.totalCount = m_chatItemInfos.Count;
		if (num)
		{
			m_loopScrollView.RefillCellsFromEnd(_1: false);
			NewMessageNotice(0);
		}
		else
		{
			NewMessageNotice(_1);
		}
		m_noneTip.SetActiveSafely(m_chatItemInfos.Count == 0);
	}

	private void EventOnExpressionSelect(int _1)
	{
		m_inputField.text += $"#{_1}";
	}

	private void OnInputFieldBtnClick(GameObject _1)
	{
		if (!m_inputFieldIsFocused)
		{
			m_inputFieldIsFocused = true;
			m_inputField.MoveTextEnd(shift: false);
		}
	}

	private void Update()
	{
		if (m_inputFieldIsFocused && m_inputFieldIsFocused != m_inputField.isFocused)
		{
			m_inputFieldIsFocused = false;
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (_1 == "ChatItemManager")
		{
			ScrollItemBaseUIController component = _1.gameObject.GetComponent<ScrollItemBaseUIController>();
			component.Init(component, _1: false);
			component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnChatItemNeedFill));
		}
	}

	private void OnChatItemNeedFill(UIControllerBase _1)
	{
		ScrollItemBaseUIController scrollItemBaseUIController = _1 as ScrollItemBaseUIController;
		if (scrollItemBaseUIController == null || scrollItemBaseUIController.ItemIndex >= m_chatItemInfos.Count)
		{
			return;
		}
		ChatItemManagerController component = scrollItemBaseUIController.GetComponent<ChatItemManagerController>();
		if (component == null)
		{
			return;
		}
		ChatInfo chatInfo = m_chatItemInfos.get_Item(scrollItemBaseUIController.ItemIndex);
		bool flag = false;
		if (scrollItemBaseUIController.ItemIndex > 0)
		{
			if (m_chatItemInfos.get_Item(scrollItemBaseUIController.ItemIndex - 1) is ChatContentText chatContentText)
			{
				flag = chatInfo.m_sendTime.Subtract(chatContentText.m_sendTime).TotalMinutes >= 2.0;
			}
		}
		else
		{
			flag = true;
		}
		string showChatItemPoolName4Info = GetShowChatItemPoolName4Info(chatInfo);
		if (!component.IsHasNeedChatItemPrefab(showChatItemPoolName4Info))
		{
			if (component.m_childPrefab != null)
			{
				m_listItemPool.ReturnObjectToPool(component.m_childPrefab);
			}
			GameObject objectFromPool = m_listItemPool.GetObjectFromPool(showChatItemPoolName4Info);
			if (objectFromPool != null)
			{
				objectFromPool.transform.SetParent(component.transform, worldPositionStays: false);
				component.m_childPrefabPoolName = showChatItemPoolName4Info;
				component.m_childPrefab = objectFromPool;
			}
		}
		if (!(component.m_childPrefab == null))
		{
			ChatItemUIController component2 = component.m_childPrefab.GetComponent<PlayerChatItemUIController>();
			if (!component2.IsInit)
			{
				component2.Init(m_smallExpressionDesc, m_emojiImageItem);
			}
			component2.EventOnShowPlayerDetailInfo = OnShowPlayerDetailInfo;
			component2.EventOnLinkTextClick = OnLinkTextClick;
			component2.UpdateView(chatInfo, flag, ChatChannelType.Team);
			component.SetActiveSafely(_1: true);
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_loopScrollView.content);
		}
	}

	private string GetShowChatItemPoolName4Info(ChatInfo _1)
	{
		string text = GameStaticVar.gamePlayer._0024ojD();
		if (!(_1.m_playerInfo.UserId == text))
		{
			return "LeftChatItem";
		}
		return "RightChatItem";
	}

	private void OnShowPlayerDetailInfo(UserSummary _1)
	{
		if (EventOnShowPlayerDetail != null)
		{
			EventOnShowPlayerDetail(_1);
		}
	}

	private void OnLinkTextClick(LinkTextType _1, object _1)
	{
		if (EventOnLinkTextClick != null)
		{
			EventOnLinkTextClick(_1, _1);
		}
	}

	private void OnNewMessageButtonClick(UIControllerBase _1)
	{
		m_loopScrollView.RefillCellsFromEnd();
		NewMessageNotice(0);
	}

	private void NewMessageNotice(int _1)
	{
		if (_1 == 0)
		{
			m_newMessageCount = 0;
			m_newMessageButton.SetActiveSafely(_1: false);
			return;
		}
		m_newMessageCount += _1;
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnreadXCountMsg);
		m_newMessageText.text = string.Format(format, m_newMessageCount);
		m_newMessageButton.SetActiveSafely(_1: true);
	}

	private void OnEmotionButtonClick(UIControllerBase _1)
	{
		m_emotionGroupUIController.SwitchExpressionPanel();
	}

	private void OnSafetyTipCloseButtonClick(UIControllerBase _1)
	{
		LocalUserConfig.Instance.Data.ChatSafetyWarningTime = GameStaticVar.playerContext.GetCurrServerTime();
		LocalUserConfig.Instance.Save();
	}

	public bool IsScrollViewInEnd()
	{
		if (m_loopScrollView.normalizedPosition.y < 0f)
		{
			return true;
		}
		GameObject lastGameObjectInViewRect = m_loopScrollView.GetLastGameObjectInViewRect();
		if (lastGameObjectInViewRect == null)
		{
			return true;
		}
		if (lastGameObjectInViewRect.GetComponent<ScrollItemBaseUIController>().ItemIndex >= m_chatItemInfos.Count - 1)
		{
			return true;
		}
		return false;
	}
}
