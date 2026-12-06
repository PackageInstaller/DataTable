using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommonFinallyDialog : HotBehaviour
{
	public Text TitleText;

	public GameObject Stars;

	public Image[] StarsImg;

	public Transform CardGroupAnchor;

	public Text DiffText;

	public Text MapNameText;

	public Text RewardTypeText;

	public Text PlayerNameText;

	public Text CommanderText;

	public Text TimeText;

	public Text LvText;

	public Text ExpText;

	public Image ExpSlider;

	public GameObject BtnAgain;

	public Text AgainText;

	public Text StrengthText;

	public GameObject BtnReturn;

	public Text ReturnText;

	public Text SelfStrengthText;

	public RawImage CountryImg;

	public RawImage RoleImg;

	public GameObject Voice;

	public Text RoleNameText;

	public TextMeshProUGUI VoiceContentText;

	public Text NowStrength;

	public RectTransform FirstWinAndThreeStarsRewardContent;

	public Transform FirstWinAndThreeStarsRewardAnchor;

	public RectTransform CommonRewardContent;

	public Transform CommonRewardAnchor;

	public CanvasGroup[] AllScence;

	public float AllScenceShowTime;

	public Transform Title;

	public Transform CardsGroupAnchor;

	public RectTransform Difficulty;

	public Transform RewardTitle;

	public Transform RewardInfo;

	public float StarShowTime;

	public float StarInterVal;

	public float StarBiggerTime;

	public float RoleImgTime;

	public GameObject FailTips;

	public Text ReturnStrength;

	public GameObject ReturnStrengthTip;

	public RectTransform Viewport;

	public GameObject DoubleTag;

	public GameObject StrengthTip;

	public GameObject BtnGiveUp;

	public GameObject BtnContinue;

	private List<GameObject> _starLight;

	private CallBackobject _againCallBack;

	private CallBackVoid _closeCallBack;

	private SyncFinalDataV2 _data;

	private MapData _mapData;

	public bool _disableBtns = true;

	private Sequence _sqcard;

	private Vector2 _rolePos = Vector2.zero;

	private bool _levelUpAnimationIsShow;

	private int _originalLv;

	private int _originalExp;

	private int _originalNextNeedExp;

	private int _originalMaxStrength;

	private WMTimer _levelUpTimer;

	private const float DELAY_FOR_LEVEUP_ANIM = 1.25f;

	private void Start()
	{
		InitStart();
	}

	private void InitStart()
	{
		TitleText.text = HotBehaviour.LANG("625");
		PlayerNameText.text = LocalPlayer.inst.model.nickname;
		CommanderText.text = HotBehaviour.LANG("627");
		AgainText.text = HotBehaviour.LANG("628");
	}

	private void OnEnable()
	{
		ClientCache.GetPlayerDataContainer().OnStrengthChanged += RefreshSelfStrength;
	}

	private void OnDisable()
	{
		ClientCache.GetPlayerDataContainer().OnStrengthChanged -= RefreshSelfStrength;
	}

	public static CommonFinallyDialog Show(Transform parent, SyncFinalDataV2 data, MapRecord mapRecord, CallBackobject againCallBack, CallBackVoid closeCallBack)
	{
		CommonFinallyDialog hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/FinallyDialog/CommonFinishDialog", -1, string.Empty, isSetSizeZero: true).GetHotComponent<CommonFinallyDialog>();
		hotComponent.Init(data, mapRecord, againCallBack, closeCallBack);
		return hotComponent;
	}

	private void Init(SyncFinalDataV2 data, MapRecord mapRecord, CallBackobject againCallBack, CallBackVoid finishCallBack)
	{
		_data = data;
		_againCallBack = againCallBack;
		_closeCallBack = finishCallBack;
		_mapData = GameCtrl.inst.MapInfo;
		DoubleTag.SetActive(value: false);
		if (_mapData.type == MapType.BossChallenge)
		{
			RewardTypeText.text = HotBehaviour.LANG("1946");
			RewardInfo.gameObject.SetActive(value: false);
			ReturnStrengthTip.SetActive(value: false);
			BossScorePanelCtrl.Show(RewardTitle.parent.transform, _mapData);
		}
		else if (_data.result == BattleResult.Victory)
		{
			RewardTypeText.text = HotBehaviour.LANG("626");
			ReturnStrengthTip.SetActive(value: false);
			FailTips.SetActive(value: false);
			RewardInfo.gameObject.SetActive(value: true);
		}
		else if (_data.result == BattleResult.Fail)
		{
			RewardTypeText.text = HotBehaviour.LANG("1238");
			FailTips.SetActive(value: true);
			RewardInfo.gameObject.SetActive(value: false);
			if (_data.recoverStrength > 0)
			{
				ReturnStrength.text = $"X {_data.recoverStrength}";
				ReturnStrengthTip.SetActive(value: true);
			}
		}
		CanvasGroup[] allScence = AllScence;
		foreach (CanvasGroup canvasGroup in allScence)
		{
			canvasGroup.alpha = 0f;
		}
		Voice.GetComponent<CanvasGroup>().alpha = 0f;
		RoleImg.GetComponent<CanvasGroup>().alpha = 0f;
		Title.localPosition = new Vector2(Title.localPosition.x, Title.localPosition.y + 70f);
		StrengthTip.gameObject.SetActive(!FeatureUnlockManager.ShouldGuideFeature(FeatureType.DrawCard));
		RefreshUI(mapRecord);
		ShowAnimation();
	}

	private IEnumerator GuideToMainScene()
	{
		while (_levelUpAnimationIsShow)
		{
			yield return new WaitForSeconds(0.1f);
		}
		Army1_1GuideScript _guide = new Army1_1GuideScript();
		_guide.Start(_mapData.id);
	}

	private void ShowAnimation()
	{
		_sqcard = DOTween.Sequence();
		_sqcard.AppendInterval(0.1f);
		_sqcard.AppendCallback(() =>
		{
			CanvasGroup[] allScence = AllScence;
			foreach (CanvasGroup target in allScence)
			{
				target.DOFade(1f, AllScenceShowTime);
			}
			Voice.GetComponent<CanvasGroup>().DOFade(1f, AllScenceShowTime);
			Title.DOLocalMove(new Vector2(Title.localPosition.x, Title.localPosition.y - 70f), 0.5f);
			RoleImg.GetComponent<CanvasGroup>().DOFade(1f, RoleImgTime);
			RefreshRewards();
		});
		_sqcard.AppendInterval(StarShowTime);
		for (int num = 0; num < StarsImg.Length; num++)
		{
			_sqcard.AppendInterval(StarInterVal);
			int index = num;
			_sqcard.Append(StarsImg[num].transform.DOScale(Vector3.one, StarBiggerTime).OnPlay(() =>
			{
				if (index < _data.stars)
				{
					_starLight.get_Item(index).SetActive(value: true);
					GameAudioManger.Inst.PlayAudioByName("g_ui_BattleSettlement_Star_Play");
				}
			}));
		}
	}

	private void RefreshUI(MapRecord mapRecord)
	{
		int stars = _data.stars;
		PlayerModel model = LocalPlayer.inst.model;
		if (LocalPlayer.inst.model.playerID == null)
		{
			BtnAgain.GetComponent<HotBehaviourTrigger>().triggerFunc = "OnClickReturn";
			BtnAgain.SetActive(value: false);
			ReturnText.text = HotBehaviour.LANG("638");
		}
		else if (PlayerGuideCtrl.IsInGuideBattle)
		{
			BtnAgain.GetComponent<HotBehaviourTrigger>().triggerFunc = "OnClickReturn";
			ReturnText.text = HotBehaviour.LANG("638");
			BtnAgain.SetActive(_data.result != BattleResult.Victory);
			BtnReturn.SetActive(_data.result == BattleResult.Victory);
		}
		else if (_mapData.type == MapType.MultiRaid || _mapData.type == MapType.MultiRaidHard)
		{
			if (_data.result == BattleResult.Fail)
			{
				BtnReturn.SetActive(value: true);
				BtnAgain.SetActive(value: false);
				ReturnText.text = HotBehaviour.LANG("360");
				MultiRaidSceneCtrl.RaidRecordInfo.Clear();
			}
			else if (_mapData.FixedOrExcept == RaidMapType.Except)
			{
				BtnReturn.SetActive(value: true);
				BtnAgain.SetActive(value: false);
				ReturnText.text = HotBehaviour.LANG("360");
			}
			else
			{
				BtnAgain.SetActive(value: false);
				BtnReturn.SetActive(value: false);
				BtnGiveUp.SetActive(value: true);
				BtnContinue.SetActive(value: true);
			}
		}
		else
		{
			BtnAgain.SetActive(value: true);
			BtnReturn.SetActive(value: true);
			ReturnText.text = HotBehaviour.LANG("360");
		}
		_originalLv = model.level;
		_originalExp = model.now_exp;
		_originalNextNeedExp = model.next_need_exp;
		if (LocalPlayer.inst.model.playerID != null)
		{
			_originalMaxStrength = int.Parse(LogicCache.DicPlayerInfos.get_Item(_originalLv.ToString()).get_Item("max_strength"));
		}
		_starLight = new List<GameObject>();
		for (int i = 0; i < stars; i++)
		{
			_starLight.Add(LogicUtils.AddGameObjectChild(StarsImg[i].transform.parent, "Effect/UIEffect/xingxing01.prefab", -1, string.Empty));
			_starLight.get_Item(i).SetActive(value: false);
		}
		Stars.SetActive(_data.result == BattleResult.Victory);
		if (_data.result == BattleResult.Victory)
		{
			for (int j = 0; j < StarsImg.Length; j++)
			{
				StarsImg[j].transform.localScale = Vector3.zero;
				if (j < stars)
				{
					WMResourcesHelper.LoadSpriteToImage(StarsImg[j], "FinallyDialog", "ui-zzsl-xing1");
				}
				else
				{
					WMResourcesHelper.LoadSpriteToImage(StarsImg[j], "FinallyDialog", "ui-zzsl-xing2");
				}
			}
		}
		if (GameCtrl.inst.MapInfo.supportCard != null)
		{
			_data.cardList.Remove(GameCtrl.inst.MapInfo.supportCard);
		}
		for (int k = 0; k < _data.cardList.Count; k++)
		{
			CardGroupItemCtrl.Show(CardGroupAnchor, _data.cardList.get_Item(k));
		}
		DiffText.text = ((!mapRecord.IsElite) ? HotBehaviour.LANG("512") : HotBehaviour.LANG("931"));
		MapNameText.text = string.Format(HotBehaviour.LANG("2094"), _mapData.mapNum, _mapData.mapName);
		RectTransform component = MapNameText.gameObject.GetComponent<RectTransform>();
		float x = component.sizeDelta.x;
		MapNameText.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(MapNameText.preferredWidth, MapNameText.gameObject.GetComponent<RectTransform>().sizeDelta.y);
		RectTransform component2 = Difficulty.GetComponent<RectTransform>();
		component2.sizeDelta = new Vector2(component2.sizeDelta.x + component.sizeDelta.x - x, component2.sizeDelta.y);
		DateTime now = DateTime.Now;
		TimeText.text = "UTC\n" + now.ToString("MM / dd HH:mm");
		RefreshLvAndExp(model);
		StrengthText.text = _mapData.strength.ToString();
		RefreshSelfStrength(model.strength, model.max_strength);
		if (_data.mvpCardId != -1)
		{
			CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(_data.mvpCardId);
			int num = ((!GameCtrl.inst.MapInfo.fixedCardModes.ContainsKey(_data.mvpCardId)) ? _data.mvpCardSkinId : GameCtrl.inst.MapInfo.fixedCardModes.get_Item(_data.mvpCardId).SkinId);
			SkinInfo skinInfo = SkinInfoCache.inst.Get(_data.mvpCardId.ToString(), num.ToString());
			WMResourcesHelper.LoadTextureToRawImage(RoleImg, RawImageLoader.CardPaint + "/" + cardByCardId.CardId + "/" + skinInfo.PaintingNormal + ".png", (Texture tex) =>
			{
				RoleImg.SetNativeSize();
				RoleImg.transform.localScale = skinInfo.FinallyDialogScale;
				RoleImg.GetComponent<RectTransform>().anchoredPosition = skinInfo.FinallyDialogPos;
			});
			_rolePos = skinInfo.FinallyDialogPos;
			WMResourcesHelper.LoadTextureToRawImage(CountryImg, "Textures/FinallyDialog/ui-zd-bg-" + cardByCardId.Country + ".png", (Texture tex) =>
			{
				CountryImg.SetNativeSize();
			});
			PlayRoleVoice((_data.result == BattleResult.Victory) ? Mathf.Max(stars, 1) : 0, cardByCardId);
		}
		else
		{
			Voice.SetActive(value: false);
		}
		CheckExpAndLevelUp();
	}

	private void RefreshRewards()
	{
		FilterRes(_data.commonRewardList, out var filteredResList);
		FilterRes(_data.firstWinRewardList, out var firstWinResList);
		FilterRes(_data.threeStarsRewardList, out var threeStarsResList);
		RewardGridGroupCtrl.Show(CommonRewardAnchor, RewardGridGroupType.Common, 6, filteredResList, (float width) =>
		{
			CommonRewardContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
		});
		bool isScroll = false;
		if (firstWinResList.Count + threeStarsResList.Count > 5)
		{
			isScroll = true;
		}
		if (firstWinResList.Count == 0 && threeStarsResList.Count == 0)
		{
			RewardGridGroupCtrl.Show(FirstWinAndThreeStarsRewardAnchor, RewardGridGroupType.None, 6, null, (float width) =>
			{
				FirstWinAndThreeStarsRewardContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
			}, isScroll);
		}
		else if (firstWinResList.Count > 0 && threeStarsResList.Count == 0)
		{
			RewardGridGroupCtrl.Show(FirstWinAndThreeStarsRewardAnchor, RewardGridGroupType.FirstWin, 6, firstWinResList, (float width) =>
			{
				FirstWinAndThreeStarsRewardContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
			}, isScroll);
		}
		else if (firstWinResList.Count == 0 && threeStarsResList.Count > 0)
		{
			RewardGridGroupCtrl.Show(type: _data.stars switch
			{
				1 => RewardGridGroupType.OneStars, 
				2 => RewardGridGroupType.TwoStars, 
				3 => RewardGridGroupType.ThreeStars, 
				_ => RewardGridGroupType.ThreeStars, 
			}, parent: FirstWinAndThreeStarsRewardAnchor, minCount: 6, resList: threeStarsResList, onLoadGridFinished: (float width) =>
			{
				FirstWinAndThreeStarsRewardContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
			}, isScroll: isScroll);
		}
		else
		{
			int totalNum = firstWinResList.Count + threeStarsResList.Count;
			RewardGridGroupCtrl rewardGridGroupCtrl = RewardGridGroupCtrl.Show(FirstWinAndThreeStarsRewardAnchor, RewardGridGroupType.FirstWin, firstWinResList.Count, firstWinResList, (float width) =>
			{
				RewardGridGroupCtrl rewardGridGroupCtrl2 = RewardGridGroupCtrl.Show(type: _data.stars switch
				{
					1 => RewardGridGroupType.OneStars, 
					2 => RewardGridGroupType.TwoStars, 
					3 => RewardGridGroupType.ThreeStars, 
					_ => RewardGridGroupType.ThreeStars, 
				}, parent: FirstWinAndThreeStarsRewardAnchor, minCount: (totalNum >= 5) ? threeStarsResList.Count : (5 - firstWinResList.Count), resList: threeStarsResList, onLoadGridFinished: (float num) =>
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate(FirstWinAndThreeStarsRewardAnchor.GetComponent<RectTransform>());
					FirstWinAndThreeStarsRewardContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, FirstWinAndThreeStarsRewardAnchor.GetComponent<HorizontalLayoutGroup>().preferredWidth);
				}, isScroll: isScroll);
				float scrollWith = Viewport.sizeDelta.x - (float)((firstWinResList.Count + 1) * 160);
				rewardGridGroupCtrl2.SetScrollWith(scrollWith);
			}, isScroll);
		}
		ResFinalData data = new ResFinalData();
		FilterCardSkin(ref data, _data.commonRewardList);
		FilterCardSkin(ref data, _data.firstWinRewardList);
		FilterCardSkin(ref data, _data.threeStarsRewardList);
		CommonResSceneCtrl.inst.ShowAll(data, null, isDrawCard: false);
	}

	private void FilterRes(List<object> orginResList, out List<ResourceModel> filteredResList)
	{
		filteredResList = new List<ResourceModel>();
		if (orginResList == null)
		{
			return;
		}
		for (int i = 0; i < orginResList.Count; i++)
		{
			Dictionary<string, object> dictionary = orginResList.get_Item(i) as Dictionary<string, object>;
			int num = int.Parse(dictionary.get_Item("r_type").ToString());
			if (num != 1 && num != 7)
			{
				ResourceModel resourceModel = new ResourceModel();
				resourceModel.Load(orginResList.get_Item(i));
				filteredResList.Add(resourceModel);
			}
		}
	}

	private void FilterCardSkin(ref ResFinalData data, List<object> resList)
	{
		if (resList == null || resList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < resList.Count; i++)
		{
			Dictionary<string, object> dictionary = resList.get_Item(i) as Dictionary<string, object>;
			int num = int.Parse(dictionary.get_Item("r_type").ToString());
			int num2 = int.Parse(dictionary.get_Item("r_id").ToString());
			if (num == 6 && !LogicCache.DicCardCommanderConfig.ContainsKey(int.Parse(LogicCache.DicSkinAloneIdConfig.get_Item(num2.ToString()).get_Item("cardId"))))
			{
				int cardId = int.Parse(LogicCache.DicSkinAloneIdConfig.get_Item(num2.ToString()).get_Item("cardId"));
				CardBaseModel cardBaseModel = new CardBaseModel();
				cardBaseModel.InitStaticModel(cardId, 0, 1);
				cardBaseModel.ChangeSkin(int.Parse(LogicCache.DicSkinAloneIdConfig.get_Item(num2.ToString()).get_Item("skinId")));
				data.SkinList.Add(cardBaseModel);
			}
		}
	}

	private void RefreshLvAndExp(PlayerModel player, bool isInit = true)
	{
		if (isInit)
		{
			LvText.text = player.level.ToString("00");
			ExpText.text = player.now_exp + " / <color=#EDEBDD>" + player.next_need_exp + "</color>";
			ExpSlider.fillAmount = (float)player.now_exp / (float)player.next_need_exp;
			return;
		}
		ExpText.text = player.now_exp + " / <color=#EDEBDD>" + player.next_need_exp + "</color>";
		StartCoroutine(LvUpAnim(player));
		if (player.level > _originalLv)
		{
			_levelUpTimer = WMTimer.Delay(1.25f, () =>
			{
				RoleLevelUpAnimationCtrl.Show(player, _originalLv, _originalExp, _originalNextNeedExp, _originalMaxStrength, null, () =>
				{
					_levelUpAnimationIsShow = false;
				});
			});
		}
		else
		{
			_levelUpAnimationIsShow = false;
		}
	}

	private IEnumerator LvUpAnim(PlayerModel player)
	{
		int changeLv = player.level - _originalLv;
		Tweener tweener;
		if (changeLv > 0)
		{
			float eachLvUpDuration = 1f / (float)changeLv;
			int i;
			for (i = 1; i <= changeLv; i++)
			{
				tweener = ExpSlider.DOFillAmount(1f, eachLvUpDuration);
				tweener.OnComplete(() =>
				{
					ExpSlider.fillAmount = 0f;
					LvText.text = (_originalLv + i).ToString("00");
				});
				yield return new WaitForSeconds(eachLvUpDuration);
			}
		}
		tweener = ExpSlider.DOFillAmount((float)player.now_exp / (float)player.next_need_exp, 1f);
		tweener.OnComplete(() =>
		{
			_disableBtns = false;
		});
	}

	public void RefreshSelfStrength(int strength, int maxStrength)
	{
		if ((bool)SelfStrengthText)
		{
			SelfStrengthText.text = strength.ToString();
		}
	}

	private void PlayRoleVoice(int stars, CardBaseModel card)
	{
		PlayVoiceManager.IsVoiceClosing = !bool.Parse(Cookie.GetPublic("VoiceSet", "true"));
		RoleNameText.text = card.EliteStaticInfo.NumberBasic;
		switch (stars)
		{
		case 0:
			PlayerVoiceAndRefreshContent(card, 46);
			break;
		case 1:
			PlayerVoiceAndRefreshContent(card, 45);
			break;
		case 2:
			PlayerVoiceAndRefreshContent(card, 44);
			break;
		case 3:
			PlayerVoiceAndRefreshContent(card, 43);
			break;
		}
	}

	private void PlayerVoiceAndRefreshContent(CardBaseModel card, int voiceId)
	{
		if (!LogicCache.DicCardVoiceConfig.ContainsKey(card.CardId.ToString()))
		{
			Voice.SetActive(value: false);
			return;
		}
		GameAudioManger.Inst.PlayVoice(card.CardId, voiceId.ToString(), null, card.SkinId);
		VoiceContentText.text = CardVoiceManger.GetVoiceDetailBySkinId(voiceId, card.CardId).get_Item("voice_desc");
		float num = VoiceContentText.preferredHeight - VoiceContentText.rectTransform.rect.height;
		if (num > 0f)
		{
			Voice.GetComponent<RectTransform>().sizeDelta = new Vector2(Voice.GetComponent<RectTransform>().sizeDelta.x, Voice.GetComponent<RectTransform>().sizeDelta.y + num);
		}
	}

	private void CheckExpAndLevelUp()
	{
		if (!RewardContainsExp())
		{
			_disableBtns = false;
			return;
		}
		_levelUpAnimationIsShow = true;
		RpcClient.inst.Rpc("main.logic_player_information.on_updatePlayerInfo", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			LocalPlayer.inst.model.RefreshLevelInfo(dictionary.get_Item("levelUpInfo"));
			PlayerModel model = LocalPlayer.inst.model;
			RefreshLvAndExp(model, isInit: false);
		}, (string err) =>
		{
			Debug.LogError(err);
			_disableBtns = false;
		});
	}

	private bool RewardContainsExp()
	{
		if (_data.commonRewardList != null && _data.commonRewardList.Count > 0)
		{
			for (int i = 0; i < _data.commonRewardList.Count; i++)
			{
				Dictionary<string, object> dictionary = _data.commonRewardList.get_Item(i) as Dictionary<string, object>;
				int num = int.Parse(dictionary.get_Item("r_type").ToString());
				if (num == 7)
				{
					return true;
				}
			}
		}
		if (_data.firstWinRewardList != null && _data.firstWinRewardList.Count > 0)
		{
			for (int j = 0; j < _data.firstWinRewardList.Count; j++)
			{
				Dictionary<string, object> dictionary2 = _data.firstWinRewardList.get_Item(j) as Dictionary<string, object>;
				int num2 = int.Parse(dictionary2.get_Item("r_type").ToString());
				if (num2 == 7)
				{
					return true;
				}
			}
		}
		if (_data.threeStarsRewardList != null && _data.threeStarsRewardList.Count > 0)
		{
			for (int k = 0; k < _data.threeStarsRewardList.Count; k++)
			{
				Dictionary<string, object> dictionary3 = _data.threeStarsRewardList.get_Item(k) as Dictionary<string, object>;
				int num3 = int.Parse(dictionary3.get_Item("r_type").ToString());
				if (num3 == 7)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void OnClickAddStrength()
	{
		StrengthPanelContral item = StrengthPanelContral.GetItem();
		item.Show(() =>
		{
			NowStrength.text = LocalPlayer.inst.model.asyn_strength.ToString();
		});
	}

	public void OnClickAgain()
	{
		if (!_disableBtns)
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			if (_againCallBack != null)
			{
				_againCallBack(_mapData);
			}
		}
	}

	public void OnClickReturn()
	{
		if (_levelUpTimer != null)
		{
			WMTimer.Cancel(_levelUpTimer);
			_levelUpTimer = null;
		}
		if (!_disableBtns)
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			if (_closeCallBack != null)
			{
				_closeCallBack();
			}
		}
	}

	public void OnClickGiveUp()
	{
		AlertManager.ShowModal(HotBehaviour.LANG("2093"), () =>
		{
			MultiRaidSceneCtrl.RaidRecordInfo.Clear();
			OnClickReturn();
		}, null, string.Empty, string.Empty);
	}

	public void OnClickContinue()
	{
		if (_disableBtns)
		{
			return;
		}
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		List<string> raidMapList = MultiRaidSceneCtrl.RaidMapList;
		string text = string.Empty;
		bool flag = false;
		foreach (string item in raidMapList)
		{
			if (flag)
			{
				text = item;
				break;
			}
			flag = _mapData.id == item;
		}
		if (text == string.Empty)
		{
			text = raidMapList.get_Item(raidMapList.Count - 1);
		}
		MapData obj = new MapData(text);
		if (_againCallBack != null)
		{
			_againCallBack(obj);
		}
	}
}
