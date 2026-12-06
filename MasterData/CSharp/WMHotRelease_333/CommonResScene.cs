using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class CommonResScene : WMBaseDialog
{
	public float CardItemIntervalTime = 0.2f;

	public GameObject Mask;

	public GameObject Items;

	public GameObject CardGetShow;

	public float ItemShowTime;

	public float ItemWaitTime;

	public RawImage BGTest;

	public RectTransform ScrollRectTrans;

	public GameObject ItemsGroup;

	public CanvasGroup CardsBG;

	public CanvasGroup ShowPanel;

	public GameObject CardsGrup;

	public float CardPositionY;

	public float WaitTime;

	public VideoPlayer videoPlayer;

	public GameObject ShowVedio;

	public float CardGetShowTime;

	public GameObject ConfirmBtn;

	public GameObject RestartBtn;

	public GameObject NewPlayerCardButton;

	public Text SceneTitleText;

	public GameObject EnglishTitle;

	private List<CanvasGroup> _itemList = new List<CanvasGroup>();

	private ResFinalData _data;

	private WMCallBackBool _closeCallBack;

	private bool _isDrawCard;

	private bool _isNewPlayerPool;

	private List<ResCardItemCtrl> _cardItemList = new List<ResCardItemCtrl>();

	private List<CommonResItemCtrl> _ItemShowList = new List<CommonResItemCtrl>();

	private List<int> _newCardList = new List<int>();

	private bool _isWait;

	private bool _canOnClicked;

	private WMCallBackDic _refreshGetNewPlayerPool;

	private bool _isOpenGacha;

	private bool _isShowSkin;

	private string _before;

	private string _now;

	private int _nowExp;

	private int _nextExp;

	private int _nowLevel;

	public static void Show(Transform parent, ResFinalData data, WMCallBackBool closeCallBack, bool isDrawCard, bool needShowBlurBg = true, bool isNewPlayerPool = false, WMCallBackDic RefreshGetNewPlayerPool = null, string resShowSceneTitle = null, bool canOnClicked = true)
	{
		CommonResScene commonResScene = LogicUtils.AddChild<CommonResScene>(parent, "ScenePrefabs/UICommon/CommonResScene", -1, string.Empty);
		Common.InitFullRect(commonResScene.transform);
		commonResScene.ShowItemsGet(data, closeCallBack, isDrawCard, needShowBlurBg, isNewPlayerPool, RefreshGetNewPlayerPool, resShowSceneTitle, canOnClicked);
	}

	private void ShowItemsGet(ResFinalData data, WMCallBackBool closeCallBack, bool isDrawCard, bool needShowBlurBg, bool isNewPlayerPool, WMCallBackDic RefreshGetNewPlayerPool = null, string resShowSceneTitle = null, bool canOnClicked = true)
	{
		SceneTitleText.text = ((resShowSceneTitle != null) ? resShowSceneTitle : HotBehaviour.LANG("1659"));
		ShowVedio.SetActive(value: false);
		videoPlayer.gameObject.SetActive(value: false);
		if (WMClientLanguage.CurrentLanguage == Language.en)
		{
			EnglishTitle.SetActive(value: false);
		}
		if (needShowBlurBg)
		{
			EffectUtils.ShowBlurEffect(gameObject, BGTest, () =>
			{
				CallbackAfterBlur(data, closeCallBack, isDrawCard, isNewPlayerPool, RefreshGetNewPlayerPool);
			});
		}
		else
		{
			CallbackAfterBlur(data, closeCallBack, isDrawCard, isNewPlayerPool, RefreshGetNewPlayerPool);
		}
		_canOnClicked = canOnClicked;
	}

	private void CallbackAfterBlur(ResFinalData data, WMCallBackBool closeCallBack, bool isDrawCard, bool isNewPlayerPool, WMCallBackDic RefreshGetNewPlayerPool = null)
	{
		_data = data;
		_closeCallBack = closeCallBack;
		_isDrawCard = isDrawCard;
		_isNewPlayerPool = isNewPlayerPool;
		_refreshGetNewPlayerPool = RefreshGetNewPlayerPool;
		Items.SetActive(value: false);
		Mask.SetActive(value: false);
		ShowCardGet();
	}

	private void ShowResItems()
	{
		CardGetShow.SetActive(value: false);
		if (_data.ResList == null || _data.ResList.Count == 0)
		{
			Items.SetActive(value: false);
			Mask.SetActive(value: false);
			ShowLevelUp();
			return;
		}
		for (int i = 0; i < _data.ResList.Count; i++)
		{
			Dictionary<string, object> dictionary = _data.ResList.get_Item(i) as Dictionary<string, object>;
			object obj = dictionary.get_Item("r_id");
			if (obj.ToString() == "7001")
			{
				_data.Exp = int.Parse(dictionary.get_Item("r_num").ToString());
				if (_data.ResList.Count == 1)
				{
					Items.SetActive(value: false);
					Mask.SetActive(value: false);
					ShowLevelUp();
					return;
				}
			}
		}
		ShowOtherItem();
	}

	private void ShowOtherItem()
	{
		Items.SetActive(value: true);
		Mask.SetActive(value: true);
		for (int i = 0; i < _data.ResList.Count; i++)
		{
			Dictionary<string, object> dictionary = _data.ResList.get_Item(i) as Dictionary<string, object>;
			if (int.Parse(dictionary.get_Item("r_num").ToString()) != 0)
			{
				CommonResItemCtrl item = CommonResItemCtrl.GetItem(ItemsGroup, null);
				item.ShowResWithNameColor(dictionary, isJump: false, "#e8e4dd");
				item.ResRarity.GetComponent<CanvasGroup>().alpha = 0f;
				item.ResCount.fontSize = 30;
				item.Name.fontSize = 32;
				item.ResRarity.transform.localScale = new Vector3(1f, 1f, 1f);
				_ItemShowList.Add(item);
				_itemList.Add(item.ResRarity.GetComponent<CanvasGroup>());
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(ItemsGroup.GetComponent<RectTransform>());
		ScrollRectTrans.GetComponent<ScrollRect>().horizontalNormalizedPosition = 0f;
		MaskClick(_canOnClicked);
		DoItems(_itemList, ScrollRectTrans.rect.width);
	}

	public static ResFinalData ResClassify(ResFinalData data)
	{
		if (data.ResList.Count != 0)
		{
			List<object> list = new List<object>();
			for (int i = 0; i < data.ResList.Count; i++)
			{
				Dictionary<string, object> dictionary = data.ResList.get_Item(i) as Dictionary<string, object>;
				int num = int.Parse(dictionary.get_Item("r_type").ToString());
				int item = int.Parse(dictionary.get_Item("r_id").ToString());
				switch (num)
				{
				case 1:
					if (!data.CardIdList.Contains(item))
					{
						data.CardIdList.Add(item);
					}
					if (!data.NewCardIdList.Contains(item))
					{
						data.NewCardIdList.Add(item);
					}
					list.Add(data.ResList.get_Item(i));
					continue;
				case 6:
					if (!LogicCache.DicCardCommanderConfig.ContainsKey(int.Parse(LogicCache.DicSkinAloneIdConfig.get_Item(item.ToString()).get_Item("cardId"))))
					{
						int cardId = int.Parse(LogicCache.DicSkinAloneIdConfig.get_Item(item.ToString()).get_Item("cardId"));
						CardBaseModel cardBaseModel = new CardBaseModel();
						cardBaseModel.InitStaticModel(cardId, 0, 1);
						cardBaseModel.ChangeSkin(int.Parse(LogicCache.DicSkinAloneIdConfig.get_Item(item.ToString()).get_Item("skinId")));
						data.SkinList.Add(cardBaseModel);
						continue;
					}
					break;
				}
				list.Add(data.ResList.get_Item(i));
			}
			data.ResList = list;
		}
		return data;
	}

	private void DoItems(List<CanvasGroup> Items, float scrollWidth)
	{
		Sequence sequence = DOTween.Sequence();
		float totalWidth = ItemsGroup.GetComponent<RectTransform>().rect.width;
		float itemWidth = Items.get_Item(0).GetComponent<RectTransform>().rect.width;
		for (int i = 0; i < Items.Count; i++)
		{
			CommonResItemCtrl item = _ItemShowList.get_Item(i);
			sequence.Append(Items.get_Item(i).transform.DOScale(Vector3.one, ItemShowTime).OnPlay(() =>
			{
				if (item.transform.localPosition.x + (totalWidth - itemWidth) / 2f < scrollWidth)
				{
					item.ShowLight();
				}
			}));
			sequence.Join(Items.get_Item(i).DOFade(1f, ItemShowTime).SetEase(Ease.InCubic));
			sequence.AppendInterval(ItemWaitTime);
		}
		sequence.OnComplete(() =>
		{
			Mask.SetActive(value: true);
		});
	}

	private void ShowCardGet()
	{
		if (_data.CardIdList == null || _data.CardIdList.Count == 0)
		{
			ShowSkinGet();
			return;
		}
		CardGetShow.SetActive(value: true);
		_newCardList.Clear();
		_newCardList.AddRange(_data.NewCardIdList);
		if (_isDrawCard)
		{
			_isOpenGacha = false;
			ShowVedio.SetActive(value: true);
			videoPlayer.GetComponent<RawImage>().color = Color.white;
			videoPlayer.gameObject.SetActive(value: true);
			videoPlayer.source = VideoSource.Url;
			videoPlayer.url = GetVideoByCards(_data.CardIdList);
			videoPlayer.frame = 0L;
			videoPlayer.Play();
			AkSoundEngine.SetRTPCValue("Volume_Music_CardScene_RTPC", 0.4f);
			GameAudioManger.Inst.PlayAudioByName("g_gacha_p1_Play");
			videoPlayer.loopPointReached += LoadGachaScene;
		}
		else
		{
			ShowResCard(0);
		}
	}

	private string GetVideoByCards(List<int> cardIds)
	{
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardConfig = LogicCache.DicCardConfig;
		int num = 1;
		int count = cardIds.Count;
		for (int i = 0; i < count; i++)
		{
			int num2 = int.Parse(dicCardConfig.get_Item(cardIds.get_Item(i)).get_Item("stars"));
			if (num2 > num)
			{
				num = num2;
			}
		}
		return WMResources.GetMP4LocalUrl("gacha_" + num);
	}

	private void LoadGachaScene(VideoPlayer video)
	{
		if (!_isOpenGacha)
		{
			_isOpenGacha = true;
			bool skip = video == null;
			videoPlayer.GetComponent<RawImage>().color = Color.black;
			StartCoroutine(YieldLoadGachaScene(skip));
		}
	}

	private IEnumerator YieldLoadGachaScene(bool skip)
	{
		string sceneName = "gacha";
		WMResources.LoadSceneAB("Scenes/Gacha/gacha.unity");
		AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
		while (!asyncLoad.isDone)
		{
			yield return 0;
		}
		SceneHelper.ActiveScene(sceneName);
		GachaSceneCtrl gachaSceneCtrl = GameObject.Find("GachaLogic").GetHotComponent<GachaSceneCtrl>();
		gachaSceneCtrl.Init(StartShow, _data, skip);
	}

	private void StartShow(bool clickSkip)
	{
		ClearVideo();
		if (clickSkip && !TestSettingBase.isOpen)
		{
			ShowNextNewone(0);
		}
		else
		{
			ShowResCard(0);
		}
	}

	public void SkipVideo()
	{
		videoPlayer.Stop();
		GameAudioManger.Inst.PlayAudioByName("g_gacha_p1_Stop");
		LoadGachaScene(null);
	}

	private void ClearVideo()
	{
		ShowVedio.SetActive(value: false);
		videoPlayer.gameObject.SetActive(value: false);
		videoPlayer.frame = 0L;
		videoPlayer.targetTexture.Release();
		videoPlayer.targetTexture.MarkRestoreExpected();
	}

	private void ShowResCard(int i)
	{
		if (i >= _data.CardIdList.Count)
		{
			StartCoroutine(DoShowCardGet());
			return;
		}
		int num = _data.CardIdList.get_Item(i);
		bool flag = false;
		bool flag2 = _newCardList.Contains(num);
		if (LocalPlayer.inst.model.CheckPlayerIsExist() && !_isNewPlayerPool)
		{
			if (!flag2)
			{
				CardManager.Inst.DicCardIdCards.get_Item(num).SetExtraGetCouunt(CardManager.Inst.DicCardIdCards.get_Item(num).ExtraGetCount + 1);
				flag = CardManager.Inst.DicCardIdCards.get_Item(num).ExtraGetCount > 4;
				if (flag)
				{
					CardManager.Inst.DicCardIdCards.get_Item(num).SetExtraGetCouunt(4);
				}
			}
			else
			{
				_newCardList.Remove(num);
				CardManager.Inst.DicCardIdCards.get_Item(num).SetExtraGetCouunt(0);
			}
		}
		CommonResCardGetCtrl resCard = CommonResCardGetCtrl.GetResCard(CardGetShow, num, flag2, flag, (bool isSkip) =>
		{
			if (!isSkip)
			{
				ShowResCard(i + 1);
			}
			else
			{
				ShowNextNewone(i + 1);
			}
		});
	}

	private void ShowNextNewone(int index)
	{
		if (index >= _data.CardIdList.Count)
		{
			StartCoroutine(DoShowCardGet());
			return;
		}
		int num = _data.CardIdList.get_Item(index);
		bool flag = false;
		bool flag2 = _newCardList.Contains(num);
		if (!_isNewPlayerPool)
		{
			if (!flag2)
			{
				CardManager.Inst.DicCardIdCards.get_Item(num).SetExtraGetCouunt(CardManager.Inst.DicCardIdCards.get_Item(num).ExtraGetCount + 1);
				flag = CardManager.Inst.DicCardIdCards.get_Item(num).ExtraGetCount > 4;
				if (flag)
				{
					CardManager.Inst.DicCardIdCards.get_Item(num).SetExtraGetCouunt(4);
				}
			}
			else
			{
				_newCardList.Remove(num);
				CardManager.Inst.DicCardIdCards.get_Item(num).SetExtraGetCouunt(0);
			}
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(num);
		if (flag2)
		{
			CommonResCardGetCtrl.GetResCard(CardGetShow, num, flag2, flag, (bool tmp) =>
			{
				ShowNextNewone(index + 1);
			}, haveSkip: true);
		}
		else
		{
			ShowNextNewone(index + 1);
		}
	}

	private IEnumerator DoShowCardGet()
	{
		_isWait = true;
		CardsBG.gameObject.SetActive(value: true);
		CardsBG.alpha = 0f;
		CardsBG.DOFade(1f, CardGetShowTime);
		ShowPanel.alpha = 0f;
		ShowPanel.DOFade(1f, CardGetShowTime);
		yield return new WaitForEndOfFrame();
		for (int i = 0; i < _data.CardIdList.Count; i++)
		{
			int cardId = _data.CardIdList.get_Item(i);
			ResCardItemCtrl card = ResCardItemCtrl.GetItem(CardsGrup, cardId, _data.NewCardIdList.Contains(cardId));
			card.transform.localScale = new Vector3(0.95f, 0.95f, 0.95f);
			if (_data.NewCardIdList.Contains(cardId))
			{
				_data.NewCardIdList.Remove(cardId);
			}
			_cardItemList.Add(card);
			card.gameObject.SetActive(value: true);
			if (_data.CardIdList.Count > 1)
			{
				card.transform.localPosition = new Vector2(-85.95f * (float)_data.CardIdList.Count + (float)i * 191f, CardPositionY);
			}
			else
			{
				card.transform.localPosition = new Vector2(0f, CardPositionY);
			}
			if (CardItemIntervalTime > 0.01f)
			{
				yield return new WaitForSeconds(CardItemIntervalTime);
			}
		}
		for (int j = 0; j < _cardItemList.Count; j++)
		{
			int num = _cardItemList.get_Item(j).ReturnStarts();
			if (num == 5)
			{
				_cardItemList.get_Item(j).transform.SetAsLastSibling();
			}
		}
		if (_isNewPlayerPool)
		{
			NewPlayerCardButton.SetActive(value: true);
		}
		yield return new WaitForSeconds(0.6f);
		_isWait = false;
	}

	private void ShowCardGetAnimation()
	{
		if (_cardItemList.Count > 1)
		{
			Sequence s = DOTween.Sequence();
			s.AppendInterval(WaitTime).OnComplete(() =>
			{
				for (int i = 0; i < _cardItemList.Count; i++)
				{
					_cardItemList.get_Item(i).StartRaw();
				}
			});
		}
		else
		{
			_cardItemList.get_Item(0).StartRaw();
		}
	}

	public void OnClickDrawAgain()
	{
		if (_closeCallBack != null)
		{
			_closeCallBack(value: true);
		}
		HotBehaviour.DestroyImmediate(gameObject);
	}

	private void ShowSkinGet()
	{
		if (_data.SkinList == null || _data.SkinList.Count == 0)
		{
			ShowResItems();
			return;
		}
		_isShowSkin = true;
		CardGetShow.SetActive(value: true);
		ShowCardSkin(0);
	}

	private void ShowCardSkin(int index)
	{
		if (index >= _data.SkinList.Count)
		{
			_isShowSkin = false;
			ShowResItems();
			return;
		}
		CardBaseModel card = _data.SkinList.get_Item(index);
		CommonResCardGetCtrl.GetResSkin(CardGetShow, card, (bool isSkip) =>
		{
			ShowCardSkin(index + 1);
		});
	}

	private void ShowLevelUp()
	{
		if (_data.Exp == 0)
		{
			OnClickLevelUpContinue();
			return;
		}
		PlayerModel localPlayer = LocalPlayer.inst.model;
		_nowExp = localPlayer.now_exp;
		_nextExp = localPlayer.next_need_exp;
		_nowLevel = localPlayer.level;
		LocalPlayer.inst.model.RefreshLastLevelStrength(LocalPlayer.inst.model.asyn_strength);
		_before = LogicCache.DicPlayerInfos.get_Item(_nowLevel.ToString()).get_Item("max_strength");
		Dictionary<string, object> data = new Dictionary<string, object>();
		RpcClient.inst.Rpc("main.logic_player_information.on_updatePlayerInfo", data, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			localPlayer.RefreshLevelInfo(dictionary.get_Item("levelUpInfo"));
			_now = localPlayer.max_strength.ToString();
			if (localPlayer.level > _nowLevel)
			{
				RoleLevelUpAnimationCtrl.Show(localPlayer, _nowLevel, _nowExp, _nextExp, int.Parse(_before), null, OnClickLevelUpContinue);
			}
			else
			{
				OnClickLevelUpContinue();
			}
		}, (string err) =>
		{
		});
	}

	public void OnClickItemsContinue()
	{
		Items.SetActive(value: false);
		Mask.SetActive(value: false);
		ShowLevelUp();
	}

	public void OnClickCardsConfirm()
	{
		if (!_isShowSkin && !_isWait)
		{
			ShowSkinGet();
		}
	}

	public void OnClickLevelUpContinue()
	{
		OnClickShowOver();
	}

	public void OnClickShowOver()
	{
		if (HotApp.DelayShowHotFix)
		{
			HotApp.ShowForceHotFixAlert();
			if (WMHotAppDomain.HotType == WMHotType.ILRuntime)
			{
				return;
			}
		}
		if (_closeCallBack != null)
		{
			_closeCallBack(value: false);
		}
		AkSoundEngine.SetRTPCValue("Volume_Music_CardScene_RTPC", 1f);
		HotBehaviour.DestroyImmediate(gameObject);
	}

	public void SendObj(object obj)
	{
	}

	public void ConfirmCard()
	{
		List<int> cardIdList = _data.CardIdList;
		int[] value = cardIdList.ToArray();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("cardId", (object)value);
		RpcClient.inst.RpcWait("main.logic_draw_card.on_confirmCard", dictionary, (object rst) =>
		{
			Dictionary<string, object> dic = rst as Dictionary<string, object>;
			if (_refreshGetNewPlayerPool != null)
			{
				_refreshGetNewPlayerPool(dic);
			}
			LocalPlayer.inst.model.had_new_player_draw = false;
			OnClickCardsConfirm();
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	public void OpenTab()
	{
		TipTabCtrl.GetDialog().Init(HotBehaviour.LANG("1893"), ConfirmCard, CloseTab);
		RestartBtn.SetActive(value: false);
		ConfirmBtn.SetActive(value: false);
	}

	public void CloseTab()
	{
		RestartBtn.SetActive(value: true);
		ConfirmBtn.SetActive(value: true);
	}

	public void ReStartDrawCard()
	{
		TipTabCtrl.GetDialog().Init(HotBehaviour.LANG("1892"), OnClickDrawAgain);
	}

	public void MaskClick(bool can)
	{
		foreach (CommonResItemCtrl itemShow in _ItemShowList)
		{
			itemShow.SetCanClick(can);
		}
	}
}
