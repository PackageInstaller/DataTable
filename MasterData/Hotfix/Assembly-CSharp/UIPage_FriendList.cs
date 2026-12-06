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

public class UIPage_FriendList : MonoBehaviour
{
	public NewCommonLoopScrollList scrollList;

	public UIController uIController;

	public Transform trans_noFriend;

	public UIInst_Sort uiInst_sort;

	public UILabel label_friendCount;

	public UILabel label_staminaCount;

	private List<ProtoData_Friend__brief> _showFriendList;

	private bool _isDeleteFriend;

	private List<ProtoData_Friend__brief> _deleteFriendList;

	private bool isReceiveMax;

	private void Awake()
	{
		scrollList.refreshFunc = RefreshFriendItem;
		_deleteFriendList = new List<ProtoData_Friend__brief>();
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
			uIController.Switch(3);
			GLMisc.SetActive(trans_noFriend, in_enable: true);
		}
		else
		{
			uIController.Switch(0);
			GLMisc.SetActive(trans_noFriend, in_enable: false);
		}
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_FRIEND_NUM_MAX);
		GLMisc.SetText(label_friendCount, GLMisc.StringText("UI_FriendText1", friendList.Count.ToString(), num.ToString()));
		RefreshStaminaCount();
		RefreshFriendList();
	}

	private void RefreshFriendList()
	{
		scrollList.RefreshList(_showFriendList.Count);
	}

	public void InitSortType(List<SortType> listSort, List<string> listText, Action<SortType, SortOrder> action, SortOrder order, int index)
	{
		uiInst_sort.Init(listSort, listText, action, order, index);
	}

	public void RefreshStaminaCount()
	{
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_FRIEND_GIFT_MAX);
		int receiveGiftCount = Singleton<FriendManager>.Get().ReceiveGiftCount;
		isReceiveMax = receiveGiftCount >= num;
		GLMisc.SetText(label_staminaCount, GLMisc.StringText("UI_FriendText2", (num - receiveGiftCount).ToString(), num.ToString()));
	}

	private void RefreshFriendItem(int dataIndex, Transform trans)
	{
		if (dataIndex >= _showFriendList.Count)
		{
			return;
		}
		ProtoData_Friend__brief data = _showFriendList.get_Item(dataIndex);
		UIComponent_friend uIComponent_Friend = GLMisc.GetChildUIComponent<UIComponent_friend>(Name_UIComponent.UIComponent_friend, trans);
		if (uIComponent_Friend == null)
		{
			return;
		}
		uIComponent_Friend.RefreshData(data, () =>
		{
			if (_isDeleteFriend)
			{
				if (_deleteFriendList.Contains(data))
				{
					_deleteFriendList.Remove(data);
					uIComponent_Friend.RefreshSelected(isSelect: false);
				}
				else
				{
					_deleteFriendList.Add(data);
					uIComponent_Friend.RefreshSelected(isSelect: true);
				}
				CheckDeleteBtnState();
			}
		});
		if (data.receive_gift == 0)
		{
			uIComponent_Friend.RefreshGetStamina(isShow: false, isMask: false);
		}
		else if (isReceiveMax || data.receive_gift != 1)
		{
			uIComponent_Friend.RefreshGetStamina(isShow: true, isMask: true);
		}
		else
		{
			uIComponent_Friend.RefreshGetStamina(isShow: true, isMask: false);
		}
		uIComponent_Friend.RefreshGiveStamina(isShow: true, data.send_gift == 1);
		uIComponent_Friend.RefreshSelected(_deleteFriendList.Contains(data));
	}

	private void CheckDeleteBtnState()
	{
		if (_deleteFriendList.Count > 0)
		{
			uIController.Switch(2);
		}
		else
		{
			uIController.Switch(1);
		}
	}

	public void CB_ClickGiveStaminaBtn()
	{
		if (_showFriendList.Count != 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText3"));
			MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Friend>().RP_GiveAndGetAllStamina(_showFriendList);
		}
	}

	public void CB_ClickDeleteBtn()
	{
		uIController.Switch(1);
		_deleteFriendList.Clear();
		_isDeleteFriend = true;
	}

	public void CB_ClickSureDeleteBtn()
	{
		if (_deleteFriendList.Count <= 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText4"));
			return;
		}
		CommonUI.ShowCommonTips(GLMisc.StringText("UI_FriendText5", _deleteFriendList.Count.ToString()), "", () =>
		{
			_isDeleteFriend = false;
			MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Friend>().RP_DeleteFriends(_deleteFriendList);
		});
	}

	public void CB_ClickCancelDeleteBtn()
	{
		uIController.Switch(0);
		_deleteFriendList.Clear();
		_isDeleteFriend = false;
		RefreshFriendList();
	}
}
