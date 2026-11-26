using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

public class KiboLinkMiniGameController
{
	public class PathResult
	{
		public bool found;

		public List<Vector2Int> path;

		public int turnCount;

		public PathResult()
		{
			found = false;
			path = new List<Vector2Int>();
			turnCount = -1;
		}
	}

	public class HintResult
	{
		public bool found;

		public CardData card1;

		public CardData card2;

		public List<Vector2Int> path;

		public HintResult()
		{
			found = false;
			card1 = null;
			card2 = null;
			path = new List<Vector2Int>();
		}
	}

	private KiboLinkMiniGameData m_GameData;

	private KiboLinkMiniGameConfig m_CurrentConfig;

	private Dictionary<int, KiboLinkMiniGameConfig> m_LevelConfigs;

	private bool m_NeedCheckSolution;

	public EKiboLinkGameState CurrentState
	{
		get
		{
			return m_GameData?.currentState ?? EKiboLinkGameState.NotStarted;
		}
		set
		{
			if (m_GameData != null)
			{
				m_GameData.currentState = value;
			}
		}
	}

	public event Action<CardData> OnCardSelected;

	public event Action<CardData, CardData, List<Vector2Int>> OnCardsMatched;

	public event Action OnCardsMatchFailed;

	public event Action OnGameStarted;

	public event Action OnGamePaused;

	public event Action OnGameResumed;

	public event Action OnGameVictory;

	public event Action OnGameFailed;

	public event Action<int> OnScoreChanged;

	public event Action<float> OnTimeChanged;

	public event Action<CardData, CardData, List<Vector2Int>> OnHintShown;

	public event Action OnShuffleCards;

	public KiboLinkMiniGameController()
	{
		m_GameData = new KiboLinkMiniGameData();
		m_CurrentConfig = null;
		m_LevelConfigs = new Dictionary<int, KiboLinkMiniGameConfig>();
	}

	public void Initialize()
	{
		m_GameData.Reset();
	}

	public void PreStartGame()
	{
		m_GameData.currentState = EKiboLinkGameState.PreStart;
		m_GameData.remainingTime = m_CurrentConfig.levelConfig.timeLimit;
		m_GameData.currentScore = 0;
		m_GameData.hintCount = m_CurrentConfig.levelConfig.initialHintCount;
		m_GameData.shuffleCount = m_CurrentConfig.levelConfig.initialShuffleCount;
	}

	public void StartGame()
	{
		if (m_CurrentConfig == null || !m_CurrentConfig.Validate())
		{
			MJLog.LogError("[连连看] 无法开始游戏：关卡配置无效", ELogModule.Playable);
			return;
		}
		m_GameData.currentState = EKiboLinkGameState.Playing;
		OnGameStarted?.Invoke();
	}

	public void PauseGame()
	{
		if (m_GameData.currentState == EKiboLinkGameState.Playing)
		{
			m_GameData.currentState = EKiboLinkGameState.Paused;
			OnGamePaused?.Invoke();
		}
	}

	public void ResumeGame()
	{
		if (m_GameData.currentState == EKiboLinkGameState.Paused)
		{
			m_GameData.currentState = EKiboLinkGameState.Playing;
			OnGameResumed?.Invoke();
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_GameData.currentState != EKiboLinkGameState.Playing)
		{
			return;
		}
		UpdateTime(deltaTime);
		if (!m_NeedCheckSolution)
		{
			return;
		}
		int num = 0;
		while ((m_NeedCheckSolution = !CheckHasSolution()) && num < 10)
		{
			if (ShuffleCards())
			{
				num++;
			}
		}
	}

	private void UpdateTime(float deltaTime)
	{
		if (m_CurrentConfig.levelConfig.timeLimit > 0f)
		{
			m_GameData.remainingTime -= deltaTime;
			if (m_GameData.remainingTime <= 0f)
			{
				m_GameData.remainingTime = 0f;
				FailGame();
			}
			OnTimeChanged?.Invoke(m_GameData.remainingTime);
		}
	}

