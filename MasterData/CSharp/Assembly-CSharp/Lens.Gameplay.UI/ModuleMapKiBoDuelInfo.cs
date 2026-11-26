using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Table;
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

public class ModuleMapKiBoDuelInfo : ModuleMapInfoBase
{
	private const string DESC = "desc";

	private const string SHOW_DESC = "show_desc";

	private const string TABLE_REWARD = "table_reward";

	private const string TABLE_CONDITION = "table_condition";

	private const string TXT_LEVEL = "txt_level";

	private const string TOP = "top";

	private const string BOTTOM = "bottom";

	private LTextMeshProUGUIBinderWrap<string> m_desc;

	private GameObjectBinderWrapBool m_showDesc;

	private LTableViewBinderWrapTable m_tableReward;

	private LListBinderModuleWrap<CellPetDuelCondition> m_tableCondition;

	private LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	private UIBindingBinderWrap<CellMapCommonFrameTop> m_top;

	private UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	private const string RECT_BG = "rect_bg";

	private const string RECT_LIST_CONDITION = "rect_listCondition";

	private RectTransform m_rectBg;

	private RectTransform m_rectListCondition;

	private readonly List<CellIconPetDuelRewardData> m_rewardItems = new List<CellIconPetDuelRewardData>();

	private readonly List<CellPetDuelConditionData> m_conditionItems = new List<CellPetDuelConditionData>();

	private MapStore m_mapStore;

	private KiBoDuelStore m_kiBoDuelStore;

	private TableComponent<CellIconPetDuelReward> m_rewardTable;

	private int m_selectLevelId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectBg = bind.GetComponent<RectTransform>("rect_bg");
		m_rectListCondition = bind.GetComponent<RectTransform>("rect_listCondition");
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_showDesc = new GameObjectBinderWrapBool("show_desc", bind);
		m_tableReward = new LTableViewBinderWrapTable("table_reward", bind);
		m_tableCondition = new LListBinderModuleWrap<CellPetDuelCondition>("table_condition", bind, this);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_top = new UIBindingBinderWrap<CellMapCommonFrameTop>("top", bind, this);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_tableReward.Dispose();
		m_tableCondition.Dispose();
		m_top.Dispose();
		m_bottom.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_mapStore = StoreManager.GetStore<MapStore>();
		m_kiBoDuelStore = StoreManager.GetStore<KiBoDuelStore>();
		m_rewardTable = AddComponent<TableComponent<CellIconPetDuelReward>>();
		m_tableReward.SetOnAddAction(OnAddRewardItem);
		m_tableCondition.SetOnAddAction(OnAddConditionItem);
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
		m_rewardItems.Clear();
		m_conditionItems.Clear();
		base.OnClose();
	}

	public override void Destroy()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		base.Destroy();
	}

	private void RefreshView()
	{
		if (Node == null)
		{
			return;
		}
		m_selectLevelId = Node.param;
		if (TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().HasKey(m_selectLevelId))
		{
			TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(m_selectLevelId);
			m_top.Value.SetData(new MapCommonFrameTopData
			{
				IconPath = (Node.iconPath ?? string.Empty),
				Name = (Node.name ?? string.Empty),
				Site = (Node.mapAreaName ?? string.Empty)
			});
			m_desc.Value = Node.desc ?? string.Empty;
			m_showDesc.Value = !string.IsNullOrEmpty(Node.desc);
			m_txtLevel.Value = $"Lv.{data.recommendLevel}";
			RefreshRewardShow(data);
			RefreshConditionShow(data);
			RefreshButtonState();
			if (m_rectListCondition != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectListCondition);
			}
			if (m_rectBg != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectBg);
			}
		}
	}

	private void RefreshRewardShow(TDKiboDuel tpl)
	{
		m_rewardItems.Clear();
		List<RewardData> list = DataUtil.ParseRewardConfig(tpl.firstLoot);
		if (list != null)
		{
			foreach (RewardData item in list)
			{
				m_rewardItems.Add(new CellIconPetDuelRewardData
				{
					itemType = item.itemType,
					itemId = item.itemId,
					itemNum = item.itemNum,
					selectLevelId = m_selectLevelId
				});
			}
		}
		m_tableReward.Count = m_rewardItems.Count;
	}

	private void RefreshConditionShow(TDKiboDuel tpl)
	{
		m_conditionItems.Clear();
		List<List<int>> retList = null;
		tpl.challenge.ToListList(ref retList);
		int num = m_kiBoDuelStore?.GetKiBoDuelStar(m_selectLevelId) ?? 0;
		if (retList != null)
		{
			for (int i = 0; i < retList.Count; i++)
			{
				List<int> list = retList.get_Item(i);
				if (list != null && list.Count != 0)
				{
					m_conditionItems.Add(new CellPetDuelConditionData
					{
						conditionId = list.get_Item(0),
						conditionParam = ((list.Count > 1) ? list.get_Item(1) : 0),
						finished = ((num & (1 << i)) != 0),
						rewardIcon = string.Empty,
						rewardNum = 0
					});
				}
			}
		}
		List<RewardData> list2 = DataUtil.ParseRewardConfig(tpl.challengeRewardShow);
		if (list2 != null)
		{
			int num2 = Mathf.Min(list2.Count, m_conditionItems.Count);
			for (int j = 0; j < num2; j++)
			{
				RewardData rewardData = list2.get_Item(j);
				ItemManager.ItemConfigData itemConfigData = AzurWorld.ItemMgr?.getItemConfig(rewardData.itemType, rewardData.itemId);
				CellPetDuelConditionData value = m_conditionItems.get_Item(j);
				value.rewardIcon = itemConfigData?.icon ?? string.Empty;
				value.rewardNum = rewardData.itemNum;
				m_conditionItems.set_Item(j, value);
			}
		}
		m_tableCondition.Count = m_conditionItems.Count;
	}

	private void RefreshButtonState()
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

	private void OnAddRewardItem(GameObject go, int index, bool isAnim, string type)
	{
		if (!(go == null) && index >= 0 && index < m_rewardItems.Count)
		{
			m_rewardTable.Spawn(go, index)?.SetDataContent(m_rewardItems.get_Item(index), index);
		}
	}

	private void OnAddConditionItem(GameObject go, int index, bool isAnim, CellPetDuelCondition cell)
	{
		if (cell != null && index >= 0 && index < m_conditionItems.Count)
		{
			cell.SetDataContent(m_conditionItems.get_Item(index), index);
		}
	}
}
