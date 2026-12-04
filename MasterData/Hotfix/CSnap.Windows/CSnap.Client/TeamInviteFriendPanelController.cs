using System.Collections.Generic;
using CSnap.UIFramework;
using Model;
using ProtoObject;

namespace CSnap.Client;

public class TeamInviteFriendPanelController : APanelController
{
	private MonoTeamInviteFriendPanelController monoData;

	private ModelFriend _modelFriend;

	private List<CommonTabData> _commonTabData = new List<CommonTabData>
	{
		new CommonTabData
		{
			titleTxt = 386uL
		}
	};

	private List<uint> _friendlist;

	protected override void OnOpen()
	{
		if (_modelFriend == null)
		{
			_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
		}
		RefreshToogleTitle();
		ShowEmpty(b: false);
		UIUtils.SetActive(monoData.scrollList.gameObject, flag: false);
		_modelFriend.RefreshFriend(OnRefreshFriend);
	}

	protected override void OnClose()
	{
	}

	private void OnRefreshFriend()
	{
		UIUtils.SetActive(monoData.scrollList.gameObject, flag: true);
		_friendlist = _modelFriend.GetViewTypeList(FRIEND_VIEW_TYPE.ViewFriend);
		_friendlist.Sort(_modelFriend.FriendListSort);
		InitViewScrollList();
	}

	public void InitViewScrollList()
	{
		ShowEmpty(b: false);
		RefreshFriendList();
	}

	private void RefreshToogleTitle()
	{
		monoData.scrollTab.UpdateScrollView(_commonTabData, 0);
	}

	private void RefreshFriendList()
	{
		if (_friendlist.Count > 0)
		{
			if (monoData.scrollList.itemTemplate.GetComponent<UIFriendListLoopCell>() == null)
			{
				monoData.scrollList.itemTemplate.gameObject.AddComponent<UIFriendListLoopCell>();
			}
			monoData.scrollList.UpdateScrollView(_friendlist);
		}
		else
		{
			monoData.scrollList.Clear();
			ShowEmpty(_friendlist.Count == 0);
		}
	}

	private void ShowEmpty(bool b)
	{
		monoData.goEmpty.gameObject.SetActive(b);
	}

	private void OnBtnBgClick()
	{
		CloseUI();
	}

	private void OnBtnBackClick()
	{
		CloseUI();
	}

	private void OnBtnGoClick()
	{
		CloseUI();
		_modelFriend.OpenFriendMainWindow(FRIEND_VIEW_TYPE.ViewRecommend);
	}

	private void ChangeToogle(bool isOn)
	{
		if (isOn)
		{
			RefreshFriendList();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoTeamInviteFriendPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnBtnBgClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnBtnBgClick);
	}
}