	private void CheckVictory()
	{
		if (m_GameData.IsAllCardsRemoved())
		{
			m_GameData.currentState = EKiboLinkGameState.Victory;
			OnGameVictory?.Invoke();
		}
	}

	private void FailGame()
	{
		m_GameData.currentState = EKiboLinkGameState.Failed;
		OnGameFailed?.Invoke();
	}

	private bool CheckHasSolution()
	{
		return FindMatchablePair()?.found ?? false;
	}

	public bool LoadLevel(KiboLinkMiniGameConfig config)
	{
		if (config == null || !config.Validate())
		{
			MJLog.LogError("[连连看] 关卡配置无效", ELogModule.Playable);
			return false;
		}
		m_CurrentConfig = config;
		m_GameData.currentLevelId = config.levelConfig.levelId;
		GenerateCardLayout();
		return true;
	}

	public void RegisterLevelConfig(int levelId, KiboLinkMiniGameConfig config)
	{
		if (config != null && config.Validate())
		{
			m_LevelConfigs.set_Item(levelId, config);
		}
	}

	public bool LoadLevelById(int levelId)
	{
		if (m_LevelConfigs.TryGetValue(levelId, out var value))
		{
			return LoadLevel(value);
		}
		return false;
	}

	private void GenerateCardLayout()
	{
		if (m_CurrentConfig == null)
		{
			return;
		}
		m_GameData.cardGrid.Clear();
		LevelConfigData levelConfig = m_CurrentConfig.levelConfig;
		if (levelConfig.cardLayout != null && levelConfig.cardLayout.Count > 0)
		{
			foreach (CardLayoutData item in levelConfig.cardLayout)
			{
				CardData value = new CardData(item.cardType, item.position, item.cardId);
				m_GameData.cardGrid.set_Item(item.position, value);
			}
			return;
		}
		RandomGenerateCardLayout();
	}

	private void RandomGenerateCardLayout()
	{
		if (m_CurrentConfig == null)
		{
			return;
		}
		LevelConfigData levelConfig = m_CurrentConfig.levelConfig;
		List<EKiboLinkCardType> list = new List<EKiboLinkCardType>();
		if (levelConfig.cardsPerSpecificType != null && levelConfig.cardsPerSpecificType.Count > 0)
		{
			for (int i = 0; i < levelConfig.cardsPerSpecificType.Count; i++)
			{
				EKiboLinkCardType item = (EKiboLinkCardType)(i + 1);
				for (int j = 0; j < levelConfig.cardsPerSpecificType.get_Item(i); j++)
				{
					list.Add(item);
				}
			}
		}
		else
		{
			for (int k = 1; k <= levelConfig.cardTypeCount; k++)
			{
				EKiboLinkCardType item2 = (EKiboLinkCardType)k;
				for (int l = 0; l < levelConfig.cardsPerType; l++)
				{
					list.Add(item2);
				}
			}
		}
		ShuffleList(list);
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>(levelConfig.disabledCells ?? new List<Vector2Int>());
		List<Vector2Int> list2 = new List<Vector2Int>();
		for (int m = 0; m < levelConfig.boardHeight; m++)
		{
			for (int n = 0; n < levelConfig.boardWidth; n++)
			{
				Vector2Int item3 = new Vector2Int(m, n);
				if (!hashSet.Contains(item3))
				{
					list2.Add(item3);
				}
			}
		}
		ShuffleList(list2);
		int num = 0;
		for (int num2 = 0; num2 < list.Count && num2 < list2.Count; num2++)
		{
			CardData value = new CardData(list.get_Item(num2), list2.get_Item(num2), num++);
			m_GameData.cardGrid.set_Item(list2.get_Item(num2), value);
		}
		foreach (Vector2Int item4 in hashSet)
		{
			CardData value2 = new CardData(EKiboLinkCardType.None, item4, -1);
			m_GameData.cardGrid.set_Item(item4, value2);
		}
	}

