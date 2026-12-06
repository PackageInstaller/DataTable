using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

public class CommonResCardGetCtrl : HotBehaviour
{
	public CanvasGroup CanvasSelf;

	public RawImage CardImage;

	public RawImage CardPosImage;

	public Image Temp;

	public Text Name;

	public Text Basic;

	public GameObject New;

	public RectTransform StarsParent;

	public Image StarBase;

	public Text Talk;

	public RawImage Nation;

	public GameObject CardMask;

	public CanvasGroup BlackMask;

	public GameObject Effect02;

	public GameObject Skip;

	public RawImage MilitaryImage;

	public RawImage MedalImage;

	public Text MedalText;

	public Text MedalNum;

	public GameObject Military;

	public GameObject Medal;

	public GameObject ExchangeRewards;

	public float FirstStarGap = 0.5f;

	public float StarGap = 0.5f;

	private Vector2 ExchangeRewardsStartPos;

	public Vector2 ExchangeRewardsEndPos;

	public float ExchangeRewardsMoveTime;

	public float BlackMaskFade;

	public float BlackMaskPause;

	public float ShowNameGap;

	public Vector2 CardScale;

	public bool isMove;

	public float CanvasShowTime;

	public float BlackCardState;

	public float BlackCardChange;

	public float CardDropSize;

	public float CardDropTime;

	public CanvasGroup Dotween1;

	public float MoveTime1;

	public float MoveTime2;

	public float NamesMoveDistance;

	public float BasicWaitTime;

	public float StarsBGMoveDistance;

	public float NoNewCardMaskShowTime = 1f;

	public float NewCardMaskShowTime = 1f;

	public GameObject DontNeedPostProcess;

	public static readonly string Non_breaking_space = "\u00a0";

	private WMCallBackBool _closeCallBack;

	private int _starCount;

	private bool _isSkip;

	private Sequence _sqcard;

	private Vector3 _cardScale;

	private CardBaseModel _model;

	private PostProcessLayer _uiPostLayer;

	private PostProcessVolume _uiPostVolume;

	private bool _isNew;

	private Canvas _copyCanvas;

	private GameObject _tempCanvasGO;

	public GameObject btnSkinPosModify;

	public InputField cardIdInput;

	public InputField skinIdInput;

	public Text btnModifyArmor;

	public Text btnModifyFG;

	public Text btnForbidText;

	private bool _forbidClickContinueAndSkip;

	private bool _noArmor;

	private bool _noFG;

	public static CommonResCardGetCtrl GetResCard(GameObject parent, int cardId, bool isNew, bool isFull, WMCallBackBool closeCallBack, bool haveSkip = false)
	{
		CommonResCardGetCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/UICommon/CommonResCardGet", -1, string.Empty).GetHotComponent<CommonResCardGetCtrl>();
		Common.InitFullRect(hotComponent.transform);
		hotComponent.Init(cardId, isNew, isFull, closeCallBack, haveSkip);
		return hotComponent;
	}

	public static CommonResCardGetCtrl GetResSkin(GameObject parent, CardBaseModel card, WMCallBackBool closeCallBack, bool haveSkip = false)
	{
		CommonResCardGetCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/UICommon/CommonResCardGet", -1, string.Empty).GetHotComponent<CommonResCardGetCtrl>();
		Common.InitFullRect(hotComponent.transform);
		hotComponent.InitSkin(card, closeCallBack, haveSkip);
		return hotComponent;
	}

