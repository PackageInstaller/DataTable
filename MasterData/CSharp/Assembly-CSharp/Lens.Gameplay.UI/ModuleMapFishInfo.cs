using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Module;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMapFishInfo : ModuleMapInfoBase
{
	private const string NAME = "name";

	private const string DESC = "desc";

	private const string ON_CLICK_TRACE = "onClick_trace";

	private const string TXT_TRACE = "txt_trace";

	private const string REWARD_LIST = "rewardList";

	private const string SHOW_DESC = "show_desc";

	private const string REMAIN_NUM = "remainNum";

	private LTextMeshProUGUIBinderWrap<string> m_name;

	private LTextMeshProUGUIBinderWrap<string> m_desc;

	private LButtonBinderWrap<UnityAction> m_onClickTrace;

	private LTextMeshProUGUIBinderWrap<string> m_txtTrace;

	private LGridViewBinderModuleWrap<CellBasicItem> m_rewardList;

	private GameObjectBinderWrapBool m_showDesc;

	private LTextMeshProUGUIBinderWrap<string> m_remainNum;

	private const string RECT_DESC = "rect_desc";

	private const string RECT_BG = "rect_bg";

	private const string RECT_INSIDE_DESC = "rect_insideDesc";

	private const string RECT_REWARD_WINDOW = "rect_rewardWindow";

	private RectTransform m_rectDesc;

	private RectTransform m_rectBg;

	private RectTransform m_rectInsideDesc;

	private RectTransform m_rectRewardWindow;

	private const int RewardShowTypeStaminaChest = 1;

	private const int RewardShowTypeFishPond = 2;

	private const string LockFishName = "???";

	private const string LockFishIcon = "UI/Atlas/FishingNew/tex_fishing_icon_fish.png";

	private readonly List<CellBasicItemParams> m_rewardItems = new List<CellBasicItemParams>();

	private MapStore m_mapStore;

	private TableComponent<CellBasicItem> m_rewardTable;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectDesc = bind.GetComponent<RectTransform>("rect_desc");
		m_rectBg = bind.GetComponent<RectTransform>("rect_bg");
		m_rectInsideDesc = bind.GetComponent<RectTransform>("rect_insideDesc");
		m_rectRewardWindow = bind.GetComponent<RectTransform>("rect_rewardWindow");
		m_name = new LTextMeshProUGUIBinderWrap<string>("name", bind);
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_onClickTrace = new LButtonBinderWrap<UnityAction>("onClick_trace", bind);
		m_txtTrace = new LTextMeshProUGUIBinderWrap<string>("txt_trace", bind);
		m_rewardList = new LGridViewBinderModuleWrap<CellBasicItem>("rewardList", bind, this);
		m_showDesc = new GameObjectBinderWrapBool("show_desc", bind);
		m_remainNum = new LTextMeshProUGUIBinderWrap<string>("remainNum", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rewardList.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_mapStore = StoreManager.GetStore<MapStore>();
		m_rewardTable = m_rewardList.ModuleTable;
		m_rewardList.SetOnAddAction(OnAddRewardItem);
	}

	public override void InitModule()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		m_onClickTrace.Remove = OnClickTrace;
		m_onClickTrace.Add = OnClickTrace;
		RefreshView();
	}

	public override void OnClose()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		m_onClickTrace.Remove = OnClickTrace;
		m_rewardItems.Clear();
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
			m_desc.Value = Node.desc ?? string.Empty;
			m_name.Value = Node.name ?? string.Empty;
			bool flag = !string.IsNullOrEmpty(Node.desc);
			m_showDesc.Value = flag;
			if (flag && m_rectDesc != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectDesc);
			}
			RefreshRewardWindow();
			RefreshRewardList();
			RefreshButtonState();
		}
	}

	private void RefreshRewardWindow()
	{
		if (!(m_rectBg == null) && !(m_rectInsideDesc == null) && !(m_rectRewardWindow == null))
		{
			float y = m_rectBg.sizeDelta.y;
			float y2 = m_rectInsideDesc.sizeDelta.y;
			m_rectRewardWindow.sizeDelta = new Vector2(501f, y - y2 - 260f);
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectRewardWindow);
		}
	}

	private void RefreshRewardList()
	{
		m_rewardItems.Clear();
		if (Node.rewardShow == null || Node.rewardShow.Count == 0)
		{
			m_rewardList.Count = 0;
			m_remainNum.Value = string.Empty;
			return;
		}
		foreach (List<int> item in Node.rewardShow)
		{
			if (item != null && item.Count >= 2)
			{
				int num = item.get_Item(0);
				int num2 = item.get_Item(1);
				if (num == 2)
				{
					m_remainNum.Value = GetFishPointFishCountSum(num2).ToString();
					AppendFishRewardsForPond(num2);
				}
			}
		}
		m_rewardList.Count = m_rewardItems.Count;
		_ = m_rewardItems.Count;
	}

	private void OnAddRewardItem(GameObject go, int index, bool isReload, CellBasicItem cell)
	{
		if (!(go == null) && index >= 0 && index < m_rewardItems.Count && cell != null)
		{
			CellBasicItemParams cellBasicItemParams = m_rewardItems.get_Item(index);
			cell.SetDataContent(cellBasicItemParams, index);
			string numInfo = ((!string.IsNullOrEmpty(cellBasicItemParams.customIcon)) ? "???" : (AzurWorld.ItemMgr.getCommonItem(cellBasicItemParams.itemId).name ?? string.Empty));
			cell.SetNumInfo(numInfo);
		}
	}

	private void RefreshButtonState()
	{
		NodeTargetInfo traceInfo = m_mapStore?.GetCurNodeTargetTracing();
		m_txtTrace.Value = (IsCurrentTraceNode(traceInfo) ? TDWordsTable.GetValue("ui_moduleMapCollectionInfo_05") : TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04"));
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

	private void AppendFishRewardsForPond(int fishPondId)
	{
		TDFishPond data = TDBaseTable<TDFishPondTable, TDFishPond, int>.GetData(fishPondId);
		if (data.id == 0)
		{
			return;
		}
		List<int> groupFish = TDBaseTable<TDFishGroupTable, TDFishGroup, int>.GetInstance().GetGroupFish(data.fishGroup);
		if (groupFish == null || groupFish.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>(groupFish);
		list.Sort((int a, int b) =>
		{
			int quality = AzurWorld.ItemMgr.getCommonItem(a).quality;
			int quality2 = AzurWorld.ItemMgr.getCommonItem(b).quality;
			return quality2.CompareTo(quality);
		});
		foreach (int item in list)
		{
			bool flag = IsFishLocked(item);
			CellBasicItemParams cellBasicItemParams = new CellBasicItemParams
			{
				itemType = 3,
				itemId = item,
				itemNum = 0,
				noReddot = true,
				qualityLineActive = true,
				noTip = flag
			};
			if (flag)
			{
				cellBasicItemParams.customIcon = "UI/Atlas/FishingNew/tex_fishing_icon_fish.png";
			}
			m_rewardItems.Add(cellBasicItemParams);
		}
	}

	private static bool IsFishLocked(int fishId)
	{
		LuaTable table = LuaShitManager.GetTable("L_FishingStore");
		if (table == null)
		{
			return true;
		}
		return table.DoFunc<int, LuaTable>("getFishHandbook", fishId) == null;
	}

	private static int GetFishPointFishCountSum(int pondId)
	{
		LuaTable table = LuaShitManager.GetTable("L_FishingStore");
		TDFishPond data = TDBaseTable<TDFishPondTable, TDFishPond, int>.GetData(pondId);
		if (data.id == 0)
		{
			return 0;
		}
		int fishGroupTime = data.fishGroupTime;
		if (table == null)
		{
			return fishGroupTime;
		}
		LuaTable luaTable = table.DoFunc<int, LuaTable>("getFishPoint", pondId);
		if (luaTable == null)
		{
			return fishGroupTime;
		}
		int num = luaTable.Get<int>("count");
		double timestamp = LuaTableGetNumber(luaTable, "refresh_time");
		double nowServer = TimeUtility.NowServer;
		if (!TimeUtility.IsSameDay(timestamp, nowServer))
		{
			return fishGroupTime;
		}
		return fishGroupTime - num;
	}

	private static double LuaTableGetNumber(LuaTable table, string key)
	{
		if (table == null || string.IsNullOrEmpty(key))
		{
			return 0.0;
		}
		object obj = table.Get<object>(key);
		if (obj != null)
		{
			if (obj is double)
			{
				return (double)obj;
			}
			if (!(obj is float num))
			{
				if (!(obj is int num2))
				{
					if (!(obj is long num3))
					{
						if (obj is uint num4)
						{
							return num4;
						}
						return Convert.ToDouble(obj);
					}
					return num3;
				}
				return num2;
			}
			return num;
		}
		return 0.0;
	}
}
