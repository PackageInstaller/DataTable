using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ExpressionView : UIBaseNode
{
	protected class UIB_UIN_ExpressionView
	{
		public ExButton btnClose { get; protected set; }

		public ExText titleText { get; protected set; }

		public GameObject empty { get; protected set; }

		public ExButton btnRecent { get; protected set; }

		public ExButton btnSort { get; protected set; }

		public ExLoopVerticalScrollRect emojiList { get; protected set; }

		public ExLoopHorizontalScrollRect emojiGroupList { get; protected set; }

		public ExToggleGroup emojiToggleGroup { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExText>("titleText", out var value2);
			titleText = value2;
			__binding.TryGetVariableValue<GameObject>("empty", out var value3);
			empty = value3;
			__binding.TryGetVariableValue<ExButton>("btnRecent", out var value4);
			btnRecent = value4;
			__binding.TryGetVariableValue<ExButton>("btnSort", out var value5);
			btnSort = value5;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("emojiList", out var value6);
			emojiList = value6;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("emojiGroupList", out var value7);
			emojiGroupList = value7;
			__binding.TryGetVariableValue<ExToggleGroup>("emojiToggleGroup", out var value8);
			emojiToggleGroup = value8;
		}
	}

	private LoopScrollAdapter<UIN_EmojiCell> _emojiListAdapter;

	private List<int> _chatEmojiDataList = new List<int>();

	private LoopScrollAdapter<UIN_ChatEmojiGroupCell> _emojiGroupListAdapter;

	private List<CfgChatEmojiLabel> _chatEmojiLabelList;

	private Action<int> _sendEmoji;

	protected UIB_UIN_ExpressionView ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ExpressionView();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_emojiListAdapter = InitLoopScroll<UIN_EmojiCell>(ui.emojiList, OnEmojiItemChanged);
		_emojiGroupListAdapter = InitLoopScroll<UIN_ChatEmojiGroupCell>(ui.emojiGroupList, OnEmojiGroupChanged);
		_emojiGroupListAdapter.InitSelector(UnitSelectType.ByExToggle, OnEmojiGroupSelected);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(OnClickClose);
		ui.btnRecent.onClick.AddListener(OnClickRecent);
		ui.btnSort.onClick.AddListener(OnClickSort);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(Action<int> sendEmoji)
	{
		Show();
		_sendEmoji = sendEmoji;
		_chatEmojiLabelList = Singleton<ChatModule>.Instance.GetUnlockChatEmojiLabelList();
		_emojiGroupListAdapter.RefillCells(_chatEmojiLabelList.Count);
		IReadOnlyList<int> recentEmojiList = Singleton<ChatModule>.Instance.GetRecentEmojiList();
		ui.btnRecent.SetSelectState(recentEmojiList.Count > 0, needNotify: false);
		if (recentEmojiList.Count > 0)
		{
			_chatEmojiDataList.Clear();
			_chatEmojiDataList.AddRange(recentEmojiList);
			if (_chatEmojiDataList.Count > 0)
			{
				ui.emojiToggleGroup.SetAllTogglesOff();
				ShowEmojiContent();
			}
		}
	}

	private void OnEmojiItemChanged(UIN_EmojiCell cell, int index)
	{
		cell.SetData(_chatEmojiDataList.get_Item(index), ClickEmojiCallBack);
	}

	private void ClickEmojiCallBack(int emojiId)
	{
		_sendEmoji?.Invoke(emojiId);
	}

	private void OnEmojiGroupChanged(UIN_ChatEmojiGroupCell toggle, int index)
	{
		toggle.SetData(_chatEmojiLabelList.get_Item(index).Id);
	}

	private void OnEmojiGroupSelected(int index, UIN_ChatEmojiGroupCell toggle, bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		ui.btnRecent.SetSelectState(isSelected: false, needNotify: false);
		int id = _chatEmojiLabelList.get_Item(index).Id;
		if (TableCenter.chatEmoji.emojiGroupMap.TryGetValue(id, out var value))
		{
			ui.titleText.text = TableCenter.chatEmojiLabel.Get(id).Name;
			_chatEmojiDataList.Clear();
			foreach (int item in value)
			{
				if (Singleton<ChatModule>.Instance.CheckEmojiUnlock(item))
				{
					_chatEmojiDataList.Add(item);
				}
			}
			ShowEmojiContent();
		}
		else
		{
			LogGame.LogError("表情组 配置错误");
		}
	}

	private void ShowEmojiContent()
	{
		if (_chatEmojiDataList != null && _chatEmojiDataList.Count > 0)
		{
			ui.empty.SetActive(value: false);
			_emojiListAdapter.RefillCells(_chatEmojiDataList.Count);
		}
		else
		{
			_emojiListAdapter.RefillCells(0);
			ui.empty.SetActive(value: true);
		}
	}

	private void OnClickRecent()
	{
		ui.titleText.text = APIUIChat.GetRecentEmojiString();
		ui.emojiToggleGroup.SetAllTogglesOff();
		_chatEmojiDataList.Clear();
		_chatEmojiDataList.AddRange(Singleton<ChatModule>.Instance.GetRecentEmojiList());
		ShowEmojiContent();
		ui.btnRecent.SetSelectState(isSelected: true, needNotify: false);
	}

	private void OnClickSort()
	{
		OpenUI<UIChatEmojiSort>();
	}

	private void OnClickClose()
	{
		Hide();
	}
}
