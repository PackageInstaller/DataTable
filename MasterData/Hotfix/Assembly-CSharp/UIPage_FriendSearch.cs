using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIPage_FriendSearch : MonoBehaviour
{
	public UIController uIController;

	public NewCommonLoopScrollList scrollList;

	public UILabel label_friendCount;

	public UIInput uiInput_name;

	public UILabel label_name;

	public Transform trans_cencelBtn;

	private List<ProtoData_Friend__brief> _showFriendList;

	private void Awake()
	{
		scrollList.refreshFunc = RefreshFriendItem;
	}

	public void Hide()
	{
		GLMisc.SetActive(transform, in_enable: false);
	}

	public void InitPanel(List<ProtoData_Friend__brief> friendList, bool isSearch)
	{
		GLMisc.SetActive(transform, in_enable: true);
		_showFriendList = friendList;
		if (isSearch)
		{
			if (friendList.Count == 0)
			{
				uIController.Switch(2);
			}
			else
			{
				uIController.Switch(1);
			}
			GLMisc.SetText(label_friendCount, GLMisc.StringText("UI_FriendText8", friendList.Count.ToString()));
		}
		else
		{
			uIController.Switch(0);
		}
		scrollList.RefreshList(_showFriendList.Count);
		InitInput();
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
				childUIComponent.RefreshBlack(isShow: true);
				childUIComponent.RefreshAddFriend(isShow: true);
			}
		}
	}

	private void InitInput()
	{
		label_name.text = "";
		uiInput_name.value = label_name.text;
		uiInput_name.defaultText = Localization.Get("UI_FriendText9");
		GLMisc.SetActive(trans_cencelBtn, in_enable: false);
	}

	public void OnInputValueChange()
	{
		if (string.IsNullOrEmpty(uiInput_name.value))
		{
			GLMisc.SetActive(trans_cencelBtn, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(trans_cencelBtn, in_enable: true);
		}
	}

	public void CB_ClickSearchBtn()
	{
		if (string.IsNullOrEmpty(uiInput_name.value))
		{
			CommonUI.ShowFloatText(Localization.Get("UI_FriendText9"));
		}
		else
		{
			MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Friend>().RP_SearchID(uiInput_name.value);
		}
	}

	public void CB_ClickClearBtn()
	{
		InitInput();
	}

	public void CB_ClickRefreshBtn()
	{
		MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Friend>().RP_RefreshRecommnd();
	}
}
