using System.Collections.Generic;
using UnityEngine;

public class FriendsApplyCtrl : HotBehaviour
{
	public GameObject MyApplySoftMask;

	public GameObject MyApplyScrollBar;

	public Transform MyApplyItemParent;

	public GameObject NoSelfApply;

	public GameObject ReceivedSoftMask;

	public GameObject ReceivedScrollBar;

	public Transform ReceivedItemParent;

	public GameObject NoOthersApply;

	public FriendsDialogCtrl ParentCtrl;

	private Dictionary<string, FriendsItemCtrl> _myApplyItemDic = new Dictionary<string, FriendsItemCtrl>();

	private Dictionary<string, FriendsItemCtrl> _receivedApplyItemDic = new Dictionary<string, FriendsItemCtrl>();

	private List<string> _myApplyUidList = new List<string>();

	private List<string> _receivedApplyUidList = new List<string>();

	private CallBackobject _onAddFriend;

	private CallBackVoid _onClickHomeCb;

	public void InitData(Dictionary<string, object> rstDic, CallBackVoid onClickHomeCb, CallBackobject onAddFriend)
	{
		_onClickHomeCb = onClickHomeCb;
		_onAddFriend = onAddFriend;
		ClearAllMyApplyItems();
		if (rstDic.ContainsKey("apply"))
		{
			List<object> list = rstDic.get_Item("apply") as List<object>;
			for (int i = 0; i < list.Count; i++)
			{
				AddMyApply(list.get_Item(i), needRefreshNoApplyTips: false);
			}
		}
		ClearAllReceivedApplyItems();
		if (rstDic.ContainsKey("reciveApply"))
		{
			List<object> list2 = rstDic.get_Item("reciveApply") as List<object>;
			for (int j = 0; j < list2.Count; j++)
			{
				AddReceivedApply(list2.get_Item(j), needRefreshNoApplyTips: false);
			}
		}
		RefreshNoApplyTips();
		StartShowCD();
	}

