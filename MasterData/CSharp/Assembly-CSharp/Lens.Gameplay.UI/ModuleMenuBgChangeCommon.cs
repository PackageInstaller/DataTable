using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using CriWare;
using CriWare.CriMana;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.MainCity;
using Lens.Gameplay.Utility;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.UI;
using YooAsset;

namespace Lens.Gameplay.UI;

public class ModuleMenuBgChangeCommon : UIModule, IModuleMenuBgChangeMainUiVisibility, IModuleMenuBgChangeSlotDrag
{
	internal enum EEscBackgroundAssetFormat
	{
		None,
		PrefabCg,
		VideoAddPrefab,
		VideoUsm,
		StaticImage
	}

	internal readonly struct EscBackgroundPreviewPaths(bool valid, string[] cgPath, string[] video, string[] resourcePath, string staticIllustPath = null, string videoSound = null, string animationSound = null, int videoLengthMs = 0, Vector2 prefabScale = default(Vector2), Vector2 resourceOffsetPos = default(Vector2), int linesItemId = 0, int linesItemType = 0)
	{
		public readonly bool Valid = valid;

		public readonly string[] CgPath = cgPath;

		public readonly string[] Video = video;

		public readonly string[] ResourcePath = resourcePath;

		public readonly string StaticIllustPath = staticIllustPath;

		public readonly string VideoSound = videoSound;

		public readonly string AnimationSound = animationSound;

		public readonly int VideoLengthMs = videoLengthMs;

		public readonly Vector2 ResourceOffsetPos = resourceOffsetPos;

		public readonly Vector2 PrefabScale = prefabScale;

		public readonly int LinesItemId = linesItemId;

		public readonly int LinesItemType = linesItemType;

		public static EscBackgroundPreviewPaths FromPetStoryEscRow(TDEscBackground escRow)
		{
			if (escRow.id <= 0 || escRow.kiboId <= 0)
			{
				return default;
			}
			string text = $"Assets/ResourcesAssets/UI/StoryAnim2D/pre_storyAnim2D_{escRow.kiboId}.prefab";
			return new EscBackgroundPreviewPaths(valid: true, new string[1] { text }, null, null);
		}

		public static EscBackgroundPreviewPaths FromSoulEssenceRow(TDSoulessence soulTpl)
		{
			if (soulTpl.id <= 0)
			{
				return default;
			}
			return new EscBackgroundPreviewPaths(valid: true, soulTpl.cgPath, soulTpl.video, soulTpl.resourcePath, null, soulTpl.videoSound, soulTpl.animationSound);
		}

		public static EscBackgroundPreviewPaths FromStaticIllustEscRow(TDEscBackground escRow)
		{
			if (escRow.id <= 0)
			{
				return default;
			}
			string staticIllustPath = GetStaticIllustPath(escRow);
			if (!string.IsNullOrEmpty(staticIllustPath))
			{
				return new EscBackgroundPreviewPaths(valid: true, null, null, null, staticIllustPath);
			}
			return default;
		}

		public static EscBackgroundPreviewPaths FromHeroStoryEscRow(TDEscBackground escRow, TDSoulessence soulTpl)
		{
			if (escRow.id <= 0)
			{
				return default;
			}
			string text = BuildHeroStoryCgLoopUsmVideoPath(escRow);
			string[] array = ((soulTpl.id > 0) ? soulTpl.cgPath : null);
			string[] array2 = ((soulTpl.id > 0) ? soulTpl.resourcePath : null);
			bool flag = !string.IsNullOrEmpty(text);
			bool flag2 = array != null && array.Length != 0 && !string.IsNullOrEmpty(array[0]);
			bool flag3 = array2 != null && array2.Length != 0 && !string.IsNullOrEmpty(array2[0]);
			bool flag4 = !string.IsNullOrEmpty(GetStaticIllustPath(escRow));
			if (!flag && !flag2 && !flag3 && !flag4)
			{
				return default;
			}
			string[] video = ((!flag) ? Array.Empty<string>() : new string[1] { text });
			string animationSound = (((soulTpl.id > 0) & flag2) ? soulTpl.animationSound : null);
			return new EscBackgroundPreviewPaths(valid: true, array, video, array2, GetStaticIllustPath(escRow), null, animationSound);
		}

		public static EscBackgroundPreviewPaths FromHeroRow(TDEscBackground escRow, TDHeroClothing heroClothing)
		{
			if (escRow.id <= 0 || heroClothing.clothingid <= 0)
			{
				return default;
			}
			switch (NormalizeEscBackgroundAssetFormat(escRow.resourceType))
			{
			case EEscBackgroundAssetFormat.PrefabCg:
			{
				string[] illustrationSpine = heroClothing.illustrationSpine;
				if (illustrationSpine == null || illustrationSpine.Length == 0 || string.IsNullOrEmpty(illustrationSpine[0]))
				{
					return default;
				}
				return new EscBackgroundPreviewPaths(valid: true, illustrationSpine, null, null);
			}
			case EEscBackgroundAssetFormat.VideoAddPrefab:
			{
				string[] gachaVideo = heroClothing.gachaVideo;
				string[] gachaSpine = heroClothing.gachaSpine;
				bool flag2 = gachaVideo != null && gachaVideo.Length > 1 && !string.IsNullOrEmpty(gachaVideo[1]);
				bool flag3 = gachaSpine != null && gachaSpine.Length != 0 && !string.IsNullOrEmpty(gachaSpine[0]);
				if (!flag2 && !flag3)
				{
					return default;
				}
				ResolveHeroClothingResourceOffset(heroClothing, out var pos2, out var scale2);
				string videoSound = (flag2 ? TryBuildHeroGachaVideoSound(escRow, heroClothing) : null);
				int linesItemId = ((escRow.heroId > 0) ? escRow.heroId : heroClothing.hero);
				string[] video = ((!flag2) ? Array.Empty<string>() : new string[1] { gachaVideo[1] });
				return new EscBackgroundPreviewPaths(valid: true, gachaSpine, video, null, null, videoSound, null, heroClothing.gachaVideolength, scale2, pos2, linesItemId, 1);
			}
			case EEscBackgroundAssetFormat.StaticImage:
			{
				bool flag = false;
				string text;
				if (escRow.skinId > 0)
				{
					string[] illustration = heroClothing.illustration;
					text = ((illustration != null && illustration.Length != 0) ? illustration[0] : null);
				}
				else
				{
					string[] avatarTexture = heroClothing.avatarTexture;
					text = ((avatarTexture != null && avatarTexture.Length > 10) ? avatarTexture[10] : null);
					flag = !string.IsNullOrEmpty(text);
				}
				if (string.IsNullOrEmpty(text))
				{
					return default;
				}
				if (!flag)
				{
					return new EscBackgroundPreviewPaths(valid: true, null, null, null, text);
				}
				ResolveHeroClothingResourceOffset(heroClothing, out var pos, out var scale);
				return new EscBackgroundPreviewPaths(valid: true, null, null, null, text, null, null, 0, scale, pos);
			}
			default:
				return default;
			}
		}

		private static void ResolveHeroClothingResourceOffset(TDHeroClothing heroClothing, out Vector2 pos, out Vector2 scale)
		{
			pos = Vector2.zero;
			scale = Vector2.zero;
			List<string> resourceoffset = heroClothing.resourceoffset;
			if (resourceoffset == null || resourceoffset.Count == 0)
			{
				return;
			}
			foreach (string item in resourceoffset)
			{
				TDProfileImageOffset data = TDBaseTable<TDProfileImageOffsetTable, TDProfileImageOffset, VString>.GetData(item.ToVString());
				if (!(data == null))
				{
					if (data.offsetPos != null && data.offsetPos.Count >= 2)
					{
						pos = new Vector2(data.offsetPos.get_Item(0), data.offsetPos.get_Item(1));
					}
					if (data.offsetScale != null && data.offsetScale.Count >= 2)
					{
						scale = new Vector2(data.offsetScale.get_Item(0), data.offsetScale.get_Item(1));
					}
				}
			}
		}

		private static string GetStaticIllustPath(TDEscBackground escRow)
		{
			string illustName = escRow.illustName;
			if (!string.IsNullOrEmpty(illustName))
			{
				return illustName;
			}
			return null;
		}
	}

	protected const string ON_CLICK_CHANGE = "onClick_change";

	protected const string ACTIVE_CHANGE = "activeChange";

	protected const string ACTIVE_USED = "activeUsed";

	protected const string PATH_PERFAB_CG = "pathPerfabCg";

	protected const string LIST_RES = "list_res";

	protected const string ON_CLICK_TAB1 = "onClick_tab1";

	protected const string ON_CLICK_TAB2 = "onClick_tab2";

	protected const string TAB1 = "tab1";

	protected const string TAB2 = "tab2";

	protected const string SLOT1 = "slot1";

	protected const string SLOT2 = "slot2";

	protected const string SLOT3 = "slot3";

	protected const string SLOT4 = "slot4";

	protected const string SLOT5 = "slot5";

	protected const string DRAG_ROOT = "dragRoot";

	protected const string IMG_DRAG = "img_drag";

	protected const string ACTIVE_EMPTY = "activeEmpty";

	protected const string TXT_EMPTY = "txt_empty";

	protected const string ACTIVE_UI_ROOT = "activeUIRoot";

	protected const string ON_CLICK_PLAY_MODE = "onClick_playMode";

	protected const string ON_CLICK_HIDE_MODE = "onClick_hideMode";

	protected const string ACTIVE_HIDE_MODE = "activeHideMode";

	protected const string ON_CLICK_SEQUNSE = "onClick_sequnse";

	protected const string ON_CLICK_RANDOM = "onClick_random";

	protected const string ACTIVE_RECT_TIMELINE = "activeRectTimeline";

	protected const string ACTIVE_RECT_SPINE = "activeRectSpine";

	protected const string ACTIVE_RECT_IMG = "activeRectImg";

	protected const string ACTIVE_RECT_VIDEO = "activeRectVideo";

	protected const string ACTIVE_RECT_PERFAB = "activeRectPerfab";

	protected const string IMG_STATIC = "img_static";

	protected const string ACTIVE_PLAY_MODE = "activePlayMode";

	protected const string IMG_PLAY_MODE = "img_playMode";

	protected const string ACTIVE_SELECT_SEQ = "activeSelectSeq";

	protected const string ACTIVE_SELECT_RAN = "activeSelectRan";

	protected const string COLOR_ICON_SEQ = "color_iconSeq";

	protected const string COLOR_ICON_RAN = "color_iconRan";

	protected const string COLOR_TXT_SEQ = "color_txtSeq";

	protected const string COLOR_TXT_RAN = "color_txtRan";

	protected const string BG_ROLE = "bg_role";

	protected const string GO_VIDEO_LINES = " go_videoLines";

