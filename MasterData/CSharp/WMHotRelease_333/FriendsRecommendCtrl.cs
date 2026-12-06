using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FriendsRecommendCtrl : HotBehaviour
{
	public InputField PlayerIdInput;

	public Transform RecommendItemParent;

	public Transform SearchRstParent;

	public GameObject NoSearch;

	public GameObject ReflushSearch;

	public GameObject RecommendAnchor;

	public FriendsDialogCtrl ParentCtrl;

	private Dictionary<string, FriendsItemCtrl> _currentShowItemDic = new Dictionary<string, FriendsItemCtrl>();

	private List<string> _currentShowItemList = new List<string>();

	private Queue<string> _recommendUid = new Queue<string>();

	private List<object> _dataList;

	private FriendsItemCtrl _curSearchResult;

	private CallBackobject _onSendApply;

	private CallBackVoid _onClickHomeCb;

	private Dictionary<string, object> _dicSend = new Dictionary<string, object>();

	private string _lastInput;

	public void InitData(CallBackobject onSendApply, CallBackVoid onClickHomeCb, object initRecommend = null)
	{
		_onSendApply = onSendApply;
		_onClickHomeCb = onClickHomeCb;
		ClearCurrentShowItem();
		if (initRecommend != null)
		{
			_dataList = initRecommend as List<object>;
		}
		ReflushSearch.SetActive(value: false);
		ShowItem();
	}

	private void ShowItem()
	{
		NoSearch.SetActive(_curSearchResult == null);
		RecommendAnchor.SetActive(_dataList != null);
		if (_dataList != null)
		{
			for (int i = 0; i < _dataList.Count; i++)
			{
				FriendsItemCtrl friendsItemCtrl = ShowOneItem(_dataList.get_Item(i), RecommendItemParent);
				_currentShowItemDic.Add(friendsItemCtrl.Uid, friendsItemCtrl);
				_currentShowItemList.Add(friendsItemCtrl.Uid);
				RecordRecommendPid(friendsItemCtrl.Uid);
			}
		}
	}

	private void RecordRecommendPid(string uid)
	{
		if (!_recommendUid.Contains(uid))
		{
			if (_recommendUid.Count > 20)
			{
				_recommendUid.Dequeue();
			}
			_recommendUid.Enqueue(uid);
		}
	}

	private FriendsItemCtrl ShowOneItem(object data, Transform parent)
	{
		Dictionary<string, object> dictionary = data as Dictionary<string, object>;
		string nickName = dictionary.get_Item("nickname").ToString();
		string level = dictionary.get_Item("level").ToString();
		string uid = dictionary.get_Item("uid").ToString();
		string areaId = dictionary.get_Item("areaId").ToString();
		int offlineTime = int.Parse(dictionary.get_Item("offlineTime").ToString());
		int headId = int.Parse(dictionary.get_Item("selectHeadId").ToString());
		int headSkinId = int.Parse(dictionary.get_Item("selectHeadSkinId").ToString());
		int sex = int.Parse(dictionary.get_Item("sex").ToString());
		Dictionary<string, object> supportCardDic = dictionary.get_Item("supportCardInfos") as Dictionary<string, object>;
		FriendsItemCtrl item = ParentCtrl.GetItem();
		item.transform.SetParent(parent);
		item.Show(FriendItemType.SendApply, uid, nickName, level, areaId, offlineTime, headId, headSkinId, sex, supportCardDic, OnClickSendApply, _onClickHomeCb, 0L);
		item.gameObject.SetActive(value: true);
		return item;
	}

	private void ClearCurrentShowItem()
	{
		for (int i = 0; i < _currentShowItemList.Count; i++)
		{
			string key = _currentShowItemList.get_Item(i);
			ParentCtrl.HideItem(_currentShowItemDic.get_Item(key));
			_currentShowItemDic.Remove(key);
		}
		_currentShowItemList.Clear();
	}

	public void OnClickRecommendBtn()
	{
		_dicSend.Clear();
		_dicSend.set_Item("lastRecommond", (object)_recommendUid.ToArray());
		RpcClient.inst.RpcWait("main.logic_player_friends.on_get_recommend_friends", _dicSend, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			ClearCurrentShowItem();
			if (dictionary.ContainsKey("recommendFriends"))
			{
				_dataList = dictionary.get_Item("recommendFriends") as List<object>;
				ShowItem();
			}
			else
			{
				AlertManager.ShowMini(HotBehaviour.LANG("801"));
			}
		}, (string err) =>
		{
			Debug.LogError("FriendsApplyCtrl.OnClickRecommendBtn error: " + err);
		});
	}

	private void ShowSearchItem(object data)
	{
		if (_curSearchResult != null)
		{
			Dictionary<string, object> dictionary = data as Dictionary<string, object>;
			string nickName = dictionary.get_Item("nickname").ToString();
			string level = dictionary.get_Item("level").ToString();
			string uid = dictionary.get_Item("uid").ToString();
			string areaId = dictionary.get_Item("areaId").ToString();
			int offlineTime = int.Parse(dictionary.get_Item("offlineTime").ToString());
			int headId = int.Parse(dictionary.get_Item("selectHeadId").ToString());
			int headSkinId = int.Parse(dictionary.get_Item("selectHeadSkinId").ToString());
			int sex = int.Parse(dictionary.get_Item("sex").ToString());
			Dictionary<string, object> supportCardDic = dictionary.get_Item("supportCardInfos") as Dictionary<string, object>;
			_curSearchResult.Show(FriendItemType.SendApply, uid, nickName, level, areaId, offlineTime, headId, headSkinId, sex, supportCardDic, OnClickSendApply, _onClickHomeCb, 0L);
		}
		else
		{
			_curSearchResult = ShowOneItem(data, SearchRstParent);
			_curSearchResult.transform.localPosition = Vector3.zero;
		}
	}

	public void OnClickSearchBtn()
	{
		if (string.IsNullOrEmpty(PlayerIdInput.text) || (_lastInput == PlayerIdInput.text && _curSearchResult != null))
		{
			return;
		}
		_lastInput = PlayerIdInput.text;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("uid", (object)PlayerIdInput.text);
		RpcClient.inst.RpcWait("main.logic_player_friends.on_search_friends_by_id", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.ContainsKey("rst"))
			{
				ShowSearchItem(dictionary2.get_Item("rst"));
				NoSearch.SetActive(value: false);
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
			Debug.LogWarning("FriendsApplyCtrl.OnClickSearchBtn error: " + err);
		});
	}

	public void OnClickClearBtn()
	{
		ReflushSearch.SetActive(value: false);
		ParentCtrl.HideItem(_curSearchResult);
		NoSearch.SetActive(value: true);
		_curSearchResult = null;
	}

	private void OnClickSendApply(params string[] param)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		string uid = param[1];
		dictionary.set_Item("friendAeraId", (object)param[0]);
		dictionary.set_Item("friendUid", (object)uid);
		RpcClient.inst.RpcWait("main.logic_player_friends.on_send_friend_apply", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (_currentShowItemDic.ContainsKey(uid))
			{
				Dictionary<string, object> playerInfo = _currentShowItemDic.get_Item(uid).GetPlayerInfo();
				playerInfo.Add("endTime", dictionary2.get_Item("endTime"));
				if (_onSendApply != null)
				{
					_onSendApply(playerInfo);
				}
				ParentCtrl.HideItem(_currentShowItemDic.get_Item(uid));
				_currentShowItemDic.Remove(uid);
				_currentShowItemList.Remove(uid);
			}
			if (_curSearchResult != null && _curSearchResult.Uid == uid)
			{
				Dictionary<string, object> playerInfo2 = _curSearchResult.GetPlayerInfo();
				playerInfo2.Add("endTime", dictionary2.get_Item("endTime"));
				if (_onSendApply != null)
				{
					_onSendApply(playerInfo2);
				}
				OnClickClearBtn();
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	public void TryRefreshCurSearchResult(string uid)
	{
		if (!(_curSearchResult == null) && !(_curSearchResult.Uid != uid))
		{
			_curSearchResult.RefreshFriendRelationshipUI();
		}
	}
}
