using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.VersionCheck;
using CriWare;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.Utility;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

namespace Azur.Gameplay.UI;

[CSPage("pageGachaShow")]
public class PageGachaShow : Page, IUpdateSystem, IEscSystem, IUISystem, ITopBarRefreshable
{
	private enum StateEnum
	{
		None,
		Playing,
		End
	}

	private struct MatItemData
	{
		public RewardItemInfo item;

		public bool isTransform;
	}

	private class ShowEntry
	{
		public RewardItemInfo mainItem;

		public List<RewardItemInfo> extraItems;

		public RewardItemInfo transformItem;
	}

	private enum PlayStateEnum
	{
		None,
		Timeline,
		Video,
		StaticResult,
		UI,
		End
	}

	protected const string ONCLICK_BTN_SKIP = "onclick_btnSkip";

	protected const string GO_STATIC_RESULT = "go_staticResult";

	protected const string CG_PATH = "cg_path";

	protected const string GO_BTN = "go_btn";

	protected const string BTN_SKIP = "btn_skip";

	protected const string GO_VIDEO_LINES = "go_videoLines";

	protected const string TXT_VIDEO_LINES = "txt_videoLines";

	protected const string TXT_NAME = "txt_name";

	protected const string BTN_SHOW_SKIP = "btn_showSkip";

	protected const string BTN_NEXT = "btn_next";

	protected const string IMG_STATIC = "img_static";

	protected const string GO_IMG_STATIC = "go_imgStatic";

	protected const string GO_CG = "go_cg";

	protected const string ELEMENT1 = "element1";

	protected const string ELEMENT2 = "element2";

	protected const string MODULE_PROFESSION = "module_profession";

	protected const string TXT_NAME_EN = "txt_nameEn";

	protected const string TXT_NAME_EN_COL = "txt_nameEnCol";

	protected const string IMG_BG_ROLE = "img_bgRole";

	protected const string IMG_LOGO = "img_logo";

	protected const string LIST_MAT = "list_mat";

	protected const string IMG_LOGO_COL = "img_logoCol";

	protected const string GO_CHARACTER = "go_character";

	protected const string GO_SOULESSENCE = "go_soulessence";

	protected const string GO_ROLE = "go_role";

	protected const string GO_SOUL = "go_soul";

	protected const string MODULE_SOUL_ESSENCE_CARD_VARIANT = "moduleSoulEssenceCardVariant";

	protected const string ONCLICK_BTN_SHARE = "onclick_btnShare";

	protected const string MODULE_VIDEO_LINES = "moduleVideoLines";

	protected const string GO_MASK = "go_mask";

	protected const string IMG_ROLE_TEX1 = "img_roleTex1";

	protected const string IMG_ROLE_TEX2 = "img_roleTex2";

	protected const string IMG_SOUL_TEX1 = "img_soulTex1";

	protected const string IMG_SOUL_TEX2 = "img_soulTex2";

	protected const string TXT_GET = "txt_get";

	protected const string GO_GROUP_BTN = "go_groupBtn";

	protected const string IMG_GACHA_ICON = "img_gachaIcon";

	protected const string BTN_GACHA = "btn_gacha";

	protected const string BTN_CONFIRM = "btn_confirm";

	protected LButtonBinderWrap<UnityAction> m_onclickBtnSkip;

	protected GameObjectBinderWrapBool m_goStaticResult;

	protected LPaintingScalerBinderWrap<string> m_cgPath;

	protected GameObjectBinderWrapBool m_goBtn;

	protected LButtonBinderWrap<UnityAction> m_btnSkip;

	protected GameObjectBinderWrapBool m_goVideoLines;

	protected GameObjectBinderWrapBool m_txtVideoLines;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LButtonBinderWrap<UnityAction> m_btnShowSkip;

	protected LButtonBinderWrap<UnityAction> m_btnNext;

	protected LImageBinderWrap<string> m_imgStatic;

	protected GameObjectBinderWrapBool m_goImgStatic;

	protected GameObjectBinderWrapBool m_goCg;

	protected UIBindingBinderWrap<CellHeroElement> m_element1;

	protected UIBindingBinderWrap<CellHeroElement> m_element2;

	protected UIBindingBinderWrap<ModuleHeroProfession> m_moduleProfession;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameEn;

	protected LTextMeshProUGUIBinderWrapColor m_txtNameEnCol;

	protected LImageBinderWrap<string> m_imgBgRole;

	protected LImageBinderWrap<string> m_imgLogo;

	protected LListBinderModuleWrap<CellGachaMatItem> m_listMat;

	protected LImageBinderWrapColor m_imgLogoCol;

	protected GameObjectBinderWrapBool m_goCharacter;

	protected GameObjectBinderWrapBool m_goSoulessence;

	protected GameObjectBinderWrapBool m_goRole;

	protected GameObjectBinderWrapBool m_goSoul;

	protected UIBindingBinderWrap<ModuleSoulEssenceCard> m_moduleSoulEssenceCardVariant;

	protected LButtonBinderWrap<UnityAction> m_onclickBtnShare;

	protected UIBindingBinderWrap<ModuleVideoLines> m_moduleVideoLines;

	protected GameObjectBinderWrapBool m_goMask;

	protected LImageBinderWrap<string> m_imgRoleTex1;

	protected LImageBinderWrap<string> m_imgRoleTex2;

	protected LImageBinderWrap<string> m_imgSoulTex1;

	protected LImageBinderWrap<string> m_imgSoulTex2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGet;

	protected GameObjectBinderWrapBool m_goGroupBtn;

	protected LImageBinderWrap<string> m_imgGachaIcon;

	protected LButtonBinderWrap<UnityAction> m_btnGacha;

	protected LButtonBinderWrap<UnityAction> m_btnConfirm;

	protected const string GO_LIST_MAT = "go_list_mat";

	protected const string BTN_SHARE = "btn_share";

	protected const string RECT_VIDEO = "rect_video";

	protected const string RECT_VIDEO_SOULESSESE = "rect_videoSoulessese";

	protected const string RECT_TIMELINE = "rect_timeline";

	protected const string RECT_STAR1 = "rect_star1";

	protected const string RECT_STAR2 = "rect_star2";

	protected const string RECT_STAR3 = "rect_star3";

	protected const string RECT_STAR4 = "rect_star4";

	protected const string RECT_STAR5 = "rect_star5";

	protected const string LOGO = "logo";

	protected const string GRA_TXT_NAME = "gra_txtName";

	protected const string ANIMATION = "animation";

	protected const string RECT_IMG_ROLE = "rect_imgRole";

	protected const string RECT_PREFAB_ROLE = "rect_prefabRole";

