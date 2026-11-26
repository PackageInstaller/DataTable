using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ShopSumTabGroupItem : ShopTabItemBase
{
	protected const string TXT_TITLE = "txt_Title";

	protected const string TAB_ID = "tab_Id";

	protected const string ACTIVE_LOCK = "Active_Lock";

	protected const string ONCLICK_LOCK = "Onclick_LOCK";

	protected const string COLOR_IMG_BG = "Color_ImgBg";

	protected const string IMG_ICON = "img_icon";

	protected const string TXT_SELECT_TITLE = "txt_selectTitle";

	protected const string ACTIVE_SELECT_TITLE = "active_selectTitle";

	protected const string ACTIVE_TITLE = "active_title";

	protected const string COLOR_ICON_IMG = "color_iconImg";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTabItemBinderWrapInt m_tabId;

	protected GameObjectBinderWrapBool m_activeLock;

	protected new LButtonBinderWrap<UnityAction> m_onclickLock;

	protected LImageBinderWrapColor m_colorImgBg;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectTitle;

	protected GameObjectBinderWrapBool m_activeSelectTitle;

	protected GameObjectBinderWrapBool m_activeTitle;

	protected LImageBinderWrapColor m_colorIconImg;

	protected const string REDDOT_NORMAL = "reddotNormal";

	protected const string REDDOT_NEW = "reddotNew";

	protected const string ANIM_TAB_SELECT_STATE_CHANGE = "ANIM_TabSelectStateChange";

	protected const string RECT_TRANSFORM = "rectTransform";

	protected const string UI_DARKEN_SAFE_HELP = "uiDarkenSafeHelp";

	protected const string L_TAB_ITEM = "lTabItem";

	protected const string PROGRESS_TMP = "progressTMP";

	protected RectTransform m_reddotNormal;

	protected RectTransform m_reddotNew;

	protected new Animator m_animTabSelectStateChange;

	protected RectTransform m_rectTransform;

	protected UIDarkenSafeHelper m_uiDarkenSafeHelp;

	protected new LTabItem m_lTabItem;

	protected LTextMeshProUGUI m_progressTMP;

	private string m_boundReddotKey;

	public int SumTabId { get; protected set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotNormal = bind.GetComponent<RectTransform>("reddotNormal");
		m_reddotNew = bind.GetComponent<RectTransform>("reddotNew");
		m_animTabSelectStateChange = bind.GetComponent<Animator>("ANIM_TabSelectStateChange");
		m_rectTransform = bind.GetComponent<RectTransform>("rectTransform");
		m_uiDarkenSafeHelp = bind.GetComponent<UIDarkenSafeHelper>("uiDarkenSafeHelp");
		m_lTabItem = bind.GetComponent<LTabItem>("lTabItem");
		m_progressTMP = bind.GetComponent<LTextMeshProUGUI>("progressTMP");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_Title", bind);
		m_tabId = new LTabItemBinderWrapInt("tab_Id", bind);
		m_activeLock = new GameObjectBinderWrapBool("Active_Lock", bind);
		m_onclickLock = new LButtonBinderWrap<UnityAction>("Onclick_LOCK", bind);
		m_colorImgBg = new LImageBinderWrapColor("Color_ImgBg", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtSelectTitle = new LTextMeshProUGUIBinderWrap<string>("txt_selectTitle", bind);
		m_activeSelectTitle = new GameObjectBinderWrapBool("active_selectTitle", bind);
		m_activeTitle = new GameObjectBinderWrapBool("active_title", bind);
		m_colorIconImg = new LImageBinderWrapColor("color_iconImg", bind);
	}

	public override void Created()
	{
		base.Created();
	}

	public override void OnClose()
	{
		base.OnClose();
		RemoveRedDots();
	}

	public virtual void InitData(int sumTabId)
	{
		RemoveRedDots();
		SumTabId = sumTabId;
		m_tabId.Value = sumTabId;
		if (StoreManager.GetStore<ShopStore>().IsShopMall(sumTabId))
		{
			TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(sumTabId, showErrorTips: false);
			SetIcon(data.icon);
			string value = ((!string.IsNullOrEmpty(data.shopName.value)) ? data.shopName.value : TDWordsTable.Get("cell_shop_sum_tab_1", sumTabId));
			m_txtTitle.Value = value;
			m_txtSelectTitle.Value = value;
		}
		else
		{
			TDShop data2 = TDBaseTable<TDShopTable, TDShop, int>.GetData(sumTabId, showErrorTips: false);
			if (data2.rowOffset != 0)
			{
				SetIcon(data2.icon);
			}
			string value2 = ((data2.rowOffset != 0) ? data2.shopName.ToString() : TDWordsTable.Get("cell_shop_sum_tab_2", sumTabId));
			m_txtTitle.Value = value2;
			m_txtSelectTitle.Value = value2;
		}
		SetRedDots();
	}

	protected void SetIcon(string[] icon)
	{
		if (icon != null && icon.Length != 0 && !string.IsNullOrEmpty(icon[0]))
		{
			m_imgIcon.Value = icon[0];
		}
	}

	protected virtual void SetRedDots()
	{
		ShopStore store = StoreManager.GetStore<ShopStore>();
		if (IsNeedShowReddot(store))
		{
			string sumTabReddotKey = store.GetSumTabReddotKey(SumTabId);
			RedDotRenderConfig config = new RedDotRenderConfig(m_reddotNew.gameObject);
			AzurWorld.RedDotMgr.BindRedDotRenderer(sumTabReddotKey, config);
			m_boundReddotKey = sumTabReddotKey;
		}
		else
		{
			m_boundReddotKey = null;
			if (m_reddotNew != null)
			{
				m_reddotNew.gameObject.SetActive(value: false);
			}
		}
	}

	protected virtual void RemoveRedDots()
	{
		if (!string.IsNullOrEmpty(m_boundReddotKey))
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_boundReddotKey);
			m_boundReddotKey = null;
		}
		if (m_reddotNew != null)
		{
			m_reddotNew.gameObject.SetActive(value: false);
		}
	}

	private bool IsNeedShowReddot(ShopStore shopStore)
	{
		if (!shopStore.IsShopMall(SumTabId))
		{
			return shopStore.IsNonMallShopNeedShowReddot(SumTabId);
		}
		return shopStore.IsShopNeedShowReddot(SumTabId);
	}

	public void RefreshChosen(int sumTabId)
	{
		bool flag = sumTabId == SumTabId;
		m_activeSelectTitle.Value = flag;
		m_activeTitle.Value = !flag;
		ColorUtility.TryParseHtmlString("#dfd8be", out var color);
		ColorUtility.TryParseHtmlString("#fff7df", out var color2);
		m_colorIconImg.Value = (flag ? color2 : color);
	}
}
