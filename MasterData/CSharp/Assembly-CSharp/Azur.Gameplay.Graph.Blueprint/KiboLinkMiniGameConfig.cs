using System.Collections.Generic;

namespace Azur.Gameplay.Graph.Blueprint;

public class KiboLinkMiniGameConfig
{
	public LevelConfigData levelConfig;

	public static KiboLinkMiniGameConfig Default => new KiboLinkMiniGameConfig
	{
		levelConfig = new LevelConfigData
		{
			levelId = 0,
			levelName = "Default",
			boardWidth = 10,
			boardHeight = 8,
			cardTypeCount = 8,
			cardsPerType = 10,
			timeLimit = 300f,
			warningTime = 30f,
			targetScore = 1000,
			initialHintCount = 3,
			initialShuffleCount = 2,
			cardsPerSpecificType = new List<int>(),
			cardLayout = new List<CardLayoutData>()
		}
	};

	public KiboLinkMiniGameConfig()
	{
		levelConfig = new LevelConfigData();
	}

	public bool Validate()
	{
		if (levelConfig == null)
		{
			return false;
		}
		if (levelConfig.boardWidth <= 0 || levelConfig.boardHeight <= 0)
		{
			return false;
		}
		if (levelConfig.cardTypeCount <= 0)
		{
			return false;
		}
		if (levelConfig.cardsPerType % 2 != 0)
		{
			return false;
		}
		int num = 0;
		if (levelConfig.cardsPerSpecificType != null && levelConfig.cardsPerSpecificType.Count > 0)
		{
			for (int i = 0; i < levelConfig.cardsPerSpecificType.Count; i++)
			{
				if (levelConfig.cardsPerSpecificType.get_Item(i) % 2 != 0)
				{
					return false;
				}
				num += levelConfig.cardsPerSpecificType.get_Item(i);
			}
		}
		else
		{
			num = levelConfig.cardTypeCount * levelConfig.cardsPerType;
		}
		int num2 = levelConfig.disabledCells?.Count ?? 0;
		int num3 = levelConfig.boardWidth * levelConfig.boardHeight - num2;
		if (num > num3)
		{
			return false;
		}
		return true;
	}

	public int GetTotalCardCount()
	{
		if (levelConfig == null)
		{
			return 0;
		}
		return levelConfig.cardTypeCount * levelConfig.cardsPerType;
	}

	public int GetBoardCapacity()
	{
		if (levelConfig == null)
		{
			return 0;
		}
		return levelConfig.boardWidth * levelConfig.boardHeight;
	}

	public int GetBoardActiveCount()
	{
		int num = levelConfig.disabledCells?.Count ?? 0;
		return levelConfig.boardHeight * levelConfig.boardWidth - num;
	}
}
