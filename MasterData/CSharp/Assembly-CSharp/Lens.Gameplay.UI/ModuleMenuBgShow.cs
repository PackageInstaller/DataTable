using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using CriWare;
using CriWare.CriMana;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.UI.MainCity;
using Lens.Gameplay.Utility;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.UI;
using YooAsset;

namespace Lens.Gameplay.UI;

public class ModuleMenuBgShow : UIModule
{
	protected const string ON_CLICK_LEFT = "onClick_left";

	protected const string ON_CLICK_RIGHT = "onClick_right";

	protected const string ACTIVE_LEFT = "activeLeft";

	protected const string ACTIVE_RIGHT = "activeRight";

	protected const string PATH_PERFAB_CG = "pathPerfabCg";

	protected const string ON_DRAG_BEGIN_BG = "onDragBegin_bg";

	protected const string ON_DRAG_END_BG = "onDragEnd_bg";

	protected const string ACTIVE_RECT_TIMELINE = "activeRectTimeline";

	protected const string ACTIVE_RECT_SPINE = "activeRectSpine";

	protected const string ACTIVE_RECT_IMG = "activeRectImg";

	protected const string ACTIVE_RECT_VIDEO = "activeRectVideo";

	protected const string ACTIVE_RECT_PERFAB = "activeRectPerfab";

	protected const string IMG_STATIC = "img_static";

	protected const string PREFAB_BOX_ON_LOAD = "prefabBox_onLoad";

	protected const string ACTIVE_UI_ROOT = "activeUIRoot";

	protected const string ACTIVE_ARROW = "activeArrow";

	protected const string ON_DOWN_BG = "onDown_bg";

	protected const string ON_UP_BG = "onUp_bg";

	protected const string ON_DRAG_BG = "onDrag_bg";

	protected const string BG_ROLE = "bg_role";

	protected const string IMG_BG_ROLE = "img_bgRole";

	protected LButtonBinderWrap<UnityAction> m_onClickLeft;

	protected LButtonBinderWrap<UnityAction> m_onClickRight;

	protected GameObjectBinderWrapBool m_activeLeft;

	protected GameObjectBinderWrapBool m_activeRight;

	protected LPaintingScalerBinderWrap<string> m_pathPerfabCg;

	protected LDragButtonBinderWrap<UnityAction<Vector2>> m_onDragBeginBg;

	protected LDragButtonBinderWrap<UnityAction<Vector2>> m_onDragEndBg;

	protected GameObjectBinderWrapBool m_activeRectTimeline;

	protected GameObjectBinderWrapBool m_activeRectSpine;

	protected GameObjectBinderWrapBool m_activeRectImg;

	protected GameObjectBinderWrapBool m_activeRectVideo;

	protected GameObjectBinderWrapBool m_activeRectPerfab;

	protected LImageBinderWrap<string> m_imgStatic;

	protected LPaintingScalerBinderWrap<UnityAction> m_prefabBoxOnLoad;

	protected GameObjectBinderWrapBool m_activeUIRoot;

	protected GameObjectBinderWrapBool m_activeArrow;

	protected LDragButtonBinderWrap<UnityAction> m_onDownBg;

	protected LDragButtonBinderWrap<UnityAction> m_onUpBg;

	protected LDragButtonBinderWrap<UnityAction<Vector2>> m_onDragBg;

	protected GameObjectBinderWrapBool m_bgRole;

	protected LImageBinderWrap<string> m_imgBgRole;

	protected const string RECT_VIDEO_BOX = "rect_videoBox";

	protected const string PREFAB_BOX = "prefabBox";

	protected const string RECT_VIDEO = "rect_video";

	protected const string RECT_SPINE = "rect_spine";

	protected const string BG_ANIMATION = "bg_animation";

	protected const string ANI_RIGHT_ARROW = "ani_rightArrow";

	protected const string ANI_LEFT_ARROW = "ani_leftArrow";

	protected const string RATIO_VIDEO = "ratio_video";

	protected const string DYNAMIC_VIDEO_LINES = "dynamicVideoLines";

	protected RectTransform m_rectVideoBox;

	protected LPaintingScaler m_prefabBox;

	protected CriManaMovieControllerForUI m_rectVideo;

	protected SkeletonGraphic m_rectSpine;

	protected UnityEngine.Animation m_bgAnimation;

	protected Animator m_aniRightArrow;

	protected Animator m_aniLeftArrow;

	protected AspectRatioFitter m_ratioVideo;

	protected LDynamicModule m_dynamicVideoLines;

	private readonly List<int> m_showTableIds = new List<int>();

	private int m_showIndex;

	private LDragButton m_bgDragButton;

	private Vector2 m_bgDragBeginScreenPos;

	private CancellationTokenSource m_activeArrowHideCts;

	private CancellationTokenSource m_activeArrowDeactivateCts;

	private static readonly System.Random s_random = new System.Random();

	private const float BgSwipeMinDistancePx = 50f;

	private const float ActiveArrowAutoHideSeconds = 1f;

	private const int ArrowHideDeactivateDelayMs = 180;

	private const string BgChangeAnimClip = "anim_modulemenubgchange_bgchange";

	private const string ArrowAnimParamShow = "Show";

	private const string ArrowAnimParamActive = "Active";

	private const int EscSlotPlayEndWatchdogSeconds = 60;

	private int m_escHoldSpineShort = 3;

	private int m_escHoldSpineLong = 5;

	private int m_escHoldPic = 5;

	private int m_currentEscSlotHoldSeconds = 5;

	private CancellationTokenSource m_escSlotCarouselCts;

	private CancellationTokenSource m_videoLengthCts;

	private Coroutine m_videoSwitchCoroutine;

	private int m_videoSwitchGeneration;

	private bool m_showVideoReachedPlaying;

	private static bool s_deferNextShowPlayAfterBgChange;

	private int m_deferredRestartGeneration;

	private AssetHandle m_spineSkeletonAssetHandle;

	private int m_prefabLoopCount;

	private int m_prefabLoopTarget;

	private Action m_prefabLoopFinishedCallback;

	private SkeletonGraphic m_prefabTrackedSpine;

	private PlayableDirector m_prefabTrackedDirector;

	private string m_prefabTrackExpectedPath;

	private static ModuleMenuBgShow s_activeForLua;

	private const string VideoLinesModuleName = "moduleVideoLines";

	private const string VideoLinesAssetPath = "UI/Pages/Gacha/moduleVideoLines";

	private ModuleVideoLines m_videoLines;

	private readonly List<int> m_syncEscIdsBuffer = new List<int>(5);

	private Action m_showVideoPlayEndCallback;

	private UniTaskCompletionSource m_showPlayEndTcs;

	public int CurrentShowTableId
	{
		get
		{
			if (m_showTableIds.Count <= 0 || m_showIndex < 0 || m_showIndex >= m_showTableIds.Count)
			{
				return 0;
			}
			return m_showTableIds.get_Item(m_showIndex);
		}
	}