	protected const string MODULE_VIDEO_LINES = "moduleVideoLines";

	protected const string IMG_BG_ROLE = "img_bgRole";

	protected LButtonBinderWrap<UnityAction> m_onClickChange;

	protected GameObjectBinderWrapBool m_activeChange;

	protected GameObjectBinderWrapBool m_activeUsed;

	protected LPaintingScalerBinderWrap<string> m_pathPerfabCg;

	protected LTableViewBinderWrapTable m_listRes;

	protected LButtonBinderWrap<UnityAction> m_onClickTab1;

	protected LButtonBinderWrap<UnityAction> m_onClickTab2;

	protected UIBindingBinderWrap<CellMenuBgTab> m_tab1;

	protected UIBindingBinderWrap<CellMenuBgTab> m_tab2;

	protected UIBindingBinderWrap<CellMenuBgChangeSlot> m_slot1;

	protected UIBindingBinderWrap<CellMenuBgChangeSlot> m_slot2;

	protected UIBindingBinderWrap<CellMenuBgChangeSlot> m_slot3;

	protected UIBindingBinderWrap<CellMenuBgChangeSlot> m_slot4;

	protected UIBindingBinderWrap<CellMenuBgChangeSlot> m_slot5;

	protected GameObjectBinderWrapBool m_dragRoot;

	protected LImageBinderWrap<string> m_imgDrag;

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEmpty;

	protected GameObjectBinderWrapBool m_activeUIRoot;

	protected LButtonBinderWrap<UnityAction> m_onClickPlayMode;

	protected LButtonBinderWrap<UnityAction> m_onClickHideMode;

	protected GameObjectBinderWrapBool m_activeHideMode;

	protected LButtonBinderWrap<UnityAction> m_onClickSequnse;

	protected LButtonBinderWrap<UnityAction> m_onClickRandom;

	protected GameObjectBinderWrapBool m_activeRectTimeline;

	protected GameObjectBinderWrapBool m_activeRectSpine;

	protected GameObjectBinderWrapBool m_activeRectImg;

	protected GameObjectBinderWrapBool m_activeRectVideo;

	protected GameObjectBinderWrapBool m_activeRectPerfab;

	protected LImageBinderWrap<string> m_imgStatic;

	protected GameObjectBinderWrapBool m_activePlayMode;

	protected LImageBinderWrap<string> m_imgPlayMode;

	protected GameObjectBinderWrapBool m_activeSelectSeq;

	protected GameObjectBinderWrapBool m_activeSelectRan;

	protected LImageBinderWrapColor m_colorIconSeq;

	protected LImageBinderWrapColor m_colorIconRan;

	protected LTextMeshProUGUIBinderWrapColor m_colorTxtSeq;

	protected LTextMeshProUGUIBinderWrapColor m_colorTxtRan;

	protected GameObjectBinderWrapBool m_bgRole;

	protected GameObjectBinderWrapBool m_goVideoLines;

	protected UIBindingBinderWrap<ModuleVideoLines> m_moduleVideoLines;

	protected LImageBinderWrap<string> m_imgBgRole;

	private UnityAction<GameObject, int, bool, CellMenuBgChange> m_list_res_CellMenuBgChange_action;

	private TableComponent<CellMenuBgChange> m_list_resCellMenuBgChangeTable;

	protected const string RECT_VIDEO_BOX = "rect_videoBox";

	protected const string PREFAB_BOX = "prefabBox";

	protected const string RECT_SPINE = "rect_spine";

	protected const string RECT_VIDEO = "rect_video";

	protected const string BG_ANIMATION = "bg_animation";

	protected const string RATIO_VIDEO = "ratio_video";

	protected RectTransform m_rectVideoBox;

	protected LPaintingScaler m_prefabBox;

	protected SkeletonGraphic m_rectSpine;

	protected CriManaMovieControllerForUI m_rectVideo;

	protected UnityEngine.Animation m_bgAnimation;

	protected AspectRatioFitter m_ratioVideo;

	private EMainMenuBgTabType m_backgroundTab = EMainMenuBgTabType.HeroSoul;

	private EMenuBgChangeCommonSubTab m_commonSubTab;

	private readonly int[] m_slotTableIds = new int[5];

	private EMainMenuBgPlayMode m_playMode = EMainMenuBgPlayMode.Sequential;

	private const string ImgPlayModeIconRandom = "UI/Atlas/MainCity/tex_esc_ui_icon_04.png";

	private const string ImgPlayModeIconSequential = "UI/Atlas/MainCity/tex_esc_ui_icon_05.png";

	private const string BG_CHANGE_ANIM_CLIP = "anim_modulemenubgchange_bgchange";

	internal const float VideoAspectRatioHeroGacha = 2.388889f;

	internal const float VideoAspectRatioDefault = 1.777778f;

	private static readonly Color PlayModeSelectedColor = new Color(1f, 1f, 1f, 1f);

	private static readonly Color PlayModeUnselectedColor = new Color(0.5725f, 0.5725f, 0.5725f, 1f);

	private UIBindingBinderWrap<CellMenuBgChangeSlot>[] m_slotCells;

	private readonly List<int> m_resSortedTableIds = new List<int>();

	private const string PrefabBoxComponentName = "prefabBox";

	private int m_previewEscBgId;

	private int m_lastRefreshResListFrame = -1;

	private EMainMenuBgResType m_lastRefreshResListType;

	private int m_slotDragSourceIndex = -1;

	private bool m_slotDragSessionActive;

	private int m_slotPinHighlightIndex = -1;

	private int m_slotDragHoverHighlightIndex = -1;

	private int m_listResHighlightEscBgId;

	private RectTransform m_rectTimelineRoot;

	private GameObject m_timelineSpawnedGo;

	private PlayableDirector m_timelineDirector;

	private Action m_timelineStoppedContinuation;

	private Action m_videoPlayEndContinuation;

	private Coroutine m_videoSwitchCoroutine;

	private int m_videoSwitchGeneration;

	private AssetHandle m_spineSkeletonAssetHandle;

	private const string ScrollAreaName = "ScrollArea";

	private const string BottomGroupNormalCommon = "NormalCommon";

	private const string BottomGroupMoveCommon = "MoveCommon";

	private bool m_scrollAreaGamepadInputRegistered;

	private bool m_scrollAreaPickBackRegistered;

	private int m_gamepadPickSourceIndex = -1;

	public EMainMenuBgPlayMode PlayMode => m_playMode;

	public event Action OnPrefabCgLoadCompleted;