	protected const string RECT_ROLE_DISTANCE = "rect_roleDistance";

	protected const string GO_VIDEO = "go_video";

	protected RectTransform m_goListMat;

	protected RectTransform m_btnShare;

	protected RectTransform m_rectVideo;

	protected RectTransform m_rectVideoSoulessese;

	protected RectTransform m_rectTimeline;

	protected RectTransform m_rectStar1;

	protected RectTransform m_rectStar2;

	protected RectTransform m_rectStar3;

	protected RectTransform m_rectStar4;

	protected RectTransform m_rectStar5;

	protected LStatusCtrl m_logo;

	protected LUIGradient m_graTxtName;

	protected Animation m_animation;

	protected RectTransform m_rectImgRole;

	protected RectTransform m_rectPrefabRole;

	protected RectTransform m_rectRoleDistance;

	protected RectTransform m_goVideo;

	private int mPoolId;

	private StateEnum m_curState;

	private Queue<ShowEntry> m_result = new Queue<ShowEntry>();

	private ShowEntry m_curPlayData;

	private List<MatItemData> m_matItems = new List<MatItemData>();

	private bool m_isObtainMode;

	private Action m_obtainCloseCallback;

	private bool m_pendingObtainFirstStep;

	private StateMachine m_machine;

	private List<RectTransform> m_listStar = new List<RectTransform>();

	private GachaShowOptions gachaShowOptions;

	private int m_curRarity;

	private int m_curItemType;

	private bool isHidding;

	private bool m_preparingNext;

	private int m_prepareNextRequestId;

	private const string PREPARE_NEXT_TIMEOUT_TIMER = "PrepareNextTimeout";

	private const float PREPARE_NEXT_TIMEOUT = 0.5f;

	private AudioSourceWrap m_obtainVoiceWrap;

	private WaitComponent m_wait;

	private const string BOTTOM_GROUP_SHOW_CLOSE = "ShowClose";

	private UIInputActionBinding m_inputActionBinding;

