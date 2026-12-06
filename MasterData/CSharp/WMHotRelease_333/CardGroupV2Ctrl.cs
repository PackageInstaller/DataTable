using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardGroupV2Ctrl : WMBaseDialog
{
	public enum CheckResult
	{
		Insert,
		Continue,
		Jump
	}

	public GameObject Mask;

	public GameObject NormalCardField;

	public GameObject SupportCardField;

	public TeamFieldCtrl TeamFieldCtrl;

	public CardFieldCtrl CardFieldCtrl;

	public GameObject CardFilterPanel;

	public SupportCardInfoCtrl SupportCardInfoPanel;

	public SupportCardFieldCtrl SupportCardFieldCtrl;

	public GameObject SupportCardFilterPanel;

	public Transform CardHideParent;

	public RectTransform ChapterGroup;

	public Text ChapterNumber;

	public Text ChapterName;

	public Text StoryName;

	public Text MapName;

	public GameObject Line1;

	public GameObject Line2;

	public GameObject Line3;

	public GameObject NormalTitle;

	public GameObject SupportlTitleAndRefresh;

	public RawImage MapInfoPicture;

	public Image TimeImage;

	public Image WeatherImage;

	public Image TerrainImage;

	public Image ClimateImage;

	public GameObject Ordinary;

	public GameObject Elite;

	private List<ArmyType> _needArmyType = new List<ArmyType>();

	private List<ArmySoldier> _needArmySolider = new List<ArmySoldier>();

	private int _teamId;

	private string _mapId;

	private string _chapterId;

	private string _typeId;

	private Queue<CardGroupSelectedCardItemCtrl> _selectCardItemHideQueue = new Queue<CardGroupSelectedCardItemCtrl>();

	private Vector3 _cardAttriUIPosInCard = new Vector3(-7f, 0f, 0f);

	private CallbackVoid _hideCallback;

	private MapData _mapData;

	private CallbackVoid _onClick;

	private Dictionary<string, object> _groupDic = new Dictionary<string, object>();

	private List<object> _groupList = new List<object>();

	private bool _isShow;

	private bool _isShowSupport;

	private bool _isShowSupportCardInfo;

	public static void Show(IReadOnlyDictionary<string, string> mapDic, MapRecord mapRecordInfo, CallbackVoid hideCallback = null)
	{
		CardGroupV2Ctrl cardGroupV2Ctrl = LogicUtils.AddChild<CardGroupV2Ctrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardGroupV2/CardGroupV2", -1, string.Empty);
		cardGroupV2Ctrl.Init(mapDic, mapRecordInfo, hideCallback);
	}

	public void Init(IReadOnlyDictionary<string, string> mapDic, MapRecord mapRecordInfo, CallbackVoid hideCallback)
	{
		_hideCallback = hideCallback;
		_dialogLogName = "战前编队界面";
		_mapId = mapDic.get_Item("id");
		_chapterId = mapDic.get_Item("chapterId");
		_typeId = mapDic.get_Item("type");
		_mapData = new MapData(_mapId);
		int num = int.Parse(mapDic.get_Item("type"));
		switch (num)
		{
		case 1:
		case 6:
		{
			List<IReadOnlyDictionary<string, string>> list2 = LogicCache.DicChapterConfig.get_Item(mapDic.get_Item("type"));
			IReadOnlyDictionary<string, string> readOnlyDictionary5 = new Dictionary<string, string>();
			foreach (IReadOnlyDictionary<string, string> item in list2)
			{
				if (item.get_Item("chapterId") == mapDic.get_Item("chapterId"))
				{
					readOnlyDictionary5 = item;
				}
			}
			ChapterNumber.text = readOnlyDictionary5.get_Item("chapterNumber");
			ChapterName.text = readOnlyDictionary5.get_Item("chapterName");
			IReadOnlyDictionary<string, string> readOnlyDictionary6 = LogicCache.DicChapterStoryLineConfig.get_Item(int.Parse(mapDic.get_Item("storyLineID")));
			StoryName.text = readOnlyDictionary6.get_Item("name");
			StoryName.gameObject.SetActive(value: true);
			MapName.text = mapDic.get_Item("mapName");
			MapName.gameObject.SetActive(value: true);
			Line3.SetActive(value: true);
			break;
		}
		case 8:
			ChapterName.text = mapDic.get_Item("mapName");
			StoryName.gameObject.SetActive(value: false);
			ChapterNumber.gameObject.SetActive(value: false);
			MapName.gameObject.SetActive(value: false);
			Line1.SetActive(value: false);
			Line2.SetActive(value: false);
			Line3.SetActive(value: false);
			break;
		case 5:
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary8 = LogicCache.DicCollectChapterInfos.get_Item(mapDic.get_Item("chapterId"));
			ChapterNumber.text = readOnlyDictionary8.get_Item("chapterNumber");
			ChapterName.text = readOnlyDictionary8.get_Item("chapterName");
			StoryName.text = mapDic.get_Item("mapName");
			StoryName.gameObject.SetActive(value: true);
			MapName.gameObject.SetActive(value: false);
			Line3.SetActive(value: false);
			break;
		}
		case 11:
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary7 = LogicCache.DicBossChapterInfos.get_Item(int.Parse(mapDic.get_Item("chapterId")));
			ChapterNumber.text = readOnlyDictionary7.get_Item("chapterNumber");
			ChapterName.text = readOnlyDictionary7.get_Item("chapterName");
			StoryName.text = mapDic.get_Item("mapName");
			StoryName.gameObject.SetActive(value: true);
			MapName.gameObject.SetActive(value: false);
			Line3.SetActive(value: false);
			break;
		}
		case 4:
		case 9:
		{
			List<IReadOnlyDictionary<string, string>> list = LogicCache.DicExtendChapterConfig.get_Item(mapDic.get_Item("type"));
			IReadOnlyDictionary<string, string> readOnlyDictionary3 = new Dictionary<string, string>();
			foreach (IReadOnlyDictionary<string, string> item2 in list)
			{
				if (item2.get_Item("chapterId") == mapDic.get_Item("chapterId"))
				{
					readOnlyDictionary3 = item2;
				}
			}
			ChapterNumber.text = readOnlyDictionary3.get_Item("chapterNumber");
			ChapterName.text = readOnlyDictionary3.get_Item("chapterName");
			IReadOnlyDictionary<string, string> readOnlyDictionary4 = LogicCache.DicExtendChapterStoryLineConfig.get_Item(int.Parse(mapDic.get_Item("chapterId")) + "_" + mapDic.get_Item("storyLineID"));
			StoryName.text = readOnlyDictionary4.get_Item("name");
			StoryName.gameObject.SetActive(value: true);
			MapName.text = mapDic.get_Item("mapName");
			MapName.gameObject.SetActive(value: true);
			Line3.SetActive(value: true);
			break;
		}
		case 7:
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicActivityChapterConfig.get_Item(num + "_" + mapDic.get_Item("chapterId"));
			ChapterNumber.text = readOnlyDictionary2.get_Item("chapterNumber");
			ChapterName.text = readOnlyDictionary2.get_Item("chapterName");
			StoryName.text = mapDic.get_Item("mapName");
			StoryName.gameObject.SetActive(value: true);
			MapName.gameObject.SetActive(value: false);
			Line3.SetActive(value: false);
			break;
		}
		case 12:
		case 13:
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicMultiRaidConfigByType.get_Item(num + "_" + mapDic.get_Item("chapterId"));
			ChapterNumber.text = readOnlyDictionary.get_Item("chapterNumber");
			ChapterName.text = readOnlyDictionary.get_Item("chapterName");
			IReadOnlyDictionary<string, string> storyLineConfigByKey = LogicCache.GetStoryLineConfigByKey(num, int.Parse(mapDic.get_Item("chapterId")), int.Parse(mapDic.get_Item("storyLineID")));
			StoryName.text = storyLineConfigByKey.get_Item("name");
			StoryName.gameObject.SetActive(value: true);
			Line3.SetActive(value: false);
			break;
		}
		}
		WMResourcesHelper.LoadTextureToRawImage(MapInfoPicture, "Textures/ChapterStoryLine/" + mapDic.get_Item("map_info_picture") + ".png", (Texture tex) =>
		{
			MapInfoPicture.SetNativeSize();
		});
		int num2 = int.Parse(mapDic.get_Item("time"));
		BattleTime battleTime = (BattleTime)num2;
		if (battleTime == BattleTime.NighttimeWithSkill)
		{
			num2 = 1;
		}
		WMResourcesHelper.LoadSpriteToImage(TimeImage, "WeatherType", "battleTime-" + num2);
		if (int.Parse(mapDic.get_Item("weather")) == 0)
		{
			WeatherImage.gameObject.SetActive(value: false);
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(WeatherImage, "WeatherType", "weather-" + mapDic.get_Item("weather"));
		}
		Climate climate = (Climate)int.Parse(mapDic.get_Item("climate"));
		WMResourcesHelper.LoadSpriteToImage(ClimateImage, "WeatherType", "climate-" + mapDic.get_Item("climate"));
		Terrain terrain = (Terrain)int.Parse(mapDic.get_Item("terrain"));
		WMResourcesHelper.LoadSpriteToImage(TerrainImage, "WeatherType", "terrain-" + mapDic.get_Item("terrain"));
		Ordinary.SetActive(!mapRecordInfo.IsElite);
		Elite.SetActive(mapRecordInfo.IsElite);
		LayoutRebuilder.ForceRebuildLayoutImmediate(ChapterGroup);
		_teamId = int.Parse(Cookie.GetPrivate("lastEnterTeam", "1"));
		string[] array = mapDic.get_Item("limit_soldiers").Split(';');
		for (int num3 = 0; num3 < array.Length; num3++)
		{
			_needArmyType.Add((ArmyType)int.Parse(array[num3]));
		}
		if (mapDic.ContainsKey("limit_soldier_type") && !string.IsNullOrEmpty(mapDic.get_Item("limit_soldier_type")))
		{
			string[] array2 = mapDic.get_Item("limit_soldier_type").Split(';');
			for (int num4 = 0; num4 < array2.Length; num4++)
			{
				_needArmySolider.Add((ArmySoldier)int.Parse(array2[num4]));
			}
		}
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		List<int> list5 = MapData.ParseFixedCardIds(mapDic, list3, list4);
		Dictionary<int, CardBaseModel> tryCards = MapData.ParseTryCards(mapDic.get_Item("id"));
		if (list5.Count > 0)
		{
			mapRecordInfo.TeamId = 1;
			_teamId = 1;
		}
		bool flag = mapRecordInfo.LastTime == "0";
		if (!flag && mapRecordInfo.DicNormalGroups.ContainsKey(mapRecordInfo.TeamId) && _mapData.FixedOrExcept != RaidMapType.Except)
		{
			CardGroupModel cardGroupModel = CardGroupManager.Inst.DicNormalGroups.get_Item(mapRecordInfo.TeamId);
			cardGroupModel.CardList.Clear();
			foreach (int card in mapRecordInfo.DicNormalGroups.get_Item(mapRecordInfo.TeamId).CardList)
			{
				cardGroupModel.CardList.Add(card);
			}
			CardGroupManager.Inst.DicNormalGroups.get_Item(_teamId).CheckFixedCardIds(list5);
			CardFieldCtrl.InitShowCardField(_needArmyType, _needArmySolider, mapRecordInfo.TeamId, mapDic, this, list5, list3, list4, tryCards);
			TeamFieldCtrl.InitShowTeam(_needArmyType, _needArmySolider, mapRecordInfo.TeamId, mapRecordInfo.CardPosInBattle, flag, mapDic, this, list5, list3, list4, tryCards, mapRecordInfo.IsFromMapEditor, _typeId, mapRecordInfo.HaveWin);
		}
		else
		{
			CardGroupManager.Inst.DicNormalGroups.get_Item(_teamId).CheckFixedCardIds(list5);
			CardFieldCtrl.InitShowCardField(_needArmyType, _needArmySolider, _teamId, mapDic, this, list5, list3, list4, tryCards);
			TeamFieldCtrl.InitShowTeam(_needArmyType, _needArmySolider, _teamId, mapRecordInfo.CardPosInBattle, flag, mapDic, this, list5, list3, list4, tryCards, mapRecordInfo.IsFromMapEditor, _typeId, mapRecordInfo.HaveWin);
		}
		Mask.SetActive(value: false);
		TeamFieldCtrl.ChangeBtnsStatus(enable: false);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)_typeId);
		dictionary.set_Item("chapterId", (object)_chapterId);
		dictionary.set_Item("mapId", (object)_mapId);
		RpcClient.inst.RpcWait("main.logic_support_card.get_map_support_card", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (int.Parse(dictionary2.get_Item("code").ToString()) == 0)
			{
			}
			TeamFieldCtrl.SetNeedSetSelfSupportCard(bool.Parse(dictionary2.get_Item("needSetSelfSpCard").ToString()));
			TeamFieldCtrl.ChangeBtnsStatus(enable: true);
		}, (string ex) =>
		{
			TeamFieldCtrl.ChangeBtnsStatus(enable: true);
			Debug.LogError("CardGroupV2Ctrl.Init error: " + ex.ToString());
		});
		if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.SupportUnit) && FeatureUnlockManager.FinishFeatureGuide(FeatureType.SupportUnit))
		{
			FeatureUnlockManager.ShowGuideDictionary(FeatureType.SupportUnit);
		}
	}

	public void OnChangeTeam(int teamId)
	{
		_teamId = teamId;
		CardFieldCtrl.OnChangeTeam(teamId);
	}

	public void OnTeamRemoveCard(int CardId)
	{
		UpdateCardGroupWhitOutRpc();
		CardFieldCtrl.OnTeamRemoveCard(CardId);
	}

	public bool OnSelectCardFromCardField(bool isTry, int cardId)
	{
		bool flag = TeamFieldCtrl.OnSelectCard(cardId, isTry);
		if (flag)
		{
			UpdateCardGroupWhitOutRpc();
			if (!TeamFieldCtrl.CheckCurSupportCardCanKeep())
			{
				OnRemoveSupportCard(needChangeUI: false);
				TeamFieldCtrl.RemoveSupportCard();
			}
		}
		return flag;
	}

	public void AutoRefreshSupportCardWhenShow()
	{
		if (SupportCardField.activeSelf)
		{
			SupportCardFieldCtrl.Refresh(needReCalcuTeamMaxEliteAndLv: true);
		}
	}

	public CardGroupSelectedCardItemCtrl GetSelectCardItem()
	{
		if (_selectCardItemHideQueue.Count == 0)
		{
			_selectCardItemHideQueue.Enqueue(CardGroupSelectedCardItemCtrl.GetItem(CardHideParent));
		}
		return _selectCardItemHideQueue.Dequeue();
	}

	public void HideSelectCardItem(CardGroupSelectedCardItemCtrl card)
	{
		card.transform.SetParent(CardHideParent);
		_selectCardItemHideQueue.Enqueue(card);
	}

	public void OnLongPressCard(int cardId, CardGroupSelectedCardItemCtrl cardItem, bool isTry = false)
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(cardId, isStaticModel: false, cardItem.CardModel);
		Input.GetMouseButtonUp(1);
	}

	public void OnLongPressSupportCard(CardBaseModel cardModel)
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(cardModel.CardId, isStaticModel: false, cardModel);
		Input.GetMouseButtonUp(1);
	}

	public void UpdateCardGroupWhitOutRpc()
	{
		_groupDic.Clear();
		_groupList.Clear();
		List<string> currentTeamCardId = TeamFieldCtrl.GetCurrentTeamCardId();
		for (int i = 0; i < currentTeamCardId.Count; i++)
		{
			_groupList.Add(currentTeamCardId.get_Item(i));
		}
		int currentTeamId = TeamFieldCtrl.GetCurrentTeamId();
		_groupDic.set_Item("cardList", (object)_groupList);
		CardGroupManager.Inst.UpdateNormalGroup(currentTeamId, _groupDic);
	}

	public void UpdateCardGroupByTeamId(int teamId)
	{
		List<string> currentTeamCardId = TeamFieldCtrl.GetCurrentTeamCardId();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("teamId", (object)teamId);
		dictionary.set_Item("pcidArr", (object)currentTeamCardId);
		RpcClient.inst.RpcWait("main.logic_card_group.on_updateCardGroup", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			CardGroupManager.Inst.UpdateNormalGroup(teamId, dictionary2.get_Item("corpData") as Dictionary<string, object>);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void UpdateCardGroup()
	{
		List<string> currentTeamCardId = TeamFieldCtrl.GetCurrentTeamCardId();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		int teamId = TeamFieldCtrl.GetCurrentTeamId();
		dictionary.set_Item("teamId", (object)teamId);
		dictionary.set_Item("pcidArr", (object)currentTeamCardId);
		RpcClient.inst.RpcWait("main.logic_card_group.on_updateCardGroup", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			CardGroupManager.Inst.UpdateNormalGroup(teamId, dictionary2.get_Item("corpData") as Dictionary<string, object>);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void ShowSupportCardField(Dictionary<int, CardBaseModel> curTeamCardIdInfoDic, List<int> fixedCardIds, Dictionary<int, CardBaseModel> tryCards, SupportCardData curSupportCardData)
	{
		NormalTitle.SetActive(value: false);
		NormalCardField.SetActive(value: false);
		SupportlTitleAndRefresh.SetActive(value: true);
		SupportCardField.SetActive(value: true);
		SupportCardFieldCtrl.Show(curTeamCardIdInfoDic, fixedCardIds, tryCards, curSupportCardData, _needArmyType, _needArmySolider, this);
	}

	public void ShowSupportCardInfo(SupportCardData supportCardData, bool canRemove)
	{
		TeamFieldCtrl.gameObject.SetActive(value: false);
		SupportCardInfoPanel.gameObject.SetActive(value: true);
		if (canRemove)
		{
		}
		if (_isShowSupport)
		{
			SupportCardFilterPanel.SetActive(value: false);
			_isShowSupport = !_isShowSupport;
		}
	}

	public void HideSupportCardInfo()
	{
		SupportCardInfoPanel.gameObject.SetActive(value: false);
		_isShowSupportCardInfo = false;
	}

	private void OnConfirmSupportCard(object obj)
	{
		SupportCardData supportCardData = (SupportCardData)obj;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("uid", (object)supportCardData.Uid);
		dictionary.set_Item("cardId", (object)supportCardData.CardModel.CardId);
		dictionary.set_Item("typeId", (object)_typeId);
		dictionary.set_Item("chapterId", (object)_chapterId);
		dictionary.set_Item("mapId", (object)_mapId);
		RpcClient.inst.RpcWait("main.logic_support_card.set_map_support_card", dictionary, (object rst) =>
		{
			TeamFieldCtrl.ShowSupportCard(supportCardData);
			OnCloseSupportCard();
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void OnRemoveSupportCard(bool needChangeUI)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)_typeId);
		dictionary.set_Item("chapterId", (object)_chapterId);
		dictionary.set_Item("mapId", (object)_mapId);
		RpcClient.inst.RpcWait("main.logic_support_card.clear_map_support_card", dictionary, (object rst) =>
		{
			if (needChangeUI)
			{
				TeamFieldCtrl.RemoveSupportCard();
				TeamFieldCtrl.gameObject.SetActive(value: true);
				SupportCardFieldCtrl.RemoveSupportCard();
				SupportCardInfoPanel.gameObject.SetActive(value: false);
				SupportCardFieldCtrl.Refresh();
			}
		}, (string ex) =>
		{
			Debug.LogError("CardGroupV2Ctrl.OnRemoveSupportCard error: " + ex.ToString());
			if (needChangeUI)
			{
				AlertManager.ShowMini(ex.ToString());
			}
		});
	}

	private void OnCloseSupportCard()
	{
		TeamFieldCtrl.gameObject.SetActive(value: true);
		SupportCardInfoPanel.gameObject.SetActive(value: false);
		TrySwitchToNormalCardField();
	}

	public void TrySwitchToNormalCardField()
	{
		if (!NormalCardField.activeSelf)
		{
			NormalTitle.SetActive(value: true);
			NormalCardField.SetActive(value: true);
			SupportlTitleAndRefresh.SetActive(value: false);
			SupportCardField.SetActive(value: false);
			SupportCardFieldCtrl.ClearCurShowCard();
		}
	}

	private void OnClickRefreshSupportCard()
	{
		SupportCardFieldCtrl.Refresh();
		if (!TeamFieldCtrl.gameObject.activeSelf)
		{
			SupportCardInfoPanel.gameObject.SetActive(value: false);
			TeamFieldCtrl.gameObject.SetActive(value: true);
			if (_isShowSupport)
			{
				SupportCardFilterPanel.SetActive(value: false);
				_isShowSupport = !_isShowSupport;
			}
		}
	}

	public CheckResult CheckCardCanUseInBattle(bool newCard, bool oldCard)
	{
		if (!oldCard && newCard)
		{
			return CheckResult.Insert;
		}
		if (oldCard && !newCard)
		{
			return CheckResult.Jump;
		}
		return CheckResult.Continue;
	}

	public CheckResult CheckCardNumParam(int newCardNum, int oldCardNum)
	{
		if (newCardNum == oldCardNum)
		{
			return CheckResult.Continue;
		}
		if (newCardNum > oldCardNum)
		{
			return CheckResult.Insert;
		}
		return CheckResult.Jump;
	}

	public CheckResult CheckCardId(int newCardId, int oldCardId)
	{
		if (newCardId < oldCardId)
		{
			return CheckResult.Insert;
		}
		return CheckResult.Jump;
	}

	public string GetTryCardString()
	{
		string text = string.Empty;
		List<int> list = CardFieldCtrl.ReturnTryCardUse();
		for (int i = 0; i < list.Count; i++)
		{
			text = ((i != 0) ? (text + "-" + list.get_Item(i)) : list.get_Item(i).ToString());
		}
		return text;
	}

	public List<int> GetTryCardList()
	{
		return CardFieldCtrl.ReturnTryCardUse();
	}

	public void ShowOrHideFilter()
	{
		TeamFieldCtrl.gameObject.SetActive(_isShow);
		CardFilterPanel.SetActive(!_isShow);
		_isShow = !_isShow;
	}

	public void ShowOrHideFilterSupport()
	{
		if (!_isShowSupport && SupportCardInfoPanel.gameObject.activeSelf)
		{
			_isShowSupportCardInfo = true;
		}
		else if (!_isShowSupport && TeamFieldCtrl.gameObject.activeSelf)
		{
			_isShowSupportCardInfo = false;
		}
		if (_isShowSupportCardInfo)
		{
			SupportCardInfoPanel.gameObject.SetActive(_isShowSupport);
		}
		else
		{
			TeamFieldCtrl.gameObject.SetActive(_isShowSupport);
		}
		SupportCardFilterPanel.SetActive(!_isShowSupport);
		_isShowSupport = !_isShowSupport;
	}

	public void OnClickReturn()
	{
		if (_isShow)
		{
			ShowOrHideFilter();
			return;
		}
		if (_isShowSupport)
		{
			ShowOrHideFilterSupport();
			return;
		}
		UpdateCardGroup();
		HideDialog();
		if (_hideCallback != null)
		{
			_hideCallback();
		}
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	public void ShowMonsterInfo()
	{
		MonsterInfoSceneCtrl.Show(_mapData);
	}
}
