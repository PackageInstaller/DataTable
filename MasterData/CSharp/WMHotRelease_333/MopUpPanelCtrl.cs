using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class MopUpPanelCtrl : WMBaseDialog
{
	public RawImage BlackBG;

	public GameObject Tittle;

	public GameObject Mopping;

	public GameObject StopTittle;

	public GameObject FinishTittle;

	public Text MapName;

	public GameObject CardGroup;

	public CanvasGroup TimesChose;

	public Text CurStrengthText;

	public Text ConsumeStrengthText;

	public Text ShowTimes;

	public WMSliderWithEndDrag TimesSlider;

	public RawImage PlayerSkin;

	public GameObject TargetResRight;

	public GameObject ResParentRight;

	public Text ResCountRight;

	public GameObject TargetResLeft;

	public GameObject ResParentLeft;

	public Text ResName;

	public Text ResNameRight;

	public Text GetCountLeft;

	public RectTransform MoveGroup;

	public RectTransform LevelArea;

	public Text BeforLv;

	public Image ExpSlider;

	public Text Exp;

	public GameObject MopAwards;

	public ScrollRect Scroll;

	public RectTransform Content;

	public GameObject Btns;

	public GameObject StopBtns;

	public GameObject Mask;

	public Image MopTimesFill;

	public RectTransform ChapterInfo;

	public Text ChapterName;

	public Text ChapterNumber;

	public Text StoryName;

	public GameObject Line;

	public GameObject SkipBtn;

	private BossMopUpResItemCtrl _bossMopUpResItemCtrl;

	private MapRecord _mapRecored;

	private IReadOnlyDictionary<string, string> _stageInfo;

	private int _strength;

	private string _mapId;

	private string _chapterId;

	private string _type;

	private int _mopTimes = 1;

	private int _maxStrength;

	private Dictionary<int, CardGroupSelectedCardItemCtrl> _cardDic = new Dictionary<int, CardGroupSelectedCardItemCtrl>();

	private CallBackVoid _callbackVoid;

	private PlayerModel _player;

	private string _targetResId;

	private int _targetResCount;

	private int _getTargetCount;

	private int _stopTimes = -1;

	private string _uuid;

	private UIItemPoolComponent<MopUpResItemCtrl> _mopItemPool;

	private Dictionary<int, MopUpResItemCtrl> _resItemDic = new Dictionary<int, MopUpResItemCtrl>();

	private List<CardBaseModel> _cardModels = new List<CardBaseModel>();

	private Dictionary<int, string> _resDic = new Dictionary<int, string>();

	private int _winFit;

	private bool _isContinue;

	private bool _needTarget;

	private MapData mapData;

	private float _sliderMoveTime = 0.4f;

	private CallBackDic _mopUpOverCallBack;

	private Vector2 _contentOriginalSize;

	private int _addExp;

	private float _itemVertical = 5.8f;

	private float _itemHeight = 151.48f;

	private float _topHeight = 5f;

	private int _addFit;

	private Coroutine _coroutine;

	private void OnEnable()
	{
		ClientCache.GetPlayerDataContainer().OnStrengthChanged += RefreshStrength;
	}

	private void OnDisable()
	{
		ClientCache.GetPlayerDataContainer().OnStrengthChanged -= RefreshStrength;
	}

	private new void Awake()
	{
		base.Awake();
		_mopItemPool = new UIItemPoolComponent<MopUpResItemCtrl>();
		_mopItemPool.Init(CreateAchievement, HideAchievement);
	}

	private new void OnDestroy()
	{
		base.OnDestroy();
		_mopItemPool.Clear();
	}

	public static void Show(MapRecord mapRecored, IReadOnlyDictionary<string, string> stageInfo, CallBackVoid callbackVoid, string resId = null, int targetCount = 0, CallBackDic mopUpOverCallBack = null)
	{
		MopUpPanelCtrl mopUpPanelCtrl = LogicUtils.AddChild<MopUpPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/ChapterStoryLine/MopUpPanel", -1, string.Empty);
		mopUpPanelCtrl.Init(mapRecored, stageInfo, callbackVoid, resId, targetCount, mopUpOverCallBack);
	}

	public void Init(MapRecord mapRecored, IReadOnlyDictionary<string, string> stageInfo, CallBackVoid callbackVoid, string resId = null, int targetCount = 0, CallBackDic mopUpOverCallBack = null)
	{
		EffectUtils.ShowBlurEffect(gameObject, BlackBG);
		SceneHelper.ActiveScene("Game");
		_contentOriginalSize = Content.sizeDelta;
		_stageInfo = stageInfo;
		_strength = int.Parse(stageInfo.get_Item("strength"));
		_mapId = stageInfo.get_Item("id");
		_chapterId = stageInfo.get_Item("chapterId");
		_type = stageInfo.get_Item("type");
		MapName.text = stageInfo.get_Item("mapName");
		_mapRecored = mapRecored;
		_callbackVoid = callbackVoid;
		_mopUpOverCallBack = mopUpOverCallBack;
		_targetResId = resId;
		_targetResCount = targetCount;
		Refresh();
		ChapterInfo.gameObject.SetActive(value: false);
		TimesSlider.OnEndDragEvent = OnSliderEnd;
		TimesSlider.onValueChanged.AddListener(OnChange);
		mapData = new MapData(_mapId);
		_winFit = int.Parse(stageInfo.get_Item("winReward_fit"));
		int num = ((LocalPlayer.inst.model.sex != 1) ? 1 : 2);
		WMResourcesHelper.LoadTextureToRawImage(PlayerSkin, "Textures/MopUp/ui-sd-ren" + num + ".png", (Texture tex) =>
		{
			PlayerSkin.SetNativeSize();
		});
		if (!string.IsNullOrEmpty(resId) && targetCount != 0)
		{
			ResName.text = LogicCache.DicResInfo.get_Item(int.Parse(resId)).get_Item("name");
			ResNameRight.text = LogicCache.DicResInfo.get_Item(int.Parse(resId)).get_Item("name");
			_needTarget = true;
		}
		ShowTargetResInfo();
		ShowLastCards();
		ShowStart();
		ChangeSlider();
		if (!LocalPlayer.inst.model.unlock_featrue.get_Item(FeatureType.Sweep))
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("featrue", (object)61);
			RpcClient.inst.RpcWithoutBack("main.logic_unlock_function.on_finish_function_guide", dictionary);
			LocalPlayer.inst.model.FinishGuide(FeatureType.Sweep);
		}
	}

	public void Refresh()
	{
		int num = int.Parse(_type);
		IReadOnlyDictionary<string, string> readOnlyDictionary;
		switch (num)
		{
		case 4:
		case 9:
			readOnlyDictionary = LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(_type + "_" + _chapterId);
			break;
		case 5:
			readOnlyDictionary = LogicCache.DicResourcesChapterConfigByTypeChapter.get_Item(_type + "_" + _chapterId);
			break;
		case 7:
			readOnlyDictionary = LogicCache.DicActivityChapterConfig.get_Item(_type + "_" + _chapterId);
			break;
		case 11:
			readOnlyDictionary = LogicCache.DicBossChapterConfigByTypeChapter.get_Item(_type + "_" + _chapterId);
			break;
		case 14:
		case 15:
			readOnlyDictionary = LogicCache.DicSecretChapterConfigByTypeChapter.get_Item(_type + "_" + _chapterId);
			break;
		default:
			readOnlyDictionary = LogicCache.DicChapterConfigByTypeChapter.get_Item(_type + "_" + _chapterId);
			break;
		}
		ChapterNumber.text = readOnlyDictionary.get_Item("chapterNumber");
		ChapterName.text = readOnlyDictionary.get_Item("chapterName");
		IReadOnlyDictionary<string, string> storyLineConfigByKey = LogicCache.GetStoryLineConfigByKey(num, int.Parse(_chapterId), int.Parse(_stageInfo.get_Item("storyLineID")));
		if (storyLineConfigByKey.get_Item("name") == HotBehaviour.LANG("789"))
		{
			StoryName.gameObject.SetActive(value: false);
			Line.SetActive(value: false);
		}
		else if (num == 5 || num == 7 || num == 11)
		{
			StoryName.gameObject.SetActive(value: false);
			Line.SetActive(value: false);
		}
		else
		{
			StoryName.text = storyLineConfigByKey.get_Item("name");
			StoryName.gameObject.SetActive(value: true);
			Line.SetActive(value: true);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(ChapterInfo);
	}

	private void ShowTargetResInfo()
	{
		if (_needTarget)
		{
			CommonResItemCtrl itemParent = CommonResItemCtrl.GetItemParent(ResParentLeft);
			itemParent.ShowResUIWithoutCount(_targetResId);
			CommonResItemCtrl itemParent2 = CommonResItemCtrl.GetItemParent(ResParentRight);
			itemParent2.ShowResUIWithoutCount(_targetResId);
		}
	}

	private void ShowLastCards()
	{
		if (!_mapRecored.DicNormalGroups.ContainsKey(_mapRecored.TeamId))
		{
			return;
		}
		List<int> cardList = _mapRecored.DicNormalGroups.get_Item(_mapRecored.TeamId).CardList;
		IReadOnlyDictionary<int, CardBaseModel> dicCardIdCards = CardManager.Inst.DicCardIdCards;
		for (int i = 0; i < cardList.Count; i++)
		{
			if (dicCardIdCards.ContainsKey(cardList.get_Item(i)))
			{
				CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(cardList.get_Item(i));
				_cardModels.Add(cardByCardId);
				CardGroupSelectedCardItemCtrl item = CardGroupSelectedCardItemCtrl.GetItem(CardGroup.transform);
				item.ShowMopUp(cardByCardId);
				_cardDic.Add(cardList.get_Item(i), item);
			}
		}
	}

	private void ChangeExp(int exp)
	{
		_addExp += exp;
		if (_player.now_exp + _addExp >= _player.next_need_exp)
		{
			int num = Mathf.FloorToInt((_player.now_exp + _addExp) / _player.next_need_exp);
			int num2 = _player.level + num;
			if (LogicCache.DicPlayerInfos.ContainsKey(num2.ToString()))
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicPlayerInfos.get_Item(num2.ToString());
				float num3 = (float)(_player.now_exp + _addExp - _player.next_need_exp) / (float)int.Parse(readOnlyDictionary.get_Item("next_exp"));
				if (ExpSlider.fillAmount > num3)
				{
					ExpSlider.fillAmount = 0f;
				}
				ExpSlider.DOFillAmount(num3, _sliderMoveTime);
				Exp.text = _player.now_exp + _addExp - _player.next_need_exp + "/" + readOnlyDictionary.get_Item("next_exp");
			}
			else
			{
				ExpSlider.DOFillAmount(1f, _sliderMoveTime);
				Exp.text = string.Empty;
				Exp.gameObject.SetActive(value: false);
			}
			BeforLv.text = num2.ToString("00");
		}
		else
		{
			ExpSlider.DOFillAmount((float)(_player.now_exp + _addExp) / (float)_player.next_need_exp, _sliderMoveTime);
			Exp.text = _player.now_exp + _addExp + "/" + _player.next_need_exp;
		}
	}

	public void OnClickSkip()
	{
		_sliderMoveTime = 0f;
		SkipBtn.SetActive(value: false);
	}

	private IEnumerator ShowGetAward(Dictionary<int, string> resDic)
	{
		yield return new WaitForSeconds(_sliderMoveTime);
		yield return new WaitForSeconds(_sliderMoveTime);
		yield return new WaitForSeconds(_sliderMoveTime);
		Content.sizeDelta = _contentOriginalSize;
		foreach (KeyValuePair<int, string> item in resDic)
		{
			int index = item.Key;
			if (_stopTimes >= index)
			{
				continue;
			}
			string[] resArry = item.Value.Split(';');
			Dictionary<string, int> resGetDic = new Dictionary<string, int>();
			for (int i = 0; i < resArry.Length; i++)
			{
				string[] array = resArry[i].Split('-');
				int num = int.Parse(array[0]);
				string text = array[1];
				int num2 = int.Parse(array[2]);
				if (_needTarget && text == _targetResId && _getTargetCount < _targetResCount)
				{
					_getTargetCount = ((_getTargetCount + num2 < _targetResCount) ? (_getTargetCount + num2) : _targetResCount);
					GetCountLeft.text = _getTargetCount + "<color=#81807e>/" + _targetResCount + "</color>";
					if (!_isContinue && _getTargetCount >= _targetResCount)
					{
						_stopTimes = index;
					}
				}
				if (num == 7)
				{
					ChangeExp(num2);
				}
				else if (resGetDic.ContainsKey(text))
				{
					resGetDic.get_Item(text) += num2;
				}
				else
				{
					resGetDic.Add(text, num2);
				}
			}
			if (resGetDic.Count != 0)
			{
				MopUpResItemCtrl mopUpResItemCtrl = _mopItemPool.GetObject();
				mopUpResItemCtrl.Init(resGetDic, index);
				mopUpResItemCtrl.transform.SetAsLastSibling();
				mopUpResItemCtrl.gameObject.SetActive(value: true);
				_resItemDic.Add(index, mopUpResItemCtrl);
			}
			CardFitLvUp();
			if (index >= 4)
			{
				Content.sizeDelta = new Vector2(Content.sizeDelta.x, _topHeight + (_itemHeight + _itemVertical) * (float)index);
			}
			MopTimesFill.DOFillAmount((float)index / (float)_mopTimes, _sliderMoveTime);
			if (!_isContinue && _stopTimes != -1)
			{
				StopMop();
				yield return 0;
			}
			yield return new WaitForSeconds(_sliderMoveTime);
		}
		if (mapData.type == MapType.BossChallenge)
		{
			if (_bossMopUpResItemCtrl == null)
			{
				_bossMopUpResItemCtrl = BossMopUpResItemCtrl.Show(Content);
			}
			else
			{
				_bossMopUpResItemCtrl.transform.SetAsLastSibling();
				_bossMopUpResItemCtrl.gameObject.SetActive(value: true);
			}
			_bossMopUpResItemCtrl.Init(_mapRecored);
			Content.sizeDelta = _contentOriginalSize;
		}
		_stopTimes = _mopTimes;
		FinishMop();
		OnGetAward();
		yield return 0;
	}

	private void CardFitLvUp()
	{
		_addFit += _winFit;
		for (int i = 0; i < _cardModels.Count; i++)
		{
			CardBaseModel cardBaseModel = _cardModels.get_Item(i);
			int level = cardBaseModel.FitInfo.Level;
			int exp = cardBaseModel.FitInfo.Exp;
			if (LogicCache.DicCardFitLevelConfig.ContainsKey(level + 1))
			{
				int num = int.Parse(LogicCache.DicCardFitLevelConfig.get_Item(level + 1).get_Item("need_exp"));
				if (exp + _addFit >= num)
				{
					_cardDic.get_Item(cardBaseModel.CardId).ShowFitLvUp(isShow: true);
				}
			}
		}
	}

	private void ChangeTittle()
	{
		MapName.gameObject.SetActive(value: false);
		Tittle.SetActive(value: false);
		Mopping.SetActive(value: false);
		StopTittle.SetActive(value: false);
		FinishTittle.SetActive(value: false);
	}

	private void ShowStart()
	{
		ChangeTittle();
		Tittle.SetActive(value: true);
		MapName.gameObject.SetActive(value: true);
		LevelArea.sizeDelta = new Vector2(LevelArea.sizeDelta.x, 0f);
		LayoutRebuilder.ForceRebuildLayoutImmediate(MoveGroup);
		MoveGroup.anchoredPosition = new Vector2(MoveGroup.anchoredPosition.x, 0f);
		CardGroup.SetActive(value: true);
		TimesChose.gameObject.SetActive(value: true);
		PlayerSkin.gameObject.SetActive(value: true);
		TargetResLeft.SetActive(value: false);
		TargetResRight.SetActive(_needTarget);
		MopAwards.SetActive(value: false);
		_sliderMoveTime = 0.4f;
		SkipBtn.SetActive(value: false);
		Btns.SetActive(value: false);
		StopBtns.SetActive(value: false);
		Mask.SetActive(value: false);
		_player = LocalPlayer.inst.model;
		BeforLv.text = _player.level.ToString("00");
		ExpSlider.fillAmount = (float)_player.now_exp / (float)_player.next_need_exp;
		Exp.text = _player.now_exp + "/" + _player.next_need_exp;
		_addExp = 0;
		_stopTimes = -1;
		foreach (KeyValuePair<int, MopUpResItemCtrl> item in _resItemDic)
		{
			_mopItemPool.HideObject(item.Value);
		}
		_resItemDic.Clear();
		if (mapData.type == MapType.BossChallenge && (object)_bossMopUpResItemCtrl != null)
		{
			_bossMopUpResItemCtrl.gameObject.SetActive(value: false);
		}
		Content.sizeDelta = new Vector2(Content.sizeDelta.x, 572f);
		_addFit = 0;
		foreach (KeyValuePair<int, CardGroupSelectedCardItemCtrl> item2 in _cardDic)
		{
			item2.Value.ShowFitLvUp(isShow: false);
		}
		_isContinue = false;
		GetCountLeft.text = _getTargetCount + "<color=#81807e>/" + _targetResCount + "</color>";
		ResCountRight.text = _targetResCount.ToString();
		MopTimesFill.fillAmount = 0f;
	}

	private void StartMop()
	{
		ChangeTittle();
		Mopping.gameObject.SetActive(value: true);
		LevelArea.sizeDelta = new Vector2(LevelArea.sizeDelta.x, 174f);
		LayoutRebuilder.ForceRebuildLayoutImmediate(MoveGroup);
		MoveGroup.anchoredPosition = new Vector2(MoveGroup.anchoredPosition.x, 78.6f);
		TimesChose.gameObject.SetActive(value: false);
		PlayerSkin.gameObject.SetActive(value: false);
		MopAwards.SetActive(value: true);
		_sliderMoveTime = 0.4f;
		SkipBtn.SetActive(value: true);
		TargetResLeft.SetActive(_needTarget);
		TargetResRight.SetActive(value: false);
		Btns.SetActive(value: false);
		StopBtns.SetActive(value: false);
		Mask.SetActive(value: true);
	}

	private void StopMop()
	{
		ChangeTittle();
		StopCoroutine(_coroutine);
		StopTittle.gameObject.SetActive(value: true);
		Btns.SetActive(value: false);
		StopBtns.SetActive(value: true);
		Mask.SetActive(value: false);
		SkipBtn.SetActive(value: false);
	}

	private void FinishMop()
	{
		ChangeTittle();
		FinishTittle.gameObject.SetActive(value: true);
		Btns.SetActive(value: true);
		StopBtns.SetActive(value: false);
		Mask.SetActive(value: false);
		SkipBtn.SetActive(value: false);
	}

	public void OnClickAdd()
	{
		if (_mopTimes < _mapRecored.MopUpTimes)
		{
			_mopTimes++;
			ChangeSlider();
		}
	}

	public void OnClickSub()
	{
		if (_mopTimes > 1)
		{
			_mopTimes--;
			ChangeSlider();
		}
	}

	private void OnChange(float arg0)
	{
		int num = Mathf.CeilToInt(arg0 * (float)_mapRecored.MopUpTimes - 0.1f);
		int num2 = Mathf.FloorToInt(arg0 * (float)_mapRecored.MopUpTimes);
		if (num >= _mapRecored.MopUpTimes)
		{
			TimesSlider.value = 1f;
			num = _mapRecored.MopUpTimes;
		}
		else if (num2 < 1)
		{
			TimesSlider.value = 1f / (float)_mapRecored.MopUpTimes;
			num = 1;
		}
		if (num != _mopTimes)
		{
			_mopTimes = num;
			ShowTimes.text = string.Format(HotBehaviour.LANG("1574"), _mopTimes + "/" + _mapRecored.MopUpTimes);
			RefreshStrengthPanel(LocalPlayer.inst.model.asyn_strength);
		}
	}

	private void ChangeSlider()
	{
		TimesSlider.value = (float)_mopTimes / (float)_mapRecored.MopUpTimes;
		ShowTimes.text = string.Format(HotBehaviour.LANG("1574"), _mopTimes + "/" + _mapRecored.MopUpTimes);
		RefreshStrengthPanel(LocalPlayer.inst.model.asyn_strength);
	}

	public void OnSliderEnd()
	{
		float num = Mathf.CeilToInt(TimesSlider.value * (float)_mapRecored.MopUpTimes);
		TimesSlider.value = num / (float)_mapRecored.MopUpTimes;
	}

	public void OnClickStart()
	{
		if (_mopTimes == 0)
		{
			return;
		}
		if (_mopTimes > _mapRecored.MopUpTimes)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("791"));
			return;
		}
		if (LocalPlayer.inst.model.asyn_strength >= _mopTimes * _strength)
		{
			OnStartMopUpMap();
			return;
		}
		StrengthPanelContral item = StrengthPanelContral.GetItem();
		item.Show(() =>
		{
			ChangeSlider();
		});
	}

	private void OnStartMopUpMap()
	{
		if (mapData.type == MapType.Activity)
		{
			if (!LogicCache.DicActivityMapInfos.ContainsKey(mapData.id))
			{
				AlertManager.ShowMini(HotBehaviour.LANG("1685"));
				return;
			}
			int key = int.Parse(LogicCache.DicActivityMapInfos.get_Item(mapData.id).get_Item("activity_id"));
			if (!LocalPlayer.inst.model.activation_close_activity_ids.ContainsKey(key) || LocalPlayer.inst.model.activation_activity_ids.get_Item(key) > RpcClient.inst.ServerTime || LocalPlayer.inst.model.activation_close_activity_ids.get_Item(key) < RpcClient.inst.ServerTime)
			{
				AlertManager.ShowMini(HotBehaviour.LANG("1685"));
				return;
			}
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)_type);
		dictionary.set_Item("mapId", (object)_mapId);
		dictionary.set_Item("mopUpTimes", (object)_mopTimes);
		RpcClient.inst.RpcWait("main.logic_chapter.on_prepare_mopUp", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.ContainsKey("fail"))
			{
				AlertManager.ShowMini(dictionary2.get_Item("fail").ToString());
			}
			else
			{
				_uuid = dictionary2.get_Item("uuid").ToString();
				Dictionary<string, object> dictionary3 = dictionary2.get_Item("mopRes") as Dictionary<string, object>;
				_resDic.Clear();
				foreach (KeyValuePair<string, object> item in dictionary3)
				{
					_resDic.Add(int.Parse(item.Key), item.Value.ToString());
				}
				StartMop();
				_coroutine = StartCoroutine(ShowGetAward(_resDic));
			}
		}, (string ex) =>
		{
			Debug.LogError("MopUpPanelCtrl.OnMopUpMap error: " + ex.ToString());
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void RefreshStrength(int strength, int maxStrength)
	{
		RefreshStrengthPanel(strength);
	}

	private void RefreshStrengthPanel(int curStrength)
	{
		CurStrengthText.text = curStrength.ToString();
		int num = _mopTimes * _strength;
		ConsumeStrengthText.text = num.ToString();
	}

	public void OnClickClose()
	{
		HotBehaviour.Destroy(gameObject);
		if (_callbackVoid != null)
		{
			_callbackVoid();
		}
	}

	public void OnMopAgain()
	{
		if (_needTarget && _getTargetCount >= _targetResCount)
		{
			_needTarget = false;
			_targetResId = string.Empty;
			_targetResCount = 0;
			_getTargetCount = 0;
		}
		else if (_needTarget && _getTargetCount < _targetResCount)
		{
			_targetResCount -= _getTargetCount;
			_getTargetCount = 0;
		}
		_mopTimes = ((_mapRecored.MopUpTimes != 0) ? 1 : 0);
		ChangeSlider();
		ShowStart();
	}

	public void OnClickGet()
	{
		OnGetAward();
		OnMopAgain();
	}

	public void OnGetAward()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("uuid", (object)_uuid);
		dictionary.set_Item("finallyTimes", (object)_stopTimes);
		RpcClient.inst.RpcWait("main.logic_chapter.on_settle_mopUp", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.ContainsKey("fail"))
			{
				AlertManager.ShowMini(dictionary2.get_Item("fail").ToString());
			}
			else
			{
				if (dictionary2.ContainsKey("cardsDataDic"))
				{
					CardManager.Inst.UpdateCardListModel(dictionary2.get_Item("cardsDataDic"));
				}
				if (dictionary2.ContainsKey("resList"))
				{
					ResFinalData data = new ResFinalData
					{
						ResList = (dictionary2.get_Item("resList") as List<object>)
					};
					CommonResScene.Show(UIRootCtrl.inst.defaultPanel.transform, data, null, isDrawCard: false);
				}
				_mapRecored.MopUpTimes -= _stopTimes;
				if (dictionary2.ContainsKey("bossWeekScore"))
				{
					Dictionary<string, object> dic = new Dictionary<string, object>
					{
						["bossWeekScore"] = dictionary2.get_Item("bossWeekScore"),
						["mupUpTimes"] = _stopTimes
					};
					if (_mopUpOverCallBack != null)
					{
						_mopUpOverCallBack(dic);
					}
				}
			}
		}, (string ex) =>
		{
			Debug.LogError("MopUpPanelCtrl.OnMopUpMap error: " + ex.ToString());
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void OnClickContinue()
	{
		_isContinue = true;
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
		}
		_coroutine = StartCoroutine(ShowGetAward(_resDic));
		StartMop();
	}

	private MopUpResItemCtrl CreateAchievement()
	{
		return MopUpResItemCtrl.Show(Content);
	}

	private void HideAchievement(MopUpResItemCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}
}
