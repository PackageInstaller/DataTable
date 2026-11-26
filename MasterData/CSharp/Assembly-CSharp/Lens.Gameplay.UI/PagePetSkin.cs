using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pagePetSkin")]
public class PagePetSkin : Page, IEscSystem, IUISystem
{
	private sealed class PetSkinViewData
	{
		public TDPetSkin skin;

		public bool isOwned;

		public bool showRedDot;

		public string iconPath
		{
			get
			{
				if (skin.skinTabPic == null || skin.skinTabPic.Length == 0)
				{
					return string.Empty;
				}
				return skin.skinTabPic[0];
			}
		}

		public bool canJumpToGetWay => skin.GetSkinBuyWay() > 0;
	}

	protected const string SKIN_LIST = "skinList";

	protected const string TXT_TITLE = "txtTitle";

	protected const string TXT_PET_TYPE = "txtPetType";

	protected const string TXT_DESC = "txtDesc";

	protected const string ON_CLICK_NO_UI = "onClick_NoUi";

	protected const string GO_BUY_SKIN_BTN = "goBuySkinBtn";

	protected const string GO_WEAR_BTN = "goWearBtn";

	protected const string GO_WEARING_TIP = "goWearingTip";

	protected const string GO_CANT_BUY_TIP = "goCantBuyTip";

	protected const string ON_CLICK_BUY_SKIN = "onClick_BuySkin";

	protected const string ON_CLICK_WEAR_SKIN = "onClick_WearSkin";

	protected const string DRAG_BEGIN = "dragBegin";

	protected const string DRAG = "drag";

	protected const string DRAG_END = "dragEnd";

	protected const string FULL_SHOW_NODE = "fullShowNode";

	protected const string ON_CLICK_EMPTY = "onClickEmpty";

	protected const string L1_ICON_ROOT = "L1_IconRoot";

	protected const string R1_ICON_ROOT = "R1_IconRoot";

	protected LListBinderModuleWrap<CellPetSkinItem> m_skinList;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetType;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LButtonBinderWrap<UnityAction> m_onClickNoUi;

	protected GameObjectBinderWrapBool m_goBuySkinBtn;

	protected GameObjectBinderWrapBool m_goWearBtn;

	protected GameObjectBinderWrapBool m_goWearingTip;

	protected GameObjectBinderWrapBool m_goCantBuyTip;

	protected LButtonBinderWrap<UnityAction> m_onClickBuySkin;

	protected LButtonBinderWrap<UnityAction> m_onClickWearSkin;

	protected LDragButtonBinderWrap<UnityAction<Vector2>> m_dragBegin;

	protected LDragButtonBinderWrap<UnityAction<Vector2>> m_drag;

	protected LDragButtonBinderWrap<UnityAction<Vector2>> m_dragEnd;

	protected GameObjectBinderWrapBool m_fullShowNode;

	protected LDragButtonBinderWrap<UnityAction> m_onClickEmpty;

	protected GameObjectBinderWrapBool m_L1_IconRoot;

	protected GameObjectBinderWrapBool m_R1_IconRoot;

	protected const string ANIM_CURVE_HOLDER = "animCurveHolder";

	protected const string ANIM_ROOT = "animRoot";

	protected const string DESC_TXT_ANIMATION = "descTxtAnimation";

	protected LAnimationCurveHolder m_animCurveHolder;

	protected Animation m_animRoot;

	protected Animation m_descTxtAnimation;

	private const string KIBO_SKIN_EMOTION_PLAYTIME = "KIBO_SKIN_EMOTION_PLAYTIME";

	private const int DEFAULT_SWITCH_SKIN_EMOTION_PLAYTIME = 3;

	private const int HAPPY_EXPRESSION_ID = 5;

	private const int JOY_EXPRESSION_ID = 9;

	private const string PET_SKIN_VIEWED_KEY_PREFIX = "PetSkinViewed";

	private const float DRAG_ROTATE_SCALE = 0.3f;

	private const float GAMEPAD_ROTATE_SPEED = 120f;

	private const float EMPTY_CLICK_SUPPRESS_DISTANCE = 5f;

	private const float EMPTY_CLICK_SUPPRESS_DURATION = 0.15f;

	private const string KIBO_SKIN_DISPLAY_DELTA_X = "KIBO_SKIN_DISPLAY_DELTA_X";

	private const float NO_UI_CAMERA_OFFSET_ENTER_DURATION = 0.83f;

	private const float NO_UI_CAMERA_OFFSET_EXIT_DURATION = 1f;

	private const int PREVIEW_CAMERA_OFFSET_ENTER_CURVE_INDEX = 1;

	private const int PREVIEW_CAMERA_OFFSET_EXIT_CURVE_INDEX = 0;

	private const float SKIN_LIST_CENTER_DURATION = 0.27f;

	private const int SKIN_LIST_CENTER_CURVE_INDEX = 0;

	private const int SKIN_LIST_SCROLLABLE_MIN_COUNT = 3;

	private const string ANIM_DESC_TXT_CHANGE = "anim_petskin_textpoint_change";

	private const string ANIM_ROOT_IN = "anim_petskin_in";

	private const string ANIM_ROOT_OUT = "anim_petskin_out";

	private const string SFX_TAB_CLICK = "Play_SFX_System_UI_Qibo_Outfit_Tab_Click";

	private const string SFX_SWITCH = "Play_SFX_System_UI_Qibo_Outfit_Switch";

	private static readonly int[] s_switchSkinExpressionIds = new int[2] { 5, 9 };

	private readonly List<PetSkinViewData> m_skinItems = new List<PetSkinViewData>();

	private PetStore m_petStore;

	private ulong m_petGuid;

	private int m_petConfigId;

	private int m_petBodyType;

	private int m_petSpecialIndex;

	private bool m_isFlashPet;

	private int m_starColorId;

	private int m_selectedSkinId;

	private int m_currentWearingSkinId;

	private bool m_isSceneReady;

	private bool m_isClosed;

	private bool m_pendingSwitchSkinEmotion;

	private int m_switchSkinEmotionTimerId;

	private int m_switchSkinEmotionVersion;

	private int m_previewModelLoadVersion;

	private bool m_pendingCloseCutinAfterPreviewLoad;

	private Vector3 m_previewPetEuler = Vector3.zero;

	private float m_oldDragX;

	private float m_dragDistanceX;

	private float m_suppressEmptyClickUntilTime;

	private int m_cameraOffsetTweenTimerId;

	private float m_currentCameraOffsetX;

	private bool m_isWearSkinRequesting;

	private int m_wearSkinRequestVersion;

	private LScrollView m_skinScrollView;

	private int m_skinListCenterTweenTimerId;