	private void OnClickAccept(params string[] param)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		string uid = param[1];
		dictionary.set_Item("friendAreaId", (object)param[0]);
		dictionary.set_Item("friendUid", (object)uid);
		RpcClient.inst.RpcWait("main.logic_player_friends.on_accept_friend", dictionary, (object rst) =>
		{
			if (_onAddFriend == null)
			{
				Debug.LogError("_onAddFriend == null");
			}
			if (_onAddFriend != null)
			{
				_onAddFriend(_receivedApplyItemDic.get_Item(uid).GetPlayerInfo());
			}
			DeleteRecievedApply(uid);
			if (_myApplyItemDic.ContainsKey(uid))
			{
				DeleteMyApply(uid);
			}
			RefreshNoApplyTips();
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
			Debug.LogError("FriendsApplyCtrl.OnClickAccept error: " + err);
		});
	}

	private void OnClickRefuse(params string[] param)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		string uid = param[1];
		dictionary.set_Item("friendAeraId", (object)param[0]);
		dictionary.set_Item("friendUid", (object)uid);
		RpcClient.inst.RpcWait("main.logic_player_friends.on_refuse_friend", dictionary, (object rst) =>
		{
			DeleteRecievedApply(uid);
			RefreshNoApplyTips();
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
			Debug.LogError("FriendsApplyCtrl.OnClickRefuse error: " + err);
		});
	}

	public void AddMyApply(object data, bool needRefreshNoApplyTips = true)
	{
		Dictionary<string, object> dictionary = data as Dictionary<string, object>;
		string text = dictionary.get_Item("uid").ToString();
		if (_myApplyItemDic.ContainsKey(text))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("800"));
			return;
		}
		string nickName = dictionary.get_Item("nickname").ToString();
		string level = dictionary.get_Item("level").ToString();
		string areaId = dictionary.get_Item("areaId").ToString();
		int offlineTime = int.Parse(dictionary.get_Item("offlineTime").ToString());
		int headId = int.Parse(dictionary.get_Item("selectHeadId").ToString());
		int headSkinId = int.Parse(dictionary.get_Item("selectHeadSkinId").ToString());
		int sex = int.Parse(dictionary.get_Item("sex").ToString());
		Dictionary<string, object> supportCardDic = dictionary.get_Item("supportCardInfos") as Dictionary<string, object>;
		long endTime = long.Parse(dictionary.get_Item("endTime").ToString());
		FriendsItemCtrl item = ParentCtrl.GetItem();
		item.transform.SetParent(MyApplyItemParent);
		item.Show(FriendItemType.ApplyInfoSelf, text, nickName, level, areaId, offlineTime, headId, headSkinId, sex, supportCardDic, OnClickCancel, _onClickHomeCb, endTime);
		item.gameObject.SetActive(value: true);
		_myApplyUidList.Add(text);
		_myApplyItemDic.Add(text, item);
		if (needRefreshNoApplyTips)
		{
			RefreshNoApplyTips();
		}
	}

	private void OnClickCancel(params string[] param)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		string uid = param[1];
		dictionary.set_Item("areaId", (object)param[0]);
		dictionary.set_Item("friendUid", (object)uid);
		RpcClient.inst.RpcWait("main.logic_player_friends.on_cancel_friend_apply", dictionary, (object rst) =>
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1284"));
			DeleteMyApply(uid);
			RefreshNoApplyTips();
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
			Debug.LogError("FriendsApplyCtrl.OnClickCancel error: " + err);
		});
	}

	public void AddReceivedApply(object data, bool needRefreshNoApplyTips = true)
	{
		Dictionary<string, object> dictionary = data as Dictionary<string, object>;
		string text = dictionary.get_Item("uid").ToString();
		if (!_receivedApplyItemDic.ContainsKey(text))
		{
			string nickName = dictionary.get_Item("nickname").ToString();
			string level = dictionary.get_Item("level").ToString();
			string areaId = dictionary.get_Item("areaId").ToString();
			int offlineTime = int.Parse(dictionary.get_Item("offlineTime").ToString());
			int headId = int.Parse(dictionary.get_Item("selectHeadId").ToString());
			int headSkinId = int.Parse(dictionary.get_Item("selectHeadSkinId").ToString());
			int sex = int.Parse(dictionary.get_Item("sex").ToString());
			Dictionary<string, object> supportCardDic = dictionary.get_Item("supportCardInfos") as Dictionary<string, object>;
			long endTime = long.Parse(dictionary.get_Item("endTime").ToString());
			FriendsItemCtrl item = ParentCtrl.GetItem();
			item.transform.SetParent(ReceivedItemParent);
			item.Show(text, nickName, level, areaId, offlineTime, headId, headSkinId, sex, supportCardDic, endTime, OnClickAccept, OnClickRefuse, OnTimeout, _onClickHomeCb);
			item.gameObject.SetActive(value: true);
			item.ShowCDTime();
			_receivedApplyItemDic.Add(text, item);
			_receivedApplyUidList.Add(text);
			if (needRefreshNoApplyTips)
			{
				RefreshNoApplyTips();
			}
		}
	}

	public void StartShowCD()
	{
		foreach (KeyValuePair<string, FriendsItemCtrl> item in _myApplyItemDic)
		{
			item.Value.ShowCDTime();
		}
		foreach (KeyValuePair<string, FriendsItemCtrl> item2 in _receivedApplyItemDic)
		{
			item2.Value.ShowCDTime();
		}
	}

	public void OnFriendAcceptOrRefuse(string uid)
	{
		if (_receivedApplyItemDic.ContainsKey(uid))
		{
			DeleteRecievedApply(uid);
		}
		if (_myApplyItemDic.ContainsKey(uid))
		{
			DeleteMyApply(uid);
		}
		RefreshNoApplyTips();
	}

	private void OnTimeout(string uid)
	{
		DeleteRecievedApply(uid);
		RefreshNoApplyTips();
	}

	private void RefreshNoApplyTips()
	{
		NoSelfApply.SetActive(_myApplyItemDic.Count == 0);
		MyApplySoftMask.SetActive(_myApplyItemDic.Count > 0);
		MyApplyScrollBar.SetActive(_myApplyItemDic.Count > 0);
		NoOthersApply.SetActive(_receivedApplyItemDic.Count == 0);
		ReceivedSoftMask.SetActive(_receivedApplyItemDic.Count > 0);
		ReceivedScrollBar.SetActive(_receivedApplyItemDic.Count > 0);
	}

	private void ClearAllMyApplyItems()
	{
		for (int i = 0; i < _myApplyUidList.Count; i++)
		{
			string key = _myApplyUidList.get_Item(i);
			ParentCtrl.HideItem(_myApplyItemDic.get_Item(key));
			_myApplyItemDic.Remove(key);
		}
		_myApplyUidList.Clear();
	}

	private void ClearAllReceivedApplyItems()
	{
		for (int i = 0; i < _receivedApplyUidList.Count; i++)
		{
			string key = _receivedApplyUidList.get_Item(i);
			ParentCtrl.HideItem(_receivedApplyItemDic.get_Item(key));
			_receivedApplyItemDic.Remove(key);
		}
		_receivedApplyUidList.Clear();
	}

	private void DeleteMyApply(string uid)
	{
		if (_myApplyItemDic.ContainsKey(uid))
		{
			ParentCtrl.HideItem(_myApplyItemDic.get_Item(uid));
			_myApplyItemDic.Remove(uid);
			_myApplyUidList.Remove(uid);
		}
	}

	private void DeleteRecievedApply(string uid)
	{
		if (_receivedApplyItemDic.ContainsKey(uid))
		{
			ParentCtrl.HideItem(_receivedApplyItemDic.get_Item(uid));
			_receivedApplyItemDic.Remove(uid);
			_receivedApplyUidList.Remove(uid);
		}
	}
}
