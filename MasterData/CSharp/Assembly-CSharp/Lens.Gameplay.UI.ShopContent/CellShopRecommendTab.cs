using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class CellShopRecommendTab : UIModule
{
	private const string ACTIVE_NORMAL = "active_normal";

	private const string ACTIVE_SELECT = "active_select";

	private const string ACTIVE_TAG = "active_tag";

	private const string TXT_NORMAL_NAME = "txt_normal_name";

	private const string TXT_SELECT_NAME = "txt_select_name";

	private const string ACTIVE_REDDOT = "active_reddot";

	private const string BTN_CLICK = "btnClick";

	private GameObjectBinderWrapBool m_activeNormal;

	private GameObjectBinderWrapBool m_activeSelect;

	private GameObjectBinderWrapBool m_activeTag;

	private LTextMeshProUGUIBinderWrap<string> m_txtNormalName;

	private LTextMeshProUGUIBinderWrap<string> m_txtSelectName;

	private GameObjectBinderWrapBool m_activeReddot;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private const string CELL_SHOP_TAG = "cellShopTag";

	private const string REDDOT_NEW = "reddotNew";

	private RectTransform m_cellShopTag;

	private ShopTagItem m_shopTagItem;

	private RectTransform m_reddotNew;

	private int m_recommendId;

	private bool m_isSelected;

	private string m_cacheNewRedDotStr;

	private bool m_isReddot;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellShopTag = bind.GetComponent<RectTransform>("cellShopTag");
		m_reddotNew = bind.GetComponent<RectTransform>("reddotNew");
		m_activeNormal = new GameObjectBinderWrapBool("active_normal", bind);
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_activeTag = new GameObjectBinderWrapBool("active_tag", bind);
		m_txtNormalName = new LTextMeshProUGUIBinderWrap<string>("txt_normal_name", bind);
		m_txtSelectName = new LTextMeshProUGUIBinderWrap<string>("txt_select_name", bind);
		m_activeReddot = new GameObjectBinderWrapBool("active_reddot", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btnClick", bind);
		m_shopTagItem = AddModule<ShopTagItem, GameObject>(this, m_cellShopTag?.gameObject);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		RemoveModule<ShopTagItem>();
		m_shopTagItem = null;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void Created()
	{
		m_btnClick.Add = OnClickBtn;
		Refresh();
	}

	private void OnClickBtn()
	{
		ShopRecommendTabEventArgs e = ClassManager.Get<ShopRecommendTabEventArgs>();
		e.recommendId = m_recommendId;
		Emit(EModuleShopRecommendEvent.TabChanged, (BaseModuleEventArgs)e);
		ClassManager.Free(e);
		ClearRedNew();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnClick.Remove = OnClickBtn;
		RemoveRedDots();
	}

	private void Refresh()
	{
		RefreshBaseInfo();
		RefreshSelectedState();
	}

	private void RefreshBaseInfo()
	{
		if (bind == null || m_recommendId <= 0)
		{
			return;
		}
		TDMallShopRecommend data = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(m_recommendId);
		if (!(data == null))
		{
			m_isReddot = data.redDots > 0;
			m_txtNormalName.Value = data.name.ToString();
			m_txtSelectName.Value = data.name.ToString();
			m_activeTag.Value = false;
			m_activeReddot.Value = m_isReddot;
			if (data.specialTips.Count > 0)
			{
				m_shopTagItem.SetTagType(data.specialTips.get_Item(0), (data.specialTips.Count > 1) ? data.specialTips.get_Item(1) : null);
			}
		}
	}

	public void SetCellData(int recommendId, bool isSelected)
	{
		m_recommendId = recommendId;
		m_isSelected = isSelected;
		Refresh();
		UpdateRedDots();
	}

	public void SetSelected(bool isSelected)
	{
		m_isSelected = isSelected;
		RefreshSelectedState();
		if (m_isSelected)
		{
			ClearRedNew();
		}
	}

	private void RefreshSelectedState()
	{
		if (bind != null)
		{
			m_activeNormal.Value = !m_isSelected;
			m_activeSelect.Value = m_isSelected;
		}
	}

	public int GetRecommendId()
	{
		return m_recommendId;
	}

	private void UpdateRedDots()
	{
		if (!m_isReddot)
		{
			RemoveRedDots();
			return;
		}
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		m_cacheNewRedDotStr = string.Format("{0}_{1}_{2}", "ShopRecommendNew", m_recommendId, myPlayerId);
		AzurWorld.RedDotMgr.RegistRedDot(m_cacheNewRedDotStr, CheckRedDotNew, isRefresh: true);
		AzurWorld.RedDotMgr.BindRedDotRenderer(m_cacheNewRedDotStr, new RedDotRenderConfig(m_reddotNew.gameObject));
	}

	private void RemoveRedDots()
	{
		if (m_cacheNewRedDotStr != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_cacheNewRedDotStr);
		}
		m_cacheNewRedDotStr = null;
	}

	public bool CheckRedDotNew(RedDotNode node)
	{
		if (!PlayerPrefsUtility.HasKey(m_cacheNewRedDotStr))
		{
			return m_isReddot;
		}
		return false;
	}

	private void ClearRedNew()
	{
		if (m_cacheNewRedDotStr != null && m_isReddot)
		{
			PlayerPrefsUtility.SetString(m_cacheNewRedDotStr, "1");
			AzurWorld.RedDotMgr.RefreshRedDot(m_cacheNewRedDotStr);
		}
	}
}