	private int m_fullShowNodeHideTimerId;

	private int m_gamepadTimerId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animCurveHolder = bind.GetComponent<LAnimationCurveHolder>("animCurveHolder");
		m_animRoot = bind.GetComponent<Animation>("animRoot");
		m_descTxtAnimation = bind.GetComponent<Animation>("descTxtAnimation");
		m_skinList = new LListBinderModuleWrap<CellPetSkinItem>("skinList", bind, this);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txtTitle", bind);
		m_txtPetType = new LTextMeshProUGUIBinderWrap<string>("txtPetType", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txtDesc", bind);
		m_onClickNoUi = new LButtonBinderWrap<UnityAction>("onClick_NoUi", bind);
		m_goBuySkinBtn = new GameObjectBinderWrapBool("goBuySkinBtn", bind);
		m_goWearBtn = new GameObjectBinderWrapBool("goWearBtn", bind);
		m_goWearingTip = new GameObjectBinderWrapBool("goWearingTip", bind);
		m_goCantBuyTip = new GameObjectBinderWrapBool("goCantBuyTip", bind);
		m_onClickBuySkin = new LButtonBinderWrap<UnityAction>("onClick_BuySkin", bind);
		m_onClickWearSkin = new LButtonBinderWrap<UnityAction>("onClick_WearSkin", bind);
		m_dragBegin = new LDragButtonBinderWrap<UnityAction<Vector2>>("dragBegin", bind);
		m_drag = new LDragButtonBinderWrap<UnityAction<Vector2>>("drag", bind);
		m_dragEnd = new LDragButtonBinderWrap<UnityAction<Vector2>>("dragEnd", bind);
		m_fullShowNode = new GameObjectBinderWrapBool("fullShowNode", bind);
		m_onClickEmpty = new LDragButtonBinderWrap<UnityAction>("onClickEmpty", bind);
		m_L1_IconRoot = new GameObjectBinderWrapBool("L1_IconRoot", bind);
		m_R1_IconRoot = new GameObjectBinderWrapBool("R1_IconRoot", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_skinList.Dispose();
	}

	public override void Created()
	{
		m_skinScrollView = (m_skinList.bindData.obj as Component)?.GetComponentInParent<LScrollView>();
		m_skinList.SetOnAddAction(OnAddSkinCell);
		m_onClickNoUi.Add = OnClickNoUi;
		m_onClickBuySkin.Add = OnClickBuySkin;
		m_onClickWearSkin.Add = OnClickWearSkin;
		m_onClickEmpty.Add = OnClickEmpty;
		m_dragBegin.Add = OnDragBegin;
		m_drag.Add = OnDrag;
		m_dragEnd.Add = OnDragEnd;
	}

	public override void Destroy()
	{
		ClearSwitchSkinEmotionTimer();
		ClearCameraOffsetTween();
		ClearSkinListCenterTween();
		ClearFullShowNodeHideTimer();
		m_skinItems.Clear();
		base.Destroy();
		ClearGamepadPolling();
		InputManager.RemoveKeyListener(EInputKeyType.ECommonPrevTab, OnShoulderL1);
		InputManager.RemoveKeyListener(EInputKeyType.ECommonNextTab, OnShoulderR1);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		ResetPageState();
		ClearPageContent();
		if (!TryBuildPageData())
		{
			UIManager.Close(name);
			return;
		}
		RefreshPage(centerSelectedSkin: true);
		LoadPreviewScene();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		GameAudioManager.PlaySound("Play_SFX_System_UI_Qibo_Outfit_Tab_Click");
		EventAdapter<EPetStoreEvent>.instance.RegisterEvent(EPetStoreEvent.refreshPetSkin, OnPetSkinStoreEvent);
		EventAdapter<EPetStoreEvent>.instance.RegisterEvent(EPetStoreEvent.refreshSinglePet, OnPetBaseStoreEvent);
		InputManager.AddKeyListener(EInputKeyType.ECommonPrevTab, OnShoulderL1);
		InputManager.AddKeyListener(EInputKeyType.ECommonNextTab, OnShoulderR1);
		StartGamepadPolling();
		int selectedSkinIndex = GetSelectedSkinIndex();
		m_L1_IconRoot.Value = selectedSkinIndex > 0;
		m_R1_IconRoot.Value = selectedSkinIndex < m_skinItems.Count - 1;
	}

	public override void OnShow()
	{
		base.OnShow();
		UISceneManager.SetSceneVisible();
		RefreshPreviewSceneVisible(isVisible: true);
	}

	public override void OnHide()
	{
		base.OnHide();
		CancelSwitchSkinEmotion(resetToDefault: true);
		RefreshPreviewSceneVisible(isVisible: false);
		UISceneManager.SetSceneVisible();
	}

	public override void OnClose()
	{
		EventAdapter<EPetStoreEvent>.instance.UnregisterEvent(EPetStoreEvent.refreshPetSkin, OnPetSkinStoreEvent);
		EventAdapter<EPetStoreEvent>.instance.UnregisterEvent(EPetStoreEvent.refreshSinglePet, OnPetBaseStoreEvent);
		InputManager.RemoveKeyListener(EInputKeyType.ECommonPrevTab, OnShoulderL1);
		InputManager.RemoveKeyListener(EInputKeyType.ECommonNextTab, OnShoulderR1);
		ClearSwitchSkinEmotionTimer();
		ClearCameraOffsetTween();
		ClearSkinListCenterTween();
		ClearFullShowNodeHideTimer();
		ClearGamepadPolling();
		m_isClosed = true;
		m_isWearSkinRequesting = false;
		m_wearSkinRequestVersion++;
		m_isSceneReady = false;
		m_pendingSwitchSkinEmotion = false;
		m_switchSkinEmotionVersion++;
		m_previewModelLoadVersion++;
		if (options is PagePetSkinOptions { onClose: { } onClose })
		{
			onClose();
		}
		LuaTable petManager = LuaShitManager.PetManager;
		if (petManager != null)
		{
			petManager.DoAction("removePetScene");
		}
		UISceneManager.SetSceneVisible();
		base.OnClose();
	}

	private void ResetPageState()
	{
		ClearSwitchSkinEmotionTimer();
		ClearCameraOffsetTween();
		ClearSkinListCenterTween();
		ClearFullShowNodeHideTimer();
		ClearGamepadPolling();
		m_petStore = null;
		m_petGuid = 0uL;
		m_petConfigId = 0;
		m_petBodyType = 0;
		m_petSpecialIndex = 0;
		m_isFlashPet = false;
		m_starColorId = 0;
		m_selectedSkinId = 0;
		m_currentWearingSkinId = 0;
		m_isSceneReady = false;
		m_isClosed = false;
		m_pendingSwitchSkinEmotion = false;
		m_switchSkinEmotionVersion = 0;
		m_previewModelLoadVersion = 0;
		m_pendingCloseCutinAfterPreviewLoad = true;
		m_previewPetEuler = Vector3.zero;
		m_oldDragX = 0f;
		m_dragDistanceX = 0f;
		m_suppressEmptyClickUntilTime = 0f;
		m_currentCameraOffsetX = 0f;
		m_isWearSkinRequesting = false;
		m_wearSkinRequestVersion++;
		m_gamepadTimerId = 0;
		m_skinItems.Clear();
	}

	private void ClearPageContent()
	{
		m_skinList.Count = 0;
		RefreshSkinListScrollable();
		m_txtTitle.Value = string.Empty;
		m_txtPetType.Value = string.Empty;
		SetDescText(string.Empty, playAnimation: false);
		SetFullShowNodeVisible(visible: true);
		RefreshBottomState(null);
	}

	private bool TryBuildPageData()
	{
		if (!TryGetOpenOptions(out var petGuid, out var targetSkinId))
		{
			return false;
		}
		m_petGuid = petGuid;
		if (m_petGuid == 0L)
		{
			return false;
		}
		m_petStore = StoreManager.GetStore<PetStore>();
		PetData pet = m_petStore.GetPet(m_petGuid);
		if (pet == null || pet.configId <= 0)
		{
			return false;
		}
		m_petConfigId = pet.configId;
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(m_petConfigId);
		m_petBodyType = ((data.rowOffset != 0) ? data.bodyType : 0);
		m_petSpecialIndex = (int)pet.color;
		PetSpecialType special = pet.special;
		m_isFlashPet = special == PetSpecialType.PstFlash || special == PetSpecialType.PstFlashColor || special == PetSpecialType.PstFlashColorful;
		m_starColorId = (int)pet.colorMatId;
		BuildSkinList();
		if (m_skinItems.Count == 0)
		{
			return false;
		}
		m_selectedSkinId = (m_currentWearingSkinId = GetDefaultSkinId());
		SyncWearingSkinFromStore(syncSelectedWithCurrent: true);
		SelectOpenTargetSkin(targetSkinId);
		return true;
	}

	private bool TryGetOpenOptions(out ulong petGuid, out int targetSkinId)
	{
		petGuid = 0uL;
		targetSkinId = 0;
		if (options is PagePetSkinOptions pagePetSkinOptions)
		{
			petGuid = pagePetSkinOptions.petGuid;
			targetSkinId = pagePetSkinOptions.skinId;
			return true;
		}
		if (options is LuaUIOptions { table: not null } luaUIOptions)
		{
			if (luaUIOptions.table.ContainsKey("petGuid"))
			{
				petGuid = luaUIOptions.Get<ulong>("petGuid");
			}
			targetSkinId = luaUIOptions.Get<int>("skinId");
			if (targetSkinId == 0)
			{
				targetSkinId = luaUIOptions.Get<int>("selectedSkinId");
			}
			return true;
		}
		return false;
	}

	private int ResolvePreviewModelPetConfigId(TDPetSkin selectedSkin)
	{
		if (selectedSkin != null && !selectedSkin.isNormal)
		{
			TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(m_petConfigId);
			if (data.rowOffset != 0 && data.petskin > 0)
			{
				return data.petskin;
			}
		}
		return m_petConfigId;
	}

	private void SelectOpenTargetSkin(int skinId)
	{
		if (skinId != 0 && GetSkinData(skinId) != null)
		{
			m_selectedSkinId = skinId;
			MarkSkinViewed(skinId);
		}
	}

	private void BuildSkinList()
	{
		m_skinItems.Clear();
		int petConfigId = m_petConfigId;
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId);
		int num = ((data.rowOffset != 0) ? data.petskin : 0);
		foreach (KeyValuePair<int, TDPetSkin> item in TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance())
		{
			TDPetSkin value = item.Value;
			if (value.rowOffset != 0)
			{
				bool flag = num > 0 && value.kiboId == num && !value.isNormal;
				if (value.kiboId == petConfigId || flag)
				{
					m_skinItems.Add(new PetSkinViewData
					{
						skin = value,
						isOwned = IsSkinOwned(value),
						showRedDot = false
					});
				}
			}
		}
		RefreshSkinListState();
	}

