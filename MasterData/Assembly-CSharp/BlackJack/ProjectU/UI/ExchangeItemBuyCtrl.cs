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

	public void Show(ExchangeStoreItem _1, ItemUIInfo _1, int _1)
	{
		m_maxCount = _1;
		if (m_txtItemDes != null)
		{
			string desc = _1.m_desc;
			if (m_txtItemDes is UnderscoreLinkText)
			{
				((UnderscoreLinkText)m_txtItemDes).SetContentText(desc);
			}
			else
			{
				m_txtItemDes.text = UnderscoreLinkText.ReplaceLink(desc);
			}
		}
		if (_1._0024ohb() == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel || _1._0024ohb() == StoreItemUnlockType.StoreItemUnlockType_WayPointEvent)
		{
			m_btnBuy.SetActiveSafely(_1: false);
		}
		else
		{
			m_btnBuy.SetActiveSafely(_1: true);
		}
		UpdatePrice();
	}

	public void Show(FixedStoreItem _1, ItemUIInfo _1, int _1)
	{
		m_maxCount = _1;
		string desc = _1.m_desc;
		if (m_txtItemDes is UnderscoreLinkText)
		{
			((UnderscoreLinkText)m_txtItemDes).SetContentText(desc);
		}
		else
		{
			m_txtItemDes.text = UnderscoreLinkText.ReplaceLink(desc);
		}
		m_btnBuy.SetActiveSafely(_1: true);
		UpdatePrice();
	}

	public void UpdatePrice()
	{
		_ = GameManager.Instance.PlayerContext;
		m_buyState.ShowBuyState(m_maxCount > 0);
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		UIUtility.OnContentLinkTextClick(_1, _1, m_txtItemDes.gameObject);
	}
}
