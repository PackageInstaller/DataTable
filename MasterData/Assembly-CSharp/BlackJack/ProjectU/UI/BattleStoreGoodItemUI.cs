using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleStoreGoodItemUI : UIControllerBase
{
	public int m_goodId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./ScrollText/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollView;

	[AutoBind("./ScrollText/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desText;

	[AutoBind("./ItemIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemIconImage;

	[AutoBind("./ItemNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemNameText;

	[AutoBind("./ItemValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCostText;

	[AutoBind("./ItemCount", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCount;

	[AutoBind("./AddListButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addListButton;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityUIState;

	[AutoBind("./ValueIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyIconImage;

	public void RefreshUI(int p1, int p2)
	{
		try
		{
			m_goodId = p1;
			m_mainUIState.SetToUIStateExtra((p2 <= 0) ? "Seldout" : "Normal", p2: true);
			m_scrollView.ScrollToTop();
			ConfigDataBattleStoreItemInfo configDataBattleStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataBattleStoreItemInfo(p1);
			m_desText.text = configDataBattleStoreItemInfo.Desc;
			m_itemIconImage.sprite = AssetUtility.GetSprite(configDataBattleStoreItemInfo.Icon);
			m_itemNameText.text = configDataBattleStoreItemInfo.Name;
			m_itemCount.text = p2.ToString();
			m_itemCostText.text = configDataBattleStoreItemInfo.NeedBufLevel.ToString();
			m_qualityUIState.SetToUIStateExtra(UIUtility.GetRarityStateName(configDataBattleStoreItemInfo.Rarity), p2: true);
			m_currencyIconImage.sprite = AssetUtility.GetSprite(BattleStoreHelper.GetBattleStoreCurrencyIcon());
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}
}
