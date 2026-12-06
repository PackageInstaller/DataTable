using System;
using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIPage_FriendBlack : MonoBehaviour
{
	public NewCommonLoopScrollList scrollList;

	public Transform trans_noFriend;

	public UIInst_Sort uiInst_sort;

	public UILabel label_friendCount;

	private List<ProtoData_Friend__brief> _showFriendList;

	private void Awake()
	{
		scrollList.refreshFunc = RefreshFriendItem;
	}

	public void Hide()
	{
		GLMisc.SetActive(transform, in_enable: false);
	}

	public void InitPanel(List<ProtoData_Friend__brief> friendList)
	{
		GLMisc.SetActive(transform, in_enable: true);
		_showFriendList = friendList;
		if (friendList.Count == 0)
		{
			GLMisc.SetActive(trans_noFriend, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(trans_noFriend, in_enable: false);
		}
		scrollList.RefreshList(_showFriendList.Count);
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_FRIEND_BLACK_NUM_MAX);
		GLMisc.SetText(label_friendCount, GLMisc.StringText("UI_FriendText10", friendList.Count.ToString(), num.ToString()));
	}

	public void InitSortType(List<SortType> listSort, List<string> listText, Action<SortType, SortOrder> action, SortOrder order, int index)
	{
		uiInst_sort.Init(listSort, listText, action, order, index);
	}

	private void RefreshFriendItem(int dataIndex, Transform trans)
	{
		if (dataIndex < _showFriendList.Count)
		{
			ProtoData_Friend__brief friendData = _showFriendList.get_Item(dataIndex);
			UIComponent_friend childUIComponent = GLMisc.GetChildUIComponent<UIComponent_friend>(Name_UIComponent.UIComponent_friend, trans);
			if (!(childUIComponent == null))
			{
				childUIComponent.RefreshData(friendData);
				childUIComponent.RefreshBlackMove(isShow: true);
			}
		}
	}
}