	private string m_lastPlayedAnimClip;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goListMat = bind.GetComponent<RectTransform>("go_list_mat");
		m_btnShare = bind.GetComponent<RectTransform>("btn_share");
		m_rectVideo = bind.GetComponent<RectTransform>("rect_video");
		m_rectVideoSoulessese = bind.GetComponent<RectTransform>("rect_videoSoulessese");
		m_rectTimeline = bind.GetComponent<RectTransform>("rect_timeline");
		m_rectStar1 = bind.GetComponent<RectTransform>("rect_star1");
		m_rectStar2 = bind.GetComponent<RectTransform>("rect_star2");
		m_rectStar3 = bind.GetComponent<RectTransform>("rect_star3");
		m_rectStar4 = bind.GetComponent<RectTransform>("rect_star4");
		m_rectStar5 = bind.GetComponent<RectTransform>("rect_star5");
		m_logo = bind.GetComponent<LStatusCtrl>("logo");
		m_graTxtName = bind.GetComponent<LUIGradient>("gra_txtName");
		m_animation = bind.GetComponent<Animation>("animation");
		m_rectImgRole = bind.GetComponent<RectTransform>("rect_imgRole");
		m_rectPrefabRole = bind.GetComponent<RectTransform>("rect_prefabRole");
		m_rectRoleDistance = bind.GetComponent<RectTransform>("rect_roleDistance");
		m_goVideo = bind.GetComponent<RectTransform>("go_video");
		m_onclickBtnSkip = new LButtonBinderWrap<UnityAction>("onclick_btnSkip", bind);
		m_goStaticResult = new GameObjectBinderWrapBool("go_staticResult", bind);
		m_cgPath = new LPaintingScalerBinderWrap<string>("cg_path", bind);
		m_goBtn = new GameObjectBinderWrapBool("go_btn", bind);
		m_btnSkip = new LButtonBinderWrap<UnityAction>("btn_skip", bind);
		m_goVideoLines = new GameObjectBinderWrapBool("go_videoLines", bind);
		m_txtVideoLines = new GameObjectBinderWrapBool("txt_videoLines", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_btnShowSkip = new LButtonBinderWrap<UnityAction>("btn_showSkip", bind);
		m_btnNext = new LButtonBinderWrap<UnityAction>("btn_next", bind);
		m_imgStatic = new LImageBinderWrap<string>("img_static", bind);
		m_goImgStatic = new GameObjectBinderWrapBool("go_imgStatic", bind);
		m_goCg = new GameObjectBinderWrapBool("go_cg", bind);
		m_element1 = new UIBindingBinderWrap<CellHeroElement>("element1", bind, this);
		m_element2 = new UIBindingBinderWrap<CellHeroElement>("element2", bind, this);
		m_moduleProfession = new UIBindingBinderWrap<ModuleHeroProfession>("module_profession", bind, this);
		m_txtNameEn = new LTextMeshProUGUIBinderWrap<string>("txt_nameEn", bind);
		m_txtNameEnCol = new LTextMeshProUGUIBinderWrapColor("txt_nameEnCol", bind);
		m_imgBgRole = new LImageBinderWrap<string>("img_bgRole", bind);
		m_imgLogo = new LImageBinderWrap<string>("img_logo", bind);
		m_listMat = new LListBinderModuleWrap<CellGachaMatItem>("list_mat", bind, this);
		m_imgLogoCol = new LImageBinderWrapColor("img_logoCol", bind);
		m_goCharacter = new GameObjectBinderWrapBool("go_character", bind);
		m_goSoulessence = new GameObjectBinderWrapBool("go_soulessence", bind);
		m_goRole = new GameObjectBinderWrapBool("go_role", bind);
		m_goSoul = new GameObjectBinderWrapBool("go_soul", bind);
		m_moduleSoulEssenceCardVariant = new UIBindingBinderWrap<ModuleSoulEssenceCard>("moduleSoulEssenceCardVariant", bind, this);
		m_onclickBtnShare = new LButtonBinderWrap<UnityAction>("onclick_btnShare", bind);
		m_moduleVideoLines = new UIBindingBinderWrap<ModuleVideoLines>("moduleVideoLines", bind, this);
		m_goMask = new GameObjectBinderWrapBool("go_mask", bind);
		m_imgRoleTex1 = new LImageBinderWrap<string>("img_roleTex1", bind);
		m_imgRoleTex2 = new LImageBinderWrap<string>("img_roleTex2", bind);
		m_imgSoulTex1 = new LImageBinderWrap<string>("img_soulTex1", bind);
		m_imgSoulTex2 = new LImageBinderWrap<string>("img_soulTex2", bind);
		m_txtGet = new LTextMeshProUGUIBinderWrap<string>("txt_get", bind);
		m_goGroupBtn = new GameObjectBinderWrapBool("go_groupBtn", bind);
		m_imgGachaIcon = new LImageBinderWrap<string>("img_gachaIcon", bind);
		m_btnGacha = new LButtonBinderWrap<UnityAction>("btn_gacha", bind);
		m_btnConfirm = new LButtonBinderWrap<UnityAction>("btn_confirm", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_element1.Dispose();
		m_element2.Dispose();
		m_moduleProfession.Dispose();
		m_listMat.Dispose();
		m_moduleSoulEssenceCardVariant.Dispose();
		m_moduleVideoLines.Dispose();
	}

	public override void Created()
	{
		UIManager.PausePriorityQueue();
		m_machine = new StateMachine(this);
		m_machine.AddNode<FsmGachaShowTimeline>();
		m_machine.AddNode<FsmGachaShowVideo>();
		m_machine.AddNode<FsmGachaShowStaticResult>();
		m_machine.AddNode<FsmGachaShowUI>();
		m_machine.AddNode<FsmGachaShowEnd>();
		m_btnShowSkip.Add = OnClickShowSkip;
		m_btnSkip.Add = OnClickSkip;
		m_btnNext.Add = OnClickNext;
		m_onclickBtnShare.Add = OnClickShare;
		m_btnGacha.Add = OnClickGacha;
		m_btnConfirm.Add = OnClickConfirm;
		SetShareBtnEnabled(enabled: false);
		m_goGroupBtn.Value = false;
		m_listMat.SetOnAddAction(OnAddCellGachaMatItem);
		m_listStar.Add(m_rectStar1);
		m_listStar.Add(m_rectStar2);
		m_listStar.Add(m_rectStar3);
		m_listStar.Add(m_rectStar4);
		m_listStar.Add(m_rectStar5);
		m_goStaticResult.Value = false;
		BindDataComponent bindDataComponent = new BindDataComponent();
		bindDataComponent.Initialize(gameObject);
		m_logo.Bind(bindDataComponent);
		m_inputActionBinding = bindDataComponent.GetComponent<UIInputActionBinding>("UIInputActionBinding");
	}

	public override void Destroy()
	{
		UIManager.ResumePriorityQueue();
		base.Destroy();
		m_btnShowSkip.Remove = OnClickShowSkip;
		m_btnSkip.Remove = OnClickSkip;
		m_btnNext.Remove = OnClickNext;
		m_onclickBtnShare.Remove = OnClickShare;
		m_btnGacha.Remove = OnClickGacha;
		m_btnConfirm.Remove = OnClickConfirm;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void RefreshPagePanel()
	{
		base.RefreshPagePanel();
		RefreshShowOptions();
	}

	private void RefreshShowOptions()
	{
		UISceneManager.SetSceneVisible();
		if (options is PageGachaShowShowOptions data)
		{
			OnPreOpenGacha(data);
		}
		else if (options is PageGachaShowObtainOptions data2)
		{
			OnPreOpenObtain(data2);
		}
		bool flag = VersionCheckHelper.IsInLineReviewState();
		m_btnShare.SetActive(!flag);
	}

	private void SetupCommonShowOptions()
	{
		gachaShowOptions = new GachaShowOptions();
		if (gachaShowOptions.rarityOrder == null)
		{
			gachaShowOptions.rarityOrder = new List<int>();
		}
		gachaShowOptions.rarityOrder.Clear();
		gachaShowOptions.timelineRoot = m_rectTimeline.transform;
		gachaShowOptions.videoRoot = m_goVideo.transform;
		gachaShowOptions.onTimelinLoaded = OnTimelineLoaded;
		gachaShowOptions.onTimelinePlayEnd = OnTimelinePlayEnd;
		gachaShowOptions.onShowStaticResult = OnShowStaticResult;
		gachaShowOptions.onShowUI = OnShowUI;
		gachaShowOptions.showSkip = ShowSkip;
		gachaShowOptions.showMask = (bool show) =>
		{
			m_goMask.Value = show;
		};
		gachaShowOptions.moduleVideoLines = m_moduleVideoLines.Value;
		m_moduleVideoLines.Value.Hide();
		gachaShowOptions.uIEntity = this;
	}

	private void OnPreOpenGacha(PageGachaShowShowOptions data)
	{
		ResetGachaShowState();
		m_isObtainMode = false;
		int num = 0;
		mPoolId = data.poolId;
		m_goGroupBtn.Value = false;
		UpdateGachaIcon();
		SetupCommonShowOptions();
		gachaShowOptions.showMask?.Invoke(obj: true);
		bool hasBlueGoldUpgrade = false;
		bool hasPurpleGoldUpgrade = false;
		if (data.gachas != null)
		{
			CheckUpgradeSurprise(data.gachas, data.isGuaranteeTriggered, ref hasBlueGoldUpgrade, ref hasPurpleGoldUpgrade);
			gachaShowOptions.isBlueGoldUpgrad = hasBlueGoldUpgrade;
			gachaShowOptions.isPurpleGoldUpgrad = hasPurpleGoldUpgrade;
			for (int i = 0; i < data.gachas.Count; i++)
			{
				int item = 0;
				m_result.Enqueue(ToShowEntry(data.gachas.get_Item(i)));
				if (data.gachas.get_Item(i).mainItem.itemType == 1)
				{
					TDHero data2 = TDBaseTable<TDHeroTable, TDHero, int>.GetData((int)data.gachas.get_Item(i).mainItem.itemId);
					num = ((data2.rarity > num) ? data2.rarity : num);
					item = data2.rarity;
				}
				else if (data.gachas.get_Item(i).mainItem.itemType == 9)
				{
					TDSoulessence data3 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData((int)data.gachas.get_Item(i).mainItem.itemId);
					num = ((data3.rarity > num) ? data3.rarity : num);
					item = data3.rarity;
				}
				gachaShowOptions.rarityOrder.Add(item);
			}
		}
		gachaShowOptions.rarityOrder.Sort((int a, int b) => b.CompareTo(a));
		string text = "Gacha_sc_basic";
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			string text2 = "Gacha_sc_basic_mobile";
			string address = "Assets/Arts/Timeline/F60/Gacha/" + text2 + "/pre_gacha_sc_basic.prefab";
			if (AssetManager.Instance.HasAsset(address))
			{
				text = text2;
			}
			else
			{
				MJLog.LogError("抽卡手机包资源不存在！");
			}
		}
		string timelinePath = "Assets/Arts/Timeline/F60/Gacha/" + text + "/pre_gacha_sc_basic.prefab";
		string text3 = "Assets/Arts/Timeline/F60/Gacha/" + text + "/pre_gacha_sc_basic_2.prefab";
		if (hasBlueGoldUpgrade | hasPurpleGoldUpgrade)
		{
			timelinePath = text3;
		}
		gachaShowOptions.timelinePath = timelinePath;
		gachaShowOptions.rarity = num;
		gachaShowOptions.isTen = data.gachas.Count == 10;
		m_machine.SetBlackboardValue("GachaShowOptions", gachaShowOptions);
		m_wait = AddComponent<WaitComponent>();
		if (string.IsNullOrEmpty(m_machine.CurrentNode))
		{
			m_machine.Run<FsmGachaShowTimeline>();
		}
		else
		{
			m_machine.ChangeState<FsmGachaShowTimeline>();
		}
		m_curState = StateEnum.Playing;
	}

	private void ResetGachaShowState()
	{
		StopTimer("ShowAnimTimer");
		StopTimer("HideAnimTimer");
		StopTimer("ObtainVoiceTimer");
		m_animation?.Stop();
		m_lastPlayedAnimClip = null;
		if (m_curPlayData != null)
		{
			m_obtainVoiceWrap.Stop();
			AudioManager.FreeSource(m_obtainVoiceWrap);
		}
		if (gachaShowOptions != null)
		{
			gachaShowOptions.runtimeVideoBgmSoundWrap.Stop();
			gachaShowOptions.runtimeVideoSoundWrap.Stop();
			AudioManager.FreeSource(gachaShowOptions.runtimeVideoBgmSoundWrap);
			AudioManager.FreeSource(gachaShowOptions.runtimeVideoSoundWrap);
		}
		m_result.Clear();
		m_matItems.Clear();
		m_listMat.Count = 0;
		m_curPlayData = null;
		m_curState = StateEnum.None;
		m_curRarity = 0;
		m_curItemType = 0;
		m_preparingNext = false;
		m_prepareNextRequestId++;
		StopTimer("PrepareNextTimeout");
		m_pendingObtainFirstStep = false;
		isHidding = false;
		m_goStaticResult.Value = false;
		m_goGroupBtn.Value = false;
		m_goBtn.Value = false;
		gachaShowOptions?.showMask?.Invoke(obj: false);
		SetShareBtnEnabled(enabled: false);
		m_moduleVideoLines.Value.Hide();
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: false);
		AzurWorld.IntegrateMgr.TopBarModule.SetLeftBgVisible(isShow: false);
	}

