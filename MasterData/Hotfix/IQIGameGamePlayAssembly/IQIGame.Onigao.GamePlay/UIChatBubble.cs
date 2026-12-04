using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIChatBubble : UIBaseWindow
{
	protected class UIB_UIChatBubble
	{
		public ExLoopVerticalScrollRect chatBubbleList { get; protected set; }

		public RectTransform bubble_Icon { get; protected set; }

		public ExText bubble_Text { get; protected set; }

		public GameObject lockObj { get; protected set; }

		public GameObject unLock { get; protected set; }

		public ExButton btnUnlock { get; protected set; }

		public ExText text_Desc { get; protected set; }

		public GameObject text_Use { get; protected set; }

		public ExButton btnUse { get; protected set; }

		public ExButton btnClose { get; protected set; }

		public ExText btnUnlockText { get; protected set; }

		public GameObject commonPlayerHead { get; protected set; }

		public ExText textPlayerName { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("chatBubbleList", out var value);
			chatBubbleList = value;
			__binding.TryGetVariableValue<RectTransform>("bubble_Icon", out var value2);
			bubble_Icon = value2;
			__binding.TryGetVariableValue<ExText>("bubble_Text", out var value3);
			bubble_Text = value3;
			__binding.TryGetVariableValue<GameObject>("lockObj", out var value4);
			lockObj = value4;
			__binding.TryGetVariableValue<GameObject>("unLock", out var value5);
			unLock = value5;
			__binding.TryGetVariableValue<ExButton>("btnUnlock", out var value6);
			btnUnlock = value6;
			__binding.TryGetVariableValue<ExText>("text_Desc", out var value7);
			text_Desc = value7;
			__binding.TryGetVariableValue<GameObject>("text_Use", out var value8);
			text_Use = value8;
			__binding.TryGetVariableValue<ExButton>("btnUse", out var value9);
			btnUse = value9;
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value10);
			btnClose = value10;
			__binding.TryGetVariableValue<ExText>("btnUnlockText", out var value11);
			btnUnlockText = value11;
			__binding.TryGetVariableValue<GameObject>("commonPlayerHead", out var value12);
			commonPlayerHead = value12;
			__binding.TryGetVariableValue<ExText>("textPlayerName", out var value13);
			textPlayerName = value13;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIChatBubble",
		parentPath = "UIChat/Chat",
		layer = EUILayer.Normal
	};

	private LoopScrollAdapter<UIN_ChatBubbleCell> _chatBubbleList;

	private UIN_CommonPlayerHead _commonPlayerHead;

	private List<CfgChatFrame> _chatBubbleDataList;

	private int _currentSelectIndex = -1;

	private int _frameLoadVersion;

	private Dictionary<string, GameObject> _chatFrameDict = new Dictionary<string, GameObject>();

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIChatBubble ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIChatBubble();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_chatBubbleList = InitLoopScroll<UIN_ChatBubbleCell>(ui.chatBubbleList, OnBubbleChange);
		_chatBubbleList.InitSelector(UnitSelectType.ByExToggle, OnBubbleSelected);
		_commonPlayerHead = InitChildNode<UIN_CommonPlayerHead>(ui.commonPlayerHead, showFollowParent: true);
	}

	protected override void OnShow(UIBaseData data)
	{
		ShowPlayerPreview();
		_chatBubbleDataList = new List<CfgChatFrame>();
		IReadOnlyList<CfgChatFrame> dataList = TableCenter.chatFrame.DataList;
		for (int i = 0; i < dataList.Count; i++)
		{
			CfgChatFrame cfgChatFrame = dataList.get_Item(i);
			if (cfgChatFrame.IsLockShow || Singleton<ChatModule>.Instance.IsUnlockChatFrame(cfgChatFrame.Id))
			{
				_chatBubbleDataList.Add(cfgChatFrame);
			}
		}
		_chatBubbleList.RefillCells(_chatBubbleDataList.Count);
	}

	protected override void OnHide()
	{
		_frameLoadVersion++;
		if (_chatFrameDict != null)
		{
			foreach (KeyValuePair<string, GameObject> item in _chatFrameDict)
			{
				Object.Destroy(item.Value);
			}
			_chatFrameDict.Clear();
		}
		_chatBubbleDataList.Clear();
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnUnlock.onClick.AddListener(OnClickUnlock);
		ui.btnUse.onClick.AddListener(OnClickUse);
		ui.btnClose.onClick.AddListener(OnClickClose);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_frameLoadVersion++;
	}

	private async UniTaskVoid LoadFrame(CfgChatFrame cfg)
	{
		int loadVersion = ++_frameLoadVersion;
		foreach (GameObject value in _chatFrameDict.Values)
		{
			value.SetActive(value: false);
		}
		string chatFramePath = cfg.LeftPrefabName_fullPath;
		if (_chatFrameDict.ContainsKey(chatFramePath))
		{
			GameObject gameObject = _chatFrameDict.get_Item(chatFramePath);
			SetPreviewText(gameObject);
			gameObject.SetActive(value: true);
			return;
		}
		GameObject gameObject2 = await Singleton<ChatModule>.Instance.GetChatFrame(chatFramePath);
		if (loadVersion == _frameLoadVersion && isActive && !isDisposed && !(gameObject2 == null))
		{
			GameObject gameObject3 = Object.Instantiate(gameObject2, ui.bubble_Icon);
			SetPreviewText(gameObject3);
			_chatFrameDict.set_Item(chatFramePath, gameObject3);
		}
	}

	private void ShowPlayerPreview()
	{
		_commonPlayerHead.RefreshCurPlayer();
		_commonPlayerHead.ShowLevel(show: true);
		ui.textPlayerName.text = GameDataCenter.PlayerData.playerName;
	}

	private void SetPreviewText(GameObject chatFrame)
	{
		chatFrame.transform.Find("Text").GetComponent<Text>().text = APIUIChat.CHAT_BUBBLE_PREVIEW_TEXT;
	}

	private void ShowBubbleInfo(CfgChatFrame cfg)
	{
		LoadFrame(cfg).Forget();
		ui.bubble_Text.text = cfg.Name;
		bool flag = Singleton<ChatModule>.Instance.IsUnlockChatFrame(cfg.Id);
		bool flag2 = GameDataCenter.PlayerData.chatFrame == cfg.Id;
		if (GameDataCenter.PlayerData.chatFrame <= 0)
		{
			flag2 = cfg.Id == APIUIChat.DEFAULT_CHAT_FRAME;
		}
		ui.text_Desc.text = cfg.Desc;
		ui.btnUnlockText.text = cfg.LockDescribtion;
		ui.lockObj.SetActive(!flag && !flag2);
		ui.unLock.SetActive(flag && !flag2);
		ui.text_Use.SetActive(flag2);
	}

	private void OnBubbleChange(UIN_ChatBubbleCell cell, int index)
	{
		cell.SetData(_chatBubbleDataList.get_Item(index));
	}

	private void OnBubbleSelected(int index, UIN_ChatBubbleCell cell, bool isOn)
	{
		if (isOn)
		{
			_currentSelectIndex = index;
			ShowBubbleInfo(_chatBubbleDataList.get_Item(index));
		}
	}

	private void OnClickUnlock()
	{
	}

	private void OnClickUse()
	{
		UseBubble().Forget();
	}

	private async UniTaskVoid UseBubble()
	{
		if (_currentSelectIndex >= 0)
		{
			CfgChatFrame cfg = _chatBubbleDataList.get_Item(_currentSelectIndex);
			if (Singleton<ChatModule>.Instance.IsUnlockChatFrame(cfg.Id) && (await PlayerModule.NetCore.CS_setChatFrame(cfg.Id)).IsSuccess)
			{
				GameDataCenter.PlayerData.chatFrame = cfg.Id;
				ShowBubbleInfo(cfg);
				_chatBubbleList.RefreshCells();
			}
		}
	}

	private void OnClickClose()
	{
		Close();
	}
}