	private void ShuffleList<T>(List<T> list)
	{
		for (int i = 0; i < list.Count; i++)
		{
			int num = UnityEngine.Random.Range(i, list.Count);
			int index = num;
			int index2 = i;
			T val = list.get_Item(i);
			T val2 = list.get_Item(num);
			T val3;
			list.set_Item(index, val3 = val);
			list.set_Item(index2, val3 = val2);
		}
	}

	public bool OnCardClicked(CardData card)
	{
		if (m_GameData.currentState != EKiboLinkGameState.Playing)
		{
			return false;
		}
		if (card == null || !card.CanBeSelected())
		{
			return false;
		}
		if (m_GameData.selectedCards.Contains(card))
		{
			card.state = EKiboLinkCardState.Normal;
			m_GameData.selectedCards.Remove(card);
			return true;
		}
		if (m_GameData.AddSelectedCard(card))
		{
			OnCardSelected?.Invoke(card);
			if (m_GameData.selectedCards.Count == 2)
			{
				TryMatchCards();
			}
			return true;
		}
		return false;
	}

	private void TryMatchCards()
	{
		if (m_GameData.selectedCards.Count != 2)
		{
			return;
		}
		CardData card = m_GameData.selectedCards.get_Item(0);
		CardData cardData = m_GameData.selectedCards.get_Item(1);
		Vector2Int position = cardData.position;
		if (CanMatchCards(card, cardData, out var path))
		{
			MatchCards(card, cardData, path);
			return;
		}
		OnCardsMatchFailed?.Invoke();
		m_GameData.ClearSelectedCards();
		CardData cardAt = m_GameData.GetCardAt(position);
		if (cardAt != null)
		{
			OnCardClicked(cardAt);
		}
	}

	private void MatchCards(CardData card1, CardData card2, List<Vector2Int> path)
	{
		m_GameData.RemoveCard(card1);
		m_GameData.RemoveCard(card2);
		m_GameData.selectedCards.Clear();
		m_GameData.matchedPairsCount++;
		OnCardsMatched?.Invoke(card1, card2, path);
		CheckVictory();
		m_NeedCheckSolution = true;
	}

	private void CalculateScore(CardData card1, CardData card2)
	{
	}

	public bool CanMatchCards(CardData card1, CardData card2, out List<Vector2Int> path)
	{
		path = new List<Vector2Int>();
		if (card1 == null || card2 == null)
		{
			return false;
		}
		if (!card1.IsSameType(card2))
		{
			return false;
		}
		PathResult pathResult = FindPath(card1.position, card2.position);
		if (pathResult.found)
		{
			path = pathResult.path;
			return true;
		}
		return false;
	}

	public PathResult FindPath(Vector2Int start, Vector2Int end)
	{
		PathResult pathResult = new PathResult();
		if (start.Equals(end))
		{
			pathResult.found = true;
			pathResult.path.Add(start);
			pathResult.turnCount = 0;
			return pathResult;
		}
		if (TryDirectPath(start, end, out var path))
		{
			pathResult.found = true;
			pathResult.path = path;
			pathResult.turnCount = 0;
			return pathResult;
		}
		if (TryOneTurnPath(start, end, out var path2))
		{
			pathResult.found = true;
			pathResult.path = path2;
			pathResult.turnCount = 1;
			return pathResult;
		}
		if (TryTwoTurnPath(start, end, out var path3))
		{
			pathResult.found = true;
			pathResult.path = path3;
			pathResult.turnCount = 2;
			return pathResult;
		}
		return pathResult;
	}

