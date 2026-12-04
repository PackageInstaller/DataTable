using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIMain2D : UIBaseWindow
{
	protected class UIB_UIMain2D
	{
		public GameObject assetBar { get; protected set; }

		public GameObject mainPlayer { get; protected set; }

		public ExButton button_Hide { get; protected set; }

		public ExButtonBack button_Show { get; protected set; }

		public GameObject chatBar { get; protected set; }

		public GameObject panel_MainCity { get; protected set; }

		public RectTransform panel_Live2D { get; protected set; }

		public RectTransform panel_Spine { get; protected set; }

		public RectTransform cVFrame { get; protected set; }

		public ExButton button_Activity { get; protected set; }

		public ExButton button_Pass { get; protected set; }

		public ExButton button_Girl { get; protected set; }

		public ExButton button_Wish { get; protected set; }

		public ExButton button_Home { get; protected set; }

		public ExButtonBack button_Return { get; protected set; }

		public ExButton button_Formation { get; protected set; }

		public ExButton button_Files { get; protected set; }

		public ExButton button_Pet { get; protected set; }

		public ExButton button_Equipment { get; protected set; }

		public ExButton button_Bag { get; protected set; }

		public ExButton button_Role { get; protected set; }

		public RectTransform image_BG { get; protected set; }

		public RectTransform bgNode { get; protected set; }

		public ExCanvas panel_Live2DCanvas { get; protected set; }

		public ExCanvas panel_MainCityCanvas { get; protected set; }

		public ExCanvas button_ShowCanvas { get; protected set; }

		public ExButton button_Change { get; protected set; }

		public GameObject musicPlayer { get; protected set; }

		public ExButton button_Trial { get; protected set; }

		public ExButton button_Email { get; protected set; }

		public ExButton button_Friend { get; protected set; }

		public ExButton button_Mall { get; protected set; }

		public ExButton button_Quest { get; protected set; }

		public ExButton button_Hatching { get; protected set; }

		public ExButton button_SignIn { get; protected set; }

		public ExImage trialImage { get; protected set; }

		public GameObject uniAnimQuestionList { get; protected set; }

		public ExButton button_Question { get; protected set; }

		public GameObject panel_Show { get; protected set; }

		public GameObject uniAnimTimer { get; protected set; }

		public ExToggle toggle_HideSoulChat { get; protected set; }

		public GameObject image_Three { get; protected set; }

		public GameObject image_Four { get; protected set; }

		public ExButton button_SMS { get; protected set; }

		public RectTransform showThreePoses { get; protected set; }

		public RectTransform showFourPoses { get; protected set; }

		public ExToggle uniAnimDragScaleToggle { get; protected set; }

		public GameObject panel_NormalState { get; protected set; }

		public GameObject panel_ScaleState { get; protected set; }

		public ExButton button_Selections { get; protected set; }

		public ExButtonBack button_Save { get; protected set; }

		public ExButton button_Reset { get; protected set; }

		public Animation uIMain2D { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("assetBar", out var value);
			assetBar = value;
			__binding.TryGetVariableValue<GameObject>("mainPlayer", out var value2);
			mainPlayer = value2;
			__binding.TryGetVariableValue<ExButton>("button_Hide", out var value3);
			button_Hide = value3;
			__binding.TryGetVariableValue<ExButtonBack>("button_Show", out var value4);
			button_Show = value4;
			__binding.TryGetVariableValue<GameObject>("chatBar", out var value5);
			chatBar = value5;
			__binding.TryGetVariableValue<GameObject>("panel_MainCity", out var value6);
			panel_MainCity = value6;
			__binding.TryGetVariableValue<RectTransform>("panel_Live2D", out var value7);
			panel_Live2D = value7;
			__binding.TryGetVariableValue<RectTransform>("panel_Spine", out var value8);
			panel_Spine = value8;
			__binding.TryGetVariableValue<RectTransform>("cVFrame", out var value9);
			cVFrame = value9;
			__binding.TryGetVariableValue<ExButton>("button_Activity", out var value10);
			button_Activity = value10;
			__binding.TryGetVariableValue<ExButton>("button_Pass", out var value11);
			button_Pass = value11;
			__binding.TryGetVariableValue<ExButton>("button_Girl", out var value12);
			button_Girl = value12;
			__binding.TryGetVariableValue<ExButton>("button_Wish", out var value13);
			button_Wish = value13;
			__binding.TryGetVariableValue<ExButton>("button_Home", out var value14);
			button_Home = value14;
			__binding.TryGetVariableValue<ExButtonBack>("button_Return", out var value15);
			button_Return = value15;
			__binding.TryGetVariableValue<ExButton>("button_Formation", out var value16);
			button_Formation = value16;
			__binding.TryGetVariableValue<ExButton>("button_Files", out var value17);
			button_Files = value17;
			__binding.TryGetVariableValue<ExButton>("button_Pet", out var value18);
			button_Pet = value18;
			__binding.TryGetVariableValue<ExButton>("button_Equipment", out var value19);
			button_Equipment = value19;
			__binding.TryGetVariableValue<ExButton>("button_Bag", out var value20);
			button_Bag = value20;
			__binding.TryGetVariableValue<ExButton>("button_Role", out var value21);
			button_Role = value21;
			__binding.TryGetVariableValue<RectTransform>("image_BG", out var value22);
			image_BG = value22;
			__binding.TryGetVariableValue<RectTransform>("bgNode", out var value23);
			bgNode = value23;
			__binding.TryGetVariableValue<ExCanvas>("panel_Live2DCanvas", out var value24);
			panel_Live2DCanvas = value24;
			__binding.TryGetVariableValue<ExCanvas>("panel_MainCityCanvas", out var value25);
			panel_MainCityCanvas = value25;
			__binding.TryGetVariableValue<ExCanvas>("button_ShowCanvas", out var value26);
			button_ShowCanvas = value26;
			__binding.TryGetVariableValue<ExButton>("button_Change", out var value27);
			button_Change = value27;
			__binding.TryGetVariableValue<GameObject>("musicPlayer", out var value28);
			musicPlayer = value28;
			__binding.TryGetVariableValue<ExButton>("button_Trial", out var value29);
			button_Trial = value29;
			__binding.TryGetVariableValue<ExButton>("button_Email", out var value30);
			button_Email = value30;
			__binding.TryGetVariableValue<ExButton>("button_Friend", out var value31);
			button_Friend = value31;
			__binding.TryGetVariableValue<ExButton>("button_Mall", out var value32);
			button_Mall = value32;
			__binding.TryGetVariableValue<ExButton>("button_Quest", out var value33);
			button_Quest = value33;
			__binding.TryGetVariableValue<ExButton>("button_Hatching", out var value34);
			button_Hatching = value34;
			__binding.TryGetVariableValue<ExButton>("button_SignIn", out var value35);
			button_SignIn = value35;
			__binding.TryGetVariableValue<ExImage>("trialImage", out var value36);
			trialImage = value36;
			__binding.TryGetVariableValue<GameObject>("uniAnimQuestionList", out var value37);
			uniAnimQuestionList = value37;
			__binding.TryGetVariableValue<ExButton>("button_Question", out var value38);
			button_Question = value38;
			__binding.TryGetVariableValue<GameObject>("panel_Show", out var value39);
			panel_Show = value39;
			__binding.TryGetVariableValue<GameObject>("uniAnimTimer", out var value40);
			uniAnimTimer = value40;
			__binding.TryGetVariableValue<ExToggle>("toggle_HideSoulChat", out var value41);
			toggle_HideSoulChat = value41;
			__binding.TryGetVariableValue<GameObject>("image_Three", out var value42);
			image_Three = value42;
			__binding.TryGetVariableValue<GameObject>("image_Four", out var value43);
			image_Four = value43;
			__binding.TryGetVariableValue<ExButton>("button_SMS", out var value44);
			button_SMS = value44;
			__binding.TryGetVariableValue<RectTransform>("showThreePoses", out var value45);
			showThreePoses = value45;
			__binding.TryGetVariableValue<RectTransform>("showFourPoses", out var value46);
			showFourPoses = value46;
			__binding.TryGetVariableValue<ExToggle>("uniAnimDragScaleToggle", out var value47);
			uniAnimDragScaleToggle = value47;
			__binding.TryGetVariableValue<GameObject>("panel_NormalState", out var value48);
			panel_NormalState = value48;
			__binding.TryGetVariableValue<GameObject>("panel_ScaleState", out var value49);
			panel_ScaleState = value49;
			__binding.TryGetVariableValue<ExButton>("button_Selections", out var value50);
			button_Selections = value50;
			__binding.TryGetVariableValue<ExButtonBack>("button_Save", out var value51);
			button_Save = value51;
			__binding.TryGetVariableValue<ExButton>("button_Reset", out var value52);
			button_Reset = value52;
			__binding.TryGetVariableValue<Animation>("uIMain2D", out var value53);
			uIMain2D = value53;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIMain2D",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private bool isShowPanelNode = true;

	private bool _isShowSoulChat = true;

	private UIN_Main2DMainPlayer mainPlayer;

	private UIN_UnianimQuestion _uniAnimQuestion;

	private UIN_UniAnimTimer _uniAnimTimer;

	private UIN_Main2DMiniBgmPlayer _miniBgmPlayer;

	private int live2D;

	private int _uniAnimLoadVersion;

	private int _uiPausedUniAnim;

	private UIBigBGAssetController _bgAsset;

	private int _skinCid;

	private int _uniAnimResId;

	private int _uniAnimTimelineVersion;

	private List<int> _kanbanListWithoutCurrent = new List<int>();

	private bool _pendingRestoreAfterFormSwitch;

	private int _pendingRestoreFormId;

	private float _pendingRestoreScale = 1f;

	private Vector2 _pendingRestorePos = Vector2.zero;

	private bool _uniAnimDragScale;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIMain2D ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIMain2D();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_AssetBar>(ui.assetBar, showFollowParent: true).Show(APIUIMain2D.assetBarItems);
		InitChildNode<UIN_Main2DMainPlayer>(ui.mainPlayer, showFollowParent: true);
		_miniBgmPlayer = InitChildNode<UIN_Main2DMiniBgmPlayer>(ui.musicPlayer, showFollowParent: true);
		_bgAsset = new UIBigBGAssetController();
		InitChildNode<UIN_ChatBar>(ui.chatBar, showFollowParent: true);
		_uniAnimQuestion = InitChildNode<UIN_UnianimQuestion>(ui.uniAnimQuestionList);
		_uniAnimTimer = InitChildNode<UIN_UniAnimTimer>(ui.uniAnimTimer);
		_uniAnimQuestion.SetOpenTimerHandler(OpenUniAnimTimer);
	}

	public override UniTask PreloadDynamicBackground()
	{
		return RefreshBG();
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_Main2D uD_Main2D = data as UD_Main2D;
		RefreshPanel();
		int bgmCid = 0;
		float bgmProgressSec = 0f;
		if (uD_Main2D != null)
		{
			bgmCid = uD_Main2D.bgmCid;
			bgmProgressSec = uD_Main2D.bgmProgress;
		}
		_miniBgmPlayer.Start(bgmCid, bgmProgressSec);
		PlayShowAnimation();
	}

	protected override void OnOccluded()
	{
		RefreshUniAnimPauseState();
	}

	protected override void OnRevealed()
	{
		RefreshUniAnimPauseState();
		PlayShowAnimation();
	}

	protected override void OnOutOfScreen(bool isOutOfScreen)
	{
		RefreshUniAnimPauseState();
	}

	private void RefreshUniAnimPauseState()
	{
		UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(live2D);
		if (!isVisible || isHideByFullScreen)
		{
			if (uniAnim != null && !uniAnim.IsPaused)
			{
				_uiPausedUniAnim = uniAnim.guid;
				uniAnim.Pause();
			}
			return;
		}
		int uiPausedUniAnim = _uiPausedUniAnim;
		_uiPausedUniAnim = 0;
		if (uniAnim != null && uniAnim.guid == uiPausedUniAnim && uniAnim.IsPaused)
		{
			uniAnim.Resume();
		}
	}

	protected override void OnHide()
	{
		_uniAnimLoadVersion++;
		_uiPausedUniAnim = 0;
		InvalidateUniAnimTimelineFlow();
		StopCurrentUniAnimTimer();
		if (live2D > 0)
		{
			Singleton<UniAnimModule>.Instance.Remove(live2D);
			live2D = 0;
		}
		_skinCid = 0;
		_uniAnimResId = 0;
		_uniAnimDragScale = false;
		_pendingRestoreAfterFormSwitch = false;
		_pendingRestoreFormId = 0;
		_pendingRestoreScale = 1f;
		_pendingRestorePos = Vector2.zero;
		_kanbanListWithoutCurrent.Clear();
		_miniBgmPlayer.Stop();
	}

	private void PlayShowAnimation()
	{
		ui.uIMain2D.playAutomatically = false;
		ui.uIMain2D.Stop();
		ui.uIMain2D.Rewind();
		ui.uIMain2D.Play();
	}

	protected override void AddUGUIListener()
	{
		ui.button_Hide.onClick.AddListener(OnBtnHide);
		ui.button_Show.onClick.AddListener(OnBtnShow);
		ui.button_Activity.onClick.AddListener(OnBtnActivity);
		ui.button_Pass.onClick.AddListener(OnBtnPass);
		ui.button_Girl.onClick.AddListener(OnBtnGirl);
		ui.button_Wish.onClick.AddListener(OnBtnWish);
		ui.button_Home.onClick.AddListener(OnBtnHome);
		ui.button_Return.onClick.AddListener(OnBtnReturn);
		ui.button_Formation.onClick.AddListener(OnBtnFormation);
		ui.button_Files.onClick.AddListener(OnBtnFiles);
		ui.button_Pet.onClick.AddListener(OnBtnPet);
		ui.button_Equipment.onClick.AddListener(OnBtnEquipment);
		ui.button_Bag.onClick.AddListener(OnBtnBag);
		ui.button_Trial.onClick.AddListener(OnBtnTrial);
		ui.button_Role.onClick.AddListener(OnBtnRole);
		ui.button_Change.onClick.AddListener(OnChangeLive2D);
		ui.button_Email.onClick.AddListener(OnBtnEmail);
		ui.button_Friend.onClick.AddListener(OnBtnFriend);
		ui.button_Mall.onClick.AddListener(OnBtnMall);
		ui.button_Hatching.onClick.AddListener(OnBtnHatch);
		ui.button_Quest.onClick.AddListener(OnBtnQuest);
		ui.button_SignIn.onClick.AddListener(OnBtnSignIn);
		ui.button_Question.onClick.AddListener(OnBtnUniAnimQuestion);
		ui.button_SMS.onClick.AddListener(OnBtnSMS);
		ui.button_Selections.onClick.AddListener(OnBtnSelection);
		ui.button_Save.onClick.AddListener(OnBtnSave);
		ui.button_Reset.onClick.AddListener(OnBtnReset);
		ui.uniAnimDragScaleToggle.onValueChanged.AddListener(OnUniAnimDragScaleValueChanged);
		ui.toggle_HideSoulChat.onValueChanged.AddListener(OnSoulChatValueChanged);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.CustomBgChanged, OnCustomBgChanged);
		uiMsgDispatcher.AddListener<int>(MsgEventType.UpdateOperationsEvent, OnUpdateOperationEvent);
	}

	protected override UIBaseData OnGetLeaveData()
	{
		int playingMusic = Singleton<MusicLibraryModule>.Instance.playingMusic;
		float bgmProgress = Singleton<MusicLibraryModule>.Instance.GetPlayedMilliSec().MillisecToSec();
		return UD_Main2D.Create(playingMusic, bgmProgress);
	}

	protected override void OnDispose()
	{
		_uniAnimLoadVersion++;
		_bgAsset.Dispose();
		_bgAsset = null;
	}

	private void RefreshPanel()
	{
		ui.toggle_HideSoulChat.isOn = _isShowSoulChat;
		ui.uniAnimDragScaleToggle.isOn = _uniAnimDragScale;
		RefreshLive2D(playSwitchGreet: false).Forget();
		RefreshPanelNode();
		RefreshFunctionOpenButton();
		RefreshTrialImage();
	}

	private void OnUpdateOperationEvent(int operationId = 0)
	{
		bool flag = Singleton<FunctionModule>.Instance.CheckIsOpen(10019);
		ui.button_Activity.SetActive(flag && Singleton<OperationsEventModule>.Instance.IsHaveOpenOperationsEvent(OperateEventsFunctionEntry.UIActivity));
	}

	private void RefreshSoulInteractionNode()
	{
		bool flag = false;
		if (_skinCid > 0 && TableCenter.skin.Get(_skinCid).Type == SkinType.Vow)
		{
			flag = true;
		}
		ui.button_Question.SetActive(flag);
		ui.image_Three.SetActive(!flag);
		ui.image_Four.SetActive(flag);
		ui.button_Selections.SetActive(flag);
		RectTransform rectTransform = (flag ? ui.showFourPoses : ui.showThreePoses);
		Transform transform = rectTransform.Find(ui.button_Change.name);
		if (transform != null)
		{
			ui.button_Change.transform.position = transform.position;
		}
		transform = rectTransform.Find(ui.button_Hide.name);
		if (transform != null)
		{
			ui.button_Hide.transform.position = transform.position;
		}
		transform = rectTransform.Find(ui.toggle_HideSoulChat.name);
		if (transform != null)
		{
			ui.toggle_HideSoulChat.transform.position = transform.position;
		}
	}

	private void RefreshLive2DChatBG()
	{
		UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(live2D);
		if (uniAnim != null)
		{
			uniAnim.textBGSwitch = _isShowSoulChat;
		}
	}

	private void RefreshFunctionOpenButton()
	{
		OnUpdateOperationEvent();
		bool active = Singleton<FunctionModule>.Instance.CheckIsOpen(10030);
		ui.button_SignIn.SetActive(active);
	}

	private async UniTask RefreshBG()
	{
		int num = GameDataCenter.PlayerData.phoneBackground;
		if (num == 0)
		{
			num = Singleton<CustomBackgroundModule>.Instance.defaultBgCid;
		}
		CfgCustomUIBG cfgCustomUIBG = TableCenter.customUIBG.Get(num);
		await _bgAsset.ReLoad(cfgCustomUIBG.Id, cfgCustomUIBG.Background_fullPath, ui.bgNode);
	}

	private async UniTask RefreshLive2D(bool playSwitchGreet)
	{
		int num = 0;
		if (GameDataCenter.PlayerData.kanbanList.Count == 0)
		{
			int roleSoulId = TableCenter.global.RoleSoulId;
			int defaultHero = TableCenter.soul.Get(roleSoulId).DefaultHero;
			HeroData heroData = GameDataCenter.PlayerData.hero.dicCidHero.get_Item(defaultHero);
			num = ((heroData.skinCid == 0) ? heroData.cfgData.DefaultSkin : heroData.skinCid);
		}
		else
		{
			_kanbanListWithoutCurrent.Clear();
			foreach (int kanban in GameDataCenter.PlayerData.kanbanList)
			{
				if (kanban != _skinCid)
				{
					_kanbanListWithoutCurrent.Add(kanban);
				}
			}
			if (_kanbanListWithoutCurrent.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, _kanbanListWithoutCurrent.Count);
				num = _kanbanListWithoutCurrent.get_Item(index);
			}
		}
		if (num == 0 || _skinCid == num)
		{
			return;
		}
		int loadVersion = ++_uniAnimLoadVersion;
		_skinCid = num;
		if (live2D > 0)
		{
			InvalidateUniAnimTimelineFlow();
			StopCurrentUniAnimTimer();
			Singleton<UniAnimModule>.Instance.Remove(live2D);
			live2D = 0;
		}
		_uniAnimDragScale = false;
		ui.panel_Live2DCanvas.UpdateSortingOrderByParent();
		ui.panel_MainCityCanvas.UpdateSortingOrderByParent();
		ui.button_ShowCanvas.UpdateSortingOrderByParent();
		CfgSkin cfgSkin = TableCenter.skin.Get(num);
		int num2 = (_uniAnimResId = cfgSkin.Uni2DModelKanban);
		int formId = 0;
		bool bRestoreDragScale = false;
		float nRestoreScale = 1f;
		Vector2 rRestorePos = Vector2.zero;
		long pid = GameDataCenter.PlayerData.pid;
		if (UniAnimFormPosPrefs.TryLoadMain2D(pid, num, out var resourceId, out var formId2, out var scale, out var pos))
		{
			bool flag = resourceId == num2 && formId2 >= 0;
			if (flag && formId2 > 0)
			{
				CfgUniAnimForm withoutError = TableCenter.uniAnimForm.GetWithoutError(formId2);
				flag = withoutError != null && withoutError.Resource == num2;
			}
			if (flag)
			{
				formId = formId2;
				nRestoreScale = scale;
				rRestorePos = pos;
				bRestoreDragScale = true;
			}
			else
			{
				UniAnimFormPosPrefs.DiscardMain2D(pid, num);
			}
		}
		int num3 = await Singleton<UniAnimModule>.Instance.CreateAsync(num2, cfgSkin.Id, ui.panel_Live2D, ui.panel_Live2DCanvas.sortingLayerName, ui.panel_Live2DCanvas.sortingOrder, isInteractive: true, formId);
		if (loadVersion != _uniAnimLoadVersion)
		{
			if (num3 > 0)
			{
				Singleton<UniAnimModule>.Instance.Remove(num3);
			}
			return;
		}
		live2D = num3;
		UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(live2D);
		if (uniAnim != null)
		{
			uniAnim.FormSwitchCompleted += OnUniAnimFormSwitchCompleted;
			RefreshUniAnimPauseState();
			if (bRestoreDragScale || !isVisible)
			{
				uniAnim.ApplyDragScaleSnapshot(nRestoreScale, rRestorePos);
			}
			if (playSwitchGreet)
			{
				TryPlayFirstShowTimelineAndGreet(uniAnim).Forget();
			}
			else
			{
				uniAnim.PlayGreet();
			}
		}
		RefreshLive2DChatBG();
		RefreshSoulInteractionNode();
	}

	private void RefreshPanelNode()
	{
		ui.panel_MainCity.SetActive(isShowPanelNode);
		ui.button_Hide.SetActive(isShowPanelNode);
		ui.panel_Show.SetActive(!isShowPanelNode);
		RefreshPanelShow();
	}

	private void RefreshPanelShow()
	{
		if (!isShowPanelNode)
		{
			ui.panel_NormalState.SetActive(!_uniAnimDragScale);
			ui.panel_ScaleState.SetActive(_uniAnimDragScale);
		}
	}

	private void RefreshTrialImage()
	{
		if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.Level)
		{
			SetImageSprite(ui.trialImage, APIUIChallenge.levelPlayTrailImagePath);
		}
		else
		{
			SetImageSprite(ui.trialImage, APIUIChallenge.originTrialImagePath);
		}
	}

	private void OnBtnRole()
	{
		OpenUI<UIHeroInfo>();
	}

	private void OnBtnEmail()
	{
		OpenUI<UIMail>();
	}

	private void OnChangeLive2D()
	{
		RefreshLive2D(playSwitchGreet: true).Forget();
	}

	private void OnBtnBag()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10002))
		{
			OpenUI<UIWarehouse>();
		}
	}

	private void OnBtnTrial()
	{
		if (!Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10029))
		{
			return;
		}
		if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.Level)
		{
			NoticeModule.ShowNotice(APIUIChallenge.NoticeCid_JumpScene, () =>
			{
				Singleton<JumpModule>.Instance.JumpTo(APIUIChallenge.JumpCid).Forget();
			});
		}
		else
		{
			OpenUI<UITrial>(UD_UITrial.NewFromPool());
		}
	}

	private void OnBtnEquipment()
	{
		OpenUI<UIEquipList>(UD_EquipList.NewFromPool());
	}

	private void OnBtnPet()
	{
		OpenUI<UIPetWarehouse>();
	}

	private void OnBtnFiles()
	{
	}

	private void OnBtnFormation()
	{
		OpenUI<UIFormation>();
	}

	private void OnBtnHome()
	{
	}

	private void OnBtnWish()
	{
		OpenUI<UILottery>();
	}

	private void OnBtnGirl()
	{
		OpenUI<UIGirl>();
	}

	private void OnBtnPass()
	{
	}

	private void OnBtnActivity()
	{
		OpenUI<UIActivity>();
	}

	private void OnBtnShow()
	{
		if (!_uniAnimDragScale)
		{
			isShowPanelNode = true;
			_uniAnimTimer.Hide();
			_uniAnimQuestion.Hide();
			RefreshPanelNode();
		}
	}

	private void OnBtnHide()
	{
		isShowPanelNode = false;
		RefreshPanelNode();
	}

	private void OnBtnReturn()
	{
		Close();
	}

	private void OnCustomBgChanged()
	{
		RefreshBG().Forget();
	}

	private void OnBtnFriend()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10022))
		{
			OpenUI<UIFriend>();
		}
	}

	private void OnBtnMall()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10011))
		{
			OpenUI<UIMallNormal>();
		}
	}

	private void OnBtnHatch()
	{
		OpenUI<UIPetHatchSelect>();
	}

	private void OnBtnQuest()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10014))
		{
			OpenUI<UIQuest>();
		}
	}

	private void OnBtnSignIn()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10030))
		{
			OpenUI<UIActivitySign>();
		}
	}

	private void OnBtnUniAnimQuestion()
	{
		OpenQuestion(1);
	}

	private void OpenQuestion(int enterPos)
	{
		UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(live2D);
		if (uniAnim == null || !uniAnim.IsTimerRunning)
		{
			Vector2 unianimQuestionPos = APIUIMain2D.GetUnianimQuestionPos(enterPos);
			_uniAnimQuestion.ShowQuestion(live2D, unianimQuestionPos);
		}
	}

	private void OpenUniAnimTimer(int uniAnimGuid)
	{
		_uniAnimTimer.ShowTimer(uniAnimGuid);
	}

	private void StopCurrentUniAnimTimer()
	{
		Singleton<UniAnimModule>.Instance.Get(live2D)?.StopTimer();
		_uniAnimTimer?.Hide();
	}

	private void SaveCurrentUniAnimFormPos()
	{
		long pid = GameDataCenter.PlayerData.pid;
		UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(live2D);
		if (uniAnim != null && pid > 0 && _skinCid > 0 && _uniAnimResId > 0 && uniAnim.TryGetDragScaleSnapshot(out var formId, out var scale, out var pos))
		{
			UniAnimFormPosPrefs.SaveMain2D(pid, _skinCid, _uniAnimResId, formId, scale, pos);
			NoticeModule.ShowNotice(APIUIMain2D.Notice_SavePosAndScale);
		}
	}

	private void RestoreLatestLocalUniAnimFormPos(UniAnim uniAnim)
	{
		if (uniAnim == null)
		{
			return;
		}
		float scale = 1f;
		Vector2 pos = Vector2.zero;
		long pid = GameDataCenter.PlayerData.pid;
		if (pid > 0 && _skinCid > 0 && _uniAnimResId > 0 && UniAnimFormPosPrefs.TryLoadMain2D(pid, _skinCid, out var resourceId, out var formId, out var scale2, out var pos2))
		{
			bool flag = resourceId == _uniAnimResId && formId >= 0;
			if (flag && formId > 0)
			{
				CfgUniAnimForm withoutError = TableCenter.uniAnimForm.GetWithoutError(formId);
				flag = withoutError != null && withoutError.Resource == _uniAnimResId;
			}
			if (flag)
			{
				scale = scale2;
				pos = pos2;
			}
			else
			{
				UniAnimFormPosPrefs.DiscardMain2D(pid, _skinCid);
			}
		}
		uniAnim.ApplyDragScaleSnapshot(scale, pos);
	}

	private void OnUniAnimFormSwitchCompleted(UniAnim uniAnim)
	{
		if (uniAnim != null && uniAnim.guid == live2D)
		{
			if (_pendingRestoreAfterFormSwitch && uniAnim.formId == _pendingRestoreFormId)
			{
				uniAnim.ApplyDragScaleSnapshot(_pendingRestoreScale, _pendingRestorePos);
				_pendingRestoreAfterFormSwitch = false;
				_pendingRestoreFormId = 0;
				_pendingRestoreScale = 1f;
				_pendingRestorePos = Vector2.zero;
			}
			SaveCurrentUniAnimFormPos();
		}
	}

	private async UniTaskVoid TryPlayFirstShowTimelineAndGreet(UniAnim uniAnim)
	{
		if (uniAnim != null && !uniAnim.IsPaused)
		{
			int nVersion = _uniAnimTimelineVersion;
			int nGuid = uniAnim.guid;
			if (TryGetFirstShowTimeline(_uniAnimResId, out var timelinePath) && TrySwitchUniAnimToIdleForTimeline(uniAnim))
			{
				await uniAnim.PlayTimeline(timelinePath);
			}
			if (nVersion == _uniAnimTimelineVersion && nGuid == live2D && uniAnim.guid == nGuid)
			{
				uniAnim.PlayGreet();
			}
		}
	}

	private bool TrySwitchUniAnimToIdleForTimeline(UniAnim uniAnim)
	{
		if (uniAnim?.fsm == null)
		{
			return false;
		}
		if (!uniAnim.fsm.isActive)
		{
			uniAnim.fsm.Start(EUniAnimActionState.Idle);
		}
		if (uniAnim.fsm.currentStateId != EUniAnimActionState.Idle)
		{
			uniAnim.fsm.ChangeState(EUniAnimActionState.Idle);
		}
		return uniAnim.fsm.currentStateId == EUniAnimActionState.Idle;
	}

	private bool TryGetFirstShowTimeline(int uniAnimResourceId, out string timelinePath)
	{
		timelinePath = null;
		CfgUniAnimResource cfgUniAnimResource = TableCenter.uniAnimResource.Get(uniAnimResourceId);
		if (cfgUniAnimResource == null || string.IsNullOrEmpty(cfgUniAnimResource.Timeline))
		{
			return false;
		}
		PlayerPreferenceInt playerPreferenceInt = new PlayerPreferenceInt("Game_UniAnimFirstShowTime_" + uniAnimResourceId);
		int num = int.Parse(DateTime.Now.AddHours(-4.0).ToString("yyyyMMdd"));
		if (playerPreferenceInt.Value == num)
		{
			return false;
		}
		playerPreferenceInt.Value = num;
		timelinePath = cfgUniAnimResource.Timeline;
		return true;
	}

	private void InvalidateUniAnimTimelineFlow()
	{
		_uniAnimTimelineVersion++;
	}

	private void OnUniAnimDragScaleValueChanged(bool isOn)
	{
		_uniAnimDragScale = isOn;
		RefreshPanelShow();
		UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(live2D);
		if (uniAnim != null)
		{
			uniAnim.SetDragScaleEnabled(_uniAnimDragScale);
			if (!_uniAnimDragScale)
			{
				RestoreLatestLocalUniAnimFormPos(uniAnim);
			}
		}
	}

	private void OnBtnSMS()
	{
		OpenUI<UISMS>();
	}

	private void OnBtnSelection()
	{
		OpenQuestion(2);
	}

	private void OnBtnSave()
	{
		SaveCurrentUniAnimFormPos();
		if (ui.uniAnimDragScaleToggle.isOn)
		{
			ui.uniAnimDragScaleToggle.isOn = false;
		}
		else
		{
			OnUniAnimDragScaleValueChanged(isOn: false);
		}
	}

	private void OnBtnReset()
	{
		UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(live2D);
		if (uniAnim != null && !uniAnim.IsFormSwitching)
		{
			uniAnim.ApplyDragScaleSnapshot(1f, Vector2.zero);
		}
	}

	private void OnSoulChatValueChanged(bool isOn)
	{
		_isShowSoulChat = isOn;
		RefreshLive2DChatBG();
		if (_isShowSoulChat)
		{
			NoticeModule.ShowNotice(APIUIMain2D.Notice_ShowSoulChat);
		}
		else
		{
			NoticeModule.ShowNotice(APIUIMain2D.Notice_HideSoulChat);
		}
	}
}
