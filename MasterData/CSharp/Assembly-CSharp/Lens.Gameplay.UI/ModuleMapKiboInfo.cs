using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Map.BigMap.Module;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Module;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleMapKiboInfo : ModuleMapInfoBase
{
	private const string NAME = "name";

	private const string DESC = "desc";

	private const string REWARD_GROUP_LIST = "rewardGroupList";

	private const string ICON = "icon";

	private const string SHOW_DESC = "show_desc";

	private const string MAP_AREA_NAME = "mapAreaName";

	private const string ICON_BG_PATH = "iconBgPath";

	private const string COST = "cost";

	private const string STAMINA_ICON = "staminaIcon";

	private const string REWARD_ROOT = "rewardRoot";

	private const string BOTTOM = "bottom";

	private LTextMeshProUGUIBinderWrap<string> m_name;

	private LTextMeshProUGUIBinderWrap<string> m_desc;

	private LButtonBinderWrap<UnityAction> m_onClickTrace;

	private LTextMeshProUGUIBinderWrap<string> m_txtTrace;

	private LTableViewBinderWrapTable m_rewardGroupList;

	private LImageBinderWrap<string> m_icon;

	private GameObjectBinderWrapBool m_showDesc;

	private LTextMeshProUGUIBinderWrap<string> m_mapAreaName;

	private LImageBinderWrap<string> m_iconBgPath;

	private LTextMeshProUGUIBinderWrap<string> m_cost;

	private LImageBinderWrap<string> m_staminaIcon;

	private GameObjectBinderWrapBool m_rewardRoot;

	private UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	private const string RECT_DESC = "rect_desc";

	private const string RECT_BG = "rect_bg";

	private const string RECT_REWARD_WINDOW = "rect_rewardWindow";

	private const string RECT_INSIDE_DESC = "rect_insideDesc";

	private const string IMG_ICON = "img_icon";

	private const string RECT_ICON = "rect_icon";

	private RectTransform m_rectDesc;

	private RectTransform m_rectBg;

	private RectTransform m_rectRewardWindow;

	private RectTransform m_rectInsideDesc;

	private LImage m_imgIcon;

	private RectTransform m_rectIcon;

	private const int RewardColumnCount = 4;

	private readonly List<CellRewardGroupInfoData> m_rewardGroups = new List<CellRewardGroupInfoData>();

	private readonly List<int> m_dropRowIds = new List<int>();

	private MapStore m_mapStore;

	private TableComponent<CellRewardGroupInfo> m_rewardGroupTable;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectDesc = bind.GetComponent<RectTransform>("rect_desc");
		m_rectBg = bind.GetComponent<RectTransform>("rect_bg");
		m_rectRewardWindow = bind.GetComponent<RectTransform>("rect_rewardWindow");
		m_rectInsideDesc = bind.GetComponent<RectTransform>("rect_insideDesc");
		m_imgIcon = bind.GetComponent<LImage>("img_icon");
		m_rectIcon = bind.GetComponent<RectTransform>("rect_icon");
		m_name = new LTextMeshProUGUIBinderWrap<string>("name", bind);
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_rewardGroupList = new LTableViewBinderWrapTable("rewardGroupList", bind);
		m_icon = new LImageBinderWrap<string>("icon", bind);
		m_showDesc = new GameObjectBinderWrapBool("show_desc", bind);
		m_mapAreaName = new LTextMeshProUGUIBinderWrap<string>("mapAreaName", bind);
		m_iconBgPath = new LImageBinderWrap<string>("iconBgPath", bind);
		m_cost = new LTextMeshProUGUIBinderWrap<string>("cost", bind);
		m_staminaIcon = new LImageBinderWrap<string>("staminaIcon", bind);
		m_rewardRoot = new GameObjectBinderWrapBool("rewardRoot", bind);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rewardGroupList.Dispose();
		m_bottom.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_mapStore = StoreManager.GetStore<MapStore>();
		m_rewardGroupTable = AddComponent<TableComponent<CellRewardGroupInfo>>();
		m_rewardGroupList.SetOnAddAction(OnAddRewardGroupItem);
	}

	public override void InitModule()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		RefreshView();
	}

	public override void OnClose()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		m_rewardGroups.Clear();
		m_dropRowIds.Clear();
		base.OnClose();
	}

	public override void Destroy()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		base.Destroy();
	}

	private void RefreshView()
	{
		if (Node is MapKiboNode mapKiboNode)
		{
			RefreshStaminaIcon();
			RefreshPetInfo(mapKiboNode);
			RefreshMapAreaName(mapKiboNode.sceneId);
			m_icon.Value = mapKiboNode.iconPath ?? string.Empty;
			m_iconBgPath.Value = string.Empty;
			m_cost.Value = string.Empty;
			bool flag = !string.IsNullOrEmpty(m_desc.Value);
			m_showDesc.Value = flag;
			if (flag && m_rectDesc != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectDesc);
			}
			RefreshRewardWindow();
			RefreshRewardGroups(mapKiboNode);
			RefreshKiboGroup(mapKiboNode.type);
			RefreshButtonState();
		}
	}

	private void RefreshStaminaIcon()
	{
		ItemManager.ItemConfigData itemConfigData = AzurWorld.ItemMgr?.getCurrencyItem(3);
		m_staminaIcon.Value = itemConfigData?.icon ?? string.Empty;
	}

	private void RefreshPetInfo(MapKiboNode node)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(node.petId);
		if (data.id != 0)
		{
			m_name.Value = data.name.value ?? string.Empty;
			m_desc.Value = data.desc.value ?? string.Empty;
		}
		else
		{
			m_name.Value = node.name ?? string.Empty;
			m_desc.Value = node.desc ?? string.Empty;
		}
	}

	private void RefreshMapAreaName(int sceneId)
	{
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(sceneId);
		m_mapAreaName.Value = ((data.id != 0) ? (data.city.value ?? string.Empty) : (Node?.mapAreaName ?? string.Empty));
	}

	private void RefreshRewardWindow()
	{
		if (!(m_rectBg == null) && !(m_rectInsideDesc == null) && !(m_rectRewardWindow == null))
		{
			float y = m_rectBg.rect.size.y;
			float y2 = m_rectInsideDesc.rect.size.y;
			m_rectRewardWindow.sizeDelta = new Vector2(501f, y - y2 - 255f);
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectRewardWindow);
		}
	}

	private void RefreshRewardGroups(MapKiboNode node)
	{
		m_rewardGroups.Clear();
		m_dropRowIds.Clear();
		if (node.enemyPackId <= 0)
		{
			m_rewardRoot.Value = true;
			m_rewardGroupList.Count = 0;
			return;
		}
		TDEnemyPack data = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(node.enemyPackId);
		if (data.id == 0)
		{
			m_rewardRoot.Value = true;
			m_rewardGroupList.Count = 0;
			return;
		}
		if (ShouldHideRewardRoot(data))
		{
			m_rewardRoot.Value = false;
			m_rewardGroupList.Count = 0;
			return;
		}
		m_rewardRoot.Value = true;
		List<CellRewardGroupItemData> list = BuildRewardItems(data);
		if (list.Count > 0)
		{
			m_rewardGroups.Add(new CellRewardGroupInfoData
			{
				desc = string.Empty,
				rewards = list
			});
		}
		m_rewardGroupList.Count = m_rewardGroups.Count;
	}

	private static bool ShouldHideRewardRoot(TDEnemyPack enemyPack)
	{
		if (enemyPack.dropId != null && enemyPack.dropId.Count == 1)
		{
			return enemyPack.dropId.get_Item(0) == 99;
		}
		return false;
	}

	private List<CellRewardGroupItemData> BuildRewardItems(TDEnemyPack enemyPack)
	{
		List<CellRewardGroupItemData> list = new List<CellRewardGroupItemData>();
		if (enemyPack.dropId == null || enemyPack.dropId.Count == 0)
		{
			return list;
		}
		foreach (int item in enemyPack.dropId)
		{
			TDDropTable.TryGetDropList(item, m_dropRowIds);
			foreach (int dropRowId in m_dropRowIds)
			{
				TDDrop data = TDBaseTable<TDDropTable, TDDrop, int>.GetData(dropRowId);
				if (data.id != 0 && data.itemId != 0 && data.type != 0)
				{
					list.Add(new CellRewardGroupItemData
					{
						itemType = data.type,
						itemId = data.itemId,
						itemNum = Mathf.Max(data.minValue, 0),
						itemNumTxt = BuildDropNumText(data.minValue, data.maxValue)
					});
				}
			}
		}
		return list;
	}

	private static string BuildDropNumText(int minValue, int maxValue)
	{
		if (maxValue <= 0 || maxValue == minValue)
		{
			if (minValue <= 0)
			{
				return string.Empty;
			}
			return minValue.ToString();
		}
		return $"{minValue}~{maxValue}";
	}

	private void RefreshButtonState()
	{
		if (Node == null)
		{
			return;
		}
		if (Node.type == 15)
		{
			if (Node.isUnLock)
			{
				m_bottom.Value.SetData(new MapCommonFrameBottomData
				{
					Layout = MapCommonFrameBottomLayout.Single,
					PrimaryText = TDWordsTable.GetValue("ui_moduleMapDungeonInfo_02"),
					SecondaryText = string.Empty,
					OnClickPrimary = OnClickTrace,
					OnClickSecondary = null
				});
			}
			else
			{
				JudgeCurNodeTraced();
			}
		}
		else
		{
			JudgeCurNodeTraced();
		}
	}

	private void JudgeCurNodeTraced()
	{
		NodeTargetInfo traceInfo = m_mapStore?.GetCurNodeTargetTracing();
		m_bottom.Value.SetData(new MapCommonFrameBottomData
		{
			Layout = MapCommonFrameBottomLayout.Single,
			PrimaryText = (IsCurrentTraceNode(traceInfo) ? TDWordsTable.GetValue("ui_moduleMapCollectionInfo_05") : TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04")),
			SecondaryText = string.Empty,
			OnClickPrimary = OnClickTrace,
			OnClickSecondary = null
		});
	}

	private bool IsCurrentTraceNode(NodeTargetInfo traceInfo)
	{
		if (traceInfo != null && traceInfo.id > 0 && traceInfo.nodeType == Node.type)
		{
			return traceInfo.id == Node.id;
		}
		return false;
	}

	private void OnClickTrace()
	{
		NodeTargetInfo nodeTargetInfo = m_mapStore?.GetCurNodeTargetTracing();
		if (nodeTargetInfo == null || nodeTargetInfo.id <= 0)
		{
			pageBigMap?.ExecuteNodeFunction();
			SyncTrackKiboNode();
		}
		else if (IsCurrentTraceNode(nodeTargetInfo))
		{
			m_mapStore?.DisposeNodeTarget();
		}
		else
		{
			pageBigMap?.ExecuteNodeFunction();
		}
	}

	private void SyncTrackKiboNode()
	{
		if (Node is MapKiboNode { petId: >0 } mapKiboNode)
		{
			m_mapStore?.SetTrackKiboNode(mapKiboNode);
		}
	}

	private void RefreshKiboGroup(int type)
	{
		if (type == 42 && !(m_rectIcon == null))
		{
			m_rectIcon.localScale = Vector3.one;
			m_rectIcon.anchorMin = new Vector2(0.5f, 0.5f);
			m_rectIcon.anchorMax = new Vector2(0.5f, 0.5f);
			m_rectIcon.pivot = new Vector2(0.5f, 0.5f);
			m_rectIcon.anchoredPosition = Vector2.zero;
		}
	}

	private void OnTraceInfoChanged(EMapStoreEvent id, VarList args)
	{
		RefreshButtonState();
	}

	private void OnAddRewardGroupItem(GameObject go, int index, bool isAnim, string type)
	{
		if (!(type != "cellRewardGroupInfo") && !(go == null) && index >= 0 && index < m_rewardGroups.Count)
		{
			m_rewardGroupTable.Spawn(go, index)?.SetDataContent(m_rewardGroups.get_Item(index), index);
		}
	}
}
