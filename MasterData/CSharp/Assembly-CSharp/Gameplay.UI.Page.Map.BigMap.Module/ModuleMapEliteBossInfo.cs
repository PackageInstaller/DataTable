using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Cell;
using Lens.Gameplay.UI.Module;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class ModuleMapEliteBossInfo : ModuleMapInfoBase
{
	protected const string ICON = "icon";

	protected const string GO_ICON = "go_icon";

	protected const string GO_DOWN = "go_down";

	protected const string NAME = "name";

	protected const string DESC = "desc";

	protected const string SHOW_DESC = "show_desc";

	protected const string MAP_AREA_NAME = "mapAreaName";

	protected const string COST = "cost";

	protected const string STAMINA_ICON = "staminaIcon";

	protected const string ICON_BG_PATH = "iconBgPath";

	protected const string ICON_BG = "iconBg";

	protected const string FRESH_TIME = "freshTime";

	protected const string CD_ROOT = "cdRoot";

	protected const string REWARD_LIST = "rewardList";

	protected const string ENTRIES_LIST = "entriesList";

	protected const string NODE_ENTRY_TITILE = "nodeEntryTitile";

	protected const string GO_TXT_REWARDS = "goTxtRewards";

	private const string BOTTOM = "bottom";

	protected LImageBinderWrap<string> m_icon;

	protected GameObjectBinderWrapBool m_goIcon;

	protected GameObjectBinderWrapBool m_goDown;

	protected LTextMeshProUGUIBinderWrap<string> m_name;

	protected LTextMeshProUGUIBinderWrap<string> m_desc;

	protected GameObjectBinderWrapBool m_showDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_mapAreaName;

	protected LTextMeshProUGUIBinderWrap<string> m_cost;

	protected LImageBinderWrap<string> m_staminaIcon;

	protected LImageBinderWrap<string> m_iconBgPath;

	protected LImageBinderWrapBool m_iconBg;

	protected LTextMeshProUGUIBinderWrap<string> m_freshTime;

	protected GameObjectBinderWrapBool m_cdRoot;

	protected UIBindingBinderWrap<CellRewardGroupInfo> m_rewardGroup;

	protected LListBinderModuleWrap<CellEntriesInfo> m_entriesList;

	protected GameObjectBinderWrapBool m_nodeEntryTitile;

	protected GameObjectBinderWrapBool m_goTxtRewards;

	protected UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	protected const string RECT_ENTRIES_CONTENT = "rectEntriesContent";

	protected const string RECT_DESC = "rect_desc";

	protected const string RECT_BG = "rect_bg";

	protected const string RECT_REWARDS = "rect_rewards";

	protected const string RECT_INSIDE_DESC = "rect_insideDesc";

	protected RectTransform m_rectEntriesContent;

	protected RectTransform m_rectDesc;

	protected RectTransform m_rectBg;

	protected RectTransform m_rectRewards;

	protected RectTransform m_rectInsideDesc;

	private const string FirstRewardTitleKey = "ui_shortcut_text_page_big_map_first_rewards";

	private readonly List<CellRewardGroupInfoData> m_rewardGroups = new List<CellRewardGroupInfoData>();

	private MapEliteBossNode m_node;

	private MapStore m_mapStore;

	private int[] m_entryIds;

	private int m_filterMarkId = 9800;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectEntriesContent = bind.GetComponent<RectTransform>("rectEntriesContent");
		m_rectDesc = bind.GetComponent<RectTransform>("rect_desc");
		m_rectBg = bind.GetComponent<RectTransform>("rect_bg");
		m_rectRewards = bind.GetComponent<RectTransform>("rect_rewards");
		m_rectInsideDesc = bind.GetComponent<RectTransform>("rect_insideDesc");
		m_icon = new LImageBinderWrap<string>("icon", bind);
		m_goIcon = new GameObjectBinderWrapBool("go_icon", bind);
		m_goDown = new GameObjectBinderWrapBool("go_down", bind);
		m_name = new LTextMeshProUGUIBinderWrap<string>("name", bind);
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_showDesc = new GameObjectBinderWrapBool("show_desc", bind);
		m_mapAreaName = new LTextMeshProUGUIBinderWrap<string>("mapAreaName", bind);
		m_cost = new LTextMeshProUGUIBinderWrap<string>("cost", bind);
		m_staminaIcon = new LImageBinderWrap<string>("staminaIcon", bind);
		m_iconBgPath = new LImageBinderWrap<string>("iconBgPath", bind);
		m_iconBg = new LImageBinderWrapBool("iconBg", bind);
		m_freshTime = new LTextMeshProUGUIBinderWrap<string>("freshTime", bind);
		m_cdRoot = new GameObjectBinderWrapBool("cdRoot", bind);
		m_rewardGroup = new UIBindingBinderWrap<CellRewardGroupInfo>("rewardList", bind, this);
		m_entriesList = new LListBinderModuleWrap<CellEntriesInfo>("entriesList", bind, this);
		m_nodeEntryTitile = new GameObjectBinderWrapBool("nodeEntryTitile", bind);
		m_goTxtRewards = new GameObjectBinderWrapBool("goTxtRewards", bind);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rewardGroup.Dispose();
		m_entriesList.Dispose();
		m_bottom.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_mapStore = StoreManager.GetStore<MapStore>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		m_entriesList.SetOnAddAction(OnAddEntriesInfo);
	}

	public override void OnClose()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		m_entriesList.SetOnAddAction(null);
		m_rewardGroups.Clear();
		base.OnClose();
	}

	public override void Destroy()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		base.Destroy();
	}

	public override void InitModule()
	{
		m_node = Node as MapEliteBossNode;
		RefreshView();
	}

	private void RefreshView()
	{
		if (m_node == null)
		{
			MJLog.LogError("ModuleMapEliteBossInfo node is null", ELogModule.Map);
			return;
		}
		m_name.Value = m_node.name ?? string.Empty;
		m_desc.Value = m_node.desc ?? string.Empty;
		m_showDesc.Value = !string.IsNullOrEmpty(m_node.desc);
		m_icon.Value = m_node.iconPath ?? string.Empty;
		m_goIcon.Value = !string.IsNullOrEmpty(m_node.iconPath);
		m_iconBg.Value = !string.IsNullOrEmpty(m_node.iconBg);
		m_iconBgPath.Value = m_node.iconBg ?? string.Empty;
		m_goDown.Value = true;
		m_mapAreaName.Value = m_node.mapAreaName ?? string.Empty;
		m_cost.Value = string.Empty;
		RefreshStaminaIcon();
		RefreshRewardGroups();
		RefreshTraceButton();
		RefreshEntriesInfo();
		RefreshLayout();
	}

	private void RefreshStaminaIcon()
	{
		ItemManager.ItemConfigData currencyItem = AzurWorld.ItemMgr.getCurrencyItem(3);
		m_staminaIcon.Value = currencyItem?.icon ?? string.Empty;
	}

	private void Trace()
	{
		if (m_node == null)
		{
			MJLog.LogError("ModuleMapEliteBossInfo Trace node is null", ELogModule.Map);
			return;
		}
		NodeTargetInfo nodeTargetInfo = m_mapStore?.GetCurNodeTargetTracing();
		if (nodeTargetInfo == null)
		{
			pageBigMap?.ExecuteNodeFunction();
		}
		else if (nodeTargetInfo.nodeType == m_node.type && nodeTargetInfo.id == m_node.id)
		{
			m_mapStore?.DisposeNodeTarget();
		}
		else
		{
			pageBigMap?.ExecuteNodeFunction();
		}
	}

	private void OnTraceInfoChanged(EMapStoreEvent e, VarList v)
	{
		RefreshTraceButton();
	}

	private void RefreshTraceButton()
	{
		if (m_node != null)
		{
			NodeTargetInfo nodeTargetInfo = m_mapStore?.GetCurNodeTargetTracing();
			bool flag = nodeTargetInfo != null && nodeTargetInfo.nodeType == m_node.type && nodeTargetInfo.id == m_node.id;
			m_bottom.Value.SetData(new MapCommonFrameBottomData
			{
				Layout = MapCommonFrameBottomLayout.Single,
				PrimaryText = (flag ? TDWordsTable.GetValue("ui_moduleMapCollectionInfo_05") : TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04")),
				SecondaryText = string.Empty,
				OnClickPrimary = Trace,
				OnClickSecondary = null
			});
		}
	}

	private void RefreshRewardGroups()
	{
		m_rewardGroups.Clear();
		m_cost.Value = string.Empty;
		TDBossFirstChestDrop dataByWorldFilter = TDBossFirstChestDropTable.GetDataByWorldFilter(GetCityId(), GetWorldMapObjectId());
		if (dataByWorldFilter.id == 0)
		{
			m_goDown.Value = false;
			m_goTxtRewards.Value = false;
			return;
		}
		m_goDown.Value = true;
		List<CellRewardGroupItemData> list = BuildRewardItemList(dataByWorldFilter.rewardDisplay);
		bool flag = list.Count > 0;
		m_goTxtRewards.Value = flag;
		if (flag)
		{
			m_rewardGroups.Add(new CellRewardGroupInfoData
			{
				desc = TDWordsTable.GetValue("ui_shortcut_text_page_big_map_first_rewards"),
				rewards = list
			});
			m_rewardGroup.Value.SetDataContent(m_rewardGroups.get_Item(0), 0);
		}
	}

	private static List<CellRewardGroupItemData> BuildRewardItemList(List<List<int>> rewardDisplay)
	{
		List<CellRewardGroupItemData> list = new List<CellRewardGroupItemData>();
		if (rewardDisplay == null)
		{
			return list;
		}
		foreach (List<int> item in rewardDisplay)
		{
			if (item != null && item.Count >= 3)
			{
				list.Add(new CellRewardGroupItemData
				{
					itemType = item.get_Item(0),
					itemId = item.get_Item(1),
					itemNum = item.get_Item(2)
				});
			}
		}
		return list;
	}

	private void OnAddEntriesInfo(GameObject go, int index, bool isAn, CellEntriesInfo cell)
	{
		cell.SetPropertyId(m_entryIds[index]);
	}

	private void RefreshEntriesInfo()
	{
		_ = m_node.worldMapId;
		int num = m_node.worldMapId;
		if (num <= 0)
		{
			TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(m_filterMarkId);
			if (data != null)
			{
				num = data.worldmapId;
			}
		}
		TDWorldFilterMark data2 = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(m_node.filterMarkId);
		m_entryIds = AzurWorld.MapMgr.GetEntriesByMapId(num, data2.worldId);
		if (m_entryIds == null || m_entryIds.Length == 0)
		{
			m_entriesList.Count = 0;
			m_nodeEntryTitile.Value = false;
		}
		else
		{
			m_entriesList.Count = m_entryIds.Length;
			m_nodeEntryTitile.Value = true;
		}
	}

	private int GetWorldMapObjectId()
	{
		if (m_node != null)
		{
			if (m_node.worldMapId <= 0)
			{
				return m_node.id;
			}
			return m_node.worldMapId;
		}
		return 0;
	}

	private int GetCityId()
	{
		if (m_node == null)
		{
			return 0;
		}
		if (m_node.cityId > 0)
		{
			return m_node.cityId;
		}
		if (m_node.sceneId > 0)
		{
			return m_node.sceneId;
		}
		return AzurWorld.Instance.CurWorldId;
	}

	private void RefreshLayout()
	{
		if (m_rectEntriesContent != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectEntriesContent);
		}
		if (m_rectRewards != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectRewards);
		}
		if (m_rectDesc != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectDesc);
		}
		if (m_rectBg != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectBg);
		}
		if (m_rectInsideDesc != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectInsideDesc);
		}
	}
}
