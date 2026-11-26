using System;
using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Timeline;
using Azur.Gameplay.UI;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Setting;
using Lens.Gameplay.UI.Avatar;
using Lens.Gameplay.UI.CustomPlayer;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageCustomPlayer")]
public class PageCustomPlayer : Page, ICheckable, IEscSystem, IUISystem, ITopBarRefreshable, IUpdateSystem
{
	protected static class Const
	{
		public const string PRESET_URL_NAME = "presetHead";

		public const string MODULE_KEY_CUSTOM_ENTRANCE = "ModuleCustomEntrance";

		public const string AvatarPrefabMalePath = "AVATAR_PREFAB_PATH_MALE";

		public const string AvatarPrefabFemalePath = "AVATAR_PREFAB_PATH_FEMALE";

		public const string AnimationIn = "anim_customplayer_in";

		public const string AnimationBack = "anim_customplayer_show";

		public const string AnimationChangeSexMale = "anim_customplayer_changesex_male";

		public const string AnimationChangeSexFemale = "anim_customplayer_changesex_femalle";

		public const int DEFAULT_WARDROBE_SCENE = 3;

		public static IReadOnlyDictionary<int, PartTypeDataConfig> TabConfigs = new Dictionary<int, PartTypeDataConfig>
		{
			{
				12,
				new PartTypeDataConfig("SkinTab", 0, 4, hasStyle: true, "")
			},
			{
				6,
				new PartTypeDataConfig("HairTab", 5, 1, hasStyle: false, "00_hair_00")
			},
			{
				2,
				new PartTypeDataConfig("EarTab", 0, 3, hasStyle: true, "")
			},
			{
				1,
				new PartTypeDataConfig("ClothTab", 4, 5, hasStyle: false, "_cloth_p1_00")
			},
			{
				3,
				new PartTypeDataConfig("EyeTab", 4, 2, hasStyle: false, "_eyel_00")
			}
		};
	}

	private const string OnClick_Reset_Black = "onClick_reset_black";

	private const string OnClick_Change_Background = "onClick_change_bg";

	private const string OnClick_Confirm = "onClick_confirm";

	private const string OnClick_Random_Save = "onClick_Random_Save";

	private const string OnClick_Empty = "onClick_empty";

	private const string OnClick_Preset_Btn = "onClick_preset_btn";

	private const string OnClick_Outfit_Btn = "onClick_outfit_btn";

	private const string OnClick_Edit_Region = "onClick_Edit_Region";

	private const string OnClick_Edit_Region_Edit = "onClick_Edit_Region_Edit";

	protected const string ANIMATION = "animation";

	protected const string STATE_CTR = "state_ctr";

	protected const string CLOTHING_RECOMMEND_TITLE = "clothing_recommend_title";

	protected const string CLOTHING_RECOMMEND_SCROLL = "clothing_recommend_scroll";

	protected const string COMMON_RECOMMEND_TITLE = "common_recommend_title";

	protected const string COMMON_RECOMMEND_SCROLL = "common_recommend_scroll";

	protected const string COMMON_RECOMMEND_LAYOUTELEMENT = "common_recommend_layoutElement";

	protected const string COMMON_RECOMMEND_GRIDLAYOUT = "common_recommend_gridLayout";

	private const string NAV_AREA_ENTRANCE = "CustomPlayerEntrance";

	private const string NAV_AREA_MAIN = "MainCustomPlayerArea";

	private int m_curSex;

	private float m_curCamVal;

	private float m_targetCamVal;

	private float m_cacheCamVal;

	private float m_oldDragX;

	private InputAction m_gamepadStickAction;

	private const string COMMON_RSTICK_MOVE = "GamepadUI/Common_RStickMove";

	private const float GAMEPAD_ROTATE_SPEED = -90f;

	private int m_curType = -1;

	private int m_curRegion = -1;

	private bool m_curRightEye;

	private bool m_curSyncEye;

	private bool m_bBanEsc;

	private bool m_bShowEntrance = true;

	private bool m_isPrayPlaying;

	private bool m_bShowCustom;

	private bool m_isShowingOutfit;

	private CaptureConfig m_captureConfig;

	private List<int> m_styleIds = new List<int>();

	private List<int> m_colorIds = new List<int>();

	private List<int> m_presetColorIds = new List<int>();

	private List<int> m_clothingRecommendColorIds = new List<int>();

	private List<int> m_rightEyeColorIds = new List<int>();

	private bool m_curSelectClothing;

	private int m_curSelectItemIdx = -1;

	private bool m_curUsingClothing;

	private int m_usingItemIdx = -1;

	private bool m_curTryOnClothing;

	private int m_tryOnItemIdx = -1;

	private string[] loadStateNames = new string[1] { "Idle" };

	private int m_changeSexCount;

	private const int CHANGE_SEX_COUNT_CONDITION_ID = 15080;

	private bool closed;

	private ModelControl m_modelCtrl;

	private AvatarController m_presetAvatarCtrl;

	private AvatarData m_tempAvatarData;

	private AvatarData m_tempCustomAvatarData;

	private AvatarData m_initAvatarData;

	private ModuleCustomEntrance m_moduleCustomEntrance;

	private ModuleCustomRegionColor m_moduleCustomRegionColor;

	private IReadOnlyList<int> m_partTypeList;

	private TableComponent<ModulePartTab> m_partTabs;

	private TableComponent<CellWardrobeItem> m_itemListTable;

	private TableComponent<CellWardrobeItem> m_clothItemListTable;

	private ModulePresetSelection modulePresetSelection;

	private RectTransform m_BgListPanel;

	private CustomPlayerTimeline m_contextService;

	private TimerComponent m_timer;

	private WaitComponent m_wait;

	private RectTransform m_outfitTrans;

	private LTextMeshProUGUI m_outfitText;

	private LTextMeshProUGUI m_tabTitle;

	private ModuleChangeBg m_moduleChangeBg;

	private ModuleAvatarCapture m_moduleAvatarCapture;

	private CustomPlayerStore m_customPlayerStore = StoreManager.GetStore<CustomPlayerStore>();

	protected Animation m_animation;

	protected LUIStateController m_stateCtr;

	private bool m_oriSyncEye;

	private bool bIsSwitching;

	private int switchTimerId = -1;

	private bool _capturing;

	private string presetUrl = "";

	private Dictionary<string, string> urlData = new Dictionary<string, string>();

	public int Sex => m_curSex;

