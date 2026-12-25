using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ExchangeItemBuyCtrl : UIControllerBase
{
	private int m_maxCount;

	private ExchangeBuyButtonCtrl m_buyState;

	[AutoBind("./DescScorllViewList/ViewPort/Contect/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtItemDes;

	[AutoBind("./BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_btnBuy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buyState = GameObjectUtility.AddControllerToGameObject<ExchangeBuyButtonCtrl>(m_btnBuy.gameObject);
		if (m_txtItemDes is UnderscoreLinkText)
		{
			((UnderscoreLinkText)m_txtItemDes).OnLinkClick.AddListener(OnContentLinkTextClick);
		}
	}

	public void Show(ExchangeStoreItem p1, ItemUIInfo p2, int p3)
	{
		m_maxCount = p3;
		if (m_txtItemDes != null)
		{
			string desc = p2.m_desc;
			if (m_txtItemDes is UnderscoreLinkText)
			{
				((UnderscoreLinkText)m_txtItemDes).SetContentText(desc);
			}
			else
			{
				m_txtItemDes.text = UnderscoreLinkText.ReplaceLink(desc);
			}
		}
		if (p1._0024uHb() == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel || p1._0024uHb() == StoreItemUnlockType.StoreItemUnlockType_WayPointEvent)
		{
			m_btnBuy.SetActiveSafely(p2: false);
		}
		else
		{
			m_btnBuy.SetActiveSafely(p2: true);
		}
		UpdatePrice();
	}

	public void Show(FixedStoreItem p1, ItemUIInfo p2, int p3)
	{
		m_maxCount = p3;
		string desc = p2.m_desc;
		if (m_txtItemDes is UnderscoreLinkText)
		{
			((UnderscoreLinkText)m_txtItemDes).SetContentText(desc);
		}
		else
		{
			m_txtItemDes.text = UnderscoreLinkText.ReplaceLink(desc);
		}
		m_btnBuy.SetActiveSafely(p2: true);
		UpdatePrice();
	}

	public void UpdatePrice()
	{
		_ = GameManager.Instance.PlayerContext;
		m_buyState.ShowBuyState(m_maxCount > 0);
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		UIUtility.OnContentLinkTextClick(p1, p2, m_txtItemDes.gameObject);
	}
}
