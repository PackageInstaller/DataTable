using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using Model;
using ProtoObject;
using TMPro;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class IngameChatPanelController : APanelController
{
	private HudState _hudState = HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI | HudState.FullScreenHideUI;

	private MonoIngameChatPanelController monoData;

	private RectTransform rect_root;

	private ModelChat _modelChat;

	private CHAT_CHANNEL_TYPE m_curType;

	private List<int> m_quickMsgList;

	private List<ChatEmojiCfg> m_emojiList;

	private List<ChatEmojiCfg> m_actionList;

	private List<UserChatMsg> m_chatMsgList;

	private const int MaxTxtWidth = 324;

	private const int BaseChatMsgWeight = 328;

	private const int BaseChatMsgHeight = 66;

	private const int EmojiSize = 64;

	public RectTransform targetTransform;

	public RectTransform panelTransform;

	public float margin = 50f;

	public float horizontalSpacing = 20f;

	private const int CharacterLimit = 40;

	protected override void OnInit()
	{
		base.OnInit();
		_modelChat = ModelFacade4All.GetModel<ModelChat>();
	}

	protected override void OnOpen()
	{
		if (Data != null)
		{
			InGameChatPanelParam inGameChatPanelParam = Data as InGameChatPanelParam;
			targetTransform = inGameChatPanelParam.targetCast as RectTransform;
			panelTransform = monoData.rectPanel;
			UIUtils.CalculateUIPanelPosition(rect_root, panelTransform, targetTransform, horizontalSpacing, margin);
		}
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		Signals.Get<OnOpenChatPanel>().Dispatch(arg1: true);
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		Signals.Get<OnOpenChatPanel>().Dispatch(arg1: false);
	}

	protected override void OnShow()
	{
		Signals.Get<ChatSelectQuickSignal>().AddListener(OnSelectQuick);
		Signals.Get<ChatSelectEmojiSignal>().AddListener(OnSelectEmoji);
		Signals.Get<RefreshChatData>().AddListener(OnRefreshChatData);
		if (monoData.toggleQuick.GetIsOn())
		{
			OnToggleQuickClick(isOn: true);
		}
		else
		{
			monoData.toggleQuick.SetIsOn(isOn: true);
		}
	}

	protected override void OnHide()
	{
		Signals.Get<ChatSelectQuickSignal>().RemoveListener(OnSelectQuick);
		Signals.Get<ChatSelectEmojiSignal>().RemoveListener(OnSelectEmoji);
		Signals.Get<RefreshChatData>().RemoveListener(OnRefreshChatData);
	}

	public override void OnMonitoredHudStateChange()
	{
		base.OnMonitoredHudStateChange();
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	private void UpdateChatMsg(bool isIncre = false)
	{
		monoData.scrollMsg.SetItemSizeFunc(CalcuTxtRect);
		if (isIncre)
		{
			if (monoData.scrollMsg.CanItemSeen(monoData.scrollMsg.DataCount - 1))
			{
				monoData.scrollMsg.UpdateDataIncrementally();
				monoData.scrollMsg.ScrollToEnd();
			}
			else
			{
				monoData.scrollMsg.UpdateDataIncrementally();
			}
		}
		else
		{
			monoData.scrollMsg.UpdateScrollView(m_chatMsgList);
			monoData.scrollMsg.ScrollToEnd();
		}
	}

	private void OnRefreshChatData(int iType, uint uid)
	{
		switch ((CHAT_CHANNEL_TYPE)iType)
		{
		case CHAT_CHANNEL_TYPE.Friend:
			if (m_curType == CHAT_CHANNEL_TYPE.Friend)
			{
				UpdateChatMsg(isIncre: true);
			}
			break;
		case CHAT_CHANNEL_TYPE.Ds:
		case CHAT_CHANNEL_TYPE.Camp:
			if (m_curType == CHAT_CHANNEL_TYPE.Null)
			{
				UpdateChatMsg(isIncre: true);
			}
			break;
		}
	}

	private void OnSelectQuick(int id)
	{
		if (id > 0)
		{
			ChatMsgContent content = _modelChat.GenChatMsgContent(4, id);
			SendChatMsg(content);
		}
	}

	private void OnSelectEmoji(int id)
	{
		if (id > 0)
		{
			ChatMsgContent content = _modelChat.GenChatMsgContent(2, id);
			SendChatMsg(content);
		}
	}

	private void OnToggleQuickClick(bool isOn)
	{
		UIUtils.SetActive(monoData.grpBottom.gameObject, isOn);
		monoData.grpRight.GetComponent<UILayoutGroup>().RefreshLayout();
		if (!isOn)
		{
			return;
		}
		m_curType = CHAT_CHANNEL_TYPE.Null;
		UIUtils.SetActive(monoData.scrollMsg.gameObject, flag: false);
		UIUtils.SetActive(monoData.scrollQuick.gameObject, flag: true);
		UIUtils.SetActive(monoData.scrollEmoji.gameObject, flag: false);
		UIUtils.SetActive(monoData.scrollAction.gameObject, flag: false);
		if (m_quickMsgList == null)
		{
			int gameMode = 0;
			GameFaceDataComponent gameFaceDataComponent = MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetSingletonComponent<GameFaceDataComponent>(createNew: false);
			if (gameFaceDataComponent != null)
			{
				gameMode = gameFaceDataComponent.Net_ModeId;
			}
			m_quickMsgList = _modelChat.GetQuickMsgList(eChatCfgType.Team, eChatGameStage.InGame, gameMode);
			monoData.scrollQuick.UpdateScrollView(m_quickMsgList);
		}
	}

	private void OnToggleHistoryClick(bool isOn)
	{
		UIUtils.SetActive(monoData.grpBottom.gameObject, isOn);
		monoData.grpRight.GetComponent<UILayoutGroup>().RefreshLayout();
		if (isOn)
		{
			m_curType = CHAT_CHANNEL_TYPE.Null;
			UIUtils.SetActive(monoData.scrollMsg.gameObject, flag: true);
			UIUtils.SetActive(monoData.scrollQuick.gameObject, flag: false);
			UIUtils.SetActive(monoData.scrollEmoji.gameObject, flag: false);
			UIUtils.SetActive(monoData.scrollAction.gameObject, flag: false);
			PublicChatBox inGameChatData = _modelChat.GetInGameChatData();
			m_chatMsgList = inGameChatData.chatLog;
			UpdateChatMsg();
		}
	}

	private void OnToggleEmojiClick(bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		m_curType = CHAT_CHANNEL_TYPE.Null;
		UIUtils.SetActive(monoData.scrollMsg.gameObject, flag: false);
		UIUtils.SetActive(monoData.scrollQuick.gameObject, flag: false);
		UIUtils.SetActive(monoData.scrollEmoji.gameObject, flag: true);
		UIUtils.SetActive(monoData.scrollAction.gameObject, flag: false);
		if (m_emojiList != null)
		{
			return;
		}
		m_emojiList = CollectionPool<List<ChatEmojiCfg>, ChatEmojiCfg>.Get();
		m_emojiList.Clear();
		List<int> ownedDecorationByType = ModelFacade4All.GetModel<ModelDecoration>().GetOwnedDecorationByType(9);
		if (ownedDecorationByType != null)
		{
			for (int i = 0; i < ownedDecorationByType.Count; i++)
			{
				int num = ownedDecorationByType.get_Item(i);
				DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(num);
				if (decorationConfig != null)
				{
					ChatEmojiCfg item = new ChatEmojiCfg
					{
						decorationId = num,
						displayIcon = decorationConfig.Icon,
						order = decorationConfig.Order,
						type = decorationConfig.Type,
						key = decorationConfig.RelevanceId
					};
					m_emojiList.Add(item);
				}
			}
			m_emojiList.Sort(EmojiSort);
		}
		monoData.scrollEmoji.UpdateScrollView(m_emojiList);
	}

	private void OnToggleActionClick(bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		m_curType = CHAT_CHANNEL_TYPE.Null;
		UIUtils.SetActive(monoData.scrollMsg.gameObject, flag: false);
		UIUtils.SetActive(monoData.scrollQuick.gameObject, flag: false);
		UIUtils.SetActive(monoData.scrollEmoji.gameObject, flag: false);
		UIUtils.SetActive(monoData.scrollAction.gameObject, flag: true);
		if (m_actionList != null)
		{
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity == null)
		{
			return;
		}
		RoleAndWeaponSkinComponent component = entity.GetComponent<RoleAndWeaponSkinComponent, Game>();
		if (component == null)
		{
			return;
		}
		List<int> ownedDecorationByType = ModelFacade4All.GetModel<ModelDecoration>().GetOwnedDecorationByType(8);
		if (ownedDecorationByType == null || ownedDecorationByType.Count == 0)
		{
			return;
		}
		m_actionList = CollectionPool<List<ChatEmojiCfg>, ChatEmojiCfg>.Get();
		for (int i = 0; i < ownedDecorationByType.Count; i++)
		{
			int num = ownedDecorationByType.get_Item(i);
			DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(num);
			if (decorationConfig != null)
			{
				int num2 = component.EmotesAnimList.IndexOf(decorationConfig.RelevanceId);
				if (num2 >= 0)
				{
					ChatEmojiCfg item = new ChatEmojiCfg
					{
						decorationId = num,
						displayIcon = decorationConfig.Icon,
						order = decorationConfig.Order,
						type = decorationConfig.Type,
						key = num2
					};
					m_actionList.Add(item);
				}
			}
		}
		m_actionList.Sort(EmojiSort);
		monoData.scrollAction.UpdateScrollView(m_actionList);
	}

	private void OnToggleFriendClick(bool isOn)
	{
		if (isOn)
		{
			m_curType = CHAT_CHANNEL_TYPE.Friend;
			UIUtils.SetActive(monoData.scrollMsg.gameObject, flag: true);
			UIUtils.SetActive(monoData.scrollQuick.gameObject, flag: false);
			UIUtils.SetActive(monoData.scrollEmoji.gameObject, flag: false);
			UIUtils.SetActive(monoData.scrollAction.gameObject, flag: false);
			m_chatMsgList = _modelChat.GetNewPrivateChatLog();
			UpdateChatMsg();
		}
	}

	private void OnBtnMicphoneClick()
	{
	}

	private void OnSendMsg(string content)
	{
		if (!string.IsNullOrWhiteSpace(monoData.inputTxt.text))
		{
			ChatMsgContent content2 = _modelChat.GenChatMsgContent(content);
			SendChatMsg(content2);
		}
	}

	private void SendChatMsg(ChatMsgContent content)
	{
		_modelChat.SencMsg2Room(CHAT_CHANNEL_TYPE.Camp, content);
		monoData.inputTxt.text = string.Empty;
		CloseRequest(this);
	}

	private int EmojiSort(ChatEmojiCfg a, ChatEmojiCfg b)
	{
		if (a.order != b.order)
		{
			return a.order - b.order;
		}
		return a.decorationId - b.decorationId;
	}

	private Vector2 CalcuTxtRect(int index)
	{
		Vector2 result = new Vector2(328f, 66f);
		UserChatMsg userChatMsg = m_chatMsgList.get_Item(index);
		result.y += GetChatMsgHeight(userChatMsg.msgType, userChatMsg.cfgId, userChatMsg.content);
		return result;
	}

	private float GetChatMsgHeight(short msgType, int cfgId, string content)
	{
		float result = 0f;
		switch (msgType)
		{
		case 1:
		{
			Vector2 vector2 = new Vector2(324f, float.PositiveInfinity);
			result = monoData.txtCalcu.GetPreferredValues(content, vector2.x, vector2.y).y;
			break;
		}
		case 2:
			result = 64f;
			break;
		case 4:
		{
			ChatQuickMsgConfig chatQuickMsgConfig = PbConfigManager.GetTables().TbChatQuickMsgConfig.Get(cfgId);
			if (chatQuickMsgConfig.Content.HasValue)
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)chatQuickMsgConfig.Content.Value, out var value);
				Vector2 vector = new Vector2(324f, float.PositiveInfinity);
				result = monoData.txtCalcu.GetPreferredValues(value, vector.x, vector.y).y;
			}
			break;
		}
		}
		return result;
	}

	private char OnValidateInput(string text, int charIndex, char addedChar)
	{
		if (UIUtils.IsEmoji(addedChar))
		{
			Debug.Log("表情符号被过滤");
			return '\0';
		}
		int num = UIUtils.CalculateMixedLength(text);
		int num2 = ((!UIUtils.IsChinese(addedChar)) ? 1 : 2);
		if (num + num2 > 40)
		{
			return '\0';
		}
		return addedChar;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoIngameChatPanelController>();
			rect_root = monoData.Root.GetComponent<RectTransform>();
		}
	}

	protected override void AddListeners()
	{
		monoData.toggleQuick.onValueChanged.AddListener(OnToggleQuickClick);
		monoData.toggleHistory.onValueChanged.AddListener(OnToggleHistoryClick);
		monoData.toggleEmoji.onValueChanged.AddListener(OnToggleEmojiClick);
		monoData.toggleAction.onValueChanged.AddListener(OnToggleActionClick);
		monoData.toggleFriend.onValueChanged.AddListener(OnToggleFriendClick);
		monoData.inputTxt.onSubmit.AddListener(OnSendMsg);
		monoData.inputTxt.onEndEdit.AddListener(OnSendMsg);
		monoData.inputTxt.characterValidation = TMP_InputField.CharacterValidation.CustomValidator;
		monoData.inputTxt.onValidateInput = OnValidateInput;
	}

	protected override void RemoveListeners()
	{
		monoData.toggleQuick.onValueChanged.RemoveListener(OnToggleQuickClick);
		monoData.toggleHistory.onValueChanged.RemoveListener(OnToggleHistoryClick);
		monoData.toggleEmoji.onValueChanged.RemoveListener(OnToggleEmojiClick);
		monoData.toggleAction.onValueChanged.RemoveListener(OnToggleActionClick);
		monoData.toggleFriend.onValueChanged.RemoveListener(OnToggleFriendClick);
		monoData.inputTxt.onSubmit.RemoveListener(OnSendMsg);
		monoData.inputTxt.onEndEdit.RemoveListener(OnSendMsg);
		monoData.inputTxt.onValidateInput = null;
	}
}
