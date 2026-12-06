using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardBoardSceneCtrl : WMBaseDialog
{
	public GameObject btnSkinPosModify;

	public Text Armoured;

	public Text CodeName;

	public Image FrameColor;

	public GameObject ChangeRolePanelAnthor;

	public GameObject ChangeSkinPanelAnthor;

	public GameObject ChangeBgPanelAnthor;

	public GameObject Mask;

	public GameObject ArmyChangeSkinBg;

	public RawImage CardPaintingNew;

	public RectTransform HeroNew;

	private ChangeRolePanelCtrl _changeRolePanelCtrl;

	private ChangeSkinPanelCtrl _changeSkinPanelCtrl;

	private ChangeBgPanelCtrl _changeBgPanelCtrl;

	private ChooseLayer _chooseLayer;

	private MainScene _mainSceneCtrl;

	private CallBackVoid _hideCallBack;

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _cardFileDic;

	private IReadOnlyDictionary<int, Dictionary<int, IReadOnlyDictionary<string, string>>> _cardEliteDic;

	private static Transform _spineHero;

	public bool IsCardSkip { get; set; }

	public CardBaseModel NowSelcetModel { get; set; }

	public bool NowSelcetArmoured { get; set; }

	public bool NowSelcetActive { get; set; }

	public RawImage CardPainting { get; private set; }

	public RectTransform HeroSpine { get; private set; }

	public static void Show(ChooseLayer chooseLayer, int firstSelectCardId, CallBackVoid hideCallback, MainScene mainSceneCtrl = null)
	{
		CardBoardSceneCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardMainScene/CardBoardScene.prefab", -1, string.Empty).GetHotComponent<CardBoardSceneCtrl>();
		Common.InitFullRect(hotComponent.transform);
		hotComponent.Init(chooseLayer, firstSelectCardId, hideCallback, mainSceneCtrl);
	}

	public void Init(ChooseLayer chooseLayer, int firstSelectCardId, CallBackVoid hideCallback, MainScene mainSceneCtrl)
	{
		if (TestSettingBase.isOpen)
		{
			btnSkinPosModify.SetActive(value: true);
		}
		IsCardSkip = mainSceneCtrl == null;
		_mainSceneCtrl = mainSceneCtrl;
		_hideCallBack = hideCallback;
		if (mainSceneCtrl != null)
		{
			CardPainting = mainSceneCtrl.CardPainting;
			HeroSpine = mainSceneCtrl.Hero;
		}
		else
		{
			CardPainting = CardPaintingNew;
			HeroSpine = HeroNew;
			HeroNew.gameObject.SetActive(value: true);
		}
		_cardFileDic = LogicCache.DicCardFileConfig;
		_cardEliteDic = LogicCache.DicCardEliteConfig;
		NowSelcetModel = CardManager.Inst.GetCardByCardId(firstSelectCardId);
		NowSelcetArmoured = LocalPlayer.inst.model.mainSceneCardArmoured;
		NowSelcetActive = LocalPlayer.inst.model.mainSceneCardActive;
		switch (chooseLayer)
		{
		case ChooseLayer.Role:
			LoadChangeRolePanel();
			break;
		case ChooseLayer.Skin:
			LoadChangeSkinPanel();
			break;
		case ChooseLayer.BackGround:
			LoadChangeBgPanel();
			break;
		}
		RefreshCardShow();
	}

	public void LoadChangeRolePanel()
	{
		if (_changeRolePanelCtrl == null)
		{
			_changeRolePanelCtrl = ChangeRolePanelCtrl.Show(ChangeRolePanelAnthor.transform);
			_changeRolePanelCtrl.Init(this);
			_changeRolePanelCtrl.NewBgRedPoint.SetActive(_mainSceneCtrl.NewBgRedPoint.activeSelf);
		}
		else
		{
			RefreshCardShow();
			_changeRolePanelCtrl.NewBgRedPoint.SetActive(value: false);
		}
		_chooseLayer = ChooseLayer.Role;
		SetEveryPanelState(roleStage: true, skinStage: false, bgStage: false);
		if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.CardPainting) && FeatureUnlockManager.FinishFeatureGuide(FeatureType.CardPainting))
		{
			FeatureUnlockManager.ShowGuideDictionary(FeatureType.CardPainting);
		}
	}

	public void LoadChangeSkinPanel()
	{
		if (_changeSkinPanelCtrl == null)
		{
			_changeSkinPanelCtrl = ChangeSkinPanelCtrl.Show(ChangeSkinPanelAnthor.transform);
			if (IsCardSkip)
			{
				ArmyChangeSkinBg.SetActive(value: true);
			}
			_changeSkinPanelCtrl.Init(this);
		}
		else
		{
			_changeSkinPanelCtrl.RefreshPanel();
		}
		_chooseLayer = ChooseLayer.Skin;
		SetEveryPanelState(roleStage: false, skinStage: true, bgStage: false);
		if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.BoardSkin) && FeatureUnlockManager.FinishFeatureGuide(FeatureType.BoardSkin))
		{
			FeatureUnlockManager.ShowGuideDictionary(FeatureType.BoardSkin);
		}
	}

	public void LoadChangeBgPanel()
	{
		if (_changeBgPanelCtrl == null)
		{
			_changeBgPanelCtrl = ChangeBgPanelCtrl.Show(ChangeBgPanelAnthor.transform);
			_changeBgPanelCtrl.Init(this, _mainSceneCtrl);
		}
		else
		{
			_changeBgPanelCtrl.RefreshPanel();
		}
		_chooseLayer = ChooseLayer.BackGround;
		SetEveryPanelState(roleStage: false, skinStage: false, bgStage: true);
	}

	private void SetEveryPanelState(bool roleStage, bool skinStage, bool bgStage)
	{
		ChangeRolePanelAnthor.SetActive(roleStage);
		ChangeSkinPanelAnthor.SetActive(skinStage);
		ChangeBgPanelAnthor.SetActive(bgStage);
	}

	public void RefreshCardShow()
	{
		RefreshCardNameDesc(NowSelcetModel.CardId, NowSelcetModel.SkinId);
		RefreshClickRolePainting(NowSelcetModel.CardId, NowSelcetModel.SkinId, NowSelcetArmoured, NowSelcetActive, CardPainting, HeroSpine);
		LogicUtils.RefreshCardRarityLineColor(FrameColor, NowSelcetModel.Stars);
	}

	public void RefreshCardNameDesc(int cardId, int skinId)
	{
		string key = "weapon" + skinId;
		if (skinId > 2 && _cardFileDic.ContainsKey(cardId))
		{
			Armoured.text = _cardFileDic.get_Item(cardId).get_Item("weapon1");
			CodeName.text = _cardEliteDic.get_Item(cardId).get_Item(1).get_Item("number_basic");
		}
		else if (_cardFileDic.ContainsKey(cardId))
		{
			Armoured.text = _cardFileDic.get_Item(cardId).get_Item(key);
			CodeName.text = _cardEliteDic.get_Item(cardId).get_Item(skinId).get_Item("number_basic");
		}
		else
		{
			Debug.LogError("卡牌无档案数据");
		}
	}

	public static void RefreshClickRolePainting(int cardId, int skinId, bool isArmoured, bool isActivie, RawImage cardPainting, RectTransform heroSpine, bool isReset = false)
	{
		if (cardPainting == null || heroSpine == null)
		{
			Debug.LogError("检查传入加载点为null");
			return;
		}
		SkinInfo skinInfo = CardBaseModel.ChangeSkinInfo(cardId.ToString(), skinId.ToString());
		CardBaseModel model = CardManager.Inst.GetCardByCardId(cardId);
		DestorySpineGO();
		if (!isArmoured)
		{
			if (isActivie && skinInfo.IsUseLv2D)
			{
				RefreshSpineHero(cardId, skinInfo, cardPainting, heroSpine);
				if (model.SkinPositionScaleInfoDic == null || !model.SkinPositionScaleInfoDic.ContainsKey(skinId))
				{
					_spineHero.localPosition = skinInfo.SpinePosSY;
					_spineHero.localScale = skinInfo.SpineScaleSY;
				}
				else if (model.SkinPositionScaleInfoDic.get_Item(skinId).isSpineScaleCustom && !isReset)
				{
					_spineHero.localScale = new Vector2(model.SkinPositionScaleInfoDic.get_Item(skinId).spineScale, model.SkinPositionScaleInfoDic.get_Item(skinId).spineScale);
					_spineHero.localPosition = model.SkinPositionScaleInfoDic.get_Item(skinId).spinePosition;
				}
				else
				{
					_spineHero.localPosition = skinInfo.SpinePosSY;
					_spineHero.localScale = skinInfo.SpineScaleSY;
				}
				return;
			}
			WMResourcesHelper.LoadTextureToRawImage(cardPainting, RawImageLoader.CardPaint + "/" + model.CardId + "/" + skinInfo.PaintingNormal + ".png", (Texture tex) =>
			{
				cardPainting.SetNativeSize();
				if (model.SkinPositionScaleInfoDic == null || !model.SkinPositionScaleInfoDic.ContainsKey(skinId))
				{
					cardPainting.GetComponent<RectTransform>().anchoredPosition = skinInfo.PaintingPosSY;
					cardPainting.transform.localScale = skinInfo.PaintingScaleSY;
				}
				else if (model.SkinPositionScaleInfoDic.get_Item(skinId).isCommonCustom && !isReset)
				{
					cardPainting.transform.localScale = new Vector2(model.SkinPositionScaleInfoDic.get_Item(skinId).commonScale, model.SkinPositionScaleInfoDic.get_Item(skinId).commonScale);
					cardPainting.transform.localPosition = model.SkinPositionScaleInfoDic.get_Item(skinId).commonPosition;
				}
				else
				{
					cardPainting.GetComponent<RectTransform>().anchoredPosition = skinInfo.PaintingPosSY;
					cardPainting.transform.localScale = skinInfo.PaintingScaleSY;
				}
			});
			return;
		}
		if (isActivie && skinInfo.IsUseArmouredLv2D)
		{
			RefreshArmouredSpineHero(cardId, skinInfo, cardPainting, heroSpine);
			if (model.SkinPositionScaleInfoDic == null || !model.SkinPositionScaleInfoDic.ContainsKey(skinId))
			{
				_spineHero.localPosition = skinInfo.ArmouredSpinePosSy;
				_spineHero.localScale = skinInfo.ArmouredSpineScaleSy;
			}
			else if (model.SkinPositionScaleInfoDic.get_Item(skinId).isArmouredSpineScaleCustom && !isReset)
			{
				_spineHero.localScale = new Vector2(model.SkinPositionScaleInfoDic.get_Item(skinId).armouredSpineScale, model.SkinPositionScaleInfoDic.get_Item(skinId).armouredSpineScale);
				_spineHero.localPosition = model.SkinPositionScaleInfoDic.get_Item(skinId).armouredSpinePosition;
			}
			else
			{
				_spineHero.localPosition = skinInfo.ArmouredSpinePosSy;
				_spineHero.localScale = skinInfo.ArmouredSpineScaleSy;
			}
			return;
		}
		WMResourcesHelper.LoadTextureToRawImage(cardPainting, StringConcatCache.GetCardSkinPath(cardId, skinId), (Texture tex) =>
		{
			cardPainting.SetNativeSize();
			if (model.SkinPositionScaleInfoDic == null || !model.SkinPositionScaleInfoDic.ContainsKey(skinId))
			{
				cardPainting.GetComponent<RectTransform>().anchoredPosition = skinInfo.ArmouredPosSy;
				cardPainting.transform.localScale = skinInfo.ArmouredScaleSy;
			}
			else if (model.SkinPositionScaleInfoDic.get_Item(skinId).isArmouredScaleCustom && !isReset)
			{
				cardPainting.transform.localScale = new Vector2(model.SkinPositionScaleInfoDic.get_Item(skinId).armouredScale, model.SkinPositionScaleInfoDic.get_Item(skinId).armouredScale);
				cardPainting.transform.localPosition = model.SkinPositionScaleInfoDic.get_Item(skinId).armouredPosition;
			}
			else
			{
				cardPainting.GetComponent<RectTransform>().anchoredPosition = skinInfo.ArmouredPosSy;
				cardPainting.transform.localScale = skinInfo.ArmouredScaleSy;
			}
		});
	}

	public static void DestorySpineGO()
	{
		if (_spineHero != null)
		{
			HotBehaviour.Destroy(_spineHero.gameObject);
		}
	}

	public static void RefreshSpineHero(int cardId, SkinInfo skinInfo, RawImage CardPainting, RectTransform HeroSpine)
	{
		DestorySpineGO();
		CardPainting.gameObject.SetActive(value: false);
		_spineHero = LogicUtils.AddGameObjectChild(HeroSpine.transform, "UISpine/" + cardId + "/" + skinInfo.SpineNormal, -1, string.Empty).transform;
	}

	public static void RefreshArmouredSpineHero(int cardId, SkinInfo skinInfo, RawImage CardPainting, RectTransform HeroSpine)
	{
		DestorySpineGO();
		CardPainting.gameObject.SetActive(value: false);
		_spineHero = LogicUtils.AddGameObjectChild(HeroSpine.transform, "UISpine/" + cardId + "/" + skinInfo.ArmouredSpineNormal, -1, string.Empty).transform;
	}

	public Transform GetSpineHero()
	{
		return _spineHero;
	}

	public void OnClickReturn()
	{
		if (IsCardSkip)
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			if (_hideCallBack != null)
			{
				_hideCallBack();
			}
			HideDialog();
			return;
		}
		if (_chooseLayer == ChooseLayer.BackGround)
		{
			if (_changeBgPanelCtrl.IsShowMain)
			{
				_changeBgPanelCtrl.ToMainPageOnClick();
				return;
			}
			if (_changeBgPanelCtrl.IsShowAdjustment)
			{
				_changeBgPanelCtrl.RevertBgPanel();
				return;
			}
		}
		if (_chooseLayer != ChooseLayer.Role)
		{
			LoadChangeRolePanel();
			_mainSceneCtrl.mainSceneBgCtrl.ChangeBackground(LocalPlayer.inst.model.bgSelectId);
			return;
		}
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		if (_hideCallBack != null)
		{
			_hideCallBack();
		}
		HideDialog();
	}

	public void OnClickGuideBtn()
	{
		FeatureUnlockManager.ShowGuideDictionary(_chooseLayer switch
		{
			ChooseLayer.Role => FeatureType.CardPainting, 
			ChooseLayer.Skin => FeatureType.BoardSkin, 
			_ => FeatureType.CardPainting, 
		});
	}

	public void OnClickReturnMainscene()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		if (_hideCallBack != null)
		{
			_hideCallBack();
		}
		if (!IsCardSkip)
		{
			HideDialog();
		}
		else
		{
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	public void NetChangeRoleOrSkinOrBg(int skinId, int bgId, CallBackVoid netFinish)
	{
		bool needCardChange = false;
		if (!IsCardSkip)
		{
			needCardChange = LocalPlayer.inst.model.mainSceneCardId != NowSelcetModel.CardId;
		}
		bool needSkinChange = NowSelcetModel.SkinId != skinId || LocalPlayer.inst.model.mainSceneCardArmoured != NowSelcetArmoured || LocalPlayer.inst.model.mainSceneCardActive != NowSelcetActive;
		bool needBgChange = LocalPlayer.inst.model.bgSelectId != bgId;
		if (!needCardChange && !needSkinChange && !needBgChange)
		{
			netFinish?.Invoke();
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("needCardChange", (object)needCardChange.ToString());
		dictionary.set_Item("needSkinChange", (object)needSkinChange.ToString());
		dictionary.set_Item("needBgChange", (object)needBgChange.ToString());
		dictionary.set_Item("cardId", (object)NowSelcetModel.CardId);
		dictionary.set_Item("skinId", (object)skinId);
		dictionary.set_Item("isActive", (object)NowSelcetActive.ToString());
		dictionary.set_Item("isOpenArmoured", (object)NowSelcetArmoured.ToString());
		dictionary.set_Item("bgId", (object)bgId);
		RpcClient.inst.RpcWait("main.logic_main_scene.on_cardBoardChange", dictionary, (object rst) =>
		{
			if (needCardChange)
			{
				LocalPlayer.inst.model.mainSceneCardId = NowSelcetModel.CardId;
				Cookie.SetPublic("AudioCardId", NowSelcetModel.CardId.ToString());
			}
			if (needSkinChange)
			{
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
				CardManager.Inst.UpdateCardModel(CardManager.Inst.GetCardByCardId(NowSelcetModel.CardId), dictionary2.get_Item("cardData"));
				LocalPlayer.inst.model.mainSceneCardActive = NowSelcetActive;
				LocalPlayer.inst.model.mainSceneCardArmoured = NowSelcetArmoured;
			}
			if (needBgChange)
			{
				LocalPlayer.inst.model.bgSelectId = bgId;
			}
			ShowNetFinishTip(needCardChange, needSkinChange, needBgChange);
			netFinish?.Invoke();
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void ShowNetFinishTip(bool needCardChange, bool needSkinChange, bool needBgChange)
	{
	}

	public void OnClickModifyPos()
	{
		string key = TestSettingBase.GetKey(NowSelcetModel.CardId, NowSelcetModel.SkinId);
		if (ChangeSkinPanelAnthor.activeSelf)
		{
			key = TestSettingBase.GetKey(NowSelcetModel.CardId, _changeSkinPanelCtrl.TempSkinId);
		}
		if (_spineHero != null)
		{
			RectTransform component = _spineHero.GetComponent<RectTransform>();
			if (NowSelcetArmoured)
			{
				if (GameCtrl.IsTestModel())
				{
					TestSettingBase testSettingBase = Activator.CreateInstance(Type.GetType("SkinPosAndScaleModify")) as TestSettingBase;
					testSettingBase.Show(transform, component, component, key, "armouredSpine_pos_sy", "armouredSpine_scale_sy");
				}
			}
			else if (GameCtrl.IsTestModel())
			{
				TestSettingBase testSettingBase2 = Activator.CreateInstance(Type.GetType("SkinPosAndScaleModify")) as TestSettingBase;
				testSettingBase2.Show(transform, component, component, key, "spine_pos_sy", "spine_scale_sy");
			}
		}
		else if (CardPainting != null && CardPainting.gameObject.activeInHierarchy)
		{
			RectTransform component2 = CardPainting.GetComponent<RectTransform>();
			if (NowSelcetArmoured)
			{
				if (GameCtrl.IsTestModel())
				{
					TestSettingBase testSettingBase3 = Activator.CreateInstance(Type.GetType("SkinPosAndScaleModify")) as TestSettingBase;
					testSettingBase3.Show(transform, component2, component2, key, "armoured_pos_sy", "armoured_scale_sy");
				}
			}
			else if (GameCtrl.IsTestModel())
			{
				TestSettingBase testSettingBase4 = Activator.CreateInstance(Type.GetType("SkinPosAndScaleModify")) as TestSettingBase;
				testSettingBase4.Show(transform, component2, component2, key, "painting_pos_sy", "painting_scale_sy");
			}
		}
		else
		{
			Debug.LogError("检查一下找不到静态立绘");
		}
	}
}
