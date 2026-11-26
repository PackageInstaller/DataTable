using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Perf;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageGiveGift")]
public class PageGiveGift : Page, IEscSystem, IUISystem, ITopBarRefreshable, ICheckable
{
	private const string TEXT_FAVOUR_LV = "text_favourLv";

	private const string TEXT_FAVOUR_NUM = "text_favourNum";

	private const string GO_INTERACT = "go_interact";

	private const string GO_MAIN_CONTENT = "go_mainContent";

	private const string TEXT_HERO_NAME = "text_heroName";

	private const string TEXT_HERO_VOICE = "text_heroVoice";

	private const string ON_CLICK_FAVOR = "onClick_favor";

	private const string GO_REMAIN_TIMES = "go_remainTimes";

	private const string GO_CURVE_BG = "go_curveBg";

	private const string ON_CLICK_CLOSE = "onClick_close";

	private const string TEXT_CUR_VALUE1 = "text_curValue1";

	private const string TEXT_CUR_VALUE2 = "text_curValue2";

	private const string TEXT_ALL_VALUE = "text_allValue";

	private const string GO_CUR_VALUE1 = "go_curValue1";

	private const string GO_CUR_VALUE2 = "go_curValue2";

	private const string GO_FAVOR = "go_favor";

	private const string TEXT_AVORABILITY_LV = "text_avorabilityLv";

	private const string MODULE_INTERACT = "module_interact";

	private const string DYNAMIC_LIST = "dynamic_list";

	private const string GO_DIALOG_TXT = "go_dialogTxt";

	private const string UIINPUTACTIONBINDING = "uiInputActionBinding";

	private LTextMeshProUGUIBinderWrap<string> m_textFavourLv;

	private LTextMeshProUGUIBinderWrap<string> m_textFavourNum;

	private GameObjectBinderWrapBool m_goInteract;

	private GameObjectBinderWrapBool m_goMainContent;

	private LTextMeshProUGUIBinderWrap<string> m_textHeroName;

	private LTextMeshProUGUIBinderWrap<string> m_textHeroVoice;

	private LButtonBinderWrap<UnityAction> m_onClickFavor;

	private GameObjectBinderWrapBool m_goRemainTimes;

	private GameObjectBinderWrapBool m_goCurveBg;

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private LTextMeshProUGUIBinderWrap<string> m_textCurValue1;

	private LTextMeshProUGUIBinderWrap<string> m_textCurValue2;

	private LTextMeshProUGUIBinderWrap<string> m_textAllValue;

	private GameObjectBinderWrapBool m_goCurValue1;

	private GameObjectBinderWrapBool m_goCurValue2;

	private GameObjectBinderWrapBool m_goFavor;

	private LTextMeshProUGUIBinderWrap<string> m_textAvorabilityLv;

	private UIBindingBinderWrap<ModuleCommonInteract> m_moduleInteract;

	private GameObjectBinderWrapBool m_goDialogTxt;

	private const string ANIM = "anim";

	private const string REDDOT_FAVOR = "reddotFavor";

	private Animation m_anim;

	private RectTransform m_reddotFavor;

	private UIInputActionBinding m_uiInputActionBinding;

	protected GiveGiftScene uiScene;

	private TimerComponent m_timer;

	private moduleFurnitureList m_moduleFurnitureList;

	private int heroID;

	private PageStateEnum m_pageState;

	private FocusInteract _focusInteract;

	private bool bNormalPresent = true;

	private List<int> GiftTypeList;

	private uint _remainNum;

	private AudioSourceWrap giftEntranceAudio;

	private AudioSourceWrap giftGivenAudio;

	private ulong m_heroGuid;

	private bool m_bShowListOnInit;

	private int m_showListIndexOnInit = -1;

	private SystemUnlockStore _systemUnlockStore;

	private Action openCallback;

	private bool m_topStateDirty;

	private int m_coverCleanLv = 1;

	private bool m_preOpenInit;

	private bool m_canPlayEntranceAudio;

	private Action<int> clickCallBack;

	private LDynamicModule m_listToggleModule;

	private bool m_showGiftingUX;

	private bool m_sceneLoadReady;

	private bool m_modelLoadReady;

	private List<InteractItemData> m_giftInteractItemDataList;

	private const string GAMEPAD_GROUP_ONE = "Group1";

