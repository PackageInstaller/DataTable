using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIFriend : UIBaseWindow
{
	protected class UIB_UIFriend
	{
		public GameObject topLeftBack { get; protected set; }

		public GameObject friend_List { get; protected set; }

		public GameObject friend_Application { get; protected set; }

		public GameObject friend_Search { get; protected set; }

		public GameObject friend_Shield { get; protected set; }

		public GameObject toggleGroups { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<GameObject>("friend_List", out var value2);
			friend_List = value2;
			__binding.TryGetVariableValue<GameObject>("friend_Application", out var value3);
			friend_Application = value3;
			__binding.TryGetVariableValue<GameObject>("friend_Search", out var value4);
			friend_Search = value4;
			__binding.TryGetVariableValue<GameObject>("friend_Shield", out var value5);
			friend_Shield = value5;
			__binding.TryGetVariableValue<GameObject>("toggleGroups", out var value6);
			toggleGroups = value6;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIFriend",
		layer = EUILayer.Normal
	};

	private int _indexCurrTab;

	private UIFriend_List uiFriendList;

	private UIFriend_Application uiFriendApplication;

	private UIFriend_Search uIFriend_Search;

	private UIFriend_Shield uIFriendShield;

	private PrearrangedListAdapter<UIN_CommonToggleOn> _tabls;

	private UIBaseNode _currentChildView;

	public override IUICreateConfig createConfig => _createConfig;

	private UD_Friend _udFriend => _data as UD_Friend;

	protected UIB_UIFriend ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIFriend();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_tabls = InitPrearrangedList<UIN_CommonToggleOn>(ui.toggleGroups, OnTabChanges);
		_tabls.InitSelector(UnitSelectType.ByExToggle, OnTabSelected);
		uiFriendList = InitChildNode<UIFriend_List>(ui.friend_List);
		uiFriendApplication = InitChildNode<UIFriend_Application>(ui.friend_Application);
		uIFriend_Search = InitChildNode<UIFriend_Search>(ui.friend_Search);
		uIFriendShield = InitChildNode<UIFriend_Shield>(ui.friend_Shield);
	}

	protected override void OnShow(UIBaseData data)
	{
		_indexCurrTab = 0;
		if (_udFriend != null)
		{
			_indexCurrTab = _udFriend.index;
		}
		int length = Enum.GetValues(typeof(FriendSystemType)).Length;
		_tabls.RefillCells(length, _indexCurrTab);
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnTabSelected(int index, UIN_CommonToggleOn node, bool isOn)
	{
		if (isOn)
		{
			_indexCurrTab = index;
			RefreshPanel();
		}
	}

	private void OnTabChanges(UIN_CommonToggleOn cell, int index)
	{
		cell.Show(index);
	}

	private void RefreshPanel()
	{
		_currentChildView?.Hide();
		_currentChildView = null;
		switch ((FriendSystemType)_indexCurrTab)
		{
		case FriendSystemType.friendList:
			_currentChildView = uiFriendList;
			break;
		case FriendSystemType.friendApplication:
			_currentChildView = uiFriendApplication;
			break;
		case FriendSystemType.friendSearch:
			_currentChildView = uIFriend_Search;
			break;
		case FriendSystemType.friendShield:
			_currentChildView = uIFriendShield;
			break;
		}
		_currentChildView?.Show();
	}
}
