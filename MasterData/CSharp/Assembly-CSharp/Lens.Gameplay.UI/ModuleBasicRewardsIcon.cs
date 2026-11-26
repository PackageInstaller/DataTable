using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleBasicRewardsIcon : UIModule
{
	protected const string ON_CLICK = "onClick";

	protected const string IMG_ICON = "img_icon";

	protected const string TXT_NUM = "txt_num";

	protected const string ACTIVE_NUM = "active_num";

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected GameObjectBinderWrapBool m_activeNum;

	protected const string IMG_BG = "img_bg";

	protected LImage m_imgBg;

	private int m_itemType;

	private int m_itemId;

	private ulong m_guid;

	private readonly int m_rarityPurple = 3;

	private readonly int m_rarityGold = 4;

	private readonly string m_bgPurplePath = "EVENTS_REWARDS_GUIDE_BG_PURPLE";

	private readonly string m_bgGoldPath = "EVENTS_REWARDS_GUIDE_BG_YELLOW";

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgBg = bind.GetComponent<LImage>("img_bg");
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_activeNum = new GameObjectBinderWrapBool("active_num", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnBtnClick;
	}

	public void SetData(int itemType, int itemId, int itemNum, ulong guid = 0uL)
	{
		m_itemType = itemType;
		m_itemId = itemId;
		m_guid = guid;
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(itemType, itemId);
		if (itemConfig == null)
		{
			return;
		}
		string value = itemConfig.icon;
		if (itemType == 9)
		{
			TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(itemId);
			if (data != null)
			{
				string[] icon = data.icon;
				if (icon != null && icon.Length > 0 && !string.IsNullOrEmpty(data.icon[0]))
				{
					value = data.icon[0];
				}
			}
		}
		m_imgIcon.Value = value;
		string text = null;
		switch (itemType)
		{
		case 1:
		{
			TDHero data2 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(itemId);
			if (data2 != null)
			{
				text = GetRarityBgPath(data2.rarity);
			}
			break;
		}
		case 41:
			text = GetRarityBgPath(itemConfig.quality);
			break;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = m_imgBg.originalImagePath;
		}
		m_imgBg.LoadSprite(text, isAtlas: false);
		bool flag = itemNum > 0;
		m_activeNum.Value = flag;
		if (flag)
		{
			m_txtNum.Value = DataNumUtil.GetNumString(itemNum);
		}
	}

	private void OnBtnClick()
	{
		if (m_itemType == 1)
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("heroIdList", BuildLuaArray(m_itemId));
			luaOptions.table.Set("pageType", 2);
			UIManager.Open("pageHero", luaOptions);
		}
		else if (m_itemType == 15)
		{
			UIManager.Open("pageAccessoryInfoTipLarge", new PageAccessoryInfoTipLargeParams
			{
				guid = (int)m_guid,
				itemId = m_itemId,
				scrollToAccess = false
			});
		}
		else if (m_itemType == 9)
		{
			LuaUIOptions luaOptions2 = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions2.table.Set("soulEssenceGuid", m_itemId);
			UIManager.Open("pageSoulEssencePreview", luaOptions2);
		}
		else
		{
			LuaShitManager.L_ItemTplManager.DoAction<int, int, ulong, LuaTable, bool>("showInfoTip", m_itemType, m_itemId, m_guid, null, t5: false);
		}
	}

	private LuaTable BuildLuaArray(int value)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set(1, value);
		return luaTable;
	}

	private string GetRarityBgPath(int rarity)
	{
		if (rarity == m_rarityPurple)
		{
			return WorldAdapter.GetGameTblData(m_bgPurplePath);
		}
		if (rarity == m_rarityGold)
		{
			return WorldAdapter.GetGameTblData(m_bgGoldPath);
		}
		return null;
	}
}
