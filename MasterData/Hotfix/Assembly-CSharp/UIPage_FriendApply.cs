using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIPage_FriendApply : MonoBehaviour
{
	public NewCommonLoopScrollList scrollList;

	public UIController uIController;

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
			uIController.Switch(1);
		}
		else
		{
			uIController.Switch(0);
		}
		scrollList.RefreshList(_showFriendList.Count);
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_FRIEND_APPLY_NUM_MAX);
		GLMisc.SetText(label_friendCount, GLMisc.StringText("UI_FriendText6", friendList.Count.ToString(), num.ToString()));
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
				childUIComponent.RefreshAccept(isShow: true);
				childUIComponent.RefreshRefuse(isShow: true);
			}
		}
	}

	public void CB_ClickAllRefuseBtn()
	{
		if (_showFriendList.Count == 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText7"));
		}
		else
		{
			MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Friend>().RP_RefuseAllFriend(_showFriendList);
		}
	}

	public void CB_ClickAllAcceptBtn()
	{
		if (_showFriendList.Count == 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText7"));
		}
		else
		{
			MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Friend>().RP_AcceptAllFriend(_showFriendList);
		}
	}
}
