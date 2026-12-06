using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardGroupV3Ctrl : WMBaseDialog
{
	public enum CheckResult
	{
		Insert,
		Continue,
		Jump
	}

	public Transform BG;

	public RawImage BlackBG;

	public GameObject BlackMask;

	public CardGroupMapInfoCtrl MapInfo;

	public GameObject TeamFiled;

	public GameObject Menue;

	public GameObject ChapterInfo;

	public GameObject FiveTeam;

	public GameObject[] FiveTeamPos;

	public GameObject SixTeam;

	public GameObject[] SixTeamPos;

	public GameObject SelectTeamTop;

	public Transform TeamBtnGroup;

	public GameObject FixedTeamTop;

	public GameObject BalanceTip;

	public GameObject LimitTip;

	public GameObject GiveUpBtn;

	public Text EnterText;

	public GameObject CoinsParent;

	public Text ConisYZ;

	public Text ConisJZ;

	private MapData _mapData;

	private string _typeId;

	private int _maxCardInTeam = 6;

	private IReadOnlyDictionary<string, string> _mapConfig;

	private CallbackVoid _hideCallback;

	private MapRecord _mapRecordInfo;

	private List<int> _fixedCardEliteList = new List<int>();

	private List<int> _fixedCardLvList = new List<int>();

	private List<int> _fixedCardIdList = new List<int>();

	private List<int> _fixedCardSkinIds = new List<int>();

	private int _teamId;

	private bool _isFirst;

	private Dictionary<int, CardGroupTeamBtnCtrl> _teamBtnDic = new Dictionary<int, CardGroupTeamBtnCtrl>();

	private Dictionary<int, TeamPosBtnItemCtrl> _teamPosBtnDic = new Dictionary<int, TeamPosBtnItemCtrl>();

	private Dictionary<int, CardBaseModel> _currentTeamCardInfoDic = new Dictionary<int, CardBaseModel>();

	private List<int> _forbidCard = new List<int>();

	private List<int> _currentTeamCardIdList = new List<int>();

	private List<ArmyType> _needArmyType = new List<ArmyType>();

	private List<ArmySoldier> _needArmySolider = new List<ArmySoldier>();

	private bool _isFromMapEditor;

	private List<int> _allCanUseCardIdList;

	private List<int> _balanceCardIdList = new List<int>();

	private int _currentTeamId = -1;

	private int _selectCardId = -1;

	private SupportCardData _curSupportCard;

	private List<int> _quickSelectAndConfirmSortCondList = new List<int> { 0, 1, 16, 14 };

	public static void Show(MapData mapData, MapRecord mapRecordInfo, CallbackVoid hideCallback, bool isFromMapEditor)
	{
		CardGroupV3Ctrl cardGroupV3Ctrl = LogicUtils.AddChild<CardGroupV3Ctrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardGroupV2/CardGroupV3", -1, string.Empty);
		cardGroupV3Ctrl.Init(mapData, mapRecordInfo, hideCallback, isFromMapEditor);
	}

	public void Init(MapData mapData, MapRecord mapRecordInfo, CallbackVoid hideCallback, bool isFromMapEditor)
	{
		_mapData = mapData;
		_mapRecordInfo = mapRecordInfo;
		_isFromMapEditor = isFromMapEditor;
		_hideCallback = hideCallback;
		_mapConfig = LogicCache.GetMapsDicByKey(_mapData.id);
		_maxCardInTeam = _mapData.limitUnitCount;
		int type = (int)_mapData.type;
		_typeId = type.ToString();
		_balanceCardIdList.Clear();
		BalanceTip.SetActive(_mapData.useBalance);
		LimitTip.SetActive(_mapData.isLimitStars);
		_teamId = int.Parse(Cookie.GetPrivate("lastEnterTeam", "1"));
		string[] array = _mapData.limitArmyTypeParam.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			_needArmyType.Add((ArmyType)int.Parse(array[i]));
		}
		_needArmySolider.Clear();
		if (string.IsNullOrEmpty(mapData.limitArmySoldierParam))
		{
			List<ArmyType> list = new List<ArmyType>();
			string[] array2 = mapData.limitArmyTypeParam.Split(';');
			string[] array3 = array2;
			foreach (string s in array3)
			{
				list.Add((ArmyType)int.Parse(s));
			}
			foreach (ArmyType item in list)
			{
				_needArmySolider.AddRange(CardGroupManager.TypeSoldiersDic.get_Item(item));
			}
		}
		else
		{
			string[] array4 = mapData.limitArmySoldierParam.Split(';');
			string[] array5 = array4;
			foreach (string s2 in array5)
			{
				_needArmySolider.Add((ArmySoldier)int.Parse(s2));
			}
		}
		if (mapData.type == MapType.MultiRaid || mapData.type == MapType.MultiRaidHard)
		{
			GiveUpBtn.SetActive(value: true);
			if (MultiRaidSceneCtrl.RaidRecordInfo.ContainsKey(mapData.nodeId) && MultiRaidSceneCtrl.RaidRecordInfo.get_Item(mapData.nodeId).Count > 0)
			{
				EnterText.text = HotBehaviour.LANG("1889");
			}
			else
			{
				EnterText.text = HotBehaviour.LANG("232");
			}
		}
		else
		{
			GiveUpBtn.SetActive(value: false);
			EnterText.text = HotBehaviour.LANG("232");
		}
		_allCanUseCardIdList = new List<int>();
		_fixedCardIdList = new List<int>();
		_fixedCardEliteList = new List<int>();
		_fixedCardLvList = new List<int>();
		_fixedCardSkinIds = new List<int>();
		foreach (KeyValuePair<int, CardBaseModel> fixedCardMode in mapData.fixedCardModes)
		{
			_fixedCardIdList.Add(fixedCardMode.Key);
			_fixedCardEliteList.Add(fixedCardMode.Value.Elite);
			_fixedCardLvList.Add(fixedCardMode.Value.Level);
			_fixedCardSkinIds.Add(fixedCardMode.Value.SkinId);
			_allCanUseCardIdList.Add(fixedCardMode.Key);
		}
		if (_fixedCardIdList.Count > 0)
		{
			mapRecordInfo.TeamId = 1;
			_teamId = 1;
		}
		IReadOnlyDictionary<int, CardBaseModel> dicCardIdCards = CardManager.Inst.DicCardIdCards;
		foreach (KeyValuePair<int, CardBaseModel> item2 in dicCardIdCards)
		{
			CardBaseModel value = item2.Value;
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(item2.Key);
			if (!(readOnlyDictionary.get_Item("is_open") == "0") && _needArmySolider.Contains(value.ArmySoldier) && ((mapData.type != MapType.MultiRaid && mapData.type != MapType.MultiRaidHard) || !MultiRaidSceneCtrl.RaidRecordInfo.ContainsKey(mapData.nodeId) || !MultiRaidSceneCtrl.RaidRecordInfo.get_Item(mapData.nodeId).Contains(item2.Key)) && !_allCanUseCardIdList.Contains(value.CardId))
			{
				_allCanUseCardIdList.Add(value.CardId);
			}
		}
		_isFirst = mapRecordInfo.LastTime == "0";
		if (!_isFirst && mapRecordInfo.DicNormalGroups.ContainsKey(mapRecordInfo.TeamId) && mapData.type != MapType.MultiRaid && mapData.type != MapType.MultiRaidHard)
		{
			CardGroupModel cardGroupModel = CardGroupManager.Inst.DicNormalGroups.get_Item(mapRecordInfo.TeamId);
			cardGroupModel.CardList.Clear();
			foreach (int card in mapRecordInfo.DicNormalGroups.get_Item(mapRecordInfo.TeamId).CardList)
			{
				cardGroupModel.CardList.Add(card);
			}
			_teamId = mapRecordInfo.TeamId;
		}
		IReadOnlyDictionary<string, string> storyLineConfigByKey = LogicCache.GetStoryLineConfigByKey(int.Parse(_typeId), int.Parse(_mapData.chapterId), _mapData.storyLineID);
		LogicUtils.AddGameObjectChild(BG, "Effect/UIEffect/" + storyLineConfigByKey.get_Item("bg"), -1, string.Empty)?.SetActive(value: true);
		BlackMask.SetActive(value: true);
		TeamFiled.SetActive(value: true);
		MapInfo.Show(mapData, mapRecordInfo, transform);
		CardGroupManager.Inst.DicNormalGroups.get_Item(_teamId).CheckFixedCardIds(_fixedCardIdList);
		if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.SupportUnit) && FeatureUnlockManager.FinishFeatureGuide(FeatureType.SupportUnit))
		{
			FeatureUnlockManager.ShowGuideDictionary(FeatureType.SupportUnit);
		}
		ShowTeamField();
	}

	private void ShowTeamField()
	{
		int count = CardGroupManager.Inst.DicNormalGroups.Count;
		if (count > 4)
		{
			Debug.LogWarning("队伍数量超过4个，如果是支持超过四个则修改此提示");
		}
		FixedTeamTop.SetActive(value: false);
		SelectTeamTop.SetActive(value: true);
		foreach (KeyValuePair<int, CardGroupModel> dicNormalGroup in CardGroupManager.Inst.DicNormalGroups)
		{
			int key = dicNormalGroup.Key;
			CardGroupTeamBtnCtrl teamBtn = CardGroupTeamBtnCtrl.GetTeamBtn(TeamBtnGroup);
			teamBtn.Init(key, OnClickTeamItem);
			_teamBtnDic.Add(key, teamBtn);
			if (_fixedCardIdList.Count > 0)
			{
				FixedTeamTop.SetActive(value: true);
				SelectTeamTop.SetActive(value: false);
				break;
			}
		}
		if (_mapData.type == MapType.MultiRaid || _mapData.type == MapType.MultiRaidHard)
		{
			FixedTeamTop.SetActive(value: true);
			SelectTeamTop.SetActive(value: false);
		}
		bool flag = _maxCardInTeam == 6;
		SixTeam.SetActive(flag);
		FiveTeam.SetActive(!flag);
		GameObject[] array = ((!flag) ? FiveTeamPos : SixTeamPos);
		_teamPosBtnDic.Clear();
		for (int i = 0; i < array.Length; i++)
		{
			TeamPosBtnItemCtrl item = TeamPosBtnItemCtrl.GetItem(array[i]);
			bool flag2 = i >= _maxCardInTeam;
			item.Show(flag2, ShowSelectPanel, ShowSupportSelectPanel);
			if (!flag2)
			{
				_teamPosBtnDic.Add(i, item);
			}
		}
		_teamBtnDic.get_Item(_teamId).ShowSelectUI(isShow: true);
		OnClickTeamItem(_teamId);
		if (_mapData.type != MapType.BossChallenge && _mapData.type != MapType.MultiRaid && _mapData.type != MapType.MultiRaidHard && !_mapData.isLockUnits)
		{
			_teamPosBtnDic.get_Item(_teamPosBtnDic.Count - 1).ShowSupportBtn();
		}
	}

	private void OnClickTeamItem(int id)
	{
		if (_currentTeamId == id)
		{
			return;
		}
		if (_teamBtnDic.ContainsKey(_currentTeamId))
		{
			_teamBtnDic.get_Item(_currentTeamId).ShowSelectUI(isShow: false);
		}
		if (_currentTeamId != -1)
		{
			UpdateCardGroupByTeamId(_currentTeamId);
		}
		_currentTeamId = id;
		ClearCurrentShowCard();
		List<int> list = new List<int>();
		List<int> cardList = CardGroupManager.Inst.DicNormalGroups.get_Item(id).CardList;
		for (int i = 0; i < cardList.Count; i++)
		{
			if ((_mapData.type != MapType.MultiRaid && _mapData.type != MapType.MultiRaidHard) || !MultiRaidSceneCtrl.RaidRecordInfo.ContainsKey(_mapData.nodeId) || !MultiRaidSceneCtrl.RaidRecordInfo.get_Item(_mapData.nodeId).Contains(cardList.get_Item(i)))
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(cardList.get_Item(i));
				if (!(readOnlyDictionary.get_Item("is_open") == "0") || _fixedCardIdList.Contains(cardList.get_Item(i)))
				{
					list.Add(cardList.get_Item(i));
				}
			}
		}
		bool flag = false;
		list = SortCardIdListAndClassify(list);
		if (_maxCardInTeam < list.Count)
		{
			list.RemoveRange(_maxCardInTeam, list.Count - _maxCardInTeam);
			flag = true;
		}
		for (int j = 0; j < list.Count; j++)
		{
			OnSelectCard(j, list.get_Item(j));
		}
		if (flag)
		{
			UpdateCardGroupByTeamId(_currentTeamId);
		}
		if (!CheckCurSupportCardCanKeep())
		{
			OnRemoveSupportCard(needChangeUI: false);
			if (_currentTeamCardIdList.Count < _maxCardInTeam)
			{
				RemoveSupportCard();
			}
		}
		else if (_currentTeamCardIdList.Count >= _maxCardInTeam && _curSupportCard != null)
		{
			OnRemoveSupportCard(needChangeUI: true);
		}
	}

	public void OnSelectCard(int index, int cardId)
	{
		if (!_currentTeamCardIdList.Contains(cardId))
		{
			bool flag = _fixedCardIdList.Contains(cardId);
			int num = _fixedCardIdList.IndexOf(cardId);
			int num2 = ((num != -1) ? _fixedCardEliteList.get_Item(num) : 0);
			int num3 = ((num == -1) ? 1 : _fixedCardLvList.get_Item(num));
			int skin = ((num == -1) ? (-1) : _fixedCardSkinIds.get_Item(num));
			CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(cardId, num2, num3);
			if (cardByCardId.Elite < num2 || (cardByCardId.Elite == num2 && cardByCardId.Level < num3))
			{
				cardByCardId = CardManager.Inst.GetCardByCardId(cardId, num2, num3, initNew: true, skin);
			}
			if (_mapData.useBalance && (cardByCardId.Elite < _mapData.recommendElite || (cardByCardId.Elite == _mapData.recommendElite && cardByCardId.Level < _mapData.recommendLevel)))
			{
				cardByCardId = CardManager.Inst.GetCardByCardId(cardId, _mapData.recommendElite, _mapData.recommendLevel, initNew: true, cardByCardId.SkinId, cardByCardId);
				_balanceCardIdList.Add(cardId);
			}
			bool flag2 = !CheckCardCanEnterBattle(cardByCardId.ArmyTypes) || !CheckCardCanEnterBattleBySolider(cardByCardId.ArmySoldier) || !CheckCardCanEnterBattleByCardId(cardByCardId.CardId) || !CheckCardCanEnterNotWinBattleByCardId(cardByCardId.CardId);
			if (_mapData.isLimitStars && cardByCardId.Stars > _mapData.limitStars)
			{
				flag2 = true;
			}
			if (flag)
			{
				flag2 = false;
			}
			if (flag2)
			{
				_forbidCard.Add(cardByCardId.CardId);
			}
			_currentTeamCardIdList.Add(cardId);
			_currentTeamCardInfoDic.Add(cardId, cardByCardId);
			_teamPosBtnDic.get_Item(index).ShowCardInfo(cardByCardId, isSupport: false, flag, flag2, _balanceCardIdList.Contains(cardId));
		}
	}

	private void ClearCurrentShowCard()
	{
		foreach (KeyValuePair<int, TeamPosBtnItemCtrl> item in _teamPosBtnDic)
		{
			if (!item.Value.GetIsSupport())
			{
				item.Value.ShowCardInfo();
			}
		}
		_currentTeamCardInfoDic.Clear();
		_currentTeamCardIdList.Clear();
		_forbidCard.Clear();
	}

	public void ShowSelectPanel(int cardId)
	{
		if (_fixedCardIdList.Contains(cardId))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("735"));
			return;
		}
		if (_forbidCard.Count != 0)
		{
			foreach (KeyValuePair<int, TeamPosBtnItemCtrl> item in _teamPosBtnDic)
			{
				if (_forbidCard.Contains(item.Value.GetShowCardId()))
				{
					item.Value.ShowCardInfo();
				}
			}
			for (int i = 0; i < _forbidCard.Count; i++)
			{
				if (_currentTeamCardIdList.Contains(_forbidCard.get_Item(i)))
				{
					_currentTeamCardIdList.Remove(_forbidCard.get_Item(i));
					_currentTeamCardInfoDic.Remove(_forbidCard.get_Item(i));
				}
			}
			_forbidCard.Clear();
			UpdateCardGroupByTeamId(_currentTeamId);
		}
		if (!_currentTeamCardIdList.Contains(cardId) && _allCanUseCardIdList.Count <= _currentTeamCardIdList.Count)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1906"));
			return;
		}
		HideAllPanel(isShow: false);
		_selectCardId = cardId;
		if (cardId == -1 || !_currentTeamCardInfoDic.ContainsKey(cardId))
		{
			CardGroupSelectCardPanelCtrl.Show(_mapData, _mapRecordInfo, _currentTeamId, _currentTeamCardIdList, ChangeOneCard, ChangeTeam, () =>
			{
				HideAllPanel(isShow: true);
			});
		}
		else
		{
			CardGroupSelectCardPanelCtrl.Show(_mapData, _mapRecordInfo, _currentTeamId, _currentTeamCardIdList, ChangeOneCard, ChangeTeam, () =>
			{
				HideAllPanel(isShow: true);
			}, _currentTeamCardInfoDic.get_Item(cardId));
		}
	}

	private void ChangeTeam(List<int> teamCards)
	{
		if (teamCards.Count >= _maxCardInTeam)
		{
			OnRemoveSupportCard(needChangeUI: true);
		}
		ClearCurrentShowCard();
		for (int i = 0; i < teamCards.Count; i++)
		{
			if (_curSupportCard != null && teamCards.get_Item(i) == _curSupportCard.CardModel.CardId)
			{
				OnRemoveSupportCard(needChangeUI: true);
			}
			OnSelectCard(i, teamCards.get_Item(i));
		}
		UpdateCardGroupByTeamId(_currentTeamId);
	}

	private void ChangeOneCard(int cardId)
	{
		if ((cardId != -1 || _selectCardId != -1) && (cardId != -1 || _currentTeamCardInfoDic.ContainsKey(_selectCardId)) && cardId != _selectCardId && (_selectCardId != -1 || !_currentTeamCardIdList.Contains(cardId)) && !_fixedCardIdList.Contains(cardId))
		{
			List<int> list = new List<int>();
			list.AddRange(_currentTeamCardIdList);
			if (cardId == -1 && _currentTeamCardInfoDic.ContainsKey(_selectCardId))
			{
				list.Remove(_selectCardId);
			}
			else if (cardId != -1 && _selectCardId != -1 && !_currentTeamCardInfoDic.ContainsKey(_selectCardId))
			{
				list.Add(cardId);
				OnRemoveSupportCard(needChangeUI: true);
			}
			else if (_selectCardId != -1 && list.Contains(cardId))
			{
				int index = list.IndexOf(_selectCardId);
				int index2 = list.IndexOf(cardId);
				list.set_Item(index, cardId);
				list.set_Item(index2, _selectCardId);
			}
			else if (_selectCardId != -1)
			{
				int index3 = list.IndexOf(_selectCardId);
				list.set_Item(index3, cardId);
			}
			else
			{
				list.Add(cardId);
			}
			_selectCardId = -1;
			ChangeTeam(list);
		}
	}

	public void ShowSupportSelectPanel(int cardId)
	{
		if (LocalPlayer.inst.model.support_card_list.Count <= 0)
		{
			AlertManager.ShowModal(HotBehaviour.LANG("1564"), () =>
			{
				if (!FeatureUnlockManager.FeatureLocked(FeatureType.PersonalInfo, showTips: true))
				{
					PersonalInfoSceneCtrl.Show(isShowOther: false, string.Empty, string.Empty, () =>
					{
						if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
						{
							GameAudioManger.Inst.StopVoice(isCallBack: false);
							WMSceneManager.inst.Forward(Scenes.MainScene);
						}
					}, autoOpenSetSpCard: true, (int count) =>
					{
					});
				}
			}, null, string.Empty, string.Empty);
		}
		else
		{
			HideAllPanel(isShow: false);
			SupportCardPanelCtrl.Show().InitAndRefresh(_mapData, _mapRecordInfo, _currentTeamCardInfoDic, _curSupportCard, _needArmyType, _needArmySolider, ChangeSupportCard, () =>
			{
				HideAllPanel(isShow: true);
			});
		}
	}

	private void ChangeSupportCard(object obj)
	{
		if (obj == null)
		{
			OnRemoveSupportCard(needChangeUI: true);
		}
		else
		{
			OnConfirmSupportCard(obj);
		}
	}

	private void UpdateCardGroupByTeamId(int teamId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("teamId", (object)teamId);
		dictionary.set_Item("pcidArr", (object)_currentTeamCardIdList);
		RpcClient.inst.RpcWait("main.logic_card_group.on_updateCardGroup", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			CardGroupManager.Inst.UpdateNormalGroup(teamId, dictionary2.get_Item("corpData") as Dictionary<string, object>);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void OnConfirmSupportCard(object obj)
	{
		SupportCardData supportCardData = (SupportCardData)obj;
		if (_curSupportCard == null || !(_curSupportCard.Uid == supportCardData.Uid) || _curSupportCard.CardModel.CardId != supportCardData.CardModel.CardId)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("uid", (object)supportCardData.Uid);
			dictionary.set_Item("cardId", (object)supportCardData.CardModel.CardId);
			dictionary.set_Item("typeId", (object)_typeId);
			dictionary.set_Item("chapterId", (object)_mapData.chapterId);
			dictionary.set_Item("mapId", (object)_mapData.id);
			RpcClient.inst.RpcWait("main.logic_support_card.set_map_support_card", dictionary, (object rst) =>
			{
				ShowSupportCard(supportCardData);
			}, (string ex) =>
			{
				AlertManager.ShowMini(ex.ToString());
			});
		}
	}

	public void OnRemoveSupportCard(bool needChangeUI)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)_typeId);
		dictionary.set_Item("chapterId", (object)_mapData.chapterId);
		dictionary.set_Item("mapId", (object)_mapData.id);
		RpcClient.inst.RpcWait("main.logic_support_card.clear_map_support_card", dictionary, (object rst) =>
		{
			if (needChangeUI)
			{
				RemoveSupportCard();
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

	public void ShowSupportCard(SupportCardData supportCardData, bool needCheckLevel = false)
	{
		_curSupportCard = supportCardData;
		if (needCheckLevel && !CheckCurSupportCardCanKeep(checkPlayerLevel: true))
		{
			OnRemoveSupportCard(needChangeUI: false);
			_curSupportCard = null;
			return;
		}
		_teamPosBtnDic.get_Item(_maxCardInTeam - 1).ShowCardInfo(_curSupportCard.CardModel, isSupport: true);
		if (_currentTeamCardIdList.Count == _maxCardInTeam)
		{
			int num = _currentTeamCardIdList.get_Item(_maxCardInTeam - 1);
			_currentTeamCardIdList.Remove(num);
			_currentTeamCardInfoDic.Remove(num);
			UpdateCardGroupByTeamId(_currentTeamId);
		}
	}

	public bool CheckCurSupportCardCanKeep(bool checkPlayerLevel = false)
	{
		if (_curSupportCard == null)
		{
			return true;
		}
		if (_currentTeamCardIdList.Contains(_curSupportCard.CardModel.CardId))
		{
			return false;
		}
		if (_fixedCardIdList.Contains(_curSupportCard.CardModel.CardId))
		{
			return false;
		}
		int num = 0;
		int num2 = 1;
		foreach (KeyValuePair<int, CardBaseModel> item in _currentTeamCardInfoDic)
		{
			CardBaseModel value = item.Value;
			if (CheckCardCanEnterBattle(value.ArmyTypes) && CheckCardCanEnterBattleBySolider(value.ArmySoldier) && CheckCardCanEnterBattleByCardId(value.CardId) && CheckCardCanEnterNotWinBattleByCardId(value.CardId) && value.Elite > num)
			{
				num = value.Elite;
			}
		}
		foreach (KeyValuePair<int, CardBaseModel> item2 in _currentTeamCardInfoDic)
		{
			CardBaseModel value2 = item2.Value;
			if (CheckCardCanEnterBattle(value2.ArmyTypes) && CheckCardCanEnterBattleBySolider(value2.ArmySoldier) && CheckCardCanEnterBattleByCardId(value2.CardId) && CheckCardCanEnterNotWinBattleByCardId(value2.CardId) && value2.Elite >= num && value2.Level > num2)
			{
				num2 = value2.Level;
			}
		}
		return _curSupportCard.CardModel.Elite == num && _curSupportCard.CardModel.Level >= num2 && _curSupportCard.CardModel.Level <= num2 + 5 && (!checkPlayerLevel || (_curSupportCard.PlayerLevel >= LocalPlayer.inst.model.level && _curSupportCard.PlayerLevel <= LocalPlayer.inst.model.level + 5));
	}

	public void RemoveSupportCard()
	{
		if (_teamPosBtnDic.get_Item(_maxCardInTeam - 1).GetIsSupport())
		{
			_teamPosBtnDic.get_Item(_maxCardInTeam - 1).ShowCardInfo();
		}
		_curSupportCard = null;
	}

	public void StartBattle()
	{
		LocalPlayer.inst.model.RefreshLastLevelStrength(LocalPlayer.inst.model.asyn_strength);
		UpdateCardGroupByTeamId(_currentTeamId);
		if (_currentTeamCardIdList.Count == 0)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("416"));
		}
		else if (_forbidCard.Count > 0)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("778"));
		}
		else
		{
			if (LocalPlayer.inst.model.asyn_strength < _mapData.strength)
			{
				return;
			}
			if ((_mapData.type == MapType.MultiRaid || _mapData.type == MapType.MultiRaidHard) && MultiRaidSceneCtrl.RaidRecordInfo.ContainsKey(_mapData.nodeId))
			{
				for (int i = 0; i < _currentTeamCardIdList.Count; i++)
				{
					if (MultiRaidSceneCtrl.RaidRecordInfo.get_Item(_mapData.nodeId).Contains(_currentTeamCardIdList.get_Item(i)))
					{
						AlertManager.ShowMini(HotBehaviour.LANG("778"));
						return;
					}
				}
			}
			Cookie.SetPrivate("lastEnterTeam", _currentTeamId.ToString());
			Cookie.SetPrivate("storyStartTime", RpcClient.inst.ServerTime.ToString());
			BeforeEnterBattle();
		}
	}

	private void BeforeEnterBattle()
	{
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.EnterBattle);
		List<int> value = new List<int>();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)_typeId);
		dictionary.set_Item("mapId", (object)_mapData.id);
		dictionary.set_Item("teamId", (object)_currentTeamId);
		dictionary.set_Item("cardIds", (object)CardGroupManager.Inst.DicNormalGroups.get_Item(_currentTeamId).CardList);
		dictionary.set_Item("tryCards", (object)value);
		RpcClient.inst.RpcWait("main.logic_chapter.on_battle_Map", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.ContainsKey("unlock_dictionary_stage"))
			{
				FeatureUnlockManager.BeforeBattleUnlockGuideDictionary(dictionary2.get_Item("unlock_dictionary_stage"));
			}
			int num = int.Parse(_typeId);
			if (_mapData.type == MapType.Elite || _mapData.type == MapType.Main)
			{
				num = 1;
			}
			else if (_mapData.type == MapType.GaindenElite || _mapData.type == MapType.Gainden)
			{
				num = 4;
			}
			else if (num == 15 || num == 14)
			{
				num = 14;
			}
			else if (_mapData.type != MapType.Activity)
			{
				if (_mapData.type == MapType.MultiRaid || _mapData.type == MapType.MultiRaidHard)
				{
					MapData.starsRecord.Clear();
					MapData.starsRecord.Add(_mapRecordInfo.FinishStar1State);
					MapData.starsRecord.Add(_mapRecordInfo.FinishStar2State);
					MapData.starsRecord.Add(_mapRecordInfo.FinishStar3State);
				}
				else if (_mapData.type != MapType.Resource)
				{
					EnterBattle();
					return;
				}
			}
			if (!Define.EntryTestMap)
			{
				Cookie.SetPrivate("LastBattle" + num + "_" + _mapData.chapterId + "_" + _mapData.storyLineID, _typeId + "_" + _mapData.chapterId + "_" + _mapData.storyLineID + "_" + _mapData.nodeId + "_" + _mapData.id);
			}
			EnterBattle();
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void EnterBattle()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("mapType", (object)_typeId);
		dictionary.set_Item("mapId", (object)_mapData.id);
		dictionary.set_Item("teamId", (object)_currentTeamId);
		dictionary.set_Item("teamUnitPos", (object)_mapRecordInfo.CardPosInBattle);
		dictionary.set_Item("isFirst", (object)_isFirst);
		dictionary.set_Item("haveWin", (object)_mapRecordInfo.HaveWin);
		if (_mapData.type == MapType.BossChallenge)
		{
			dictionary.set_Item("bossId", (object)_mapData.bossId);
			dictionary.set_Item("bossShowCount", (object)_mapData.bossShowCount);
			dictionary.set_Item("bossHighestScore", (object)_mapData.bossHighestScore);
		}
		if (_curSupportCard != null)
		{
			dictionary.set_Item("supportCard", (object)_curSupportCard.CardModel);
		}
		if (_isFromMapEditor)
		{
			WMSceneManager.inst.ReplaceScene(Scenes.BattleScene, dictionary);
		}
		else
		{
			WMSceneManager.inst.Forward(Scenes.BattleScene, dictionary);
		}
		HideDialog();
	}

	public void OnClickReturn()
	{
		if (_mapData.type == MapType.MultiRaid || _mapData.type == MapType.MultiRaidHard)
		{
			AlertManager.ShowModal(HotBehaviour.LANG("2093"), () =>
			{
				UpdateCardGroupByTeamId(_currentTeamId);
				HideDialog();
				if (_hideCallback != null)
				{
					_hideCallback();
				}
			}, null, string.Empty, string.Empty);
		}
		else
		{
			UpdateCardGroupByTeamId(_currentTeamId);
			HideDialog();
			if (_hideCallback != null)
			{
				_hideCallback();
			}
		}
	}

	public void OnClickGiveUp()
	{
		AlertManager.ShowModal(HotBehaviour.LANG("2093"), () =>
		{
			MultiRaidSceneCtrl.RaidRecordInfo.Clear();
			HideDialog();
			if (_hideCallback != null)
			{
				_hideCallback();
			}
		}, null, string.Empty, string.Empty);
	}

	public void OnClickReturnMainscene()
	{
		if (WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene)
		{
			return;
		}
		if (_mapData.type == MapType.MultiRaid || _mapData.type == MapType.MultiRaidHard)
		{
			AlertManager.ShowModal(HotBehaviour.LANG("2093"), () =>
			{
				GameAudioManger.Inst.StopVoice(isCallBack: false);
				WMSceneManager.inst.Forward(Scenes.MainScene);
			}, null, string.Empty, string.Empty);
		}
		else
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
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

	private bool CheckCardCanEnterBattle(List<ArmyType> types)
	{
		for (int i = 0; i < types.Count; i++)
		{
			if (_needArmyType.Contains(types.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckCardCanEnterBattleBySolider(ArmySoldier type)
	{
		if (_needArmySolider.Count == 0)
		{
			return true;
		}
		if (_needArmySolider.Contains(type))
		{
			return true;
		}
		return false;
	}

	private bool CheckCardCanEnterBattleByCardId(int cardId)
	{
		return !_mapData.limitCards.Contains(cardId);
	}

	private bool CheckCardCanEnterNotWinBattleByCardId(int cardId)
	{
		if (_mapRecordInfo.HaveWin)
		{
			return true;
		}
		return !_mapData.notWinLimitCards.Contains(cardId);
	}

	private void HideAllPanel(bool isShow)
	{
		MapInfo.gameObject.SetActive(isShow);
		TeamFiled.SetActive(isShow);
		Menue.SetActive(isShow);
		ChapterInfo.SetActive(isShow);
	}

	public List<int> SortCardIdListAndClassify(List<int> cardIdList)
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		CardSort cardSort = new CardSort();
		cardSort.SortCardId(cardIdList, _quickSelectAndConfirmSortCondList, _fixedCardIdList, _fixedCardEliteList, _fixedCardLvList);
		foreach (int cardId in cardIdList)
		{
			if (_fixedCardIdList.Contains(cardId))
			{
				list.Add(cardId);
			}
			else
			{
				list2.Add(cardId);
			}
		}
		List<int> list3 = new List<int>();
		list3.AddRange(list);
		list3.AddRange(list2);
		return list3;
	}

	public void ShowBalanceTip()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("2031"));
	}

	public void ShowLimitTip()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("2032"));
	}
}
