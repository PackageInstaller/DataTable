using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Graph.Blueprint;
using Azur.Gameplay.Table;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.Utility;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Azur.Gameplay.UI;

[CSPage("pageKiboLinkGame")]
public class PageKiboLinkGame : Page, IUpdateSystem, IEscSystem, IUISystem, ITopBarRefreshable
{
	protected const string HINT_BUTTON = "hintButton";

	protected const string PAUSE_BUTTON = "pauseButton";

	protected const string PAUSE_PANEL_ACTIVE = "pausePanelActive";

	protected const string VICTORY_PANEL_ACTIVE = "victoryPanelActive";

	protected const string FAILED_PANEL_ACTIVE = "failedPanelActive";

	protected const string RESET_BUTTON = "resetButton";

	protected const string PRE_START_ACTIVE = "preStartActive";

	protected const string MAIN_BOARD_INTERACTABLE = "mainBoardInteractable";

	protected const string RESET_BUTTON_ON_DOWN = "resetButtonOnDown";

	protected const string RESET_BUTTON_ON_UP = "resetButtonOnUp";

	protected const string MAIN_BOARD_BLOCK_RAYCASTS = "mainBoardBlockRaycasts";

	protected LButtonBinderWrap<UnityAction> m_hintButton;

	protected LButtonBinderWrap<UnityAction> m_pauseButton;

	protected GameObjectBinderWrapBool m_pausePanelActive;

	protected GameObjectBinderWrapBool m_victoryPanelActive;

	protected GameObjectBinderWrapBool m_failedPanelActive;

	protected LButtonBinderWrap<UnityAction> m_resetButton;

	protected GameObjectBinderWrapBool m_preStartActive;

	protected CanvasGroupBinderWrapBool m_mainBoardInteractable;

	protected LButtonBinderWrap<UnityAction> m_resetButtonOnDown;

	protected LButtonBinderWrap<UnityAction> m_resetButtonOnUp;

	protected CanvasGroupBinderWrapBool m_mainBoardBlockRaycasts;

	protected const string LAYOUT_BOARD = "layoutBoard";

	protected const string CELL_LIST = "cellList";

	protected const string PATH_LINE_RENDERER = "pathLineRenderer";

	protected const string KIBO_STATIC_CONFIG = "kiboStaticConfig";

	protected const string ITEM_REMAIN_TEXT_CONTROLLER = "itemRemainTextController";

	protected const string TIME_TEXT_MILE_SECOND_ONE = "timeTextMileSecondOne";

	protected const string TIME_TEXT_MILE_SECOND_TEN = "timeTextMileSecondTen";

	protected const string TIME_TEXT_SECOND_ONE = "timeTextSecondOne";

	protected const string TIME_TEXT_SECOND_TEN = "timeTextSecondTen";

	protected const string TIME_TEXT_MINUTE_ONE = "timeTextMinuteOne";

	protected const string TIME_TEXT_MINUTE_TEN = "timeTextMinuteTen";

	protected const string COUNTDOWN_CONTROLLER = "countdownController";

	protected const string TIMER_ANIMATOR = "timerAnimator";

	protected const string RUNTIME_PENDING_CELL_CANVAS = "RuntimePendingCellCanvas";

	protected const string PLACE_HOLDER1 = "PlaceHolder1";

	protected const string PLACE_HOLDER2 = "PlaceHolder2";

	protected const string PATH_LINE_SHADOW = "pathLineShadow";

	protected const string LINE_RECT_TRANSFORM = "lineRectTransform";

	protected LSafeLayout m_layoutBoard;

	protected LList m_cellList;

	protected LineRenderer m_pathLineRenderer;

	protected KiboLinkStaticConfig m_kiboStaticConfig;

	protected ComboTextController m_itemRemainTextController;

	protected ComboSingleTextController m_timeTextMileSecondOne;

	protected ComboSingleTextController m_timeTextMileSecondTen;

	protected ComboSingleTextController m_timeTextSecondOne;

	protected ComboSingleTextController m_timeTextSecondTen;

	protected ComboSingleTextController m_timeTextMinuteOne;

	protected ComboSingleTextController m_timeTextMinuteTen;

	protected StartCountdownController m_countdownController;

	protected Animator m_timerAnimator;

	protected Canvas m_runtimePendingCellCanvas;

	protected RectTransform m_placeHolder1;

	protected RectTransform m_placeHolder2;

	protected LineRenderer m_pathLineShadow;

	protected RectTransform m_lineRectTransform;

