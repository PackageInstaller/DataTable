using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainScene : WMBaseScene
{
	public GameObject BgAnthor;

	public RawImage CardPainting;

	public RectTransform Hero;

	public Text TimeTxt;

	public Image PowerImage;

	public GameObject UIPanel;

	public GameObject PlayerInfoAnchor;

	public Text GlbCountTxt;

	public Text XydCountTxt;

	public Text FwzCountTxt;

	public GameObject TestBtn;

	public GameObject LayerPanelAnthor;

	public Transform LayerMove;

	public GameObject[] LayerList;

	public Image[] LayerImages;

	public Image[] LayerImagesWK;

	public GameObject LayerMask;

	public GameObject ClickMask;

	public GameObject Voice;

	public CanvasGroup VoiceCanvasGroup;

	public TextMeshProUGUI VoiceText;

	public GameObject GeneralNoticeMainSceneBtnAnthor;

	public GameObject ActivityAchor;

	public GameObject FirstFloorRedPoint;

	public GameObject SecondFloorRedPoint;

	public GameObject NewBgRedPoint;

	public GameObject NoticeTaskBuyAnchor;

	public GameObject HideUIMask;

	private int _nowLayer;

	private Coroutine _tick;

	private GotoType _gotoType;

	private string _gotoParam;

	private Color _hideColor;

	private CardBaseModel _nowBoardCardModel;

	private NoticeTaskBuyMainSceneItemCtrl _noticeTaskBuyMainSceneItemCtrl;

	private GeneralNoticeMainSceneBtnCtrl _generalNoticeMainSceneBtnCtrl;

	private ActivityMainSceneItemCtrl _activityMainSceneItemCtrl;

	private bool _isOpenAdvTime;

	private long _advCloseTime;

	private Tweener _voiceHideAnimation;

	private WMUIAnimation _voiceShowAnimation;

	private bool _enterGameTipFinish;

	private int _waitTalkTime;

	private bool _isShowVoice = true;

	private List<int> _numberList = new List<int>();

	public GameObject FPSShield;

	public MainSceneBgCtrl mainSceneBgCtrl { get; private set; }

	public FirstLayerPanelCtrl firstLayerPanelCtrl { get; private set; }

	public SecondLayerPanelCtrl secondLayerPanelCtrl { get; private set; }

	private void Awake()
	{
		InitPrafeb();
		ClickMask.SetActive(value: true);
		_nowBoardCardModel = CardManager.Inst.GetCardByCardId(LocalPlayer.inst.model.mainSceneCardId);
		TestBtn.SetActive(GameCtrl.IsTestModel());
		LayerMove.gameObject.SetActive(value: true);
		LayerMove.localPosition = new Vector2(LayerMove.localPosition.x, LayerList[int.Parse(Cookie.GetPrivate("Layer", "1")) - 1].transform.localPosition.y);
		ColorUtility.TryParseHtmlString("#87857f", out _hideColor);
		string text = Cookie.GetPrivate("Layer", "1");
		if (text == "1")
		{
			OnClickFirst();
		}
		else if (text == "2")
		{
			OnClickSecond();
		}
		RedPoint.Show(FirstFloorRedPoint.transform);
		FirstFloorRedPoint.SetActive(value: false);
		RedPoint.Show(SecondFloorRedPoint.transform);
		SecondFloorRedPoint.SetActive(value: false);
		RedPoint.Show(NewBgRedPoint.transform);
		NewBgRedPoint.SetActive(value: false);
		RollNotice.GetInstance(transform).Show();
		InitVoiceAnim();
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
			VoiceText.lineSpacing = -30f;
			VoiceText.characterSpacing = 1.2f;
		}
		else
		{
			VoiceText.lineSpacing = -11.3f;
			VoiceText.characterSpacing = 1.8f;
		}
	}

	public void GetEnterDataFromServer()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("productId", (object)Startup.buildConfig.productId);
		RpcClient.inst.Rpc("main.logic_main_scene.on_enterMainScene", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			int num = int.Parse(dictionary2.get_Item("backgroundRedPoint").ToString());
			NewBgRedPoint.SetActive(num > 0);
			_generalNoticeMainSceneBtnCtrl.Refresh(dictionary2);
			_activityMainSceneItemCtrl.Refresh(dictionary2);
			_noticeTaskBuyMainSceneItemCtrl.Refresh(dictionary2);
			firstLayerPanelCtrl?.Refresh(dictionary2);
			secondLayerPanelCtrl?.Refresh(dictionary2);
			_isOpenAdvTime = false;
			if (dictionary2.ContainsKey("adv_month_end_time") && long.Parse(dictionary2.get_Item("adv_month_end_time").ToString()) > RpcClient.inst.ServerTime)
			{
				LocalPlayer.inst.model.RefreshAdvMonthInfo(rst);
				_isOpenAdvTime = true;
				_advCloseTime = long.Parse(dictionary2.get_Item("adv_month_end_time").ToString());
			}
		}, (string err) =>
		{
			firstLayerPanelCtrl?.ActivityNotice.ShowNoRpc();
			Debug.LogError("MainScene get data error: " + err);
		});
	}

	private void Start()
	{
		CardBoardSceneCtrl.RefreshClickRolePainting(_nowBoardCardModel.CardId, _nowBoardCardModel.SkinId, LocalPlayer.inst.model.mainSceneCardArmoured, LocalPlayer.inst.model.mainSceneCardActive, CardPainting, Hero);
		if (_tick == null)
		{
			_tick = StartCoroutine(Tick());
		}
		if (_gotoType == GotoType.Painting)
		{
			WMTimer.WaitForSeveralFrame(1, () =>
			{
				OnClickPainting();
			});
			_gotoType = GotoType.None;
			sceneData.objParam = null;
		}
		else if (_gotoType == GotoType.DrawCard)
		{
			string[] array = _gotoParam.Split('|');
			int num = int.Parse(array[0]);
			WMSceneManager.inst.Forward(Scenes.DrawCardScene, num);
			_gotoType = GotoType.None;
			_gotoParam = null;
			sceneData.objParam = null;
		}
		StartCoroutine(CheckNeedShowUnlockFeature());
		GameAudioManger.Inst.PlayBGM();
		if (LoginHelper.IsGoogle() && WMUtilPlatform.OSPlatform == WMOSPlatform.ANDROID)
		{
			IAPHelper.Instance.InitShowPurchases(LogicUtils.OnPurchasesRecordGet);
			LogicUtils.GetPurchaseToken();
		}
	}

	private void InitVoiceAnim()
	{
		WMUIAnimation[] components = Voice.GetComponents<WMUIAnimation>();
		for (int i = 0; i < components.Length; i++)
		{
			if (components[i].PlayType == WMUIAnimation.AnimationPlayType.AutoPlay)
			{
				_voiceShowAnimation = components[i];
			}
		}
	}

	private void SetVoiceState(bool show, string desc = "")
	{
		if (!show)
		{
			_voiceHideAnimation = VoiceCanvasGroup.DOFade(0f, 0.8f);
			return;
		}
		_waitTalkTime = 0;
		VoiceText.text = "<line-height=100%>" + desc;
		FontAreaChanges(VoiceText);
		VoiceCanvasGroup.alpha = 1f;
		if (_voiceHideAnimation != null)
		{
			_voiceHideAnimation.Kill();
		}
		if (_voiceShowAnimation != null)
		{
			_voiceShowAnimation.PlayAnimation();
		}
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		EnterGameTipDialogManager enterGameTipDialogManager = new EnterGameTipDialogManager();
		_enterGameTipFinish = false;
		enterGameTipDialogManager.Init((bool needPlayVoice) =>
		{
			_enterGameTipFinish = true;
			ClickMask.SetActive(value: false);
			DisplayVoiceAndText(needJudgeLastScene: true, needPlayVoice);
			GetEnterDataFromServer();
		});
		if (sceneData.objParam == null)
		{
			return;
		}
		string text = sceneData.objParam.ToString();
		string[] array = text.Split(';');
		if (int.TryParse(array[0], out var result))
		{
			_gotoType = (GotoType)result;
			if (array.Length > 1 && !string.IsNullOrEmpty(array[1]))
			{
				_gotoParam = array[1];
			}
		}
	}

	private void DisplayVoiceAndText(bool needJudgeLastScene = false, bool needPlayVoice = true)
	{
		if (needJudgeLastScene)
		{
			string lastCmd = sceneData.lastCmd;
			if (!(lastCmd != Scenes.CardBookScene) || !(lastCmd != Scenes.CardFileSelectScene) || !(lastCmd != Scenes.ChapterScene) || !(lastCmd != Scenes.BeginnerGuideScene) || !(lastCmd != Scenes.LoginScene))
			{
				DisplayVoiceAndTextV2(needPlayVoice);
			}
		}
		else
		{
			DisplayVoiceAndTextV2(needPlayVoice);
		}
	}

	private void DisplayVoiceAndTextV2(bool needPlayVoice, int voiceNumber = 4)
	{
		if (needPlayVoice)
		{
			GameAudioManger.Inst.PlayVoice(LocalPlayer.inst.model.mainSceneCardId, voiceNumber.ToString(), null, _nowBoardCardModel.SkinId);
		}
		Dictionary<string, string> voiceDetailBySkinId = CardVoiceManger.GetVoiceDetailBySkinId(voiceNumber, _nowBoardCardModel.CardId, "main");
		_isShowVoice = true;
		SetVoiceState(_isShowVoice, voiceDetailBySkinId.get_Item("voice_desc"));
	}

	private IEnumerator Tick()
	{
		while (true)
		{
			DateTime dateTime = DateTime.Now.ToLocalTime();
			TimeTxt.text = dateTime.ToString("yyyy/MM/dd HH:mm").Replace("/", ".");
			float batteryLevel = SystemInfo.batteryLevel;
			if (batteryLevel == -1f)
			{
				PowerImage.fillAmount = 1f;
			}
			else
			{
				PowerImage.fillAmount = batteryLevel;
			}
			float whitMaxTime = float.Parse(Cookie.GetPublic("MainSceneVoiceTime"));
			if (_isShowVoice)
			{
				_waitTalkTime++;
				if ((float)_waitTalkTime > whitMaxTime)
				{
					_waitTalkTime = 0;
					_isShowVoice = false;
					SetVoiceState(_isShowVoice, string.Empty);
				}
			}
			if (_isOpenAdvTime)
			{
				int num = (int)(_advCloseTime - RpcClient.inst.ServerTime);
				if (num < 0)
				{
					_isOpenAdvTime = false;
					GetEnterDataFromServer();
				}
			}
			yield return new WaitForSeconds(1f);
		}
	}

	private void OnEnable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged += ChangeRes;
			ResourceModel resById = resourceContainer.GetResById(4001);
			ResourceModel resById2 = resourceContainer.GetResById(4002);
			ResourceModel resById3 = resourceContainer.GetResById(4003);
			GlbCountTxt.text = LogicUtils.ConvertResNumToString(resById.r_num);
			XydCountTxt.text = LogicUtils.ConvertResNumToString(resById2.r_num);
			FwzCountTxt.text = LogicUtils.ConvertResNumToString(resById3.r_num);
		}
		PlayerDataContainer playerDataContainer = ClientCache.GetPlayerDataContainer();
		if (playerDataContainer != null)
		{
			playerDataContainer.OnFWZNumGhanged += OnFWZNumGhanged;
		}
	}

	private void OnDisable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged -= ChangeRes;
		}
		PlayerDataContainer playerDataContainer = ClientCache.GetPlayerDataContainer();
		if (playerDataContainer != null)
		{
			playerDataContainer.OnFWZNumGhanged -= OnFWZNumGhanged;
		}
	}

	private void ChangeRes(ResourceModel resModel)
	{
		if (resModel.r_id == 4001)
		{
			GlbCountTxt.text = LogicUtils.ConvertResNumToString(resModel.r_num);
		}
		else if (resModel.r_id == 4002)
		{
			XydCountTxt.text = LogicUtils.ConvertResNumToString(resModel.r_num);
		}
	}

	private void OnFWZNumGhanged()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		ResourceModel resById = resourceContainer.GetResById(4003);
		FwzCountTxt.text = LogicUtils.ConvertResNumToString(resById.r_num);
	}

	public void OnClickCoins()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("148"));
	}

	public void OnClickFWZFrom()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(4003, FwzCountTxt.transform.parent.position);
	}

	public void OnClickFWZAdd()
	{
		GotoManager.CheckGotoCondition(GotoType.Shop, "1", null);
	}

	public void OnClickGLBFrom()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(4001, GlbCountTxt.transform.parent.position);
	}

	public void OnClickXYDFrom()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(4002, XydCountTxt.transform.parent.position);
	}

	public void OnClickXYDAdd()
	{
		FWZToXYDPanelCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show();
	}

	public void OnClickDDL()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		StorageResInfoDialogCtrl.GetDialog().Show(4002, isJump: true);
	}

	public void OnClickLMB()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		StorageResInfoDialogCtrl.GetDialog().Show(4001, isJump: true);
	}

	public void OnClickSide()
	{
		AlertManager.ShowMini(WMClientLanguage.GetString("Key148"));
	}

	public void CheckGotoDrawCardScene(string name)
	{
		OnClickDrawCardScene(int.Parse(name));
	}

	public void JumpScence(string param, int type)
	{
		GotoManager.CheckGotoCondition((GotoType)type, param, (bool back) =>
		{
			AlertManager.ShowMini(HotBehaviour.LANG("432"));
		});
	}

	public void OnClickDrawCardScene(int sceneType)
	{
		ClickToDrawCardScene(sceneType);
	}

	public void OnClickMove()
	{
		ClickToDrawCardScene(DrawCardHelper.GetDefaultScene());
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_transfer);
	}

	private void ClickToDrawCardScene(int sceneType)
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.DrawCard, showTips: true))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.DrawCardScene, sceneType);
		}
	}

	public void OnClickTest()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		if (GameCtrl.IsTestModel())
		{
			TestSettingBase testSettingBase = Activator.CreateInstance(Type.GetType("TestSettingBoxCtrl")) as TestSettingBase;
			testSettingBase.Show(() =>
			{
				ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
				ResourceModel resById = resourceContainer.GetResById(4001);
				GlbCountTxt.text = LogicUtils.ConvertResNumToString(resById.r_num);
			});
		}
	}

	public void OnClickHero()
	{
		_numberList.Clear();
		int num = 0;
		System.Random random = new System.Random();
		if (_nowBoardCardModel.Elite == 0)
		{
			_numberList.Add(5);
			_numberList.Add(6);
			_numberList.Add(7);
		}
		else if (_nowBoardCardModel.Elite == 1)
		{
			_numberList.Add(5);
			_numberList.Add(6);
			_numberList.Add(7);
			_numberList.Add(8);
		}
		else if (_nowBoardCardModel.Elite == 2)
		{
			_numberList.Add(5);
			_numberList.Add(6);
			_numberList.Add(7);
			_numberList.Add(8);
			_numberList.Add(9);
		}
		else if (_nowBoardCardModel.Elite == 3)
		{
			_numberList.Add(5);
			_numberList.Add(6);
			_numberList.Add(7);
			_numberList.Add(8);
			_numberList.Add(9);
			_numberList.Add(10);
		}
		if (_nowBoardCardModel.FitInfo.Level >= 30 && _nowBoardCardModel.FitInfo.Level < 60)
		{
			_numberList.Add(11);
		}
		else if (_nowBoardCardModel.FitInfo.Level >= 60 && _nowBoardCardModel.FitInfo.Level < 100)
		{
			_numberList.Add(11);
			_numberList.Add(12);
		}
		else if (_nowBoardCardModel.FitInfo.Level == 100)
		{
			_numberList.Add(11);
			_numberList.Add(12);
			_numberList.Add(13);
		}
		int num2 = 0;
		Dictionary<string, string> voiceDetailBySkinId;
		do
		{
			num = random.Next(0, _numberList.Count);
			voiceDetailBySkinId = CardVoiceManger.GetVoiceDetailBySkinId(_numberList.get_Item(num), _nowBoardCardModel.CardId, "main");
			if (voiceDetailBySkinId.get_Item("voice_desc") != "-")
			{
				break;
			}
			num2++;
		}
		while (num2 <= 5);
		GameAudioManger.Inst.PlayVoice(_nowBoardCardModel.CardId, _numberList.get_Item(num).ToString(), null, _nowBoardCardModel.SkinId);
		_isShowVoice = true;
		SetVoiceState(_isShowVoice, voiceDetailBySkinId.get_Item("voice_desc"));
	}

	private void ChangeBG(int layerNumber)
	{
		if (_nowLayer != layerNumber)
		{
			int num = int.Parse(Cookie.GetPrivate("Layer", "1"));
			if (num != layerNumber)
			{
				LayerImages[num - 1].color = _hideColor;
				LayerImagesWK[num - 1].color = _hideColor;
			}
			Cookie.SetPrivate("Layer", layerNumber.ToString());
			LayerMove.gameObject.SetActive(value: true);
			LayerMove.DOLocalMoveY(LayerList[layerNumber - 1].transform.localPosition.y, 0.2f);
			LayerImages[layerNumber - 1].color = Color.white;
			LayerImagesWK[layerNumber - 1].color = Color.white;
			Animator component = LayerImages[layerNumber - 1].transform.parent.gameObject.GetComponent<Animator>();
			component.enabled = true;
			component.Play("MainScene_LayerBtn", 0, 0f);
			Layerchange(layerNumber);
			_nowLayer = layerNumber;
		}
	}

	public void OnClickFirst()
	{
		ChangeBG(1);
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.MainSceneBattleBtn);
	}

	public void OnClickSecond()
	{
		ChangeBG(2);
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.MainSceneArmyBtn);
	}

	public void OnClickThird()
	{
		ChangeBG(3);
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.MainSceneInfrastructureBtn);
	}

	public void Layerchange(int layer)
	{
		switch (layer)
		{
		case 1:
			LayerMask.SetActive(value: true);
			WMUIAnimationUtil.GetInstance().PlaySceneHideAnimation(secondLayerPanelCtrl.gameObject, () =>
			{
				LayerMask.SetActive(value: false);
				secondLayerPanelCtrl.gameObject.SetActive(value: false);
				firstLayerPanelCtrl.gameObject.SetActive(value: true);
			});
			break;
		case 2:
			LayerMask.SetActive(value: true);
			WMUIAnimationUtil.GetInstance().PlaySceneHideAnimation(firstLayerPanelCtrl.gameObject, () =>
			{
				LayerMask.SetActive(value: false);
				secondLayerPanelCtrl.gameObject.SetActive(value: true);
				firstLayerPanelCtrl.gameObject.SetActive(value: false);
			});
			break;
		}
	}

	public int GetNowLayer()
	{
		return _nowLayer;
	}

	private void FontAreaChanges(TextMeshProUGUI text)
	{
		RectTransform component = text.GetComponent<RectTransform>();
		if (text.preferredWidth < 650f)
		{
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, text.preferredWidth);
		}
		else
		{
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 650f);
		}
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight);
		FatherAreaChanges(text);
	}

	private void FatherAreaChanges(TextMeshProUGUI text)
	{
		RectTransform component = text.transform.parent.GetComponent<RectTransform>();
		if (text.preferredWidth < 650f)
		{
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, text.preferredWidth + 100f);
		}
		else
		{
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 750f);
		}
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight + 85f);
	}

	public void OnClickPainting()
	{
		if (FeatureUnlockManager.FeatureLocked(FeatureType.CardPainting, showTips: true))
		{
			return;
		}
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		ClickMask.SetActive(value: true);
		WMUIAnimationUtil.GetInstance().PlaySceneHideAnimation(UIPanel, () =>
		{
			CardBoardSceneCtrl.Show(ChooseLayer.Role, _nowBoardCardModel.CardId, () =>
			{
				WMUIAnimationUtil.GetInstance().PlaySceneShowAnimation(UIPanel);
				if (_nowBoardCardModel.CardId != LocalPlayer.inst.model.mainSceneCardId)
				{
					_nowBoardCardModel = CardManager.Inst.GetCardByCardId(LocalPlayer.inst.model.mainSceneCardId);
				}
				DisplayVoiceAndTextV2(needPlayVoice: true, 2);
				ClickMask.SetActive(value: false);
				CardBoardSceneCtrl.RefreshClickRolePainting(_nowBoardCardModel.CardId, _nowBoardCardModel.SkinId, LocalPlayer.inst.model.mainSceneCardArmoured, LocalPlayer.inst.model.mainSceneCardActive, CardPainting, Hero);
				mainSceneBgCtrl.ChangeBackground(LocalPlayer.inst.model.bgSelectId);
				NewBgRedPoint.SetActive(value: false);
			}, this);
			NeteaseLog.SendPlayerActionLog(LogPlayerActionType.MainSceneEnterChangePaintingBtn);
		});
	}

	public void OnClickHideUIPanel()
	{
		ClickMask.SetActive(value: true);
		WMUIAnimationUtil.GetInstance().PlaySceneHideAnimation(UIPanel, () =>
		{
			HideUIMask.SetActive(value: true);
		});
	}

	public void OnClickShowUIPanel()
	{
		HideUIMask.SetActive(value: false);
		ClickMask.SetActive(value: false);
		WMUIAnimationUtil.GetInstance().PlaySceneShowAnimation(UIPanel);
	}

	private IEnumerator CheckNeedShowUnlockFeature()
	{
		while (!_enterGameTipFinish)
		{
			yield return new WaitForSeconds(0.5f);
		}
		string willShowFeature = Cookie.GetPrivate("willShowFeature", string.Empty);
		List<FeatureType> willShowList = new List<FeatureType>();
		string[] willShowArr = willShowFeature.Split(';');
		for (int i = 0; i < willShowArr.Length; i++)
		{
			if (!string.IsNullOrEmpty(willShowArr[i]))
			{
				willShowList.Add((FeatureType)int.Parse(willShowArr[i]));
			}
		}
		Cookie.SetPrivate("willShowFeature", string.Empty);
		LocalPlayer.inst.model.RefreshHaveShowFeatrue(willShowList);
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> config = LogicCache.DicFeatureUnlockConfig;
		for (int j = 0; j < willShowList.Count; j++)
		{
			if (string.IsNullOrEmpty(config.get_Item((int)willShowList.get_Item(j)).get_Item("unlock_icon")))
			{
				willShowList.Remove(willShowList.get_Item(j));
				j--;
			}
		}
		if (willShowList.Count > 0)
		{
			FeatureUnlockManager.CheckFeatureUnlock(willShowList, () =>
			{
				if (!FeatureUnlockManager.FeatureLocked(FeatureType.BasicBuilding))
				{
					secondLayerPanelCtrl.BuildLock.SetActive(value: false);
				}
				GuideStart();
			});
		}
		else
		{
			GuideStart();
		}
	}

	private void GuideStart()
	{
		if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.CardLevelUp))
		{
			CardBookGuideScript cardBookGuideScript = new CardBookGuideScript();
			cardBookGuideScript.Start();
		}
		else if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.GoodsChapter))
		{
			GoodsChapterGuideScript goodsChapterGuideScript = new GoodsChapterGuideScript();
			goodsChapterGuideScript.Start();
		}
		else if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.BossChallengeChapter))
		{
			BossChallengeChapterGuideScript bossChallengeChapterGuideScript = new BossChallengeChapterGuideScript();
			bossChallengeChapterGuideScript.Start();
		}
	}

	public void ActiveFPS()
	{
		FPSText.inst.gameObject.SetActive(!FPSText.inst.gameObject.activeSelf);
	}

	public override void OnSceneWillLeave(CallBackBool allow)
	{
		base.OnSceneWillLeave(allow);
		ClickMask.SetActive(value: true);
	}

	public override void OnSceneWillDestroy()
	{
		base.OnSceneWillDestroy();
		ClickMask.SetActive(value: false);
	}

	private void InitPrafeb()
	{
		if (mainSceneBgCtrl == null)
		{
			mainSceneBgCtrl = MainSceneBgCtrl.Show(BgAnthor.transform);
			mainSceneBgCtrl.Init();
		}
		PlayerInfoMainSceneCtrl playerInfoMainSceneCtrl = PlayerInfoMainSceneCtrl.Show(PlayerInfoAnchor.transform);
		playerInfoMainSceneCtrl.Init();
		if (_generalNoticeMainSceneBtnCtrl == null)
		{
			_generalNoticeMainSceneBtnCtrl = GeneralNoticeMainSceneBtnCtrl.Show(GeneralNoticeMainSceneBtnAnthor.transform);
			_generalNoticeMainSceneBtnCtrl.Init(this);
		}
		if (_activityMainSceneItemCtrl == null)
		{
			_activityMainSceneItemCtrl = ActivityMainSceneItemCtrl.Show(ActivityAchor.transform);
			_activityMainSceneItemCtrl.Init();
		}
		if (_noticeTaskBuyMainSceneItemCtrl == null)
		{
			_noticeTaskBuyMainSceneItemCtrl = NoticeTaskBuyMainSceneItemCtrl.Show(NoticeTaskBuyAnchor.transform);
			_noticeTaskBuyMainSceneItemCtrl.Init(this);
		}
		if (firstLayerPanelCtrl == null)
		{
			firstLayerPanelCtrl = FirstLayerPanelCtrl.Show(LayerPanelAnthor.transform);
			firstLayerPanelCtrl.Init(this);
		}
		if (secondLayerPanelCtrl == null)
		{
			secondLayerPanelCtrl = SecondLayerPanelCtrl.Show(LayerPanelAnthor.transform);
			secondLayerPanelCtrl.Init(this);
		}
		secondLayerPanelCtrl.gameObject.SetActive(value: false);
		firstLayerPanelCtrl.gameObject.SetActive(value: false);
	}
}
