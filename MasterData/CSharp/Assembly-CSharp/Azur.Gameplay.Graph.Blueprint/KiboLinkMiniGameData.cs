using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

public class KiboLinkMiniGameData
{
	public EKiboLinkGameState currentState;

	public int currentScore;

	public float remainingTime;

	public List<CardData> selectedCards;

	public Dictionary<Vector2Int, CardData> cardGrid;

	public int currentLevelId;

	public int comboCount;

	public int matchedPairsCount;

	public int hintCount;

	public int shuffleCount;

	public KiboLinkMiniGameData()
	{
		currentState = EKiboLinkGameState.NotStarted;
		currentScore = 0;
		remainingTime = 0f;
		selectedCards = new List<CardData>();
		cardGrid = new Dictionary<Vector2Int, CardData>();
		currentLevelId = 0;
		comboCount = 0;
		matchedPairsCount = 0;
		hintCount = 0;
		shuffleCount = 0;
	}

	public void Reset()
	{
		currentState = EKiboLinkGameState.NotStarted;
		currentScore = 0;
		remainingTime = 0f;
		selectedCards.Clear();
		cardGrid.Clear();
		comboCount = 0;
		matchedPairsCount = 0;
		hintCount = 0;
		shuffleCount = 0;
	}

	public bool AddSelectedCard(CardData card)
	{
		if (card == null || !card.CanBeSelected())
		{
			return false;
		}
		if (selectedCards.Count >= 2)
		{
			return false;
		}
		if (selectedCards.Contains(card))
		{
			return false;
		}
		selectedCards.Add(card);
		card.state = EKiboLinkCardState.Selected;
		return true;
	}

	public void ClearSelectedCards()
	{
		foreach (CardData selectedCard in selectedCards)
		{
			if (selectedCard != null && selectedCard.state == EKiboLinkCardState.Selected)
			{
				selectedCard.state = EKiboLinkCardState.Normal;
			}
		}
		selectedCards.Clear();
	}

	public void RemoveCard(CardData card)
	{
		if (card != null)
		{
			card.state = EKiboLinkCardState.Removed;
		}
	}

	public bool IsAllCardsRemoved()
	{
		foreach (CardData value in cardGrid.Values)
		{
			if (value != null && !value.IsRemoved())
			{
				return false;
			}
		}
		return true;
	}

	public CardData GetCardAt(Vector2Int position)
	{
		if (!cardGrid.TryGetValue(position, out var value))
		{
			return null;
		}
		return value;
	}
}
