using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleStoreRecipeItemUI : UIControllerBase
{
	public int m_goodId;

	public int m_index;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./ItemIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemIconImage;

	[AutoBind("./TextBGGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./ItemNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCostText;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityUIState;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyIconImage;

	public void RefreshUI(int p1, int p2)
	{
		m_goodId = p1;
		m_index = p2;
		ConfigDataBattleStoreItemInfo configDataBattleStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataBattleStoreItemInfo(p1);
		m_itemIconImage.sprite = AssetUtility.GetSprite(configDataBattleStoreItemInfo.Icon);
		m_nameText.text = configDataBattleStoreItemInfo.Name;
		m_itemCostText.text = configDataBattleStoreItemInfo.NeedBufLevel.ToString();
		m_qualityUIState.SetToUIStateExtra(UIUtility.GetRarityStateName(configDataBattleStoreItemInfo.Rarity), p2: true);
		m_currencyIconImage.sprite = AssetUtility.GetSprite(BattleStoreHelper.GetBattleStoreCurrencyIcon());
	}
}
