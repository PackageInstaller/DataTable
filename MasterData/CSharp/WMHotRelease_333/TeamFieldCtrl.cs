using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TeamFieldCtrl : HotBehaviour
{
	public Transform TeamBtnParent;

	public Transform CardParent;

	public Transform SupportCardFaceAnchor;

	public WmCommonButton EnterBattleBtn;

	public WmCommonButton SupportCardBtn;

	public WmCommonButton EnterBigBattleBtn;

	public List<GameObject> DisableIconList;

	public Text TeamCardCount;

	public Text SupportCardNameText;

	public GameObject FixTeam;

	private Dictionary<int, CardBaseModel> _currentTeamCardInfoDic = new Dictionary<int, CardBaseModel>();

	private Dictionary<int, CardGroupSelectedCardItemCtrl> _currentTeamCardItemDic = new Dictionary<int, CardGroupSelectedCardItemCtrl>();

	private Dictionary<int, CardGroupTeamBtnCtrl> _teamBtnDic = new Dictionary<int, CardGroupTeamBtnCtrl>();

	private Dictionary<int, bool> _cardCanUseInBattleDic = new Dictionary<int, bool>();

	private List<int> _currentTeamCardIdList = new List<int>();

	private List<int> _forbidCard = new List<int>();

	private SupportCardData _curSupportCard;

	private IReadOnlyDictionary<string, string> _mapInfo;

	private Dictionary<ArmyType, int> _typeSortWeight = new Dictionary<ArmyType, int>
	{
		{
			ArmyType.Land,
			2
		},
		{
			ArmyType.Air,
			1
		},
		{
			ArmyType.Sea,
			0
		}
	};

	private List<ArmyType> _needArmyType;

	private List<ArmySoldier> _needArmySolider;

	private int _maxCardInTeam = 6;

	private int _currentTeamId = -1;

	private string _teamUnitPos;

	private bool _isFirst;

	private bool _haveWin;

	private bool _isFromMapEditor;

	private CardGroupV2Ctrl _cardGroupCtrl;

	private List<int> _fixedCardIds = new List<int>();

	private List<int> _fixedCardElite;

	private List<int> _fixedCardLv;

	private Dictionary<int, CardBaseModel> _tryCards = new Dictionary<int, CardBaseModel>();

	private SupportCardItemCtrl _supportCardItem;

	private bool _needSetSelfSupportCard;

	private MapData _mapData;

	private int _beforeTeamId = -1;

	private void Awake()
	{
	}

	public void InitShowTeam(List<ArmyType> needArmyType, List<ArmySoldier> needArmySolider, int teamId, string teamUnitPos, bool isFirst, IReadOnlyDictionary<string, string> mapInfo, CardGroupV2Ctrl cardGroupCtrl, List<int> fixedCardIds, List<int> fixedCardElite, List<int> fixedCardLv, Dictionary<int, CardBaseModel> tryCards, bool isFromMapEditor, string typeId, bool haveWin)
	{
		_mapData = new MapData(mapInfo.get_Item("id"));
		_mapInfo = mapInfo;
		_maxCardInTeam = int.Parse(_mapInfo.get_Item("limit_count"));
		ShowPosImage();
		_fixedCardIds = fixedCardIds;
		_fixedCardElite = fixedCardElite;
		_fixedCardLv = fixedCardLv;
		_teamUnitPos = teamUnitPos;
		_tryCards = tryCards;
		_isFirst = isFirst;
		_haveWin = haveWin;
		_cardGroupCtrl = cardGroupCtrl;
		_needArmyType = needArmyType;
		_needArmySolider = needArmySolider;
		_isFromMapEditor = isFromMapEditor;
		int count = CardGroupManager.Inst.DicNormalGroups.Count;
		if (count > 4)
		{
			Debug.LogWarning("队伍数量超过4个，如果是支持超过四个则修改此提示");
		}
		FixTeam.SetActive(value: false);
		foreach (KeyValuePair<int, CardGroupModel> dicNormalGroup in CardGroupManager.Inst.DicNormalGroups)
		{
			int key = dicNormalGroup.Key;
			CardGroupTeamBtnCtrl teamBtn = CardGroupTeamBtnCtrl.GetTeamBtn(TeamBtnParent);
			teamBtn.Init(key, OnClickTeamItem);
			_teamBtnDic.Add(key, teamBtn);
			if (_fixedCardIds.Count > 0)
			{
				FixTeam.SetActive(value: true);
				TeamBtnParent.gameObject.SetActive(value: false);
				break;
			}
		}
		if (int.Parse(typeId) == 12 || int.Parse(typeId) == 13)
		{
			FixTeam.SetActive(value: true);
			TeamBtnParent.gameObject.SetActive(value: false);
		}
		_teamBtnDic.get_Item(teamId).ShowSelectUI(isShow: true);
		OnClickTeamItem(teamId);
		if (int.Parse(typeId) == 11 || int.Parse(typeId) == 12 || int.Parse(typeId) == 13)
		{
			EnterBigBattleBtn.onClick.AddListener(StartBattle);
			EnterBattleBtn.gameObject.SetActive(value: false);
			SupportCardBtn.gameObject.SetActive(value: false);
			EnterBigBattleBtn.gameObject.SetActive(value: true);
		}
		else
		{
			EnterBattleBtn.onClick.AddListener(StartBattle);
			SupportCardBtn.onClick.AddListener(OnClickSupportCard);
		}
	}

	private void ShowPosImage()
	{
		if (DisableIconList.Count > _maxCardInTeam)
		{
			for (int i = _maxCardInTeam; i < DisableIconList.Count; i++)
			{
				DisableIconList.get_Item(i).SetActive(value: true);
			}
		}
	}

	public bool OnSelectCard(int cardId, bool isTry = false)
	{
		if (_currentTeamCardIdList.Contains(cardId))
		{
			OnClickCard(cardId);
			return false;
		}
		if (_currentTeamCardIdList.Count == _maxCardInTeam)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("415"));
			return false;
		}
		int num = _fixedCardIds.IndexOf(cardId);
		int num2 = ((num != -1) ? _fixedCardElite.get_Item(num) : 0);
		int num3 = ((num == -1) ? 1 : _fixedCardLv.get_Item(num));
		CardBaseModel cardBaseModel = CardManager.Inst.GetCardByCardId(cardId, num2, num3);
		if (cardBaseModel.Elite < num2 || (cardBaseModel.Elite == num2 && cardBaseModel.Level < num3))
		{
			cardBaseModel = CardManager.Inst.GetCardByCardId(cardId, num2, num3, initNew: true);
		}
		if (isTry && _tryCards.ContainsKey(cardId))
		{
			cardBaseModel = _tryCards.get_Item(cardId);
		}
		_cardCanUseInBattleDic.Add(cardBaseModel.CardId, CheckCardCanEnterBattle(cardBaseModel.ArmyTypes) && CheckCardCanEnterBattleBySolider(cardBaseModel.ArmySoldier));
		int insertCardToTeamIndex = GetInsertCardToTeamIndex(cardBaseModel);
		insertCardToTeamIndex = Mathf.Min(insertCardToTeamIndex, _currentTeamCardIdList.Count);
		_currentTeamCardIdList.Insert(insertCardToTeamIndex, cardId);
		_currentTeamCardInfoDic.Add(cardId, cardBaseModel);
		ShowCardItem(cardBaseModel, insertCardToTeamIndex);
		TeamCardCount.text = string.Format(HotBehaviour.LANG("1348"), _currentTeamCardIdList.Count);
		return true;
	}

	public int GetCurrentTeamId()
	{
		return _currentTeamId;
	}

	private void OnClickTeamItem(int id)
	{
		if (_currentTeamId != id)
		{
			if (_teamBtnDic.ContainsKey(_currentTeamId))
			{
				_teamBtnDic.get_Item(_currentTeamId).ShowSelectUI(isShow: false);
			}
			if (_beforeTeamId != -1)
			{
				_cardGroupCtrl.UpdateCardGroupByTeamId(_beforeTeamId);
			}
			_currentTeamId = id;
			_beforeTeamId = id;
			ClearCurrentShowCard();
			List<int> cardList = CardGroupManager.Inst.DicNormalGroups.get_Item(id).CardList;
			bool flag = false;
			if (_maxCardInTeam < cardList.Count)
			{
				cardList.RemoveRange(_maxCardInTeam, cardList.Count - _maxCardInTeam);
				flag = true;
			}
			for (int i = 0; i < cardList.Count; i++)
			{
				OnSelectCard(cardList.get_Item(i), isTry: true);
			}
			_cardGroupCtrl.OnChangeTeam(_currentTeamId);
			if (flag)
			{
				_cardGroupCtrl.UpdateCardGroup();
			}
			TeamCardCount.text = string.Format(HotBehaviour.LANG("1348"), _currentTeamCardIdList.Count);
			if (!CheckCurSupportCardCanKeep())
			{
				_cardGroupCtrl.OnRemoveSupportCard(needChangeUI: false);
				RemoveSupportCard();
			}
			_cardGroupCtrl.TrySwitchToNormalCardField();
		}
	}

	private void ShowCardItem(CardBaseModel cardData, int index)
	{
		CardGroupSelectedCardItemCtrl selectCardItem = _cardGroupCtrl.GetSelectCardItem();
		selectCardItem.transform.SetParent(CardParent);
		selectCardItem.ShowCard(cardData, OnClickCard, null, null, _fixedCardIds.Contains(cardData.CardId));
		selectCardItem.HideName();
		selectCardItem.transform.SetSiblingIndex(index);
		bool flag = !CheckCardCanEnterBattle(cardData.ArmyTypes) || !CheckCardCanEnterBattleBySolider(cardData.ArmySoldier);
		selectCardItem.ShowForbidUI(flag);
		if (flag)
		{
			_forbidCard.Add(cardData.CardId);
		}
		_currentTeamCardItemDic.Add(cardData.CardId, selectCardItem);
	}

	private void ClearCurrentShowCard()
	{
		for (int i = 0; i < _currentTeamCardIdList.Count; i++)
		{
			int key = _currentTeamCardIdList.get_Item(i);
			CardGroupSelectedCardItemCtrl card = _currentTeamCardItemDic.get_Item(key);
			_cardGroupCtrl.HideSelectCardItem(card);
		}
		_currentTeamCardInfoDic.Clear();
		_currentTeamCardItemDic.Clear();
		_currentTeamCardIdList.Clear();
		_cardCanUseInBattleDic.Clear();
		_forbidCard.Clear();
	}

	private void OnClickCard(int cardId)
	{
		if (_fixedCardIds.Contains(cardId))
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key735"));
			return;
		}
		CardGroupSelectedCardItemCtrl card = _currentTeamCardItemDic.get_Item(cardId);
		_cardGroupCtrl.HideSelectCardItem(card);
		_currentTeamCardIdList.Remove(cardId);
		_cardCanUseInBattleDic.Remove(cardId);
		_currentTeamCardInfoDic.Remove(cardId);
		_currentTeamCardItemDic.Remove(cardId);
		if (_forbidCard.Contains(cardId))
		{
			_forbidCard.Remove(cardId);
		}
		_cardGroupCtrl.OnTeamRemoveCard(cardId);
		TeamCardCount.text = string.Format(HotBehaviour.LANG("1348"), _currentTeamCardIdList.Count);
		if (!CheckCurSupportCardCanKeep())
		{
			_cardGroupCtrl.OnRemoveSupportCard(needChangeUI: false);
			RemoveSupportCard();
		}
		_cardGroupCtrl.TrySwitchToNormalCardField();
	}

	public List<string> GetCurrentTeamCardId()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < _currentTeamCardIdList.Count; i++)
		{
			list.Add(_currentTeamCardIdList.get_Item(i).ToString());
		}
		return list;
	}

	public void ChangeBtnsStatus(bool enable)
	{
		EnterBattleBtn.interactable = enable;
		SupportCardBtn.interactable = enable;
	}

	public void StartBattle()
	{
		LocalPlayer.inst.model.RefreshLastLevelStrength(LocalPlayer.inst.model.asyn_strength);
		_cardGroupCtrl.UpdateCardGroup();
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
			if (LocalPlayer.inst.model.asyn_strength < int.Parse(_mapInfo.get_Item("strength")))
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
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)_mapInfo.get_Item("type"));
		dictionary.set_Item("mapId", (object)_mapInfo.get_Item("id"));
		dictionary.set_Item("teamId", (object)_currentTeamId);
		dictionary.set_Item("cardIds", (object)CardGroupManager.Inst.DicNormalGroups.get_Item(_currentTeamId).CardList);
		dictionary.set_Item("tryCards", (object)_cardGroupCtrl.GetTryCardList());
		RpcClient.inst.RpcWait("main.logic_chapter.on_battle_Map", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.ContainsKey("unlock_dictionary_stage"))
			{
				FeatureUnlockManager.BeforeBattleUnlockGuideDictionary(dictionary2.get_Item("unlock_dictionary_stage"));
			}
			StartCoroutine(BeginUnloadBattle(() =>
			{
				int num = int.Parse(_mapInfo.get_Item("type"));
				switch (num)
				{
				case 1:
				case 6:
					num = 1;
					break;
				case 4:
				case 9:
					num = 4;
					break;
				default:
					EnterBattle();
					return;
				case 5:
				case 7:
					break;
				}
				if (!Define.EntryTestMap)
				{
					Cookie.SetPrivate("LastBattle" + num + "_" + _mapInfo.get_Item("chapterId") + "_" + _mapInfo.get_Item("storyLineID"), _mapInfo.get_Item("type") + "_" + _mapInfo.get_Item("chapterId") + "_" + _mapInfo.get_Item("storyLineID") + "_" + _mapInfo.get_Item("nodeid") + "_" + _mapInfo.get_Item("id"));
				}
				EnterBattle();
			}));
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
		if (_cardGroupCtrl.Mask != null)
		{
			_cardGroupCtrl.Mask.SetActive(value: false);
		}
	}

	public IEnumerator BeginUnloadBattle(CallbackVoid callback = null)
	{
		int scenceCount = SceneManager.sceneCount;
		for (int i = 0; i < scenceCount; i++)
		{
			if (SceneManager.GetSceneAt(i).name == "Area1")
			{
				AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(SceneManager.GetSceneByName("Area1"));
				while (!asyncUnload.isDone)
				{
					yield return 0;
				}
			}
		}
		ChapterMapCamera mapCamera = UIRootCtrl.inst.defaultCamera.gameObject.RequireHotComponent<ChapterMapCamera>();
		mapCamera.StopMap();
		callback?.Invoke();
	}

	private void EnterBattle()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("mapType", (object)_mapInfo.get_Item("type"));
		dictionary.set_Item("mapId", (object)_mapInfo.get_Item("id"));
		dictionary.set_Item("teamId", (object)_currentTeamId);
		dictionary.set_Item("teamUnitPos", (object)_teamUnitPos);
		dictionary.set_Item("isFirst", (object)_isFirst);
		dictionary.set_Item("haveWin", (object)_haveWin);
		if (_mapData.type == MapType.BossChallenge)
		{
			dictionary.set_Item("bossId", (object)_mapData.bossId);
			dictionary.set_Item("bossShowCount", (object)_mapData.bossShowCount);
			dictionary.set_Item("bossHighestScore", (object)_mapData.bossHighestScore);
		}
		if (_tryCards.Count > 0)
		{
			dictionary.set_Item("tryCards", (object)_cardGroupCtrl.GetTryCardString());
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
		_cardGroupCtrl.HideDialog();
	}

	private int GetInsertCardToTeamIndex(CardBaseModel newCard)
	{
		if (_fixedCardIds.Contains(newCard.CardId))
		{
			return 0;
		}
		bool newCard2 = CheckCardCanEnterBattle(newCard.ArmyTypes) && CheckCardCanEnterBattleBySolider(newCard.ArmySoldier);
		int num = _currentTeamCardIdList.Count;
		for (int i = 0; i < _currentTeamCardIdList.Count; i++)
		{
			int key = _currentTeamCardIdList.get_Item(i);
			bool oldCard = _cardCanUseInBattleDic.get_Item(key);
			CardBaseModel cardBaseModel = _currentTeamCardInfoDic.get_Item(key);
			switch (_cardGroupCtrl.CheckCardCanUseInBattle(newCard2, oldCard))
			{
			case CardGroupV2Ctrl.CheckResult.Insert:
				num = i;
				break;
			default:
				switch (_cardGroupCtrl.CheckCardNumParam(newCard.Elite, cardBaseModel.Elite))
				{
				case CardGroupV2Ctrl.CheckResult.Insert:
					num = i;
					break;
				default:
					switch (_cardGroupCtrl.CheckCardNumParam(newCard.Level, cardBaseModel.Level))
					{
					case CardGroupV2Ctrl.CheckResult.Insert:
						num = i;
						break;
					default:
						switch (_cardGroupCtrl.CheckCardNumParam(newCard.Stars, cardBaseModel.Stars))
						{
						case CardGroupV2Ctrl.CheckResult.Insert:
							num = i;
							break;
						default:
							switch (_cardGroupCtrl.CheckCardNumParam(_typeSortWeight.get_Item(newCard.ArmyTypes.get_Item(0)), _typeSortWeight.get_Item(cardBaseModel.ArmyTypes.get_Item(0))))
							{
							case CardGroupV2Ctrl.CheckResult.Insert:
								num = i;
								break;
							default:
								switch (_cardGroupCtrl.CheckCardId(newCard.CardId, cardBaseModel.CardId))
								{
								case CardGroupV2Ctrl.CheckResult.Insert:
									break;
								default:
									continue;
								}
								num = i;
								break;
							case CardGroupV2Ctrl.CheckResult.Jump:
								continue;
							}
							break;
						case CardGroupV2Ctrl.CheckResult.Jump:
							continue;
						}
						break;
					case CardGroupV2Ctrl.CheckResult.Jump:
						continue;
					}
					break;
				case CardGroupV2Ctrl.CheckResult.Jump:
					continue;
				}
				break;
			case CardGroupV2Ctrl.CheckResult.Jump:
				continue;
			}
			break;
		}
		return num + _fixedCardIds.Count;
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

	public void SetNeedSetSelfSupportCard(bool need)
	{
		_needSetSelfSupportCard = need;
	}

	private void OnClickSupportCard()
	{
		if (_needSetSelfSupportCard)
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
						SetNeedSetSelfSupportCard(count == 0);
					});
				}
			}, null, string.Empty, string.Empty);
		}
		else
		{
			_cardGroupCtrl.ShowSupportCardField(_currentTeamCardInfoDic, _fixedCardIds, _tryCards, _curSupportCard);
		}
	}

	public void ShowSupportCard(SupportCardData supportCardData, bool needCheckLevel = false)
	{
		_curSupportCard = supportCardData;
		if (needCheckLevel && !CheckCurSupportCardCanKeep(checkPlayerLevel: true))
		{
			_cardGroupCtrl.OnRemoveSupportCard(needChangeUI: false);
			_curSupportCard = null;
			return;
		}
		if (_supportCardItem == null)
		{
			_supportCardItem = SupportCardItemCtrl.GetItem(SupportCardFaceAnchor);
		}
		_supportCardItem.Show(supportCardData.CardModel.CardId, supportCardData.CardModel.SkinId, supportCardData.CardModel.Level, supportCardData.CardModel.Elite, supportCardData.CardModel.Stars, supportCardData.CardModel.ArmySoldier);
		SupportCardNameText.text = supportCardData.CardModel.EliteStaticInfo.NumberBasic;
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
		if (_fixedCardIds.Contains(_curSupportCard.CardModel.CardId))
		{
			return false;
		}
		int num = 0;
		int num2 = 1;
		foreach (KeyValuePair<int, CardBaseModel> item in _currentTeamCardInfoDic)
		{
			CardBaseModel value = item.Value;
			if (!_tryCards.ContainsValue(value) && CheckCardCanEnterBattle(value.ArmyTypes) && CheckCardCanEnterBattleBySolider(value.ArmySoldier) && value.Elite > num)
			{
				num = value.Elite;
			}
		}
		foreach (KeyValuePair<int, CardBaseModel> item2 in _currentTeamCardInfoDic)
		{
			CardBaseModel value2 = item2.Value;
			if (!_tryCards.ContainsValue(value2) && CheckCardCanEnterBattle(value2.ArmyTypes) && CheckCardCanEnterBattleBySolider(value2.ArmySoldier) && value2.Elite >= num && value2.Level > num2)
			{
				num2 = value2.Level;
			}
		}
		return _curSupportCard.CardModel.Elite == num && _curSupportCard.CardModel.Level >= num2 && _curSupportCard.CardModel.Level <= num2 + 5 && (!checkPlayerLevel || (_curSupportCard.PlayerLevel >= LocalPlayer.inst.model.level && _curSupportCard.PlayerLevel <= LocalPlayer.inst.model.level + 5));
	}

	public void RemoveSupportCard()
	{
		Common.ClearChilds(SupportCardFaceAnchor);
		_supportCardItem = null;
		_curSupportCard = null;
		SupportCardNameText.text = "—";
	}
}