	private static int GetSkinSortOrder(PetSkinViewData skinData)
	{
		if (skinData.skin.isNormal)
		{
			return 0;
		}
		if (!skinData.isOwned)
		{
			return 2;
		}
		return 1;
	}

	private int GetDefaultSkinId()
	{
		for (int i = 0; i < m_skinItems.Count; i++)
		{
			if (m_skinItems.get_Item(i).skin.isNormal)
			{
				return m_skinItems.get_Item(i).skin.id;
			}
		}
		if (m_skinItems.Count <= 0)
		{
			return 0;
		}
		return m_skinItems.get_Item(0).skin.id;
	}

	private int ResolveWearingSkinId(uint wearSkinId, int defaultSkinId = 0)
	{
		defaultSkinId = ((defaultSkinId != 0) ? defaultSkinId : GetDefaultSkinId());
		if (wearSkinId == 0)
		{
			return defaultSkinId;
		}
		if (GetSkinData((int)wearSkinId) == null)
		{
			return defaultSkinId;
		}
		return (int)wearSkinId;
	}

	private void SyncWearingSkinFromStore(bool syncSelectedWithCurrent)
	{
		PetData petData = m_petStore?.GetPet(m_petGuid);
		if (petData != null)
		{
			int currentWearingSkinId = m_currentWearingSkinId;
			m_currentWearingSkinId = ResolveWearingSkinId(petData.wearSkinId, GetDefaultSkinId());
			if (syncSelectedWithCurrent && (m_selectedSkinId == 0 || m_selectedSkinId == currentWearingSkinId || GetSkinData(m_selectedSkinId) == null))
			{
				m_selectedSkinId = m_currentWearingSkinId;
			}
		}
	}

	private void RefreshPage(bool centerSelectedSkin = false)
	{
		m_txtPetType.Value = ResolvePetName();
		m_skinList.Count = m_skinItems.Count;
		RefreshSkinListScrollable();
		RefreshSelectedSkinInfo();
		RefreshVisibleSkinCells();
		if (centerSelectedSkin)
		{
			CenterSelectedSkinCell();
		}
	}

	private void RefreshSkinListScrollable()
	{
		if (!(m_skinScrollView == null))
		{
			m_skinScrollView.enabled = m_skinItems.Count >= 3;
		}
	}

