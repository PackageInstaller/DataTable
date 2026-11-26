using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Map.BigMap.Module;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Module;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleMapDungeonInfo : ModuleMapInfoBase
{
	private const string DESC = "desc";

	private const string REWARD_GROUP_LIST = "rewardGroupList";

	private const string SHOW_DESC = "show_desc";

	private const string COST = "cost";

	private const string UP = "up";

	private const string UP_TXT = "upTxt";

	private const string STAMINA_ICON = "staminaIcon";

	private const string TOP = "top";

	private const string BOTTOM = "bottom";

	private LTextMeshProUGUIBinderWrap<string> m_desc;

	private LTableViewBinderWrapTable m_rewardGroupList;

	private GameObjectBinderWrapBool m_showDesc;

	private LTextMeshProUGUIBinderWrap<string> m_cost;

	private GameObjectBinderWrapBool m_up;

	private LTextMeshProUGUIBinderWrap<string> m_upTxt;

	private LImageBinderWrap<string> m_staminaIcon;

	private UIBindingBinderWrap<CellMapCommonFrameTop> m_top;

	private UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	private const string RECT_DESC = "rect_desc";

	private const string RECT_REWARD_WINDOW = "rect_rewardWindow";

	private const string RECT_BG = "rect_bg";

	private const string RECT_INSIDE_DESC = "rect_insideDesc";

	private RectTransform m_rectDesc;

	private RectTransform m_rectRewardWindow;

	private RectTransform m_rectBg;

	private RectTransform m_rectInsideDesc;

	private static readonly Dictionary<int, string> WeekDayKeys = new Dictionary<int, string>
	{
		{ 1, "ui_period_05" },
		{ 2, "ui_period_06" },
		{ 3, "ui_period_07" },
		{ 4, "ui_period_08" },
		{ 5, "ui_period_09" },
		{ 6, "ui_period_10" },
		{ 7, "ui_period_11" }
	};

	private readonly List<CellRewardGroupInfoData> m_rewardGroups = new List<CellRewardGroupInfoData>();

	private MapStore m_mapStore;

	private TableComponent<CellRewardGroupInfo> m_rewardGroupTable;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectDesc = bind.GetComponent<RectTransform>("rect_desc");
		m_rectRewardWindow = bind.GetComponent<RectTransform>("rect_rewardWindow");
		m_rectBg = bind.GetComponent<RectTransform>("rect_bg");
		m_rectInsideDesc = bind.GetComponent<RectTransform>("rect_insideDesc");
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_rewardGroupList = new LTableViewBinderWrapTable("rewardGroupList", bind);
		m_showDesc = new GameObjectBinderWrapBool("show_desc", bind);
		m_cost = new LTextMeshProUGUIBinderWrap<string>("cost", bind);
		m_up = new GameObjectBinderWrapBool("up", bind);
		m_upTxt = new LTextMeshProUGUIBinderWrap<string>("upTxt", bind);
		m_staminaIcon = new LImageBinderWrap<string>("staminaIcon", bind);
		m_top = new UIBindingBinderWrap<CellMapCommonFrameTop>("top", bind, this);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		if (m_rewardGroupList != null)
		{
			m_rewardGroupList.Dispose();
		}
		m_top.Dispose();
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
		base.OnClose();
	}

	public override void Destroy()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		base.Destroy();
	}

	private void RefreshView()
	{
		if (Node != null)
		{
			RefreshStaminaIcon();
			m_desc.Value = Node.desc ?? string.Empty;
			m_top.Value.SetData(new MapCommonFrameTopData
			{
				IconPath = (Node.iconPath ?? string.Empty),
				Name = (Node.name ?? string.Empty),
				Site = (Node.mapAreaName ?? string.Empty)
			});
			bool flag = !string.IsNullOrEmpty(Node.desc);
			m_showDesc.Value = flag;
			RefreshIconBg();
			if (flag && m_rectDesc != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectDesc);
			}
			RefreshRewardWindow();
			RefreshRewardGroups();
			RefreshButtonState();
		}
	}

	private void RefreshStaminaIcon()
	{
		ItemManager.ItemConfigData itemConfigData = AzurWorld.ItemMgr?.getCurrencyItem(3);
		m_staminaIcon.Value = itemConfigData?.icon ?? string.Empty;
	}

	private void RefreshIconBg()
	{
		string text = Node.iconBg;
		if (string.IsNullOrEmpty(text))
		{
			if (Node.type == 12)
			{
				text = "UI/Atlas/MapNode/tex_icon_mapnode_suyahua.png";
			}
			else if (Node.type == 10)
			{
				text = "UI/Atlas/MapNode/tex_icon_mapnode_fuben.png";
			}
		}
		m_top.Value.SetIconBg(text ?? string.Empty);
	}

	private void RefreshRewardWindow()
	{
		if (!(m_rectBg == null) && !(m_rectInsideDesc == null) && !(m_rectRewardWindow == null))
		{
			float y = m_rectBg.sizeDelta.y;
			float y2 = m_rectInsideDesc.sizeDelta.y;
			m_rectRewardWindow.sizeDelta = new Vector2(501f, y - y2 - 250f);
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectRewardWindow);
		}
	}

	private void RefreshRewardGroups()
	{
		m_rewardGroups.Clear();
		m_cost.Value = string.Empty;
		m_up.Value = false;
		m_upTxt.Value = string.Empty;
		if (Node.rewardShow == null || Node.rewardShow.Count == 0)
		{
			m_rewardGroupList.Count = 0;
			return;
		}
		foreach (List<int> item in Node.rewardShow)
		{
			if (item == null || item.Count < 2)
			{
				continue;
			}
			int num = item.get_Item(0);
			int key = item.get_Item(1);
			if (num != 1)
			{
				continue;
			}
			TDStaminaChestDrop data = TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetData(key);
			if (data.id != 0)
			{
				List<RewardData> list = DataUtil.ParseRewardConfig(data.need);
				if (list != null && list.Count > 0)
				{
					m_cost.Value = list.get_Item(0).itemNum.ToString();
				}
				if (data.upDuration != null && data.upDuration.Count > 0)
				{
					m_up.Value = true;
					m_upTxt.Value = BuildUpDurationText(data.upDuration);
				}
				m_rewardGroups.Add(new CellRewardGroupInfoData
				{
					desc = data.name.value,
					rewards = BuildRewardItemList(data.rewardDisplay)
				});
			}
		}
		m_rewardGroupList.Count = m_rewardGroups.Count;
	}

	private string BuildUpDurationText(List<int> upDuration)
	{
		string text = string.Empty;
		for (int num = upDuration.Count - 1; num >= 0; num--)
		{
			if (WeekDayKeys.TryGetValue(upDuration.get_Item(num), out var value))
			{
				text = TDWordsTable.Get("ui_period_12", TDWordsTable.GetValue(value), text);
			}
		}
		return TDWordsTable.Get("ui_moduleMapDungeonInfo_01", text);
	}

	private List<CellRewardGroupItemData> BuildRewardItemList(List<List<int>> rewardDisplay)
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

	private void RefreshButtonState()
	{
		if (Node == null)
		{
			return;
		}
		if (Node.type == 12)
		{
			JudgeCurNodeTraced();
		}
		else if (Node.type == 10)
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
		NodeTargetInfo traceInfo = m_mapStore?.GetCurNodeTargetTracing();
		if (!IsCurrentTraceNode(traceInfo))
		{
			pageBigMap?.ExecuteNodeFunction();
		}
		else
		{
			m_mapStore?.DisposeNodeTarget();
		}
	}

	private void OnTraceInfoChanged(EMapStoreEvent id, VarList args)
	{
		RefreshButtonState();
	}

	private void OnAddRewardGroupItem(GameObject go, int index, bool isAnim, string type)
	{
		if (!(go == null) && index >= 0 && index < m_rewardGroups.Count)
		{
			m_rewardGroupTable.Spawn(go, index)?.SetDataContent(m_rewardGroups.get_Item(index), index);
		}
	}
}
