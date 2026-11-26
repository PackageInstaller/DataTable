using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ShopTabGroupItem : ShopTabItemBase
{
	protected const string TXT_TITLE = "txt_Title";

	protected const string TAB_ID = "tab_Id";

	protected const string ACTIVE_LOCK = "Active_Lock";

	protected const string COLOR_IMG_BG = "Color_ImgBg";

	protected const string TXT_UN_SELECT_REC_TITLE = "txt_unSelectRecTitle";

	protected const string TXT_INDEX_REC_UNSELECT = "txt_indexRecUnselect";

	protected const string TXT_INDEX_SELECT = "txt_indexSelect";

	protected const string ACTIVE_REC_TITLE = "active_recTitle";

	protected const string ACTIVE_TITLE = "active_title";

	protected const string TXT_INDEX_UN_SELECT = "txt_indexUnSelect";

	protected const string TXT_UN_SELECT_TITLE = "txt_unSelectTitle";

	protected const string IMG_SELECT_ICON = "img_selectIcon";

	protected const string IMG_UNSELECT_ICON = "img_unselectIcon";

	protected const string IMG_REC_UNSELECT_ICON = "img_recUnselectIcon";

	protected const string ACTIVE_LINE = "active_line";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTabItemBinderWrapInt m_tabId;

	protected GameObjectBinderWrapBool m_activeLock;

	protected LImageBinderWrapColor m_colorImgBg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnSelectRecTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtIndexRecUnselect;

	protected LTextMeshProUGUIBinderWrap<string> m_txtIndexSelect;

	protected GameObjectBinderWrapBool m_activeRecTitle;

	protected GameObjectBinderWrapBool m_activeTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtIndexUnSelect;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnSelectTitle;

	protected LImageBinderWrap<string> m_imgSelectIcon;

	protected LImageBinderWrap<string> m_imgUnselectIcon;

	protected LImageBinderWrap<string> m_imgRecUnselectIcon;

	protected GameObjectBinderWrapBool m_activeLine;

	protected const string REDDOT_NORMAL = "reddotNormal";

	protected const string REDDOT_NEW = "reddotNew";

	protected const string ANIM_TAB_SELECT_STATE_CHANGE = "ANIM_TabSelectStateChange";

	protected const string RECT_TRANSFORM = "rectTransform";

	protected const string UI_DARKEN_SAFE_HELP = "uiDarkenSafeHelp";

	protected const string L_TAB_ITEM = "lTabItem";

	protected const string PROGRESS_TMP = "progressTMP";

	protected RectTransform m_reddotNormal;

	protected RectTransform m_reddotNew;

	protected new Component m_animTabSelectStateChange;

	protected RectTransform m_rectTransform;

	protected UIDarkenSafeHelper m_uiDarkenSafeHelp;

	protected new LTabItem m_lTabItem;

	protected Component m_progressTMP;

	public int ShopGroupId { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotNormal = bind.GetComponent<RectTransform>("reddotNormal");
		m_reddotNew = bind.GetComponent<RectTransform>("reddotNew");
		m_animTabSelectStateChange = bind.GetComponent<Component>("ANIM_TabSelectStateChange");
		m_rectTransform = bind.GetComponent<RectTransform>("rectTransform");
		m_uiDarkenSafeHelp = bind.GetComponent<UIDarkenSafeHelper>("uiDarkenSafeHelp");
		m_lTabItem = bind.GetComponent<LTabItem>("lTabItem");
		m_progressTMP = bind.GetComponent<Component>("progressTMP");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_Title", bind);
		m_tabId = new LTabItemBinderWrapInt("tab_Id", bind);
		m_activeLock = new GameObjectBinderWrapBool("Active_Lock", bind);
		m_colorImgBg = new LImageBinderWrapColor("Color_ImgBg", bind);
		m_txtUnSelectRecTitle = new LTextMeshProUGUIBinderWrap<string>("txt_unSelectRecTitle", bind);
		m_txtIndexRecUnselect = new LTextMeshProUGUIBinderWrap<string>("txt_indexRecUnselect", bind);
		m_txtIndexSelect = new LTextMeshProUGUIBinderWrap<string>("txt_indexSelect", bind);
		m_activeRecTitle = new GameObjectBinderWrapBool("active_recTitle", bind);
		m_activeTitle = new GameObjectBinderWrapBool("active_title", bind);
		m_txtIndexUnSelect = new LTextMeshProUGUIBinderWrap<string>("txt_indexUnSelect", bind);
		m_txtUnSelectTitle = new LTextMeshProUGUIBinderWrap<string>("txt_unSelectTitle", bind);
		m_imgSelectIcon = new LImageBinderWrap<string>("img_selectIcon", bind);
		m_imgUnselectIcon = new LImageBinderWrap<string>("img_unselectIcon", bind);
		m_imgRecUnselectIcon = new LImageBinderWrap<string>("img_recUnselectIcon", bind);
		m_activeLine = new GameObjectBinderWrapBool("active_line", bind);
	}

	public override void Created()
	{
		base.Created();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		RemoveRedDots();
	}

	public override void Click()
	{
		if (m_lTabItem != null)
		{
			m_lTabItem.isOn = true;
		}
	}

	protected override string GetLockMessage()
	{
		if (ShopGroupId > 0)
		{
			TDMallShopGroup data = TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(ShopGroupId, showErrorTips: false);
			if (string.IsNullOrEmpty(data._note))
			{
				return string.Empty;
			}
			return data._note;
		}
		return string.Empty;
	}

	public void InitData(int groupId, int index, bool isLast = false)
	{
		ShopGroupId = groupId;
		m_tabId.Value = groupId;
		TDMallShopGroup data = TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(groupId, showErrorTips: false);
		m_activeRecTitle.Value = data.shopType == 4;
		m_activeTitle.Value = data.shopType != 4;
		m_txtTitle.Value = data.shopGroupName?.value ?? TDWordsTable.Get("cell_shop_tab_1", groupId);
		m_txtUnSelectTitle.Value = data.shopGroupName?.value ?? TDWordsTable.Get("cell_shop_tab_2", groupId);
		m_txtUnSelectRecTitle.Value = data.shopGroupName?.value ?? TDWordsTable.Get("cell_shop_tab_3", groupId);
		if (data.icon.Length != 0 && !string.IsNullOrEmpty(data.icon[0]))
		{
			m_imgSelectIcon.Value = data.icon[0];
			m_imgUnselectIcon.Value = data.icon[0];
			m_imgRecUnselectIcon.Value = data.icon[0];
		}
		m_txtIndexUnSelect.Value = DataConst.Number2Roma.get_Item(index + 1);
		m_txtIndexSelect.Value = DataConst.Number2Roma.get_Item(index + 1);
		m_txtIndexRecUnselect.Value = DataConst.Number2Roma.get_Item(index + 1);
		m_activeLine.Value = !isLast;
		UpdateRedDots();
	}

	private void UpdateRedDots()
	{
		ShopStore store = StoreManager.GetStore<ShopStore>();
		if (store.IsShopGroupNeedShowReddot(ShopGroupId))
		{
			string mainTabReddotKey = store.GetMainTabReddotKey(ShopGroupId);
			RedDotRenderConfig config = new RedDotRenderConfig(m_reddotNew.gameObject);
			AzurWorld.RedDotMgr.BindRedDotRenderer(mainTabReddotKey, config);
		}
	}

	private void RemoveRedDots()
	{
		ShopStore store = StoreManager.GetStore<ShopStore>();
		if (store.IsShopGroupNeedShowReddot(ShopGroupId))
		{
			string mainTabReddotKey = store.GetMainTabReddotKey(ShopGroupId);
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(mainTabReddotKey);
		}
	}
}