	private void Init(int cardId, bool isNew, bool isFull, WMCallBackBool closeCallBack, bool haveSkip)
	{
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
		}
		Camera uiCamera = UIRootCtrl.inst.uiCamera;
		_uiPostLayer = uiCamera.GetComponent<PostProcessLayer>();
		_uiPostLayer.enabled = true;
		_uiPostVolume = uiCamera.GetComponent<PostProcessVolume>();
		_uiPostVolume.profile = WMResources.Load<PostProcessProfile>("Scenes/MapVillage/MapVillage_Profiles/PostProcessing_Gacha_Card.asset");
		Skip.SetActive(!haveSkip);
		_closeCallBack = closeCallBack;
		CardBaseModel model = new CardBaseModel().InitStaticModel(cardId, 0, 1);
		_model = model;
		CardImage.transform.localScale = new Vector3(CardDropSize, CardDropSize, CardDropSize);
		ExchangeRewardsStartPos = ExchangeRewards.transform.localPosition;
		ExchangeRewards.transform.DOLocalMoveX(ExchangeRewards.transform.localPosition.x + 388f, 0f);
		_isNew = isNew;
		New.SetActive(isNew);
		WMResourcesHelper.LoadTextureToRawImage(CardImage, RawImageLoader.Card + "/" + model.CardId + "/" + model.SkinInfo.PaintingBasic + ".png", (Texture tex) =>
		{
			CardImage.SetNativeSize();
			CardImage.transform.localScale = model.SkinInfo.PaintingScaleCk;
			CardImage.GetComponent<RectTransform>().anchoredPosition = model.SkinInfo.PaintingPosCk;
		});
		if (!isNew)
		{
			Military.SetActive(value: true);
			WMResourcesHelper.LoadTextureToRawImage(MilitaryImage, "Textures/ResTexture/Res96/jsxw_" + cardId + ".png", (Texture tex) =>
			{
				MilitaryImage.SetNativeSize();
			});
		}
		WMResourcesHelper.LoadTextureToRawImage(Nation, "Textures/CommonResGetCard/ui-bk-sltb-" + model.Country + ".png", (Texture texture) =>
		{
			Nation.SetNativeSize();
		});
		WMResourcesHelper.LoadSpriteToImage(Temp, "SoldierType", "soldier_type_v5_" + (int)model.ArmySoldier);
		Temp.SetNativeSize();
		Name.text = model.NumberNormal;
		Basic.text = model.EliteStaticInfo.NumberBasic;
		FontAreaChanges(Name);
		FontAreaChanges(Basic);
		_starCount = model.Stars;
		WMResourcesHelper.LoadSpriteToImage(StarBase, "CommonResGet", "card_star_" + _starCount);
		StarBase.SetNativeSize();
		Dictionary<string, string> voiceDetailBySkinId = CardVoiceManger.GetVoiceDetailBySkinId(14, cardId);
		string text = voiceDetailBySkinId.get_Item("voice_desc");
		Talk.text = text;
		if (Talk.text.Contains(" "))
		{
			Talk.text = Talk.text.Replace(" ", Non_breaking_space);
		}
		if (Talk.preferredWidth > Talk.rectTransform.rect.size.x)
		{
			Talk.alignment = TextAnchor.UpperLeft;
		}
		else
		{
			Talk.alignment = TextAnchor.UpperCenter;
		}
		GameAudioManger.Inst.PlayVoice(cardId, "14", null);
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicBadgeExchangeStarsGetConfig = LogicCache.DicBadgeExchangeStarsGetConfig;
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicResInfo = LogicCache.DicResInfo;
		if (!isNew)
		{
			Medal.SetActive(value: true);
			string[] array = dicBadgeExchangeStarsGetConfig.get_Item(_starCount).get_Item((!isFull) ? "repeat_get_res" : "overflow_get_res").Split('-');
			MedalText.text = ((!isFull) ? HotBehaviour.LANG("1677") : HotBehaviour.LANG("1035"));
			MedalNum.text = "+" + array[2];
			WMResourcesHelper.LoadTextureToRawImage(MedalImage, "Textures/ResTexture/Res96/" + dicResInfo.get_Item(int.Parse(array[1])).get_Item("img") + ".png", (Texture tex) =>
			{
				MedalImage.SetNativeSize();
			});
		}
		ShowAnimation();
		CreateTempCanvas();
		InitSkinPosModifyUI();
	}

	private void InitSkin(CardBaseModel card, WMCallBackBool closeCallBack, bool haveSkip)
	{
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
		}
		Camera uiCamera = UIRootCtrl.inst.uiCamera;
		_uiPostLayer = uiCamera.GetComponent<PostProcessLayer>();
		_uiPostLayer.enabled = true;
		_uiPostVolume = uiCamera.GetComponent<PostProcessVolume>();
		_uiPostVolume.profile = WMResources.Load<PostProcessProfile>("Scenes/MapVillage/MapVillage_Profiles/PostProcessing_Gacha_Card.asset");
		Skip.SetActive(!haveSkip);
		_closeCallBack = closeCallBack;
		_model = card;
		CardImage.transform.localScale = card.SkinInfo.PaintingScaleCk;
		ExchangeRewardsStartPos = ExchangeRewards.transform.localPosition;
		ExchangeRewards.transform.DOLocalMoveX(ExchangeRewards.transform.localPosition.x + 388f, 0f);
		New.SetActive(value: false);
		WMResourcesHelper.LoadTextureToRawImage(CardImage, RawImageLoader.Card + "/" + card.CardId + "/" + card.SkinInfo.PaintingBasic + ".png", (Texture tex) =>
		{
			CardImage.SetNativeSize();
			CardImage.transform.localScale = card.SkinInfo.PaintingScaleCk;
			CardImage.GetComponent<RectTransform>().anchoredPosition = card.SkinInfo.PaintingPosCk;
		});
		WMResourcesHelper.LoadTextureToRawImage(Nation, "Textures/CommonResGetCard/ui-bk-sltb-" + card.Country + ".png", (Texture texture) =>
		{
			Nation.SetNativeSize();
		});
		WMResourcesHelper.LoadSpriteToImage(Temp, "SoldierType", "soldier_type_v5_" + (int)card.ArmySoldier);
		Temp.SetNativeSize();
		Name.text = card.NumberNormal;
		Basic.text = card.EliteStaticInfo.NumberBasic;
		FontAreaChanges(Name);
		FontAreaChanges(Basic);
		_starCount = card.Stars;
		WMResourcesHelper.LoadSpriteToImage(StarBase, "CommonResGet", "card_star_" + _starCount);
		StarBase.SetNativeSize();
		Dictionary<string, string> voiceDetailBySkinId = CardVoiceManger.GetVoiceDetailBySkinId(14, card.CardId);
		string text = voiceDetailBySkinId.get_Item("voice_desc");
		Talk.text = text;
		if (Talk.text.Contains(" "))
		{
			Talk.text = Talk.text.Replace(" ", Non_breaking_space);
		}
		if (Talk.preferredWidth > Talk.rectTransform.rect.size.x)
		{
			Talk.alignment = TextAnchor.UpperLeft;
		}
		else
		{
			Talk.alignment = TextAnchor.UpperCenter;
		}
		GameAudioManger.Inst.PlayVoice(card.CardId, "14", null, card.SkinId);
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicBadgeExchangeStarsGetConfig = LogicCache.DicBadgeExchangeStarsGetConfig;
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicResInfo = LogicCache.DicResInfo;
		ShowAnimation();
		CreateTempCanvas();
		InitSkinPosModifyUI();
	}

	private void CreateTempCanvas()
	{
		_tempCanvasGO = new GameObject("DontNeedPostprocess_Gacha");
		Transform tempCanvasGo = _tempCanvasGO.transform;
		tempCanvasGo.parent = UIRootCtrl.inst.transform;
		GameObject gameObject = new GameObject("copyCanvas");
		_copyCanvas = gameObject.AddComponent<Canvas>();
		Canvas defaultCanvas = UIRootCtrl.inst.defaultCanvas;
		_copyCanvas.transform.SetParent(tempCanvasGo);
		_copyCanvas.planeDistance = defaultCanvas.planeDistance;
		_copyCanvas.renderMode = RenderMode.ScreenSpaceCamera;
		_copyCanvas.worldCamera = UIRootCtrl.inst.uiCamera;
		_copyCanvas.sortingLayerName = "GachaEffect";
		CanvasScaler canvasScaler = gameObject.AddComponent<CanvasScaler>();
		CanvasScaler component = defaultCanvas.GetComponent<CanvasScaler>();
		canvasScaler.uiScaleMode = component.uiScaleMode;
		canvasScaler.referenceResolution = component.referenceResolution;
		canvasScaler.screenMatchMode = component.screenMatchMode;
		canvasScaler.matchWidthOrHeight = component.matchWidthOrHeight;
		canvasScaler.dynamicPixelsPerUnit = component.dynamicPixelsPerUnit;
		gameObject.AddComponent<GraphicRaycaster>();
		WMTimer.WaitForSeveralFrame(1, () =>
		{
			Common.SetParent(DontNeedPostProcess.transform, _copyCanvas.transform);
			SetUIAdaptation();
			Common.ChangeLayer(tempCanvasGo, LayerDefine.LayerUI);
		});
	}

	private void SetUIAdaptation()
	{
		float num = float.Parse(Cookie.GetPublic("UIAdaptation", "0"));
		RectTransform rectTransform = DontNeedPostProcess.transform as RectTransform;
		rectTransform.offsetMin = new Vector2(num * 100f, 0f);
		rectTransform.offsetMax = new Vector2((0f - num) * 100f, 0f);
	}

	private void ShowAnimation()
	{
		LoadAndShowEffect02();
		float delay = ((!_isNew) ? NoNewCardMaskShowTime : NewCardMaskShowTime);
		bool flag = true;
		if (_model.Stars > 3)
		{
			flag = false;
		}
		Skip.gameObject.SetActive(flag);
		CardMask.gameObject.SetActive(flag);
		if (!flag)
		{
			WMTimer.Delay(delay, () =>
			{
				Skip.gameObject.SetActive(value: true);
				CardMask.gameObject.SetActive(value: true);
			});
		}
		_sqcard = DOTween.Sequence();
		_sqcard.AppendInterval(ShowNameGap);
		_sqcard.AppendCallback(() =>
		{
		});
		_sqcard.AppendInterval(FirstStarGap);
		_sqcard.AppendCallback(() =>
		{
			ExchangeRewards.transform.DOLocalMove(ExchangeRewardsStartPos, ExchangeRewardsMoveTime);
			for (int i = 0; i < _starCount; i++)
			{
				LoadEffect("Effect/UIEffect/ChouKa/xingxing", StarsParent);
			}
			StarsParent.gameObject.GetHotComponent<ItemWaitLayoutGroup>().RefreshItemPos();
		});
	}

	private void LoadAndShowEffect02()
	{
		if (_starCount == 5)
		{
			LoadEffect("Effect/UIEffect/ChouKa/UIeffect_CommonResCardGet", Effect02.transform);
			GameAudioManger.Inst.PlayAudioByName("g_card_show_5star_Play");
		}
		else if (_starCount == 4)
		{
			LoadEffect("Effect/UIEffect/ChouKa/UIeffect_CommonResCardGet_SR", Effect02.transform);
		}
	}

	private void LoadEffect(string path, Transform parent)
	{
		GameObject gameObject = Resources.Load<GameObject>(path);
		if (gameObject == null)
		{
			Debug.LogError("没有找到此预置：" + path);
			return;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
		GameObject gameObject3 = gameObject2.FindChild("Card_effect");
		if (gameObject3 != null)
		{
			RawImage CardRawImage = gameObject3.GetComponent<RawImage>();
			CardRawImage.transform.localScale = _model.SkinInfo.PaintingScaleCk;
			CardRawImage.GetComponent<RectTransform>().anchoredPosition = _model.SkinInfo.PaintingPosCk;
			WMResourcesHelper.LoadTextureToRawImage(CardRawImage, RawImageLoader.Card + "/" + _model.CardId + "/" + _model.SkinInfo.PaintingBasic + ".png", (Texture tex) =>
			{
				CardRawImage.SetNativeSize();
			});
		}
		RectTransform component = gameObject2.GetComponent<RectTransform>();
		gameObject2.name = gameObject2.name.Replace("(Clone)", string.Empty);
		gameObject2.transform.SetParent(parent);
		component.localPosition = Vector3.zero;
		component.localScale = Vector3.one;
		component.transform.localRotation = Quaternion.Euler(Vector3.zero);
	}

	private void FontAreaChanges(Text text)
	{
		RectTransform component = text.GetComponent<RectTransform>();
		Vector2 size = component.rect.size;
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, text.preferredWidth);
	}

	public void OnClickCardsContinue()
	{
		if (!_forbidClickContinueAndSkip)
		{
			_isSkip = false;
			Clear();
		}
	}

	public void OnClickCardsSkip()
	{
		if (!_forbidClickContinueAndSkip)
		{
			_isSkip = true;
			Clear();
		}
	}

	private void Clear()
	{
		Skip.gameObject.SetActive(value: false);
		_sqcard.Kill();
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		HotBehaviour.Destroy(gameObject);
		HotBehaviour.Destroy(_tempCanvasGO);
		if (_uiPostLayer != null)
		{
			_uiPostLayer.enabled = false;
		}
		if (_uiPostVolume != null)
		{
			_uiPostVolume.profile = null;
		}
		_closeCallBack(_isSkip);
	}

	private void OnDestroy()
	{
	}

	private void InitSkinPosModifyUI()
	{
		if (TestSettingBase.isOpen)
		{
			btnSkinPosModify.SetActive(value: true);
			cardIdInput.text = _model.CardId.ToString();
			skinIdInput.text = _model.SkinId.ToString();
			cardIdInput.onEndEdit.AddListener((string val) =>
			{
				CardBaseModel model = new CardBaseModel().InitStaticModel(int.Parse(cardIdInput.text), 0, 1, int.Parse(skinIdInput.text));
				Refresh(model);
			});
			skinIdInput.onEndEdit.AddListener((string val) =>
			{
				CardBaseModel model = new CardBaseModel().InitStaticModel(int.Parse(cardIdInput.text), 0, 1, int.Parse(skinIdInput.text));
				Refresh(model);
			});
		}
	}

	private void RefreshSkinPosModifyUI()
	{
		cardIdInput.text = _model.CardId.ToString();
		skinIdInput.text = _model.SkinId.ToString();
	}

	public void OnClickModifyArmorPos()
	{
		if (_noArmor)
		{
			AlertManager.ShowMini("没有机甲立绘：" + GetArmorPaintPath(_model));
			return;
		}
		string key = TestSettingBase.GetKey(_model.CardId, _model.SkinId);
		string posKeyStr = "painting_pos_ck";
		string scaleKeyStr = "painting_scale_ck";
		RectTransform component = CardImage.GetComponent<RectTransform>();
		if (GameCtrl.IsTestModel())
		{
			TestSettingBase testSettingBase = Activator.CreateInstance(Type.GetType("SkinPosAndScaleModify")) as TestSettingBase;
			testSettingBase.Show(DontNeedPostProcess.transform, component, component, key, posKeyStr, scaleKeyStr);
		}
	}

	public void OnClickModifyRolePos()
	{
		if (_noFG)
		{
			AlertManager.ShowMini("没有副官立绘：" + GetFGPaintPath(_model));
			return;
		}
		string key = TestSettingBase.GetKey(_model.CardId, _model.SkinId);
		string posKeyStr = "painting_pos_ckfg";
		string scaleKeyStr = "painting_scale_ckfg";
		RectTransform component = CardPosImage.GetComponent<RectTransform>();
		if (GameCtrl.IsTestModel())
		{
			TestSettingBase testSettingBase = Activator.CreateInstance(Type.GetType("SkinPosAndScaleModify")) as TestSettingBase;
			testSettingBase.Show(DontNeedPostProcess.transform, component, component, key, posKeyStr, scaleKeyStr);
		}
	}

	public void OnClickNext()
	{
		OnClickToRefreshModel(next: true);
	}

	public void OnClickPrev()
	{
		OnClickToRefreshModel(next: false);
	}

	private void OnClickToRefreshModel(bool next)
	{
		string text = "-1";
		if (next)
		{
			if (GameCtrl.IsTestModel())
			{
				TestSettingBase testSettingBase = Activator.CreateInstance(Type.GetType("SkinPosAndScaleModify")) as TestSettingBase;
				text = testSettingBase.OnClickNext(_model.CardId, _model.SkinId);
			}
		}
		else if (GameCtrl.IsTestModel())
		{
			TestSettingBase testSettingBase2 = Activator.CreateInstance(Type.GetType("SkinPosAndScaleModify")) as TestSettingBase;
			text = testSettingBase2.OnClickPrev(_model.CardId, _model.SkinId);
		}
		if (text != "-1")
		{
			TestSettingBase.GetCardIdAndSkinId(text, out var cardId, out var skinId);
			CardBaseModel model = new CardBaseModel().InitStaticModel(cardId, 0, 1, skinId);
			Refresh(model);
			RefreshSkinPosModifyUI();
		}
	}

	private void Refresh(CardBaseModel model)
	{
		_model = model;
		string armorPaintPath = GetArmorPaintPath(model);
		object obj = WMResources.Load(armorPaintPath);
		_noArmor = obj == null;
		if (_noArmor)
		{
			Debug.LogError("机甲立绘不存在：" + armorPaintPath);
			CardImage.texture = null;
			CardImage.gameObject.SetActive(value: false);
			btnModifyArmor.text = "没有机甲";
		}
		else
		{
			WMResourcesHelper.LoadTextureToRawImage(CardImage, armorPaintPath, (Texture tex) =>
			{
				CardImage.SetNativeSize();
				CardImage.GetComponent<RectTransform>().anchoredPosition = model.SkinInfo.PaintingPosCk;
				CardImage.transform.localScale = model.SkinInfo.PaintingScaleCk;
			});
			btnModifyArmor.text = "机甲对位";
		}
		string fGPaintPath = GetFGPaintPath(model);
		object obj2 = WMResources.Load(fGPaintPath);
		_noFG = obj2 == null;
		if (_noFG)
		{
			Debug.LogError("副官立绘不存在：" + fGPaintPath);
			CardPosImage.texture = null;
			CardPosImage.gameObject.SetActive(value: false);
			btnModifyFG.text = "没有副官";
		}
		else
		{
			WMResourcesHelper.LoadTextureToRawImage(CardPosImage, fGPaintPath, (Texture tex) =>
			{
				CardPosImage.SetNativeSize();
				CardPosImage.transform.localPosition = model.SkinInfo.PaintingPosCkFG;
				CardPosImage.transform.localScale = model.SkinInfo.PaintingScaleCkFG;
			});
			btnModifyFG.text = "副官对位";
		}
		Name.text = model.NumberNormal;
		Basic.text = model.EliteStaticInfo.NumberBasic;
	}

	private string GetArmorPaintPath(CardBaseModel model)
	{
		return RawImageLoader.Card + "/" + model.CardId + "/" + model.SkinInfo.PaintingBasic + ".png";
	}

	private string GetFGPaintPath(CardBaseModel model)
	{
		return RawImageLoader.CardPaint + "/" + model.CardId + "/" + model.SkinInfo.PaintingNormal + ".png";
	}

	public void OnClickForbid()
	{
		_forbidClickContinueAndSkip = !_forbidClickContinueAndSkip;
		btnForbidText.text = ((!_forbidClickContinueAndSkip) ? "点击禁用" : "点击启用");
	}
}
