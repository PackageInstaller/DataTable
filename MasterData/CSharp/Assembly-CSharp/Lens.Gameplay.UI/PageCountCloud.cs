using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageCountCloud")]
public class PageCountCloud : Page, IUpdateSystem, IEscSystem, IUISystem, ICountCloud
{
	private enum ScoreDisplayEffect
	{
		Add,
		Reduce
	}

	private struct ScoreDisplayEvent
	{
		public int eventId;

		public int score;

		public ScoreDisplayEffect effect;
	}

	protected const string SLIDER_BAR = "slider_bar";

	protected const string TXT_WAVE = "txt_wave";

	protected const string TXT_WAVE_FOLLOW = "txt_wave_follow";

	protected const string GO_FAIL_EFFECT = "go_fail_effect";

	protected const string GO_GAMEOVER = "go_gameover";

	protected const string GO_SETTLE = "go_settle";

	protected const string GO_BAR = "go_bar";

	protected const string BTN_EXIT = "btn_exit";

	protected const string GO_EXIT = "go_exit";

	protected const string GO_TIPS = "go_tips";

	protected LSliderBinderWrapFloat m_sliderBar;

	protected LTextMeshProUGUIBinderWrap<string> m_txtWave;

	protected LTextMeshProUGUIBinderWrap<string> m_txtWaveFollow;

	protected GameObjectBinderWrapBool m_goFailEffect;

	protected GameObjectBinderWrapBool m_goGameover;

	protected GameObjectBinderWrapBool m_goSettle;

	protected GameObjectBinderWrapBool m_goBar;

	protected LButtonBinderWrap<UnityAction> m_btnExit;

	protected GameObjectBinderWrapBool m_goExit;

	protected GameObjectBinderWrapBool m_goTips;

	protected const string LIST_MARK = "list_mark";

	protected const string FX_FLIGHT = "fx_flight";

	protected const string RECT_FLIGHT_ROOT = "rect_flight_root";

	protected const string IMG_SCORE = "img_score";

	protected const string ANIM_FINISH = "anim_finish";

	protected const string ANIM_COMBO = "anim_combo";

	protected const string ANIM_SCORE = "anim_score";

	protected const string ANIM_SLIDER = "anim_Slider";

	protected const string TXT_SCORE_SINGLE = "txt_score_single";

	protected const string TXT_SETTLE_SCORE = "txt_settleScore";

	protected const string TXT_SCORE = "txt_score";

	protected const string RECT_MARK_PARENT = "rect_mark_parent";

	protected const string TXT_SCORE_ONE_DEDUCT = "txt_score_one_deduct";

	protected const string TXT_SCORE_TEN_DEDUCT = "txt_score_ten_deduct";

	protected const string ANIM_SCORE_NEW = "anim_score_new";

	protected LList m_listMark;

	protected RectTransform m_fxFlight;

	protected RectTransform m_rectFlightRoot;

	protected RectTransform m_imgScore;

	protected Animation m_animFinish;

	protected Animation m_animCombo;

	protected Animation m_animScore;

	protected Animation m_animSlider;

	protected ComboSingleTextController m_txtScoreSingle;

	protected ComboTextController m_txtSettleScore;

	protected ComboSingleTextController m_txtScore;

	protected RectTransform m_rectMarkParent;

	protected ComboSingleTextController m_txtScoreOneDeduct;

	protected ComboSingleTextController m_txtScoreTenDeduct;

	protected Animator m_animScoreNew;

	private const string CORRECT_AUDIO = "Play_SFX_System_CountGame_Correct";

	private const string WRONG_AUDIO = "Play_SFX_System_CountGame_Wrong";

	private const string FINISH_AUDIO = "Play_SFX_System_CountGame_Finish";

	private const string COUNT_AUDIO = "Play_SFX_System_CountGame_Count";

	protected const string FAIL_EFFECT_DURATION = "fail_effect_duration";

	protected const string CELL_DURATION = "cell_duration";

	private const string ANIM_SLIDER_OPEN = "anim_countcloud_slider_open";