	private static readonly int HurryUpHash = Animator.StringToHash("HurryUp");

	private KiboLinkMiniGameController m_GameController;

	private KiboLinkMiniGameConfig m_CurrentGameConfig;

	private Dictionary<EKiboLinkCardType, Sprite> m_CardSprites;

	private Dictionary<EKiboLinkCardType, Vector2> m_CardSpritesOffset;

	private TableComponent<CellKiboLinkCard> m_TabCompCells;

	private Vector2 m_BasePosition = Vector2.zero;

	private Vector2 m_CardSpacing = new Vector2(0f, 0f);

	private RectTransform m_GridRect;

	private Vector2 m_OriginGridRectSize;

	private const int MAX_BOARD_WIDTH = 10;

	private const int MAX_BOARD_HEIGHT = 8;

	private Dictionary<Vector2Int, CellKiboLinkCard> m_CardItems;

	private float m_PathLineDuration = 0.3f;

	private float m_PathLineRemainingTime;

	private bool m_IsInHurry;

	private float m_RestartDelayTime;

	private bool m_IsRestartPending;

	private bool m_IsRestartButtonPressed;

	private string m_AutoRefreshWordsKey = "**No solution, auto shuffled**";

	private bool m_GameResultReported;

	private Action<bool, float> m_GameResultAction;

	private Action m_PageClosedAction;

	private CardData m_PendingCard1;

	private CardData m_PendingCard2;

	private MaterialPropertyBlock m_Mbp;

	private EKiboLinkGameState _originState;

	public override void BindComponent()
	{
		base.BindComponent();
		m_layoutBoard = bind.GetComponent<LSafeLayout>("layoutBoard");
		m_cellList = bind.GetComponent<LList>("cellList");
		m_pathLineRenderer = bind.GetComponent<LineRenderer>("pathLineRenderer");
		m_kiboStaticConfig = bind.GetComponent<KiboLinkStaticConfig>("kiboStaticConfig");
		m_itemRemainTextController = bind.GetComponent<ComboTextController>("itemRemainTextController");
		m_timeTextMileSecondOne = bind.GetComponent<ComboSingleTextController>("timeTextMileSecondOne");
		m_timeTextMileSecondTen = bind.GetComponent<ComboSingleTextController>("timeTextMileSecondTen");
		m_timeTextSecondOne = bind.GetComponent<ComboSingleTextController>("timeTextSecondOne");
		m_timeTextSecondTen = bind.GetComponent<ComboSingleTextController>("timeTextSecondTen");
		m_timeTextMinuteOne = bind.GetComponent<ComboSingleTextController>("timeTextMinuteOne");
		m_timeTextMinuteTen = bind.GetComponent<ComboSingleTextController>("timeTextMinuteTen");
		m_countdownController = bind.GetComponent<StartCountdownController>("countdownController");
		m_timerAnimator = bind.GetComponent<Animator>("timerAnimator");
		m_runtimePendingCellCanvas = bind.GetComponent<Canvas>("RuntimePendingCellCanvas");
		m_placeHolder1 = bind.GetComponent<RectTransform>("PlaceHolder1");
		m_placeHolder2 = bind.GetComponent<RectTransform>("PlaceHolder2");
		m_pathLineShadow = bind.GetComponent<LineRenderer>("pathLineShadow");
		m_lineRectTransform = bind.GetComponent<RectTransform>("lineRectTransform");
		m_hintButton = new LButtonBinderWrap<UnityAction>("hintButton", bind);
		m_pauseButton = new LButtonBinderWrap<UnityAction>("pauseButton", bind);
		m_pausePanelActive = new GameObjectBinderWrapBool("pausePanelActive", bind);
		m_victoryPanelActive = new GameObjectBinderWrapBool("victoryPanelActive", bind);
		m_failedPanelActive = new GameObjectBinderWrapBool("failedPanelActive", bind);
		m_resetButton = new LButtonBinderWrap<UnityAction>("resetButton", bind);
		m_preStartActive = new GameObjectBinderWrapBool("preStartActive", bind);
		m_mainBoardInteractable = new CanvasGroupBinderWrapBool("mainBoardInteractable", bind);
		m_resetButtonOnDown = new LButtonBinderWrap<UnityAction>("resetButtonOnDown", bind);
		m_resetButtonOnUp = new LButtonBinderWrap<UnityAction>("resetButtonOnUp", bind);
		m_mainBoardBlockRaycasts = new CanvasGroupBinderWrapBool("mainBoardBlockRaycasts", bind);
	}

