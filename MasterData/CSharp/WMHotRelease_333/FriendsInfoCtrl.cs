using System.Collections.Generic;
using UnityEngine;

public class FriendsInfoCtrl : HotBehaviour
{
	public Transform ItemParent;

	public GameObject NoFriend;

	public GameObject SoftMask;

	public GameObject ScrollBar;

	public FriendsDialogCtrl ParentCtrl;

	private CallBackInt _onFriendCountChanged;

	private Dictionary<string, FriendsItemCtrl> _friendItems = new Dictionary<string, FriendsItemCtrl>();

	private List<int> _friendUidList = new List<int>();

	private CallBackVoid _onClickHomeCb;

	private CallBackString _onDeleteFriend;

	public void InitData(object initFriendsInfo, CallBackInt onFriendCountChanged, CallBackVoid onClickHomeCb, CallBackString onDeleteFriend)
	{
		_onFriendCountChanged = onFriendCountChanged;
		_onClickHomeCb = onClickHomeCb;
		_onDeleteFriend = onDeleteFriend;
		List<object> list = initFriendsInfo as List<object>;
		for (int i = 0; i < list.Count; i++)
		{
			Dictionary<string, object> dictionary = list.get_Item(i) as Dictionary<string, object>;
			string areaId = dictionary.get_Item("areaId").ToString();
			string name = dictionary.get_Item("nickname").ToString();
			string lv = dictionary.get_Item("level").ToString();
			string uid = dictionary.get_Item("uid").ToString();
			int offlineTime = int.Parse(dictionary.get_Item("offlineTime").ToString());
			int headId = int.Parse(dictionary.get_Item("selectHeadId").ToString());
			int headSkinId = int.Parse(dictionary.get_Item("selectHeadSkinId").ToString());
			int sex = int.Parse(dictionary.get_Item("sex").ToString());
			Dictionary<string, object> supportCardDic = dictionary.get_Item("supportCardInfos") as Dictionary<string, object>;
			OnAddFriend(name, lv, uid, areaId, offlineTime, headId, headSkinId, sex, supportCardDic, needSortAndRefresh: false);
		}
		SortItem();
		RefreshNoFriendTipsAndScrollBar();
		if (_onFriendCountChanged != null)
		{
			_onFriendCountChanged(list.Count);
		}
	}

	public void OnAddFriend(string name, string lv, string uid, string areaId, int offlineTime, int headId, int headSkinId, int sex, Dictionary<string, object> supportCardDic, bool needSortAndRefresh = true)
	{
		if (!_friendItems.ContainsKey(uid))
		{
			FriendsItemCtrl item = ParentCtrl.GetItem();
			item.transform.SetParent(ItemParent);
			item.Show(FriendItemType.FriendList, uid, name, lv, areaId, offlineTime, headId, headSkinId, sex, supportCardDic, OnClickDelete, _onClickHomeCb, 0L);
			item.gameObject.SetActive(value: true);
			_friendUidList.Add(int.Parse(uid));
			_friendItems.Add(uid, item);
			if (needSortAndRefresh)
			{
				SortItem();
				RefreshNoFriendTipsAndScrollBar();
			}
		}
	}

	private void SortItem()
	{
		if (_friendUidList.Count != 0)
		{
			_friendUidList.Sort();
			for (int i = 0; i < _friendUidList.Count; i++)
			{
				_friendItems.get_Item(_friendUidList.get_Item(i).ToString()).transform.SetSiblingIndex(i);
			}
		}
	}

	public void DeleteFriend(string uid, string name)
	{
		if (gameObject.activeSelf)
		{
			AlertManager.ShowModalWithOnlyOk(string.Format(HotBehaviour.LANG("1285"), name, uid), () =>
			{
				OnDeleteFriend(uid);
			}, string.Empty);
		}
		else
		{
			OnDeleteFriend(uid);
		}
	}

	private void OnDeleteFriend(string uid)
	{
		if (_onDeleteFriend != null)
		{
			_onDeleteFriend(uid);
		}
		if (_friendItems.ContainsKey(uid))
		{
			ParentCtrl.HideItem(_friendItems.get_Item(uid));
			_friendUidList.Remove(int.Parse(uid));
			_friendItems.Remove(uid);
			RefreshNoFriendTipsAndScrollBar();
			if (_onFriendCountChanged != null)
			{
				_onFriendCountChanged(_friendItems.Count);
			}
		}
	}

	private void RefreshNoFriendTipsAndScrollBar()
	{
		NoFriend.SetActive(_friendUidList.Count == 0);
		SoftMask.SetActive(_friendUidList.Count > 0);
		ScrollBar.SetActive(_friendUidList.Count > 0);
	}

	private void OnClickDelete(params string[] param)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		string uid = param[1];
		dictionary.set_Item("friendAreaId", (object)param[0]);
		dictionary.set_Item("friendUid", (object)uid);
		RpcClient.inst.RpcWait("main.logic_player_friends.on_delete_friend", dictionary, (object rst) =>
		{
			AlertManager.ShowMini(HotBehaviour.LANG("819"));
			OnDeleteFriend(uid);
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
			Debug.LogError("FriendsInfoCtrl.OnClickDelete error: " + err);
		});
	}
}