	private const string ANIM_SLIDER_LOOP = "anim_countcloud_slider_loop";

	private const string ANIM_SCORE_CHECK = "anim_countcloud_score_check";

	private const string ANIM_COUNT_IN = "anim_countcloud_count_in";

	private const string ANIM_COUNT_LOOP = "anim_countcloud_count_loop";

	private const string ANIM_FINISH_SHOW = "anim_countcloud_finish_show";

	private const float MARK_SCREEN_TOLERANCE = 55f;

	private const int SCORE_DISPLAY_EVENT_CAPACITY = 32;

	private static readonly int SCORE_REDUCE_HASH = Animator.StringToHash("reduce");

	private static readonly int SCORE_ADD_STATE_HASH = Animator.StringToHash("Base Layer.Add");

	private static readonly int SCORE_REDUCE_STATE_HASH = Animator.StringToHash("Base Layer.Reduce");

	private static readonly int SCORE_IDLE_STATE_HASH = Animator.StringToHash("Base Layer.Idle");

	private int m_maxWave;

	private int m_curWave;

	private int m_totalMarkCount;

	private int m_displayedScore;

	private int m_nextScoreDisplayEventId;

	private int m_settleScore;

	private Action m_onClose;

	private List<CellCountCloudParams> m_markList;

	private List<CellCountCloud> m_markCells;

	private List<CellCountCloud> m_recycledMarkCells;

	private List<CellCountCloudFly> m_scoreFlyCells;

	private Queue<ScoreDisplayEvent> m_scoreDisplayEvents;

	private Dictionary<int, byte> m_readyScoreDisplayEvents;

	private bool m_isSettling;

	private Action m_onSettleAnimationComplete;

	private float m_finishAnimationTimer;

	private bool m_isSettleAnimationPlaying;

	private float m_failEffectTimer;

	private float m_failEffectDuration;

	private float m_cellDuration;

	private float m_sliderTimer;