	private void CenterSelectedSkinCell(bool animate = false)
	{
		if (animate)
		{
			StartSkinListCenterTween();
			return;
		}
		ClearSkinListCenterTween();
		SetSelectedSkinCellToCenter();
		TimerMgr.instance.Once((float _) =>
		{
			if (!m_isClosed && m_skinListCenterTweenTimerId <= 0)
			{
				SetSelectedSkinCellToCenter();
			}
		}, 0.02f);
	}

	private void SetSelectedSkinCellToCenter()
	{
		if (TryGetSelectedSkinCenterPosition(out var targetNormalizedPosition))
		{
			m_skinScrollView.horizontalNormalizedPosition = targetNormalizedPosition;
		}
	}

	private void StartSkinListCenterTween()
	{
		ClearSkinListCenterTween();
		if (!TryGetSelectedSkinCenterPosition(out var targetNormalizedPosition))
		{
			return;
		}
		float startNormalizedPosition = m_skinScrollView.horizontalNormalizedPosition;
		if (Mathf.Approximately(startNormalizedPosition, targetNormalizedPosition))
		{
			m_skinScrollView.horizontalNormalizedPosition = targetNormalizedPosition;
			return;
		}
		AnimationCurve moveCurve = GetAnimCurve(0);
		float elapsed = 0f;
		m_skinListCenterTweenTimerId = TimerMgr.instance.Repeat((float deltaTime) =>
		{
			if (m_isClosed || m_skinScrollView == null)
			{
				ClearSkinListCenterTween();
			}
			else
			{
				elapsed += deltaTime;
				float num = Mathf.Clamp01(elapsed / 0.27f);
				float t = ((moveCurve != null) ? moveCurve.Evaluate(num) : num);
				m_skinScrollView.horizontalNormalizedPosition = ((num >= 1f) ? targetNormalizedPosition : Mathf.LerpUnclamped(startNormalizedPosition, targetNormalizedPosition, t));
				if (num >= 1f)
				{
					ClearSkinListCenterTween();
				}
			}
		}, 0f, -1, "PagePetSkinListCenterTween");
	}

	private bool TryGetSelectedSkinCenterPosition(out float targetNormalizedPosition)
	{
		targetNormalizedPosition = 0f;
		if (m_skinScrollView == null || m_skinScrollView.content == null)
		{
			return false;
		}
		int selectedSkinIndex = GetSelectedSkinIndex();
		if (selectedSkinIndex < 0 || !m_skinList.ModuleTable.TryGetCell(selectedSkinIndex, out var cell))
		{
			return false;
		}
		RectTransform rectTransform = ((cell.gameObject != null) ? (cell.gameObject.transform as RectTransform) : null);
		RectTransform content = m_skinScrollView.content;
		RectTransform rectTransform2 = ((m_skinScrollView.viewport != null) ? m_skinScrollView.viewport : (m_skinScrollView.transform as RectTransform));
		if (rectTransform == null || rectTransform2 == null)
		{
			return false;
		}
		ApplySkinListCenterPadding(rectTransform2, rectTransform);
		Canvas.ForceUpdateCanvases();
		m_skinScrollView.StopMovement();
		Bounds bounds = new Bounds(rectTransform2.rect.center, rectTransform2.rect.size);
		Bounds rectTransformBoundsInTarget = GetRectTransformBoundsInTarget(content, rectTransform2);
		float num = rectTransformBoundsInTarget.size.x - bounds.size.x;
		if (num <= 0f)
		{
			targetNormalizedPosition = 0f;
			return true;
		}
		Vector3 vector = rectTransform2.InverseTransformPoint(rectTransform.TransformPoint(rectTransform.rect.center));
		float num2 = rectTransformBoundsInTarget.min.x + bounds.center.x - vector.x;
		targetNormalizedPosition = Mathf.Clamp01((bounds.min.x - num2) / num);
		return true;
	}

	private void ApplySkinListCenterPadding(RectTransform viewportRect, RectTransform cellRect)
	{
		RectTransform content = m_skinScrollView.content;
		HorizontalLayoutGroup component = content.GetComponent<HorizontalLayoutGroup>();
		if (!(component == null))
		{
			float num = Mathf.Abs(content.lossyScale.x / viewportRect.lossyScale.x);
			if (num <= Mathf.Epsilon)
			{
				num = 1f;
			}
			float num2 = viewportRect.rect.width / num;
			int num3 = Mathf.Max(0, Mathf.RoundToInt((num2 - cellRect.rect.width) * 0.5f));
			if (component.padding.left != num3 || component.padding.right != num3)
			{
				component.padding.left = num3;
				component.padding.right = num3;
				LayoutRebuilder.ForceRebuildLayoutImmediate(content);
			}
		}
	}

	private static Bounds GetRectTransformBoundsInTarget(RectTransform source, RectTransform target)
	{
		Vector3[] array = new Vector3[4];
		source.GetWorldCorners(array);
		Bounds result = new Bounds(target.InverseTransformPoint(array[0]), Vector3.zero);
		for (int i = 1; i < array.Length; i++)
		{
			result.Encapsulate(target.InverseTransformPoint(array[i]));
		}
		return result;
	}

	private int GetSelectedSkinIndex()
	{
		for (int i = 0; i < m_skinItems.Count; i++)
		{
			if (m_skinItems.get_Item(i).skin.id == m_selectedSkinId)
			{
				return i;
			}
		}
		return -1;
	}