	private bool TryDirectPath(Vector2Int start, Vector2Int end, out List<Vector2Int> path)
	{
		path = new List<Vector2Int>();
		if (start.x == end.x)
		{
			int num = Mathf.Min(start.y, end.y);
			int num2 = Mathf.Max(start.y, end.y);
			for (int i = num; i <= num2; i++)
			{
				Vector2Int vector2Int = new Vector2Int(start.x, i);
				if (!IsPositionEmptyForPath(vector2Int) && vector2Int != start && vector2Int != end)
				{
					return false;
				}
			}
			path.Add(start);
			path.Add(end);
			return true;
		}
		if (start.y == end.y)
		{
			int num3 = Mathf.Min(start.x, end.x);
			int num4 = Mathf.Max(start.x, end.x);
			for (int j = num3; j <= num4; j++)
			{
				Vector2Int vector2Int2 = new Vector2Int(j, start.y);
				if (!IsPositionEmptyForPath(vector2Int2) && vector2Int2 != start && vector2Int2 != end)
				{
					return false;
				}
			}
			path.Add(start);
			path.Add(end);
			return true;
		}
		return false;
	}

	private bool TryOneTurnPath(Vector2Int start, Vector2Int end, out List<Vector2Int> path)
	{
		path = new List<Vector2Int>();
		Vector2Int vector2Int = new Vector2Int(start.x, end.y);
		if ((IsPositionEmptyForPath(vector2Int) || vector2Int == start || vector2Int == end) && TryDirectPath(start, vector2Int, out var path2) && TryDirectPath(vector2Int, end, out var path3))
		{
			path.Add(start);
			path.AddRange(path3);
			return true;
		}
		Vector2Int vector2Int2 = new Vector2Int(end.x, start.y);
		if ((IsPositionEmptyForPath(vector2Int2) || vector2Int2 == start || vector2Int2 == end) && TryDirectPath(start, vector2Int2, out path2) && TryDirectPath(vector2Int2, end, out var path4))
		{
			path.Add(start);
			path.AddRange(path4);
			return true;
		}
		return false;
	}

	private bool TryTwoTurnPath(Vector2Int start, Vector2Int end, out List<Vector2Int> path)
	{
		path = new List<Vector2Int>();
		if (m_CurrentConfig == null)
		{
			return false;
		}
		LevelConfigData levelConfig = m_CurrentConfig.levelConfig;
		int num = levelConfig.boardHeight + 2 + levelConfig.boardWidth + 2;
		for (int i = 0; i < num; i++)
		{
			int x = start.x;
			int y = start.y;
			Vector2Int vector2Int;
			if (i <= y)
			{
				vector2Int = new Vector2Int(x, y - i - 1);
			}
			else if (i < levelConfig.boardWidth + 2)
			{
				vector2Int = new Vector2Int(x, i - 1);
			}
			else
			{
				vector2Int = ((i > levelConfig.boardWidth + 2 + x) ? new Vector2Int(i - levelConfig.boardWidth - 3, y) : new Vector2Int(x - i + levelConfig.boardWidth + 1, y));
			}
			if (!vector2Int.Equals(start) && !vector2Int.Equals(end) && IsPositionEmptyForPath(vector2Int) && TryDirectPath(start, vector2Int, out var _) && TryOneTurnPath(vector2Int, end, out var path3))
			{
				path.Add(start);
				path.AddRange(path3);
				return true;
			}
		}
		return false;
	}

	private bool IsPositionEmpty(Vector2Int position)
	{
		if (m_CurrentConfig == null)
		{
			return true;
		}
		LevelConfigData levelConfig = m_CurrentConfig.levelConfig;
		if (position.x < 0 || position.x >= levelConfig.boardHeight || position.y < 0 || position.y >= levelConfig.boardWidth)
		{
			return false;
		}
		return m_GameData.GetCardAt(position)?.IsRemoved() ?? true;
	}

	private bool IsPositionEmptyForPath(Vector2Int position)
	{
		if (m_CurrentConfig == null)
		{
			return true;
		}
		LevelConfigData levelConfig = m_CurrentConfig.levelConfig;
		if (position.x < -1 || position.x > levelConfig.boardHeight || position.y < -1 || position.y > levelConfig.boardWidth)
		{
			return false;
		}
		if (position.x >= 0 && position.x < levelConfig.boardHeight && position.y >= 0 && position.y < levelConfig.boardWidth)
		{
			return m_GameData.GetCardAt(position)?.IsRemoved() ?? true;
		}
		return true;
	}

