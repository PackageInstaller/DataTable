using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class FriendsDialogCtrl : WMBaseDialog
{
	public Toggle BusinessCardBtn;

	public Toggle RecommendBtn;

	public Toggle ApplyBtn;

	public Toggle FriendsBtn;

	public Toggle BlackBtn;

	public BusinessCardInfoCtrl BusinessCardInfo;

	public FriendsRecommendCtrl RecommendInfo;

	public FriendsApplyCtrl ApplyInfo;

	public FriendsInfoCtrl FriendsInfo;

	public BlackInfoCtrl BlackInfo;

	public Text FriendCount;

	public CanvasGroup CanvasSelf;

	public CanvasGroup CanvasGroupTitle;

	public CanvasGroup CanvasGroupTags;

	public Transform ItemHideParent;

	public GameObject ApplyBtnRedPoint;

	public GameObject FriendsBtnRedPoint;

	private GameObject[] _infoUIArr = new GameObject[5];

	private GameObject[] _selectUIArr = new GameObject[5];

	private CallBackVoid _hideCallback;

	private CallBackVoid _onClickApply;

	private CallBackVoid _onClickFriends;

	private CallBackString _onAcceptFriend;

	private CallBackString _onDeleteFriend;

	private Queue<FriendsItemCtrl> _hideItemQueue = new Queue<FriendsItemCtrl>();

	private int _currentSelectUI = -1;

	private const float fadeDuration = 0.2f;

	private bool _hasEnlarge;

	private bool _isEnlargeRestoring;

	public static void ShowFriendsDialog(int index = 0, bool showFriendsBtnRedPoint = false, bool showApplyBtnRedPoint = false, CallBackVoid hideCB = null, CallBackVoid onClickFriends = null, CallBackVoid onClickApply = null, CallBackString onAcceptFriend = null, CallBackString onDeleteFriend = null)
	{
		FriendsDialogCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/FriendsScene/FriendsScene.prefab", -1, string.Empty).GetHotComponent<FriendsDialogCtrl>();
		Common.InitFullRect(hotComponent.transform);
		hotComponent.Show(index, showFriendsBtnRedPoint, showApplyBtnRedPoint, hideCB, onClickFriends, onClickApply, onAcceptFriend, onDeleteFriend);
	}

	private IEnumerator WaitMainSceneAnim()
	{
		Animator animator = UIRootCtrl.inst.defaultPanel.gameObject.FindChild("FriendsScene").GetComponent<Animator>();
		while (true)
		{
			AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
			if (info.normalizedTime >= 1f && info.IsName("FriendsScene"))
			{
				break;
			}
			yield return new WaitForSeconds(0.2f);
		}
		animator.enabled = false;
	}

	private void OnEnable()
	{
		RpcClient.inst.On("FRIEND_APPLY", (object rst) =>
		{
			ApplyBtnRedPoint.SetActive(value: true);
			if (rst != null)
			{
				ApplyInfo.AddReceivedApply(rst);
			}
		}, this);
		RpcClient.inst.On("FRIEND_ACCEPT", (object rst) =>
		{
			FriendsBtnRedPoint.SetActive(value: true);
			if (rst != null)
			{
				Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
				string uid = dictionary.get_Item("uid").ToString();
				string name = dictionary.get_Item("nickname").ToString();
				string lv = dictionary.get_Item("level").ToString();
				string areaId = dictionary.get_Item("areaId").ToString();
				int offlineTime = int.Parse(dictionary.get_Item("offlineTime").ToString());
				int headId = int.Parse(dictionary.get_Item("selectHeadId").ToString());
				int headSkinId = int.Parse(dictionary.get_Item("selectHeadSkinId").ToString());
				int sex = int.Parse(dictionary.get_Item("sex").ToString());
				Dictionary<string, object> supportCardDic = dictionary.get_Item("supportCardInfos") as Dictionary<string, object>;
				if ((object)ApplyInfo != null)
				{
					ApplyInfo.OnFriendAcceptOrRefuse(uid);
				}
				if ((object)FriendsInfo != null)
				{
					FriendsInfo.OnAddFriend(name, lv, uid, areaId, offlineTime, headId, headSkinId, sex, supportCardDic);
				}
				if ((object)RecommendInfo != null)
				{
					RecommendInfo.TryRefreshCurSearchResult(uid);
				}
			}
		}, this);
		RpcClient.inst.On("FRIEND_DELETE", (object rst) =>
		{
			if (rst != null)
			{
				Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
				string uid = dictionary.get_Item("uid").ToString();
				string name = dictionary.get_Item("nickname").ToString();
				if ((object)FriendsInfo != null)
				{
					FriendsInfo.DeleteFriend(uid, name);
				}
				if (FriendsInfo == null && (object)RecommendInfo != null)
				{
					RecommendInfo.TryRefreshCurSearchResult(uid);
				}
			}
		}, this);
		RpcClient.inst.On("FRIEND_REFUSE", (object rst) =>
		{
			if (rst != null)
			{
				Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
				string uid = dictionary.get_Item("uid").ToString();
				if ((object)ApplyInfo != null)
				{
					ApplyInfo.OnFriendAcceptOrRefuse(uid);
				}
			}
		}, this);
		RpcClient.inst.On("FRIEND_CANCEL_APPLY", (object rst) =>
		{
			if (rst != null)
			{
				Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
				string uid = dictionary.get_Item("uid").ToString();
				if ((object)ApplyInfo != null)
				{
					ApplyInfo.OnFriendAcceptOrRefuse(uid);
				}
			}
		}, this);
	}

	private void OnDisable()
	{
		RpcClient.inst.RemoveOn("FRIEND_APPLY", this);
		RpcClient.inst.RemoveOn("FRIEND_ACCEPT", this);
		RpcClient.inst.RemoveOn("FRIEND_DELETE", this);
		RpcClient.inst.RemoveOn("FRIEND_REFUSE", this);
		RpcClient.inst.RemoveOn("FRIEND_CANCEL_APPLY", this);
	}

	private void Show(int index, bool showFriendsBtnRedPoint, bool showApplyBtnRedPoint, CallBackVoid hideCB, CallBackVoid onClickFriends, CallBackVoid onClickApply, CallBackString onAcceptFriend, CallBackString onDeleteFriend)
	{
		StartCoroutine(WaitMainSceneAnim());
		_hideCallback = hideCB;
		_onClickFriends = onClickFriends;
		_onClickApply = onClickApply;
		_onAcceptFriend = onAcceptFriend;
		_onDeleteFriend = onDeleteFriend;
		CanvasSelf.alpha = 0f;
		CanvasSelf.DOFade(1f, 0.3f);
		_dialogLogName = "好友界面";
		_infoUIArr[0] = BusinessCardInfo.gameObject;
		_infoUIArr[1] = RecommendInfo.gameObject;
		_infoUIArr[2] = ApplyInfo.gameObject;
		_infoUIArr[3] = FriendsInfo.gameObject;
		_infoUIArr[4] = BlackInfo.gameObject;
		_selectUIArr[0] = BusinessCardBtn.transform.GetChild(1).gameObject;
		_selectUIArr[1] = RecommendBtn.transform.GetChild(1).gameObject;
		_selectUIArr[2] = ApplyBtn.transform.GetChild(1).gameObject;
		_selectUIArr[3] = FriendsBtn.transform.GetChild(1).gameObject;
		_selectUIArr[4] = BlackBtn.transform.GetChild(1).gameObject;
		BusinessCardBtn.onValueChanged.AddListener(OnClickBusinessCard);
		RecommendBtn.onValueChanged.AddListener(OnClickRecommend);
		ApplyBtn.onValueChanged.AddListener(OnClickApply);
		FriendsBtn.onValueChanged.AddListener(OnClickFriends);
		BlackBtn.onValueChanged.AddListener(OnClickBlack);
		RedPoint.Show(ApplyBtnRedPoint.transform);
		RedPoint.Show(FriendsBtnRedPoint.transform);
		FriendsBtnRedPoint.SetActive(showFriendsBtnRedPoint);
		ApplyBtnRedPoint.SetActive(showApplyBtnRedPoint);
		ShowDialogInIndex(index);
	}

	public void ShowDialogInIndex(int index)
	{
		switch (index)
		{
		case 0:
			OnClickBusinessCard(isChange: true);
			break;
		case 1:
			OnClickRecommend(isChange: true);
			break;
		case 2:
			OnClickApply(isChange: true);
			break;
		case 3:
			OnClickFriends(isChange: true);
			break;
		default:
			OnClickBlack(isChange: true);
			break;
		}
	}

	private void OnSendApply(object data)
	{
		ApplyInfo.AddMyApply(data);
	}

	private void OnAcceptFriend(object data)
	{
		FriendsBtnRedPoint.SetActive(value: true);
		Dictionary<string, object> dictionary = data as Dictionary<string, object>;
		string name = dictionary.get_Item("nickname").ToString();
		string lv = dictionary.get_Item("level").ToString();
		string text = dictionary.get_Item("uid").ToString();
		string areaId = dictionary.get_Item("areaId").ToString();
		int offlineTime = int.Parse(dictionary.get_Item("offlineTime").ToString());
		int headId = int.Parse(dictionary.get_Item("selectHeadId").ToString());
		int headSkinId = int.Parse(dictionary.get_Item("selectHeadSkinId").ToString());
		int sex = int.Parse(dictionary.get_Item("sex").ToString());
		Dictionary<string, object> supportCardDic = dictionary.get_Item("supportCardInfos") as Dictionary<string, object>;
		if ((object)FriendsInfo != null)
		{
			FriendsInfo.OnAddFriend(name, lv, text, areaId, offlineTime, headId, headSkinId, sex, supportCardDic);
		}
		if (_onAcceptFriend != null)
		{
			_onAcceptFriend(text);
		}
		if ((object)RecommendInfo != null)
		{
			RecommendInfo.TryRefreshCurSearchResult(text);
		}
	}

	private void OnClick(int index)
	{
		if (_currentSelectUI != index)
		{
			if (_currentSelectUI >= 0)
			{
				_infoUIArr[_currentSelectUI].SetActive(value: false);
				_selectUIArr[_currentSelectUI].SetActive(value: false);
			}
			_currentSelectUI = index;
			_infoUIArr[_currentSelectUI].SetActive(value: true);
			_selectUIArr[_currentSelectUI].SetActive(value: true);
		}
	}

	private void OnClickBusinessCard(bool isChange)
	{
		if (isChange)
		{
			OnClick(0);
			BusinessCardInfo.InitData(OnClickEnlarge);
		}
	}

	private void OnClickEnlarge()
	{
		CanvasGroupTags.interactable = false;
		CanvasGroupTags.DOFade(0f, 0.2f);
		CanvasGroupTitle.DOFade(0f, 0.2f);
		_hasEnlarge = true;
	}

	private void OnClickRecommend(bool isChange)
	{
		if (isChange)
		{
			OnClick(1);
			RecommendInfo.InitData(OnSendApply, OnClickReturnMainscene);
		}
	}

	private void OnClickApply(bool isChange)
	{
		if (isChange)
		{
			ApplyBtnRedPoint.SetActive(value: false);
			if (_onClickApply != null)
			{
				_onClickApply();
			}
			OnClick(2);
			RpcClient.inst.RpcWait("main.logic_player_friends.on_get_player_friends_apply_info", null, (object rst) =>
			{
				Dictionary<string, object> rstDic = rst as Dictionary<string, object>;
				ApplyInfo.InitData(rstDic, OnClickReturnMainscene, OnAcceptFriend);
			}, (string err) =>
			{
				Debug.LogError("FriendsDialogCtrl.OnClickApply error: " + err);
			});
		}
	}

	private void OnClickFriends(bool isChange)
	{
		if (!isChange)
		{
			return;
		}
		FriendsBtnRedPoint.SetActive(value: false);
		if (_onClickFriends != null)
		{
			_onClickFriends();
		}
		OnClick(3);
		RpcClient.inst.RpcWait("main.logic_player_friends.on_get_player_friends_friendsInfo", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			FriendsInfo.InitData(dictionary.get_Item("friendsInfo"), (int num) =>
			{
				FriendCount.text = string.Format(HotBehaviour.LANG("1663"), num);
			}, OnClickReturnMainscene, OnDeleteFriend);
		}, (string err) =>
		{
			Debug.LogError("FriendsDialogCtrl.OnClickFriends error: " + err);
		});
	}

	private void OnDeleteFriend(string uid)
	{
		if (_onDeleteFriend != null)
		{
			_onDeleteFriend(uid);
		}
		if ((object)RecommendInfo != null)
		{
			RecommendInfo.TryRefreshCurSearchResult(uid);
		}
	}

	private void OnClickBlack(bool isChange)
	{
		if (isChange)
		{
			OnClick(4);
			RpcClient.inst.RpcWait("main.logic_player_friends.on_get_player_blackList", null, (object rst) =>
			{
				Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
				BlackInfo.InitData(dictionary.get_Item("blackList"));
			}, (string err) =>
			{
				Debug.LogError("FriendsDialogCtrl.OnClickBlack error: " + err);
			});
		}
	}

	public void OnClickReturn()
	{
		if (_isEnlargeRestoring)
		{
			return;
		}
		if (_hasEnlarge)
		{
			_isEnlargeRestoring = true;
			BusinessCardInfo.EnlargeRestore(() =>
			{
				CanvasGroupTags.DOFade(1f, 0.2f).OnComplete(() =>
				{
					BusinessCardInfo.EnlargeBtn.SetActive(value: true);
					CanvasGroupTags.interactable = true;
					_hasEnlarge = false;
					_isEnlargeRestoring = false;
				});
				CanvasGroupTitle.DOFade(1f, 0.2f);
			});
		}
		else
		{
			HideDialog();
		}
	}

	public void OnClickReturnMainscene()
	{
		HideDialog();
	}

	public override void AfterHide()
	{
		base.AfterHide();
		if (_hideCallback != null)
		{
			_hideCallback();
		}
	}

	public void HideItem(FriendsItemCtrl item)
	{
		item.OnHide();
		item.transform.SetParent(ItemHideParent);
		item.gameObject.SetActive(value: false);
		_hideItemQueue.Enqueue(item);
	}

	public FriendsItemCtrl GetItem()
	{
		if (_hideItemQueue.Count == 0)
		{
			FriendsItemCtrl friendsItem = FriendsItemCtrl.GetFriendsItem(ItemHideParent);
			_hideItemQueue.Enqueue(friendsItem);
		}
		return _hideItemQueue.Dequeue();
	}
}
