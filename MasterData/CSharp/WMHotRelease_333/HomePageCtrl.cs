using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HomePageCtrl : HotBehaviour
{
	public RawImage HeadImage;

	public Text NameText;

	public Text UidText;

	public Text Level;

	public Image LvSlider;

	public Text Exp;

	public Text TitleText;

	public Text SignText;

	public Text DataText;

	public Text LastSignTime;

	public Image LastLoginTimeBg;

	public Text Progress;

	public Text RoleCollectionText;

	public GameObject[] NeedHideGosWhenOther;

	public CanvasGroup CanvasGroup;

	public Transform[] SupportCardTrans;

	public GameObject ReportBtn;

	public Dictionary<string, object> HeadDic;

	public string CommanderClothes;

	private List<CardBaseModel> _supportCardList;

	private int _selectHeadId;

	private List<int> _titles = new List<int>();

	private int _selectTitle;

	private Dictionary<string, object> _badgeDic;

	private List<int> _showBadgeList = new List<int>();

	private Transform _changeHeadParent;

	private PlayerModel _playerModel;

	private CallBackobject _onReqRstCb;

	private CallBackInt _onChangeSupportCardCb;

	private bool _isShowOther;

	private Dictionary<Transform, SupportCardItemCtrl> _supportCardItemDic;

	public static HomePageCtrl GetHomePage(Transform parent)
	{
		HomePageCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/PersonalInfo/HomePage", -1, string.Empty).GetHotComponent<HomePageCtrl>();
		hotComponent._changeHeadParent = parent;
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init(bool isShowOther, string uid, string areaId, CallBackobject onReqRstCb, CallBackInt onChangeSupportCardCb = null, bool showReportBtn = false)
	{
		_onReqRstCb = onReqRstCb;
		_isShowOther = isShowOther;
		_onChangeSupportCardCb = onChangeSupportCardCb;
		CanvasGroup.interactable = !isShowOther;
		if (isShowOther)
		{
			GameObject[] needHideGosWhenOther = NeedHideGosWhenOther;
			foreach (GameObject gameObject in needHideGosWhenOther)
			{
				gameObject.SetActive(value: false);
			}
		}
		_supportCardList = new List<CardBaseModel>();
		_supportCardItemDic = new Dictionary<Transform, SupportCardItemCtrl>();
		GetPlayerInfo(isShowOther, uid, areaId, () =>
		{
			NameText.text = _playerModel.nickname;
			NameText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NameText.preferredWidth);
			UidText.text = "UID:" + _playerModel.userID;
			UidText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, UidText.preferredWidth + 30f);
			Level.text = _playerModel.level.ToString("00");
			ReLevel();
		});
	}

	private void GetPlayerInfo(bool isShowOther, string uid, string areaId, CallBackVoid onGetPlayerModel)
	{
		if (isShowOther)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("friendUid", (object)uid);
			dictionary.set_Item("areaId", (object)areaId);
			RpcClient.inst.RpcWait("main.logic_player_friends.on_get_friend_detail", dictionary, (object rst) =>
			{
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
				_playerModel = new PlayerModel();
				_playerModel.RefreshOtherPlayerModel(dictionary2);
				onGetPlayerModel?.Invoke();
				CardBaseModel cardBaseModel = new CardBaseModel();
				cardBaseModel.InitStaticModel(int.Parse(dictionary2.get_Item("main_scene_card_id").ToString()), 0, 1);
				cardBaseModel.ChangeSkin(int.Parse(dictionary2.get_Item("cardSkinId").ToString()));
				if (_onReqRstCb != null)
				{
					_onReqRstCb(cardBaseModel);
				}
				DataText.text = dictionary2.get_Item("createDate").ToString();
				_selectHeadId = int.Parse(dictionary2.get_Item("selectHeadId").ToString());
				_selectTitle = int.Parse(dictionary2.get_Item("selectTitle").ToString());
				if (dictionary2.get_Item("newMapId").ToString() == "050101")
				{
					string text = LogicCache.DicMapInfos.get_Item("041300").get_Item("mapNumber");
					string text2 = LogicCache.DicMapInfos.get_Item("041300").get_Item("mapName");
					Progress.text = text + "-" + text2;
				}
				else
				{
					string text3 = LogicCache.DicMapInfos.get_Item(dictionary2.get_Item("newMapId").ToString()).get_Item("mapNumber");
					string text4 = LogicCache.DicMapInfos.get_Item(dictionary2.get_Item("newMapId").ToString()).get_Item("mapName");
					Progress.text = text3 + "-" + text4;
				}
				RoleCollectionText.text = "<color=#dc9321>" + dictionary2.get_Item("hadCardCount").ToString() + "</color>/" + dictionary2.get_Item("allCardCount").ToString();
				int num = int.Parse(dictionary2.get_Item("offlineTime").ToString());
				bool flag = num == 0;
				LastSignTime.text = HotHelper.TimeMan(WMUtilTime.GetTimeZone(), (!flag) ? num : RpcClient.inst.ServerTime, HotBehaviour.LANG("1271"));
				ColorUtility.TryParseHtmlString((!flag) ? "#908F8A" : "#EA6D08", out var color);
				LastLoginTimeBg.color = color;
				ReTitleInfo(_selectTitle);
				int skinId = ((!dictionary2.ContainsKey("selectHeadSkinId")) ? (-1) : int.Parse(dictionary2.get_Item("selectHeadSkinId").ToString()));
				int sex = int.Parse(dictionary2.get_Item("sex").ToString());
				WMResourcesHelper.LoadTextureToRawImage(HeadImage, GetHeadImgPath(_selectHeadId, skinId, sex), (Texture tex) =>
				{
					HeadImage.SetNativeSize();
				});
				Dictionary<string, object> dictionary3 = ((!dictionary2.ContainsKey("supportCardInfos")) ? new Dictionary<string, object>() : (dictionary2.get_Item("supportCardInfos") as Dictionary<string, object>));
				foreach (KeyValuePair<string, object> item in dictionary3)
				{
					if (item.Value is Dictionary<string, object> dictionary4 && int.Parse(dictionary4.get_Item("cardId").ToString()) != 0)
					{
						CardBaseModel cardBaseModel2 = new CardBaseModel();
						cardBaseModel2.InitSupportData(item);
						_supportCardList.Add(cardBaseModel2);
					}
				}
				RefreshSupportCards();
			}, (string err) =>
			{
				AlertManager.ShowMini(err);
				Debug.LogError("HomePageCtrl.GetPlayerInfo error: " + err);
			});
			return;
		}
		LastLoginTimeBg.enabled = true;
		_playerModel = LocalPlayer.inst.model;
		onGetPlayerModel?.Invoke();
		RpcClient.inst.RpcWait("main.logic_player_information.on_enter", null, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			DataText.text = dictionary2.get_Item("createDate").ToString();
			HeadDic = dictionary2.get_Item("headDic") as Dictionary<string, object>;
			if (_onReqRstCb != null)
			{
				_onReqRstCb(HeadDic);
			}
			_selectHeadId = int.Parse(dictionary2.get_Item("selectHeadId").ToString());
			_selectTitle = int.Parse(dictionary2.get_Item("selectTitle").ToString());
			List<object> list = dictionary2.get_Item("titles") as List<object>;
			CommanderClothes = dictionary2.get_Item("commanderClothes").ToString();
			for (int i = 0; i < list.Count; i++)
			{
				_titles.Add(int.Parse(list.get_Item(i).ToString()));
			}
			_badgeDic = dictionary2.get_Item("badges") as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("showBadge") as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item2 in dictionary3)
			{
				_showBadgeList.Add(int.Parse(item2.Value.ToString()));
			}
			List<object> list2 = dictionary2.get_Item("themes") as List<object>;
			if (dictionary2.get_Item("newMapId").ToString() == "050101")
			{
				string text = LogicCache.DicMapInfos.get_Item("041300").get_Item("mapNumber");
				string text2 = LogicCache.DicMapInfos.get_Item("041300").get_Item("mapName");
				Progress.text = text + "-" + text2;
			}
			else
			{
				string text3 = LogicCache.DicMapInfos.get_Item(dictionary2.get_Item("newMapId").ToString()).get_Item("mapNumber");
				string text4 = LogicCache.DicMapInfos.get_Item(dictionary2.get_Item("newMapId").ToString()).get_Item("mapName");
				Progress.text = text3 + "-" + text4;
			}
			RoleCollectionText.text = "<color=#dc9321>" + dictionary2.get_Item("hadCardCount").ToString() + "</color>/" + dictionary2.get_Item("allCardCount").ToString();
			LastSignTime.text = HotHelper.TimeMan(WMUtilTime.GetTimeZone(), _playerModel.last_logon_time, HotBehaviour.LANG("1271"));
			ReTitleInfo(_selectTitle);
			int skinId = ((!dictionary2.ContainsKey("selectHeadSkinId")) ? (-1) : int.Parse(dictionary2.get_Item("selectHeadSkinId").ToString()));
			WMResourcesHelper.LoadTextureToRawImage(HeadImage, GetHeadImgPath(_selectHeadId, skinId), (Texture tex) =>
			{
				HeadImage.SetNativeSize();
			});
			Dictionary<string, object> dictionary4 = ((!dictionary2.ContainsKey("supportCardInfos")) ? new Dictionary<string, object>() : (dictionary2.get_Item("supportCardInfos") as Dictionary<string, object>));
			LocalPlayer.inst.model.RefreshSupportCards(dictionary4);
			foreach (KeyValuePair<string, object> item3 in dictionary4)
			{
				if (item3.Value is Dictionary<string, object> dictionary5)
				{
					int num = int.Parse(dictionary5.get_Item("cardId").ToString());
					if (num != 0)
					{
						CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(num);
						_supportCardList.Add(cardByCardId);
					}
				}
			}
			RefreshSupportCards();
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void ReLevel()
	{
		float fillAmount = (float)_playerModel.now_exp / (float)_playerModel.next_need_exp;
		LvSlider.fillAmount = fillAmount;
		Exp.text = "EXP:<color=#dc4e07>" + _playerModel.now_exp + "</color>/" + _playerModel.next_need_exp;
	}

	public void OnClickHeadChange()
	{
		if (_isShowOther)
		{
			return;
		}
		ChangeHeadImageDialogCtrl dialog = ChangeHeadImageDialogCtrl.GetDialog(_changeHeadParent);
		dialog.Init(HeadDic, _selectHeadId, (int headid) =>
		{
			_selectHeadId = headid;
			LocalPlayer.inst.model.RefreshHeadId(headid);
			WMResourcesHelper.LoadTextureToRawImage(HeadImage, GetHeadImgPath(headid), (Texture tex) =>
			{
				HeadImage.SetNativeSize();
			});
		});
	}

	public static string GetHeadImgPath(int headId, int skinId = -1, int sex = -1)
	{
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicHeadImageInfos = LogicCache.DicHeadImageInfos;
		IReadOnlyDictionary<string, string> readOnlyDictionary = dicHeadImageInfos.get_Item(headId);
		switch ((HeadType)int.Parse(readOnlyDictionary.get_Item("sort").ToString()))
		{
		case HeadType.Role:
		{
			string text3 = readOnlyDictionary.get_Item("param");
			if (skinId == -1)
			{
				skinId = CardManager.Inst.GetCardByCardId(int.Parse(text3)).SkinId;
			}
			string text4 = text3 + "_" + skinId;
			if (LogicCache.DicCardCommanderConfig.ContainsKey(int.Parse(text3)) && LocalPlayer.inst.model.sex == 1)
			{
				text4 += "_f";
			}
			return "Textures/CardFace/zqbd-tx-fg/zqbd-tx-fg_" + text4 + ".png";
		}
		case HeadType.Badge:
			return "Textures/CardFace/zqbd-tx-fg/zqbd-tx-fg_" + readOnlyDictionary.get_Item("head_picture") + ".png";
		default:
		{
			string text = readOnlyDictionary.get_Item("param");
			if (skinId == -1)
			{
				skinId = CardManager.Inst.GetCardByCardId(int.Parse(text)).SkinId;
			}
			string text2 = text + "_" + skinId;
			if (sex == -1)
			{
				sex = LocalPlayer.inst.model.sex;
			}
			if (sex == 1)
			{
				text2 += "_f";
			}
			return "Textures/CardFace/zqbd-tx-fg/zqbd-tx-fg_" + text2 + ".png";
		}
		}
	}

	public void ReTitleInfo(int selectTitle)
	{
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicTitleInfos = LogicCache.DicTitleInfos;
		TitleText.text = HotBehaviour.LANG("1573");
		if (_selectTitle != 0)
		{
			TitleText.text = dicTitleInfos.get_Item(selectTitle).get_Item("title");
		}
		float num = TitleText.preferredWidth - 190f;
		if (num > 0f)
		{
			RectTransform component = TitleText.transform.parent.GetComponent<RectTransform>();
			component.sizeDelta = new Vector2(component.sizeDelta.x + num, component.sizeDelta.y);
		}
	}

	public void OnClickPlayerName()
	{
		if (!_isShowOther)
		{
			long serverTime = RpcClient.inst.ServerTime;
			if (serverTime - LocalPlayer.inst.model.last_change_name_time < 2592000)
			{
				NextChangeNameTipPanelCtrl.GetItem().Show();
			}
			else
			{
				WMSceneManager.inst.Forward(Scenes.RoleRefreshScene);
			}
		}
	}

	public void OnClickSetSupportCard()
	{
		if (_isShowOther)
		{
			return;
		}
		List<int> supportCardIdList = new List<int>();
		foreach (CardBaseModel supportCard in _supportCardList)
		{
			supportCardIdList.Add(supportCard.CardId);
		}
		ChangeSupportCardPanelCtrl.Show(_changeHeadParent, _supportCardList, (object obj) =>
		{
			List<CardBaseModel> selectedCardList = obj as List<CardBaseModel>;
			if (selectedCardList.Count == supportCardIdList.Count)
			{
				if (selectedCardList.Count == 0)
				{
					return;
				}
				bool flag = false;
				foreach (CardBaseModel item in selectedCardList)
				{
					if (!supportCardIdList.Contains(item.CardId))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return;
				}
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			List<int> list = new List<int>();
			foreach (CardBaseModel item2 in selectedCardList)
			{
				list.Add(item2.CardId);
			}
			if (list.Count < 3)
			{
				for (int i = list.Count; i < 3; i++)
				{
					list.Add(-1);
				}
			}
			dictionary.set_Item("selectedCardIds", (object)list);
			RpcClient.inst.RpcWait("main.logic_player_information.on_change_support_card", dictionary, (object rst) =>
			{
				_supportCardList = selectedCardList;
				LocalPlayer.inst.model.ChangeSupportCards(_supportCardList);
				RefreshSupportCards();
			}, (string ex) =>
			{
				AlertManager.ShowMini(ex.ToString());
				Debug.LogError("HomePageCtrl.OnClickSetSupportCard error: " + ex.ToString());
			});
		});
	}

	private void RefreshSupportCards()
	{
		ChangeSupportCardPanelCtrl.SetDescendingParam();
		_supportCardList.Sort(ChangeSupportCardPanelCtrl.SortByStar);
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < _supportCardItemDic.Count; i++)
		{
			if (i < _supportCardList.Count)
			{
				SupportCardItemCtrl supportCardItemCtrl = _supportCardItemDic.get_Item(SupportCardTrans[i]);
				supportCardItemCtrl.Refresh(_supportCardList.get_Item(i).CardId, _supportCardList.get_Item(i).SkinId, _supportCardList.get_Item(i).Level, _supportCardList.get_Item(i).Elite);
			}
			else
			{
				list.Add(SupportCardTrans[i]);
			}
		}
		foreach (Transform item2 in list)
		{
			HotBehaviour.DestroyImmediate(_supportCardItemDic.get_Item(item2).gameObject);
			_supportCardItemDic.Remove(item2);
		}
		if (_supportCardList.Count > _supportCardItemDic.Count)
		{
			for (int j = _supportCardItemDic.Count; j < _supportCardList.Count; j++)
			{
				SupportCardItemCtrl item = SupportCardItemCtrl.GetItem(SupportCardTrans[j]);
				item.Show(_supportCardList.get_Item(j).CardId, _supportCardList.get_Item(j).SkinId, _supportCardList.get_Item(j).Level, _supportCardList.get_Item(j).Elite, _supportCardList.get_Item(j).Stars, _supportCardList.get_Item(j).ArmySoldier);
				_supportCardItemDic.Add(SupportCardTrans[j], item);
			}
		}
		if (_onChangeSupportCardCb != null)
		{
			_onChangeSupportCardCb(_supportCardList.Count);
		}
	}

	private void Copy()
	{
		if (!_isShowOther)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1278"));
			GUIUtility.systemCopyBuffer = _playerModel.userID;
		}
	}

	private void OnClickReport()
	{
		ReportPlayerNicknameDialogCtrl.GetDialog().Show(_playerModel);
	}
}
