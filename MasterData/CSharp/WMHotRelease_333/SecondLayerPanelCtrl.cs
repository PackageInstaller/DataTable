using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SecondLayerPanelCtrl : HotBehaviour
{
	public GameObject BuildLock;

	public GameObject AchievementRedPoint;

	public Text AchievementCount;

	public GameObject FriendRedPoint;

	public Image ProductPoint;

	public Text ProductionCount;

	public Image TiredPoint;

	public Text TiredCount;

	private MainScene _mainScene;

	private const string COOKIE_FRIENDS_LIST = "friendsList";

	private static List<string> _friendUidList = new List<string>();

	private bool _haveNewFriend;

	private const string COOKIE_FRIEND_APPLY = "receivedApply";

	private List<string> _friendApplyUidList = new List<string>();

	private bool _haveNewFriendApply;

	private void OnEnable()
	{
		RpcClient.inst.On("FRIEND_APPLY", (object rst) =>
		{
			if ((object)FriendRedPoint != null)
			{
				FriendRedPoint.SetActive(value: true);
			}
			_mainScene.SecondFloorRedPoint?.SetActive(value: true);
			_haveNewFriendApply = true;
			if (rst is Dictionary<string, object> dictionary)
			{
				string item = dictionary.get_Item("uid").ToString();
				if (!_friendApplyUidList.Contains(item))
				{
					_friendApplyUidList.Add(item);
				}
			}
		}, this);
		RpcClient.inst.On("FRIEND_ACCEPT", (object rst) =>
		{
			if ((object)FriendRedPoint != null)
			{
				FriendRedPoint.SetActive(value: true);
			}
			_mainScene.SecondFloorRedPoint?.SetActive(value: true);
			_haveNewFriend = true;
			if (rst is Dictionary<string, object> dictionary)
			{
				string item = dictionary.get_Item("uid").ToString();
				if (!_friendUidList.Contains(item))
				{
					_friendUidList.Add(item);
				}
			}
		}, this);
		RpcClient.inst.On("FRIEND_DELETE", (object rst) =>
		{
			if (rst != null)
			{
				Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
				string item = dictionary.get_Item("uid").ToString();
				if (_friendUidList.Contains(item))
				{
					_friendUidList.Remove(item);
				}
			}
		}, this);
	}

	private void OnDisable()
	{
		RpcClient.inst.RemoveOn("FRIEND_APPLY", this);
		RpcClient.inst.RemoveOn("FRIEND_ACCEPT", this);
		RpcClient.inst.RemoveOn("FRIEND_DELETE", this);
	}

	public static SecondLayerPanelCtrl Show(Transform parent)
	{
		SecondLayerPanelCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/MainScene/SecondLayerPanel.prefab", -1, string.Empty).GetHotComponent<SecondLayerPanelCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init(MainScene mainScene)
	{
		_mainScene = mainScene;
		RedPoint.Show(FriendRedPoint.transform);
		FriendRedPoint.SetActive(value: false);
		AchievementCount.transform.SetParent(Common.AddChild(AchievementRedPoint.transform, "Effect/UIEffect/hongdian02.prefab"));
		AchievementRedPoint.SetActive(value: false);
		bool active = FeatureUnlockManager.FeatureLocked(FeatureType.BasicBuilding);
		BuildLock.SetActive(active);
	}

	public void Refresh(Dictionary<string, object> rstDic)
	{
		CheckRedPoint(rstDic);
	}

	private void CheckRedPoint(Dictionary<string, object> rstDic)
	{
		int num = int.Parse(rstDic.get_Item("hadAchievementAward").ToString());
		if (num > 0 && !FeatureUnlockManager.FeatureLocked(FeatureType.Achievement))
		{
			AchievementRedPoint.SetActive(value: true);
			AchievementCount.text = num.ToString();
		}
		else
		{
			AchievementRedPoint.SetActive(value: false);
		}
		if (rstDic.ContainsKey("infrastructure"))
		{
			Dictionary<string, object> dictionary = rstDic.get_Item("infrastructure") as Dictionary<string, object>;
			int num2 = int.Parse(dictionary.get_Item("awardCount").ToString());
			int num3 = int.Parse(dictionary.get_Item("tiredCount").ToString());
			if (num2 > 0)
			{
				WMResourcesHelper.LoadSpriteToImage(ProductPoint, "MainScene", "ui-sy-ck-3");
				ProductionCount.text = num2.ToString();
			}
			else
			{
				WMResourcesHelper.LoadSpriteToImage(ProductPoint, "MainScene", "ui-sy-ck-4");
				ProductionCount.text = "--";
			}
			if (num3 > 0)
			{
				WMResourcesHelper.LoadSpriteToImage(TiredPoint, "MainScene", "ui-sy-ck-1");
				TiredCount.text = num3.ToString();
			}
			else
			{
				WMResourcesHelper.LoadSpriteToImage(TiredPoint, "MainScene", "ui-sy-ck-2");
				TiredCount.text = "--";
			}
		}
		Dictionary<string, object> dictionary2 = rstDic.get_Item("friendRed") as Dictionary<string, object>;
		_haveNewFriendApply = CheckNewFriendApply(dictionary2.get_Item("apply"));
		_haveNewFriend = CheckNewFriend(dictionary2.get_Item("friend"));
		FriendRedPoint.SetActive(_haveNewFriendApply || _haveNewFriend);
		_mainScene.SecondFloorRedPoint.SetActive(FriendRedPoint.activeSelf || AchievementRedPoint.activeSelf);
	}

	public void OnClickFriend()
	{
		if (FeatureUnlockManager.FeatureLocked(FeatureType.Friends, showTips: true))
		{
			return;
		}
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		_mainScene.ClickMask.SetActive(value: true);
		WMUIAnimationUtil.GetInstance().PlaySceneHideAnimation(gameObject, () =>
		{
			FriendsDialogCtrl.ShowFriendsDialog(0, _haveNewFriend, _haveNewFriendApply, () =>
			{
				_mainScene.ClickMask.SetActive(value: false);
				WMUIAnimationUtil.GetInstance().PlaySceneShowAnimation(gameObject);
			}, () =>
			{
				Cookie.SetPrivate("friendsList", WMJson.Serialize(_friendUidList));
				_haveNewFriend = false;
				FriendRedPoint.SetActive(_haveNewFriendApply || _haveNewFriend);
				_mainScene.SecondFloorRedPoint.SetActive(FriendRedPoint.activeSelf || AchievementRedPoint.activeSelf);
			}, () =>
			{
				Cookie.SetPrivate("receivedApply", WMJson.Serialize(_friendApplyUidList));
				_haveNewFriendApply = false;
				FriendRedPoint.SetActive(_haveNewFriendApply || _haveNewFriend);
				_mainScene.SecondFloorRedPoint.SetActive(FriendRedPoint.activeSelf || AchievementRedPoint.activeSelf);
			}, (string friendUid) =>
			{
				if (!_friendUidList.Contains(friendUid))
				{
					_friendUidList.Add(friendUid);
					FriendRedPoint.SetActive(value: true);
					_mainScene.SecondFloorRedPoint.SetActive(value: true);
				}
			}, (string friendUid) =>
			{
				if (_friendUidList.Contains(friendUid))
				{
					_friendUidList.Remove(friendUid);
				}
			});
		});
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_friend);
	}

	private bool CheckNewFriendApply(object obj)
	{
		List<object> list = obj as List<object>;
		if (list.Count == 0)
		{
			Cookie.SetPrivate("receivedApply", string.Empty);
			return false;
		}
		bool flag = false;
		string text = Cookie.GetPrivate("receivedApply", string.Empty);
		List<object> list2 = ((!string.IsNullOrEmpty(text)) ? (WMJson.Deserialize(text) as List<object>) : new List<object>(0));
		List<string> list3 = new List<string>();
		foreach (object item2 in list2)
		{
			list3.Add(item2.ToString());
		}
		list2.Clear();
		foreach (object item3 in list)
		{
			string item = item3.ToString();
			_friendApplyUidList.Add(item);
			if (!flag && !list3.Contains(item))
			{
				flag = true;
				break;
			}
		}
		return flag;
	}

	private bool CheckNewFriend(object obj)
	{
		List<object> list = obj as List<object>;
		if (list.Count == 0)
		{
			Cookie.SetPrivate("friendsList", string.Empty);
			return false;
		}
		bool flag = false;
		List<string> friendUidListFromCookie = GetFriendUidListFromCookie();
		foreach (object item2 in list)
		{
			string item = item2.ToString();
			_friendUidList.Add(item);
			if (!flag && !friendUidListFromCookie.Contains(item))
			{
				flag = true;
			}
		}
		return flag;
	}

	private static List<string> GetFriendUidListFromCookie()
	{
		string text = Cookie.GetPrivate("friendsList", string.Empty);
		List<object> list = ((!string.IsNullOrEmpty(text)) ? (WMJson.Deserialize(text) as List<object>) : new List<object>(0));
		List<string> list2 = new List<string>();
		foreach (object item in list)
		{
			list2.Add(item.ToString());
		}
		list.Clear();
		return list2;
	}

	public static bool IsFriend(string uid)
	{
		return _friendUidList.Contains(uid);
	}

	public void OnClickBuild()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.BasicBuilding, showTips: true))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.InfrastructureScence);
			NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_bd);
		}
	}

	public void OnClickHouse()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.Storage, showTips: true))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.StorageScene);
			NeteaseLog.SendPlayerActionLog(LogPlayerActionType.MainSceneEnterStorageBtn);
		}
	}

	public void OnClickAchievement()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.Achievement, showTips: true))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.AchievementScence);
			NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_achievements);
		}
	}

	public void OnClickFile()
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.CardFile, showTips: true))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.FileMainScene);
			NeteaseLog.SendPlayerActionLog(LogPlayerActionType.MainSceneEnterFileBtn);
		}
	}
}