	public override void Created()
	{
		m_GameController = new KiboLinkMiniGameController();
		m_TabCompCells = AddComponent<TableComponent<CellKiboLinkCard>>();
		m_CardItems = new Dictionary<Vector2Int, CellKiboLinkCard>();
		m_GridRect = m_cellList.GetComponent<RectTransform>();
		m_OriginGridRectSize = m_GridRect.sizeDelta;
		LoadCardSprites();
		m_Mbp = new MaterialPropertyBlock();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		canvas.overrideSorting = false;
		m_GameResultReported = false;
		m_GameResultAction = null;
		m_PageClosedAction = null;
		if (options is PageKiboLinkGameUIOptions pageKiboLinkGameUIOptions)
		{
			m_GameResultAction = pageKiboLinkGameUIOptions.gameResultAction;
			m_PageClosedAction = pageKiboLinkGameUIOptions.pageClosedAction;
			if (pageKiboLinkGameUIOptions.gameConfig != null)
			{
				m_CurrentGameConfig = pageKiboLinkGameUIOptions.gameConfig;
				m_AutoRefreshWordsKey = pageKiboLinkGameUIOptions.autoRefreshWordsKey;
			}
			else
			{
				m_CurrentGameConfig = KiboLinkMiniGameConfig.Default;
			}
		}
		else
		{
			m_CurrentGameConfig = KiboLinkMiniGameConfig.Default;
		}
		int boardActiveCount = m_CurrentGameConfig.GetBoardActiveCount();
		m_itemRemainTextController.Init(boardActiveCount);
		m_timeTextMinuteTen.InitNumber(0);
		m_timeTextMinuteOne.InitNumber(0);
		m_timeTextSecondTen.InitNumber(0);
		m_timeTextSecondOne.InitNumber(0);
		m_timeTextMileSecondTen.InitNumber(0);
		m_timeTextMileSecondOne.InitNumber(0);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		InitGame();
		LoadLevel();
		PreStartGame();
	}

