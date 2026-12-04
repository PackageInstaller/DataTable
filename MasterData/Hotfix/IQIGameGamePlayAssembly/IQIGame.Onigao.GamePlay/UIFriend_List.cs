using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIFriend_List : UIBaseNode
{
	protected class UIB_UIFriend_List
	{
		public ExLoopVerticalScrollRect loopVSRFriendList { get; protected set; }

		public GameObject empty { get; protected set; }

		public ExText friendNum { get; protected set; }

		public ExText totalFriendNum { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVSRFriendList", out var value);
			loopVSRFriendList = value;
			__binding.TryGetVariableValue<GameObject>("empty", out var value2);
			empty = value2;
			__binding.TryGetVariableValue<ExText>("friendNum", out var value3);
			friendNum = value3;
			__binding.TryGetVariableValue<ExText>("totalFriendNum", out var value4);
			totalFriendNum = value4;
		}
	}

	private LoopScrollAdapter<UI_FriendListMould> friendCells;

	protected UIB_UIFriend_List ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public List<FriendPOD> friendList { get; set; } = new List<FriendPOD>();

	protected override void BeforeInit()
	{
		ui = new UIB_UIFriend_List();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		friendCells = InitLoopScroll<UI_FriendListMould>(ui.loopVSRFriendList, OnFriendListChanged);
	}

	protected override void OnShow()
	{
		ui.empty.SetActive(value: false);
		UpdateFriendCells();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.FriendChanged, OnFriendChanged);
	}

	protected override void OnDispose()
	{
		friendList = null;
	}

	private void OnFriendChanged()
	{
		if (isActive)
		{
			UpdateFriendCells();
		}
	}

	private void InitDataList()
	{
		friendList.Clear();
		foreach (KeyValuePair<long, FriendPOD> friendListDatum in Singleton<FriendModule>.Instance.GetFriendListData())
		{
			friendList.Add(friendListDatum.Value);
		}
		friendList.Sort(FriendModuleExtensions.CompareFriendDisplayOrder);
	}

	private void OnFriendListChanged(UI_FriendListMould module, int arg2)
	{
		FriendPOD data = friendList.get_Item(arg2);
		module.Show(data);
	}

	private void UpdateFriendCells()
	{
		InitDataList();
		friendCells.RefillCells(friendList.Count);
		ui.empty.SetActive(friendList.Count == 0);
		ui.friendNum.text = friendList.Count.ToString();
		ui.totalFriendNum.text = $"/{TableCenter.global.FriendParam.get_Item(0)}";
	}
}