	private void AddlistResAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellBgResItem")
		{
			CellMenuBgChange arg = m_list_resCellMenuBgChangeTable.Spawn(go, index);
			m_list_res_CellMenuBgChange_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectVideoBox = bind.GetComponent<RectTransform>("rect_videoBox");
		m_prefabBox = bind.GetComponent<LPaintingScaler>("prefabBox");
		m_rectSpine = bind.GetComponent<SkeletonGraphic>("rect_spine");
		m_rectVideo = bind.GetComponent<CriManaMovieControllerForUI>("rect_video");
		m_bgAnimation = bind.GetComponent<UnityEngine.Animation>("bg_animation");
		m_ratioVideo = bind.GetComponent<AspectRatioFitter>("ratio_video");
		m_onClickChange = new LButtonBinderWrap<UnityAction>("onClick_change", bind);
		m_activeChange = new GameObjectBinderWrapBool("activeChange", bind);
		m_activeUsed = new GameObjectBinderWrapBool("activeUsed", bind);
		m_pathPerfabCg = new LPaintingScalerBinderWrap<string>("pathPerfabCg", bind);
		m_listRes = new LTableViewBinderWrapTable("list_res", bind);
		m_onClickTab1 = new LButtonBinderWrap<UnityAction>("onClick_tab1", bind);
		m_onClickTab2 = new LButtonBinderWrap<UnityAction>("onClick_tab2", bind);
		m_tab1 = new UIBindingBinderWrap<CellMenuBgTab>("tab1", bind, this);
		m_tab2 = new UIBindingBinderWrap<CellMenuBgTab>("tab2", bind, this);
		m_slot1 = new UIBindingBinderWrap<CellMenuBgChangeSlot>("slot1", bind, this);
		m_slot2 = new UIBindingBinderWrap<CellMenuBgChangeSlot>("slot2", bind, this);
		m_slot3 = new UIBindingBinderWrap<CellMenuBgChangeSlot>("slot3", bind, this);
		m_slot4 = new UIBindingBinderWrap<CellMenuBgChangeSlot>("slot4", bind, this);
		m_slot5 = new UIBindingBinderWrap<CellMenuBgChangeSlot>("slot5", bind, this);
		m_dragRoot = new GameObjectBinderWrapBool("dragRoot", bind);
		m_imgDrag = new LImageBinderWrap<string>("img_drag", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("activeEmpty", bind);
		m_txtEmpty = new LTextMeshProUGUIBinderWrap<string>("txt_empty", bind);
		m_activeUIRoot = new GameObjectBinderWrapBool("activeUIRoot", bind);
		m_onClickPlayMode = new LButtonBinderWrap<UnityAction>("onClick_playMode", bind);
		m_onClickHideMode = new LButtonBinderWrap<UnityAction>("onClick_hideMode", bind);
		m_activeHideMode = new GameObjectBinderWrapBool("activeHideMode", bind);
		m_onClickSequnse = new LButtonBinderWrap<UnityAction>("onClick_sequnse", bind);
		m_onClickRandom = new LButtonBinderWrap<UnityAction>("onClick_random", bind);
		m_activeRectTimeline = new GameObjectBinderWrapBool("activeRectTimeline", bind);
		m_activeRectSpine = new GameObjectBinderWrapBool("activeRectSpine", bind);
		m_activeRectImg = new GameObjectBinderWrapBool("activeRectImg", bind);
		m_activeRectVideo = new GameObjectBinderWrapBool("activeRectVideo", bind);
		m_activeRectPerfab = new GameObjectBinderWrapBool("activeRectPerfab", bind);
		m_imgStatic = new LImageBinderWrap<string>("img_static", bind);
		m_activePlayMode = new GameObjectBinderWrapBool("activePlayMode", bind);
		m_imgPlayMode = new LImageBinderWrap<string>("img_playMode", bind);
		m_activeSelectSeq = new GameObjectBinderWrapBool("activeSelectSeq", bind);
		m_activeSelectRan = new GameObjectBinderWrapBool("activeSelectRan", bind);
		m_colorIconSeq = new LImageBinderWrapColor("color_iconSeq", bind);
		m_colorIconRan = new LImageBinderWrapColor("color_iconRan", bind);
		m_colorTxtSeq = new LTextMeshProUGUIBinderWrapColor("color_txtSeq", bind);
		m_colorTxtRan = new LTextMeshProUGUIBinderWrapColor("color_txtRan", bind);
		m_bgRole = new GameObjectBinderWrapBool("bg_role", bind);
		m_goVideoLines = new GameObjectBinderWrapBool(" go_videoLines", bind);
		m_moduleVideoLines = new UIBindingBinderWrap<ModuleVideoLines>("moduleVideoLines", bind, this);
		m_imgBgRole = new LImageBinderWrap<string>("img_bgRole", bind);
		m_list_resCellMenuBgChangeTable = AddComponent<TableComponent<CellMenuBgChange>>();
		m_listRes.SetOnAddAction(AddlistResAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_tab1.Dispose();
		m_tab2.Dispose();
		m_slot1.Dispose();
		m_slot2.Dispose();
		m_slot3.Dispose();
		m_slot4.Dispose();
		m_slot5.Dispose();
		m_moduleVideoLines.Dispose();
	}

	internal static void ApplyHeroClothingResourceOffset(RectTransform rect, Vector2 pos, Vector2 scale)
	{
		if (!(rect == null))
		{
			rect.anchoredPosition = pos;
			rect.localScale = ((scale != Vector2.zero) ? new Vector3(scale.x, scale.y, 1f) : Vector3.one);
		}
	}

	internal static void ApplyUsmVideoResourceOffset(RectTransform rect, Vector2 pos)
	{
		if (!(rect == null))
		{
			rect.anchoredPosition = pos;
		}
	}

	internal static RectTransform GetBinderRectTransform(BindDataComponent.BindData bindData)
	{
		if (bindData.obj is RectTransform result)
		{
			return result;
		}
		if (bindData.obj is Component component)
		{
			return component.transform as RectTransform;
		}
		return null;
	}

	internal static string GetEscBackgroundResIconPath(TDEscBackground escRow, int index = 0)
	{
		string[] icon = escRow.icon;
		if (icon == null || index < 0 || index >= icon.Length)
		{
			return string.Empty;
		}
		return icon[index] ?? string.Empty;
	}

	internal static string GetEscBackgroundTypePath(TDEscBackground escRow, int index = 0)
	{
		string[] backgroundType = escRow.backgroundType;
		if (backgroundType == null || index < 0 || index >= backgroundType.Length)
		{
			return string.Empty;
		}
		return backgroundType[index] ?? string.Empty;
	}

	internal static void ApplyBgRoleFromEscBackground(TDEscBackground escRow, int expectedEscId, GameObjectBinderWrapBool bgRole, LImageBinderWrap<string> imgBgRole, bool contentAllowsBgRole)
	{
		if (!contentAllowsBgRole || escRow.id != expectedEscId)
		{
			bgRole.Value = false;
			imgBgRole.Value = string.Empty;
			return;
		}
		string escBackgroundTypePath = GetEscBackgroundTypePath(escRow);
		if (string.IsNullOrEmpty(escBackgroundTypePath))
		{
			bgRole.Value = false;
			imgBgRole.Value = string.Empty;
		}
		else
		{
			imgBgRole.Value = escBackgroundTypePath;
			bgRole.Value = true;
		}
	}

	public override void Created()
	{
		m_slotCells = new UIBindingBinderWrap<CellMenuBgChangeSlot>[5] { m_slot1, m_slot2, m_slot3, m_slot4, m_slot5 };
		m_rectTimelineRoot = ResolveRectTimelineRoot();
		m_prefabBox = bind.GetComponent<LPaintingScaler>("prefabBox");
		m_onClickChange.Add = OnClickChange;
		m_onClickTab1.Add = OnClickTabFirst;
		m_onClickTab2.Add = OnClickTabSecond;
		m_onClickPlayMode.Add = OnClickPlayMode;
		m_onClickHideMode.Add = OnClickHideMode;
		m_onClickSequnse.Add = OnClickSequential;
		m_onClickRandom.Add = OnClickRandom;
		if (m_prefabBox != null)
		{
			m_prefabBox.loadCallBack = OnPrefabBoxLoadCompleted;
		}
		m_list_res_CellMenuBgChange_action = OnListResCellBind;
		EMainMenuBgTabType pendingMenuBgCommonTab = PageMainMenuBgChange.PendingMenuBgCommonTab;
		if (pendingMenuBgCommonTab == EMainMenuBgTabType.HeroSoul || pendingMenuBgCommonTab == EMainMenuBgTabType.StoryCg)
		{
			SetBackgroundTab(pendingMenuBgCommonTab);
		}
		else
		{
			SetBackgroundTab(EMainMenuBgTabType.HeroSoul);
		}
		m_activeHideMode.Value = false;
		BindSlotCellCallbacks();
		RegisterScrollAreaGamepadInput();
		MainMenuStore.EscBackgroundSyncedFromServer += OnEscBackgroundSyncedFromServer;
	}

	public void StopPreviewAudioForTabSwitch()
	{
		MainMenuBgPreviewAudio.Preview.StopFully();
	}

	public void SetBackgroundTab(EMainMenuBgTabType tab)
	{
		if (tab == EMainMenuBgTabType.HeroSoul || tab == EMainMenuBgTabType.StoryCg)
		{
			if (m_backgroundTab != tab)
			{
				MainMenuBgPreviewAudio.Preview.StopFully();
			}
			m_backgroundTab = tab;
			m_slotPinHighlightIndex = -1;
			m_listResHighlightEscBgId = 0;
			m_txtEmpty.Value = ((tab == EMainMenuBgTabType.StoryCg) ? TDWordsTable.GetValue("ui_escbackground_2") : TDWordsTable.GetValue("ui_escbackground_1"));
			LoadSlotsFromStore();
			LoadPlayModeFromStore();
			RefreshSubTabVisuals();
			BindSlotCellCallbacks();
			ReloadResList();
			ApplyPreviewFromFirstOccupiedSlot();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		BindSlotCellCallbacks();
		ReloadResList();
		RefreshActiveState();
		RefreshSubTabVisuals();
		RefreshAllSlotsVisual();
		LoadPlayModeFromStore();
		RefreshCombinedSlotHighlight();
	}

	public override void OnClose()
	{
		StopAllEscBackgroundPreviewPlayback();
		if (m_prefabBox != null)
		{
			m_prefabBox.loadCallBack = null;
		}
		m_onClickChange.Remove = OnClickChange;
		m_onClickTab1.Remove = OnClickTabFirst;
		m_onClickTab2.Remove = OnClickTabSecond;
		m_onClickPlayMode.Remove = OnClickPlayMode;
		m_onClickHideMode.Remove = OnClickHideMode;
		m_onClickSequnse.Remove = OnClickSequential;
		m_onClickRandom.Remove = OnClickRandom;
		UnregisterScrollAreaGamepadInput();
		ForceEndSlotDrag();
		MainMenuStore.EscBackgroundSyncedFromServer -= OnEscBackgroundSyncedFromServer;
		m_slotPinHighlightIndex = -1;
		m_listResHighlightEscBgId = 0;
		base.OnClose();
	}

	public void RefreshSlot(int slotIndex, int tableId)
	{
		if (slotIndex >= 0 && slotIndex < m_slotTableIds.Length)
		{
			m_slotPinHighlightIndex = -1;
			m_slotTableIds[slotIndex] = ((tableId > 0) ? tableId : 0);
			ApplySlotVisual(slotIndex, tableId);
			SyncSlotsToModifiedStore();
			RefreshActiveState();
			RefreshCombinedSlotHighlight();
			ClearListResCellHighlightFromSlotInteraction();
			RefreshVisibleResListCells();
		}
	}

	public void SetSlotTableId(int slotIndex, int tableId)
	{
		RefreshSlot(slotIndex, tableId);
	}

	public int GetSlotTableId(int slotIndex)
	{
		if (slotIndex < 0 || slotIndex >= m_slotTableIds.Length)
		{
			return 0;
		}
		return m_slotTableIds[slotIndex];
	}

	private void SyncSlotsToModifiedStore()
	{
		MainMenuStore.SetModifiedBackgroundSlotTableIds(m_backgroundTab, m_slotTableIds);
	}

	private void BindSlotCellCallbacks()
	{
		if (m_slotCells == null)
		{
			return;
		}
		GameObject gameObject = ResolveDragRootGameObjectQuiet();
		RectTransform dragParentRect = ((gameObject != null) ? (gameObject.transform.parent as RectTransform) : null);
		for (int i = 0; i < m_slotCells.Length; i++)
		{
			CellMenuBgChangeSlot value = m_slotCells[i].Value;
			if (value != null)
			{
				value.RegisterSlotDragIfAvailable(this);
				value.ConfigureHeroSoulSharedDrag(gameObject, dragParentRect);
				value.SetDelCallback(OnClickSlotDelFromCell);
			}
		}
	}

	private void OnClickSlotDelFromCell(int slotIndex, int escBgId)
	{
		if (slotIndex >= 0 && slotIndex < m_slotTableIds.Length && escBgId > 0 && m_slotTableIds[slotIndex] == escBgId)
		{
			RefreshSlot(slotIndex, 0);
			ApplyPreviewAfterSlotResourceRemoved();
		}
	}

	public void OnHeroSoulSlotDragBegin(int slotIndex, Vector2 screenPos)
	{
		if (slotIndex >= 0 && slotIndex < m_slotTableIds.Length && m_slotTableIds[slotIndex] > 0)
		{
			ClearListResCellHighlightFromSlotInteraction();
			m_slotPinHighlightIndex = -1;
			m_slotDragSessionActive = true;
			m_slotDragSourceIndex = slotIndex;
			CellMenuBgChangeSlot cellMenuBgChangeSlot = m_slotCells?[slotIndex].Value;
			m_imgDrag.Value = cellMenuBgChangeSlot?.GetIconResPath() ?? string.Empty;
			m_dragRoot.Value = true;
			cellMenuBgChangeSlot?.SetMoveOverlayVisible(visible: true);
			m_slotDragHoverHighlightIndex = slotIndex;
			RefreshCombinedSlotHighlight();
		}
	}

	public void OnHeroSoulSlotDrag(int slotIndex, Vector2 screenPos)
	{
		if (m_slotDragSessionActive && slotIndex == m_slotDragSourceIndex)
		{
			UpdateSlotDragHoverHighlightFromScreenPos(screenPos);
		}
	}

	public void OnHeroSoulSlotDragEnd(int slotIndex, Vector2 screenPos)
	{
		if (m_slotDragSessionActive && slotIndex == m_slotDragSourceIndex)
		{
			int slotDragSourceIndex = m_slotDragSourceIndex;
			int num = -1;
			if (TryGetDragRootScreenCenter(out var screenPos2))
			{
				num = FindSlotIndexByRectContainsScreenPoint(screenPos2);
			}
			if (num < 0)
			{
				num = FindSlotIndexByRectContainsScreenPoint(screenPos);
			}
			if (num < 0)
			{
				num = FindSlotIndexAtScreenPoint(screenPos);
			}
			bool swapped = false;
			if (num >= 0 && num != slotDragSourceIndex)
			{
				SwapSlots(slotDragSourceIndex, num);
				swapped = true;
			}
			ResetSlotDragVisualAfterEnd(slotDragSourceIndex, swapped);
			m_slotDragHoverHighlightIndex = -1;
			RefreshCombinedSlotHighlight();
		}
	}

	private void ForceEndSlotDrag()
	{
		if (m_slotDragSessionActive)
		{
			int slotDragSourceIndex = m_slotDragSourceIndex;
			m_dragRoot.Value = false;
			m_imgDrag.Value = string.Empty;
			m_slotDragSessionActive = false;
			m_slotDragSourceIndex = -1;
			m_slotDragHoverHighlightIndex = -1;
			if (m_slotCells != null && slotDragSourceIndex >= 0 && slotDragSourceIndex < m_slotCells.Length)
			{
				m_slotCells[slotDragSourceIndex].Value?.SetMoveOverlayVisible(visible: false);
			}
			RefreshCombinedSlotHighlight();
		}
	}

	private void ResetSlotDragVisualAfterEnd(int sourceIndex, bool swapped)
	{
		m_dragRoot.Value = false;
		m_imgDrag.Value = string.Empty;
		m_slotDragSessionActive = false;
		m_slotDragSourceIndex = -1;
		if (!swapped && m_slotCells != null && sourceIndex >= 0 && sourceIndex < m_slotCells.Length)
		{
			m_slotCells[sourceIndex].Value?.SetMoveOverlayVisible(visible: false);
		}
	}

	private static GameObject ResolveBoundGameObject(UnityEngine.Object uo)
	{
		if (!(uo is GameObject result))
		{
			if (uo is Component component)
			{
				return component.gameObject;
			}
			return null;
		}
		return result;
	}

	private int FindSlotIndexUnderRaycastHit(GameObject hitGo)
	{
		if (hitGo == null || m_slotCells == null)
		{
			return -1;
		}
		for (int i = 0; i < m_slotCells.Length; i++)
		{
			GameObject gameObject = m_slotCells[i].Value?.gameObject;
			if (!(gameObject == null) && (hitGo == gameObject || hitGo.transform.IsChildOf(gameObject.transform)))
			{
				return i;
			}
		}
		return -1;
	}

	private GameObject ResolveDragRootGameObjectQuiet()
	{
		GameObject gameObject = ResolveBoundGameObject(m_dragRoot.bindData.obj);
		if (gameObject != null)
		{
			return gameObject;
		}
		if (bind?.uiBinding != null)
		{
			Component bindComponent = bind.uiBinding.GetBindComponent("dragRoot");
			if (bindComponent != null)
			{
				return bindComponent.gameObject;
			}
		}
		return null;
	}

	private bool TryGetDragRootScreenCenter(out Vector2 screenPos)
	{
		screenPos = default;
		GameObject gameObject = ResolveDragRootGameObjectQuiet();
		if (gameObject == null || !gameObject.activeInHierarchy)
		{
			return false;
		}
		RectTransform rectTransform = gameObject.transform as RectTransform;
		if (rectTransform == null)
		{
			return false;
		}
		Vector3[] array = new Vector3[4];
		rectTransform.GetWorldCorners(array);
		Vector3 worldPoint = (array[0] + array[2]) * 0.5f;
		Camera uiCamera = CameraManager.uiCamera;
		screenPos = RectTransformUtility.WorldToScreenPoint(uiCamera, worldPoint);
		return true;
	}

	private int FindSlotIndexByRectContainsScreenPoint(Vector2 screenPos)
	{
		if (m_slotCells == null)
		{
			return -1;
		}
		Camera uiCamera = CameraManager.uiCamera;
		for (int i = 0; i < m_slotCells.Length; i++)
		{
			RectTransform rectTransform = m_slotCells[i].Value?.gameObject.transform as RectTransform;
			if (!(rectTransform == null) && RectTransformUtility.RectangleContainsScreenPoint(rectTransform, screenPos, uiCamera))
			{
				return i;
			}
		}
		return -1;
	}

	private int FindSlotIndexAtScreenPoint(Vector2 screenPos)
	{
		if (EventSystem.current == null || m_slotCells == null)
		{
			return -1;
		}
		PointerEventData eventData = new PointerEventData(EventSystem.current)
		{
			position = screenPos
		};
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(eventData, list);
		foreach (RaycastResult item in list)
		{
			int num = FindSlotIndexUnderRaycastHit(item.gameObject);
			if (num >= 0)
			{
				return num;
			}
		}
		return -1;
	}

	private void SwapSlots(int a, int b)
	{
		if (a != b && a >= 0 && b >= 0 && a < m_slotTableIds.Length && b < m_slotTableIds.Length)
		{
			m_slotPinHighlightIndex = -1;
			m_listResHighlightEscBgId = 0;
			ref int reference = ref m_slotTableIds[a];
			ref int reference2 = ref m_slotTableIds[b];
			int num = m_slotTableIds[b];
			int num2 = m_slotTableIds[a];
			reference = num;
			reference2 = num2;
			ApplySlotVisual(a, m_slotTableIds[a]);
			ApplySlotVisual(b, m_slotTableIds[b]);
			SyncSlotsToModifiedStore();
			RefreshActiveState();
			RefreshVisibleResListCells();
		}
	}

	private void LoadSlotsFromStore()
	{
		m_slotPinHighlightIndex = -1;
		m_listResHighlightEscBgId = 0;
		int[] modifiedBackgroundSlotTableIds = MainMenuStore.GetModifiedBackgroundSlotTableIds(m_backgroundTab);
		Array.Copy(modifiedBackgroundSlotTableIds, m_slotTableIds, Math.Min(modifiedBackgroundSlotTableIds.Length, m_slotTableIds.Length));
		RefreshAllSlotsVisual();
		RefreshActiveState();
		RefreshCombinedSlotHighlight();
	}

	private void LoadPlayModeFromStore()
	{
		int modifiedBackgroundPlayMode = MainMenuStore.GetModifiedBackgroundPlayMode(m_backgroundTab);
		m_playMode = (EMainMenuBgPlayMode)modifiedBackgroundPlayMode;
		RefreshPlayModeIcon();
	}

	private void RefreshPlayModeIcon()
	{
		bool flag = m_playMode == EMainMenuBgPlayMode.Random;
		m_imgPlayMode.Value = (flag ? "UI/Atlas/MainCity/tex_esc_ui_icon_04.png" : "UI/Atlas/MainCity/tex_esc_ui_icon_05.png");
		m_activeSelectSeq.Value = !flag;
		m_activeSelectRan.Value = flag;
		Color value = (flag ? PlayModeUnselectedColor : PlayModeSelectedColor);
		Color value2 = (flag ? PlayModeSelectedColor : PlayModeUnselectedColor);
		m_colorIconSeq.Value = value;
		m_colorIconRan.Value = value2;
		m_colorTxtSeq.Value = value;
		m_colorTxtRan.Value = value2;
	}

	private void SyncPlayModeToModifiedStore()
	{
		MainMenuStore.SetModifiedBackgroundPlayMode(m_backgroundTab, m_playMode);
	}

	public void SetPlayMode(EMainMenuBgPlayMode playMode)
	{
		m_playMode = playMode;
		SyncPlayModeToModifiedStore();
		RefreshPlayModeIcon();
		RefreshActiveState();
	}

	private void ClearListResCellHighlightFromSlotInteraction()
	{
		if (m_listResHighlightEscBgId != 0)
		{
			m_listResHighlightEscBgId = 0;
			RefreshVisibleResListCells();
		}
	}

	private void OnListResCellBind(GameObject go, int index, bool isAn, CellMenuBgChange cell)
	{
		if (cell != null)
		{
			ApplyListResCellState(cell, index);
		}
	}

	private void ApplyListResCellState(CellMenuBgChange cell, int index)
	{
		if (cell != null && index >= 0 && index < m_resSortedTableIds.Count)
		{
			int num = m_resSortedTableIds.get_Item(index);
			bool isPlacedInSlot = FindSlotIndexWithEscId(num) >= 0;
			bool showCom;
			bool flag = (showCom = MainMenuState.IsEscBackgroundTableUnlocked(num));
			cell.SetCallback(OnClickListEscBackground);
			cell.SetDelCallback(OnClickListEscRemoveFromSlot);
			cell.SetData(num, isPlacedInSlot, showCom);
			bool resourceListHighlightVisible = flag && m_listResHighlightEscBgId > 0 && num == m_listResHighlightEscBgId;
			cell.SetResourceListHighlightVisible(resourceListHighlightVisible);
		}
	}

	private void RefreshVisibleResListCells()
	{
		LTableView value = m_listRes.Value;
		if (value == null || m_resSortedTableIds.Count == 0)
		{
			return;
		}
		Dictionary<GameObject, CellMenuBgChange> dictionary = m_list_resCellMenuBgChangeTable?.GetCells();
		if (dictionary == null)
		{
			return;
		}
		foreach (LTableViewCell usingCell in value.usingCells)
		{
			int id = usingCell.id;
			if (id >= 0 && id < m_resSortedTableIds.Count && dictionary.TryGetValue(usingCell.gameObject, out var value2) && value2 != null)
			{
				ApplyVisibleResListCellRuntimeState(value2, id);
			}
		}
	}

	private void ApplyVisibleResListCellRuntimeState(CellMenuBgChange cell, int index)
	{
		if (cell != null && index >= 0 && index < m_resSortedTableIds.Count)
		{
			int num = m_resSortedTableIds.get_Item(index);
			bool isPlacedInSlot = FindSlotIndexWithEscId(num) >= 0;
			bool highlightVisible = MainMenuState.IsEscBackgroundTableUnlocked(num) && m_listResHighlightEscBgId > 0 && num == m_listResHighlightEscBgId;
			cell.SetListRuntimeState(isPlacedInSlot, highlightVisible);
		}
	}

	private void OnClickListEscBackground(int escBgId)
	{
		TDEscBackground data = TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetData(escBgId, showErrorTips: false);
		if (data.id != escBgId)
		{
			return;
		}
		bool flag = MainMenuState.IsEscBackgroundTableUnlocked(escBgId);
		int num = FindSlotIndexWithEscId(escBgId);
		int num2 = FindFirstEmptySlotIndex();
		if ((num < 0 && num2 >= 0) & flag)
		{
			bool flag2 = m_previewEscBgId == escBgId;
			m_slotTableIds[num2] = escBgId;
			ApplySlotVisual(num2, escBgId);
			SyncSlotsToModifiedStore();
			m_previewEscBgId = escBgId;
			m_slotPinHighlightIndex = num2;
			m_listResHighlightEscBgId = escBgId;
			RefreshVisibleResListCells();
			RefreshActiveState();
			RefreshCombinedSlotHighlight();
			if (!flag2)
			{
				RefreshPrefabCgFromPlayerData();
			}
		}
		else if (!flag)
		{
			WorldAdapter.ShowFlyMsg(GetLockedListResFlyMsgKey(data.resType), isWordsKey: true);
		}
		else if (m_previewEscBgId == escBgId)
		{
			m_listResHighlightEscBgId = escBgId;
			RefreshVisibleResListCells();
		}
		else
		{
			m_slotPinHighlightIndex = -1;
			m_listResHighlightEscBgId = escBgId;
			RefreshCombinedSlotHighlight();
			RefreshVisibleResListCells();
			m_previewEscBgId = escBgId;
			RefreshPrefabCgFromPlayerData();
		}
	}

	private static string GetLockedListResFlyMsgKey(int resType)
	{
		switch ((EMainMenuBgResType)resType)
		{
		case EMainMenuBgResType.Hero:
			return "ui_escbackground_12";
		case EMainMenuBgResType.Soul:
			return "ui_escbackground_13";
		case EMainMenuBgResType.HeroStoryCg:
		case EMainMenuBgResType.PetStoryCg:
			return "ui_escbackground_9";
		default:
			return "ui_escbackground_9";
		}
	}

	private void OnClickListEscRemoveFromSlot(int escBgId)
	{
		int num = FindSlotIndexWithEscId(escBgId);
		if (num >= 0)
		{
			RefreshSlot(num, 0);
			ApplyPreviewAfterSlotResourceRemoved();
		}
	}

	private int FindFirstEmptySlotIndex()
	{
		for (int i = 0; i < m_slotTableIds.Length; i++)
		{
			if (m_slotTableIds[i] == 0)
			{
				return i;
			}
		}
		return -1;
	}

	private int FindSlotIndexWithEscId(int escBgId)
	{
		for (int i = 0; i < m_slotTableIds.Length; i++)
		{
			if (m_slotTableIds[i] == escBgId)
			{
				return i;
			}
		}
		return -1;
	}

	private int GetFirstNonEmptySlotTableId()
	{
		for (int i = 0; i < m_slotTableIds.Length; i++)
		{
			if (m_slotTableIds[i] > 0)
			{
				return m_slotTableIds[i];
			}
		}
		return 0;
	}

	private void ApplyPreviewFromFirstOccupiedSlot()
	{
		m_previewEscBgId = GetFirstNonEmptySlotTableId();
	}

	private void ApplyPreviewAfterSlotResourceRemoved()
	{
		int firstNonEmptySlotTableId = GetFirstNonEmptySlotTableId();
		if (firstNonEmptySlotTableId <= 0)
		{
			if (m_previewEscBgId != 0)
			{
				m_previewEscBgId = 0;
				RefreshPrefabCgFromPlayerData();
			}
		}
		else if (m_previewEscBgId != firstNonEmptySlotTableId)
		{
			m_previewEscBgId = firstNonEmptySlotTableId;
			RefreshPrefabCgFromPlayerData();
		}
	}

	private EMainMenuBgResType GetCurrentListResType()
	{
		if (m_backgroundTab == EMainMenuBgTabType.StoryCg)
		{
			if (m_commonSubTab != EMenuBgChangeCommonSubTab.First)
			{
				return EMainMenuBgResType.PetStoryCg;
			}
			return EMainMenuBgResType.HeroStoryCg;
		}
		if (m_commonSubTab != EMenuBgChangeCommonSubTab.First)
		{
			return EMainMenuBgResType.Soul;
		}
		return EMainMenuBgResType.Hero;
	}

	private void ReloadResList()
	{
		EMainMenuBgResType currentListResType = GetCurrentListResType();
		int frameCount = Time.frameCount;
		if (m_lastRefreshResListFrame != frameCount || m_lastRefreshResListType != currentListResType)
		{
			m_lastRefreshResListFrame = frameCount;
			m_lastRefreshResListType = currentListResType;
			m_resSortedTableIds.Clear();
			m_resSortedTableIds.AddRange(MainMenuState.GetSortedEscBackgroundTableIds(currentListResType));
			LTableView value = m_listRes.Value;
			if (!(value == null))
			{
				value.totalCount = m_resSortedTableIds.Count;
				value.ReloadData();
			}
		}
	}

	private void OnPrefabBoxLoadCompleted()
	{
		OnPrefabCgLoadCompleted?.Invoke();
	}

	public void SetPrefabCgPath(string path)
	{
		m_pathPerfabCg.Value = path ?? string.Empty;
	}

	public void SetPrefabActive(bool active)
	{
		m_activeRectPerfab.Value = active;
	}

	public void ClearPrefabCgDisplay()
	{
		StopAllEscBackgroundPreviewPlayback(stopEscStoryBgm: true, playGlobalStops: true);
	}

	private void ClearPrefabCgLayerOnly()
	{
		SetPrefabCgPath(string.Empty);
		SetPrefabActive(active: false);
		m_prefabBox?.ReleaseCurrentHandle();
		ApplyPreviewPrefabResourceOffset(Vector2.zero, Vector2.zero);
	}

	private void ApplyPreviewPrefabResourceOffset(Vector2 pos, Vector2 scale)
	{
		ApplyHeroClothingResourceOffset((m_prefabBox != null) ? (m_prefabBox.transform as RectTransform) : null, pos, scale);
	}

	private void ApplyPreviewStaticImageResourceOffset(Vector2 pos, Vector2 scale)
	{
		ApplyHeroClothingResourceOffset(GetBinderRectTransform(m_imgStatic.bindData), pos, scale);
	}

	private void ApplyPreviewUsmVideoResourceOffset(Vector2 pos)
	{
		ApplyUsmVideoResourceOffset(m_rectVideoBox, pos);
	}

	private Vector2 GetScreenOffset(string resourcePath)
	{
		Vector2 result = Vector2.zero;
		string parentPageName = GetParentPageName();
		if (parentPageName != null)
		{
			if (ResolutionUtility.CheckSuperWidthScreen())
			{
				result = TDArtScreenOffsetTable.GetScreenOffset(resourcePath, parentPageName, 1);
			}
			else if (ResolutionUtility.CheckFoldScreen())
			{
				result = TDArtScreenOffsetTable.GetScreenOffset(resourcePath, parentPageName, 0);
			}
		}
		return result;
	}

	private void StopAllEscBackgroundPreviewPlayback(bool stopEscStoryBgm = true, bool playGlobalStops = false, bool stopSoulBgm = true, bool stopCharacterBgm = true)
	{
		MainMenuBgPreviewAudio.Preview.StopSoul(playGlobalStops);
		MainMenuBgPreviewAudio.Preview.ClearPaths();
		StopAndReleaseTimelinePreview();
		StopVideoPreviewInternal();
		ClearSpinePreviewInternal();
		m_imgStatic.Value = string.Empty;
		HideAllEscBackgroundLayerActives();
		ClearPrefabCgLayerOnly();
		if (stopEscStoryBgm)
		{
			MainMenuBgPreviewAudio.EscStoryPreviewMusic.Stop();
		}
		if (stopSoulBgm)
		{
			MainMenuBgPreviewAudio.SoulEssenceBgm.Stop();
		}
		if (stopCharacterBgm)
		{
			MainMenuBgPreviewAudio.CharacterBgm.Stop();
		}
	}

	private void HideAllEscBackgroundLayerActives()
	{
		m_activeRectTimeline.Value = false;
		m_activeRectSpine.Value = false;
		m_activeRectImg.Value = false;
		m_activeRectVideo.Value = false;
		m_activeRectPerfab.Value = false;
		m_bgRole.Value = false;
		m_imgBgRole.Value = string.Empty;
		m_moduleVideoLines.Value?.Hide();
		MainMenuBgPreviewAudio.StopLinesVoice();
	}

	private void PlayBgChangeAnimation()
	{
		if (!(m_bgAnimation == null))
		{
			m_bgAnimation.Stop();
			m_bgAnimation.Play("anim_modulemenubgchange_bgchange");
		}
	}

	private RectTransform ResolveRectTimelineRoot()
	{
		GameObject gameObject = ResolveBoundGameObject(m_activeRectTimeline.bindData.obj);
		if (!(gameObject != null))
		{
			return null;
		}
		return gameObject.GetComponent<RectTransform>();
	}

	private void RefreshPrefabCgFromPlayerData()
	{
		if (m_previewEscBgId <= 0 || (m_backgroundTab != EMainMenuBgTabType.StoryCg && m_backgroundTab != EMainMenuBgTabType.HeroSoul))
		{
			ClearPrefabCgDisplay();
			return;
		}
		TDEscBackground data = TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetData(m_previewEscBgId, showErrorTips: false);
		if (data.id != m_previewEscBgId || !TryResolveEscBackgroundPreview(data, out var assetFormat, out var paths))
		{
			ClearPrefabCgDisplay();
		}
		else
		{
			ApplyEscBackgroundPreview(assetFormat, paths);
		}
	}

	private void ApplyEscBackgroundPreview(EEscBackgroundAssetFormat assetFormat, EscBackgroundPreviewPaths paths)
	{
		PlayBgChangeAnimation();
		TDEscBackground escRow = TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetData(m_previewEscBgId, showErrorTips: false);
		bool flag = escRow.id == m_previewEscBgId && IsEscStoryEscBackground(escRow);
		bool flag2 = escRow.id == m_previewEscBgId && escRow.resType == 2;
		bool flag3 = escRow.id == m_previewEscBgId && escRow.resType == 1;
		bool keepStoryBgm = flag && MainMenuBgPreviewAudio.EscStoryPreviewMusic.IsPlaying;
		bool num = flag2 && MainMenuBgPreviewAudio.SoulEssenceBgm.IsPlaying;
		bool flag4 = flag3 && MainMenuBgPreviewAudio.CharacterBgm.IsPlaying;
		MainMenuBgPreviewAudio.Preview.BeginPreviewSwitch(flag, keepStoryBgm);
		StopAndReleaseTimelinePreview();
		StopVideoPreviewInternal();
		ClearSpinePreviewInternal();
		m_imgStatic.Value = string.Empty;
		ApplyPreviewStaticImageResourceOffset(Vector2.zero, Vector2.zero);
		HideAllEscBackgroundLayerActives();
		ClearPrefabCgLayerOnly();
		if (!num)
		{
			MainMenuBgPreviewAudio.SoulEssenceBgm.Stop();
		}
		if (!flag4)
		{
			MainMenuBgPreviewAudio.CharacterBgm.Stop();
		}
		if (!paths.Valid)
		{
			return;
		}
		MainMenuBgPreviewAudio.Preview.SetPaths(paths.VideoSound, paths.AnimationSound);
		MainMenuBgPreviewAudio.Preview.ApplyStoryBgm(flag);
		MainMenuBgPreviewAudio.Preview.ApplySoulEssenceBgm(flag2);
		MainMenuBgPreviewAudio.Preview.ApplyCharacterBgm(flag3);
		switch (assetFormat)
		{
		case EEscBackgroundAssetFormat.PrefabCg:
			if (paths.CgPath == null || paths.CgPath.Length == 0 || string.IsNullOrEmpty(paths.CgPath[0]))
			{
				StopAllEscBackgroundPreviewPlayback(!flag, playGlobalStops: false, !flag2, !flag3);
				break;
			}
			ApplyBgRoleFromEscBackground(escRow, m_previewEscBgId, m_bgRole, m_imgBgRole, contentAllowsBgRole: true);
			m_activeRectPerfab.Value = true;
			SetPrefabCgPath(paths.CgPath[0]);
			SetPrefabActive(active: true);
			ApplyPreviewPrefabResourceOffset(GetScreenOffset(paths.CgPath[0]), Vector2.zero);
			MainMenuBgPreviewAudio.Preview.PlayAnimationSound();
			break;
		case EEscBackgroundAssetFormat.VideoAddPrefab:
		{
			string videoPath = FirstNonEmpty(paths.Video, 0);
			if (string.IsNullOrEmpty(videoPath))
			{
				StopAllEscBackgroundPreviewPlayback(!flag, playGlobalStops: false, !flag2, !flag3);
				break;
			}
			if (paths.CgPath == null || paths.CgPath.Length == 0 || string.IsNullOrEmpty(paths.CgPath[0]))
			{
				StopAllEscBackgroundPreviewPlayback(!flag, playGlobalStops: false, !flag2, !flag3);
				break;
			}
			ApplyBgRoleFromEscBackground(escRow, m_previewEscBgId, m_bgRole, m_imgBgRole, contentAllowsBgRole: false);
			string cgPath0 = paths.CgPath[0];
			Vector2 offsetScale = paths.PrefabScale;
			m_videoPlayEndContinuation = () =>
			{
				StopVideoPreviewInternal();
				m_activeRectVideo.Value = false;
				PlayBgChangeAnimation();
				ApplyBgRoleFromEscBackground(escRow, m_previewEscBgId, m_bgRole, m_imgBgRole, contentAllowsBgRole: true);
				m_activeRectPerfab.Value = true;
				SetPrefabCgPath(cgPath0);
				SetPrefabActive(active: true);
				ApplyPreviewPrefabResourceOffset(GetScreenOffset(cgPath0), offsetScale);
				MainMenuBgPreviewAudio.Preview.OnVideoEndBeforeCg();
			};
			Action currentContinuation = m_videoPlayEndContinuation;
			Action action = () =>
			{
				if (!(m_videoPlayEndContinuation != currentContinuation))
				{
					m_moduleVideoLines.Value?.Hide();
					m_activeRectVideo.Value = true;
					ApplyVideoAspectRatio(assetFormat, escRow);
					ApplyPreviewUsmVideoResourceOffset(GetScreenOffset(videoPath));
					PlayVideoPreview(videoPath);
				}
			};
			ModuleVideoLines value = m_moduleVideoLines.Value;
			if (value != null && paths.LinesItemId > 0)
			{
				value.PlayLines(paths.LinesItemId, paths.LinesItemType, action);
			}
			else
			{
				action();
			}
			break;
		}
		case EEscBackgroundAssetFormat.VideoUsm:
		{
			string text = FirstNonEmpty(paths.Video, 0);
			if (string.IsNullOrEmpty(text))
			{
				StopAllEscBackgroundPreviewPlayback(!flag, playGlobalStops: false, !flag2, !flag3);
				break;
			}
			ApplyBgRoleFromEscBackground(escRow, m_previewEscBgId, m_bgRole, m_imgBgRole, contentAllowsBgRole: false);
			m_activeRectVideo.Value = true;
			ApplyVideoAspectRatio(assetFormat, escRow);
			ApplyPreviewUsmVideoResourceOffset(GetScreenOffset(text));
			PlayVideoPreview(text);
			break;
		}
		case EEscBackgroundAssetFormat.StaticImage:
		{
			string staticIllustPath = paths.StaticIllustPath;
			if (string.IsNullOrEmpty(staticIllustPath))
			{
				StopAllEscBackgroundPreviewPlayback(!flag, playGlobalStops: false, !flag2, !flag3);
				break;
			}
			ApplyBgRoleFromEscBackground(escRow, m_previewEscBgId, m_bgRole, m_imgBgRole, contentAllowsBgRole: true);
			m_activeRectImg.Value = true;
			m_imgStatic.Value = staticIllustPath;
			ApplyPreviewStaticImageResourceOffset(GetScreenOffset(staticIllustPath), paths.PrefabScale);
			break;
		}
		}
	}

	internal static EEscBackgroundAssetFormat NormalizeEscBackgroundAssetFormat(int resourceType)
	{
		return resourceType switch
		{
			1 => EEscBackgroundAssetFormat.PrefabCg, 
			2 => EEscBackgroundAssetFormat.VideoAddPrefab, 
			3 => EEscBackgroundAssetFormat.VideoUsm, 
			4 => EEscBackgroundAssetFormat.StaticImage, 
			_ => EEscBackgroundAssetFormat.PrefabCg, 
		};
	}

	internal static EEscBackgroundAssetFormat ResolveEscBackgroundAssetFormat(TDEscBackground escRow)
	{
		EEscBackgroundAssetFormat eEscBackgroundAssetFormat = NormalizeEscBackgroundAssetFormat(escRow.resourceType);
		switch ((EMainMenuBgResType)escRow.resType)
		{
		case EMainMenuBgResType.HeroStoryCg:
			return EEscBackgroundAssetFormat.VideoUsm;
		case EMainMenuBgResType.PetStoryCg:
			return EEscBackgroundAssetFormat.PrefabCg;
		case EMainMenuBgResType.Soul:
			if (eEscBackgroundAssetFormat != EEscBackgroundAssetFormat.VideoAddPrefab)
			{
				return EEscBackgroundAssetFormat.PrefabCg;
			}
			return EEscBackgroundAssetFormat.VideoAddPrefab;
		case EMainMenuBgResType.Hero:
			return eEscBackgroundAssetFormat switch
			{
				EEscBackgroundAssetFormat.StaticImage => EEscBackgroundAssetFormat.StaticImage, 
				EEscBackgroundAssetFormat.PrefabCg => EEscBackgroundAssetFormat.PrefabCg, 
				_ => EEscBackgroundAssetFormat.VideoAddPrefab, 
			};
		default:
			return eEscBackgroundAssetFormat;
		}
	}

	internal static bool TryGetSoulEssenceRow(int soulEssenceId, out TDSoulessence soulTpl)
	{
		soulTpl = default;
		if (soulEssenceId <= 0)
		{
			return false;
		}
		soulTpl = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(soulEssenceId, showErrorTips: false);
		return soulTpl.id == soulEssenceId;
	}

	internal static bool TryResolveEscBackgroundPreview(TDEscBackground escRow, out EEscBackgroundAssetFormat assetFormat, out EscBackgroundPreviewPaths paths)
	{
		paths = default;
		assetFormat = ResolveEscBackgroundAssetFormat(escRow);
		switch ((EMainMenuBgResType)escRow.resType)
		{
		case EMainMenuBgResType.HeroStoryCg:
		{
			assetFormat = EEscBackgroundAssetFormat.VideoUsm;
			TDSoulessence soulTpl2 = ((escRow.soulEssenceId > 0) ? TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(escRow.soulEssenceId, showErrorTips: false) : default(TDSoulessence));
			paths = EscBackgroundPreviewPaths.FromHeroStoryEscRow(escRow, soulTpl2);
			break;
		}
		case EMainMenuBgResType.PetStoryCg:
			assetFormat = EEscBackgroundAssetFormat.PrefabCg;
			paths = EscBackgroundPreviewPaths.FromPetStoryEscRow(escRow);
			break;
		case EMainMenuBgResType.Hero:
		{
			TDHeroClothing heroClothing = default;
			bool flag = false;
			if (escRow.skinId > 0)
			{
				heroClothing = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(escRow.skinId);
				flag = heroClothing.clothingid == escRow.skinId;
			}
			else if (escRow.heroId > 0)
			{
				heroClothing = TDHeroClothingTable.GetHeroClothingData(escRow.heroId);
				if (heroClothing.rowOffset != 0)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return false;
			}
			paths = EscBackgroundPreviewPaths.FromHeroRow(escRow, heroClothing);
			break;
		}
		case EMainMenuBgResType.Soul:
		{
			if (!TryGetSoulEssenceRow(escRow.soulEssenceId, out var soulTpl))
			{
				return false;
			}
			paths = EscBackgroundPreviewPaths.FromSoulEssenceRow(soulTpl);
			break;
		}
		default:
			return false;
		}
		return paths.Valid;
	}

	internal static string NormalizeStoryUsmPrefixForPath(string storyUsm)
	{
		if (string.IsNullOrEmpty(storyUsm))
		{
			return null;
		}
		string text = storyUsm.Trim().Replace('\\', '/');
		while (text.Length > 0 && text.get_Chars(0) == '/')
		{
			text = text.Substring(1);
		}
		if (text.EndsWith(".usm", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(0, text.Length - 4);
		}
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	internal static string GetEscBackgroundStoryVideoPlatformFolder()
	{
		return "Standalone";
	}

	internal static string BuildHeroStoryCgLoopUsmVideoPath(TDEscBackground escRow)
	{
		string text = NormalizeStoryUsmPrefixForPath(escRow.storyUsm);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		string escBackgroundStoryVideoPlatformFolder = GetEscBackgroundStoryVideoPlatformFolder();
		return "Assets/ResourcesAssets/Video/" + escBackgroundStoryVideoPlatformFolder + "/Story_Loop/" + text + ".usm";
	}

	internal static string FirstNonEmpty(string[] arr, int index)
	{
		if (arr == null || index < 0 || index >= arr.Length)
		{
			return null;
		}
		string text = arr[index];
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	private void BeginTimelineThenContinuation(string timelinePrefabPath, Action onTimelineFinished)
	{
		m_timelineStoppedContinuation = onTimelineFinished;
		if (string.IsNullOrEmpty(timelinePrefabPath) || m_rectTimelineRoot == null)
		{
			m_timelineStoppedContinuation?.Invoke();
			m_timelineStoppedContinuation = null;
		}
		else
		{
			m_activeRectTimeline.Value = true;
			UIManager.uiLoader.SpawnAsync(timelinePrefabPath, OnTimelinePrefabSpawned, m_rectTimelineRoot, defaultActive: true, EAssetOperationModule.UI, AssetLoadPriority.GetPriority("UI_Page"));
		}
	}

	private void OnTimelinePrefabSpawned(uint instanceId, GameObject timelineGo)
	{
		m_timelineSpawnedGo = timelineGo;
		if (timelineGo == null)
		{
			OnTimelinePlaybackFinished();
			return;
		}
		Transform transform = CommonUtil.FindTransformByName(timelineGo.transform, "[sequence]");
		m_timelineDirector = ((transform != null) ? transform.GetComponent<PlayableDirector>() : timelineGo.GetComponentInChildren<PlayableDirector>(includeInactive: true));
		if (m_timelineDirector == null)
		{
			OnTimelinePlaybackFinished();
			return;
		}
		m_timelineDirector.stopped += OnTimelineDirectorStoppedPlayMode;
		m_timelineDirector.Play();
	}

	private void OnTimelineDirectorStoppedPlayMode(PlayableDirector director)
	{
		if (!(director != m_timelineDirector))
		{
			OnTimelinePlaybackFinished();
		}
	}

	private void OnTimelinePlaybackFinished()
	{
		m_activeRectTimeline.Value = false;
		StopAndReleaseTimelinePreview();
		Action timelineStoppedContinuation = m_timelineStoppedContinuation;
		m_timelineStoppedContinuation = null;
		timelineStoppedContinuation?.Invoke();
	}

	private void StopAndReleaseTimelinePreview()
	{
		if (m_timelineDirector != null)
		{
			try
			{
				m_timelineDirector.stopped -= OnTimelineDirectorStoppedPlayMode;
			}
			catch
			{
			}
			m_timelineDirector = null;
		}
		if (m_timelineSpawnedGo != null)
		{
			UIManager.uiLoader.Recycle(m_timelineSpawnedGo);
			m_timelineSpawnedGo = null;
		}
	}

	internal static bool IsHeroGachaVideo(EEscBackgroundAssetFormat assetFormat, TDEscBackground escRow)
	{
		if (assetFormat == EEscBackgroundAssetFormat.VideoAddPrefab && escRow.id > 0)
		{
			return escRow.resType == 1;
		}
		return false;
	}

	internal static string TryBuildHeroGachaVideoSound(TDEscBackground escRow, TDHeroClothing heroClothing)
	{
		int num = ((escRow.heroId > 0) ? escRow.heroId : heroClothing.hero);
		if (num <= 0)
		{
			return null;
		}
		return MainMenuBgPreviewAudio.CharacterEscPreviewAudio.BuildGachaVideoSound(num);
	}

	internal static void ApplyVideoAspectRatio(AspectRatioFitter fitter, EEscBackgroundAssetFormat assetFormat, TDEscBackground escRow)
	{
		if (!(fitter == null))
		{
			fitter.aspectRatio = (IsHeroGachaVideo(assetFormat, escRow) ? 2.388889f : 1.777778f);
		}
	}

	private void ApplyVideoAspectRatio(EEscBackgroundAssetFormat assetFormat, TDEscBackground escRow)
	{
		ApplyVideoAspectRatio(m_ratioVideo, assetFormat, escRow);
	}

	private void PlayVideoPreview(string path)
	{
		if (!(m_rectVideo == null) && !string.IsNullOrEmpty(path) && m_rectVideo.player != null)
		{
			if (m_videoSwitchCoroutine != null)
			{
				uiBinding.StopCoroutine(m_videoSwitchCoroutine);
				m_videoSwitchCoroutine = null;
			}
			m_videoSwitchGeneration++;
			m_videoSwitchCoroutine = uiBinding.StartCoroutine(SwitchVideoCoroutine(path, m_videoSwitchGeneration));
		}
	}

	private IEnumerator SwitchVideoCoroutine(string path, int generation)
	{
		Player player = m_rectVideo?.player;
		if (player == null)
		{
			yield break;
		}
		player.statusChangeCallback = (Player.StatusChangeCallback)Delegate.Remove(player.statusChangeCallback, new Player.StatusChangeCallback(OnPreviewVideoStatusChanged));
		m_rectVideo.Stop();
		for (int i = 0; i < 30; i++)
		{
			Player.Status status = player.status;
			if (status == Player.Status.Stop || status == Player.Status.PlayEnd)
			{
				break;
			}
			yield return null;
		}
		if (generation == m_videoSwitchGeneration && !(m_rectVideo == null) && m_rectVideo.player != null)
		{
			bool flag = m_videoPlayEndContinuation != null;
			player.Loop(!flag);
			player.statusChangeCallback = (Player.StatusChangeCallback)Delegate.Remove(player.statusChangeCallback, new Player.StatusChangeCallback(OnPreviewVideoStatusChanged));
			player.statusChangeCallback = (Player.StatusChangeCallback)Delegate.Combine(player.statusChangeCallback, new Player.StatusChangeCallback(OnPreviewVideoStatusChanged));
			player.SetFile(null, path);
			m_rectVideo.Play();
			m_videoSwitchCoroutine = null;
		}
	}

	private void OnPreviewVideoStatusChanged(Player.Status status)
	{
		if (!(m_rectVideo == null) && m_rectVideo.player != null)
		{
			if (status == Player.Status.Playing)
			{
				MainMenuBgPreviewAudio.Preview.PlayVideoSound();
			}
			if (status == Player.Status.PlayEnd)
			{
				Player player = m_rectVideo.player;
				player.statusChangeCallback = (Player.StatusChangeCallback)Delegate.Remove(player.statusChangeCallback, new Player.StatusChangeCallback(OnPreviewVideoStatusChanged));
				Action videoPlayEndContinuation = m_videoPlayEndContinuation;
				m_videoPlayEndContinuation = null;
				videoPlayEndContinuation?.Invoke();
			}
		}
	}

	private void StopVideoPreviewInternal()
	{
		if (m_videoSwitchCoroutine != null)
		{
			uiBinding.StopCoroutine(m_videoSwitchCoroutine);
			m_videoSwitchCoroutine = null;
		}
		m_videoSwitchGeneration++;
		if (!(m_rectVideo == null))
		{
			m_videoPlayEndContinuation = null;
			Player player = m_rectVideo.player;
			if (player != null)
			{
				player.statusChangeCallback = (Player.StatusChangeCallback)Delegate.Remove(player.statusChangeCallback, new Player.StatusChangeCallback(OnPreviewVideoStatusChanged));
				m_rectVideo.Stop();
				player.DisposeRendererResource();
			}
		}
	}

	private void ClearSpinePreviewInternal()
	{
		m_spineSkeletonAssetHandle?.Release();
		m_spineSkeletonAssetHandle = null;
		if (!(m_rectSpine == null))
		{
			m_rectSpine.Clear();
			m_rectSpine.skeletonDataAsset = null;
		}
	}

	private void PlaySpinePreview(string skeletonDataPath)
	{
		ClearSpinePreviewInternal();
		if (m_rectSpine == null || string.IsNullOrEmpty(skeletonDataPath))
		{
			return;
		}
		AssetHandle assetHandle = AzurAssets.LoadAssetSync<SkeletonDataAsset>(skeletonDataPath);
		if (assetHandle == null)
		{
			ClearPrefabCgDisplay();
			return;
		}
		SkeletonDataAsset assetObject = assetHandle.GetAssetObject<SkeletonDataAsset>();
		if (assetObject == null)
		{
			assetHandle.Release();
			ClearPrefabCgDisplay();
			return;
		}
		m_spineSkeletonAssetHandle = assetHandle;
		m_rectSpine.skeletonDataAsset = assetObject;
		m_rectSpine.Initialize(overwrite: true);
		TryPlayDefaultSpineLoop(m_rectSpine);
	}

	private static void TryPlayDefaultSpineLoop(SkeletonGraphic sg)
	{
		if (sg?.Skeleton?.Data != null)
		{
			ExposedList<Spine.Animation> animations = sg.Skeleton.Data.Animations;
			Spine.Animation animation = sg.Skeleton.Data.FindAnimation("idle") ?? sg.Skeleton.Data.FindAnimation("Idle") ?? ((animations.Count > 0) ? animations.Items[0] : null);
			if (animation != null)
			{
				sg.AnimationState.SetAnimation(0, animation.Name, loop: true);
			}
		}
	}

	public void RefreshActiveStateAfterPageOpen()
	{
		BindSlotCellCallbacks();
		ApplyPreviewFromFirstOccupiedSlot();
		RefreshPrefabCgFromPlayerData();
		RefreshCombinedSlotHighlight();
		TryArmPreviewSoulSoundForCurrentPlayback();
	}

	private void TryArmPreviewSoulSoundForCurrentPlayback()
	{
		if (m_activeRectPerfab.Value && !m_activeRectVideo.Value)
		{
			MainMenuBgPreviewAudio.Preview.PlayAnimationSound();
		}
		else if (m_activeRectVideo.Value && m_rectVideo?.player != null)
		{
			Player.Status status = m_rectVideo.player.status;
			if (status == Player.Status.Playing || status == Player.Status.Prep)
			{
				MainMenuBgPreviewAudio.Preview.PlayVideoSound();
			}
		}
	}

	public void SetMainUiContentVisible(bool mainVisible)
	{
		m_activeUIRoot.Value = mainVisible;
	}

	private void RefreshActiveState()
	{
		bool flag = MainMenuBgChangeState.CurrentTab == m_backgroundTab;
		int nonEmptySlotCount = GetNonEmptySlotCount();
		bool flag2 = nonEmptySlotCount > 0;
		bool flag3 = MainMenuStore.HasBackgroundSlotDraftDiffForTab(m_backgroundTab);
		bool flag4 = MainMenuStore.HasBackgroundPlayModeDraftDiffForTab(m_backgroundTab);
		bool flag5 = flag3 | flag4;
		m_activeEmpty.Value = !flag2 && !(flag & flag5);
		m_activeChange.Value = (flag ? (flag2 & flag5) : flag2);
		m_activeUsed.Value = flag;
		m_activePlayMode.Value = nonEmptySlotCount > 1;
		PageMainMenuBgChange.NotifyBackgroundSlotDraftChangedFromModule(flag2);
	}

	private int GetNonEmptySlotCount()
	{
		int num = 0;
		for (int i = 0; i < m_slotTableIds.Length; i++)
		{
			if (m_slotTableIds[i] > 0)
			{
				num++;
			}
		}
		return num;
	}

	private void RefreshSubTabVisuals()
	{
		m_tab1.Value?.ApplyTabLabels(m_backgroundTab, EMenuBgChangeCommonSubTab.First);
		m_tab2.Value?.ApplyTabLabels(m_backgroundTab, EMenuBgChangeCommonSubTab.Second);
		RefreshSubTabSelected();
	}

	private void RefreshSubTabSelected()
	{
		bool flag = m_commonSubTab == EMenuBgChangeCommonSubTab.First;
		m_tab1.Value?.SetTabVisualSelected(flag);
		m_tab2.Value?.SetTabVisualSelected(!flag);
	}

	private void RefreshAllSlotsVisual()
	{
		for (int i = 0; i < m_slotTableIds.Length; i++)
		{
			ApplySlotVisual(i, m_slotTableIds[i]);
		}
	}

	private void ApplySlotVisual(int slotIndex, int tableId)
	{
		if (m_slotCells != null && slotIndex >= 0 && slotIndex < m_slotCells.Length)
		{
			m_slotCells[slotIndex].Value?.RefreshFromTableId(slotIndex, tableId);
		}
	}

	private void RefreshCombinedSlotHighlight()
	{
		if (m_slotCells != null)
		{
			int num;
			if (m_slotDragSessionActive)
			{
				num = m_slotDragHoverHighlightIndex;
			}
			else
			{
				num = ((m_slotPinHighlightIndex < 0) ? FindFirstEmptySlotIndex() : m_slotPinHighlightIndex);
			}
			for (int i = 0; i < m_slotCells.Length; i++)
			{
				m_slotCells[i].Value?.SetSlotHighlightVisible(num >= 0 && i == num);
			}
		}
	}

	private void UpdateSlotDragHoverHighlightFromScreenPos(Vector2 screenPos)
	{
		int num = -1;
		if (TryGetDragRootScreenCenter(out var screenPos2))
		{
			num = FindSlotIndexByRectContainsScreenPoint(screenPos2);
		}
		if (num < 0)
		{
			num = FindSlotIndexByRectContainsScreenPoint(screenPos);
		}
		if (num < 0)
		{
			num = FindSlotIndexAtScreenPoint(screenPos);
		}
		if (num != m_slotDragHoverHighlightIndex)
		{
			m_slotDragHoverHighlightIndex = num;
			RefreshCombinedSlotHighlight();
		}
	}

	private void OnEscBackgroundSyncedFromServer(EMainMenuBgTabType tab)
	{
		if (tab == m_backgroundTab)
		{
			LoadSlotsFromStore();
			LoadPlayModeFromStore();
			RefreshAllSlotsVisual();
			ReloadResList();
			RefreshActiveState();
			RefreshSubTabVisuals();
		}
	}

	private void OnClickChange()
	{
		MainMenuStore.RequestSaveEscBackgroundDraft(m_backgroundTab);
	}

	private void OnClickPlayMode()
	{
		m_activeHideMode.Value = true;
	}

	private void OnClickHideMode()
	{
		m_activeHideMode.Value = false;
	}

	private void OnClickSequential()
	{
		SetPlayMode(EMainMenuBgPlayMode.Sequential);
		m_activeHideMode.Value = false;
	}

	private void OnClickRandom()
	{
		SetPlayMode(EMainMenuBgPlayMode.Random);
		m_activeHideMode.Value = false;
	}

	private void OnClickTabFirst()
	{
		if (m_commonSubTab != EMenuBgChangeCommonSubTab.First)
		{
			m_commonSubTab = EMenuBgChangeCommonSubTab.First;
			RefreshSubTabSelected();
			ReloadResList();
		}
	}

	private void OnClickTabSecond()
	{
		if (m_commonSubTab != EMenuBgChangeCommonSubTab.Second)
		{
			m_commonSubTab = EMenuBgChangeCommonSubTab.Second;
			RefreshSubTabSelected();
			ReloadResList();
		}
	}

	internal static bool IsEscStoryEscBackground(TDEscBackground escRow)
	{
		if (escRow.id <= 0)
		{
			return false;
		}
		EMainMenuBgResType resType = (EMainMenuBgResType)escRow.resType;
		if (resType != EMainMenuBgResType.HeroStoryCg)
		{
			return resType == EMainMenuBgResType.PetStoryCg;
		}
		return true;
	}

	public void EnsureScrollAreaGamepadInputRegistered()
	{
		RegisterScrollAreaGamepadInput();
	}

	public void EnsureScrollAreaGamepadInputUnregistered()
	{
		UnregisterScrollAreaGamepadInput();
	}

	private void RegisterScrollAreaGamepadInput()
	{
		if (!m_scrollAreaGamepadInputRegistered)
		{
			InputManager.AddKeyListener(EInputKeyType.ESubmit, OnGamepadScrollAreaSubmit);
			InputManager.AddKeyListener(EInputKeyType.EGamepadUI_Square, OnGamepadScrollAreaTriangle);
			m_scrollAreaGamepadInputRegistered = true;
			if (navigationBinding != null)
			{
				navigationBinding.OnNavAreaChangeDelegate += OnScrollAreaNavAreaChanged;
			}
		}
	}

	private void UnregisterScrollAreaGamepadInput()
	{
		CancelGamepadPickMode();
		if (navigationBinding != null)
		{
			navigationBinding.OnNavAreaChangeDelegate -= OnScrollAreaNavAreaChanged;
		}
		if (m_scrollAreaGamepadInputRegistered)
		{
			InputManager.RemoveKeyListener(EInputKeyType.ESubmit, OnGamepadScrollAreaSubmit);
			InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_Square, OnGamepadScrollAreaTriangle);
			UnregisterScrollAreaPickBackListener();
			m_scrollAreaGamepadInputRegistered = false;
		}
	}

	private void RegisterScrollAreaPickBackListener()
	{
		if (!m_scrollAreaPickBackRegistered)
		{
			InputManager.AddKeyListener(EInputKeyType.EBack, OnGamepadScrollAreaPickBack);
			m_scrollAreaPickBackRegistered = true;
		}
	}

	private void UnregisterScrollAreaPickBackListener()
	{
		if (m_scrollAreaPickBackRegistered)
		{
			InputManager.RemoveKeyListener(EInputKeyType.EBack, OnGamepadScrollAreaPickBack);
			m_scrollAreaPickBackRegistered = false;
		}
	}

	private void OnScrollAreaNavAreaChanged(string newAreaName)
	{
		if (!string.Equals(newAreaName, "ScrollArea", StringComparison.Ordinal))
		{
			CancelGamepadPickMode();
		}
	}

	private bool IsScrollAreaActive()
	{
		if (inputActionBinding != null)
		{
			return UIPageAreaStateMachine.instance.IsCurrentAreaByModule(inputActionBinding.m_ModuleName, "ScrollArea");
		}
		return false;
	}

	private void OnGamepadScrollAreaSubmit(bool isPressed)
	{
		if (!IsScrollAreaActive())
		{
			return;
		}
		int focusedSlotIndex = GetFocusedSlotIndex();
		if (focusedSlotIndex < 0)
		{
			return;
		}
		if (IsGamepadPickModeActive())
		{
			if (focusedSlotIndex == m_gamepadPickSourceIndex)
			{
				CancelGamepadPickMode();
			}
			else
			{
				CompleteGamepadPickAtSlot(focusedSlotIndex);
			}
		}
		else if (GetSlotTableId(focusedSlotIndex) > 0)
		{
			OnClickSlotDelFromCell(focusedSlotIndex, GetSlotTableId(focusedSlotIndex));
		}
	}

	private void OnGamepadScrollAreaTriangle(bool isPressed)
	{
		if (IsScrollAreaActive() && !IsGamepadPickModeActive())
		{
			int focusedSlotIndex = GetFocusedSlotIndex();
			if (focusedSlotIndex >= 0 && GetSlotTableId(focusedSlotIndex) > 0)
			{
				BeginGamepadSlotPick(focusedSlotIndex);
			}
		}
	}

	private void OnGamepadScrollAreaPickBack(bool isPressed)
	{
		if (IsScrollAreaActive() && IsGamepadPickModeActive())
		{
			CancelGamepadPickMode();
		}
	}

	private bool IsGamepadPickModeActive()
	{
		return m_gamepadPickSourceIndex >= 0;
	}

	private void BeginGamepadSlotPick(int sourceIndex)
	{
		if (sourceIndex >= 0 && sourceIndex < m_slotTableIds.Length && GetSlotTableId(sourceIndex) > 0)
		{
			m_gamepadPickSourceIndex = sourceIndex;
			m_slotPinHighlightIndex = -1;
			m_slotDragSessionActive = true;
			m_slotDragSourceIndex = sourceIndex;
			m_slotDragHoverHighlightIndex = sourceIndex;
			RefreshCombinedSlotHighlight();
			SetScrollAreaBottomCuts("NormalCommon");
			RegisterScrollAreaPickBackListener();
		}
	}

	private void CompleteGamepadPickAtSlot(int targetIndex)
	{
		if (IsGamepadPickModeActive())
		{
			int gamepadPickSourceIndex = m_gamepadPickSourceIndex;
			m_gamepadPickSourceIndex = -1;
			UnregisterScrollAreaPickBackListener();
			OnHeroSoulSlotDragEnd(gamepadPickSourceIndex, GetSlotScreenCenter(targetIndex));
			SetScrollAreaBottomCuts("MoveCommon");
		}
	}

	private void CancelGamepadPickMode()
	{
		if (IsGamepadPickModeActive())
		{
			m_gamepadPickSourceIndex = -1;
			UnregisterScrollAreaPickBackListener();
			ForceEndSlotDrag();
			SetScrollAreaBottomCuts("MoveCommon");
		}
	}

	private void SetScrollAreaBottomCuts(string groupName)
	{
		if (!(inputActionBinding == null))
		{
			bool bDispatchEvent = IsScrollAreaActive();
			inputActionBinding.SetBottomCutsGroupInitName(groupName, "ScrollArea", bDispatchEvent);
		}
	}

	private int GetFocusedSlotIndex()
	{
		GameObject gameObject = EventSystem.current?.currentSelectedGameObject;
		if (gameObject == null || m_slotCells == null)
		{
			return -1;
		}
		for (int i = 0; i < m_slotCells.Length; i++)
		{
			GameObject gameObject2 = m_slotCells[i].Value?.gameObject;
			if (!(gameObject2 == null) && (gameObject == gameObject2 || gameObject.transform.IsChildOf(gameObject2.transform)))
			{
				return i;
			}
		}
		return -1;
	}

	private Vector2 GetSlotScreenCenter(int slotIndex)
	{
		if (m_slotCells == null || slotIndex < 0 || slotIndex >= m_slotCells.Length)
		{
			return Vector2.zero;
		}
		RectTransform rectTransform = m_slotCells[slotIndex].Value?.gameObject.transform as RectTransform;
		if (rectTransform == null)
		{
			return Vector2.zero;
		}
		Vector3[] array = new Vector3[4];
		rectTransform.GetWorldCorners(array);
		Vector3 worldPoint = (array[0] + array[2]) * 0.5f;
		return RectTransformUtility.WorldToScreenPoint(CameraManager.uiCamera, worldPoint);
	}
}
