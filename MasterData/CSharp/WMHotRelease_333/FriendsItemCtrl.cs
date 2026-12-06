using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FriendsItemCtrl : HotBehaviour
{
	public Text Id;

	public Text Nickname;

	public Text LvText;

	public Text LvNumber;

	public GameObject BtnCheck;

	public GameObject BtnDelete;

	public GameObject BtnApply;

	public GameObject BtnCancel;

	public GameObject BtnAccept;

	public GameObject BtnRefuse;

	public RawImage PlayerFace;

	public Image LastLoginTimeBg;

	public Text LastLoginTime;

	public Transform SupportCardAnchor;

	public GameObject AlreadyFriendTips;

	private string _areaId;

	private FriendItemType _type;

	private long _endTime;

	private CallBackStringArr _clickCBStrArr;

	private CallBackStringArr _clickAccept;

	private CallBackStringArr _clickRefuse;

	private CallBackString _onTimeout;

	private Dictionary<string, object> _friendInfo = new Dictionary<string, object>();

	private List<SupportCardItemCtrl> _supportCardItemList = new List<SupportCardItemCtrl>();

	private CallBackVoid _onClickHomeCb;

	private Coroutine _showTimeoutCoroutine;

	public string Uid { get; private set; }

	public static FriendsItemCtrl GetFriendsItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/FriendsScene/FriendsInfoItem.prefab", -1, string.Empty).GetHotComponent<FriendsItemCtrl>();
	}

	public void Show(FriendItemType type, string uid, string nickName, string level, string areaId, int offlineTime, int headId, int headSkinId, int sex, Dictionary<string, object> supportCardDic, CallBackStringArr clickCBStrArr, CallBackVoid onClickHomeCb, long endTime = 0L)
	{
		_type = type;
		Uid = uid;
		_areaId = areaId;
		_clickCBStrArr = clickCBStrArr;
		_onClickHomeCb = onClickHomeCb;
		switch (type)
		{
		case FriendItemType.SendApply:
			_friendInfo.Clear();
			_friendInfo.Add("nickname", nickName);
			_friendInfo.Add("level", level);
			_friendInfo.Add("uid", uid);
			_friendInfo.Add("areaId", areaId);
			_friendInfo.Add("offlineTime", offlineTime);
			_friendInfo.Add("selectHeadId", headId);
			_friendInfo.Add("selectHeadSkinId", headSkinId);
			_friendInfo.Add("sex", sex);
			_friendInfo.Add("supportCardInfos", supportCardDic);
			break;
		case FriendItemType.ApplyInfoSelf:
			_endTime = endTime;
			break;
		}
		RefreshUI(nickName, level, offlineTime, headId, headSkinId, sex, supportCardDic);
	}

	public void Show(string uid, string nickName, string level, string areaId, int offlineTime, int headId, int headSkinId, int sex, Dictionary<string, object> supportCardDic, long endTime, CallBackStringArr clickAccept, CallBackStringArr clickRefuse, CallBackString onTimeout, CallBackVoid onClickHomeCb)
	{
		_type = FriendItemType.ApplyInfoOthers;
		Uid = uid;
		_areaId = areaId;
		_endTime = endTime;
		_clickAccept = clickAccept;
		_clickRefuse = clickRefuse;
		_onTimeout = onTimeout;
		_onClickHomeCb = onClickHomeCb;
		_friendInfo.Clear();
		_friendInfo.Add("nickname", nickName);
		_friendInfo.Add("level", level);
		_friendInfo.Add("uid", uid);
		_friendInfo.Add("areaId", areaId);
		_friendInfo.Add("offlineTime", offlineTime);
		_friendInfo.Add("selectHeadId", headId);
		_friendInfo.Add("selectHeadSkinId", headSkinId);
		_friendInfo.Add("sex", sex);
		_friendInfo.Add("supportCardInfos", supportCardDic);
		RefreshUI(nickName, level, offlineTime, headId, headSkinId, sex, supportCardDic);
	}

	private void RefreshUI(string nickName, string level, int offlineTime, int headId, int headSkinId, int sex, Dictionary<string, object> supportCardDic)
	{
		Id.text = "UID:" + Uid;
		Id.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Id.preferredWidth + 30f);
		LvText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, LvText.preferredWidth);
		LvNumber.text = level.ToString();
		Nickname.text = nickName;
		bool flag = offlineTime == 0;
		LastLoginTime.text = HotHelper.TimeMan(WMUtilTime.GetTimeZone(), (!flag) ? offlineTime : RpcClient.inst.ServerTime, HotBehaviour.LANG("1271"));
		ColorUtility.TryParseHtmlString((!flag) ? "#908F8A" : "#EA6D08", out var color);
		LastLoginTimeBg.color = color;
		LastLoginTimeBg.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Abs(LastLoginTime.rectTransform.localPosition.x) + LastLoginTime.preferredWidth + 9f);
		WMResourcesHelper.LoadTextureToRawImage(PlayerFace, HomePageCtrl.GetHeadImgPath(headId, headSkinId, sex), (Texture tex) =>
		{
			PlayerFace.SetNativeSize();
		});
		List<CardBaseModel> list = new List<CardBaseModel>();
		foreach (KeyValuePair<string, object> item2 in supportCardDic)
		{
			if (item2.Value is Dictionary<string, object> dictionary && int.Parse(dictionary.get_Item("cardId").ToString()) != 0)
			{
				CardBaseModel cardBaseModel = new CardBaseModel();
				cardBaseModel.InitSupportData(item2);
				list.Add(cardBaseModel);
			}
		}
		ChangeSupportCardPanelCtrl.SetDescendingParam();
		list.Sort(ChangeSupportCardPanelCtrl.SortByStar);
		for (int num = 0; num < 3; num++)
		{
			if (num >= _supportCardItemList.Count)
			{
				SupportCardItemCtrl item = SupportCardItemCtrl.GetItem(SupportCardAnchor);
				if (num < list.Count)
				{
					item.Show(list.get_Item(num).CardId, list.get_Item(num).SkinId, list.get_Item(num).Level, list.get_Item(num).Elite, list.get_Item(num).Stars, list.get_Item(num).ArmySoldier);
				}
				else
				{
					item.ShowEmpty();
				}
				_supportCardItemList.Add(item);
			}
			else if (num < list.Count)
			{
				_supportCardItemList.get_Item(num).Show(list.get_Item(num).CardId, list.get_Item(num).SkinId, list.get_Item(num).Level, list.get_Item(num).Elite, list.get_Item(num).Stars, list.get_Item(num).ArmySoldier);
			}
			else
			{
				_supportCardItemList.get_Item(num).RefreshEmpty();
			}
		}
		switch (_type)
		{
		case FriendItemType.FriendList:
			BtnDelete.SetActive(value: true);
			BtnApply.SetActive(value: false);
			BtnCancel.SetActive(value: false);
			BtnAccept.SetActive(value: false);
			BtnRefuse.SetActive(value: false);
			break;
		case FriendItemType.SendApply:
		{
			BtnDelete.SetActive(value: false);
			BtnCancel.SetActive(value: false);
			BtnAccept.SetActive(value: false);
			BtnRefuse.SetActive(value: false);
			bool flag2 = SecondLayerPanelCtrl.IsFriend(Uid);
			BtnApply.SetActive(!flag2);
			AlreadyFriendTips.SetActive(flag2);
			break;
		}
		case FriendItemType.ApplyInfoSelf:
			BtnDelete.SetActive(value: false);
			BtnApply.SetActive(value: false);
			BtnCancel.SetActive(value: true);
			BtnAccept.SetActive(value: false);
			BtnRefuse.SetActive(value: false);
			break;
		case FriendItemType.ApplyInfoOthers:
			BtnDelete.SetActive(value: false);
			BtnApply.SetActive(value: false);
			BtnCancel.SetActive(value: false);
			BtnAccept.SetActive(value: true);
			BtnRefuse.SetActive(value: true);
			break;
		}
	}

	public void ShowCDTime()
	{
		if (gameObject.activeInHierarchy)
		{
			if (_showTimeoutCoroutine != null)
			{
				StopCoroutine(_showTimeoutCoroutine);
			}
			_showTimeoutCoroutine = StartCoroutine(ShowTimeoutCD());
		}
	}

	public void OnHide()
	{
		if (_showTimeoutCoroutine != null)
		{
			StopCoroutine(_showTimeoutCoroutine);
		}
		_showTimeoutCoroutine = null;
	}

	private IEnumerator ShowTimeoutCD()
	{
		for (int dis = (int)(_endTime - RpcClient.inst.ServerTime); dis > 0; dis = (int)(_endTime - RpcClient.inst.ServerTime))
		{
			yield return new WaitForSeconds(1f);
		}
		if (_onTimeout != null)
		{
			_onTimeout(Uid);
		}
	}

	public void OnClickAccept()
	{
		if (_clickAccept != null)
		{
			_clickAccept(_areaId, Uid);
		}
	}

	public void OnClickRefuse()
	{
		if (_clickRefuse != null)
		{
			_clickRefuse(_areaId, Uid);
		}
	}

	private void OnClickDelete()
	{
		AlertManager.ShowModal(HotBehaviour.LANG("1281"), () =>
		{
			if (_clickCBStrArr != null)
			{
				_clickCBStrArr(_areaId, Uid);
			}
		}, null, string.Empty, string.Empty);
	}

	private void OnClickCheck()
	{
		PersonalInfoSceneCtrl.Show(isShowOther: true, Uid, _areaId, _onClickHomeCb, autoOpenSetSpCard: false, null, showReportBtn: true);
	}

	private void OnClickApply()
	{
		if (_clickCBStrArr != null)
		{
			_clickCBStrArr(_areaId, Uid);
		}
	}

	private void OnClickCancel()
	{
		AlertManager.ShowModal(HotBehaviour.LANG("1283"), () =>
		{
			if (_clickCBStrArr != null)
			{
				_clickCBStrArr(_areaId, Uid);
			}
		}, null, string.Empty, string.Empty);
	}

	private void OnClickCopy()
	{
		AlertManager.ShowMini(WMClientLanguage.GetString("Key1278"));
		GUIUtility.systemCopyBuffer = Uid;
	}

	public Dictionary<string, object> GetPlayerInfo()
	{
		return _friendInfo;
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	public void RefreshFriendRelationshipUI()
	{
		bool flag = SecondLayerPanelCtrl.IsFriend(Uid);
		BtnApply.SetActive(!flag);
		AlreadyFriendTips.SetActive(flag);
	}
}