	public int CurrentShowIndex => m_showIndex;

	public int ShowIdCount => m_showTableIds.Count;

	public event Action<int> OnShowTableIdChanged;

	public static event Action<int> OnSoulEssenceShowIdChanged;

	public event Action OnPrefabCgLoadCompleted;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectVideoBox = bind.GetComponent<RectTransform>("rect_videoBox");
		m_prefabBox = bind.GetComponent<LPaintingScaler>("prefabBox");
		m_rectVideo = bind.GetComponent<CriManaMovieControllerForUI>("rect_video");
		m_rectSpine = bind.GetComponent<SkeletonGraphic>("rect_spine");
		m_bgAnimation = bind.GetComponent<UnityEngine.Animation>("bg_animation");
		m_aniRightArrow = bind.GetComponent<Animator>("ani_rightArrow");
		m_aniLeftArrow = bind.GetComponent<Animator>("ani_leftArrow");
		m_ratioVideo = bind.GetComponent<AspectRatioFitter>("ratio_video");
		m_dynamicVideoLines = bind.GetComponent<LDynamicModule>("dynamicVideoLines");
		m_onClickLeft = new LButtonBinderWrap<UnityAction>("onClick_left", bind);
		m_onClickRight = new LButtonBinderWrap<UnityAction>("onClick_right", bind);
		m_activeLeft = new GameObjectBinderWrapBool("activeLeft", bind);
		m_activeRight = new GameObjectBinderWrapBool("activeRight", bind);
		m_pathPerfabCg = new LPaintingScalerBinderWrap<string>("pathPerfabCg", bind);
		m_onDragBeginBg = new LDragButtonBinderWrap<UnityAction<Vector2>>("onDragBegin_bg", bind);
		m_onDragEndBg = new LDragButtonBinderWrap<UnityAction<Vector2>>("onDragEnd_bg", bind);
		m_activeRectTimeline = new GameObjectBinderWrapBool("activeRectTimeline", bind);
		m_activeRectSpine = new GameObjectBinderWrapBool("activeRectSpine", bind);
		m_activeRectImg = new GameObjectBinderWrapBool("activeRectImg", bind);
		m_activeRectVideo = new GameObjectBinderWrapBool("activeRectVideo", bind);
		m_activeRectPerfab = new GameObjectBinderWrapBool("activeRectPerfab", bind);
		m_imgStatic = new LImageBinderWrap<string>("img_static", bind);
		m_prefabBoxOnLoad = new LPaintingScalerBinderWrap<UnityAction>("prefabBox_onLoad", bind);
		m_activeUIRoot = new GameObjectBinderWrapBool("activeUIRoot", bind);
		m_activeArrow = new GameObjectBinderWrapBool("activeArrow", bind);
		m_onDownBg = new LDragButtonBinderWrap<UnityAction>("onDown_bg", bind);
		m_onUpBg = new LDragButtonBinderWrap<UnityAction>("onUp_bg", bind);
		m_onDragBg = new LDragButtonBinderWrap<UnityAction<Vector2>>("onDrag_bg", bind);
		m_bgRole = new GameObjectBinderWrapBool("bg_role", bind);
		m_imgBgRole = new LImageBinderWrap<string>("img_bgRole", bind);
	}

	private ModuleVideoLines GetVideoLines()
	{
		if (m_videoLines != null && UIEntityRegistry.Contains(m_videoLines))
		{
			return m_videoLines;
		}
		m_videoLines = null;
		if (m_dynamicVideoLines == null)
		{
			return null;
		}
		m_dynamicVideoLines.SetCurrentModule(this, "moduleVideoLines", "UI/Pages/Gacha/moduleVideoLines", ELPrefabLoadType.ForceSync, (ModuleVideoLines module) =>
		{
			m_videoLines = module;
		});
		return m_videoLines;
	}

	private void ReleaseVideoLines()
	{
		if (m_videoLines != null && UIEntityRegistry.Contains(m_videoLines))
		{
			m_videoLines.Hide();
		}
		m_dynamicVideoLines?.SetCurrentModule(string.Empty);
		m_videoLines = null;
	}

	private void TrySignalShowPlayEnd(UniTaskCompletionSource tcs)
	{
		if (tcs != null && m_showPlayEndTcs == tcs)
		{
			SignalShowPlayEndNextFrame(tcs).Forget();
		}
	}

	private async UniTaskVoid SignalShowPlayEndNextFrame(UniTaskCompletionSource tcs)
	{
		await UniTask.NextFrame(PlayerLoopTiming.Update);
		if (m_showPlayEndTcs == tcs)
		{
			tcs.TrySetResult();
		}
	}

	public static int GetActiveSoulEssenceShowId()
	{
		if (s_activeForLua == null || s_activeForLua.ShowIdCount <= 0)
		{
			return 0;
		}
		return s_activeForLua.TryGetSoulEssenceIdFromCurrentEscRow();
	}

	public void SetShowTableIds(IReadOnlyList<int> tableIds)
	{
		m_showTableIds.Clear();
		if (tableIds != null)
		{
			for (int i = 0; i < tableIds.Count; i++)
			{
				m_showTableIds.Add(tableIds.get_Item(i));
			}
		}
		m_showIndex = 0;
		RaiseShowIdChanged();
	}

	public static void ApplyShowTableIdsFromLua(IReadOnlyList<int> tableIds)
	{
		s_activeForLua?.SetShowTableIds(tableIds);
	}

	public static void ApplyShowTableIdsFromMainMenuStore()
	{
		s_activeForLua?.SyncIdsFromMainMenuBgState();
	}

	internal static void NotifyBgChangePageOpened()
	{
		s_deferNextShowPlayAfterBgChange = true;
	}

	internal static void NotifyBgChangePageClosed()
	{
		s_activeForLua?.ResumeShowAudioAfterBgChangePageDeferred().Forget();
	}

	private async UniTaskVoid ResumeShowAudioAfterBgChangePageDeferred()
	{
		await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
		if (s_activeForLua == this)
		{
			ResumeShowAudioAfterBgChangePage();
		}
	}

	private void ResumeShowAudioAfterBgChangePage()
	{
		int currentShowTableId = CurrentShowTableId;
		if (currentShowTableId <= 0)
		{
			MainMenuBgPreviewAudio.EscStoryPreviewMusic.Stop();
			return;
		}
		TDEscBackground data = TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetData(currentShowTableId, showErrorTips: false);
		if (data.id != currentShowTableId)
		{
			MainMenuBgPreviewAudio.EscStoryPreviewMusic.Stop();
			return;
		}
		ResolveShowSoulResumeLayers(out var videoLayerActive, out var prefabLayerActive);
		MainMenuBgPreviewAudio.Show.ApplyForEscRow(data, videoLayerActive, prefabLayerActive);
		TryArmShowSoulSoundForCurrentPlayback();
	}

	private void TryArmShowSoulSoundForCurrentPlayback()
	{
		if (MainMenuStore.IsMainMenuBgChangePageSessionActive)
		{
			return;
		}
		if (m_activeRectPerfab.Value && !m_activeRectVideo.Value)
		{
			MainMenuBgPreviewAudio.Show.PlayAnimationSound();
		}
		else if (m_activeRectVideo.Value && m_rectVideo?.player != null)
		{
			Player.Status status = m_rectVideo.player.status;
			if (status == Player.Status.Playing || status == Player.Status.Prep)
			{
				MainMenuBgPreviewAudio.Show.PlayVideoSound();
			}
		}
	}

	private void ResolveShowSoulResumeLayers(out bool videoLayerActive, out bool prefabLayerActive)
	{
		prefabLayerActive = m_activeRectPerfab.Value;
		videoLayerActive = false;
		if (m_activeRectVideo.Value && !(m_rectVideo == null) && m_rectVideo.player != null)
		{
			Player.Status status = m_rectVideo.player.status;
			if (status == Player.Status.Playing || status == Player.Status.Prep)
			{
				videoLayerActive = true;
				prefabLayerActive = false;
			}
			else if (!prefabLayerActive)
			{
				videoLayerActive = true;
			}
		}
	}

	public override void Created()
	{
		m_onClickLeft.Add = OnClickLeft;
		m_onClickRight.Add = OnClickRight;
		m_onDownBg.Add = OnBgDown;
		m_onUpBg.Add = OnBgUp;
		m_onDragBeginBg.Add = OnBgDragBegin;
		m_onDragBg.Add = OnBgDrag;
		m_onDragEndBg.Add = OnBgDragEnd;
		RegisterBgDrag();
		InitConstConfig();
		RegisterPrefabCgPaintingLoadCallbacks();
		RegisterMainMenuUiVisibilityEvents();
	}

	public override void OnShow()
	{
		if (bShow)
		{
			return;
		}
		base.OnShow();
		s_activeForLua = this;
		SetMainUiContentVisible(mainVisible: true);
		HideActiveArrow();
		bool flag = s_deferNextShowPlayAfterBgChange;
		s_deferNextShowPlayAfterBgChange = false;
		if (flag)
		{
			RestartShowPlaybackAfterBgChangeDeferred(++m_deferredRestartGeneration).Forget();
			RefreshArrowVisibility();
			return;
		}
		StopAllShowPlayback(stopEscStoryBgm: false);
		SyncIdsFromMainMenuBgState();
		RefreshArrowVisibility();
		if (!MainMenuStore.IsMainMenuBgChangePageSessionActive)
		{
			TryArmShowSoulSoundForCurrentPlayback();
		}
	}

	private async UniTaskVoid RestartShowPlaybackAfterBgChangeDeferred(int generation)
	{
		await UniTask.NextFrame();
		if (generation == m_deferredRestartGeneration && s_activeForLua == this)
		{
			SyncIdsFromMainMenuBgState();
			RefreshArrowVisibility();
			if (!MainMenuStore.IsMainMenuBgChangePageSessionActive)
			{
				TryArmShowSoulSoundForCurrentPlayback();
			}
		}
	}

	public override void OnHide()
	{
		m_deferredRestartGeneration++;
		StopAllShowPlayback();
		ReleaseVideoLines();
		HideActiveArrow();
		StopEscSlotCarousel();
		base.OnHide();
	}

	public override void OnClose()
	{
		m_deferredRestartGeneration++;
		StopAllShowPlayback();
		ReleaseVideoLines();
		StopEscSlotCarousel();
		if (s_activeForLua == this)
		{
			s_activeForLua = null;
		}
		m_onClickLeft.Remove = OnClickLeft;
		m_onClickRight.Remove = OnClickRight;
		m_onDownBg.Remove = OnBgDown;
		m_onUpBg.Remove = OnBgUp;
		m_onDragBeginBg.Remove = OnBgDragBegin;
		m_onDragBg.Remove = OnBgDrag;
		m_onDragEndBg.Remove = OnBgDragEnd;
		UnregisterBgDrag();
		UnregisterPrefabCgPaintingLoadCallbacks();
		UnregisterMainMenuUiVisibilityEvents();
		HideActiveArrow();
		if (m_prefabBox != null)
		{
			m_prefabBox.ReleaseCurrentHandle();
		}
		base.OnClose();
	}

	private void InitConstConfig()
	{
		m_escHoldSpineShort = ReadPositiveGameConstSeconds("ESC_SPINE_TIME_SHORT", 3);
		m_escHoldSpineLong = ReadPositiveGameConstSeconds("ESC_SPINE_TIME_LONG", 5);
		m_escHoldPic = ReadPositiveGameConstSeconds("ESC_PIC_TIME", 5);
	}

	private static int ReadPositiveGameConstSeconds(string key, int fallbackSeconds)
	{
		int intVal = TDGameTable.GetData(key).intVal;
		if (intVal <= 0)
		{
			return fallbackSeconds;
		}
		return intVal;
	}

	private int ResolveEscSlotHoldSeconds(ModuleMenuBgChangeCommon.EEscBackgroundAssetFormat assetFormat, int escBackgroundTableId)
	{
		return assetFormat switch
		{
			ModuleMenuBgChangeCommon.EEscBackgroundAssetFormat.StaticImage => m_escHoldPic, 
			ModuleMenuBgChangeCommon.EEscBackgroundAssetFormat.VideoAddPrefab => m_escHoldSpineShort, 
			_ => m_escHoldSpineLong, 
		};
	}

	private void SyncIdsFromMainMenuBgState()
	{
		EMainMenuBgTabType currentTab = MainMenuBgChangeState.CurrentTab;
		if (currentTab != EMainMenuBgTabType.Default)
		{
			MainMenuStore.FillOrderedNonZeroEscBackgroundSlotIds(currentTab, m_syncEscIdsBuffer);
			if (MainMenuStore.GetBackgroundPlayMode(currentTab) == 2 && m_syncEscIdsBuffer.Count > 1)
			{
				ShuffleList(m_syncEscIdsBuffer);
			}
			SetShowTableIds(m_syncEscIdsBuffer);
		}
	}

	private static void ShuffleList(List<int> list)
	{
		for (int num = list.Count - 1; num > 0; num--)
		{
			int num2 = s_random.Next(num + 1);
			int index = num;
			int index2 = num2;
			int num3 = list.get_Item(num2);
			int num4 = list.get_Item(num);
			int num5;
			list.set_Item(index, num5 = num3);
			list.set_Item(index2, num5 = num4);
		}
	}

	private void RegisterBgDrag()
	{
		m_bgDragButton = m_onDownBg.bindData.obj as LDragButton;
		if (m_bgDragButton == null && m_onDownBg.bindData.obj is GameObject gameObject)
		{
			m_bgDragButton = gameObject.GetComponent<LDragButton>();
		}
		if (!(m_bgDragButton == null))
		{
			m_bgDragButton.dragCancelClick = true;
			m_bgDragButton.moveWithDrag = false;
		}
	}

	private void UnregisterBgDrag()
	{
		m_bgDragButton = null;
	}

	private void RegisterMainMenuUiVisibilityEvents()
	{
		EventAdapter<EMainMenuEvents>.instance.RegisterEvent(EMainMenuEvents.ShowAllUI, OnMainMenuShowAllUI);
		EventAdapter<EMainMenuEvents>.instance.RegisterEvent(EMainMenuEvents.HideAllUI, OnMainMenuHideAllUI);
	}

	private void UnregisterMainMenuUiVisibilityEvents()
	{
		EventAdapter<EMainMenuEvents>.instance.Cancel(EMainMenuEvents.ShowAllUI, OnMainMenuShowAllUI);
		EventAdapter<EMainMenuEvents>.instance.Cancel(EMainMenuEvents.HideAllUI, OnMainMenuHideAllUI);
	}

	private void OnMainMenuShowAllUI(EMainMenuEvents id, VarList args)
	{
		SetMainUiContentVisible(mainVisible: true);
	}

	private void OnMainMenuHideAllUI(EMainMenuEvents id, VarList args)
	{
		SetMainUiContentVisible(mainVisible: false);
		HideActiveArrow();
	}

	public void SetMainUiContentVisible(bool mainVisible)
	{
		m_activeUIRoot.Value = mainVisible;
	}

	private void OnBgDown()
	{
		SetActiveArrowShow(show: true);
		StopActiveArrowAutoHide();
		RefreshArrowVisibility();
	}

	private void OnBgUp()
	{
		SetDragArrowActive(leftActive: false, rightActive: false);
		ScheduleActiveArrowAutoHide();
	}

	private void OnBgDragBegin(Vector2 screenPos)
	{
		m_bgDragBeginScreenPos = screenPos;
		SetDragArrowActive(leftActive: false, rightActive: false);
	}

	private void OnBgDrag(Vector2 screenPos)
	{
		UpdateDragArrowActive(screenPos);
	}

	private void OnBgDragEnd(Vector2 screenPos)
	{
		SetDragArrowActive(leftActive: false, rightActive: false);
		TryApplyBgSwipe(screenPos - m_bgDragBeginScreenPos);
		ScheduleActiveArrowAutoHide();
	}

	private void TryApplyBgSwipe(Vector2 deltaScreen)
	{
		if (m_showTableIds.Count > 1 && !(Mathf.Abs(deltaScreen.x) < 50f) && !(Mathf.Abs(deltaScreen.x) < Mathf.Abs(deltaScreen.y)))
		{
			if (deltaScreen.x < 0f)
			{
				OnClickRight();
			}
			else
			{
				OnClickLeft();
			}
		}
	}

	private void ScheduleActiveArrowAutoHide()
	{
		StopActiveArrowAutoHide();
		m_activeArrowHideCts = new CancellationTokenSource();
		HideActiveArrowDelayAsync(m_activeArrowHideCts.Token).Forget();
	}

	private async UniTaskVoid HideActiveArrowDelayAsync(CancellationToken token)
	{
		try
		{
			await UniTask.Delay(TimeSpan.FromSeconds(1.0), DelayType.Realtime, PlayerLoopTiming.Update, token);
			if (!token.IsCancellationRequested)
			{
				SetActiveArrowShow(show: false);
			}
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			ClearActiveArrowHideCtsIfCurrent(token);
		}
	}

	private void HideActiveArrow()
	{
		StopActiveArrowAutoHide();
		SetActiveArrowShow(show: false, immediate: true);
	}

	private void SetActiveArrowShow(bool show, bool immediate = false)
	{
		StopActiveArrowDeactivateDelay();
		if (show)
		{
			if (m_showTableIds.Count > 1)
			{
				SetArrowButtonsActive(active: true);
				SetArrowAnimatorShow(show: true);
			}
			return;
		}
		SetDragArrowActive(leftActive: false, rightActive: false);
		SetArrowAnimatorShow(show: false);
		if (immediate)
		{
			SetArrowButtonsActive(active: false);
		}
		else
		{
			ScheduleArrowButtonsDeactivateAsync().Forget();
		}
	}

	private async UniTaskVoid ScheduleArrowButtonsDeactivateAsync()
	{
		CancellationTokenSource cts = (m_activeArrowDeactivateCts = new CancellationTokenSource());
		try
		{
			await UniTask.Delay(180, DelayType.Realtime, PlayerLoopTiming.Update, cts.Token);
			if (!cts.IsCancellationRequested)
			{
				SetArrowButtonsActive(active: false);
			}
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			if (m_activeArrowDeactivateCts == cts)
			{
				cts.Dispose();
				m_activeArrowDeactivateCts = null;
			}
		}
	}

	private void SetArrowAnimatorShow(bool show)
	{
		SetArrowAnimatorBool(m_aniLeftArrow, "Show", show);
		SetArrowAnimatorBool(m_aniRightArrow, "Show", show);
	}

	private void SetArrowButtonsActive(bool active)
	{
		m_activeLeft.Value = active;
		m_activeRight.Value = active;
	}

	private void ClearActiveArrowHideCtsIfCurrent(CancellationToken token)
	{
		if (m_activeArrowHideCts != null && m_activeArrowHideCts.Token.Equals(token))
		{
			m_activeArrowHideCts.Dispose();
			m_activeArrowHideCts = null;
		}
	}

	private void StopActiveArrowDeactivateDelay()
	{
		if (m_activeArrowDeactivateCts != null)
		{
			m_activeArrowDeactivateCts.Cancel();
			m_activeArrowDeactivateCts.Dispose();
			m_activeArrowDeactivateCts = null;
		}
	}

	private void SetDragArrowActive(bool leftActive, bool rightActive)
	{
		SetArrowAnimatorBool(m_aniLeftArrow, "Active", leftActive);
		SetArrowAnimatorBool(m_aniRightArrow, "Active", rightActive);
	}

	private void UpdateDragArrowActive(Vector2 currentScreenPos)
	{
		if (m_showTableIds.Count <= 1)
		{
			SetDragArrowActive(leftActive: false, rightActive: false);
			return;
		}
		Vector2 vector = currentScreenPos - m_bgDragBeginScreenPos;
		if (Mathf.Abs(vector.x) <= Mathf.Abs(vector.y))
		{
			SetDragArrowActive(leftActive: false, rightActive: false);
		}
		else if (vector.x < 0f)
		{
			SetDragArrowActive(leftActive: true, rightActive: false);
		}
		else if (vector.x > 0f)
		{
			SetDragArrowActive(leftActive: false, rightActive: true);
		}
		else
		{
			SetDragArrowActive(leftActive: false, rightActive: false);
		}
	}

	private static void SetArrowAnimatorBool(Animator animator, string paramName, bool value)
	{
		if (!(animator == null))
		{
			animator.SetBool(paramName, value);
		}
	}

	private void StopActiveArrowAutoHide()
	{
		if (m_activeArrowHideCts != null)
		{
			m_activeArrowHideCts.Cancel();
			m_activeArrowHideCts.Dispose();
			m_activeArrowHideCts = null;
		}
	}

	private void RefreshArrowVisibility()
	{
		if (m_showTableIds.Count <= 1)
		{
			SetArrowButtonsActive(active: false);
		}
	}

	private void OnClickLeft()
	{
		if (m_showTableIds.Count > 1)
		{
			m_showIndex--;
			if (m_showIndex < 0)
			{
				m_showIndex = m_showTableIds.Count - 1;
			}
			RaiseShowIdChanged();
			OnArrowButtonNavigated();
		}
	}

	private void OnClickRight()
	{
		if (m_showTableIds.Count > 1)
		{
			m_showIndex++;
			if (m_showIndex >= m_showTableIds.Count)
			{
				m_showIndex = 0;
			}
			RaiseShowIdChanged();
			OnArrowButtonNavigated();
		}
	}

	private void OnArrowButtonNavigated()
	{
		SetActiveArrowShow(show: true);
		ScheduleActiveArrowAutoHide();
	}

	private void RaiseShowIdChanged()
	{
		RefreshArrowVisibility();
		RefreshBackgroundFromCurrentShowId();
		int currentShowTableId = CurrentShowTableId;
		OnShowTableIdChanged?.Invoke(currentShowTableId);
		OnSoulEssenceShowIdChanged?.Invoke(TryGetSoulEssenceIdFromCurrentEscRow());
	}

	private int TryGetSoulEssenceIdFromCurrentEscRow()
	{
		if (MainMenuBgChangeState.CurrentTab != EMainMenuBgTabType.HeroSoul)
		{
			return 0;
		}
		int currentShowTableId = CurrentShowTableId;
		if (currentShowTableId <= 0)
		{
			return 0;
		}
		TDEscBackground data = TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetData(currentShowTableId, showErrorTips: false);
		if (data.id != currentShowTableId)
		{
			return 0;
		}
		return data.soulEssenceId;
	}

	private void RegisterPrefabCgPaintingLoadCallbacks()
	{
		m_prefabBoxOnLoad.Add = OnPrefabCgPaintingLoadCompleted;
	}

	private void UnregisterPrefabCgPaintingLoadCallbacks()
	{
		m_prefabBoxOnLoad.Remove = OnPrefabCgPaintingLoadCompleted;
	}

	private static void ApplyPaintingScalerSubtreeUiLayer(LPaintingScaler scaler)
	{
		if (!(scaler == null))
		{
			int num = LayerMask.NameToLayer("UI");
			if (num >= 0)
			{
				scaler.gameObject.SetLayerRecursive(num);
			}
		}
	}

	private void OnPrefabCgPaintingLoadCompleted()
	{
		ApplyPaintingScalerSubtreeUiLayer(m_prefabBox);
		OnPrefabCgLoadCompleted?.Invoke();
		OnPrefabLoopTrackingLoadCompleted();
	}

	public void SetPrefabCgPath(string path)
	{
		m_pathPerfabCg.Value = path ?? string.Empty;
	}

	public void SetPrefabActive(bool active)
	{
		m_activeRectPerfab.Value = active;
	}

	private void ApplyPrefabResourceOffset(Vector2 pos, Vector2 scale)
	{
		ModuleMenuBgChangeCommon.ApplyHeroClothingResourceOffset((m_prefabBox != null) ? (m_prefabBox.transform as RectTransform) : null, pos, scale);
	}

	private void ApplyStaticImageResourceOffset(Vector2 pos, Vector2 scale)
	{
		ModuleMenuBgChangeCommon.ApplyHeroClothingResourceOffset(ModuleMenuBgChangeCommon.GetBinderRectTransform(m_imgStatic.bindData), pos, scale);
	}

	private void ApplyUsmVideoResourceOffset(Vector2 pos)
	{
		ModuleMenuBgChangeCommon.ApplyUsmVideoResourceOffset(m_rectVideoBox, pos);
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

	public void ClearPrefabCgDisplay()
	{
		StopAllShowPlayback();
		StopEscSlotCarousel();
		SetPrefabCgPath(string.Empty);
		SetPrefabActive(active: false);
		m_prefabBox?.ReleaseCurrentHandle();
	}

	private void HideAllShowBackgroundLayerActives()
	{
		m_activeRectTimeline.Value = false;
		m_activeRectSpine.Value = false;
		m_activeRectImg.Value = false;
		m_activeRectVideo.Value = false;
		m_activeRectPerfab.Value = false;
		m_bgRole.Value = false;
		m_imgBgRole.Value = string.Empty;
		m_imgStatic.Value = string.Empty;
		SetPrefabCgPath(string.Empty);
		m_prefabBox?.ReleaseCurrentHandle();
		ApplyPrefabResourceOffset(Vector2.zero, Vector2.zero);
		ApplyStaticImageResourceOffset(Vector2.zero, Vector2.zero);
		ApplyUsmVideoResourceOffset(Vector2.zero);
		if (m_videoLines != null && UIEntityRegistry.Contains(m_videoLines))
		{
			m_videoLines.Hide();
		}
		MainMenuBgPreviewAudio.StopLinesVoice();
	}

	private void StopAllShowPlayback(bool stopEscStoryBgm = true, bool stopSoulBgm = true, bool stopCharacterBgm = true)
	{
		bool isMainMenuBgChangePageSessionActive = MainMenuStore.IsMainMenuBgChangePageSessionActive;
		MainMenuBgPreviewAudio.Show.StopSoul(!isMainMenuBgChangePageSessionActive);
		MainMenuBgPreviewAudio.Show.ClearPaths();
		CleanupPrefabLoopTracking();
		StopVideoInternal();
		ClearSpineInternal();
		HideAllShowBackgroundLayerActives();
		if (stopEscStoryBgm && !isMainMenuBgChangePageSessionActive)
		{
			MainMenuBgPreviewAudio.EscStoryPreviewMusic.Stop();
		}
		if (stopSoulBgm && !isMainMenuBgChangePageSessionActive)
		{
			MainMenuBgPreviewAudio.SoulEssenceBgm.Stop();
		}
		if (stopCharacterBgm && !isMainMenuBgChangePageSessionActive)
		{
			MainMenuBgPreviewAudio.CharacterBgm.Stop();
		}
	}

	private void PlayVideo(string path, Action onPlayEnd = null)
	{
		if (!(m_rectVideo == null) && !string.IsNullOrEmpty(path))
		{
			if (m_videoSwitchCoroutine != null)
			{
				uiBinding.StopCoroutine(m_videoSwitchCoroutine);
				m_videoSwitchCoroutine = null;
			}
			m_videoSwitchGeneration++;
			int videoSwitchGeneration = m_videoSwitchGeneration;
			if (!uiBinding.gameObject.activeInHierarchy)
			{
				PlayVideoWhenActiveAsync(path, videoSwitchGeneration, onPlayEnd).Forget();
			}
			else
			{
				m_videoSwitchCoroutine = uiBinding.StartCoroutine(ShowVideoSwitchCoroutine(path, videoSwitchGeneration, onPlayEnd));
			}
		}
	}

	private async UniTaskVoid PlayVideoWhenActiveAsync(string path, int gen, Action onPlayEnd)
	{
		int maxWait = 60;
		while (!uiBinding.gameObject.activeInHierarchy && maxWait-- > 0)
		{
			await UniTask.NextFrame();
		}
		if (gen == m_videoSwitchGeneration && !(m_rectVideo == null) && uiBinding.gameObject.activeInHierarchy)
		{
			m_videoSwitchCoroutine = uiBinding.StartCoroutine(ShowVideoSwitchCoroutine(path, gen, onPlayEnd));
		}
	}

	private IEnumerator ShowVideoSwitchCoroutine(string path, int generation, Action onPlayEnd)
	{
		m_activeRectVideo.Value = true;
		Player player = m_rectVideo?.player;
		if (player == null)
		{
			yield break;
		}
		player.statusChangeCallback = (Player.StatusChangeCallback)Delegate.Remove(player.statusChangeCallback, new Player.StatusChangeCallback(OnShowVideoStatusChanged));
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
			bool flag = onPlayEnd != null;
			player.Loop(!flag);
			m_showVideoReachedPlaying = false;
			player.statusChangeCallback = (Player.StatusChangeCallback)Delegate.Remove(player.statusChangeCallback, new Player.StatusChangeCallback(OnShowVideoStatusChanged));
			player.statusChangeCallback = (Player.StatusChangeCallback)Delegate.Combine(player.statusChangeCallback, new Player.StatusChangeCallback(OnShowVideoStatusChanged));
			m_showVideoPlayEndCallback = onPlayEnd;
			player.SetFile(null, path);
			m_rectVideo.Play();
			m_videoSwitchCoroutine = null;
		}
	}

	private void OnShowVideoStatusChanged(Player.Status status)
	{
		if (m_rectVideo == null)
		{
			return;
		}
		Player player = m_rectVideo.player;
		if (player != null)
		{
			if (status == Player.Status.Playing)
			{
				m_showVideoReachedPlaying = true;
				MainMenuBgPreviewAudio.Show.PlayVideoSound();
			}
			if (status == Player.Status.PlayEnd && m_showVideoReachedPlaying)
			{
				player.statusChangeCallback = (Player.StatusChangeCallback)Delegate.Remove(player.statusChangeCallback, new Player.StatusChangeCallback(OnShowVideoStatusChanged));
				Action showVideoPlayEndCallback = m_showVideoPlayEndCallback;
				m_showVideoPlayEndCallback = null;
				showVideoPlayEndCallback?.Invoke();
			}
		}
	}

	private void StopVideoInternal()
	{
		if (m_videoLengthCts != null)
		{
			m_videoLengthCts.Cancel();
			m_videoLengthCts.Dispose();
			m_videoLengthCts = null;
		}
		if (m_videoSwitchCoroutine != null && uiBinding != null)
		{
			uiBinding.StopCoroutine(m_videoSwitchCoroutine);
			m_videoSwitchCoroutine = null;
		}
		m_videoSwitchGeneration++;
		m_showVideoPlayEndCallback = null;
		m_showVideoReachedPlaying = false;
		if (!(m_rectVideo == null))
		{
			Player player = m_rectVideo.player;
			if (player != null)
			{
				player.statusChangeCallback = (Player.StatusChangeCallback)Delegate.Remove(player.statusChangeCallback, new Player.StatusChangeCallback(OnShowVideoStatusChanged));
				m_rectVideo.Stop();
				player.DisposeRendererResource();
			}
			m_activeRectVideo.Value = false;
		}
	}

	private void PlaySpine(string skeletonDataPath)
	{
		ClearSpineInternal();
		if (m_rectSpine == null || string.IsNullOrEmpty(skeletonDataPath))
		{
			return;
		}
		AssetHandle assetHandle = AzurAssets.LoadAssetSync<SkeletonDataAsset>(skeletonDataPath);
		if (assetHandle != null)
		{
			SkeletonDataAsset assetObject = assetHandle.GetAssetObject<SkeletonDataAsset>();
			if (assetObject == null)
			{
				assetHandle.Release();
				return;
			}
			m_spineSkeletonAssetHandle = assetHandle;
			m_rectSpine.skeletonDataAsset = assetObject;
			m_rectSpine.Initialize(overwrite: true);
			TryPlayDefaultSpineLoop(m_rectSpine);
		}
	}

	private void ClearSpineInternal()
	{
		m_spineSkeletonAssetHandle?.Release();
		m_spineSkeletonAssetHandle = null;
		if (!(m_rectSpine == null))
		{
			m_rectSpine.Clear();
			m_rectSpine.skeletonDataAsset = null;
			m_activeRectSpine.Value = false;
		}
	}

	private void PlayBgChangeAnimation()
	{
		if (!(m_bgAnimation == null))
		{
			m_bgAnimation.Stop();
			m_bgAnimation.Play("anim_modulemenubgchange_bgchange");
		}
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

	private void SetupPrefabLoopTracking(int loopTarget, Action onFinished, string expectedPrefabPath)
	{
		CleanupPrefabLoopTracking();
		if (loopTarget > 0 && onFinished != null)
		{
			m_prefabLoopCount = 0;
			m_prefabLoopTarget = loopTarget;
			m_prefabLoopFinishedCallback = onFinished;
			m_prefabTrackExpectedPath = expectedPrefabPath ?? string.Empty;
			TryAttachPrefabLoopListenerIfReady();
		}
	}

	private void OnPrefabLoopTrackingLoadCompleted()
	{
		TryAttachPrefabLoopListenerIfReady();
	}

	private void TryAttachPrefabLoopListenerIfReady()
	{
		if (m_prefabLoopFinishedCallback != null && m_prefabLoopTarget > 0 && !(m_prefabTrackedSpine != null) && !(m_prefabTrackedDirector != null))
		{
			GameObject gameObject = ((m_prefabBox != null && m_prefabBox.currentPaintPath == m_prefabTrackExpectedPath) ? m_prefabBox.currentPaintingRoot : null);
			if (!(gameObject == null))
			{
				AttachPrefabLoopListener(gameObject);
			}
		}
	}

	private void AttachPrefabLoopListener(GameObject prefabGo)
	{
		PlayableDirector playableDirector = null;
		PlayableDirector[] componentsInChildren = prefabGo.GetComponentsInChildren<PlayableDirector>(includeInactive: false);
		foreach (PlayableDirector playableDirector2 in componentsInChildren)
		{
			if (playableDirector2.state == PlayState.Playing)
			{
				playableDirector = playableDirector2;
				break;
			}
			if (playableDirector == null)
			{
				playableDirector = playableDirector2;
			}
		}
		if (playableDirector != null)
		{
			if (playableDirector.extrapolationMode == DirectorWrapMode.Loop)
			{
				playableDirector.extrapolationMode = DirectorWrapMode.None;
			}
			m_prefabTrackedDirector = playableDirector;
			playableDirector.stopped += OnPrefabDirectorStopped;
		}
		else
		{
			SkeletonGraphic componentInChildren = prefabGo.GetComponentInChildren<SkeletonGraphic>(includeInactive: false);
			if (componentInChildren != null && componentInChildren.AnimationState != null)
			{
				m_prefabTrackedSpine = componentInChildren;
				componentInChildren.AnimationState.Complete += OnPrefabSpineComplete;
			}
		}
	}

	private void OnPrefabSpineComplete(TrackEntry trackEntry)
	{
		m_prefabLoopCount++;
		if (m_prefabLoopCount >= m_prefabLoopTarget)
		{
			Action prefabLoopFinishedCallback = m_prefabLoopFinishedCallback;
			CleanupPrefabLoopTracking();
			prefabLoopFinishedCallback?.Invoke();
		}
	}

	private void OnPrefabDirectorStopped(PlayableDirector director)
	{
		if (!(director != m_prefabTrackedDirector))
		{
			m_prefabLoopCount++;
			if (m_prefabLoopCount < m_prefabLoopTarget)
			{
				director.time = 0.0;
				director.Play();
			}
			else
			{
				Action prefabLoopFinishedCallback = m_prefabLoopFinishedCallback;
				CleanupPrefabLoopTracking();
				prefabLoopFinishedCallback?.Invoke();
			}
		}
	}

	private void CleanupPrefabLoopTracking()
	{
		if (m_prefabTrackedSpine != null)
		{
			if (m_prefabTrackedSpine.AnimationState != null)
			{
				m_prefabTrackedSpine.AnimationState.Complete -= OnPrefabSpineComplete;
			}
			m_prefabTrackedSpine = null;
		}
		if (m_prefabTrackedDirector != null)
		{
			m_prefabTrackedDirector.stopped -= OnPrefabDirectorStopped;
			m_prefabTrackedDirector = null;
		}
		m_prefabLoopCount = 0;
		m_prefabLoopTarget = 0;
		m_prefabLoopFinishedCallback = null;
		m_prefabTrackExpectedPath = null;
	}

	private void StopEscSlotCarousel()
	{
		if (m_escSlotCarouselCts != null)
		{
			m_escSlotCarouselCts.Cancel();
			m_escSlotCarouselCts.Dispose();
			m_escSlotCarouselCts = null;
		}
	}

	private void StartEscSlotCarouselIfNeeded()
	{
		StopEscSlotCarousel();
		if (m_showTableIds.Count > 1)
		{
			m_escSlotCarouselCts = new CancellationTokenSource();
			CancellationToken token = m_escSlotCarouselCts.Token;
			RunEscSlotCarouselLoopAsync(token).Forget();
		}
	}

	private async UniTaskVoid RunEscSlotCarouselLoopAsync(CancellationToken token)
	{
		_ = 1;
		try
		{
			while (!token.IsCancellationRequested)
			{
				UniTaskCompletionSource showPlayEndTcs = m_showPlayEndTcs;
				if (showPlayEndTcs == null)
				{
					await UniTask.Delay(TimeSpan.FromSeconds(m_currentEscSlotHoldSeconds), DelayType.Realtime, PlayerLoopTiming.Update, token);
				}
				else
				{
					await UniTask.WhenAny(showPlayEndTcs.Task, UniTask.Delay(TimeSpan.FromSeconds(60.0), DelayType.Realtime, PlayerLoopTiming.Update, token));
				}
				if (!token.IsCancellationRequested && m_showTableIds.Count > 1)
				{
					m_showIndex++;
					if (m_showIndex >= m_showTableIds.Count)
					{
						m_showIndex = 0;
					}
					RaiseShowIdChanged();
					continue;
				}
				break;
			}
		}
		catch (OperationCanceledException)
		{
		}
	}

	private void RefreshBackgroundFromCurrentShowId()
	{
		StopEscSlotCarousel();
		m_showPlayEndTcs = null;
		int currentShowTableId = CurrentShowTableId;
		if (currentShowTableId <= 0 || m_showTableIds.Count == 0)
		{
			ClearPrefabCgDisplay();
			StartEscSlotCarouselIfNeeded();
			return;
		}
		TDEscBackground data = TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetData(currentShowTableId, showErrorTips: false);
		ModuleMenuBgChangeCommon.EEscBackgroundAssetFormat assetFormat;
		ModuleMenuBgChangeCommon.EscBackgroundPreviewPaths paths;
		if (data.id != currentShowTableId)
		{
			ClearPrefabCgDisplay();
			StartEscSlotCarouselIfNeeded();
		}
		else if (!ModuleMenuBgChangeCommon.TryResolveEscBackgroundPreview(data, out assetFormat, out paths))
		{
			ClearPrefabCgDisplay();
			StartEscSlotCarouselIfNeeded();
		}
		else
		{
			ApplyShowBackground(assetFormat, paths, currentShowTableId);
		}
	}

	private void ApplyShowBackground(ModuleMenuBgChangeCommon.EEscBackgroundAssetFormat assetFormat, ModuleMenuBgChangeCommon.EscBackgroundPreviewPaths paths, int escBackgroundTableId)
	{
		TDEscBackground escRow = TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetData(escBackgroundTableId, showErrorTips: false);
		bool flag = escRow.id == escBackgroundTableId && ModuleMenuBgChangeCommon.IsEscStoryEscBackground(escRow);
		bool flag2 = escRow.id == escBackgroundTableId && escRow.resType == 2;
		bool flag3 = escRow.id == escBackgroundTableId && escRow.resType == 1;
		bool isMainMenuBgChangePageSessionActive = MainMenuStore.IsMainMenuBgChangePageSessionActive;
		bool flag4 = isMainMenuBgChangePageSessionActive || (flag && MainMenuBgPreviewAudio.EscStoryPreviewMusic.IsPlaying);
		bool flag5 = isMainMenuBgChangePageSessionActive || (flag2 && MainMenuBgPreviewAudio.SoulEssenceBgm.IsPlaying);
		bool flag6 = isMainMenuBgChangePageSessionActive || (flag3 && MainMenuBgPreviewAudio.CharacterBgm.IsPlaying);
		StopAllShowPlayback(!flag4, !flag5, !flag6);
		PlayBgChangeAnimation();
		m_currentEscSlotHoldSeconds = ResolveEscSlotHoldSeconds(assetFormat, escBackgroundTableId);
		if (!paths.Valid)
		{
			StopEscSlotCarousel();
			if (!isMainMenuBgChangePageSessionActive)
			{
				MainMenuBgPreviewAudio.EscStoryPreviewMusic.Stop();
				MainMenuBgPreviewAudio.SoulEssenceBgm.Stop();
				MainMenuBgPreviewAudio.CharacterBgm.Stop();
			}
			StartEscSlotCarouselIfNeeded();
			return;
		}
		MainMenuBgPreviewAudio.Show.SetPaths(paths.VideoSound, paths.AnimationSound);
		if (!isMainMenuBgChangePageSessionActive)
		{
			MainMenuBgPreviewAudio.Show.ApplyStoryBgm(flag);
			MainMenuBgPreviewAudio.Show.ApplySoulEssenceBgm(flag2);
			MainMenuBgPreviewAudio.Show.ApplyCharacterBgm(flag3);
		}
		string videoPath = ModuleMenuBgChangeCommon.FirstNonEmpty(paths.Video, 0);
		string cgPath = ModuleMenuBgChangeCommon.FirstNonEmpty(paths.CgPath, 0);
		Vector2 resourceOffsetScale = paths.PrefabScale;
		switch (assetFormat)
		{
		case ModuleMenuBgChangeCommon.EEscBackgroundAssetFormat.VideoUsm:
			if (!string.IsNullOrEmpty(videoPath))
			{
				ModuleMenuBgChangeCommon.ApplyBgRoleFromEscBackground(escRow, escBackgroundTableId, m_bgRole, m_imgBgRole, contentAllowsBgRole: false);
				UniTaskCompletionSource tcs = new UniTaskCompletionSource();
				m_showPlayEndTcs = tcs;
				ModuleMenuBgChangeCommon.ApplyVideoAspectRatio(m_ratioVideo, assetFormat, escRow);
				ApplyUsmVideoResourceOffset(GetScreenOffset(videoPath));
				PlayVideo(videoPath, () =>
				{
					TrySignalShowPlayEnd(tcs);
				});
				StartEscSlotCarouselIfNeeded();
				return;
			}
			break;
		case ModuleMenuBgChangeCommon.EEscBackgroundAssetFormat.VideoAddPrefab:
		{
			if (string.IsNullOrEmpty(videoPath) || string.IsNullOrEmpty(cgPath))
			{
				break;
			}
			ModuleMenuBgChangeCommon.ApplyBgRoleFromEscBackground(escRow, escBackgroundTableId, m_bgRole, m_imgBgRole, contentAllowsBgRole: false);
			UniTaskCompletionSource tcs2 = new UniTaskCompletionSource();
			m_showPlayEndTcs = tcs2;
			Action onVideoTransition = () =>
			{
				if (m_showPlayEndTcs == tcs2)
				{
					StopVideoInternal();
					PlayBgChangeAnimation();
					ModuleMenuBgChangeCommon.ApplyBgRoleFromEscBackground(escRow, escBackgroundTableId, m_bgRole, m_imgBgRole, contentAllowsBgRole: true);
					m_activeRectPerfab.Value = true;
					if (m_showTableIds.Count > 1)
					{
						SetupPrefabLoopTracking(1, () =>
						{
							TrySignalShowPlayEnd(tcs2);
						}, cgPath);
					}
					SetPrefabCgPath(cgPath);
					SetPrefabActive(active: true);
					ApplyPrefabResourceOffset(GetScreenOffset(cgPath), resourceOffsetScale);
					MainMenuBgPreviewAudio.Show.OnVideoEndBeforeCg();
					StartEscSlotCarouselIfNeeded();
				}
			};
			ModuleMenuBgChangeCommon.ApplyVideoAspectRatio(m_ratioVideo, assetFormat, escRow);
			ApplyUsmVideoResourceOffset(GetScreenOffset(videoPath));
			int videoLengthMs = paths.VideoLengthMs;
			Action action = () =>
			{
				if (m_showPlayEndTcs == tcs2)
				{
					if (m_videoLines != null && UIEntityRegistry.Contains(m_videoLines))
					{
						m_videoLines.Hide();
					}
					if (videoLengthMs > 0)
					{
						m_videoLengthCts = new CancellationTokenSource();
						PlayVideo(videoPath);
						UniTask.Delay(videoLengthMs, DelayType.Realtime, PlayerLoopTiming.Update, m_videoLengthCts.Token).ContinueWith(onVideoTransition).Forget();
					}
					else
					{
						PlayVideo(videoPath, onVideoTransition);
					}
				}
			};
			ModuleVideoLines moduleVideoLines = ((paths.LinesItemId > 0 && (bShow || !isMainMenuBgChangePageSessionActive)) ? GetVideoLines() : null);
			if (moduleVideoLines != null)
			{
				moduleVideoLines.PlayLines(paths.LinesItemId, paths.LinesItemType, action);
			}
			else
			{
				action();
			}
			return;
		}
		case ModuleMenuBgChangeCommon.EEscBackgroundAssetFormat.StaticImage:
		{
			string staticIllustPath = paths.StaticIllustPath;
			if (!string.IsNullOrEmpty(staticIllustPath))
			{
				ModuleMenuBgChangeCommon.ApplyBgRoleFromEscBackground(escRow, escBackgroundTableId, m_bgRole, m_imgBgRole, contentAllowsBgRole: true);
				m_activeRectImg.Value = true;
				m_imgStatic.Value = staticIllustPath;
				ApplyStaticImageResourceOffset(GetScreenOffset(staticIllustPath), resourceOffsetScale);
				StartEscSlotCarouselIfNeeded();
				return;
			}
			break;
		}
		}
		if (!string.IsNullOrEmpty(cgPath))
		{
			ModuleMenuBgChangeCommon.ApplyBgRoleFromEscBackground(escRow, escBackgroundTableId, m_bgRole, m_imgBgRole, contentAllowsBgRole: true);
			m_activeRectPerfab.Value = true;
			if (m_showTableIds.Count > 1)
			{
				UniTaskCompletionSource tcs3 = new UniTaskCompletionSource();
				m_showPlayEndTcs = tcs3;
				int loopTarget = ((escRow.spineCount <= 0) ? 1 : escRow.spineCount);
				SetupPrefabLoopTracking(loopTarget, () =>
				{
					TrySignalShowPlayEnd(tcs3);
				}, cgPath);
			}
			SetPrefabCgPath(cgPath);
			SetPrefabActive(active: true);
			ApplyPrefabResourceOffset(GetScreenOffset(cgPath), Vector2.zero);
			MainMenuBgPreviewAudio.Show.PlayAnimationSound();
		}
		else
		{
			ClearPrefabCgDisplay();
		}
		StartEscSlotCarouselIfNeeded();
	}
}
