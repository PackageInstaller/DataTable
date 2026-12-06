using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InfrasMainScenceCtrl : WMBaseScene
{
	protected static InfrasMainScenceCtrl _inst;

	public GameObject Bg;

	public CanvasGroup EnterMask;

	public CanvasGroup ShowInfoPanel;

	public CanvasGroup MoveInfoPanel;

	public RectTransform LeftTopPos;

	public Text Power;

	public Text Oil;

	public Text MaterialNum;

	public Text WardCardNum;

	public FunctionPanelCtrl FunctionPanel;

	public PlatformInfoPlanelCtrl PlatformInfoPlanel;

	public GameObject GetAllBtn;

	public GameObject OnlySeeDeck;

	public GameObject GetQiHeDuBtn;

	public GameObject LeveUpBtn;

	public InfrasLevelUpPanelCtrl LevelUpPanel;

	public GameObject ChangeTimeBtn;

	public GameObject RedPos;

	public GameObject EnterPanelObj;

	public GameObject AddFitTip;

	private InfrasUIState _uiState;

	private bool _isOnlySeeDeck;

	private List<PlatformMainSceneEnterBtnCtrl> _enterBtnList = new List<PlatformMainSceneEnterBtnCtrl>();

	private List<PlatformType> _enterBtnOrder = new List<PlatformType>
	{
		PlatformType.Control,
		PlatformType.Power,
		PlatformType.Mining,
		PlatformType.Refinery,
		PlatformType.Transport,
		PlatformType.Dormitory
	};

	private Vector2 _leftTopOutPos = new Vector2(0f, -189f);

	private Vector2 _leftTopInPos = new Vector2(0f, 3f);

	private UIItemPoolComponent<InfrasUnitTalkTipCtrl> _talkTipPool;

	private Dictionary<int, InfrasUnitTalkTipCtrl> _talkDic = new Dictionary<int, InfrasUnitTalkTipCtrl>();

	private float _delayPlay = 0.5f;

	private bool _isReturn;

	private int _allCardCount = -1;

	private Coroutine _asynPowerAddCoroutine;

	private int _lastRestVoiceCardId = -1;

	public static InfrasMainScenceCtrl inst
	{
		[CompilerGenerated]
		get
		{
			return _inst;
		}
	}

	public ConstructScenceCtrl SceneCtrl { get; private set; }

	public DutySelectPanelCtrl dutySelectPanelCtrl { get; set; }

	private void Awake()
	{
		_talkTipPool = new UIItemPoolComponent<InfrasUnitTalkTipCtrl>();
		_talkTipPool.Init(CreateAchievement, HideAchievement);
		_talkDic.Clear();
	}

	private void OnDestroy()
	{
		_talkTipPool.Clear();
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		_inst = this;
		WMResources.ClearCache(unloadUnusedAssets: true);
		EnterMask.alpha = 1f;
		EnterMask.gameObject.SetActive(value: true);
		PlayMusic();
		GetScenceInfo();
		if (HotApp.inst.IsEditor || LogicUtils.isDebug || GameCtrl.IsTestModel())
		{
			ChangeTimeBtn.SetActive(value: true);
		}
	}

	private void PlayMusic()
	{
		AkBankManager.LoadBank("Weather", decodeBank: false, saveDecodedBank: false);
		GameAudioManger.Inst.PlayBGM("base_bgm_01");
		GameAudioManger.Inst.PlayAudioByName("w_ocean_Play");
	}

	private void OnEnable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		resourceContainer.OnChanged += ChangeRes;
		ClientCache.GetInfrasContainer().OnRefreshPower += RefreshSelfRes;
		ClientCache.GetInfrasContainer().OnRefreshDutyCardNumChanged += ShowWorkCardCount;
		ClientCache.GetInfrasContainer().OnRefreshCardFitChanged += LoadAddFitTip;
		ClientCache.GetInfrasContainer().OnShowCardTalk += ShowTalkTip;
		ClientCache.GetInfrasContainer().OnHideCardTalk += HideAllTalkTip;
		ShowInfoPanel.alpha = 0f;
		ShowInfoPanel.blocksRaycasts = false;
	}

	private void OnDisable()
	{
		ClientCache.GetInfrasContainer().OnRefreshPower -= RefreshSelfRes;
		ClientCache.GetInfrasContainer().OnRefreshDutyCardNumChanged -= ShowWorkCardCount;
		ClientCache.GetInfrasContainer().OnRefreshCardFitChanged -= LoadAddFitTip;
		ClientCache.GetInfrasContainer().OnShowCardTalk -= ShowTalkTip;
		ClientCache.GetInfrasContainer().OnHideCardTalk -= HideAllTalkTip;
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged -= ChangeRes;
		}
		int sceneCount = SceneManager.sceneCount;
		for (int i = 0; i < sceneCount; i++)
		{
			if (SceneManager.GetSceneAt(i).name == "Area1")
			{
				AsyncOperation asyncOperation = SceneManager.UnloadSceneAsync(SceneManager.GetSceneByName("Area1"));
			}
		}
		WMResources.ClearCache(unloadUnusedAssets: true);
	}

	private void InitResourse()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		ResourceModel resById = resourceContainer.GetResById(5004);
		ResourceModel resById2 = resourceContainer.GetResById(5005);
		int asynPower = InfrastructController.Inst.infrastructDataModel.asynPower;
		Oil.text = LogicUtils.ConvertResNumToString(resById.r_num);
		int maxPowerNum = (InfrastructController.Inst.GetPlatformData(PlatformType.Power) as PowerPlatformData).MaxPowerNum;
		Power.text = LogicUtils.ConvertResNumToString(asynPower) + " / " + maxPowerNum;
		MaterialNum.text = LogicUtils.ConvertResNumToString(resById2.r_num);
		ShowWorkCardCount();
	}

	private void ChangeRes(ResourceModel resModel)
	{
		if (resModel.r_id == 5004)
		{
			Oil.text = LogicUtils.ConvertResNumToString(resModel.r_num);
		}
		else if (resModel.r_id == 5003)
		{
			if (InfrastructController.Inst.infrastructDataModel != null)
			{
				int maxPowerNum = (InfrastructController.Inst.GetPlatformData(PlatformType.Power) as PowerPlatformData).MaxPowerNum;
				Power.text = LogicUtils.ConvertResNumToString(resModel.r_num) + " / " + maxPowerNum;
			}
		}
		else if (resModel.r_id == 5005)
		{
			MaterialNum.text = LogicUtils.ConvertResNumToString(resModel.r_num);
		}
	}

	private void RefreshSelfRes(int power)
	{
		int maxPowerNum = (InfrastructController.Inst.GetPlatformData(PlatformType.Power) as PowerPlatformData).MaxPowerNum;
		Power.text = power + " / " + maxPowerNum;
	}

	public override void OnSceneWillDestroy()
	{
		base.OnSceneWillDestroy();
		if (dutySelectPanelCtrl != null)
		{
			HotBehaviour.Destroy(dutySelectPanelCtrl.gameObject);
		}
		if (_asynPowerAddCoroutine != null)
		{
			StopCoroutine(_asynPowerAddCoroutine);
			_asynPowerAddCoroutine = null;
		}
		InfrastructController.Inst.Clear();
		UnloadScene(() =>
		{
		});
	}

	private void GetScenceInfo()
	{
		RpcClient.inst.RpcWait("main.logic_new_infrastructure.on_getPlayerInfrastructureInfo", null, (object rst) =>
		{
			Dictionary<string, object> platformObjDic = rst as Dictionary<string, object>;
			InfrastructController.Inst.Startup(platformObjDic);
			StartAsynStrengthAddTick();
			StartCoroutine(LoadScene());
		}, (string err) =>
		{
			Debug.LogWarning(string.Empty);
		});
	}

	private IEnumerator LoadScene()
	{
		string sceneName = "construct";
		WMResources.LoadSceneAB("Scenes/Construct/construct.unity");
		AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
		if (asyncLoad == null)
		{
			Debug.LogError("not find scene: " + sceneName);
			WMSceneManager.inst.Forward(Scenes.MainScene);
			yield break;
		}
		yield return asyncLoad;
		SceneHelper.ActiveScene(sceneName);
		SceneCtrl = GameObject.Find("Scripts").gameObject.GetHotComponent<ConstructScenceCtrl>();
		SceneCtrl.Init(null, null);
		Show();
	}

	public IEnumerator BeginUnloadBattle(CallbackVoid callback = null)
	{
		Scene scence = SceneManager.GetSceneByName("construct");
		if (!scence.IsValid())
		{
			yield return 0;
		}
		AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(scence);
		while (!asyncUnload.isDone)
		{
			yield return 0;
		}
		callback?.Invoke();
	}

	private void Show()
	{
		InitResourse();
		ShowInfoPanel.alpha = 1f;
		ShowInfoPanel.blocksRaycasts = true;
		EnterMask.DOFade(0f, 0.2f).OnComplete(() =>
		{
			EnterMask.gameObject.SetActive(value: false);
		});
		LoadEnterBtn();
		if (RedPos == null)
		{
			RedPos = GetAllBtn.transform.GetChild(0).gameObject;
		}
		RedPoint.Show(RedPos.transform);
		SwitchUIState(InfrasUIState.InfrasMainScene);
	}

	public void LoadEnterBtn()
	{
		_enterBtnList.Clear();
		ToggleGroup component = EnterPanelObj.GetComponent<ToggleGroup>();
		foreach (PlatformType item2 in _enterBtnOrder)
		{
			if (InfrastructController.Inst.infrastructDataModel.platformInfoDict.ContainsKey(item2) && InfrastructController.Inst.infrastructDataModel.platformInfoDict.get_Item(item2).IsUnlock)
			{
				PlatformMainSceneEnterBtnCtrl item = PlatformMainSceneEnterBtnCtrl.GetItem(EnterPanelObj);
				item.Init(item2, (int backType) =>
				{
					EnterPanel((PlatformType)backType);
				});
				item.Toggle.group = component;
				_enterBtnList.Add(item);
			}
		}
	}

	public void OnClickBuild(PlatformType platformType)
	{
		SwitchUIState(InfrasUIState.OpenDetail, platformType);
	}

	public void EnterPanel(PlatformType type)
	{
		if (_uiState == InfrasUIState.OpenDetail)
		{
			return;
		}
		EnterMask.transform.SetAsLastSibling();
		EnterMask.gameObject.SetActive(value: true);
		EnterMask.alpha = 1f;
		WMTimer.Delay(_delayPlay, () =>
		{
			EnterMask.DOFade(0f, 0.5f).OnComplete(() =>
			{
				EnterMask.gameObject.SetActive(value: false);
			});
		});
		SceneCtrl.IntoBuilding(type);
		OnClickBuild(type);
	}

	public void OnClickReturn()
	{
		if (_uiState == InfrasUIState.OpenLevelUpDetail)
		{
			SwitchUIState(InfrasUIState.OpenLevelUp);
			return;
		}
		if (_uiState == InfrasUIState.OpenLevelUp)
		{
			SwitchUIState(InfrasUIState.OpenDetail, PlatformType.Control);
			return;
		}
		if (_uiState == InfrasUIState.OpenDetail)
		{
			SwitchUIState(InfrasUIState.InfrasMainScene);
			return;
		}
		EnterMask.transform.SetAsLastSibling();
		EnterMask.gameObject.SetActive(value: true);
		EnterMask.DOFade(1f, 0.2f).OnComplete(() =>
		{
			UnloadScene(() =>
			{
				WMSceneManager.inst.ReturnScene();
			});
		});
	}

	public void OnClickReturnMainscene()
	{
		if (WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene)
		{
			return;
		}
		EnterMask.transform.SetAsLastSibling();
		EnterMask.gameObject.SetActive(value: true);
		EnterMask.DOFade(1f, 0.2f).OnComplete(() =>
		{
			UnloadScene(() =>
			{
				WMSceneManager.inst.Forward(Scenes.MainScene);
			});
		});
	}

	private void UnloadScene(CallbackVoid unloadFinished = null)
	{
		if (!_isReturn)
		{
			_isReturn = true;
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			GameAudioManger.Inst.PlayAudioByName("w_ocean_Stop");
			StartCoroutine(BeginUnloadBattle(() =>
			{
				unloadFinished?.Invoke();
			}));
		}
	}

	public void Morning()
	{
		SceneCtrl.Morning();
	}

	public void Noon()
	{
		SceneCtrl.Noon();
	}

	public void Night()
	{
		SceneCtrl.Night();
	}

	public void Evening()
	{
		SceneCtrl.Evening();
	}

	public void SwitchUIState(InfrasUIState state, PlatformType platformType = PlatformType.No)
	{
		switch (state)
		{
		case InfrasUIState.InfrasMainScene:
			Bg.SetActive(value: true);
			LeftTopPos.anchoredPosition = _leftTopOutPos;
			GetAllBtn.SetActive(value: true);
			EnterPanelObj.SetActive(value: true);
			OnlySeeDeck.SetActive(value: false);
			GetQiHeDuBtn.SetActive(value: false);
			LeveUpBtn.SetActive(value: false);
			LeveUpBtn.SetActive(value: false);
			LevelUpPanel.gameObject.SetActive(value: false);
			FunctionPanel.HideSelf();
			PlatformInfoPlanel.HideSelf();
			RedPos.SetActive(InfrastructController.Inst.CheckCanGetInfrastruct());
			foreach (PlatformMainSceneEnterBtnCtrl enterBtn in _enterBtnList)
			{
				enterBtn.Toggle.isOn = false;
			}
			if (_uiState == InfrasUIState.No || _uiState != InfrasUIState.OpenDetail)
			{
				break;
			}
			EnterMask.transform.SetAsLastSibling();
			EnterMask.gameObject.SetActive(value: true);
			EnterMask.alpha = 1f;
			WMTimer.Delay(_delayPlay, () =>
			{
				EnterMask.DOFade(0f, 0.5f).OnComplete(() =>
				{
					EnterMask.gameObject.SetActive(value: false);
				});
			});
			SceneCtrl.MoveOut();
			break;
		case InfrasUIState.OpenDetail:
		{
			Bg.SetActive(value: false);
			LeftTopPos.anchoredPosition = _leftTopInPos;
			GetAllBtn.SetActive(value: false);
			EnterPanelObj.SetActive(value: false);
			OnlySeeDeck.SetActive(value: true);
			GetQiHeDuBtn.SetActive(platformType == PlatformType.Dormitory);
			GetQiHeDuBtn.transform.GetChild(0).gameObject.SetActive(InfrastructController.Inst.DormitoryCardCanAdd());
			LeveUpBtn.SetActive(platformType == PlatformType.Control);
			LevelUpPanel.gameObject.SetActive(value: false);
			PlatformBaseData platformData = InfrastructController.Inst.GetPlatformData(platformType);
			FunctionPanel.Show(platformData);
			PlatformInfoPlanel.Show(platformType);
			break;
		}
		case InfrasUIState.OpenLevelUp:
			Bg.SetActive(value: false);
			LeftTopPos.anchoredPosition = _leftTopInPos;
			GetAllBtn.SetActive(value: false);
			EnterPanelObj.SetActive(value: false);
			OnlySeeDeck.SetActive(value: false);
			GetQiHeDuBtn.SetActive(value: false);
			LeveUpBtn.SetActive(value: false);
			PlatformInfoPlanel.HideSelf();
			LevelUpPanel.gameObject.SetActive(value: true);
			LevelUpPanel.Init((int type) =>
			{
				SwitchUIState(InfrasUIState.OpenLevelUpDetail, (PlatformType)type);
			});
			break;
		case InfrasUIState.OpenLevelUpDetail:
			Bg.SetActive(value: false);
			LeftTopPos.anchoredPosition = _leftTopInPos;
			GetAllBtn.SetActive(value: false);
			EnterPanelObj.SetActive(value: false);
			OnlySeeDeck.SetActive(value: false);
			GetQiHeDuBtn.SetActive(value: false);
			LeveUpBtn.SetActive(value: false);
			LevelUpPanel.gameObject.SetActive(value: true);
			PlatformInfoPlanel.Show(platformType, isShowLevelUpInfo: true);
			break;
		}
		_uiState = state;
	}

	public void OnlySeeScene()
	{
		ShowOrHidePanel(!_isOnlySeeDeck);
	}

	public void ShowOrHidePanel(bool isHide)
	{
		_isOnlySeeDeck = isHide;
		if (isHide)
		{
			ShowInfoPanel.DOFade(0f, 0.2f);
		}
		else
		{
			ShowInfoPanel.DOFade(1f, 0.2f);
		}
		ShowInfoPanel.blocksRaycasts = !isHide;
	}

	public void OnClickGetQiHeDu()
	{
		if (!InfrastructController.Inst.DormitoryCardCanAdd())
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2182"));
			return;
		}
		RpcClient.inst.RpcWait("main.logic_new_infrastructure.on_dormitory_get_card_qhd", null, (object rst) =>
		{
		}, (string err) =>
		{
			Debug.LogWarning(string.Empty);
		});
		GetQiHeDuBtn.transform.GetChild(0).gameObject.SetActive(value: false);
	}

	public void OnClickGetAll()
	{
		if (!InfrastructController.Inst.CheckCanGetInfrastruct())
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2183"));
			return;
		}
		RpcClient.inst.RpcWait("main.logic_new_infrastructure.on_get_all_reward", null, (object rst) =>
		{
			Dictionary<string, object> rstDic = rst as Dictionary<string, object>;
			if (rstDic.ContainsKey("rst"))
			{
				string text = rstDic.get_Item("rst").ToString();
				if (string.IsNullOrEmpty(text))
				{
					Debug.LogError("领取资源错误");
					return;
				}
				CommonResSceneCtrl.inst.ShowItems(text, (bool bol) =>
				{
					if (rstDic.ContainsKey("addFit"))
					{
						AlertManager.ShowMini(HotBehaviour.LANG("2177"));
					}
				}, isDrawCard: false);
			}
			else if (rstDic.ContainsKey("addFit"))
			{
				AlertManager.ShowMini(HotBehaviour.LANG("2177"));
			}
			RedPos.SetActive(value: false);
		}, (string err) =>
		{
			Debug.LogWarning(string.Empty);
		});
	}

	public void OnClickLevelUpBtn()
	{
		if (_uiState != InfrasUIState.OpenLevelUp)
		{
			SwitchUIState(InfrasUIState.OpenLevelUp);
		}
	}

	public void OnClickShowPanel()
	{
		FeatureUnlockManager.ShowGuideDictionary(FeatureType.BasicBuilding);
	}

	public void OnClickPowerFrom()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(5003, Power.transform.parent.position);
	}

	public void OnClickOilFrom()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(5004, Oil.transform.parent.position);
	}

	public void OnClickMaterialFrom()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(5005, MaterialNum.transform.parent.position);
	}

	public void ShowWorkCardCount()
	{
		if (_allCardCount == -1)
		{
			_allCardCount = 0;
			IReadOnlyDictionary<int, CardBaseModel> dicCardIdCards = CardManager.Inst.DicCardIdCards;
			foreach (int key in dicCardIdCards.Keys)
			{
				if (!LogicCache.DicCardCommanderConfig.ContainsKey(key))
				{
					_allCardCount++;
				}
			}
		}
		WardCardNum.text = "<color=#ea6d08>" + InfrastructController.Inst.infrastructDataModel.cardDutyDic.Count + "</color>/" + _allCardCount;
	}

	public void StartAsynStrengthAddTick()
	{
		if (_asynPowerAddCoroutine != null)
		{
			StopCoroutine(_asynPowerAddCoroutine);
		}
		_asynPowerAddCoroutine = StartCoroutine(AsynPowerAddTick());
	}

	private IEnumerator AsynPowerAddTick()
	{
		while (true)
		{
			InfrastructController.Inst.infrastructDataModel.RefreshSelfAsynPower();
			yield return new WaitForSecondsRealtime(1f);
		}
	}

	public void LoadAddFitTip(Dictionary<int, int> addFitDic)
	{
		foreach (KeyValuePair<int, int> item in addFitDic)
		{
			int key = item.Key;
			int value = item.Value;
			if (InfrasUnitManager.Inst.DicInfrasUnitCtrls.ContainsKey(key))
			{
				Vector3 position = InfrasUnitManager.Inst.DicInfrasUnitCtrls.get_Item(key).gameObject.transform.position;
				Vector3 vector = RectTransformUtility.WorldToScreenPoint(UIRootCtrl.inst.defaultCamera, position);
				Vector2 localPoint = Vector2.zero;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(GetComponent<RectTransform>(), vector, UIRootCtrl.inst.uiCamera, out localPoint);
				GameObject tip = Object.Instantiate(AddFitTip);
				tip.transform.SetParent(transform);
				tip.transform.localScale = Vector3.one;
				tip.transform.localPosition = new Vector3(localPoint.x, localPoint.y + 200f, 0f);
				tip.transform.GetChild(1).GetComponent<Text>().text = "+" + addFitDic.get_Item(key);
				tip.SetActive(value: true);
				tip.transform.DOLocalMoveY(localPoint.y + 250f, 2f);
				tip.GetComponent<CanvasGroup>().DOFade(0f, 2f).OnComplete(() =>
				{
					Object.Destroy(tip);
				});
			}
		}
		GetQiHeDuBtn.transform.GetChild(0).gameObject.SetActive(value: false);
	}

	public void ShowTalkTip(int cardId, int voiceId)
	{
		if (_talkDic.ContainsKey(cardId))
		{
			return;
		}
		if (voiceId == 47 && _lastRestVoiceCardId != -1)
		{
			HideAllTalkTip(_lastRestVoiceCardId);
		}
		else if (voiceId == 47)
		{
			_lastRestVoiceCardId = cardId;
		}
		InfrasUnitTalkTipCtrl infrasUnitTalkTipCtrl = _talkTipPool.GetObject();
		infrasUnitTalkTipCtrl.Show(cardId, voiceId);
		_talkDic.Add(cardId, infrasUnitTalkTipCtrl);
		Dictionary<string, string> voiceDetailBySkinId = CardVoiceManger.GetVoiceDetailBySkinId(voiceId, cardId);
		GameAudioManger.Inst.PlayVoiceByName(cardId, voiceDetailBySkinId.get_Item("voice"), () =>
		{
		}, (float time) =>
		{
			WMTimer.Delay(time, () =>
			{
				HideAllTalkTip(cardId);
				ClientCache.GetInfrasContainer().DispatchOnHideCardTalk(cardId);
				if (voiceId == 47)
				{
					_lastRestVoiceCardId = -1;
				}
			});
		});
	}

	public void HideAllTalkTip(int cardId)
	{
		if (_talkDic.ContainsKey(cardId))
		{
			_talkTipPool.HideObject(_talkDic.get_Item(cardId));
			_talkDic.Remove(cardId);
		}
	}

	private InfrasUnitTalkTipCtrl CreateAchievement()
	{
		return InfrasUnitTalkTipCtrl.GetItem(MoveInfoPanel.gameObject);
	}

	private void HideAchievement(InfrasUnitTalkTipCtrl item)
	{
		item.gameObject.SetActive(value: false);
		item.transform.localScale = Vector2.zero;
	}
}