	public HintResult UseHint()
	{
		HintResult result = new HintResult();
		if (m_GameData.currentState != EKiboLinkGameState.Playing)
		{
			return result;
		}
		if (m_GameData.hintCount <= 0)
		{
			return result;
		}
		HintResult hintResult = FindMatchablePair();
		if (hintResult.found)
		{
			m_GameData.hintCount--;
			OnHintShown?.Invoke(hintResult.card1, hintResult.card2, hintResult.path);
			result = hintResult;
		}
		return result;
	}

	public HintResult FindMatchablePair()
	{
		HintResult hintResult = new HintResult();
		if (m_GameData.cardGrid == null || m_GameData.cardGrid.Count == 0)
		{
			return hintResult;
		}
		List<CardData> list = new List<CardData>();
		foreach (CardData value in m_GameData.cardGrid.Values)
		{
			if (value != null && !value.IsRemoved())
			{
				list.Add(value);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			CardData cardData = list.get_Item(i);
			for (int j = i + 1; j < list.Count; j++)
			{
				CardData cardData2 = list.get_Item(j);
				if (cardData.IsSameType(cardData2) && CanMatchCards(cardData, cardData2, out var path))
				{
					hintResult.found = true;
					hintResult.card1 = cardData;
					hintResult.card2 = cardData2;
					hintResult.path = path;
					return hintResult;
				}
			}
		}
		return hintResult;
	}

	public bool HasMatchablePair()
	{
		return FindMatchablePair().found;
	}

	public int GetRemainingHintCount()
	{
		return m_GameData.hintCount;
	}

	public KiboLinkMiniGameData GetGameData()
	{
		return m_GameData;
	}

	public KiboLinkMiniGameConfig GetCurrentConfig()
	{
		return m_CurrentConfig;
	}

	public void ResetGame()
	{
		m_GameData.Reset();
		if (m_CurrentConfig != null)
		{
			GenerateCardLayout();
		}
	}

	public bool ShuffleCards()
	{
		if (m_GameData.currentState != EKiboLinkGameState.Playing)
		{
			return false;
		}
		if (m_GameData.shuffleCount <= 0)
		{
			return false;
		}
		if (m_CurrentConfig == null)
		{
			return false;
		}
		LevelConfigData levelConfig = m_CurrentConfig.levelConfig;
		List<EKiboLinkCardType> list = new List<EKiboLinkCardType>();
		List<int> list2 = new List<int>();
		List<Vector2Int> list3 = new List<Vector2Int>();
		for (int i = 0; i < levelConfig.boardHeight; i++)
		{
			for (int j = 0; j < levelConfig.boardWidth; j++)
			{
				Vector2Int vector2Int = new Vector2Int(i, j);
				CardData cardAt = m_GameData.GetCardAt(vector2Int);
				if (cardAt != null && !cardAt.IsRemoved())
				{
					list.Add(cardAt.cardType);
					list2.Add(cardAt.cardId);
					list3.Add(vector2Int);
				}
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		ShuffleList(list);
		ShuffleList(list2);
		for (int k = 0; k < list3.Count; k++)
		{
			Vector2Int position = list3.get_Item(k);
			CardData cardAt2 = m_GameData.GetCardAt(position);
			if (cardAt2 != null && !cardAt2.IsRemoved())
			{
				cardAt2.cardType = list.get_Item(k);
				cardAt2.cardId = list2.get_Item(k);
				if (cardAt2.state == EKiboLinkCardState.Selected)
				{
					cardAt2.state = EKiboLinkCardState.Normal;
				}
			}
		}
		m_GameData.ClearSelectedCards();
		OnShuffleCards?.Invoke();
		return true;
	}
}