	private float m_sliderDuration;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listMark = bind.GetComponent<LList>("list_mark");
		m_fxFlight = bind.GetComponent<RectTransform>("fx_flight");
		m_rectFlightRoot = bind.GetComponent<RectTransform>("rect_flight_root");
		m_imgScore = bind.GetComponent<RectTransform>("img_score");
		m_animFinish = bind.GetComponent<Animation>("anim_finish");
		m_animCombo = bind.GetComponent<Animation>("anim_combo");
		m_animScore = bind.GetComponent<Animation>("anim_score");
		m_animSlider = bind.GetComponent<Animation>("anim_Slider");
		m_txtScoreSingle = bind.GetComponent<ComboSingleTextController>("txt_score_single");
		m_txtSettleScore = bind.GetComponent<ComboTextController>("txt_settleScore");
		m_txtScore = bind.GetComponent<ComboSingleTextController>("txt_score");
		m_rectMarkParent = bind.GetComponent<RectTransform>("rect_mark_parent");
		m_txtScoreOneDeduct = bind.GetComponent<ComboSingleTextController>("txt_score_one_deduct");
		m_txtScoreTenDeduct = bind.GetComponent<ComboSingleTextController>("txt_score_ten_deduct");
		m_animScoreNew = bind.GetComponent<Animator>("anim_score_new");
		m_sliderBar = new LSliderBinderWrapFloat("slider_bar", bind);
		m_txtWave = new LTextMeshProUGUIBinderWrap<string>("txt_wave", bind);
		m_txtWaveFollow = new LTextMeshProUGUIBinderWrap<string>("txt_wave_follow", bind);
		m_goFailEffect = new GameObjectBinderWrapBool("go_fail_effect", bind);
		m_goGameover = new GameObjectBinderWrapBool("go_gameover", bind);
		m_goSettle = new GameObjectBinderWrapBool("go_settle", bind);
		m_goBar = new GameObjectBinderWrapBool("go_bar", bind);
		m_btnExit = new LButtonBinderWrap<UnityAction>("btn_exit", bind);
		m_goExit = new GameObjectBinderWrapBool("go_exit", bind);
		m_goTips = new GameObjectBinderWrapBool("go_tips", bind);
	}

	public override void Created()
	{
		m_markList = new List<CellCountCloudParams>();
		m_markCells = new List<CellCountCloud>();
		m_recycledMarkCells = new List<CellCountCloud>();
		m_scoreFlyCells = new List<CellCountCloudFly>(4);
		m_scoreDisplayEvents = new Queue<ScoreDisplayEvent>(32);
		m_readyScoreDisplayEvents = new Dictionary<int, byte>(32);
		m_failEffectDuration = bind.GetBindFloatValue("fail_effect_duration");
		m_cellDuration = bind.GetBindFloatValue("cell_duration");
		m_txtScore.InitNumber(0);
		m_txtScoreSingle.InitNumber(0);
		m_txtScoreTenDeduct.InitNumber(0);
		m_txtScoreOneDeduct.InitNumber(0);
		ResetScoreDisplayEvents();
		m_txtSettleScore.Init();
		if ((bool)m_fxFlight)
		{
			m_fxFlight.SetActive(_active: false);
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is PageCountCloudOptions pageCountCloudOptions)
		{
			pageCountCloudOptions.InitPageCountCloud(this);
			if ((bool)inputActionBinding)
			{
				inputActionBinding.RefreshActiveControlObjects();
			}
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			ShortcutGuidePcManager.ShowSingleShortcut(205, isAdd: false, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(211, isAdd: true, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(212, isAdd: true, isGray: false);
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(OnTopBarClick);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarMainBtnFunc(OnTopBarClick);
		PlayAnimationQuene(m_animSlider, "anim_countcloud_slider_open", "anim_countcloud_slider_loop");
		m_btnExit.Add = RequestClose;
		SetPageShortCutGuideBlockRaycast(isBlockRaycast: false);
	}

	public override void OnClose()
	{
		ReleaseScoreFlyCells();
		ResetScoreDisplayEvents();
		RecycleMarkCells();
		m_markList.Clear();
		m_onClose = null;
		m_isSettling = false;
		m_sliderTimer = 0f;
		m_goGameover.Value = false;
		m_goSettle.Value = false;
		m_goFailEffect.Value = false;
		m_failEffectTimer = 0f;
		m_onSettleAnimationComplete = null;
		m_finishAnimationTimer = 0f;
		m_isSettleAnimationPlaying = false;
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		ShortcutGuidePcManager.ShowSingleShortcut(211, isAdd: false, isGray: false);
		ShortcutGuidePcManager.ShowSingleShortcut(212, isAdd: false, isGray: false);
		SetPageShortCutGuideBlockRaycast(isBlockRaycast: true);
		base.OnClose();
	}

	public void OnUpdate(float time)
	{
		UpdateMarkPositions();
		UpdateCellTimers(time);
		UpdateScoreFlyCells(time);
		UpdateFinishAnimationTimer(time);
		UpdateFailEffect(time);
	}

	public void OnEsc()
	{
		RequestClose();
	}

	private void OnTopBarClick()
	{
		RequestClose();
	}

	private void RequestClose()
	{
		m_onClose?.Invoke();
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		ShortcutGuidePcManager.ShowSingleShortcut(211, InputManager.IsEnableGamePad, isGray: false);
		ShortcutGuidePcManager.ShowSingleShortcut(212, InputManager.IsEnableGamePad, isGray: false);
	}

	private bool EntityInvalid(int entityId, CountCloudClick state, out Vector2 markScreenPosition)
	{
		markScreenPosition = default;
		for (int i = 0; i < m_markList.Count; i++)
		{
			if (m_markList.get_Item(i).entityId == entityId)
			{
				return true;
			}
		}
		Vector3 entityHitPoint = GetEntityHitPoint(entityId);
		if (entityHitPoint == Vector3.zero)
		{
			return true;
		}
		Vector3 vector = CameraManager.mainCamera.WorldToScreenPoint(entityHitPoint);
		if (state != CountCloudClick.Settle)
		{
			vector = ClampMarkScreenPosition(vector);
		}
		markScreenPosition = vector;
		RectTransform rectTransform = (m_listMark ? (m_listMark.transform as RectTransform) : null);
		if (!rectTransform)
		{
			return true;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, vector, CameraManager.uiCamera, out var localPoint);
		CellCountCloudParams cellCountCloudParams = new CellCountCloudParams
		{
			entityId = entityId,
			state = state,
			localPosition = localPoint,
			timer = ((state == CountCloudClick.Settle) ? (-1f) : m_cellDuration)
		};
		if (!CreateMarkCell(cellCountCloudParams))
		{
			return true;
		}
		m_markList.Add(cellCountCloudParams);
		return false;
	}

	void ICountCloud.Start(int maxWave, float totalDuration, Action onClose, Action onRestart)
	{
		m_maxWave = maxWave;
		m_curWave = 0;
		m_totalMarkCount = 0;
		ResetScoreDisplayEvents();
		m_isSettling = false;
		m_onClose = onClose;
		RecycleMarkCells();
		m_markList.Clear();
		m_goBar.Value = true;
		m_goTips.Value = !InputManager.IsEnableGamePad;
		m_goExit.Value = false;
		StartSliderProgress(totalDuration);
		RefreshWaveUI();
		RefreshScoreUI(m_totalMarkCount);
	}

	void ICountCloud.SetWave(int wave)
	{
		m_curWave = wave;
		RefreshWaveUI();
	}

	void ICountCloud.SetTravelElapsedDuration(float elapsedDuration)
	{
		if (m_isSettling)
		{
			return;
		}
		if (m_sliderDuration <= 0f)
		{
			m_sliderTimer = 0f;
			m_sliderBar.Value = 1f;
			return;
		}
		if (!m_goExit.Value && elapsedDuration > 0f)
		{
			m_goExit.Value = true;
		}
		m_sliderTimer = Mathf.Clamp(elapsedDuration, 0f, m_sliderDuration);
		m_sliderBar.Value = m_sliderTimer / m_sliderDuration;
	}

	void ICountCloud.ExecMark(int entityId, bool success)
	{
		if (m_isSettling)
		{
			return;
		}
		if (success)
		{
			m_totalMarkCount++;
		}
		else
		{
			m_totalMarkCount = Mathf.Max(0, m_totalMarkCount - 1);
		}
		int num = EnqueueScoreDisplayEvent(success);
		if (EntityInvalid(entityId, (!success) ? CountCloudClick.Fail : CountCloudClick.Success, out var markScreenPosition))
		{
			MarkScoreDisplayEventReady(num);
		}
		else if (success)
		{
			if (!PlayScoreFly(markScreenPosition, num))
			{
				MarkScoreDisplayEventReady(num);
			}
			m_goFailEffect.Value = false;
			m_failEffectTimer = 0f;
			AudioManager.Play("Play_SFX_System_CountGame_Correct");
		}
		else
		{
			MarkScoreDisplayEventReady(num);
			m_goFailEffect.Value = true;
			m_failEffectTimer = m_failEffectDuration;
			AudioManager.Play("Play_SFX_System_CountGame_Wrong");
		}
	}

	void ICountCloud.ClearMark()
	{
		RecycleMarkCells();
		m_markList.Clear();
	}

	void ICountCloud.StartSettle(Action onComplete)
	{
		m_goBar.Value = false;
		m_goTips.Value = false;
		m_goExit.Value = false;
		m_isSettling = true;
		RefreshScoreUI(m_totalMarkCount);
		ReleaseScoreFlyCells();
		ResetScoreDisplayEvents();
		m_isSettleAnimationPlaying = true;
		m_goGameover.Value = true;
		m_settleScore = 0;
		m_sliderTimer = 0f;
		m_onSettleAnimationComplete = onComplete;
		if ((bool)m_animFinish)
		{
			m_finishAnimationTimer = m_animFinish.get_Item("anim_countcloud_finish_show")?.length ?? 0f;
		}
		AudioManager.Play("Play_SFX_System_CountGame_Finish");
		((ICountCloud)this).ClearMark();
	}

	private async UniTask PlayComboAnim()
	{
		await UniTask.WaitForSeconds(m_animCombo.get_Item("anim_countcloud_count_in")?.length ?? 1f);
		PlayAnimation(m_animCombo, "anim_countcloud_count_loop");
	}

	void ICountCloud.ExecSettleMark(int entityId)
	{
		if (!EntityInvalid(entityId, CountCloudClick.Settle, out var _))
		{
			AudioManager.Play("Play_SFX_System_CountGame_Count");
			m_settleScore++;
			RefreshSettleScoreUI(m_settleScore);
		}
	}

	void ICountCloud.FinishSettle()
	{
		m_goSettle.Value = false;
		m_goFailEffect.Value = false;
		m_failEffectTimer = 0f;
		m_onSettleAnimationComplete = null;
		m_finishAnimationTimer = 0f;
		m_isSettling = false;
		m_sliderTimer = 0f;
		((ICountCloud)this).ClearMark();
	}

	void ICountCloud.Reset()
	{
		ReleaseScoreFlyCells();
		ResetScoreDisplayEvents();
		m_maxWave = 0;
		m_curWave = 0;
		m_totalMarkCount = 0;
		m_settleScore = 0;
		m_onClose = null;
		RecycleMarkCells();
		m_markList.Clear();
		m_isSettling = false;
		m_failEffectTimer = 0f;
		m_sliderTimer = 0f;
		m_onSettleAnimationComplete = null;
		m_finishAnimationTimer = 0f;
		m_goGameover.Value = false;
		m_goSettle.Value = false;
		m_goFailEffect.Value = false;
		m_goBar.Value = true;
		m_goTips.Value = !InputManager.IsEnableGamePad;
		m_goExit.Value = false;
		m_sliderBar.Value = 0f;
		RefreshWaveUI();
		RefreshScoreUI(m_totalMarkCount);
	}

	private int EnqueueScoreDisplayEvent(bool success)
	{
		int num = ++m_nextScoreDisplayEventId;
		m_scoreDisplayEvents.Enqueue(new ScoreDisplayEvent
		{
			eventId = num,
			score = m_totalMarkCount,
			effect = ((!success) ? ScoreDisplayEffect.Reduce : ScoreDisplayEffect.Add)
		});
		return num;
	}

	private void MarkScoreDisplayEventReady(int eventId)
	{
		m_readyScoreDisplayEvents.set_Item(eventId, (byte)0);
	}

	private void TryApplyNextScoreDisplayEvent()
	{
		if (m_scoreDisplayEvents.Count != 0)
		{
			ScoreDisplayEvent scoreDisplayEvent = m_scoreDisplayEvents.Peek();
			if (m_readyScoreDisplayEvents.Remove(scoreDisplayEvent.eventId))
			{
				m_scoreDisplayEvents.Dequeue();
				PlayScoreAnimation(scoreDisplayEvent.effect);
				RefreshScoreUI(scoreDisplayEvent.score, playAnimation: true, scoreDisplayEvent.effect);
			}
		}
	}

	private void ResetScoreDisplayEvents()
	{
		m_scoreDisplayEvents.Clear();
		m_readyScoreDisplayEvents.Clear();
		m_nextScoreDisplayEventId = 0;
		ResetScoreAnimation();
		RefreshScoreUI(m_displayedScore);
	}

	private void PlayScoreAnimation(ScoreDisplayEffect effect)
	{
		StopLegacyScoreAnimation();
		if ((bool)m_animScoreNew)
		{
			bool flag = effect == ScoreDisplayEffect.Reduce;
			m_animScoreNew.enabled = true;
			m_animScoreNew.SetBool(SCORE_REDUCE_HASH, flag);
			if (m_animScoreNew.gameObject.activeInHierarchy)
			{
				m_animScoreNew.Play(flag ? SCORE_REDUCE_STATE_HASH : SCORE_ADD_STATE_HASH, 0, 0f);
				m_animScoreNew.Update(0f);
			}
		}
	}

	private void ResetScoreAnimation()
	{
		if ((bool)m_animScoreNew)
		{
			m_animScoreNew.enabled = true;
			m_animScoreNew.SetBool(SCORE_REDUCE_HASH, value: false);
			if (m_animScoreNew.gameObject.activeInHierarchy)
			{
				m_animScoreNew.Play(SCORE_IDLE_STATE_HASH, 0, 0f);
				m_animScoreNew.Update(0f);
			}
			m_animScoreNew.enabled = false;
		}
		StopLegacyScoreAnimation();
	}

	private void StopLegacyScoreAnimation()
	{
		if ((bool)m_animScore)
		{
			m_animScore.Stop();
			if ((bool)m_animScore.clip)
			{
				m_animScore.clip.SampleAnimation(m_animScore.gameObject, m_animScore.clip.length);
			}
		}
	}

	private bool PlayScoreFly(Vector2 screenPosition, int scoreDisplayEventId)
	{
		if (!m_fxFlight || !m_rectFlightRoot || !m_imgScore)
		{
			return false;
		}
		CellCountCloudFly cellCountCloudFly = null;
		foreach (CellCountCloudFly scoreFlyCell in m_scoreFlyCells)
		{
			if (scoreFlyCell != null && !scoreFlyCell.IsPlaying)
			{
				cellCountCloudFly = scoreFlyCell;
				break;
			}
		}
		if (cellCountCloudFly == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_fxFlight.gameObject, m_rectFlightRoot, worldPositionStays: false);
			cellCountCloudFly = UIEntityRegistry.CreateAndAddEntity<CellCountCloudFly, GameObject>(gameObject, this);
			if (cellCountCloudFly == null)
			{
				UnityEngine.Object.Destroy(gameObject);
				return false;
			}
			m_scoreFlyCells.Add(cellCountCloudFly);
		}
		return cellCountCloudFly.Play(screenPosition, m_rectFlightRoot, m_imgScore, CameraManager.uiCamera, scoreDisplayEventId);
	}

	private void UpdateScoreFlyCells(float deltaTime)
	{
		foreach (CellCountCloudFly scoreFlyCell in m_scoreFlyCells)
		{
			if (scoreFlyCell != null && scoreFlyCell.IsPlaying)
			{
				scoreFlyCell.UpdateFly(deltaTime);
				if (scoreFlyCell.ImpactPlaying && !scoreFlyCell.IsAnimationDone)
				{
					MarkScoreDisplayEventReady(scoreFlyCell.ScoreDisplayEventId);
					scoreFlyCell.IsAnimationDone = true;
				}
			}
		}
		TryApplyNextScoreDisplayEvent();
	}

	private void ReleaseScoreFlyCells()
	{
		if (m_scoreFlyCells == null)
		{
			return;
		}
		foreach (CellCountCloudFly scoreFlyCell in m_scoreFlyCells)
		{
			if (scoreFlyCell != null)
			{
				GameObject gameObject = scoreFlyCell.gameObject;
				UIEntityRegistry.ReleaseAndRemoveEntity(scoreFlyCell);
				if ((bool)gameObject)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
			}
		}
		m_scoreFlyCells.Clear();
	}

	private bool CreateMarkCell(CellCountCloudParams param)
	{
		if (!m_listMark || !m_listMark.prefab)
		{
			MJLog.LogError("【数羊】UI-标记列表或Cell预制体不存在", ELogModule.Playable);
			return false;
		}
		CellCountCloud cellCountCloud = null;
		while (m_recycledMarkCells.Count > 0 && cellCountCloud == null)
		{
			int index = m_recycledMarkCells.Count - 1;
			cellCountCloud = m_recycledMarkCells.get_Item(index);
			m_recycledMarkCells.RemoveAt(index);
			if (cellCountCloud?.gameObject == null)
			{
				cellCountCloud = null;
			}
		}
		if (cellCountCloud == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_listMark.prefab, m_listMark.transform, worldPositionStays: false);
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
			cellCountCloud = UIEntityRegistry.CreateAndAddEntity<CellCountCloud, GameObject>(gameObject, this);
			if (cellCountCloud == null)
			{
				UnityEngine.Object.Destroy(gameObject);
				return false;
			}
		}
		else if (!cellCountCloud.gameObject.activeSelf)
		{
			cellCountCloud.gameObject.SetActive(value: true);
		}
		cellCountCloud.SetState(param.entityId, param.state);
		cellCountCloud.UpdatePosition(param.localPosition);
		cellCountCloud.gameObject.transform.SetAsFirstSibling();
		m_markCells.Add(cellCountCloud);
		return true;
	}

	private void RecycleMarkCells()
	{
		for (int num = m_markCells.Count - 1; num >= 0; num--)
		{
			RecycleMarkCellAt(num);
		}
	}

	private void RecycleMarkCellAt(int index)
	{
		if (index >= 0 && index < m_markCells.Count)
		{
			CellCountCloud cellCountCloud = m_markCells.get_Item(index);
			m_markCells.RemoveAt(index);
			if (cellCountCloud != null)
			{
				cellCountCloud.SetClose();
				m_recycledMarkCells.Add(cellCountCloud);
			}
		}
	}

	private void UpdateCellTimers(float time)
	{
		for (int num = m_markList.Count - 1; num >= 0; num--)
		{
			CellCountCloudParams value = m_markList.get_Item(num);
			if (!(value.timer <= 0f) && value.state != CountCloudClick.Settle)
			{
				value.timer -= time;
				if (value.timer <= 0f)
				{
					value.timer = 0f;
					m_markList.RemoveAt(num);
					RecycleMarkCellAt(num);
				}
				else
				{
					m_markList.set_Item(num, value);
				}
			}
		}
	}

	private void UpdateMarkPositions()
	{
		if (m_markCells == null || m_markCells.Count == 0)
		{
			return;
		}
		Camera mainCamera = CameraManager.mainCamera;
		RectTransform rectTransform = (m_listMark ? (m_listMark.transform as RectTransform) : null);
		if (!mainCamera || !rectTransform)
		{
			return;
		}
		for (int i = 0; i < m_markCells.Count; i++)
		{
			CellCountCloud cellCountCloud = m_markCells.get_Item(i);
			GameObject gameObject = cellCountCloud?.gameObject;
			if (!gameObject)
			{
				m_markCells.RemoveAt(i);
				if (i < m_markList.Count)
				{
					m_markList.RemoveAt(i);
				}
				i--;
				continue;
			}
			Vector3 entityHitPoint = GetEntityHitPoint(cellCountCloud.EntityId);
			if (entityHitPoint == Vector3.zero)
			{
				gameObject.SetActive(value: false);
				continue;
			}
			Vector3 vector = mainCamera.WorldToScreenPoint(entityHitPoint);
			if (IsOutOfScreen(vector, 55f))
			{
				gameObject.SetActive(value: false);
				continue;
			}
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
			if (cellCountCloud.State != CountCloudClick.Settle)
			{
				vector = ClampMarkScreenPosition(vector);
			}
			RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, vector, CameraManager.uiCamera, out var localPoint);
			cellCountCloud.UpdatePosition(localPoint);
		}
	}

	private Vector3 GetEntityHitPoint(int entityId)
	{
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity == null || !entity.IsValid())
		{
			return Vector3.zero;
		}
		IModel model = entity.GetEntity<AliveEntity>()?.model;
		if (model == null || !model.IsValid())
		{
			return entity.entity.transform?.position ?? Vector3.zero;
		}
		Transform transform = model.GetTransform("HitPoint");
		if ((bool)transform)
		{
			return transform.position;
		}
		return Vector3.zero;
	}

	private bool IsOutOfScreen(Vector3 screenPos, float tolerance)
	{
		if (!(screenPos.z < 0f) && !(screenPos.x < 0f - tolerance) && !(screenPos.x > (float)Screen.width + tolerance) && !(screenPos.y < 0f - tolerance))
		{
			return screenPos.y > (float)Screen.height + tolerance;
		}
		return true;
	}

	private Vector3 ClampMarkScreenPosition(Vector3 screenPos)
	{
		screenPos.x = ClampScreenAxis(screenPos.x, Screen.width);
		screenPos.y = ClampScreenAxis(screenPos.y, Screen.height);
		return screenPos;
	}

	private float ClampScreenAxis(float value, float size)
	{
		float num = 110f;
		if (size <= num)
		{
			return size * 0.5f;
		}
		return Mathf.Clamp(value, 55f, size - 55f);
	}

	private void RefreshWaveUI()
	{
		m_txtWave.Value = m_curWave.ToString();
		m_txtWaveFollow.Value = TDWordsTable.Get("puzzle_countsheep_slider_text2", m_maxWave);
	}

	private void RefreshScoreUI(int markScore, bool playAnimation = false, ScoreDisplayEffect effect = ScoreDisplayEffect.Add)
	{
		int number = markScore / 10;
		int number2 = markScore % 10;
		int previousNumber = m_displayedScore / 10;
		int previousNumber2 = m_displayedScore % 10;
		bool playAnimation2 = playAnimation;
		bool playAnimation3 = playAnimation && effect == ScoreDisplayEffect.Reduce;
		RefreshScoreNumber(m_txtScore, previousNumber, number, playAnimation2);
		RefreshScoreNumber(m_txtScoreSingle, previousNumber2, number2, playAnimation2);
		RefreshScoreNumber(m_txtScoreTenDeduct, previousNumber, number, playAnimation3);
		RefreshScoreNumber(m_txtScoreOneDeduct, previousNumber2, number2, playAnimation3);
		m_displayedScore = markScore;
	}

	private static void RefreshScoreNumber(ComboSingleTextController controller, int previousNumber, int number, bool playAnimation)
	{
		controller.SetNumberImmediately(playAnimation ? previousNumber : number);
		if (playAnimation)
		{
			controller.SetNumber(number);
		}
	}

	private void RefreshSettleScoreUI(int settleScore)
	{
		m_txtSettleScore.SetNumber(settleScore);
	}

	private void StartSliderProgress(float totalDuration)
	{
		m_sliderTimer = 0f;
		m_sliderDuration = totalDuration;
		m_sliderBar.Value = ((totalDuration > 0f) ? 0f : 1f);
	}

	private void PlayAnimation(Animation animation, string animationName)
	{
		if ((bool)animation)
		{
			animation.Stop();
			animation.Play(animationName);
		}
	}

	private void PlayAnimationQuene(Animation animation, string animationName, string loopAnimationName)
	{
		if ((bool)animation)
		{
			animation.Stop();
			animation.Play(animationName);
			animation.PlayQueued(loopAnimationName, QueueMode.CompleteOthers, PlayMode.StopSameLayer);
		}
	}

	private void SetPageShortCutGuideBlockRaycast(bool isBlockRaycast)
	{
		Page page = UIManager.GetPage("pageShortcutGuidePc");
		if (page != null)
		{
			CanvasGroup component = page.gameObject.GetComponent<CanvasGroup>();
			if (!(component == null))
			{
				component.blocksRaycasts = isBlockRaycast;
			}
		}
	}

	private void UpdateFailEffect(float time)
	{
		if (!(m_failEffectTimer <= 0f))
		{
			m_failEffectTimer -= time;
			if (m_failEffectTimer <= 0f)
			{
				m_failEffectTimer = 0f;
				m_goFailEffect.Value = false;
			}
		}
	}

	private void UpdateFinishAnimationTimer(float time)
	{
		if (m_isSettleAnimationPlaying)
		{
			m_finishAnimationTimer -= time;
			if (m_finishAnimationTimer < 0f)
			{
				m_isSettleAnimationPlaying = false;
				PlayAnimation(m_animScore, "anim_countcloud_score_check");
				m_finishAnimationTimer = 0f;
				m_goSettle.Value = true;
				PlayComboAnim().Forget();
				RefreshSettleScoreUI(0);
				m_onSettleAnimationComplete?.Invoke();
				m_onSettleAnimationComplete = null;
			}
		}
	}
}
