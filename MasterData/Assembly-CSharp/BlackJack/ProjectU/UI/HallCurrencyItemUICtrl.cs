using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HallCurrencyItemUICtrl : UIControllerBase
{
	private bool m_isShowMaxCount;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./ClickAreaButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clickAreaButton;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	public int ItemId { get; private set; }

	public ItemType ItemType { get; private set; }

	public CurrencyItemType CurrencyItemType { get; private set; }

	public void ShowItem(int _1, bool _1 = false)
	{
		m_isShowMaxCount = _1;
		ItemId = _1;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		ItemType = configDataItemInfo.ItemType;
		CurrencyItemType = CurrencyItemType.Item;
		ShowImpl();
	}

	private void ShowImpl()
	{
		UIUtility.SetItemIcon(m_iconImage, ItemId, ItemType);
		if ((bool)m_text)
		{
			m_text.text = (m_isShowMaxCount ? $"{BagUtilty.GetItemNum(ItemId, ItemType)}/{GameStaticVar.gamePlayer._0024iCD(ItemType, ItemId)}" : BagUtilty.GetItemNum(ItemId, ItemType).ToString());
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickAreaButton.onClick.AddListener(() =>
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(ItemType, ItemId, m_clickAreaButton.gameObject);
		});
	}
}
