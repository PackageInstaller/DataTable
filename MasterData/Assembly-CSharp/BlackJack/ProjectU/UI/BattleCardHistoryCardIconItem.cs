using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCardHistoryCardIconItem : UIControllerBase
{
	public BattleCardInstanceInfo m_cardInstanceInfo;

	[AutoBind("./HeroItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./CostGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodBattlePrefab/SerachGodHeroItemUIPrefab.prefab";

	public static BattleCardHistoryCardIconItem Create(Transform _1)
	{
		return GameObjectUtility.AddControllerToGameObject<BattleCardHistoryCardIconItem>(Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodBattlePrefab/SerachGodHeroItemUIPrefab.prefab"), _1));
	}

	public void RefreshUI(BattleCardInstanceInfo _1)
	{
		m_cardInstanceInfo = _1;
	}
}
