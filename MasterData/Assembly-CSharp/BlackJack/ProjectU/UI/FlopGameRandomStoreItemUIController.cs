using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameRandomStoreItemUIController : UIControllerBase
{
	public FlopGameRandomStoreUITask.RandomStoreItemData m_data;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buttonEx;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("./ItemIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemIconImage;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./ItemNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemNameText;

	[AutoBind("./ValueIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyIconImage;

	[AutoBind("./ItemValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currencyValueText;

	[AutoBind("./Discount", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_discountObj;

	[AutoBind("./Discount/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_discountText;

	[AutoBind("./ItemCount", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCount;

	protected override void OnBindFiledsCompleted()
	{
	}

	public void InitItem(FlopGameRandomStoreUITask.RandomStoreItemData _1)
	{
		m_data = _1;
		m_itemNameText.text = ConfigDataUtils._0024kGb(m_data.Config.NameStrKey);
		m_itemCount.text = m_data.Config.Count.ToString();
		UIUtility.SetItemIcon(m_itemIconImage, m_data.Config.ItemId, m_data.Config.ItemType);
		int itemRarity = (int)UIUtility.GetItemRarity(m_data.Config.ItemId, m_data.Config.ItemType);
		if (itemRarity >= 1)
		{
			m_qualityImage.SetActiveSafely(_1: true);
			m_qualityImage.SetSpriteSafely(AssetUtility.GetSprite(ConstDefine.StoreItemRarityBg[itemRarity - 1]));
		}
		else
		{
			m_qualityImage.SetActiveSafely(_1: false);
		}
		int num = GameStaticVar.gamePlayer._0024NWD();
		m_discountObj.SetActiveSafely(num < 100);
		m_discountText.text = ((float)num / 10f).ToString();
		foreach (ItemInfo needItem in m_data.Config.NeedItems)
		{
			UIUtility.SetItemIcon(m_currencyIconImage, needItem.ItemId, needItem.ItemType);
			m_currencyValueText.text = Mathf.FloorToInt((float)(needItem.Count * num) / 100f).ToString();
		}
		UpdateView();
	}

	public void UpdateView()
	{
		m_stateController.SetToUIStateExtra(m_data.IsSellOut ? "Seldout" : "Normal");
	}
}