	public override void OnClose()
	{
		m_PageClosedAction?.Invoke();
		m_GameResultAction = null;
		m_PageClosedAction = null;
		Cleanup();
		base.OnClose();
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_GameController == null)
		{
			return;
		}
		m_GameController.OnUpdate(deltaTime);
		UpdatePathLineAnimation(deltaTime);
		m_pathLineRenderer.AZGetPropertyBlock("UiEffect", m_Mbp);
		if (m_GameController.CurrentState == EKiboLinkGameState.PreStart && m_preStartActive.Value)
		{
			m_countdownController.UpdateCountdown(deltaTime);
		}
		if (m_IsRestartPending)
		{
			m_RestartDelayTime -= deltaTime;
			if (m_RestartDelayTime <= 0f)
			{
				m_IsRestartPending = false;
				m_RestartDelayTime = 0f;
				RestartGame();
			}
		}
	}

	public override void Destroy()
	{
		Cleanup();
		base.Destroy();
	}

	private void InitializeUI()
	{
		m_pausePanelActive.Value = false;
		m_victoryPanelActive.Value = false;
		m_failedPanelActive.Value = false;
		m_IsInHurry = false;
		int number = 0;
		if (m_CurrentGameConfig != null)
		{
			number = m_CurrentGameConfig.GetBoardActiveCount();
		}
		m_itemRemainTextController.Init(number);
		m_layoutBoard.CustomNotchFit = (ResolutionUtility.CheckSuperWidthScreen() ? (-20) : 0);
		SetTimerAnim();
	}

	private void RegisterGameEvents()
	{
		if (m_GameController != null)
		{
			m_GameController.OnCardSelected += HandleCardSelected;
			m_GameController.OnCardsMatched += HandleCardsMatched;
			m_GameController.OnCardsMatchFailed += HandleCardsMatchFailed;
			m_GameController.OnGameStarted += HandleGameStarted;
			m_GameController.OnGamePaused += HandleGamePaused;
			m_GameController.OnGameResumed += HandleGameResumed;
			m_GameController.OnGameVictory += HandleGameVictory;
			m_GameController.OnGameFailed += HandleGameFailed;
			m_GameController.OnTimeChanged += HandleTimeChanged;
			m_GameController.OnHintShown += HandleHintShown;
			m_GameController.OnShuffleCards += HandleCardsShuffled;
		}
	}

	private void UnRegisterGameEvents()
	{
		m_GameController.OnCardSelected -= HandleCardSelected;
		m_GameController.OnCardsMatched -= HandleCardsMatched;
		m_GameController.OnCardsMatchFailed -= HandleCardsMatchFailed;
		m_GameController.OnGameStarted -= HandleGameStarted;
		m_GameController.OnGamePaused -= HandleGamePaused;
		m_GameController.OnGameResumed -= HandleGameResumed;
		m_GameController.OnGameVictory -= HandleGameVictory;
		m_GameController.OnGameFailed -= HandleGameFailed;
		m_GameController.OnTimeChanged -= HandleTimeChanged;
		m_GameController.OnHintShown -= HandleHintShown;
		m_GameController.OnShuffleCards -= HandleCardsShuffled;
	}

	private void AddUIListeners()
	{
		RemoveUIListeners();
		m_hintButton.Add = OnHintButtonClicked;
		m_pauseButton.Add = OnPauseButtonClicked;
		m_resetButton.Add = OnRestartButtonClicked;
		m_resetButtonOnDown.Add = OnRestartButtonDown;
		m_resetButtonOnUp.Add = OnRestartButtonUp;
		m_cellList.onAddHandler = OnListAddCell;
	}

	private void RemoveUIListeners()
	{
		m_hintButton.Remove = OnHintButtonClicked;
		m_pauseButton.Remove = OnPauseButtonClicked;
		m_resetButton.Remove = OnRestartButtonClicked;
		m_resetButtonOnDown.Remove = OnRestartButtonDown;
		m_resetButtonOnUp.Remove = OnRestartButtonUp;
		m_cellList.onAddHandler = null;
	}

	private void LoadCardSprites()
	{
		if (m_CardSprites == null)
		{
			m_CardSprites = new Dictionary<EKiboLinkCardType, Sprite>();
		}
		m_CardSprites.Clear();
		if (m_CardSpritesOffset == null)
		{
			m_CardSpritesOffset = new Dictionary<EKiboLinkCardType, Vector2>();
		}
		m_CardSpritesOffset.Clear();
		_ = Enum.GetValues(typeof(EKiboLinkCardType)).Length;
		Sprite sprite = null;
		Vector2 vector = new Vector2(0f, 0f);
		for (int i = 0; i < m_kiboStaticConfig.m_CardTypeSprites.Count; i++)
		{
			sprite = m_kiboStaticConfig.m_CardTypeSprites.get_Item(i).sprite;
			vector = m_kiboStaticConfig.m_CardTypeSprites.get_Item(i).offset;
			m_CardSprites.Add((EKiboLinkCardType)(i + 1), sprite);
			m_CardSpritesOffset.Add((EKiboLinkCardType)(i + 1), vector);
		}
	}

	private void LoadLevel()
	{
		if (options is PageKiboLinkGameUIOptions { gameConfig: not null } pageKiboLinkGameUIOptions)
		{
			m_CurrentGameConfig = pageKiboLinkGameUIOptions.gameConfig;
		}
		else
		{
			m_CurrentGameConfig = KiboLinkMiniGameConfig.Default;
		}
		GridLayoutGroup component = m_GridRect.GetComponent<GridLayoutGroup>();
		if (component != null)
		{
			m_CardSpacing = component.cellSize;
		}
		else
		{
			m_CardSpacing = m_cellList.prefab.GetComponent<RectTransform>().rect.size;
		}
		m_BasePosition = CalculateBasePosition(m_CurrentGameConfig.levelConfig);
		if (m_GameController != null && m_CurrentGameConfig != null)
		{
			m_GameController.LoadLevel(m_CurrentGameConfig);
		}
	}

	private void InitGame()
	{
		RegisterGameEvents();
		AddUIListeners();
		m_GameController.Initialize();
		InitializeUI();
	}

	private void PreStartGame()
	{
		if (m_GameController != null)
		{
			m_GameController.PreStartGame();
			KiboLinkMiniGameData gameData = m_GameController.GetGameData();
			if (gameData != null)
			{
				GenerateCardBoard(gameData.cardGrid);
			}
			UpdateUI();
			m_preStartActive.Value = true;
			SetUiInteractActive(canInteract: false);
			m_countdownController.StartCountdown(StartGame);
		}
	}

	private void StartGame()
	{
		AudioManager.Play("Play_Music_GamePlay_MiniGame_General");
		m_preStartActive.Value = false;
		SetUiInteractActive(canInteract: true);
		m_GameController.StartGame();
	}

	public void RestartGame()
	{
		if (m_GameController != null)
		{
			Cleanup();
			m_GameController.ResetGame();
			InitGame();
			LoadLevel();
			PreStartGame();
		}
	}

	private void Cleanup()
	{
		m_IsRestartPending = false;
		m_IsRestartButtonPressed = false;
		m_RestartDelayTime = 0f;
		AudioManager.Play("Stop_Music_GamePlay_MiniGame_General");
		UnRegisterGameEvents();
		RemoveUIListeners();
		ClearBoard();
		m_PendingCard1 = null;
		m_PendingCard2 = null;
		m_Mbp.Clear();
		m_GameResultReported = false;
	}

	private void HandleCardClicked(CellKiboLinkCard cardItem)
	{
		if (cardItem != null)
		{
			CardData cardData = cardItem.GetCardData();
			if (m_GameController != null && cardData != null)
			{
				m_GameController.OnCardClicked(cardData);
			}
		}
	}

	private void HandleCardSelected(CardData card)
	{
		if (card != null)
		{
			UpdateCardState(card.position, EKiboLinkCardState.Selected);
		}
	}

	private void HandleCardsMatched(CardData card1, CardData card2, List<Vector2Int> path)
	{
		if (m_PendingCard1 != null || m_PendingCard2 != null || m_PathLineRemainingTime > 0f)
		{
			UpdatePathLineAnimation(m_PathLineDuration);
		}
		AudioManager.Play("Play_SFX_World_GPO_Puzzle_XSLLK_Success");
		m_PendingCard1 = card1;
		m_PendingCard2 = card2;
		SwapTransform(GetCardItem(card1.position).gameObject.transform, m_placeHolder1);
		SwapTransform(GetCardItem(card2.position).gameObject.transform, m_placeHolder2);
		if (card1.position.x == card2.position.x && Mathf.Abs(card1.position.y - card2.position.y) == 1)
		{
			_ = 1;
		}
		else if (card1.position.y == card2.position.y)
		{
			_ = Mathf.Abs(card1.position.x - card2.position.x) == 1;
		}
		else
			_ = 0;
		ShowPathLine(path);
		UpdateRemainItemCountUI();
	}

	private void SwapTransform(Transform onBoard, Transform onPendingCanvas)
	{
		int siblingIndex = onBoard.GetSiblingIndex();
		onBoard.SetParent(m_runtimePendingCellCanvas.transform, worldPositionStays: true);
		onPendingCanvas.SetParent(m_cellList.transform, worldPositionStays: true);
		onPendingCanvas.SetSiblingIndex(siblingIndex);
	}

	private void HandleCardsMatchFailed()
	{
		KiboLinkMiniGameData kiboLinkMiniGameData = m_GameController?.GetGameData();
		if (kiboLinkMiniGameData == null)
		{
			return;
		}
		foreach (CardData selectedCard in kiboLinkMiniGameData.selectedCards)
		{
			if (selectedCard != null)
			{
				UpdateCardState(selectedCard.position, EKiboLinkCardState.Normal);
			}
		}
	}

	private void HandleGameStarted()
	{
		UpdateUI();
	}

	private void HandleGamePaused()
	{
	}

	private void HandleGameResumed()
	{
	}

	private void HandleGameVictory()
	{
		ReportGameResult(isSuccess: true);
	}

	private void HandleGameFailed()
	{
		ReportGameResult(isSuccess: false);
	}

	private void ReportGameResult(bool isSuccess)
	{
		if (!m_GameResultReported)
		{
			m_GameResultReported = true;
			KiboLinkMiniGameData kiboLinkMiniGameData = m_GameController?.GetGameData();
			float arg = ((kiboLinkMiniGameData == null) ? 0f : Mathf.Max(0f, m_CurrentGameConfig.levelConfig.timeLimit - kiboLinkMiniGameData.remainingTime));
			m_GameResultAction?.Invoke(isSuccess, arg);
		}
	}

	private void HandleTimeChanged(float remainingTime)
	{
		UpdateTimeUI(remainingTime);
	}

	private void HandleHintShown(CardData card1, CardData card2, List<Vector2Int> path)
	{
		ShowHint(card1, card2, 2f);
	}

	private void HandleCardsShuffled()
	{
		RefreshAllCards();
		UpdateRemainItemCountUI();
		WorldAdapter.ShowFlyMsg(m_AutoRefreshWordsKey, isWordsKey: true);
	}

	private void UpdateUI()
	{
		if (m_GameController != null)
		{
			KiboLinkMiniGameData gameData = m_GameController.GetGameData();
			if (gameData != null)
			{
				UpdateTimeUI(gameData.remainingTime);
				UpdateRemainItemCountUI();
			}
		}
	}

	private void UpdateTimeUI(float remainingTime)
	{
		float num = ((m_CurrentGameConfig.levelConfig.timeLimit > 0f) ? Mathf.Clamp01(remainingTime / m_CurrentGameConfig.levelConfig.timeLimit) : 1f);
		Vector2 sizeDelta = m_lineRectTransform.sizeDelta;
		sizeDelta.x = num * 462f;
		m_lineRectTransform.sizeDelta = sizeDelta;
		int num2 = Mathf.FloorToInt(remainingTime / 60f);
		int num3 = Mathf.FloorToInt(remainingTime % 60f);
		int num4 = Mathf.FloorToInt(remainingTime % 1f * 100f);
		m_timeTextMinuteTen.SetNumber(num2 / 10, needAnim: false);
		m_timeTextMinuteOne.SetNumber(num2 % 10, needAnim: false);
		m_timeTextSecondTen.SetNumber(num3 / 10, needAnim: false);
		m_timeTextSecondOne.SetNumber(num3 % 10, needAnim: false);
		m_timeTextMileSecondTen.SetNumber(num4 / 10, needAnim: false);
		m_timeTextMileSecondOne.SetNumber(num4 % 10, needAnim: false);
		if (m_GameController.CurrentState == EKiboLinkGameState.Playing && !m_IsInHurry && remainingTime < m_CurrentGameConfig.levelConfig.warningTime)
		{
			m_IsInHurry = true;
			SetTimerAnim();
		}
	}

	private void UpdateRemainItemCountUI()
	{
		KiboLinkMiniGameData kiboLinkMiniGameData = m_GameController?.GetGameData();
		if (kiboLinkMiniGameData == null || kiboLinkMiniGameData.cardGrid == null)
		{
			m_itemRemainTextController.SetNumber(0);
			return;
		}
		int valueOrDefault = (m_CurrentGameConfig?.levelConfig?.disabledCells?.Count).GetValueOrDefault();
		int number = Mathf.Max(kiboLinkMiniGameData.cardGrid.Count - valueOrDefault - kiboLinkMiniGameData.matchedPairsCount * 2, 0);
		m_itemRemainTextController.SetNumber(number);
	}

	private void OnListAddCell(GameObject go, int index, bool isAnim)
	{
		CellKiboLinkCard cellKiboLinkCard = m_TabCompCells.Spawn(go, index);
		int x = index / m_CurrentGameConfig.levelConfig.boardWidth;
		int y = index % m_CurrentGameConfig.levelConfig.boardWidth;
		Vector2Int vector2Int = new Vector2Int(x, y);
		KiboLinkMiniGameData gameData = m_GameController.GetGameData();
		if (gameData != null && gameData.cardGrid.TryGetValue(vector2Int, out var value))
		{
			Vector3 position = CalculateCardPosition(vector2Int, m_BasePosition);
			cellKiboLinkCard.SetPosition(position);
			(Sprite, Vector2) cardSprite = GetCardSprite(value.cardType);
			cellKiboLinkCard.Initialize(value, cardSprite.Item1, cardSprite.Item2);
			m_CardItems.set_Item(vector2Int, cellKiboLinkCard);
			if (!value.IsRemoved())
			{
				cellKiboLinkCard.OnCardClicked -= HandleCardClicked;
				cellKiboLinkCard.OnCardClicked += HandleCardClicked;
			}
			if (value.cardId == -1)
			{
				cellKiboLinkCard.HideImmediate();
				cellKiboLinkCard.OnCardClicked -= HandleCardClicked;
			}
		}
	}

	private Vector3 CalculateBasePosition(LevelConfigData config)
	{
		float num = (float)(config.boardWidth - 1) * m_CardSpacing.x;
		float num2 = (float)(config.boardHeight - 1) * m_CardSpacing.y;
		return new Vector3((0f - num) * 0.5f, num2 * 0.5f, 0f);
	}

	private Vector3 CalculateCardPosition(Vector2Int gridPosition, Vector3 basePosition)
	{
		float x = basePosition.x + (float)gridPosition.y * m_CardSpacing.x;
		float y = basePosition.y - (float)gridPosition.x * m_CardSpacing.y;
		return new Vector3(x, y, 0f);
	}

	private (Sprite, Vector2) GetCardSprite(EKiboLinkCardType cardType)
	{
		if (m_CardSprites.TryGetValue(cardType, out var value) && m_CardSpritesOffset.TryGetValue(cardType, out var value2))
		{
			return (value, value2);
		}
		return (null, default);
	}

	private void GenerateCardBoard(Dictionary<Vector2Int, CardData> cardGrid)
	{
		if (m_CurrentGameConfig != null && cardGrid != null)
		{
			ClearBoard();
			if (m_cellList != null)
			{
				m_cellList.totalCount = cardGrid.Count;
				m_cellList.ReloadData();
			}
			GridLayoutGroup component = m_GridRect.GetComponent<GridLayoutGroup>();
			m_GridRect.sizeDelta = new Vector2(m_OriginGridRectSize.x - (float)(10 - m_CurrentGameConfig.levelConfig.boardWidth) * component.cellSize.x, m_OriginGridRectSize.y - (float)(8 - m_CurrentGameConfig.levelConfig.boardHeight) * component.cellSize.y);
		}
	}

	private void UpdateCardState(Vector2Int position, EKiboLinkCardState newState)
	{
		if (m_CardItems.TryGetValue(position, out var value))
		{
			value.SetCardState(newState);
		}
	}

	private void HideCard(Vector2Int position)
	{
		if (m_CardItems.TryGetValue(position, out var value) && value != null)
		{
			value.SetCardState(EKiboLinkCardState.Removed);
			value.OnCardClicked -= HandleCardClicked;
		}
	}

	private void ShowHint(CardData card1, CardData card2, float duration = 1f)
	{
		if (card1 != null && m_CardItems.TryGetValue(card1.position, out var value))
		{
			value.ShowHint();
		}
		if (card2 != null && m_CardItems.TryGetValue(card2.position, out var value2))
		{
			value2.ShowHint();
		}
	}

	private void HideAllHints()
	{
		foreach (CellKiboLinkCard value in m_CardItems.Values)
		{
			value?.HideHint();
		}
	}

	private void ShowPathLine(List<Vector2Int> path)
	{
		if (path != null && path.Count >= 2 && !(m_pathLineRenderer == null) && !(m_pathLineShadow == null))
		{
			Vector3[] array = new Vector3[path.Count];
			for (int i = 0; i < path.Count; i++)
			{
				array[i] = CalculateCardPosition(path.get_Item(i), m_BasePosition);
			}
			m_pathLineRenderer.positionCount = array.Length;
			m_pathLineRenderer.SetPositions(array);
			m_pathLineShadow.positionCount = array.Length;
			m_pathLineShadow.SetPositions(array);
			m_PathLineRemainingTime = m_PathLineDuration;
		}
	}

	private void HidePathLine()
	{
		if (m_pathLineRenderer != null && m_pathLineShadow != null)
		{
			m_pathLineRenderer.positionCount = 0;
			m_pathLineShadow.positionCount = 0;
		}
		m_PathLineRemainingTime = 0f;
	}

	private void UpdatePathLineAnimation(float deltaTime)
	{
		if (m_PathLineRemainingTime > 0f)
		{
			m_PathLineRemainingTime -= deltaTime;
			float num = Mathf.Clamp01(m_PathLineRemainingTime / m_PathLineDuration);
			SetPathLineRendererDissolve(m_pathLineRenderer, 0.5f * num);
			SetPathLineRendererDissolve(m_pathLineShadow, 0.5f * num);
			if (m_PathLineRemainingTime < m_PathLineDuration * 0.5f && m_PendingCard1 != null && m_PendingCard2 != null)
			{
				SwapTransform(m_placeHolder1, GetCardItem(m_PendingCard1.position).gameObject.transform);
				SwapTransform(m_placeHolder2, GetCardItem(m_PendingCard2.position).gameObject.transform);
				HideCard(m_PendingCard1.position);
				HideCard(m_PendingCard2.position);
				m_PendingCard1 = null;
				m_PendingCard2 = null;
			}
			if (m_PathLineRemainingTime <= 0f)
			{
				HidePathLine();
			}
		}
	}

	private void ClearBoard()
	{
		UpdatePathLineAnimation(m_PathLineDuration);
		foreach (CellKiboLinkCard value in m_CardItems.Values)
		{
			if (value != null)
			{
				value.OnCardClicked -= HandleCardClicked;
			}
		}
		m_CardItems.Clear();
		if (m_cellList != null)
		{
			m_cellList.totalCount = 0;
			m_cellList.ReloadData();
		}
	}

	private CellKiboLinkCard GetCardItem(Vector2Int position)
	{
		if (!m_CardItems.TryGetValue(position, out var value))
		{
			return null;
		}
		return value;
	}

	private void RefreshAllCards()
	{
		KiboLinkMiniGameData kiboLinkMiniGameData = m_GameController?.GetGameData();
		if (kiboLinkMiniGameData == null)
		{
			return;
		}
		foreach (KeyValuePair<Vector2Int, CellKiboLinkCard> cardItem in m_CardItems)
		{
			Vector2Int key = cardItem.Key;
			CellKiboLinkCard value = cardItem.Value;
			if (value != null && kiboLinkMiniGameData.cardGrid.TryGetValue(key, out var value2) && value2 != null && !value2.IsRemoved())
			{
				(Sprite, Vector2) cardSprite = GetCardSprite(value2.cardType);
				value.Initialize(value2, cardSprite.Item1);
				value.OnCardClicked -= HandleCardClicked;
				value.OnCardClicked += HandleCardClicked;
				value.UpdateVisualState();
			}
		}
	}

	private void SetTimerAnim()
	{
		if (m_timerAnimator.GetBool(HurryUpHash) ^ m_IsInHurry)
		{
			m_timerAnimator.SetBool(HurryUpHash, m_IsInHurry);
		}
	}

	private void SetPathLineRendererDissolve(LineRenderer line, float progress)
	{
		line.AZGetPropertyBlock("UiEffect", m_Mbp);
		m_Mbp.SetFloat("_Dissolve", progress);
		line.AZSetPropertyBlock("UiEffect", m_Mbp);
	}

	private void OnHintButtonClicked()
	{
		if (m_GameController != null)
		{
			_ = m_GameController.UseHint().found;
		}
	}

	public void OnShuffleButtonClicked()
	{
		if (m_GameController != null)
		{
			KiboLinkMiniGameData gameData = m_GameController.GetGameData();
			if (gameData != null && gameData.shuffleCount > 0)
			{
				m_GameController.ShuffleCards();
			}
		}
	}

	private void OnPauseButtonClicked()
	{
		if (m_GameController.CurrentState == EKiboLinkGameState.Playing)
		{
			m_GameController.PauseGame();
		}
		else if (m_GameController.CurrentState == EKiboLinkGameState.Paused)
		{
			m_GameController.ResumeGame();
		}
	}

	private void OnRestartButtonClicked()
	{
		if (m_IsRestartPending)
		{
			return;
		}
		m_IsRestartButtonPressed = false;
		m_IsRestartPending = true;
		m_RestartDelayTime = 0.5f;
		m_GameController.CurrentState = EKiboLinkGameState.Restarting;
		SetUiInteractActive(canInteract: false);
		KiboLinkMiniGameData gameData = m_GameController.GetGameData();
		if (gameData?.cardGrid == null)
		{
			return;
		}
		foreach (KeyValuePair<Vector2Int, CardData> item in gameData.cardGrid)
		{
			if (item.Value != null)
			{
				GetCardItem(item.Key)?.PlayRefreshHideAnim();
			}
		}
	}

	private void OnRestartButtonDown()
	{
		if (!m_IsRestartPending && !m_IsRestartButtonPressed)
		{
			m_IsRestartButtonPressed = true;
			_originState = m_GameController.CurrentState;
			m_GameController.CurrentState = EKiboLinkGameState.Restarting;
		}
	}

	private void OnRestartButtonUp()
	{
		if (m_IsRestartButtonPressed)
		{
			m_IsRestartButtonPressed = false;
			if (!m_IsRestartPending && m_GameController.CurrentState == EKiboLinkGameState.Restarting)
			{
				m_GameController.CurrentState = _originState;
			}
		}
	}

	public void OnEsc()
	{
		if (m_GameController.CurrentState == EKiboLinkGameState.Playing)
		{
			OnExitShortCut();
		}
	}

	private void OnExitShortCut()
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("notice_title_hint");
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("puzzle_jenga_common_exit");
		pageCommonTipParams.confirmCallback = OnExitConfirmed;
		pageCommonTipParams.pageClosedCallback = OnExitCancelled;
		GameUtil.ShowCommonTip(pageCommonTipParams);
		m_GameController.PauseGame();
	}

	private void OnExitConfirmed()
	{
		UIManager.Close(name);
	}

	private void OnExitCancelled()
	{
		m_GameController.ResumeGame();
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(OnEsc);
	}

	private void SetUiInteractActive(bool canInteract)
	{
		m_mainBoardInteractable.Value = canInteract;
		m_mainBoardBlockRaycasts.Value = canInteract;
		AzurWorld.IntegrateMgr.TopBarModule.UpdateTopbarClickable(canInteract);
	}
}
