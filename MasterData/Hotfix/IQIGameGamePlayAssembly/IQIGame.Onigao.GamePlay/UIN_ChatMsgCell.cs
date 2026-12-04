using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChatMsgCell : UIBaseNode
{
	protected class UIB_UIN_ChatMsgCell
	{
		public GameObject commonPlayerHead { get; protected set; }

		public ExButton playerBtn { get; protected set; }

		public GameObject textContent { get; protected set; }

		public GameObject emojiContent { get; protected set; }

		public GameObject voiceContent { get; protected set; }

		public ExText titleText { get; protected set; }

		public GameObject emoji { get; protected set; }

		public GameObject friendTag { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("commonPlayerHead", out var value);
			commonPlayerHead = value;
			__binding.TryGetVariableValue<ExButton>("playerBtn", out var value2);
			playerBtn = value2;
			__binding.TryGetVariableValue<GameObject>("textContent", out var value3);
			textContent = value3;
			__binding.TryGetVariableValue<GameObject>("emojiContent", out var value4);
			emojiContent = value4;
			__binding.TryGetVariableValue<GameObject>("voiceContent", out var value5);
			voiceContent = value5;
			__binding.TryGetVariableValue<ExText>("titleText", out var value6);
			titleText = value6;
			__binding.TryGetVariableValue<GameObject>("emoji", out var value7);
			emoji = value7;
			friendTag = __binding.GetVariableByName("friendTag")?.GetValue<GameObject>();
		}
	}

	private UIN_CommonPlayerHead _commonPlayerHead;

	private SChatPOD _chatPod;

	private bool _isLeft;

	private UIN_EmojiCell _emoji;

	private Dictionary<string, GameObject> _chatFrameDict = new Dictionary<string, GameObject>();

	protected UIB_UIN_ChatMsgCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChatMsgCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_emoji = InitChildNode<UIN_EmojiCell>(ui.emoji, showFollowParent: true);
		_commonPlayerHead = InitChildNode<UIN_CommonPlayerHead>(ui.commonPlayerHead, showFollowParent: true);
		isUpdate = true;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_chatPod = null;
		if (_chatFrameDict == null)
		{
			return;
		}
		foreach (KeyValuePair<string, GameObject> item in _chatFrameDict)
		{
			Object.Destroy(item.Value);
		}
		_chatFrameDict.Clear();
	}

	protected override void AddUGUIListener()
	{
		ui.playerBtn.onClick.AddListener(OnClickHead);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void SetData(SChatPOD chatPod, bool left)
	{
		Show();
		_chatPod = chatPod;
		_isLeft = left;
		ui.friendTag?.SetActive(value: false);
		if (chatPod.sender != null)
		{
			_commonPlayerHead.SetData(chatPod.sender.avatar, chatPod.sender.avatarFrame, chatPod.sender.level);
			if (_isLeft)
			{
				FriendPOD friendData = Singleton<FriendModule>.Instance.GetFriendData(chatPod.sender.pid);
				ui.friendTag?.SetActive(friendData != null);
				if (friendData != null && !string.IsNullOrEmpty(friendData.remark))
				{
					ui.titleText.text = friendData.playerName + "<color=#D9852B>(" + friendData.remark + ")</color>";
				}
				else
				{
					ui.titleText.text = chatPod.sender.playerName;
				}
			}
			else
			{
				ui.titleText.text = chatPod.sender.playerName;
			}
		}
		ui.textContent.SetActive(chatPod.type == ChatType.TEXT);
		ui.emojiContent.SetActive(chatPod.type == ChatType.EMOJI);
		if (chatPod.type == ChatType.TEXT)
		{
			int num = ((chatPod.sender != null) ? chatPod.sender.chatFrame : 0);
			if (num == 0)
			{
				num = APIUIChat.DEFAULT_CHAT_FRAME;
			}
			CfgChatFrame cfgChatFrame = TableCenter.chatFrame.Get(num);
			string chatFramePath = (left ? cfgChatFrame.LeftPrefabName_fullPath : cfgChatFrame.RightPrefabName_fullPath);
			LoadChatFrameContent(chatPod, chatFramePath).Forget();
		}
		else if (chatPod.type == ChatType.EMOJI)
		{
			int emojiId = int.Parse(chatPod.content);
			_emoji.SetData(emojiId);
		}
	}

	private async UniTask LoadChatFrameContent(SChatPOD chatPod, string chatFramePath)
	{
		foreach (GameObject value2 in _chatFrameDict.Values)
		{
			if (value2 != null)
			{
				value2.SetActive(value: false);
			}
		}
		if (_chatFrameDict.TryGetValue(chatFramePath, out var value) && value != null)
		{
			value.transform.Find("Text").GetComponent<Text>().text = chatPod.content;
			value.SetActive(value: true);
			return;
		}
		GameObject gameObject = await Singleton<ChatModule>.Instance.GetChatFrame(chatFramePath);
		if (_chatPod == chatPod && !isDisposed && !(gameObject == null) && !(ui?.textContent == null))
		{
			if (_chatFrameDict.TryGetValue(chatFramePath, out value) && value != null)
			{
				value.transform.Find("Text").GetComponent<Text>().text = chatPod.content;
				value.SetActive(value: true);
			}
			else
			{
				GameObject gameObject2 = Object.Instantiate(gameObject, ui.textContent.transform);
				gameObject2.transform.Find("Text").GetComponent<Text>().text = chatPod.content;
				_chatFrameDict.set_Item(chatFramePath, gameObject2);
			}
		}
	}

	private void OnClickHead()
	{
		if (_chatPod.sender.pid != GameDataCenter.PlayerData.pid)
		{
			Singleton<PlayerProfileModule>.Instance.ViewPlayerProfile(_chatPod.sender.gameServerId, _chatPod.sender.pid, _chatPod.Clone()).Forget();
		}
	}
}
