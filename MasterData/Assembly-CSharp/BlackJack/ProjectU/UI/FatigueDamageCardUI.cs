using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FatigueDamageCardUI : UIControllerBase
{
	[AutoBind("./CardItemDummy/SearchGodCardPrefab/CostGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_costGroup;

	[AutoBind("./CardItemDummy/SearchGodCardPrefab/CheckButton", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_checkButton;

	[AutoBind("./CardItemDummy/SearchGodCardPrefab/NewImage", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_newImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./CardItemDummy/SearchGodCardPrefab/HunFuSanJinGroup/DescriptionGroup/RightGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desText;

	[AutoBind("./CardItemDummy/SearchGodCardPrefab/CategoryStateChange", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_categoryStateChange;

	[AutoBind("./CardItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_cardItemDummy;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/CardFxLongCardUIPrefab.prefab";

	public static FatigueDamageCardUI Create(Transform _1)
	{
		return GameObjectUtility.AddControllerToGameObject<FatigueDamageCardUI>(Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/CardFxLongCardUIPrefab.prefab"), _1));
	}

	public void RefreshUI(int _1)
	{
		m_mainUIState.SetToUIStateExtra("Normal", true);
		m_categoryStateChange.SetToUIStateExtra("HuanShowSanJin", true);
		m_desText.text = string.Format(StringTableId.StringTableId_BattleCardFatigueDamageDesc2.GetString(), _1.ToString());
	}
}