	private int m_selectIndexCache;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_reddotFavor = bind.GetComponent<RectTransform>("reddotFavor");
		m_uiInputActionBinding = bind.GetComponent<UIInputActionBinding>("uiInputActionBinding");
		m_textFavourLv = new LTextMeshProUGUIBinderWrap<string>("text_favourLv", bind);
		m_textFavourNum = new LTextMeshProUGUIBinderWrap<string>("text_favourNum", bind);
		m_goInteract = new GameObjectBinderWrapBool("go_interact", bind);
		m_goMainContent = new GameObjectBinderWrapBool("go_mainContent", bind);
		m_textHeroName = new LTextMeshProUGUIBinderWrap<string>("text_heroName", bind);
		m_textHeroVoice = new LTextMeshProUGUIBinderWrap<string>("text_heroVoice", bind);
		m_onClickFavor = new LButtonBinderWrap<UnityAction>("onClick_favor", bind);
		m_goRemainTimes = new GameObjectBinderWrapBool("go_remainTimes", bind);
		m_goCurveBg = new GameObjectBinderWrapBool("go_curveBg", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_textCurValue1 = new LTextMeshProUGUIBinderWrap<string>("text_curValue1", bind);
		m_textCurValue2 = new LTextMeshProUGUIBinderWrap<string>("text_curValue2", bind);
		m_textAllValue = new LTextMeshProUGUIBinderWrap<string>("text_allValue", bind);
		m_goCurValue1 = new GameObjectBinderWrapBool("go_curValue1", bind);
		m_goCurValue2 = new GameObjectBinderWrapBool("go_curValue2", bind);
		m_goFavor = new GameObjectBinderWrapBool("go_favor", bind);
		m_textAvorabilityLv = new LTextMeshProUGUIBinderWrap<string>("text_avorabilityLv", bind);
		m_moduleInteract = new UIBindingBinderWrap<ModuleCommonInteract>("module_interact", bind, this);
		m_goDialogTxt = new GameObjectBinderWrapBool("go_dialogTxt", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleInteract.Dispose();
	}

	private void ReleaseGiftInteractItemDataList()
	{
		if (m_giftInteractItemDataList != null && m_giftInteractItemDataList.Count != 0)
		{
			for (int i = 0; i < m_giftInteractItemDataList.Count; i++)
			{
				ClassManager.Free(m_giftInteractItemDataList.get_Item(i));
			}
			m_giftInteractItemDataList.Clear();
		}
	}

	public bool Check(UIOptions options)
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			string value = TDBaseTable<TDFightProhibitTable, TDFightProhibit, int>.GetData(1021).words.value;
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return false;
		}
		return true;
	}

	public override void Created()
	{
		LuaUIOptions luaUIOptions = options as LuaUIOptions;
		heroID = luaUIOptions.Get<int>("heroID");
		m_heroGuid = luaUIOptions.Get<ulong>("heroGuid");
		m_bShowListOnInit = luaUIOptions.Get<bool>("bShowListOnInit");
		m_showListIndexOnInit = luaUIOptions.Get<int>("showListIndexOnInit");
		openCallback = luaUIOptions.Get<Action>("openCallback");
		GiftTypeList = TDHeroFavorabilityGiftTypeTable.GetGiftTypeList();
		GiftTypeList.Sort();
		m_timer = AddComponent<TimerComponent>();
		uiScene = AddModule<GiveGiftScene>(this);
		m_listToggleModule = bind.Get<LDynamicModule>("dynamic_list");
		m_listToggleModule.AddToggleModuleDef("moduleGiftList", "UI/Pages/Gift/moduleGiftList");
		m_listToggleModule.AddToggleModuleDef("moduleFurnitureList", "UI/Pages/Gift/moduleFurnitureList");
		m_onClickFavor.Add = OnClickBtnFavor;
		m_onClickClose.Add = OnClickStopGiftVoice;
		InitScene();
		_systemUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
		m_giftInteractItemDataList = new List<InteractItemData>(2);
		AzurWorld.RedDotMgr.BindRedDotRenderer($"Favor_{m_heroGuid}", m_reddotFavor.gameObject);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_coverCleanLv = MemoryCachePolicy.sceneCoverCleanLv;
		if (m_coverCleanLv < 1)
		{
			m_coverCleanLv = 1;
		}
		openCallback?.Invoke();
		openCallback = null;
		if (m_bShowListOnInit)
		{
			m_pageState = PageStateEnum.MainPage;
			if (m_showListIndexOnInit == 0)
			{
				_focusInteract = FocusInteract.NormalPresent;
				bNormalPresent = true;
			}
			else
			{
				_focusInteract = FocusInteract.FurniturePresent;
				bNormalPresent = false;
			}
		}
		refreshInteractUI();
		SwitchPageState();
		refreshMainDataList();
		uiScene.OnPreOpen();
		UISceneManager.SetUISceneEntryType(EUISceneType.GiveGift);
	}

	public void refreshInteractUI()
	{
		ReleaseGiftInteractItemDataList();
		List<InteractItemData> giftInteractItemDataList = m_giftInteractItemDataList;
		if (!_systemUnlockStore.GetSystemIsOpen(52))
		{
			_ = 1;
		}
		else
			_ = TDHomeDormFurnitureTable.GetHeroFurnitureList(heroID) == null;
		if (GiftTypeList != null && GiftTypeList.Count > 0)
		{
			TDHeroFavorabilityGiftType data = TDBaseTable<TDHeroFavorabilityGiftTypeTable, TDHeroFavorabilityGiftType, int>.GetData(GiftTypeList.get_Item(0));
			InteractItemData interactItemData = ClassManager.Get<InteractItemData>();
			interactItemData.txt_content = ((data != null) ? data.desc.value : string.Empty);
			interactItemData.icon = "Icon/Interact/tex_hero_gift_icon_01.png";
			interactItemData.noReddot = false;
			interactItemData.reddotKey = $"GiftNormalPresent_{m_heroGuid}";
			giftInteractItemDataList.Add(interactItemData);
		}
		m_moduleInteract.Value.setData(5, 0, giftInteractItemDataList, OnClickInteractCallBack);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AudioManager.Play("Play_SFX_System_UI_Bond_LeveleOpen");
		giftEntranceAudio = AudioManager.Play("Play_VO_System_" + heroID + "_IdleGift");
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.DailyGiftNumChange, OnEvent_DailyGiftNumChange);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnPresentChange, OnReceivePresent);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		m_canPlayEntranceAudio = true;
	}

	public override void OnShow()
	{
		base.OnShow();
		m_preOpenInit = false;
		UISceneManager.SetUISceneEntryType(EUISceneType.GiveGift);
		if (m_pageState == PageStateEnum.MainPage)
		{
			refreshMainDataList();
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		uiScene.OnHide();
	}

	public override void OnClose()
	{
		destroyScene();
		ReleaseGiftInteractItemDataList();
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.DailyGiftNumChange, OnEvent_DailyGiftNumChange);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnPresentChange, OnReceivePresent);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		releaseEntranceVoice();
		relaeseGivenVoice();
		base.OnClose();
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		refreshInteractUI();
		if (m_pageState == PageStateEnum.MainPage)
		{
			return;
		}
		UIModule currentUIModule = m_listToggleModule.GetCurrentUIModule();
		if (!(currentUIModule is IGamepadModuleGift gamepadModuleGift))
		{
			return;
		}
		if (!InputManager.IsEnableGamePad)
		{
			m_selectIndexCache = gamepadModuleGift.GetSelectIndex();
			return;
		}
		int selectIndex = gamepadModuleGift.GetSelectIndex();
		if (selectIndex != m_selectIndexCache)
		{
			UINavigationBinding uINavigationBinding = currentUIModule.navigationBinding;
			if (selectIndex == -1 && uINavigationBinding != null && uINavigationBinding.isActiveAndEnabled)
			{
				uINavigationBinding.SetSelectedIndex(0, selectIndex);
			}
		}
	}

	public override void OnTopChange()
	{
		if (topLv == 0 && lastTopLv > 0 && m_topStateDirty)
		{
			if (!m_preOpenInit)
			{
				InitScene();
			}
			m_preOpenInit = false;
			m_topStateDirty = false;
		}
		else if (topLv != 0 && !m_topStateDirty && topLv >= m_coverCleanLv)
		{
			destroyScene();
			m_topStateDirty = true;
			needCutback = true;
		}
	}

	private void dealClose()
	{
		if (m_pageState == PageStateEnum.MainPage)
		{
			if (!m_showGiftingUX)
			{
				m_pageState = PageStateEnum.Entrance;
				CancelPendingGiftPresentation();
				SwitchPageState();
			}
		}
		else
		{
			UIManager.Close(name);
		}
	}

	private void CancelPendingGiftPresentation()
	{
		RemoveGiftTimer("FavorLvChangeStart");
		RemoveGiftTimer("FavorLvChangeTxt");
		RemoveGiftTimer("FavorLvChangeEnd");
		RemoveGiftTimer("furnitureInfo");
		relaeseGivenVoice();
	}

	private void RemoveGiftTimer(string timerName)
	{
		if (m_timer != null && m_timer.FindTimer(timerName))
		{
			m_timer.RemoveTimer(timerName);
		}
	}

	private void RestoreMainContentIfOnMainPage()
	{
		if (m_pageState == PageStateEnum.MainPage)
		{
			SwitchDialogView(showDialog: false);
		}
	}

	public void OnEsc()
	{
		dealClose();
	}

	public void releaseEntranceVoice()
	{
		if (giftEntranceAudio.IsValid())
		{
			giftEntranceAudio.SetStopTransitionDuration(0);
			giftEntranceAudio.Stop();
			AudioManager.FreeSource(giftEntranceAudio);
		}
		giftEntranceAudio = default;
	}

	public void relaeseGivenVoice()
	{
		if (giftGivenAudio.IsValid())
		{
			giftGivenAudio.SetStopTransitionDuration(0);
			giftGivenAudio.Stop();
			AudioManager.FreeSource(giftGivenAudio);
		}
		giftGivenAudio = default;
	}

	private void OnClickBtnFavor()
	{
		if (!m_showGiftingUX)
		{
			if (!AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(50))
			{
				AzurWorld.FlymsgManager.ShowNormalMsgByKey("ui_systemMessage_16");
				return;
			}
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.Set("heroId", m_heroGuid);
			luaOptions.Set("leftJoin", val: true);
			luaOptions.Set<string, Action>("preCallback", HideFavor);
			luaOptions.Set<string, Action>("favorabilityDetailCloseCallback", ShowFavor);
			UIManager.Open("pageHeroFavorabilityDetail", luaOptions);
		}
	}

	private void ShowFavor()
	{
		m_goFavor.Value = true;
		refreshInteractUI();
	}

	private void HideFavor()
	{
		m_goFavor.Value = false;
		refreshInteractUI();
	}

	private void OnClickStopGiftVoice()
	{
		if (!m_showGiftingUX)
		{
			OnPresentFavoriteEnd();
		}
	}

	private void OnPresentFavoriteEnd()
	{
		SwitchPageState();
	}

	private void OnEvent_DailyGiftNumChange(EWorldEvent ev, VarList args)
	{
		if (AzurWorld.heroMgr.GetHeroByConfigId(heroID).guid == args.GetUlong(0))
		{
			refreshRemainTimesUI();
		}
	}

	public void OnClickInteractCallBack(int index)
	{
		m_pageState = PageStateEnum.MainPage;
		if (index == 0)
		{
			bNormalPresent = true;
		}
		else
		{
			bNormalPresent = false;
		}
		SwitchPageState();
		refreshMainDataList();
	}

	private void refreshMainDataList()
	{
		if (m_pageState != PageStateEnum.MainPage)
		{
			return;
		}
		if (bNormalPresent)
		{
			string key = "moduleGiftList";
			m_listToggleModule.SetCurrentModuleByKey(this, key, ELPrefabLoadType.ForceSync, (moduleGiftList module) =>
			{
				if (m_pageState == PageStateEnum.MainPage)
				{
					refreshListModule(module);
				}
			});
			return;
		}
		string key2 = "moduleFurnitureList";
		m_listToggleModule.SetCurrentModuleByKey(this, key2, ELPrefabLoadType.ForceSync, (moduleFurnitureList module) =>
		{
			if (m_pageState == PageStateEnum.MainPage)
			{
				refreshListModule(module);
			}
		});
	}

	private void refreshListModule(UIModule module)
	{
		if (module is moduleGiftList moduleGiftList2)
		{
			moduleGiftList2.refreshUI(heroID);
		}
		else if (module is moduleFurnitureList moduleFurnitureList2)
		{
			moduleFurnitureList2.refreshUI(heroID);
		}
	}

	private void SwitchPageState()
	{
		if (m_pageState == PageStateEnum.Entrance)
		{
			m_goInteract.Value = true;
			SwitchDialogView(showDialog: true);
			refreshInteractUI();
			m_textHeroName.Value = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroID).name.value;
			if (TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetData(heroID) != null)
			{
				m_textHeroVoice.Value = TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetData(heroID).idleGift.value;
			}
			m_canPlayEntranceAudio = true;
			if (!string.IsNullOrEmpty(m_listToggleModule.currentModuleName))
			{
				UIModule currentUIModule = m_listToggleModule.GetCurrentUIModule();
				if (currentUIModule != null && currentUIModule.navigationBinding != null)
				{
					currentUIModule.navigationBinding.enabled = false;
				}
			}
		}
		else if (m_pageState == PageStateEnum.MainPage)
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseBtnVisible(isShow: false);
			m_goInteract.Value = false;
			SwitchDialogView(showDialog: false);
			if (m_canPlayEntranceAudio)
			{
				AudioManager.Play("Play_SFX_System_UI_Bond_Gift_Tab");
				m_canPlayEntranceAudio = false;
			}
			m_goRemainTimes.Value = bNormalPresent;
		}
		refreshRemainTimesUI();
		refreshFavorUI();
		m_uiInputActionBinding.RefreshActiveControlObjects();
		m_moduleInteract.Value.SetEnbableInput(m_pageState == PageStateEnum.Entrance);
		if (m_pageState == PageStateEnum.Entrance && inputActionBinding != null)
		{
			inputActionBinding.SetBottomCutsGroupInitName("Group1", "Default", bDispatchEvent: true);
		}
	}

	private void refreshFavorUI()
	{
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroID);
		m_textFavourLv.Value = hero.favorabilityLevel.ToString();
		m_textAvorabilityLv.Value = hero.favorabilityLevel.ToString();
		int maxFavorabilityLevel = TDHeroFavorabilityExpTable.getMaxFavorabilityLevel();
		if (hero.favorabilityLevel < maxFavorabilityLevel)
		{
			int favorabilityTotalExp = TDHeroFavorabilityExpTable.getFavorabilityTotalExp(hero.favorabilityLevel);
			int num = TDHeroFavorabilityExpTable.getFavorabilityTotalExp(hero.favorabilityLevel - 1) + hero.favorabilityExp;
			m_textFavourNum.Value = num + "/" + favorabilityTotalExp;
		}
		else
		{
			m_textFavourNum.Value = TDWordsTable.GetValue("menu_common_lvMax");
		}
	}

	private void refreshRemainTimesUI()
	{
		TDWordsTable.GetValue("residual_code_pagegivegift_01");
		string value = TDGameTable.GetData("HERO_FAVORABILITY_GIFT_NUM").value;
		uint dailyGiftNum = AzurWorld.heroMgr.GetHeroByConfigId(heroID).dailyGiftNum;
		_remainNum = value.ToUInt() - dailyGiftNum;
		if (_remainNum == 0)
		{
			m_goCurValue1.Value = false;
			m_goCurValue2.Value = true;
		}
		else
		{
			m_goCurValue1.Value = true;
			m_goCurValue2.Value = false;
		}
		m_textCurValue1.Value = _remainNum.ToString();
		m_textCurValue2.Value = _remainNum.ToString();
		m_textAllValue.Value = "/" + value;
	}

	private void InitScene()
	{
		string obj = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(0uL, heroID)).uibackgroundGift[0];
		uiScene.SetData(heroID);
		string path = obj.Replace("UIScene", AppConfigManager.IsMobilePlatformForUI ? "UIScene/Mobile" : "UIScene/Standlone");
		m_sceneLoadReady = false;
		m_modelLoadReady = false;
		uiScene.SetOnModelLoadWaitOverCallback(onModelLoadWaitOver);
		uiScene.Generate(path).ToSyncAction(onSceneLoadWaitOver);
	}

	private void destroyScene()
	{
		m_sceneLoadReady = false;
		m_modelLoadReady = false;
		uiScene.Destroy();
	}

	private void onSceneLoadWaitOver(bool result = true)
	{
		m_sceneLoadReady = result;
		TryCloseCutinAfterLoad();
	}

	private void onModelLoadWaitOver(bool result = true)
	{
		m_modelLoadReady = result;
		TryCloseCutinAfterLoad();
	}

	private void TryCloseCutinAfterLoad()
	{
		if (m_sceneLoadReady && m_modelLoadReady)
		{
			uiScene.OnShow();
			UIManager.CloseCutin();
		}
	}

	private void SwitchDialogView(bool showDialog)
	{
		m_goDialogTxt.Value = showDialog;
		m_goMainContent.Value = !showDialog;
		m_goCurveBg.Value = !showDialog;
	}

	private void OnReceivePresent(EWorldEvent ev, VarList args)
	{
		m_showGiftingUX = true;
		refreshMainDataList();
		bool flag = args.GetBool(0);
		bool bFavor = args.GetBool(1);
		int heroId = args.GetInt(2);
		int favorability = args.GetInt(3);
		int num = args.GetInt(4);
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(heroID);
		bool bFavourLvChange = num < hero.favorabilityLevel;
		if (flag)
		{
			if (bFavourLvChange)
			{
				PlayFavorUpAnim(() =>
				{
					m_showGiftingUX = false;
					refreshFavorUI();
					ShowGiveDialogTxt(bFavor, () =>
					{
						RestoreMainContentIfOnMainPage();
					});
					ShowFavorabilityMsg(heroId, favorability);
				});
			}
			else
			{
				m_showGiftingUX = false;
				refreshFavorUI();
				ShowGiveDialogTxt(bFavor, () =>
				{
					RestoreMainContentIfOnMainPage();
				});
				ShowFavorabilityMsg(heroId, favorability);
			}
			return;
		}
		PlayGiveFurnitureAnims((float t) =>
		{
			if (bFavourLvChange)
			{
				PlayFavorUpAnim(() =>
				{
					m_showGiftingUX = false;
					ShowGiveDialogTxt(bFavor, () =>
					{
						RestoreMainContentIfOnMainPage();
					});
					ShowFavorabilityMsg(heroId, favorability);
				});
			}
			else
			{
				refreshFavorUI();
				m_showGiftingUX = false;
				ShowGiveDialogTxt(bFavor, () =>
				{
					RestoreMainContentIfOnMainPage();
				});
				ShowFavorabilityMsg(heroId, favorability);
			}
		});
	}

	private void ShowGiveDialogTxt(bool bFavor, EventCallback callback)
	{
		SwitchDialogView(showDialog: true);
		m_canPlayEntranceAudio = true;
		m_textHeroName.Value = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroID).name.value;
		releaseEntranceVoice();
		relaeseGivenVoice();
		if (bFavor)
		{
			giftGivenAudio = AudioManager.Play("Play_VO_System_" + heroID + "_PresentFavorite", null, callback);
			if (TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetData(heroID).presentFavorite != null)
			{
				m_textHeroVoice.Value = TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetData(heroID).presentFavorite.value;
			}
		}
		else
		{
			giftGivenAudio = AudioManager.Play("Play_VO_System_" + heroID + "_PresentNormal", null, callback);
			if (TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetData(heroID).presentNormal != null)
			{
				m_textHeroVoice.Value = $"<size=30>{TDBaseTable<TDCharVoiceWordsSystemTable, TDCharVoiceWordsSystem, int>.GetData(heroID).presentNormal.value}</size>";
			}
		}
	}

	private void PlayGiveFurnitureAnims(OnTimer callback)
	{
		UIManager.Open("pageHeroFurnitureGift");
		if (callback != null)
		{
			m_timer.AddTimerOnce("furnitureInfo", callback, 5f);
		}
	}

	private void ShowFavorabilityMsg(int heroId, int favorability)
	{
		if (favorability > 0)
		{
			TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroId);
			if (data != null)
			{
				FlymsgFavorability.FavorabilityMsg favorabilityMsg = new FlymsgFavorability.FavorabilityMsg();
				favorabilityMsg.targetTip = TDWordsTable.Get("ui_favor_add_target", data.name.value);
				favorabilityMsg.valueTip = TDWordsTable.Get("ui_favor_add_value", favorability);
				AzurWorld.FlymsgManager.Enqueue("favorability_flymsg", favorabilityMsg);
			}
		}
	}

	private void PlayFavorUpAnim(Action callback)
	{
		AudioManager.Play("Play_SFX_System_HUD_Bond_LevelUp");
		m_anim.Play("anim_heroes_givegift_levelup");
		m_timer.AddTimerOnce("FavorLvChangeStart", (float t) =>
		{
			SwitchDialogView(showDialog: true);
		}, 0.3f);
		m_timer.AddTimerOnce("FavorLvChangeTxt", (float t) =>
		{
			refreshFavorUI();
		}, 1f);
		m_timer.AddTimerOnce("FavorLvChangeEnd", (float t) =>
		{
			callback();
		}, 1.75f);
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(dealClose);
		_ = m_goDialogTxt.Value;
	}
}
