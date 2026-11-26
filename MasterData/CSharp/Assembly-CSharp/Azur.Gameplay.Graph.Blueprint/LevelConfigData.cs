using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
public class LevelConfigData
{
	public int levelId;

	public string levelName;

	public int boardWidth;

	public int boardHeight;

	public int cardTypeCount;

	public int cardsPerType;

	public float timeLimit;

	public float warningTime;

	public int targetScore;

	public int initialHintCount;

	public int initialShuffleCount;

	public List<int> cardsPerSpecificType;

	public List<Vector2Int> disabledCells;

	public List<CardLayoutData> cardLayout;
}
