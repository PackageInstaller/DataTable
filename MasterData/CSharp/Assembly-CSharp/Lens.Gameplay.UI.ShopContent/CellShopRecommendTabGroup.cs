using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;

namespace Lens.Gameplay.UI.ShopContent;

public class CellShopRecommendTabGroup : ShopSumTabGroupItem
{
	private string m_cacheNewRedDotStr;

	private bool m_isReddot;

	private ShopStore m_shopStore => StoreManager.GetStore<ShopStore>();

	public override void InitData(int sumTabId)
	{
		SumTabId = sumTabId;
		m_tabId.Value = sumTabId;
		TDMallShopRecommend data = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(SumTabId);
		string value = $"Recommend_{sumTabId}";
		if (data != null)
		{
			m_isReddot = data.redDots > 0;
			value = data.name.ToString();
			SetIcon(data.icon);
		}
		m_txtTitle.Value = value;
		m_txtSelectTitle.Value = value;
		SetRedDots();
	}

	public override void OnClose()
	{
		SetTabGroup(null);
		base.OnClose();
		RemoveRedDots();
	}

	protected override void SetRedDots()
	{
		if (!m_isReddot)
		{
			RemoveRedDots();
			return;
		}
		m_cacheNewRedDotStr = m_shopStore.GetRecommendTabNewReddotKey(SumTabId);
		AzurWorld.RedDotMgr.RegistRedDot(m_cacheNewRedDotStr, CheckRedDotNew, isRefresh: true);
		AzurWorld.RedDotMgr.BindRedDotRenderer(m_cacheNewRedDotStr, new RedDotRenderConfig(m_reddotNew.gameObject));
	}

	protected override void RemoveRedDots()
	{
		if (m_cacheNewRedDotStr != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_cacheNewRedDotStr);
		}
		m_cacheNewRedDotStr = null;
	}

	public bool CheckRedDotNew(RedDotNode node)
	{
		if (m_shopStore.CheckRecommendTabRedDotNew(SumTabId))
		{
			return m_isReddot;
		}
		return false;
	}
}