	public bool Check(UIOptions options)
	{
		if (AzurWorld.playerMgr.myPlayerData.mainControlType == EPlayerMainControlType.KiBoTransform)
		{
			return false;
		}
		return true;
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (options is PageCustomPlayerParams pageCustomPlayerParams)
		{
			m_curSex = pageCustomPlayerParams.sex;
			if (m_curSex == 0)
			{
				m_curSex = (int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex;
			}
			m_bShowEntrance = pageCustomPlayerParams.bShowEntrance;
			pageCustomPlayerParams.openCallback?.Invoke();
		}
		else
		{
			m_curSex = (int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_stateCtr = bind.GetComponent<LUIStateController>("state_ctr");
	}

	public override void Created()
	{
		UISceneManager.SetSceneVisible();
		UISceneManager.SetSceneVisible(UISceneManager.ESceneVisibleState.Hidden);
		UISceneManager.SetUISceneEntryType(EUISceneType.CustomPlayer);
		m_timer = AddComponent<TimerComponent>();
		modulePresetSelection = AddModule<ModulePresetSelection, GameObject>(this, bind.GetComponent<RectTransform>("modulePresetSelection").gameObject);
		modulePresetSelection.RegisterClickPresetEvent(OnClickPreset);
		m_moduleChangeBg = AddModule<ModuleChangeBg, GameObject>(this, bind.GetComponent<RectTransform>("ChangeBgModule")?.gameObject);
		m_moduleChangeBg?.SetSystemOnShelveKey(ESystemOnshelveKey.Wardrobe);
		m_moduleAvatarCapture = AddModule<ModuleAvatarCapture, GameObject>(this, bind.GetComponent<RectTransform>("moduleAvatarCaptureTrans").gameObject);
		m_partTabs = AddComponent<TableComponent<ModulePartTab>>();
		m_itemListTable = AddComponent<TableComponent<CellWardrobeItem>>();
		m_clothItemListTable = UIEntityRegistry.CreateAndAddEntity<TableComponent<CellWardrobeItem>>(this);
		bind.GetComponent<LList>("ContentList").onAddHandler = OnContentColorListAddHandler;
		bind.GetComponent<LList>("clothingContentList").onAddHandler = OnClothingContentColorListAddHandler;
		bind.GetComponent<LList>("RegionList").onAddHandler = OnRegionListAddHandler;
		m_BgListPanel = bind.GetComponent<RectTransform>("BgListPanel");
		m_moduleCustomEntrance = AddModule<ModuleCustomEntrance, GameObject>(this, bind.GetComponent<RectTransform>("ModuleCustomEntranceTrans")?.gameObject);
		m_moduleCustomRegionColor = AddModule<ModuleCustomRegionColor, GameObject>(this, bind.GetComponent<RectTransform>("ModuleCustomRegionColorTrans")?.gameObject);
		InitTimeline();
		m_wait = AddComponent<WaitComponent>();
		m_outfitTrans = bind.GetComponent<RectTransform>("OutfitTrans");
		m_outfitText = bind.GetComponent<LTextMeshProUGUI>("outfitSwitchTxt");
		m_tabTitle = bind.GetComponent<LTextMeshProUGUI>("tabTitle");
		m_animation = bind.GetComponent<Animation>("animation");
		m_stateCtr?.SetToUIState("entrance");
		ConfigureEntranceAreaBinding();
	}

	private void ConfigureEntranceAreaBinding()
	{
		if (inputActionBinding?.m_InputAreaBindConfigs != null)
		{
			inputActionBinding.m_InputAreaBindConfigs = inputActionBinding.m_InputAreaBindConfigs.Where((UIInputActionBinding.InputAreaBindConfig config) => config.bindType != EInputAreaBindType.Container || config.isPop || config.areaInfo == null || !config.areaInfo.isReplace || config.areaInfo.areaName != "MainCustomPlayerArea").ToArray();
		}
	}

	private void SyncPartTabGamepadArea()
	{
		if (!m_bShowEntrance && m_curType >= 0)
		{
			UIPageAreaStateMachine instance = UIPageAreaStateMachine.instance;
			if (instance.CurrentState is PageAreaState pageAreaState && !(pageAreaState.pageName != name) && !(pageAreaState.areaName != "CustomPlayerEntrance"))
			{
				instance.RequireSwitchArea(name, "MainCustomPlayerArea", isReplace: true, 0, 0);
			}
		}
	}

	public override void OnPreOpen()
	{
		UISceneManager.SetSceneVisible();
		UISceneManager.SetSceneVisible(UISceneManager.ESceneVisibleState.Hidden);
		UISceneManager.SetUISceneEntryType(EUISceneType.CustomPlayer);
		base.OnPreOpen();
		m_customPlayerStore.InitCustomPlaterData();
		RegisterEvents();
		InitUI();
		SetBtnStyle(isOutfit: false);
		AudioManager.Play("Play_Music_Dressing");
		GameSettingUtil.SetCaptureSetting();
		if (!m_bShowEntrance)
		{
			OnClickPartTab(m_partTypeList.get_Item(0));
		}
		m_moduleCustomEntrance.SetBtnsVisible(visible: false);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		closed = false;
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(OnBtnConfirmTopBar);
		PlayShowAnim("anim_customplayer_in", 1, () =>
		{
			m_moduleCustomEntrance.SetBtnsVisible(visible: true);
			navigationBinding?.ResetCurrentArea();
			navigationBinding?.SetSelectedIndex(0, 0);
		}).Forget();
		m_changeSexCount = 0;
	}

	public override void OnShow()
	{
		base.OnShow();
		RemoveSwitchTimer();
	}

	public override void OnHide()
	{
		base.OnHide();
		m_bShowCustom = false;
		m_bShowEntrance = false;
		m_curSelectClothing = false;
		m_curUsingClothing = false;
		m_curTryOnClothing = false;
		m_contextService.SetVisible(visible: false);
		m_customPlayerStore.DestroyCustomPlaterData();
		ResetBiologyElur();
	}

	public override void OnClose()
	{
		m_changeSexCount = 0;
		closed = true;
		RemoveSwitchTimer();
		GameSettingUtil.RevertCaptureSetting();
		UnregisterEvents();
		AudioManager.Play("Stop_Music_Dressing");
		AzurWorld.avatarMgr.ReleaseAvatarController(m_contextService.AvatarCtrl);
		m_modelCtrl = null;
		m_initAvatarData = null;
		m_tempAvatarData = null;
		ReleaseContextService();
		CameraManager.mainCamera.GetComponent<CinemachineBrain>().ManualUpdate();
		base.OnClose();
	}

	private void ReleaseContextService()
	{
		if (m_contextService != null)
		{
			m_contextService?.CancelFade();
			m_contextService?.Destroy();
			m_contextService = null;
		}
	}

	public override void Destroy()
	{
		m_clothItemListTable.Clear();
		UIEntityRegistry.ReleaseAndRemoveEntity(m_clothItemListTable);
		if (m_contextService != null)
		{
			AzurWorld.avatarMgr.ReleaseAvatarController(m_contextService.AvatarCtrl);
		}
		m_modelCtrl = null;
		m_initAvatarData = null;
		m_tempAvatarData = null;
		ReleaseContextService();
		base.Destroy();
		UISceneManager.SetSceneVisible();
	}

	public void OnEsc()
	{
		if (!m_bBanEsc)
		{
			OnBtnConfirmTopBar();
		}
	}

	private void RegisterEvents()
	{
		LDragButton component = bind.GetComponent<LDragButton>("DragBtn");
		component.onDragBegin.AddListener((Vector2 pos) =>
		{
			m_oldDragX = pos.x;
		});
		component.onDrag.AddListener((Vector2 pos) =>
		{
			float num = m_oldDragX - pos.x;
			if (m_contextService != null && m_contextService.BiologyAvatar != null)
			{
				BiologyAvatar biologyAvatar = m_contextService.BiologyAvatar;
				Vector3 localEulerAngles = biologyAvatar.transform.localEulerAngles;
				localEulerAngles.y += num;
				biologyAvatar.transform.localEulerAngles = localEulerAngles;
			}
			m_oldDragX = pos.x;
		});
		InitGamepadRotate();
		bind.GetComponent<LToggle>("eyeToggle").onValueChanged.AddListener(OnEyeToggle);
		bind.GetComponent<LToggle>("SyncToggle").onValueChanged.AddListener(OnSyncToggle);
		bind.SetAction("onClick_confirm", OnBtnConfirm);
		bind.SetAction("onClick_reset_black", OnClickReset);
		bind.SetAction("onClick_change_bg", OnClickChangeBg);
		bind.SetAction("onClick_empty", OnClickEmpty);
		bind.SetAction("onClick_preset_btn", OnClickPresetBtn);
		bind.SetAction("onClick_outfit_btn", OnClickOutfit);
		bind.SetAction("onClick_Random_Save", RandomSavePreset);
		bind.SetAction("onClick_Edit_Region", OnClickEditRegionColor);
		bind.SetAction("onClick_Edit_Region_Edit", OnClickEditRegionColor);
		if (inputActionBinding != null)
		{
			inputActionBinding.OnInitFinished += SyncPartTabGamepadArea;
		}
		UIPageAreaStateMachine.instance.AddKeyListener(name, "MainCustomPlayerArea", EInputKeyType.ECommonPrevTab, OnSelectPrevTab);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "MainCustomPlayerArea", EInputKeyType.ECommonNextTab, OnSelectNextTab);
	}

	private void UnregisterEvents()
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.OnInitFinished -= SyncPartTabGamepadArea;
		}
		bind.GetComponent<LToggle>("eyeToggle").onValueChanged.RemoveListener(OnEyeToggle);
		bind.GetComponent<LToggle>("SyncToggle").onValueChanged.RemoveListener(OnSyncToggle);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "MainCustomPlayerArea", EInputKeyType.ECommonPrevTab, OnSelectPrevTab);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "MainCustomPlayerArea", EInputKeyType.ECommonNextTab, OnSelectNextTab);
	}

	private void InitGamepadRotate()
	{
		InputActionAsset inputActionAsset = InputManager.PlayerInput?.actions;
		if ((bool)inputActionAsset)
		{
			m_gamepadStickAction = inputActionAsset.FindAction("GamepadUI/Common_RStickMove");
		}
	}

	public void OnUpdate(float time)
	{
		if (InputManager.IsEnableGamePad && m_gamepadStickAction != null && m_contextService != null && !(m_contextService.BiologyAvatar == null))
		{
			Vector2 vector = m_gamepadStickAction.ReadValue<Vector2>();
			float defaultDeadzoneMin = InputSystem.settings.defaultDeadzoneMin;
			if (!(Mathf.Abs(vector.x) < defaultDeadzoneMin))
			{
				BiologyAvatar biologyAvatar = m_contextService.BiologyAvatar;
				Vector3 localEulerAngles = biologyAvatar.transform.localEulerAngles;
				localEulerAngles.y += vector.x * -90f * time;
				biologyAvatar.transform.localEulerAngles = localEulerAngles;
			}
		}
	}

	private void InitTimeline()
	{
		if (m_contextService == null)
		{
			InitAvatarData(applyToAvatar: false);
			m_contextService = AddModule<CustomPlayerTimeline>(this);
			m_contextService.Init(InitModel, m_tempAvatarData);
		}
		else
		{
			m_contextService.SetVisible(visible: true);
			InitAvatarData();
			InitModel();
		}
	}

	private void InitModel()
	{
		UISceneManager.SetSceneVisible(UISceneManager.ESceneVisibleState.Hidden);
		m_wait.WaitOver();
		m_contextService?.CancelFade();
	}

	private void InitAvatarData(bool applyToAvatar = true)
	{
		AvatarData selfData = AzurWorld.avatarMgr.GetSelfData();
		if (selfData.Sex != m_curSex)
		{
			m_initAvatarData = GetAvatarDataBySex(m_curSex);
			m_initAvatarData.CopyClothesFrom(selfData);
		}
		else
		{
			m_initAvatarData = selfData.Clone();
		}
		if (m_tempAvatarData == null)
		{
			m_tempAvatarData = m_initAvatarData.Clone();
		}
		m_tempAvatarData.ClearClothes();
		if (m_isShowingOutfit)
		{
			m_tempAvatarData.CopyClothesFrom(m_initAvatarData);
			if (selfData.Sex != m_curSex)
			{
				foreach (KeyValuePair<int, List<int>> item in m_tempAvatarData.ClothesDict)
				{
					if (item.Key != 1)
					{
						continue;
					}
					foreach (int item2 in item.Value)
					{
						m_tempAvatarData.ResetClothColorDic(item2);
						m_tempAvatarData.ResetClothColorFormulaDic(item2);
					}
				}
			}
		}
		if (applyToAvatar)
		{
			m_contextService?.AvatarCtrl?.SetAvatarData(m_tempAvatarData, AnimatorControllerType.UIPreview);
		}
	}

	private void InitUI()
	{
		if (m_bShowEntrance)
		{
			RefreshUIStateView();
		}
		m_partTypeList = TDGameTable.QueryList(ConstType.AVATAR_TYPE);
		int num = 0;
		foreach (int partType in m_partTypeList)
		{
			string rTrans = Const.TabConfigs.get_Item(partType).rTrans;
			m_partTabs.Spawn(bind.GetComponent<RectTransform>(rTrans).gameObject, num++).InitPartTab(partType);
		}
	}

	private void RefreshUIStateView()
	{
		if (m_bShowEntrance)
		{
			m_stateCtr?.SetToUIState("entrance");
		}
		else if (m_bShowCustom)
		{
			m_stateCtr?.SetToUIState("custom");
		}
		else
		{
			m_stateCtr?.SetToUIState("normal");
		}
		SwitchTopBarTitle(m_bShowCustom);
	}

	private void RefreshUI(int type)
	{
		Const.TabConfigs.get_Item(type);
		RefreshColorList(type);
		bind.GetComponent<RectTransform>("eye_region_title").gameObject.ActiveTrans(isActive: false);
		bind.GetComponent<RectTransform>("hair_region_title").gameObject.ActiveTrans(isActive: false);
		bind.GetComponent<RectTransform>("regionScroll").gameObject.ActiveTrans(isActive: false);
		if (type == 3 || type == 6)
		{
			bind.GetComponent<RectTransform>("hair_region_title").gameObject.ActiveTrans(isActive: true);
			bind.GetComponent<RectTransform>("regionScroll").gameObject.ActiveTrans(isActive: true);
			if (type == 3)
			{
				bind.GetComponent<RectTransform>("eye_region_title").gameObject.ActiveTrans(isActive: true);
			}
		}
	}

	private void RefreshColorList(int type)
	{
		bool flag = false;
		bind.GetComponent<LToggle>("eyeToggle").gameObject.ActiveTrans(type == 3);
		if (m_curType == 3)
		{
			bind.GetComponent<RectTransform>("SyncTrans").gameObject.ActiveTrans(isActive: true);
		}
		else
		{
			bind.GetComponent<RectTransform>("SyncTrans").gameObject.ActiveTrans(isActive: false);
		}
		List<int> list = TDColorFormulaTable.GetFormularListBySexAndType(type, m_curSex);
		if (type == 6 || type == 3)
		{
			list = list.Where((int id) => TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(id).commonRecommend == m_curSex).ToList();
		}
		m_presetColorIds.Clear();
		m_presetColorIds.AddRange(list);
		int clothId = m_tempAvatarData.GetClothId();
		if (m_isShowingOutfit)
		{
			clothId = AzurWorld.avatarMgr.GetSelfData().GetClothId();
		}
		List<int> recommendColorIds = TDClothingItemTable.GetRecommendColorIds(clothId, (EPlayerModType)type, m_curSex);
		m_clothingRecommendColorIds.Clear();
		m_clothingRecommendColorIds.AddRange(recommendColorIds);
		if (recommendColorIds.Count > 0)
		{
			flag = true;
		}
		m_curSelectItemIdx = -1;
		m_usingItemIdx = -1;
		m_tryOnItemIdx = -1;
		m_curSelectClothing = false;
		m_curUsingClothing = false;
		m_curTryOnClothing = false;
		int eyeOffset = (m_curRightEye ? 1 : 0);
		int partPresetId = m_tempAvatarData.GetPartPresetId(type, eyeOffset);
		int partPresetId2 = m_initAvatarData.GetPartPresetId(type, eyeOffset);
		if (partPresetId2 != 0)
		{
			int num = m_clothingRecommendColorIds.IndexOf(partPresetId2);
			if (num == -1)
			{
				int tryOnItemIdx = m_presetColorIds.IndexOf(partPresetId2);
				m_tryOnItemIdx = tryOnItemIdx;
				m_curTryOnClothing = false;
			}
			else
			{
				m_tryOnItemIdx = num;
				m_curTryOnClothing = true;
			}
		}
		if (partPresetId != 0)
		{
			int num2 = m_clothingRecommendColorIds.IndexOf(partPresetId);
			if (num2 == -1)
			{
				m_curSelectItemIdx = (m_usingItemIdx = m_presetColorIds.IndexOf(partPresetId));
				m_curUsingClothing = false;
				m_curSelectClothing = false;
			}
			else
			{
				m_curUsingClothing = true;
				m_curSelectClothing = true;
				m_usingItemIdx = num2;
				m_curSelectItemIdx = num2;
			}
		}
		if (flag)
		{
			LList component = bind.GetComponent<LList>("clothingContentList");
			component.totalCount = recommendColorIds.Count;
			component.ReloadData();
		}
		LList component2 = bind.GetComponent<LList>("ContentList");
		bind.GetComponent<LScrollView>("ContentScrollView").verticalNormalizedPosition = 1f;
		component2.totalCount = m_presetColorIds.Count;
		component2.ReloadData();
		RefreshColorData(m_curType);
		RefreshRegionList();
		RefreshContentListView(flag, m_presetColorIds.Count > 0, m_presetColorIds.Count);
		EnsureGridLayoutPadding(component2.gameObject.transform as RectTransform);
		LayoutRebuilder.MarkLayoutForRebuild(component2.gameObject.transform as RectTransform);
		if (flag)
		{
			LList component3 = bind.GetComponent<LList>("clothingContentList");
			EnsureGridLayoutPadding(component3.gameObject.transform as RectTransform);
			LayoutRebuilder.MarkLayoutForRebuild(component3.gameObject.transform as RectTransform);
		}
	}

	private void RefreshContentListView(bool hasRecommend, bool hasCommon, int commonCount)
	{
		bind.GetComponent<RectTransform>("clothing_recommend_title").gameObject.ActiveTrans(hasRecommend);
		bind.GetComponent<RectTransform>("clothing_recommend_scroll").gameObject.ActiveTrans(hasRecommend);
		bind.GetComponent<RectTransform>("common_recommend_title").gameObject.ActiveTrans(hasCommon);
		bind.GetComponent<RectTransform>("common_recommend_scroll").gameObject.ActiveTrans(hasCommon);
		if (m_curType == 2 || m_curType == 12)
		{
			bind.GetComponent<LayoutElement>("common_recommend_layoutElement").flexibleHeight = 1f;
		}
		else if (hasCommon)
		{
			bind.GetComponent<LayoutElement>("common_recommend_layoutElement").flexibleHeight = 0f;
			int constraintCount = bind.GetComponent<GridLayoutGroup>("common_recommend_gridLayout").constraintCount;
			if (Mathf.Ceil(commonCount / constraintCount) == 1f)
			{
				bind.GetComponent<LayoutElement>("common_recommend_layoutElement").minHeight = 253f;
			}
			else
			{
				bind.GetComponent<LayoutElement>("common_recommend_layoutElement").minHeight = 460f;
			}
		}
	}

	private static void EnsureGridLayoutPadding(RectTransform root)
	{
		if (root == null)
		{
			return;
		}
		GridLayoutGroup[] componentsInChildren = root.GetComponentsInChildren<GridLayoutGroup>(includeInactive: true);
		foreach (GridLayoutGroup gridLayoutGroup in componentsInChildren)
		{
			if (gridLayoutGroup.padding == null)
			{
				gridLayoutGroup.padding = new RectOffset();
			}
		}
	}

	public bool PlayTimelineAnim(int type, int lastType)
	{
		bool flag = false;
		switch (type)
		{
		case 2:
		case 3:
		case 6:
			if (m_bShowEntrance)
			{
				flag = SwitchTimelineState(ECustomPlayerAction.Pray2Half);
			}
			else
			{
				flag = ((lastType == 12) ? SwitchTimelineState(ECustomPlayerAction.Whole2Half, beHardSwitch: true) : SwitchTimelineState(ECustomPlayerAction.None));
			}
			break;
		case 12:
			if (m_bShowEntrance)
			{
				flag = SwitchTimelineState(ECustomPlayerAction.Pray2Whole);
			}
			else
			{
				flag = ((lastType == 12) ? SwitchTimelineState(ECustomPlayerAction.None) : SwitchTimelineState(ECustomPlayerAction.Half2Whole, beHardSwitch: true));
			}
			break;
		}
		if (flag && m_bShowEntrance)
		{
			LockUntilPrayDone().Forget();
		}
		return flag;
	}

	private async UniTaskVoid LockUntilPrayDone()
	{
		m_isPrayPlaying = true;
		await UniTask.WaitUntil(() => m_contextService == null || !m_contextService.IsTransition());
		m_isPrayPlaying = false;
	}

	public void OnClickPartTab(int type, bool isAnim = false)
	{
		if (m_isPrayPlaying || type == m_curType)
		{
			return;
		}
		int curType = m_curType;
		m_curType = type;
		if (!PlayTimelineAnim(m_curType, curType))
		{
			m_curType = curType;
			return;
		}
		m_bShowEntrance = false;
		TDWardrobeTab data = TDBaseTable<TDWardrobeTabTable, TDWardrobeTab, int>.GetData(Const.TabConfigs.get_Item(type).order);
		if (data != null)
		{
			m_tabTitle.SetText(data.name2.ToString());
		}
		m_bShowCustom = false;
		RefreshUIStateView();
		Dictionary<GameObject, ModulePartTab> cells = m_partTabs.GetCells();
		for (int i = 0; i < cells.Count; i++)
		{
			m_partTabs.GetCellByIndex(i).SetSelectByType(type);
		}
		if (isAnim)
		{
			if (curType == 3 || type == 3)
			{
				RefreshUI(type);
			}
			else
			{
				m_timer.RemoveTimer("onTimerSelectTypeRefreshUI");
				m_timer.AddTimerOnce("onTimerSelectTypeRefreshUI", (float _) =>
				{
					RefreshUI(type);
				}, 0.13f);
			}
		}
		else
		{
			RefreshUI(type);
		}
		bind.GetComponent<LToggle>("SyncToggle").isOn = false;
		m_curSyncEye = false;
		if (m_curType == 3)
		{
			bind.GetComponent<LToggle>("eyeToggle").isOn = true;
			m_curRightEye = false;
		}
		SyncPartTabGamepadArea();
	}

	public void OnHoverPartTab(int type)
	{
		if (m_curType != type)
		{
			AudioManager.Play("Play_SFX_System_UI_Dressing_Glance_L3");
		}
	}

	private void OnClickCommonItem(int idx)
	{
		if (idx != m_curSelectItemIdx || m_curSelectClothing)
		{
			OnClickItem(idx, isTargetCloth: false);
		}
	}

	private void OnClickClothItem(int idx)
	{
		if (idx != m_curSelectItemIdx || !m_curSelectClothing)
		{
			OnClickItem(idx, isTargetCloth: true);
		}
	}

	public void OnClickItem(int idx, bool isTargetCloth)
	{
		TableComponent<CellWardrobeItem> tableComponent = (m_curSelectClothing ? m_clothItemListTable : m_itemListTable);
		if (m_curSelectItemIdx >= 0)
		{
			CellWardrobeItem cellByIndex = tableComponent.GetCellByIndex(m_curSelectItemIdx);
			cellByIndex?.SetSelect(isSelect: false);
			cellByIndex?.SetIsUsing(isUsing: false);
		}
		CellWardrobeItem cellByIndex2 = (isTargetCloth ? m_clothItemListTable : m_itemListTable).GetCellByIndex(idx);
		cellByIndex2?.SetSelect(isSelect: true);
		cellByIndex2?.SetIsUsing(isUsing: true);
		m_curSelectItemIdx = idx;
		m_curSelectClothing = isTargetCloth;
		m_usingItemIdx = idx;
		m_curUsingClothing = isTargetCloth;
		List<int> list = (isTargetCloth ? m_clothingRecommendColorIds : m_presetColorIds);
		if (idx < 0 || idx >= list.Count)
		{
			return;
		}
		int offset = (m_curRightEye ? 1 : 0);
		int offset2 = ((!m_curRightEye) ? 1 : 0);
		if (m_curType == 12 || m_curType == 2)
		{
			m_contextService.AvatarCtrl?.SetWardrobeId((EPlayerModType)m_curType, list.get_Item(idx));
		}
		m_tempAvatarData.SetPartPresetId(m_curType, list.get_Item(idx), offset);
		if (m_curSyncEye)
		{
			m_tempAvatarData.SetPartPresetId(m_curType, list.get_Item(idx), offset2);
		}
		if (m_curType == 3)
		{
			SetEyeColor(list.get_Item(idx));
		}
		else if (m_curType == 6)
		{
			PartTypeDataConfig partTypeDataConfig = Const.TabConfigs.get_Item(m_curType);
			string assetNameF = partTypeDataConfig.assetNameF;
			assetNameF = ((m_curSex == 1) ? partTypeDataConfig.assetNameM : partTypeDataConfig.assetNameF);
			List<string> presetColors = TDColorFormulaTable.GetPresetColors(list.get_Item(idx), m_curType);
			if (presetColors.Count > 0)
			{
				for (int i = 0; i < presetColors.Count; i++)
				{
					if (!string.IsNullOrEmpty(presetColors.get_Item(i)))
					{
						int color = AvatarManager.ColorStringToInt(presetColors.get_Item(i));
						m_contextService.AvatarCtrl?.SetWardrobeColorId((EPlayerModType)m_curType, i, color, assetNameF);
					}
				}
			}
			m_contextService.AvatarCtrl?.UpdateOnePartColor(m_curType, assetNameF);
		}
		RefreshColorData(m_curType);
		RefreshRegionList();
	}

	private void RefreshRegionList()
	{
		PartTypeDataConfig partTypeDataConfig = Const.TabConfigs.get_Item(m_curType);
		LList component = bind.GetComponent<LList>("RegionList");
		component.totalCount = partTypeDataConfig.regionNum;
		component.ReloadData();
	}

	public void OnSliderChanged(float val)
	{
		string assetNameF = Const.TabConfigs.get_Item(m_curType).assetNameF;
		m_contextService.AvatarCtrl?.SetWardrobeColor((EPlayerModType)m_curType, 3, AvatarManager.SilkFloatToInt(val), assetNameF);
	}

	private void ClosePage()
	{
		UIManager.Close(name);
		closed = true;
	}

	private void ShowCommonTips(string langStr, Action callback, Action closeCallback = null, string title = null)
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		if (title != null)
		{
			pageCommonTipParams.txtTitle = title;
		}
		pageCommonTipParams.txtContent = TDWordsTable.GetValue(langStr);
		pageCommonTipParams.showNoMoreType = EShowNoMoreType.CurLogin;
		pageCommonTipParams.showNoMoreKey = "PageStoryCustomPlayer" + langStr;
		pageCommonTipParams.overrideSortingOrder = 1000;
		pageCommonTipParams.confirmCallback = callback;
		pageCommonTipParams.cancelCallback = closeCallback;
		pageCommonTipParams.closeCallback = closeCallback;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void RefreshBlackSilk()
	{
		m_tempAvatarData.PartInfoDict.get_Item(1).GetColorIds().get_Item(3);
	}

	private void SetBtnGroup(bool isColor)
	{
		bind.GetComponent<RectTransform>("NormalBtnGroup").gameObject.ActiveTrans(!isColor);
		bind.GetComponent<RectTransform>("ColorBtnGroup").gameObject.ActiveTrans(isColor);
	}

	private void OnContentColorListAddHandler(GameObject go, int index, bool isAnim)
	{
		if (!m_itemListTable.TryGetCell(index, out var cell) || cell.gameObject == null)
		{
			cell = m_itemListTable.Spawn(go, index);
		}
		if (cell != null)
		{
			cell.InitItem(m_curType, index, m_presetColorIds.get_Item(index), OnClickCommonItem);
			if (!m_curUsingClothing)
			{
				cell.SetIsUsing(index == m_usingItemIdx);
			}
			if (!m_curTryOnClothing)
			{
				cell.SetIsTryOn(index == m_tryOnItemIdx);
			}
			if (!m_curSelectClothing)
			{
				cell.SetSelect(index == m_curSelectItemIdx);
			}
		}
	}

	private void OnClothingContentColorListAddHandler(GameObject go, int index, bool isAnim)
	{
		if (!m_clothItemListTable.TryGetCell(index, out var cell) || cell.gameObject == null)
		{
			cell = m_clothItemListTable.Spawn(go, index);
		}
		if (cell != null)
		{
			cell.InitItem(m_curType, index, m_clothingRecommendColorIds.get_Item(index), OnClickClothItem);
			if (m_curUsingClothing)
			{
				cell.SetIsUsing(index == m_usingItemIdx);
			}
			if (m_curTryOnClothing)
			{
				cell.SetIsTryOn(index == m_tryOnItemIdx);
			}
			if (m_curSelectClothing)
			{
				cell.SetSelect(index == m_curSelectItemIdx);
			}
		}
	}

	private void OnRegionListAddHandler(GameObject go, int index, bool isAnim)
	{
		TDBaseTable<TDWardrobeTabSecondTable, TDWardrobeTabSecond, int>.GetData(StoreManager.GetStore<CustomPlayerStore>().GetIdBase((EPlayerModType)m_curType) + index + 1);
		string text = "";
		List<int> list = (m_curRightEye ? m_rightEyeColorIds : m_colorIds);
		int colorId;
		if (list.Count > index && list.get_Item(index) >= 0)
		{
			text = AvatarManager.ColorIntToString(list.get_Item(index));
		}
		else if (m_curType == 3 && m_contextService.AvatarCtrl != null && m_contextService.AvatarCtrl.TryGetEyeMatColorId(m_curRightEye, index, out colorId) && colorId >= 0)
		{
			text = AvatarManager.ColorIntToString(colorId);
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (!text.StartsWith("#"))
			{
				text = "#" + text;
			}
			ColorUtility.TryParseHtmlString(text, out var color);
			Transform transform = go.transform.FindInChildren("circl", includeHidden: true);
			if (transform != null)
			{
				transform.gameObject.TryGetComponent<LImage>().color = color;
			}
		}
	}

	private void RefreshColorData(int type)
	{
		m_colorIds.Clear();
		m_rightEyeColorIds.Clear();
		IReadOnlyList<int> collection;
		switch (type)
		{
		case 3:
		{
			List<int> list = new List<int>();
			m_tempAvatarData.PartInfoDict.get_Item(type).GetEyeColorHalves(list, m_rightEyeColorIds);
			ReplaceEmptyWithMatColor(list, rightEye: false);
			ReplaceEmptyWithMatColor(m_rightEyeColorIds, rightEye: true);
			collection = list;
			break;
		}
		case 12:
			TDColorFormulaTable.GetFormularListBySexAndType(m_curType, m_curSex);
			collection = new List<int> { m_tempAvatarData.Complexion };
			break;
		case 1:
			collection = m_tempAvatarData.PartInfoDict.get_Item(type).GetColorIds();
			break;
		case 6:
			collection = m_tempAvatarData.PartInfoDict.get_Item(type).GetColorIds();
			break;
		default:
			collection = new List<int>();
			break;
		}
		m_colorIds.AddRange(collection);
	}

	private void OnEyeToggle(bool isOn)
	{
		m_curRightEye = !isOn;
		Const.TabConfigs.get_Item(3);
		RefreshColorData(3);
		RefreshColorList(3);
	}

	private void OnSyncToggle(bool isOn)
	{
		if (isOn)
		{
			SyncEyeColor(m_tempAvatarData);
		}
		m_curSyncEye = isOn;
	}

	private void SyncEyeColor(AvatarData avatarData)
	{
		int eyeOffset = (m_curRightEye ? 1 : 0);
		int offset = ((!m_curRightEye) ? 1 : 0);
		int partPresetId = avatarData.GetPartPresetId(3, eyeOffset);
		avatarData.SetPartPresetId(m_curType, partPresetId, offset);
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		avatarData.PartInfoDict.get_Item(3).GetEyeColorHalves(list, list2);
		if (m_curRightEye)
		{
			list = new List<int>(list2);
		}
		else
		{
			list2 = new List<int>(list);
		}
		ApplyEyeColors(avatarData, list, list2);
	}

	private void OnBtnConfirm()
	{
		if (!m_contextService.IsTransition())
		{
			ShowCommonTips("notice_avatar_confirm", () =>
			{
				bind.GetComponent<RectTransform>("HideAll").gameObject.SetActive(value: true);
				m_bBanEsc = true;
				m_captureConfig = new CaptureConfig(isPreset: false, captureAll: true, uploadCDN: true, uploadPreset: false, uploadPlayerData: true, needClosePage: true, null, null);
				m_isShowingOutfit = true;
				InitAvatarData();
				startCapture(m_captureConfig);
			});
		}
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarMainBtnFunc(OnClickHomeBtn);
	}

	private bool IsAvatarChanged()
	{
		if (m_tempAvatarData == null || m_initAvatarData == null)
		{
			return false;
		}
		if (m_tempAvatarData.Sex != m_initAvatarData.Sex)
		{
			return true;
		}
		if (m_tempAvatarData.Complexion != m_initAvatarData.Complexion)
		{
			return true;
		}
		IReadOnlyDictionary<int, PlayerModPartData> partInfoDict = m_tempAvatarData.PartInfoDict;
		IReadOnlyDictionary<int, PlayerModPartData> partInfoDict2 = m_initAvatarData.PartInfoDict;
		if (partInfoDict.Count != partInfoDict2.Count)
		{
			return true;
		}
		foreach (KeyValuePair<int, PlayerModPartData> item in partInfoDict)
		{
			if (!partInfoDict2.TryGetValue(item.Key, out var value))
			{
				return true;
			}
			if (item.Value.id != value.id)
			{
				return true;
			}
			IReadOnlyList<uint> colorFormulaIds = item.Value.GetColorFormulaIds();
			IReadOnlyList<uint> colorFormulaIds2 = value.GetColorFormulaIds();
			if (colorFormulaIds.Count != colorFormulaIds2.Count)
			{
				return true;
			}
			for (int i = 0; i < colorFormulaIds.Count; i++)
			{
				if (colorFormulaIds.get_Item(i) != colorFormulaIds2.get_Item(i))
				{
					return true;
				}
			}
			IReadOnlyList<int> colorIds = item.Value.GetColorIds();
			IReadOnlyList<int> colorIds2 = value.GetColorIds();
			if (colorIds.Count != colorIds2.Count)
			{
				return true;
			}
			for (int j = 0; j < colorIds.Count; j++)
			{
				if (colorIds.get_Item(j) != colorIds2.get_Item(j))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OnClickHomeBtn()
	{
		Action BackToRoot = async () =>
		{
			_ = 2;
			try
			{
				UIManager.OpenCutin(1);
				await UIManager.WaitForCutin();
				ReleaseContextService();
				UIManager.BackToRoot();
				UISceneManager.SetSceneVisible();
				await UniTask.WaitUntil(() => !CameraManager.IsCameraBusy());
				await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
				UIManager.CloseCutin();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		};
		if (!IsAvatarChanged())
		{
			BackToRoot();
			return;
		}
		ShowCommonTips("notice_avatar_quit", async () =>
		{
			try
			{
				BackToRoot();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		});
	}

	private void OnBtnConfirmTopBar()
	{
		if (m_bShowCustom)
		{
			OnClickCustomCancel();
		}
		else if (!m_bShowEntrance)
		{
			if (closed)
			{
				return;
			}
			if (modulePresetSelection.gameObject.activeSelf)
			{
				modulePresetSelection.OnCloseSelection();
				return;
			}
			bind.GetComponent<RectTransform>("EmptyBtn")?.gameObject.SetActive(value: false);
			Action action = () =>
			{
				m_isShowingOutfit = false;
				m_tempAvatarData = m_initAvatarData.Clone();
				m_tempAvatarData.ClearClothes();
				m_bShowEntrance = true;
				UIManager.OpenCutin(1, () =>
				{
					string state = ((m_curSex == 1) ? "MalePray" : "FemalePray");
					m_contextService.Play(state);
					RefreshUIStateView();
					ChangeBg(3);
					m_curType = -1;
					SetBtnStyle(m_isShowingOutfit);
					m_contextService.UpdateAvatarBySex(m_curSex);
					UIManager.CloseCutin();
					ResetBiologyElur();
					m_contextService?.ReloadActorAndRebind(m_tempAvatarData, m_isShowingOutfit, () =>
					{
						m_contextService.CancelFade();
					});
					PlayShowAnim("anim_customplayer_show", 1, () =>
					{
						navigationBinding?.ResetCurrentArea();
						navigationBinding?.SetSelectedIndex(0, 0);
					}).Forget();
					UIPageAreaStateMachine.instance.RequireSwitchArea(name, "CustomPlayerEntrance", isReplace: true);
				});
			};
			if (IsAvatarChanged())
			{
				ShowCommonTips("notice_avatar_quit", action);
				return;
			}
			action();
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "CustomPlayerEntrance", isReplace: true);
		}
		else
		{
			ClosePage();
		}
	}

	private void UploadPresetCapture()
	{
		WardrobeInfo captureInfo = StoreManager.GetStore<ModStore>().GetCaptureInfo(m_tempAvatarData, urlData, presetUrl, m_captureConfig.presetId);
		Action<int, string> onUploaded = m_captureConfig.onUploaded;
		string uploadedPresetUrl = presetUrl;
		StoreManager.GetStore<ModStore>().ReqUploadPresetWardrobeInfo(captureInfo, (int errCode) =>
		{
			onUploaded?.Invoke(errCode, uploadedPresetUrl);
		});
	}

	private void OnCaptureFinished()
	{
		ModStore.TrySendStatisticPointRoleFaceRcmd(m_tempAvatarData);
		PlayerWardrobeData avatarData = AzurWorld.playerMgr.myPlayerData.avatarData;
		string[] oldPhotoUrls = new string[7] { avatarData.headImgUrl, avatarData.halfBodyUrl, avatarData.battleHeadUrl, avatarData.halfsHeadUrl, avatarData.circleHeadUrl, avatarData.paintUrl, avatarData.bodyUrl };
		List<string> newPhotoUrls = urlData.Values.ToList();
		WardrobeInfo captureInfo = StoreManager.GetStore<ModStore>().GetCaptureInfo(m_tempAvatarData, urlData, presetUrl);
		StoreManager.GetStore<ModStore>().ReqUpdatePlayerWardrobeData(captureInfo, (int errorCode, bool isSuccess) =>
		{
			if (isSuccess)
			{
				LuaShitManager.PhotoManager.DoAction("checkHeadTex");
				m_moduleAvatarCapture.DeleteLocalPhotos(oldPhotoUrls);
				RefreshPlayer();
				AzurWorld.heroMgr.DispatchRefreshMainPlayer();
			}
			else
			{
				m_moduleAvatarCapture.DeleteLocalPhotos(newPhotoUrls);
				string nameByErrCode = TDErrorCodeTable.GetNameByErrCode(errorCode);
				AzurWorld.FlymsgManager.ShowNormalMsg(nameByErrCode);
			}
		});
	}

	private void OnClickReset()
	{
		if (m_contextService.IsTransition())
		{
			return;
		}
		if (!IsAvatarChanged())
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_avatar_no_modify"));
			return;
		}
		ShowCommonTips("notice_avatar_reset", () =>
		{
			m_tempAvatarData = m_initAvatarData.Clone();
			if (!m_isShowingOutfit)
			{
				m_tempAvatarData.ClearClothes();
			}
			m_contextService.AvatarCtrl?.SetAvatarData(m_tempAvatarData, AnimatorControllerType.UIPreview, loadStateNames);
			RefreshUI(m_curType);
		});
	}

	private void RefreshPlayer()
	{
		AzurWorld.playerMgr.myPlayerUnitAdapter.RecreateFormationEntity(AzurWorld.heroMgr.GetDefaultHeroGuid(), 0uL);
		ClosePage();
	}

	private void OnClickEditRegionColor()
	{
		if (m_curRegion == -1)
		{
			m_curRegion = 0;
		}
		PartTypeDataConfig partTypeDataConfig = Const.TabConfigs.get_Item(m_curType);
		int idBase = StoreManager.GetStore<CustomPlayerStore>().GetIdBase((EPlayerModType)m_curType);
		List<string> list = new List<string>();
		for (int i = 0; i < partTypeDataConfig.regionNum; i++)
		{
			list.Add(TDBaseTable<TDWardrobeTabSecondTable, TDWardrobeTabSecond, int>.GetData(idBase + i + 1).name.value);
		}
		m_tempCustomAvatarData = m_tempAvatarData.Clone();
		m_oriSyncEye = m_curSyncEye;
		m_bShowCustom = true;
		RefreshUIStateView();
		if (m_curType == 3)
		{
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>();
			m_tempAvatarData.PartInfoDict.get_Item(m_curType).GetEyeColorHalves(list2, list3);
			ReplaceEmptyWithMatColor(list2, rightEye: false);
			ReplaceEmptyWithMatColor(list3, rightEye: true);
			ApplyEyeColors(m_tempAvatarData, list2, list3);
			List<string> mapRegion2ColorStr = ToRegionHexList(list2, rightEye: false);
			ModuleCustomRegionColorOptions moduleCustomRegionColorOptions = new ModuleCustomRegionColorOptions(mapRegion2ColorStr, list, m_curRegion, SetCustomColor, OnClickCustomConfirm, OnClickCustomCancel);
			moduleCustomRegionColorOptions.SetEyeConfig(isEye: true, m_curSyncEye, m_curRightEye, ToRegionHexList(list3, rightEye: true), OnSyncEyeToggle, OnRightEyeToggle);
			m_moduleCustomRegionColor.SetColorSettings(moduleCustomRegionColorOptions);
		}
		else
		{
			List<string> mapRegion2ColorStr = ToRegionHexList(m_colorIds, rightEye: false);
			m_moduleCustomRegionColor.SetColorSettings(new ModuleCustomRegionColorOptions(mapRegion2ColorStr, list, m_curRegion, SetCustomColor, OnClickCustomConfirm, OnClickCustomCancel));
		}
	}

	private void OnSyncEyeToggle(bool isSync)
	{
		m_curSyncEye = isSync;
		bind.GetComponent<LToggle>("SyncToggle").isOn = isSync;
		SyncEyeColor(m_tempAvatarData);
	}

	private void OnRightEyeToggle(bool isRight)
	{
		bind.GetComponent<LToggle>("eyeToggle").isOn = !isRight;
		OnEyeToggle(!isRight);
	}

	private void OnClickCustomCancel()
	{
		if (CheckAllRegionIfEdited(m_curType, m_tempAvatarData, m_tempCustomAvatarData))
		{
			ShowCommonTips("ui_notice_avatar_quit_custom", () =>
			{
				OnSyncEyeToggle(m_oriSyncEye);
				OnBackCustom();
			}, null, TDWordsTable.GetValue("ui_wardrobe_custom_title"));
		}
		else
		{
			OnBackCustom();
		}
	}

	private void OnClickCustomConfirm()
	{
		if (!CheckAllRegionIfEdited(m_curType, m_tempAvatarData, m_tempCustomAvatarData))
		{
			OnBackCustom(save: true);
			return;
		}
		if (m_curType == 6)
		{
			m_tempAvatarData.SetPartPresetId(6, 0);
		}
		OnBackCustom(save: true);
	}

	private void OnBackCustom(bool save = false)
	{
		if (!save && m_tempCustomAvatarData != null)
		{
			m_tempAvatarData.CopyPartInfoFrom(m_tempCustomAvatarData);
			AvatarController avatarCtrl = m_contextService.AvatarCtrl;
			PartTypeDataConfig partTypeDataConfig = Const.TabConfigs.get_Item(6);
			avatarCtrl?.UpdateOnePartColor(6, (m_curSex == 1) ? partTypeDataConfig.assetNameM : partTypeDataConfig.assetNameF);
			avatarCtrl?.RefreshEyes();
		}
		m_tempCustomAvatarData = null;
		m_curRegion = 0;
		m_bShowCustom = false;
		RefreshUIStateView();
		RefreshUI(m_curType);
		m_timer.AddTimerOnce("delayNavigationReset_RefreshUI", (float _) =>
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "BindForColorPickArea", isReplace: false, -1, -1, isPop: true);
			navigationBinding?.ResetCurrentArea();
			navigationBinding?.SetSelectedIndex(0, 0);
		}, 0.5f);
	}

	private void OnSelectPrevTab(bool isPressed)
	{
		if (m_partTypeList.Count > 0)
		{
			int curTabIndex = GetCurTabIndex();
			if (curTabIndex != 0)
			{
				curTabIndex--;
				m_partTabs.GetCellByIndex(curTabIndex)?.PerformClick();
			}
		}
	}

	private void OnSelectNextTab(bool isPressed)
	{
		if (m_partTypeList.Count > 0)
		{
			int curTabIndex = GetCurTabIndex();
			curTabIndex = (curTabIndex + 1) % m_partTypeList.Count;
			m_partTabs.GetCellByIndex(curTabIndex)?.PerformClick();
		}
	}

	private int GetCurTabIndex()
	{
		for (int i = 0; i < m_partTypeList.Count; i++)
		{
			if (m_partTypeList.get_Item(i) == m_curType)
			{
				return i;
			}
		}
		return 0;
	}

	private void SwitchTopBarTitle(bool isCustom)
	{
		IntegrateModule_TopBar topBarModule = AzurWorld.IntegrateMgr.TopBarModule;
		if (isCustom)
		{
			topBarModule.SetTopBarBackName(TDWordsTable.GetData("ui_wardrobe_custom_title").words.value);
			return;
		}
		TopBarData topBarConfigData = topBarModule.GetTopBarConfigData("pageCustomPlayer");
		if (topBarConfigData != null && topBarConfigData.BackName != null)
		{
			topBarModule.SetTopBarBackName(topBarConfigData.BackName.value);
		}
	}

	private void SetCustomColor(int region, string colorStr)
	{
		string text = "";
		if (m_curType == 3)
		{
			SetEyeRegionColor(region, AvatarManager.ColorStringToInt(colorStr));
		}
		else if (m_curType == 6)
		{
			PartTypeDataConfig partTypeDataConfig = Const.TabConfigs.get_Item(m_curType);
			text = ((m_curSex == 1) ? partTypeDataConfig.assetNameM : partTypeDataConfig.assetNameF);
			m_contextService.AvatarCtrl?.SetWardrobeColor((EPlayerModType)m_curType, region, AvatarManager.ColorStringToInt(colorStr), text);
			m_contextService.AvatarCtrl?.UpdateOnePartColor(m_curType, text);
		}
	}

	private void SetEyeColor(int presetId)
	{
		int offset = (m_curRightEye ? 1 : 0);
		int offset2 = ((!m_curRightEye) ? 1 : 0);
		bool isOn = bind.GetComponent<LToggle>("SyncToggle").isOn;
		m_tempAvatarData.SetPartPresetId(m_curType, presetId, offset);
		if (isOn)
		{
			m_tempAvatarData.SetPartPresetId(m_curType, presetId, offset2);
		}
		List<string> presetColors = TDColorFormulaTable.GetPresetColors(presetId, m_curType);
		if (presetColors.Count <= 0)
		{
			return;
		}
		List<int> list = new List<int>(presetColors.Count);
		for (int i = 0; i < presetColors.Count; i++)
		{
			if (string.IsNullOrEmpty(presetColors.get_Item(i)))
			{
				list.Add(-1);
			}
			else
			{
				list.Add(AvatarManager.ColorStringToInt(presetColors.get_Item(i)));
			}
		}
		PlayerModPartData playerModPartData = m_tempAvatarData.PartInfoDict.get_Item(m_curType);
		List<int> left = new List<int>();
		List<int> right = new List<int>();
		playerModPartData.GetEyeColorHalves(left, right);
		if (isOn || !m_curRightEye)
		{
			left = list;
		}
		if (isOn || m_curRightEye)
		{
			right = list;
		}
		ApplyEyeColors(m_tempAvatarData, left, right);
	}

	private void ApplyEyeColors(AvatarData avatarData, List<int> left, List<int> right)
	{
		avatarData.ReplaceEyeColorIds((EPlayerModType)m_curType, left, right);
		m_contextService.AvatarCtrl?.RefreshEyes();
	}

	private void SetEyeRegionColor(int region, int colorVal)
	{
		PlayerModPartData playerModPartData = m_tempAvatarData.PartInfoDict.get_Item(m_curType);
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		playerModPartData.GetEyeColorHalves(list, list2);
		List<int> half = (m_curRightEye ? list2 : list);
		if (IsEyeDisplayOnlyColor(half, region, colorVal, m_curRightEye))
		{
			ApplyEyeColors(m_tempAvatarData, list, list2);
			return;
		}
		int offset = (m_curRightEye ? 1 : 0);
		int offset2 = ((!m_curRightEye) ? 1 : 0);
		bool isOn = bind.GetComponent<LToggle>("SyncToggle").isOn;
		m_tempAvatarData.SetPartPresetId(m_curType, 0, offset);
		if (isOn)
		{
			m_tempAvatarData.SetPartPresetId(m_curType, 0, offset2);
		}
		List<int> half2 = (m_curRightEye ? list : list2);
		FillEyeHalfToRegion(half, region, colorVal);
		if (isOn)
		{
			FillEyeHalfToRegion(half2, region, colorVal);
		}
		ApplyEyeColors(m_tempAvatarData, list, list2);
	}

	private bool IsEyeDisplayOnlyColor(List<int> half, int region, int colorVal, bool rightEye)
	{
		int num = ((half != null && region >= 0 && region < half.Count) ? half.get_Item(region) : (-1));
		if (num >= 0)
		{
			if (num != colorVal)
			{
				return AvatarManager.ColorIntToString(num) == AvatarManager.ColorIntToString(colorVal);
			}
			return true;
		}
		AvatarController avatarCtrl = m_contextService.AvatarCtrl;
		if (avatarCtrl != null && avatarCtrl.TryGetEyeMatColorId(rightEye, region, out var colorId))
		{
			if (colorVal != colorId)
			{
				return AvatarManager.ColorIntToString(colorVal) == AvatarManager.ColorIntToString(colorId);
			}
			return true;
		}
		return false;
	}

	private void FillEyeHalfToRegion(List<int> half, int region, int colorVal)
	{
		while (half.Count <= region)
		{
			half.Add(-1);
		}
		half.set_Item(region, colorVal);
	}

	private void ReplaceEmptyWithMatColor(List<int> ids, bool rightEye)
	{
		AvatarController avatarCtrl = m_contextService.AvatarCtrl;
		if (avatarCtrl == null || ids == null)
		{
			return;
		}
		for (int i = 0; i < ids.Count; i++)
		{
			if (ids.get_Item(i) < 0 && avatarCtrl.TryGetEyeMatColorId(rightEye, i, out var colorId))
			{
				ids.set_Item(i, colorId);
			}
		}
	}

	private List<string> ToRegionHexList(List<int> ids, bool rightEye)
	{
		if (m_curType == 3)
		{
			ReplaceEmptyWithMatColor(ids, rightEye);
		}
		List<string> list = new List<string>(ids.Count);
		AvatarController avatarCtrl = m_contextService.AvatarCtrl;
		for (int i = 0; i < ids.Count; i++)
		{
			int num = ids.get_Item(i);
			if (num < 0 && avatarCtrl != null && avatarCtrl.TryGetEyeMatColorId(rightEye, i, out var colorId))
			{
				num = colorId;
			}
			if (num >= 0)
			{
				list.Add(AvatarManager.ColorIntToString(num));
			}
			else
			{
				list.Add("");
			}
		}
		return list;
	}

	private bool CheckAllRegionIfEdited(int type, AvatarData ori, AvatarData cur)
	{
		switch (type)
		{
		case -1:
			return false;
		case 3:
			return IsEyeColorsEdited(ori, cur);
		default:
		{
			int regionNum = Const.TabConfigs.get_Item(type).regionNum;
			for (int i = 0; i < regionNum; i++)
			{
				if (ori.GetColorId((EPlayerModType)type, i + 1) != cur.GetColorId((EPlayerModType)type, i + 1))
				{
					return true;
				}
			}
			return false;
		}
		}
	}

	private bool IsEyeColorsEdited(AvatarData custom, AvatarData original)
	{
		if (!custom.PartInfoDict.TryGetValue(m_curType, out var value) || !original.PartInfoDict.TryGetValue(m_curType, out var value2))
		{
			return false;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		value.GetEyeColorHalves(list, list2);
		value2.GetEyeColorHalves(list3, list4);
		if (IsEyeHalfEqual(list, list3))
		{
			return !IsEyeHalfEqual(list2, list4);
		}
		return true;
	}

	private bool IsEyeHalfEqual(List<int> custom, List<int> original)
	{
		int num = Math.Max(custom.Count, original.Count);
		for (int i = 0; i < num; i++)
		{
			int num2 = ((i < original.Count) ? original.get_Item(i) : (-1));
			if (num2 >= 0)
			{
				int num3 = ((i < custom.Count) ? custom.get_Item(i) : (-1));
				if (num3 != num2 && (num3 < 0 || num2 < 0 || AvatarManager.ColorIntToString(num3) != AvatarManager.ColorIntToString(num2)))
				{
					return false;
				}
			}
		}
		return true;
	}

	public void OnClickSexChange()
	{
		if (!bIsSwitching && SwitchTimelineState((m_curSex == 1) ? ECustomPlayerAction.Male2Female : ECustomPlayerAction.Female2Male))
		{
			m_changeSexCount++;
			AchievementStore.GetStore().Req_clientBehaviourRecord(15080, new int[1] { m_changeSexCount }, null);
			m_curType = -1;
			m_curSex = ((m_curSex != 1) ? 1 : 2);
			m_isShowingOutfit = false;
			SetBtnStyle(m_isShowingOutfit);
			m_contextService.UpdateAvatarBySex(m_curSex);
			m_initAvatarData = GetAvatarDataBySex(m_curSex);
			m_tempAvatarData = m_contextService.AvatarCtrl.AvatarData;
			PlayShowAnim((m_curSex == 1) ? "anim_customplayer_changesex_male" : "anim_customplayer_changesex_femalle").Forget();
			AudioManager.Play("Play_SFX_System_UI_Dressing_Zoom_Turn");
		}
	}

	private static AvatarData GetAvatarDataBySex(int sex)
	{
		AvatarData avatarData = null;
		PlayerWardrobeData playerWardrobeDataBySex = AzurWorld.playerMgr.myPlayerData.GetPlayerWardrobeDataBySex(sex);
		if (playerWardrobeDataBySex != null && playerWardrobeDataBySex.complexion > 0)
		{
			playerWardrobeDataBySex.GetAvatarData(ref avatarData);
		}
		return avatarData ?? AzurWorld.avatarMgr.GetDefaultData(sex);
	}

	public void OnClickChangeBg()
	{
		SetActiveEmpty();
		UIPageAreaStateMachine.instance.RequireSwitchArea(name, "BackgroundSelectionArea");
	}

	public void OnClickEmpty()
	{
		OnClickChangeBg();
	}

	public void SetActiveEmpty()
	{
		GameObject gameObject = bind.GetComponent<RectTransform>("EmptyBtn")?.gameObject;
		bind.GetComponent<RectTransform>("EmptyBtn")?.gameObject.SetActive(!gameObject.activeSelf);
	}

	public void ChangeBg(int bgId, Action callback = null)
	{
		TDClothingWardrobeScene data = TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(bgId);
		m_contextService.SwitchScene(data.sceneResource, callback);
	}

	private void RemoveSwitchTimer(float delta = 0f)
	{
		bIsSwitching = false;
		if (switchTimerId != -1)
		{
			TimerMgr.instance.Stop(switchTimerId);
		}
		switchTimerId = -1;
	}

	private void startCapture(CaptureConfig captureConfig)
	{
		m_captureConfig = captureConfig;
		_capturing = true;
		if (m_moduleAvatarCapture == null)
		{
			_capturing = false;
			endCapture(success: false);
			return;
		}
		m_contextService?.SwitchAndReleaseOtherScene(m_contextService?.GetDefaultCaptureScenePath(), () =>
		{
			m_contextService.ShutDownVolume();
			m_contextService.UpdateActorVisibility(isVisible: false);
			m_moduleAvatarCapture.StartCapture(new AvatarCaptureConfig
			{
				isPreset = captureConfig.isPreset,
				captureAll = captureConfig.captureAll,
				uploadCDN = captureConfig.uploadCDN,
				onCaptureComplete = OnCaptureCompleted,
				onUploadComplete = (CaptureResult result) =>
				{
					if (_capturing)
					{
						_capturing = false;
						urlData.Clear();
						presetUrl = result?.presetUrl ?? "";
						if (result?.urlData != null)
						{
							foreach (KeyValuePair<string, string> urlDatum in result.urlData)
							{
								urlData.set_Item(urlDatum.Key, urlDatum.Value);
							}
						}
						m_captureConfig.onCaptureSucceded?.Invoke(null, presetUrl);
						endCapture(success: true);
					}
				},
				onCaptureFail = (string _) =>
				{
					if (_capturing)
					{
						_capturing = false;
						endCapture(success: false);
					}
				}
			}, m_tempAvatarData);
		});
	}

	private void OnCaptureCompleted()
	{
		m_contextService.ReleaseAllScenes();
	}

	private void endCapture(bool success)
	{
		revertCapture();
		m_contextService.SetVisible(visible: true);
		if (success)
		{
			if (m_captureConfig.uploadPreset)
			{
				UploadPresetCapture();
			}
			if (m_captureConfig.uploadPlayerData)
			{
				OnCaptureFinished();
			}
		}
		else
		{
			m_captureConfig.onFail?.Invoke(null, null);
			string value = TDWordsTable.GetValue("notice_pageStandeePreview");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			bind.GetComponent<RectTransform>("HideAll").gameObject.SetActive(value: false);
			m_bBanEsc = false;
		}
	}

	private void RandomSavePreset()
	{
		if (m_contextService.IsTransition())
		{
			return;
		}
		int emptyPresetId = StoreManager.GetStore<ModStore>().GetFirstEmptyPresetIdBySex(m_curSex);
		if (emptyPresetId != -1)
		{
			UIManager.OpenCutin(1, () =>
			{
				startCapture(new CaptureConfig(isPreset: true, captureAll: false, uploadCDN: true, uploadPreset: true, uploadPlayerData: false, needClosePage: false, (Texture2D errCode, string path) =>
				{
					bind.GetComponent<RectTransform>("rect_preset_save_tip").gameObject.SetActive(value: true);
					m_timer.AddTimerOnce("onTimerRandomSaveTip", (float _) =>
					{
						bind.GetComponent<RectTransform>("rect_preset_save_tip").gameObject.SetActive(value: false);
						m_timer.RemoveTimer("onTimerRandomSaveTip");
					}, 1f);
					UIManager.CloseCutin();
				}, null, emptyPresetId));
			});
		}
		else
		{
			string value = TDWordsTable.GetValue("notice_avatar_preset_full");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			modulePresetSelection.UpdateData(m_curSex);
			modulePresetSelection.gameObject.SetActive(value: true);
		}
	}

	public void TakePresetScreenShot(CaptureConfig config)
	{
		startCapture(config);
	}

	public string GetHeadTexFilePath(string name)
	{
		string text = "";
		string[] array = name.Split('_');
		if (array.Length >= 2)
		{
			text = Application.persistentDataPath + "/photo/head/" + array[1];
		}
		return text + "/" + name + ".png";
	}

	private void revertCapture()
	{
		GameTime.InactiveUITimeAgent();
		ChangeBg(3, () =>
		{
			m_contextService?.RevertVolume();
		});
		m_contextService?.UpdateActorVisibility(isVisible: true);
	}

	public bool SwitchTimelineState(ECustomPlayerAction action, bool beHardSwitch = false)
	{
		if (action != ECustomPlayerAction.None)
		{
			return m_contextService.Switch2TargetState(action, m_curSex, beHardSwitch);
		}
		return true;
	}

	public void OnClickPresetBtn()
	{
		if (!m_contextService.IsTransition())
		{
			if (!modulePresetSelection.gameObject.activeSelf)
			{
				modulePresetSelection.UpdateData(m_curSex);
				modulePresetSelection.gameObject.SetActive(value: true);
			}
			else
			{
				modulePresetSelection.OnCloseSelection();
			}
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "CustomPresetArea");
		}
	}

	public void OnClickPreset(PlayerWardrobeData data)
	{
		m_tempAvatarData.Refresh(data);
		m_contextService.AvatarCtrl?.SetAvatarData(m_tempAvatarData, AnimatorControllerType.UIPreview, loadStateNames);
	}

	public void OnClickOutfit()
	{
		if (!m_contextService.IsTransition())
		{
			m_isShowingOutfit = !m_isShowingOutfit;
			SetBtnStyle(m_isShowingOutfit);
			InitAvatarData();
			ResetBiologyElur();
			m_contextService?.ReloadActorAndRebind(m_tempAvatarData, m_isShowingOutfit);
			if (m_curType == 6 || m_curType == 3)
			{
				RefreshColorList(m_curType);
			}
		}
	}

	private void SetBtnStyle(bool isOutfit)
	{
		string value = TDWordsTable.GetValue(isOutfit ? "ui_wardrobe_hide_outfit_txt" : "ui_wardrobe_show_outfit_txt");
		m_outfitText.SetText(value);
		m_outfitTrans.SetActive(isOutfit);
	}

	private void ResetBiologyElur()
	{
		if (m_contextService != null)
		{
			BiologyAvatar biologyAvatar = m_contextService.BiologyAvatar;
			Vector3 localEulerAngles = biologyAvatar.transform.localEulerAngles;
			localEulerAngles.y = 0f;
			biologyAvatar.transform.localEulerAngles = localEulerAngles;
		}
	}

	public void UpdateWardrobeInfo(WardrobeInfo wardrobeInfo)
	{
		PlayerWardrobeData playerWardrobeData = new PlayerWardrobeData();
		playerWardrobeData.Populate(wardrobeInfo);
		AvatarData avatarData = new AvatarData();
		avatarData.Refresh(playerWardrobeData);
		m_tempAvatarData.CopyPartInfoFrom(avatarData);
		m_contextService.AvatarCtrl?.RefreshModel();
		if (m_curType != -1)
		{
			RefreshColorList(m_curType);
		}
	}

	private async UniTaskVoid PlayShowAnim(string animName, int afterFrame = 0, Action preparAction = null)
	{
		if (!(m_animation == null))
		{
			if (m_animation.GetClip(animName) != null)
			{
				m_animation.Play(animName);
				m_animation.Sample();
			}
			if (afterFrame > 0)
			{
				await UniTask.DelayFrame(afterFrame);
			}
			preparAction?.Invoke();
		}
	}
}