	private string ResolvePetName()
	{
		PetData petData = m_petStore?.GetPet(m_petGuid);
		if (petData != null && !string.IsNullOrEmpty(petData.petName))
		{
			return petData.petName;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(m_petConfigId);
		if (data.rowOffset == 0)
		{
			return string.Empty;
		}
		return data.name.value;
	}

	private PetSkinViewData GetSelectedSkinData()
	{
		if (m_selectedSkinId == 0 && m_skinItems.Count > 0)
		{
			m_selectedSkinId = m_skinItems.get_Item(0).skin.id;
		}
		for (int i = 0; i < m_skinItems.Count; i++)
		{
			if (m_skinItems.get_Item(i).skin.id == m_selectedSkinId)
			{
				return m_skinItems.get_Item(i);
			}
		}
		return null;
	}

	private PetSkinViewData GetSkinData(int skinId)
	{
		for (int i = 0; i < m_skinItems.Count; i++)
		{
			if (m_skinItems.get_Item(i).skin.id == skinId)
			{
				return m_skinItems.get_Item(i);
			}
		}
		return null;
	}

	private void RefreshSelectedSkinInfo(bool playSwitchEmotion = false)
	{
		PetSkinViewData selectedSkinData = GetSelectedSkinData();
		if (selectedSkinData == null)
		{
			m_txtTitle.Value = string.Empty;
			SetDescText(string.Empty, playAnimation: false);
			RefreshBottomState(null);
		}
		else
		{
			m_txtTitle.Value = selectedSkinData.skin.name.value;
			SetDescText(selectedSkinData.skin.desc.value);
			RefreshBottomState(selectedSkinData);
			RefreshPreviewSkin(playSwitchEmotion);
		}
	}

	private void SetDescText(string desc, bool playAnimation = true)
	{
		m_txtDesc.Value = desc;
		if (playAnimation && m_descTxtAnimation != null)
		{
			m_descTxtAnimation.Stop();
			m_descTxtAnimation.Play("anim_petskin_textpoint_change");
		}
	}

	private void SetFullShowNodeVisible(bool visible)
	{
		ClearFullShowNodeHideTimer();
		if (visible)
		{
			m_fullShowNode.Value = true;
			if (m_animRoot != null)
			{
				m_animRoot.Stop();
				m_animRoot.Play("anim_petskin_in");
			}
			ReplaySkinCellState();
			return;
		}
		if (m_animRoot == null)
		{
			m_fullShowNode.Value = false;
			return;
		}
		m_fullShowNode.Value = true;
		m_animRoot.Stop();
		m_animRoot.Play("anim_petskin_out");
		AnimationClip clip = m_animRoot.GetClip("anim_petskin_out");
		float num = ((clip != null) ? clip.length : 0f);
		if (num <= 0f)
		{
			m_fullShowNode.Value = false;
			return;
		}
		m_fullShowNodeHideTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_fullShowNodeHideTimerId = 0;
			if (!m_isClosed)
			{
				m_fullShowNode.Value = false;
			}
		}, num, "PagePetSkinFullShowNodeHide");
	}

	private void ReplaySkinCellState()
	{
		if (!m_isClosed)
		{
			for (int i = 0; i < m_skinItems.Count; i++)
			{
				m_skinList.ModuleTable.GetCellByIndex(i)?.ReplaySelectedState();
			}
		}
	}

	private int GetPetSkinIdBykiboIdAndUnitSuffix(int kiboId, string unitSuffix)
	{
		foreach (KeyValuePair<int, TDPetSkin> item in TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetInstance())
		{
			TDPetSkin value = item.Value;
			if (value.rowOffset != 0 && value.kiboId == kiboId && value.unitSuffix == unitSuffix)
			{
				return value.id;
			}
		}
		return -1;
	}

	private void RefreshBottomState(PetSkinViewData skinData)
	{
		bool value = false;
		bool value2 = false;
		bool value3 = false;
		bool value4 = false;
		if (skinData != null)
		{
			bool flag = skinData.skin.id == m_currentWearingSkinId;
			bool flag2 = true;
			int num = skinData.skin.id;
			ShopStore store = StoreManager.GetStore<ShopStore>();
			int num2 = ResolvePreviewModelPetConfigId(skinData.skin);
			if (num2 != skinData.skin.kiboId)
			{
				num = GetPetSkinIdBykiboIdAndUnitSuffix(num2, skinData.skin.unitSuffix);
			}
			flag2 = store.GetKiboFashionGoodsBuyStatus(num) || store.GetKiboFashionByLoginGiftShop(num);
			if (skinData.isOwned)
			{
				value2 = !flag;
				value3 = flag;
			}
			else if (skinData.canJumpToGetWay & flag2)
			{
				value = true;
			}
			else
			{
				value4 = true;
			}
		}
		m_goBuySkinBtn.Value = value;
		m_goWearBtn.Value = value2;
		m_goWearingTip.Value = value3;
		m_goCantBuyTip.Value = value4;
	}

	private void RefreshVisibleSkinCells()
	{
		for (int i = 0; i < m_skinItems.Count; i++)
		{
			CellPetSkinItem cellByIndex = m_skinList.ModuleTable.GetCellByIndex(i);
			if (cellByIndex != null)
			{
				RefreshSkinCell(cellByIndex, i);
			}
		}
	}

	private void RefreshSkinRedDotState()
	{
		for (int i = 0; i < m_skinItems.Count; i++)
		{
			PetSkinViewData petSkinViewData = m_skinItems.get_Item(i);
			petSkinViewData.showRedDot = ShouldShowSkinRedDot(petSkinViewData);
		}
	}

	private bool ShouldShowSkinRedDot(PetSkinViewData skinData)
	{
		if (skinData == null || !skinData.isOwned || skinData.skin.isNormal)
		{
			return false;
		}
		return !HasViewedSkin(skinData.skin.id);
	}

	private bool HasViewedSkin(int skinId)
	{
		return PlayerPrefsUtility.HasKey(GetSkinViewedKey(skinId));
	}

	private void MarkSkinViewed(int skinId)
	{
		PetSkinViewData skinData = GetSkinData(skinId);
		if (skinData != null && skinData.showRedDot)
		{
			PlayerPrefsUtility.SetString(GetSkinViewedKey(skinId), "1");
			PlayerPrefsUtility.Save();
			skinData.showRedDot = false;
		}
	}

	private static string GetSkinViewedKey(int skinId)
	{
		return string.Format("{0}_{1}_{2}", "PetSkinViewed", AzurWorld.playerMgr.myPlayerId, skinId);
	}

	private bool IsSkinOwned(TDPetSkin skinData)
	{
		if (!skinData.isNormal)
		{
			if (m_petStore != null)
			{
				return m_petStore.HasPetSkin(skinData.id);
			}
			return false;
		}
		return true;
	}

	private void RefreshSkinListState()
	{
		for (int i = 0; i < m_skinItems.Count; i++)
		{
			m_skinItems.get_Item(i).isOwned = IsSkinOwned(m_skinItems.get_Item(i).skin);
		}
		RefreshSkinRedDotState();
		m_skinItems.Sort((PetSkinViewData left, PetSkinViewData right) =>
		{
			int skinSortOrder = GetSkinSortOrder(left);
			int skinSortOrder2 = GetSkinSortOrder(right);
			return (skinSortOrder != skinSortOrder2) ? skinSortOrder.CompareTo(skinSortOrder2) : left.skin.id.CompareTo(right.skin.id);
		});
	}

	private void OnPetSkinStoreEvent(EPetStoreEvent id, VarList args)
	{
		if (!m_isClosed && m_skinItems.Count != 0)
		{
			bool syncSelectedWithCurrent = m_selectedSkinId == 0 || m_selectedSkinId == m_currentWearingSkinId || GetSkinData(m_selectedSkinId) == null;
			RefreshSkinListState();
			SyncWearingSkinFromStore(syncSelectedWithCurrent);
			RefreshPage();
		}
	}

	private void OnPetBaseStoreEvent(EPetStoreEvent id, VarList args)
	{
		if (!m_isClosed && m_skinItems.Count != 0 && args != null && args.count > 0 && args.GetUlong(0) == m_petGuid)
		{
			bool syncSelectedWithCurrent = m_selectedSkinId == 0 || m_selectedSkinId == m_currentWearingSkinId || GetSkinData(m_selectedSkinId) == null;
			SyncWearingSkinFromStore(syncSelectedWithCurrent);
			RefreshSelectedSkinInfo();
			RefreshVisibleSkinCells();
		}
	}

	private void OnAddSkinCell(GameObject go, int index, bool isAnim, CellPetSkinItem cell)
	{
		RefreshSkinCell(cell, index);
	}

	private void RefreshSkinCell(CellPetSkinItem cell, int index)
	{
		if (cell != null && index >= 0 && index < m_skinItems.Count)
		{
			PetSkinViewData petSkinViewData = m_skinItems.get_Item(index);
			int skinId = petSkinViewData.skin.id;
			cell.Refresh(skinId, petSkinViewData.iconPath, petSkinViewData.isOwned, skinId == m_currentWearingSkinId, skinId == m_selectedSkinId, petSkinViewData.showRedDot, () =>
			{
				OnClickSkinItem(skinId);
			});
		}
	}

	private void OnClickSkinItem(int skinId)
	{
		if (!ShouldIgnoreSkinItemClick())
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Qibo_Outfit_Tab_Click");
			MarkSkinViewed(skinId);
			if (m_selectedSkinId == skinId)
			{
				RefreshVisibleSkinCells();
				CenterSelectedSkinCell(animate: true);
				return;
			}
			GameAudioManager.PlaySound("Play_SFX_System_UI_Qibo_Outfit_Switch");
			m_selectedSkinId = skinId;
			RefreshSelectedSkinInfo(playSwitchEmotion: true);
			RefreshVisibleSkinCells();
			CenterSelectedSkinCell(animate: true);
		}
	}

	private bool ShouldIgnoreSkinItemClick()
	{
		if (!m_isClosed && m_cameraOffsetTweenTimerId <= 0 && m_fullShowNodeHideTimerId <= 0)
		{
			return !m_fullShowNode.Value;
		}
		return true;
	}

	private void LoadPreviewScene()
	{
		if (m_petConfigId <= 0)
		{
			return;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(m_petConfigId);
		if (data.rowOffset == 0)
		{
			return;
		}
		int houseType = data.houseType;
		if (houseType > 0)
		{
			Action t = OnPreviewSceneLoaded;
			LuaTable petManager = LuaShitManager.PetManager;
			if (petManager != null)
			{
				petManager.DoAction("asyncLoadPetDetailScene", houseType, t);
			}
		}
	}

	private void OnPreviewSceneLoaded()
	{
		if (!m_isClosed)
		{
			m_isSceneReady = true;
			RefreshPreviewSceneVisible(isVisible: true);
			ApplyPreviewCameraOffsetImmediate();
			ApplyPreviewPetRotation();
			RefreshPreviewSkin(m_pendingSwitchSkinEmotion);
		}
	}

	private void RefreshPreviewSkin(bool playSwitchEmotion = false)
	{
		if (!m_isSceneReady || m_petConfigId <= 0)
		{
			m_pendingSwitchSkinEmotion |= playSwitchEmotion;
			return;
		}
		PetSkinViewData selectedSkinData = GetSelectedSkinData();
		if (selectedSkinData == null)
		{
			return;
		}
		int t = ResolvePreviewModelPetConfigId(selectedSkinData.skin);
		m_pendingSwitchSkinEmotion = false;
		LuaTable luaTable = BuildPreviewSkinInfo(selectedSkinData.skin);
		try
		{
			int loadVersion = ++m_previewModelLoadVersion;
			int emotionVersion = (playSwitchEmotion ? (++m_switchSkinEmotionVersion) : m_switchSkinEmotionVersion);
			object t2 = null;
			Action t3 = () =>
			{
				OnPreviewModelLoaded(loadVersion, playSwitchEmotion, emotionVersion);
			};
			LuaShitManager.PetManager?.DoAction("asyncLoadPetModel", t, m_petSpecialIndex, m_isFlashPet, t2, t3, luaTable, m_starColorId);
		}
		finally
		{
			luaTable?.Dispose();
		}
	}

	private static LuaTable BuildPreviewSkinInfo(TDPetSkin skinData)
	{
		bool flag = !string.IsNullOrEmpty(skinData.unitSuffix);
		bool flag2 = !string.IsNullOrEmpty(skinData.animatorSuffix);
		if (!flag && !flag2)
		{
			return null;
		}
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("skinId", skinData.id);
		if (flag)
		{
			luaTable.Set("unitSuffix", skinData.unitSuffix);
		}
		if (flag2)
		{
			luaTable.Set("animatorSuffix", skinData.animatorSuffix);
		}
		return luaTable;
	}

	private void OnPreviewModelLoaded(int loadVersion, bool playSwitchEmotion, int emotionVersion)
	{
		if (loadVersion == m_previewModelLoadVersion && m_isSceneReady && !m_isClosed)
		{
			if (m_pendingCloseCutinAfterPreviewLoad)
			{
				m_pendingCloseCutinAfterPreviewLoad = false;
				UIManager.CloseCutin();
			}
			if (playSwitchEmotion)
			{
				PlaySwitchSkinEffect();
				PlaySwitchSkinEmotionIfLatest(emotionVersion);
			}
		}
	}

	private void PlaySwitchSkinEffect()
	{
		if (m_petBodyType > 0 && m_isSceneReady && !m_isClosed)
		{
			LuaTable petManager = LuaShitManager.PetManager;
			if (petManager != null)
			{
				petManager.DoAction("playDressupSwitchEffect", m_petBodyType);
			}
		}
	}

	private void PlaySwitchSkinEmotionIfLatest(int emotionVersion)
	{
		if (emotionVersion != m_switchSkinEmotionVersion || !m_isSceneReady || m_isClosed)
		{
			return;
		}
		ClearSwitchSkinEmotionTimer();
		int num = UnityEngine.Random.Range(0, s_switchSkinExpressionIds.Length);
		LuaTable petManager = LuaShitManager.PetManager;
		if (petManager != null)
		{
			petManager.DoAction("playExpression", s_switchSkinExpressionIds[num]);
		}
		float switchSkinEmotionPlayTime = GetSwitchSkinEmotionPlayTime();
		if (switchSkinEmotionPlayTime <= 0f)
		{
			RestoreDefaultPreviewExpression();
			return;
		}
		m_switchSkinEmotionTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_switchSkinEmotionTimerId = 0;
			if (emotionVersion == m_switchSkinEmotionVersion && !m_isClosed)
			{
				RestoreDefaultPreviewExpression();
			}
		}, switchSkinEmotionPlayTime, "PagePetSkinSwitchEmotion");
	}

	private static float GetSwitchSkinEmotionPlayTime()
	{
		TDGame data = TDGameTable.GetData("KIBO_SKIN_EMOTION_PLAYTIME");
		if (data == default(TDGame))
		{
			return 3f;
		}
		int intVal = data.intVal;
		return Mathf.Max(0f, intVal);
	}

	private void CancelSwitchSkinEmotion(bool resetToDefault)
	{
		ClearSwitchSkinEmotionTimer();
		m_pendingSwitchSkinEmotion = false;
		m_switchSkinEmotionVersion++;
		if (resetToDefault)
		{
			RestoreDefaultPreviewExpression();
		}
	}

	private void ClearSwitchSkinEmotionTimer()
	{
		if (m_switchSkinEmotionTimerId > 0)
		{
			TimerMgr.instance.Stop(m_switchSkinEmotionTimerId);
			m_switchSkinEmotionTimerId = 0;
		}
	}

	private void RestoreDefaultPreviewExpression()
	{
		if (m_isSceneReady && !m_isClosed)
		{
			LuaTable petManager = LuaShitManager.PetManager;
			if (petManager != null)
			{
				petManager.DoAction("playExpression");
			}
		}
	}

	private void RefreshPreviewSceneVisible(bool isVisible)
	{
		LuaTable petManager = LuaShitManager.PetManager;
		if (petManager != null)
		{
			petManager.DoAction("setSceneArtActive", isVisible, LuaCallMode.Self);
		}
	}

	private void OnDragBegin(Vector2 pos)
	{
		m_oldDragX = pos.x;
		m_dragDistanceX = 0f;
		ApplyPreviewPetRotation();
	}

	private void OnDrag(Vector2 pos)
	{
		float num = m_oldDragX - pos.x;
		m_dragDistanceX += Mathf.Abs(num);
		float num2 = num * 0.3f;
		m_previewPetEuler = new Vector3(0f, m_previewPetEuler.y + num2, 0f);
		ApplyPreviewPetRotation();
		m_oldDragX = pos.x;
	}

	private void OnDragEnd(Vector2 pos)
	{
		float num = m_oldDragX - pos.x;
		m_dragDistanceX += Mathf.Abs(num);
		float num2 = num * 0.3f;
		m_previewPetEuler = new Vector3(0f, m_previewPetEuler.y + num2, 0f);
		ApplyPreviewPetRotation();
		m_oldDragX = pos.x;
		if (m_dragDistanceX >= 5f)
		{
			m_suppressEmptyClickUntilTime = Time.unscaledTime + 0.15f;
		}
	}

	private void ApplyPreviewPetRotation()
	{
		if (m_isSceneReady && !m_isClosed)
		{
			LuaTable petManager = LuaShitManager.PetManager;
			if (petManager != null)
			{
				petManager.DoAction("setScenePetRot", m_previewPetEuler);
			}
		}
	}

	private void OnClickNoUi()
	{
		SetFullShowNodeVisible(visible: false);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: false);
		StartPreviewCameraOffsetTween(GetNoUiCameraOffsetX(), 1, 0.83f);
	}

	private void OnClickEmpty()
	{
		if (!(Time.unscaledTime <= m_suppressEmptyClickUntilTime))
		{
			if (m_fullShowNodeHideTimerId > 0 || !m_fullShowNode.Value)
			{
				SetFullShowNodeVisible(visible: true);
				AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: true);
			}
			StartPreviewCameraOffsetTween(0f, 0, 1f);
		}
	}

	private float GetNoUiCameraOffsetX()
	{
		if (m_petBodyType <= 0)
		{
			return 0f;
		}
		IReadOnlyList<float> readOnlyList = TDGameTable.GetData("KIBO_SKIN_DISPLAY_DELTA_X").floatListVal();
		int num = m_petBodyType - 1;
		if (readOnlyList == null || num < 0 || num >= readOnlyList.Count)
		{
			return 0f;
		}
		return readOnlyList.get_Item(num);
	}

	private void StartPreviewCameraOffsetTween(float targetOffsetX, int curveIndex, float duration)
	{
		ClearCameraOffsetTween();
		if (Mathf.Approximately(m_currentCameraOffsetX, targetOffsetX))
		{
			return;
		}
		if (!m_isSceneReady || m_isClosed)
		{
			m_currentCameraOffsetX = targetOffsetX;
			return;
		}
		float startOffsetX = m_currentCameraOffsetX;
		AnimationCurve moveCurve = GetAnimCurve(curveIndex);
		float elapsed = 0f;
		m_cameraOffsetTweenTimerId = TimerMgr.instance.Repeat((float deltaTime) =>
		{
			if (m_isClosed)
			{
				ClearCameraOffsetTween();
			}
			else
			{
				elapsed += deltaTime;
				float num = ((duration <= 0f) ? 1f : Mathf.Clamp01(elapsed / duration));
				float t = ((moveCurve != null) ? moveCurve.Evaluate(num) : num);
				float num2 = ((num >= 1f) ? targetOffsetX : Mathf.LerpUnclamped(startOffsetX, targetOffsetX, t));
				ApplyPreviewCameraOffsetDelta(num2 - m_currentCameraOffsetX);
				m_currentCameraOffsetX = num2;
				if (num >= 1f)
				{
					ClearCameraOffsetTween();
				}
			}
		}, 0f, -1, "PagePetSkinCameraOffsetTween");
	}

	private AnimationCurve GetAnimCurve(int curveIndex)
	{
		if (m_animCurveHolder?.curves == null || curveIndex < 0 || curveIndex >= m_animCurveHolder.curves.Count)
		{
			return null;
		}
		return m_animCurveHolder.curves.get_Item(curveIndex);
	}

	private void ClearSkinListCenterTween()
	{
		if (m_skinListCenterTweenTimerId > 0)
		{
			TimerMgr.instance.Stop(m_skinListCenterTweenTimerId);
			m_skinListCenterTweenTimerId = 0;
		}
	}

	private void ClearFullShowNodeHideTimer()
	{
		if (m_fullShowNodeHideTimerId > 0)
		{
			TimerMgr.instance.Stop(m_fullShowNodeHideTimerId);
			m_fullShowNodeHideTimerId = 0;
		}
	}

	private void ApplyPreviewCameraOffsetImmediate()
	{
		if (m_isSceneReady && !m_isClosed && !Mathf.Approximately(m_currentCameraOffsetX, 0f))
		{
			LuaTable petManager = LuaShitManager.PetManager;
			if (petManager != null)
			{
				petManager.DoAction("setCameraNodePosOffset", new Vector3(m_currentCameraOffsetX, 0f, 0f));
			}
		}
	}

	private void ApplyPreviewCameraOffsetDelta(float deltaOffsetX)
	{
		if (m_isSceneReady && !m_isClosed && !Mathf.Approximately(deltaOffsetX, 0f))
		{
			LuaTable petManager = LuaShitManager.PetManager;
			if (petManager != null)
			{
				petManager.DoAction("setCameraNodePosOffset", new Vector3(deltaOffsetX, 0f, 0f));
			}
		}
	}

	private void ClearCameraOffsetTween()
	{
		if (m_cameraOffsetTweenTimerId > 0)
		{
			TimerMgr.instance.Stop(m_cameraOffsetTweenTimerId);
			m_cameraOffsetTweenTimerId = 0;
		}
	}

	private void OnClickBuySkin()
	{
		PetSkinViewData selectedSkinData = GetSelectedSkinData();
		if (selectedSkinData != null && !selectedSkinData.isOwned && selectedSkinData.canJumpToGetWay)
		{
			JumpToSkinBuyWay(selectedSkinData.skin.GetSkinBuyWay());
		}
	}

	private void OnClickWearSkin()
	{
		PetSkinViewData selectedSkinData = GetSelectedSkinData();
		if (selectedSkinData != null && selectedSkinData.isOwned && selectedSkinData.skin.id != m_currentWearingSkinId)
		{
			RequestWearSkin(selectedSkinData.skin.id);
		}
	}

	private void RequestWearSkin(int skinId)
	{
		if (m_petGuid == 0L || m_isWearSkinRequesting)
		{
			return;
		}
		if (m_petStore == null)
		{
			m_petStore = StoreManager.GetStore<PetStore>();
		}
		PetSkinViewData skinData = GetSkinData(skinId);
		if (skinData == null || !skinData.isOwned)
		{
			return;
		}
		uint requestSkinId = ((!skinData.skin.isNormal) ? ((uint)skinId) : 0u);
		PetManager petMgr = AzurWorld.petMgr;
		if (petMgr == null)
		{
			return;
		}
		m_isWearSkinRequesting = true;
		int requestVersion = ++m_wearSkinRequestVersion;
		petMgr.ReqWearPetSkin(m_petGuid, requestSkinId, (int errorCode, object rspData) =>
		{
			if (requestVersion == m_wearSkinRequestVersion)
			{
				m_isWearSkinRequesting = false;
				if (errorCode == 0)
				{
					uint wearSkinId = ((rspData is SCPetWearPetSkinRsp sCPetWearPetSkinRsp && sCPetWearPetSkinRsp.ShouldSerializeSkinId()) ? sCPetWearPetSkinRsp.skinId : requestSkinId);
					PetData petData = m_petStore?.GetPet(m_petGuid);
					if (petData != null)
					{
						petData.wearSkinId = wearSkinId;
						EventAdapter<EPetStoreEvent>.instance.Dispatch(EPetStoreEvent.refreshSinglePet, VarList.Get() < m_petGuid);
					}
					AzurWorld.petMgr?.PlayPetVoiceSound(m_petConfigId, "Greeting");
				}
			}
		});
	}

	private void JumpToSkinBuyWay(int skinBuyWay)
	{
		AzurWorld.JumpMgr.JumpToCs(skinBuyWay);
	}

	private static void ShowPlaceholderTip(string content)
	{
		if (!string.IsNullOrEmpty(content))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(content);
		}
	}

	public void OnEsc()
	{
		if (!m_isClosed)
		{
			if (IsInNoUiMode())
			{
				ExitNoUiModeGamepad();
			}
			else
			{
				UIManager.Close(name);
			}
		}
	}

	private void OnShoulderL1(bool isPress)
	{
		if (!isPress || m_skinItems.Count == 0)
		{
			return;
		}
		int selectedSkinIndex = GetSelectedSkinIndex();
		if (selectedSkinIndex < 0)
		{
			return;
		}
		if (selectedSkinIndex == m_skinItems.Count - 1)
		{
			m_R1_IconRoot.Value = true;
		}
		int num = selectedSkinIndex - 1;
		if (num >= 0)
		{
			if (num == 0)
			{
				m_L1_IconRoot.Value = false;
			}
			OnClickSkinItem(m_skinItems.get_Item(num).skin.id);
		}
	}

	private void OnShoulderR1(bool isPress)
	{
		if (!isPress || m_skinItems.Count == 0)
		{
			return;
		}
		int selectedSkinIndex = GetSelectedSkinIndex();
		if (selectedSkinIndex < 0)
		{
			return;
		}
		if (selectedSkinIndex == 0)
		{
			m_L1_IconRoot.Value = true;
		}
		int num = selectedSkinIndex + 1;
		if (num < m_skinItems.Count)
		{
			if (num == m_skinItems.Count - 1)
			{
				m_R1_IconRoot.Value = false;
			}
			OnClickSkinItem(m_skinItems.get_Item(num).skin.id);
		}
	}

	private bool IsInNoUiMode()
	{
		if (m_fullShowNodeHideTimerId <= 0)
		{
			return !m_fullShowNode.Value;
		}
		return true;
	}

	private void ExitNoUiModeGamepad()
	{
		if (IsInNoUiMode())
		{
			SetFullShowNodeVisible(visible: true);
			AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: true);
		}
		StartPreviewCameraOffsetTween(0f, 0, 1f);
	}

	private void StartGamepadPolling()
	{
		ClearGamepadPolling();
		m_gamepadTimerId = TimerMgr.instance.Repeat((float deltaTime) =>
		{
			if (m_isClosed)
			{
				ClearGamepadPolling();
			}
			else
			{
				Vector2 rStickValue = InputManager.GetRStickValue();
				if (Mathf.Abs(rStickValue.x) > 0.01f)
				{
					m_previewPetEuler = new Vector3(0f, m_previewPetEuler.y + rStickValue.x * 120f * deltaTime, 0f);
					ApplyPreviewPetRotation();
				}
			}
		}, 0f, -1, "PagePetSkinGamepadNoUi");
	}

	private void ClearGamepadPolling()
	{
		if (m_gamepadTimerId > 0)
		{
			TimerMgr.instance.Stop(m_gamepadTimerId);
			m_gamepadTimerId = 0;
		}
	}

	public override bool GamepadEsc()
	{
		if (!InputManager.IsEnableGamePad || m_isClosed)
		{
			return false;
		}
		if (IsInNoUiMode())
		{
			ExitNoUiModeGamepad();
			return true;
		}
		return UIPageAreaStateMachine.instance.OnPageEsc(name);
	}
}
