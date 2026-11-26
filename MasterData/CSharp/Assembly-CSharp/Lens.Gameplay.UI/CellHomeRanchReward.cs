using System;
using System.Collections;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellHomeRanchReward : UIModule
{
	protected const string IMG_ITEM = "img_item";

	protected const string IMG_FRAME_DARK = "img_frameDark";

	protected const string IMG_BG_QUALITY = "img_bgQuality";

	protected const string TXT_NUM = "txt_num";

	protected const string ON_CLICK_GET_REWARD = "onClick_getReward";

	protected const string ACTIVE_NONE_REWARD = "active_noneReward";

	protected const string ACTIVE_TXT_NUM = "active_txtNum";

	protected const string ACTIVE_IMG_NONE_REWARD = "active_imgNoneReward";

	protected const string LIST_STAR = "list_star";

	protected LImageBinderWrap<string> m_imgItem;

	protected LImageBinderWrap<string> m_imgFrameDark;

	protected LImageBinderWrap<string> m_imgBgQuality;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LButtonBinderWrap<UnityAction> m_onClickGetReward;

	protected GameObjectBinderWrapBool m_activeNoneReward;

	protected GameObjectBinderWrapBool m_activeTxtNum;

	protected GameObjectBinderWrapBool m_activeImgNoneReward;

	protected LListBinderModuleWrap<CellStar> m_listStar;

	protected const string TRANS_BTN = "trans_btn";

	protected const string ITEM_DARKEN = "item_darken";

	protected const string ITEM_DARKEN_BG = "item_darkenBg";

	protected RectTransform m_transBtn;

	protected UIDarkenSafeHelper m_itemDarken;

	protected UIDarkenSafeHelper m_itemDarkenBg;

	private const string DarkBgPath = "Assets/ResourcesAssets/UI/Atlas/CommonItem/tex_common_bg_quality_dark_0{0}.png";

	private int m_ItemId;

	private uint m_ItemNum;

	private uint m_ItemType;

	private Coroutine m_ScaleValidCoroutine;

	public int m_Index { get; private set; }

	public event Action<CellHomeRanchReward> onScaleValid;

	public override void BindComponent()
	{
		base.BindComponent();
		m_transBtn = bind.GetComponent<RectTransform>("trans_btn");
		m_itemDarken = bind.GetComponent<UIDarkenSafeHelper>("item_darken");
		m_itemDarkenBg = bind.GetComponent<UIDarkenSafeHelper>("item_darkenBg");
		m_imgItem = new LImageBinderWrap<string>("img_item", bind);
		m_imgFrameDark = new LImageBinderWrap<string>("img_frameDark", bind);
		m_imgBgQuality = new LImageBinderWrap<string>("img_bgQuality", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_onClickGetReward = new LButtonBinderWrap<UnityAction>("onClick_getReward", bind);
		m_activeNoneReward = new GameObjectBinderWrapBool("active_noneReward", bind);
		m_activeTxtNum = new GameObjectBinderWrapBool("active_txtNum", bind);
		m_activeImgNoneReward = new GameObjectBinderWrapBool("active_imgNoneReward", bind);
		m_listStar = new LListBinderModuleWrap<CellStar>("list_star", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listStar.Dispose();
	}

	public override void Created()
	{
		m_onClickGetReward.Add = OnClickGetReward;
		if (!CheckBtnParentScaleValid())
		{
			if (m_ScaleValidCoroutine != null)
			{
				uiBinding.StopCoroutine(m_ScaleValidCoroutine);
			}
			m_ScaleValidCoroutine = uiBinding.StartCoroutine(DelayInvokeScaleValid());
		}
	}

	public override void Destroy()
	{
		if (m_ScaleValidCoroutine != null && uiBinding != null)
		{
			uiBinding.StopCoroutine(m_ScaleValidCoroutine);
			m_ScaleValidCoroutine = null;
		}
		onScaleValid = null;
		base.Destroy();
	}

	private void OnClickGetReward()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("itemType", m_ItemType);
		luaOptions.Set("itemId", m_ItemId);
		UIManager.Open("pageInfoTip", luaOptions);
	}

	public void RefreshView(int idx, int itemType, int itemId, uint itemNum, bool preview)
	{
		m_Index = idx;
		if (m_ItemNum == itemNum && m_ItemId == itemId)
		{
			return;
		}
		m_ItemType = (uint)itemType;
		m_ItemId = itemId;
		m_ItemNum = itemNum;
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(itemType, itemId);
		int itemQuality = WorldAdapter.GetItemQuality(itemType, itemId);
		if (itemConfig.icon != null && itemConfig.icon.Length > 0)
		{
			m_imgItem.Value = itemConfig.icon;
		}
		m_imgBgQuality.Value = StringTool.Format("Assets/ResourcesAssets/UI/Atlas/CommonItem/tex_common_bg_quality_dark_0{0}.png", itemQuality + 1);
		m_listStar.Count = AzurWorld.ItemMgr.GetItemGrade(itemType, itemId);
		if (preview)
		{
			m_activeTxtNum.Value = false;
			m_itemDarken.ResetColors();
			m_itemDarkenBg.ResetColors();
			return;
		}
		if (itemNum == 0)
		{
			m_itemDarken.SetGray();
			m_itemDarkenBg.SetGray();
		}
		else
		{
			m_itemDarken.ResetColors();
			m_itemDarkenBg.ResetColors();
		}
		m_activeTxtNum.Value = itemNum != 0;
		m_activeTxtNum.Value = true;
		m_txtNum.Value = $"{itemNum}";
	}

	private bool CheckBtnParentScaleValid()
	{
		if (m_transBtn != null)
		{
			return !UINavigationBinding.NavigationBindingConfig.HasZeroScaleParent(m_transBtn);
		}
		return false;
	}

	private IEnumerator DelayInvokeScaleValid()
	{
		yield return new WaitUntil(CheckBtnParentScaleValid);
		onScaleValid?.Invoke(this);
	}
}
