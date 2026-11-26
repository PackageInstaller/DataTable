using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellFurnitureShopGoodsItem : UIModule
{
	private const string IMG_QUALITY = "img_quality";

	private const string IMG_FURNITURE_ICON = "img_furnitureIcon";

	private const string MODULE_TAG = "module_tag";

	private const string TXT_ITEM_NAME = "txt_item_name";

	private const string BTN_CLICK = "btn_click";

	private LImageBinderWrap<string> m_imgQuality;

	private LImageBinderWrap<string> m_imgFurnitureIcon;

	private UIBindingBinderWrap<CellFurnitureItemTag> m_moduleTag;

	private LTextMeshProUGUIBinderWrap<string> m_txtItemName;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private readonly Dictionary<int, string> qualityIconTable = new Dictionary<int, string>
	{
		{ 2, "UI/Page/HomeFurnitureShop/tex_home_furniture_shop_bg_exchange_05.png" },
		{ 3, "UI/Page/HomeFurnitureShop/tex_home_furniture_shop_bg_exchange_07.png" },
		{ 4, "UI/Page/HomeFurnitureShop/tex_home_furniture_shop_bg_exchange_06.png" }
	};

	private RewardData m_rewardData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgQuality = new LImageBinderWrap<string>("img_quality", bind);
		m_imgFurnitureIcon = new LImageBinderWrap<string>("img_furnitureIcon", bind);
		m_moduleTag = new UIBindingBinderWrap<CellFurnitureItemTag>("module_tag", bind, this);
		m_txtItemName = new LTextMeshProUGUIBinderWrap<string>("txt_item_name", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleTag.Dispose();
	}

	public override void Created()
	{
		m_btnClick.Add = OnBtnClick;
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	private void OnBtnClick()
	{
		if (m_rewardData.itemId != 0)
		{
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", m_rewardData.itemType, m_rewardData.itemId);
		}
	}

	public void SetCellData(RewardData data)
	{
		m_rewardData = data;
		Refresh();
	}

	private void Refresh()
	{
		if (bind != null && m_rewardData.itemId != 0)
		{
			int itemId = m_rewardData.itemId;
			int itemType = m_rewardData.itemType;
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(itemType, itemId);
			int type = TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(itemId).type;
			if (qualityIconTable.TryGetValue(itemConfig.quality, out var value))
			{
				m_imgQuality.Value = value;
			}
			m_txtItemName.Value = itemConfig.name;
			m_imgFurnitureIcon.Value = itemConfig.icon;
			m_moduleTag.Value.SetInteractType(type);
		}
	}
}