	private void OnPreOpenObtain(PageGachaShowObtainOptions data)
	{
		ResetGachaShowState();
		m_isObtainMode = true;
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: false);
		AzurWorld.IntegrateMgr.TopBarModule.SetLeftBgVisible(isShow: false);
		m_goGroupBtn.Value = false;
		m_imgGachaIcon.Value = string.Empty;
		m_obtainCloseCallback = data.onClose;
		SetupCommonShowOptions();
		gachaShowOptions.showMask?.Invoke(obj: true);
		gachaShowOptions.timelinePath = "";
		gachaShowOptions.isTen = false;
		gachaShowOptions.isObtainMode = true;
		int num = 0;
		HashSet<long> hashSet = new HashSet<long>();
		if (data.items != null)
		{
			foreach (RewardItemInfo item2 in data.items)
			{
				if (item2 == null)
				{
					continue;
				}
				int rarity;
				if (item2.itemType == 1)
				{
					TDHero data2 = TDBaseTable<TDHeroTable, TDHero, int>.GetData((int)item2.itemId);
					if (data2 == null)
					{
						continue;
					}
					rarity = data2.rarity;
				}
				else
				{
					if (item2.itemType != 9)
					{
						continue;
					}
					TDSoulessence data3 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData((int)item2.itemId);
					if (data3 == null)
					{
						continue;
					}
					rarity = data3.rarity;
				}
				if (rarity >= 3)
				{
					long item = (long)(((ulong)item2.itemType << 32) | item2.itemId);
					if (hashSet.Add(item))
					{
						m_result.Enqueue(new ShowEntry
						{
							mainItem = item2
						});
						num = ((rarity > num) ? rarity : num);
					}
				}
			}
		}
		gachaShowOptions.rarity = num;
		m_machine.SetBlackboardValue("GachaShowOptions", gachaShowOptions);
		if (m_result.Count == 0)
		{
			gachaShowOptions.showMask?.Invoke(obj: false);
			Action obtainCloseCallback = m_obtainCloseCallback;
			m_obtainCloseCallback = null;
			UIManager.Close("pageGachaShow");
			obtainCloseCallback?.Invoke();
		}
		else
		{
			m_machine.Run<FsmGachaShowEnd>();
			m_curState = StateEnum.Playing;
			m_pendingObtainFirstStep = true;
		}
	}

	private ShowEntry ToShowEntry(GachaResult gacha)
	{
		return new ShowEntry
		{
			mainItem = gacha.mainItem,
			extraItems = gacha.extraItems,
			transformItem = gacha.transformItem
		};
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_pendingObtainFirstStep)
		{
			m_pendingObtainFirstStep = false;
			OnUpdate(0f);
		}
		else if (m_animation != null && !string.IsNullOrEmpty(m_lastPlayedAnimClip))
		{
			AnimationState animationState = m_animation.get_Item(m_lastPlayedAnimClip);
			if (animationState != null)
			{
				m_animation.Play(m_lastPlayedAnimClip);
				animationState.normalizedTime = 1f;
				m_animation.Sample();
			}
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_preparingNext = false;
		m_prepareNextRequestId++;
		StopTimer("PrepareNextTimeout");
		m_machine.ChangeState<FsmGachaShowEnd>();
		UISceneManager.SetSceneVisible();
		Action obtainCloseCallback = m_obtainCloseCallback;
		m_obtainCloseCallback = null;
		obtainCloseCallback?.Invoke();
		AzurWorld.IntegrateMgr.TopBarModule.SetLeftBgVisible(isShow: true);
	}

	public void OnUpdate(float time)
	{
		if (m_machine == null)
		{
			return;
		}
		m_machine.Update();
		if (!(m_machine.CurrentNode == typeof(FsmGachaShowEnd).FullName) || m_preparingNext)
		{
			return;
		}
		if (m_result.Count > 0)
		{
			m_preparingNext = true;
			int requestId = ++m_prepareNextRequestId;
			gachaShowOptions.showMask?.Invoke(obj: true);
			m_curPlayData = m_result.Dequeue();
			NewOrResetTimer("PrepareNextTimeout", (float _) =>
			{
				OnNextResultReady(requestId);
			}, 0.5f);
			SetGachaResultData(() =>
			{
				OnNextResultReady(requestId);
			});
		}
		else
		{
			m_curState = StateEnum.End;
		}
	}

	private void OnNextResultReady(int requestId)
	{
		if (m_preparingNext && requestId == m_prepareNextRequestId)
		{
			m_preparingNext = false;
			StopTimer("PrepareNextTimeout");
			if (m_machine != null && m_machine.CurrentNode == typeof(FsmGachaShowEnd).FullName)
			{
				m_machine.ChangeState<FsmGachaShowVideo>();
			}
		}
	}

	private void SetGachaResultData(Action onReady)
	{
		int num = 0;
		gachaShowOptions.Reset();
		gachaShowOptions.itemId = (int)m_curPlayData.mainItem.itemId;
		gachaShowOptions.itemType = (int)m_curPlayData.mainItem.itemType;
		m_matItems.Clear();
		if (m_curPlayData.extraItems != null)
		{
			HashSet<int> gradeUpItemIds = null;
			TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData((int)m_curPlayData.mainItem.itemId);
			if (data != null && data.gradeUpItem != null)
			{
				gradeUpItemIds = new HashSet<int>();
				foreach (List<int> item in data.gradeUpItem)
				{
					if (item != null && item.Count > 0)
					{
						gradeUpItemIds.Add(item.get_Item(0));
					}
				}
			}
			m_curPlayData.extraItems.Sort((RewardItemInfo a, RewardItemInfo b) =>
			{
				bool flag = gradeUpItemIds != null && gradeUpItemIds.Contains((int)a.itemId);
				bool flag2 = gradeUpItemIds != null && gradeUpItemIds.Contains((int)b.itemId);
				return (flag != flag2) ? ((!flag) ? 1 : (-1)) : 0;
			});
			foreach (RewardItemInfo extraItem in m_curPlayData.extraItems)
			{
				m_matItems.Add(new MatItemData
				{
					item = extraItem,
					isTransform = false
				});
			}
		}
		if (m_curPlayData.transformItem != null)
		{
			m_matItems.Add(new MatItemData
			{
				item = m_curPlayData.transformItem,
				isTransform = true
			});
		}
		m_listMat.Count = m_matItems.Count;
		string videoPath = "";
		string spinePath = "";
		string value = "";
		string value2 = "";
		int key = 0;
		string text = "Assets/ResourcesAssets/UI/Texture/CachaShow/";
		string format = "tex_gacha_show_{0}_{1}{2}";
		switch (m_curPlayData.mainItem.itemType)
		{
		case 1u:
		{
			TDHero data3 = TDBaseTable<TDHeroTable, TDHero, int>.GetData((int)m_curPlayData.mainItem.itemId);
			TDHeroClothing heroClothingData = TDHeroClothingTable.GetHeroClothingData(data3.id);
			key = data3.groups;
			if (heroClothingData.rowOffset != 0)
			{
				if (heroClothingData.gachaVideo != null && heroClothingData.gachaVideo.Length != 0)
				{
					videoPath = heroClothingData.gachaVideo[0];
				}
				if (heroClothingData.gachaSpine != null && heroClothingData.gachaSpine.Length != 0)
				{
					spinePath = heroClothingData.gachaSpine[0];
				}
				if (heroClothingData.avatarTexture != null)
				{
					if (heroClothingData.avatarTexture.Length > 8)
					{
						value = heroClothingData.avatarTexture[8];
					}
					if (heroClothingData.avatarTexture.Length > 10)
					{
						value2 = heroClothingData.avatarTexture[10];
					}
				}
			}
			num = data3.rarity;
			SetOffset(heroClothingData, num);
			if (num == 4)
			{
				gachaShowOptions.videoSoundPath = "Play_SFX_Timeline_Gacha_CHAR_" + data3.id;
				gachaShowOptions.videoLength = heroClothingData.gachaVideolength;
			}
			m_txtName.Value = data3.name.value;
			string arg2 = num switch
			{
				3 => "purple", 
				4 => "gold", 
				_ => "blue", 
			};
			m_imgRoleTex1.Value = text + string.Format(format, "chara", arg2, "1.png");
			m_imgRoleTex2.Value = text + string.Format(format, "chara", arg2, "2.png");
			break;
		}
		case 9u:
		{
			TDSoulessence data2 = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData((int)m_curPlayData.mainItem.itemId);
			num = data2.rarity;
			m_txtName.Value = data2.name.value;
			if (data2.video != null && data2.video.Length > 1)
			{
				videoPath = data2.video[1];
			}
			if (data2.cgPath != null && data2.cgPath.Length != 0)
			{
				spinePath = data2.cgPath[0];
			}
			if (data2.icon != null && data2.icon.Length > 2)
			{
				value = data2.icon[2];
			}
			if (num == 4)
			{
				gachaShowOptions.videoBgmSoundPath = data2.videoSound;
			}
			string arg = num switch
			{
				3 => "purple", 
				4 => "glod", 
				_ => "blue", 
			};
			m_imgSoulTex1.Value = text + string.Format(format, "soul", arg, "1.png");
			m_imgSoulTex2.Value = text + string.Format(format, "soul", arg, "2.png");
			key = TDGameTable.GetData("SOULESSENCE_GACHA_GROUP").intVal;
			break;
		}
		}
		if (m_isObtainMode)
		{
			m_txtGet.Value = TDWordsTable.Get((m_curPlayData.mainItem.itemType == 1) ? "ui_share_itemget_avatar" : "ui_share_itemget_soul");
		}
		else
		{
			m_txtGet.Value = TDWordsTable.Get("Gacha_pageGachaResult_1001");
		}
		TDGroups data4 = TDBaseTable<TDGroupsTable, TDGroups, int>.GetData(key);
		switch (num)
		{
		case 4:
			if (data4.icon != null && data4.icon.Length > 5)
			{
				m_imgLogo.Value = data4.icon[5];
			}
			break;
		case 3:
			if (data4.icon != null && data4.icon.Length > 4)
			{
				m_imgLogo.Value = data4.icon[4];
			}
			break;
		case 2:
			if (data4.icon != null && data4.icon.Length > 3)
			{
				m_imgLogo.Value = data4.icon[3];
			}
			break;
		}
		if (num > 2)
		{
			m_imgBgRole.Value = value;
		}
		(m_imgBgRole.bindData.obj as Component).gameObject.SetActive(num >= 3);
		m_imgStatic.Value = value2;
		m_txtNameEn.Value = ((m_curPlayData.mainItem.itemType == 1) ? "STRING OF MIND" : "STRING OF POWER");
		m_goCharacter.Value = m_curPlayData.mainItem.itemType == 1;
		m_goSoulessence.Value = m_curPlayData.mainItem.itemType == 9;
		SetElements(m_curPlayData.mainItem);
		SetResultData();
		HideResult();
		SetStar(num);
		SetColors(num);
		m_machine.SetBlackboardValue("GachaShowOptions", gachaShowOptions);
		m_curRarity = num;
		m_curItemType = (int)m_curPlayData.mainItem.itemType;
		SetVideo(num, videoPath, spinePath, onReady);
		if (m_curPlayData.mainItem.itemType != 9)
		{
			onReady?.Invoke();
		}
	}

	public void OnEsc()
	{
		OnClickSkip();
	}

	private void OnTimelineLoaded(PlayableDirector director)
	{
		if (director != null)
		{
			m_wait.WaitOver();
			gachaShowOptions.showMask?.Invoke(obj: false);
		}
	}

	private void OnTimelinePlayEnd()
	{
		m_machine.ChangeState<FsmGachaShowEnd>();
		OnUpdate(0f);
	}

	private void SetResultData()
	{
		_ = m_curPlayData;
	}

	private void HideResult()
	{
		m_goStaticResult.Value = false;
		ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange);
	}

	private void SetVideo(int rarity, string videoPath, string spinePath, Action onSoulLoaded)
	{
		gachaShowOptions.criManaMovieControllerForUI = ((m_curPlayData.mainItem.itemType == 1) ? m_rectVideo.GetComponent<CriManaMovieControllerForUI>() : m_rectVideoSoulessese.GetComponent<CriManaMovieControllerForUI>());
		if (rarity == 4)
		{
			gachaShowOptions.videoPath = videoPath;
		}
		else
		{
			gachaShowOptions.videoPath = "";
		}
		m_goRole.Value = m_curPlayData.mainItem.itemType == 1;
		m_goSoul.Value = m_curPlayData.mainItem.itemType == 9;
		if (m_curPlayData.mainItem.itemType == 1)
		{
			if (rarity == 4)
			{
				m_goCg.Value = true;
				m_cgPath.Value = spinePath;
				m_goImgStatic.Value = false;
			}
			else
			{
				m_goCg.Value = false;
				m_goImgStatic.Value = true;
			}
		}
		else
		{
			m_moduleSoulEssenceCardVariant.Value.InitModule((int)m_curPlayData.mainItem.itemId, isCanRotate: false, ModuleSoulEssenceCardType.Gacha, onSoulLoaded);
		}
	}

	private void SetStar(int rarity)
	{
		for (int i = 0; i < m_listStar.Count; i++)
		{
			m_listStar.get_Item(i).gameObject.SetActive(i < rarity + 1);
			Transform transform = m_listStar.get_Item(i).Find("star");
			if (transform != null)
			{
				transform.GetComponent<LImage>().LoadSprite($"Assets/Arts/UI/Page/CachaShow/tex_gacha_show_star_{rarity}");
			}
		}
	}

	private void SetColors(int rarity)
	{
		m_logo.changeStatusByName(rarity.ToString());
		string htmlString = "";
		string htmlString2 = "";
		string htmlString3 = "";
		switch (rarity)
		{
		case 4:
			htmlString = "#e0ab4b";
			htmlString2 = "#765246";
			htmlString3 = "#845d45";
			break;
		case 3:
			htmlString = "#9f56d7";
			htmlString2 = "#52476f";
			htmlString3 = "#644586";
			break;
		case 2:
			htmlString = "#4ab5e3";
			htmlString2 = "#444a73";
			htmlString3 = "#465883";
			break;
		}
		ColorUtility.TryParseHtmlString(htmlString, out var color);
		ColorUtility.TryParseHtmlString(htmlString2, out var color2);
		Gradient linearGradient = CustomColorUtility.GenerateGradientLinear(color, 1f, 0f, color2, 1f, 1f);
		m_graTxtName.LinearGradient = linearGradient;
		ColorUtility.TryParseHtmlString(htmlString3, out var color3);
		m_txtNameEnCol.Value = color3;
	}

	private void OnShowStaticResult()
	{
		m_goStaticResult.Value = true;
		gachaShowOptions.showMask?.Invoke(obj: false);
		m_goGroupBtn.Value = ShouldShowGachaButtonGroup();
		UpdateGachaResBar();
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(IsStaticResultStage());
		SetShareBtnEnabled(enabled: false);
		PlayShowAnim();
		AudioManager.Play((m_curRarity == 4) ? "Play_SFX_System_UI_Gacha_General_Reveal_Single_5" : "Play_SFX_System_UI_Gacha_General_Reveal_Single");
		if (m_curItemType == 1)
		{
			int heroId = (int)m_curPlayData.mainItem.itemId;
			NewOrResetTimer("ObtainVoiceTimer", (float t) =>
			{
				m_obtainVoiceWrap = AudioManager.Play($"Play_VO_System_{heroId}_Obtain");
			}, 1.32f);
		}
		_ = (bool)m_inputActionBinding;
	}

	private void OnShowUI()
	{
	}

	private void ShowSkip(bool show)
	{
		if (show && !IsSkipAllowedForSinglePull())
		{
			show = false;
		}
		m_goBtn.Value = show;
	}

	private bool IsSkipAllowedForSinglePull()
	{
		if (options is PageGachaShowShowOptions { gachas: not null } pageGachaShowShowOptions && pageGachaShowShowOptions.gachas.Count == 1)
		{
			if (m_machine != null)
			{
				return m_machine.CurrentNode == typeof(FsmGachaShowTimeline).FullName;
			}
			return false;
		}
		return true;
	}

	private void OnAddCellGachaMatItem(GameObject go, int index, bool isNew, CellGachaMatItem cell)
	{
		if (index < m_matItems.Count)
		{
			MatItemData matItemData = m_matItems.get_Item(index);
			cell.gameObject.SetActive(value: true);
			cell.SetData(matItemData.item, matItemData.isTransform);
		}
		else
		{
			cell.gameObject.SetActive(value: false);
		}
	}

	private void OnClickShowSkip()
	{
		if (m_curState == StateEnum.End)
		{
			ShowResult();
		}
		else if (IsSkipAllowedForSinglePull())
		{
			m_goBtn.Value = true;
		}
	}

	private void OnClickSkip()
	{
		if (m_preparingNext)
		{
			return;
		}
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: false);
		m_obtainVoiceWrap.Stop();
		AudioManager.FreeSource(m_obtainVoiceWrap);
		StopTimer("ObtainVoiceTimer");
		if (m_isObtainMode)
		{
			string currentNode = m_machine.CurrentNode;
			if (currentNode == typeof(FsmGachaShowVideo).FullName)
			{
				gachaShowOptions.runtimeVideoSoundWrap.Stop();
				gachaShowOptions.runtimeVideoBgmSoundWrap.Stop();
				m_machine.ChangeState<FsmGachaShowStaticResult>();
			}
			else if (currentNode == typeof(FsmGachaShowStaticResult).FullName)
			{
				OnClickNext();
			}
		}
		else if (options is PageGachaShowShowOptions { gachas: not null } pageGachaShowShowOptions && pageGachaShowShowOptions.gachas.Count == 1 && m_machine.CurrentNode == typeof(FsmGachaShowTimeline).FullName)
		{
			m_machine.ChangeState<FsmGachaShowEnd>();
			OnUpdate(0f);
		}
		else
		{
			if (m_result == null)
			{
				return;
			}
			bool flag = false;
			while (m_result.Count > 0)
			{
				ShowEntry showEntry = m_result.Peek();
				int num = 0;
				switch (showEntry.mainItem.itemType)
				{
				case 1u:
					num = TDBaseTable<TDHeroTable, TDHero, int>.GetData((int)showEntry.mainItem.itemId).rarity;
					break;
				case 9u:
					num = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData((int)showEntry.mainItem.itemId).rarity;
					break;
				}
				if (num == 4)
				{
					flag = true;
					m_machine.ChangeState<FsmGachaShowEnd>();
					OnUpdate(0f);
					break;
				}
				m_result.Dequeue();
			}
			if (!flag)
			{
				ShowResult();
			}
		}
	}

	private void OnClickShare()
	{
		bool oldSkip = m_goBtn.Value;
		bool oldGroupBtn = m_goGroupBtn.Value;
		ShowSkip(show: false);
		m_goGroupBtn.Value = false;
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: false);
		GachaUtil.CaptureAndOpenPhotoPreviewForGacha(mPoolId, Mathf.CeilToInt(rectTransform.rect.width), Mathf.CeilToInt(rectTransform.rect.height), new List<GameObject>
		{
			m_btnShare.gameObject,
			bind.GetComponent<RectTransform>("btn_next")?.gameObject,
			bind.GetComponent<RectTransform>("go_list_mat")?.gameObject
		}, () =>
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(IsStaticResultStage());
			if (oldSkip)
			{
				ShowSkip(show: true);
			}
			if (oldGroupBtn)
			{
				m_goGroupBtn.Value = ShouldShowGachaButtonGroup();
			}
		});
	}

	private bool ShouldShowGachaButtonGroup()
	{
		if (!m_isObtainMode && options is PageGachaShowShowOptions { gachas: not null } pageGachaShowShowOptions)
		{
			return pageGachaShowShowOptions.gachas.Count == 1;
		}
		return false;
	}

	private void UpdateGachaIcon()
	{
		m_imgGachaIcon.Value = string.Empty;
		TDGacha data = TDBaseTable<TDGachaTable, TDGacha, int>.GetData(mPoolId);
		if (!(data == null))
		{
			TDGachaType data2 = TDBaseTable<TDGachaTypeTable, TDGachaType, int>.GetData(data.gachaType);
			if (!(data2 == null))
			{
				ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(3, data2.costItem);
				m_imgGachaIcon.Value = ((itemConfig != null) ? itemConfig.icon : string.Empty);
			}
		}
	}

	private void UpdateGachaResBar()
	{
		if (m_isObtainMode)
		{
			return;
		}
		TDGacha data = TDBaseTable<TDGachaTable, TDGacha, int>.GetData(mPoolId);
		if (!(data == null))
		{
			TDGachaType data2 = TDBaseTable<TDGachaTypeTable, TDGachaType, int>.GetData(data.gachaType);
			if (data2.resourceBar != null && data2.resourceBar.Count != 0)
			{
				AzurWorld.IntegrateMgr.TopBarModule.SetResourcesByResList(data2.resourceBar.get_Item(0));
			}
		}
	}

	public void OnRefreshTopBar()
	{
		UpdateGachaResBar();
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(IsStaticResultStage());
	}

	private bool IsStaticResultStage()
	{
		if (!m_isObtainMode && options is PageGachaShowShowOptions { gachas: not null } pageGachaShowShowOptions && pageGachaShowShowOptions.gachas.Count == 1 && m_machine != null)
		{
			return m_machine.CurrentNode == typeof(FsmGachaShowStaticResult).FullName;
		}
		return false;
	}

	private void OnClickGacha()
	{
		if (ShouldShowGachaButtonGroup() && AzurWorld.GachaMgr.CanGacha(mPoolId))
		{
			int poolId = mPoolId;
			AzurWorld.GachaMgr.Gacha(poolId, 1, () =>
			{
				m_goGroupBtn.Value = false;
				gachaShowOptions.showMask?.Invoke(obj: true);
				SetShareBtnEnabled(enabled: false);
				AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: false);
			});
		}
	}

	private void OnClickConfirm()
	{
		m_goGroupBtn.Value = false;
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: false);
		OnClickNext();
	}

	private void OnClickNext()
	{
		if (isHidding)
		{
			return;
		}
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: false);
		StopTimer("ObtainVoiceTimer");
		m_obtainVoiceWrap.Stop();
		AudioManager.FreeSource(m_obtainVoiceWrap);
		if (m_curState == StateEnum.End)
		{
			ShowResult();
			return;
		}
		PlayHideAnim(() =>
		{
			m_machine.ChangeState<FsmGachaShowEnd>();
			OnUpdate(0f);
			if (m_curState == StateEnum.End)
			{
				ShowResult();
			}
		});
	}

	private void ShowResult()
	{
		StopTimer("HideAnimTimer");
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: false);
		UIManager.Close("pageGachaShow");
		if (!m_isObtainMode && options is PageGachaShowShowOptions pageGachaShowShowOptions)
		{
			PageGachaResultOptions pageGachaResultOptions = ClassManager.Get<PageGachaResultOptions>();
			pageGachaResultOptions.gachas = pageGachaShowShowOptions.gachas;
			pageGachaResultOptions.poolId = pageGachaShowShowOptions.poolId;
			if (pageGachaResultOptions.gachas != null && pageGachaResultOptions.gachas.Count == 10)
			{
				UIManager.Open("pageGachaResult", pageGachaResultOptions);
			}
		}
		gachaShowOptions.runtimeVideoBgmSoundWrap.Stop();
		gachaShowOptions.runtimeVideoSoundWrap.Stop();
		AudioManager.FreeSource(gachaShowOptions.runtimeVideoBgmSoundWrap);
		AudioManager.FreeSource(gachaShowOptions.runtimeVideoSoundWrap);
	}

	private void SetOffset(TDHeroClothing tDHeroClothing, int rarity)
	{
		if (tDHeroClothing == null)
		{
			return;
		}
		List<string> resourceoffset = tDHeroClothing.resourceoffset;
		RectTransform rectTransform = ((rarity == 4) ? m_rectPrefabRole : m_rectImgRole);
		if (resourceoffset == null || resourceoffset.Count == 0)
		{
			rectTransform.anchoredPosition = Vector2.zero;
			rectTransform.localScale = Vector2.one;
			m_rectRoleDistance.sizeDelta = new Vector2(325f, 0f);
			return;
		}
		foreach (string item in resourceoffset)
		{
			TDProfileImageOffset data = TDBaseTable<TDProfileImageOffsetTable, TDProfileImageOffset, VString>.GetData(item.ToVString());
			if (!(data == null))
			{
				if (data.offsetPos != null && data.offsetPos.Count >= 2)
				{
					rectTransform.anchoredPosition = new Vector2(data.offsetPos.get_Item(0), data.offsetPos.get_Item(1));
				}
				if (data.offsetScale != null && data.offsetScale.Count >= 2)
				{
					rectTransform.localScale = new Vector2(data.offsetScale.get_Item(0), data.offsetScale.get_Item(1));
				}
				if (data.distance != null && data.distance.Count >= 2)
				{
					m_rectRoleDistance.sizeDelta = new Vector2(data.distance.get_Item(0), data.distance.get_Item(1));
				}
			}
		}
	}

	private void SetElements(RewardItemInfo mainItem)
	{
		bool active = m_moduleProfession.Value.SetData((int)m_curPlayData.mainItem.itemId, (DataConst.ResType)m_curPlayData.mainItem.itemType);
		m_moduleProfession.Value.gameObject.SetActive(active);
		if (mainItem.itemType == 1)
		{
			List<TDElementType> elements = AzurWorld.heroMgr.GetElements((int)mainItem.itemId);
			int count = elements.Count;
			if (count >= 2)
			{
				m_element1.Value.gameObject.SetActive(value: true);
				m_element1.Value.SetData(elements.get_Item(0));
				m_element2.Value.gameObject.SetActive(value: true);
				m_element2.Value.SetData(elements.get_Item(1));
			}
			else if (count == 1)
			{
				m_element1.Value.gameObject.SetActive(value: true);
				m_element1.Value.SetData(elements.get_Item(0));
				m_element2.Value.gameObject.SetActive(value: false);
			}
			else
			{
				m_element1.Value.gameObject.SetActive(value: false);
				m_element2.Value.gameObject.SetActive(value: false);
			}
		}
		else
		{
			m_element1.Value.gameObject.SetActive(value: false);
			m_element2.Value.gameObject.SetActive(value: false);
		}
	}

	private string GetShowAnimName(int rarity, int itemType)
	{
		if (itemType == 1)
		{
			return rarity switch
			{
				4 => "anim_heroshow_hero_glod", 
				3 => "anim_heroshow_hero_purple", 
				_ => "", 
			};
		}
		return rarity switch
		{
			4 => "anim_heroshow_soul_glod", 
			3 => "anim_heroshow_soul_purple", 
			2 => "anim_heroshow_soul_blue", 
			_ => "", 
		};
	}

	private string GetHideAnimName(int rarity, int itemType)
	{
		if (itemType == 1)
		{
			return rarity switch
			{
				4 => "anim_heroshow_glod_hide", 
				3 => "anim_heroshow_purple_hide", 
				_ => "", 
			};
		}
		return rarity switch
		{
			4 => "anim_heroshow_glod_hide", 
			3 => "anim_heroshow_purple_hide", 
			2 => "anim_heroshow_blue_hide", 
			_ => "", 
		};
	}

	private void SetShareBtnEnabled(bool enabled)
	{
		LButton lButton = ((m_btnShare != null) ? m_btnShare.GetComponent<LButton>() : null);
		if (lButton != null)
		{
			lButton.enabled = enabled;
		}
	}

	private void PlayShowAnim()
	{
		if (m_animation == null)
		{
			SetShareBtnEnabled(enabled: true);
			return;
		}
		string showAnimName = GetShowAnimName(m_curRarity, m_curItemType);
		if (m_animation.GetClip(showAnimName) != null)
		{
			m_lastPlayedAnimClip = showAnimName;
			m_animation.Play(showAnimName);
			m_animation.Sample();
			float length = m_animation.GetClip(showAnimName).length;
			NewOrResetTimer("ShowAnimTimer", (float t) =>
			{
				SetShareBtnEnabled(enabled: true);
			}, length - 0.1f);
		}
		else
		{
			SetShareBtnEnabled(enabled: true);
		}
	}

	private void PlayHideAnim(Action onComplete)
	{
		isHidding = true;
		if (m_animation == null)
		{
			onComplete?.Invoke();
			return;
		}
		string hideAnimName = GetHideAnimName(m_curRarity, m_curItemType);
		if (m_animation.GetClip(hideAnimName) != null)
		{
			m_lastPlayedAnimClip = hideAnimName;
			m_animation.Play(hideAnimName);
			m_animation.Sample();
			float length = m_animation.GetClip(hideAnimName).length;
			float num = 1f / m_animation.GetClip(hideAnimName).frameRate;
			NewOrResetTimer("HideAnimTimer", (float t) =>
			{
				isHidding = false;
				onComplete?.Invoke();
			}, length + num);
		}
		else
		{
			onComplete?.Invoke();
		}
	}

	private void CheckUpgradeSurprise(List<GachaResult> results, bool isGuaranteeTriggered, ref bool hasBlueGoldUpgrade, ref bool hasPurpleGoldUpgrade)
	{
		if (results.Count > 0)
		{
			foreach (GachaResult result in results)
			{
				GachaSurprise gachaSurprise = result.gachaSurprise;
				if (gachaSurprise.surprise_type == GachaSurprise.SurpriseType.BlueToGold)
				{
					hasBlueGoldUpgrade = true;
				}
				if (gachaSurprise.surprise_type == GachaSurprise.SurpriseType.PurpleToGold)
				{
					hasPurpleGoldUpgrade = true;
				}
			}
			if (((results.Count > 1) & isGuaranteeTriggered) && (hasBlueGoldUpgrade | hasPurpleGoldUpgrade))
			{
				hasPurpleGoldUpgrade = true;
			}
			if (hasBlueGoldUpgrade & hasPurpleGoldUpgrade)
			{
				hasBlueGoldUpgrade = false;
			}
		}
		else
		{
			hasBlueGoldUpgrade = false;
			hasPurpleGoldUpgrade = false;
		}
	}
}
