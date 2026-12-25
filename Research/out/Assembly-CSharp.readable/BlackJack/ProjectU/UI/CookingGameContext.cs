using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class CookingGameContext
{
	public int m_playerProficiencyEnterGame;

	public List<ConfigDataIngredientInfo> m_recipeIngredients;

	public ConfigDataFoodInfo m_dishCfg;

	public ConfigDataCookingIngredientGenerateRule m_generateRule;

	public List<ConfigDataIngredientInfo> m_jammingIngredients;

	public List<HomeCookingSeasoningType> m_needSeasoningList;

	public Dictionary<int, int> m_ingredientWeightPairCollection;

	public bool m_canCookSpecialDish;

	public static readonly float m_totalCountDownTimes = 30f;

	public List<HomeCookingSeasoningType> m_allUsableSeasoningTypes;

	public List<bool> m_ingredientChosenStatus = new List<bool>();

	public EncryptInt m_dishProgress;

	public List<HomeCookingSeasoningType> m_chosenSeasoning = new List<HomeCookingSeasoningType>();
}
