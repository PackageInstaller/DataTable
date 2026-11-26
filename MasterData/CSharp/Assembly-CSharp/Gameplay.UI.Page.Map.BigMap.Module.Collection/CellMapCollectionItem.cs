using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Gameplay.UI.Page.Map.BigMap.Module.Collection;

public class CellMapCollectionItem : UIModule
{
	private const string TOGGLE_UNLOCK = "toggleUnlock";

	private const string SELECT = "select";

	private const string ON_CLICK_UNLOCK = "onClick_unlock";

	private const string COLOR_DESC_IMG = "color_descImg";

	private const string IMG_ICON = "img_icon";

	private const string STAR_LIST = "starList";

	private const string ITEM_NAME = "itemName";

	private const string ICON_BG = "iconBg";

	private const string ACTIVE_ICON_HAS_TRACK = "active_iconHasTrack";

	private const string IMG_ICON_OUTLINE = "img_icon_outline";

	private const string ON_CLICK_LOCK = "onClick_lock";

	private const string IMG_JOURNEY_TARGET = "img_journeyTarget";

	private const string ACTIVE_ICON_JOURNEY_TARGET = "active_iconJourneyTarget";

	private const string GO_SELECT_UNLOCK = "go_selectUnlock";

	private LToggleBinderWrapBool m_toggleUnlock;

	private GameObjectBinderWrapBool m_select;

	private LButtonBinderWrap<UnityAction> m_onClickUnlock;

	private LImageBinderWrapColor m_colorDescImg;

	private LImageBinderWrap<string> m_imgIcon;

	private LListBinderModuleWrap<CellBagTipStar> m_starList;

	private LTextMeshProUGUIBinderWrap<string> m_itemName;

	private LImageBinderWrap<string> m_iconBg;

	private GameObjectBinderWrapBool m_activeIconHasTrack;

	private LImageBinderWrap<string> m_imgIconOutline;

	private LButtonBinderWrap<UnityAction> m_onClickLock;

	private LImageBinderWrap<string> m_imgJourneyTarget;

	private GameObjectBinderWrapBool m_activeIconJourneyTarget;

	private GameObjectBinderWrapBool m_goSelectUnlock;

	private const string IconBgPathFormat = "UI/Atlas/BSCommon/tex_homecommontip_bg_quality_{0}.png";

	private static readonly Dictionary<int, string> s_descImgColorMap = new Dictionary<int, string>
	{
		[0] = "#b8b5acb2",
		[1] = "#5bc493b2",
		[2] = "#78a8d3b2",
		[3] = "#8886c3b2",
		[4] = "#e9b549b2"
	};

	private readonly List<bool> m_starItems = new List<bool>();

	private int m_lastStarCount = -1;

	private Action<MapCollectionItemCellData> m_onUnlockAction;

	private MapCollectionItemCellData m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleUnlock = new LToggleBinderWrapBool("toggleUnlock", bind);
		m_select = new GameObjectBinderWrapBool("select", bind);
		m_onClickUnlock = new LButtonBinderWrap<UnityAction>("onClick_unlock", bind);
		m_colorDescImg = new LImageBinderWrapColor("color_descImg", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_starList = new LListBinderModuleWrap<CellBagTipStar>("starList", bind, this);
		m_itemName = new LTextMeshProUGUIBinderWrap<string>("itemName", bind);
		m_iconBg = new LImageBinderWrap<string>("iconBg", bind);
		m_activeIconHasTrack = new GameObjectBinderWrapBool("active_iconHasTrack", bind);
		m_imgIconOutline = new LImageBinderWrap<string>("img_icon_outline", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("onClick_lock", bind);
		m_imgJourneyTarget = new LImageBinderWrap<string>("img_journeyTarget", bind);
		m_activeIconJourneyTarget = new GameObjectBinderWrapBool("active_iconJourneyTarget", bind);
		m_goSelectUnlock = new GameObjectBinderWrapBool("go_selectUnlock", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_starList.Dispose();
	}

	public override void Created()
	{
		m_starList.SetOnAddAction(OnAddStar);
		m_onClickUnlock.Add = OnClickUnlock;
		m_onClickLock.Add = OnClickLock;
	}

	public void SetDataContent(MapCollectionItemCellData data, Action<MapCollectionItemCellData> onUnlockAction = null, int index = -1)
	{
		SetDynamicState(data, onUnlockAction);
		if (m_data.itemType <= 0 || m_data.itemId <= 0 || AzurWorld.ItemMgr == null)
		{
			RefreshEmptyState();
			return;
		}
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(m_data.itemType, m_data.itemId);
		if (itemConfig == null)
		{
			RefreshEmptyState();
			return;
		}
		int num = ((itemConfig.quality > 0) ? itemConfig.quality : Mathf.Max(m_data.quality, 0));
		m_imgIcon.Value = itemConfig.icon ?? string.Empty;
		m_imgIconOutline.Value = itemConfig.icon ?? string.Empty;
		m_itemName.Value = itemConfig.name ?? string.Empty;
		m_iconBg.Value = $"UI/Atlas/BSCommon/tex_homecommontip_bg_quality_{num}.png";
		m_colorDescImg.Value = GetDescColor(num);
		SetStars(AzurWorld.ItemMgr.GetItemShowStarNum(m_data.itemType, m_data.itemId));
	}

	public void SetDataContent(MapCollectionItemCellData data, int index = -1)
	{
		SetDataContent(data, null, index);
	}

	public void setDataContent(MapCollectionItemCellData data, int index = -1)
	{
		SetDataContent(data, index);
	}

	public void SetDynamicState(MapCollectionItemCellData data, Action<MapCollectionItemCellData> onUnlockAction = null)
	{
		m_data = data ?? new MapCollectionItemCellData();
		if (onUnlockAction != null)
		{
			m_onUnlockAction = onUnlockAction;
		}
		m_toggleUnlock.Value = m_data.toggleUnlock;
		m_select.Value = m_data.select;
		m_goSelectUnlock.Value = m_data.goSelectUnlock;
		m_activeIconHasTrack.Value = m_data.activeIconHasTrack;
		m_activeIconJourneyTarget.Value = m_data.activeIconJourneyTarget;
	}

	private void RefreshEmptyState()
	{
		m_imgIcon.Value = string.Empty;
		m_imgIconOutline.Value = string.Empty;
		m_itemName.Value = string.Empty;
		m_iconBg.Value = string.Empty;
		m_colorDescImg.Value = Color.white;
		SetStars(0);
	}

	private void SetStars(int num)
	{
		if (m_lastStarCount != num)
		{
			m_lastStarCount = num;
			m_starItems.Clear();
			for (int i = 0; i < num; i++)
			{
				m_starItems.Add(item: true);
			}
			m_starList.Count = m_starItems.Count;
		}
	}

	private Color GetDescColor(int quality)
	{
		if (!s_descImgColorMap.TryGetValue(quality, out var value))
		{
			value = s_descImgColorMap.get_Item(0);
		}
		if (!ColorUtility.TryParseHtmlString(value, out var color))
		{
			return Color.white;
		}
		return color;
	}

	private void OnAddStar(GameObject go, int index, bool isReload, CellBagTipStar cell)
	{
		if (cell != null && index >= 0 && index < m_starItems.Count)
		{
			cell.SetDataContent(m_starItems.get_Item(index), index);
		}
	}

	private void OnClickUnlock()
	{
		m_onUnlockAction?.Invoke(m_data);
	}

	private void OnClickLock()
	{
		AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_collect_tips_01"));
	}
}
