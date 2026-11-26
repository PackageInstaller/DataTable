using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Table;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Module;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleMapCommonInfo : ModuleMapInfoBase
{
	private const string Top = "m_top";

	private const string Bottom = "m_bottom";

	private const string Desc = "desc";

	private const string ShowDesc = "show_desc";

	private const string RectDesc = "rect_desc";

	private UIBindingBinderWrap<CellMapCommonFrameTop> m_top;

	private UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	private LTextMeshProUGUIBinderWrap<string> m_desc;

	private GameObjectBinderWrapBool m_showDesc;

	private RectTransform m_rectDesc;

	private MapStore m_mapStore;

	private bool IsExploreNode => Node.type == 23;

	private bool IsItemTraceNode => MapStore.IsIndependentItemTraceType(Node.type);

	public override void BindComponent()
	{
		base.BindComponent();
		m_top = new UIBindingBinderWrap<CellMapCommonFrameTop>("m_top", bind, this);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("m_bottom", bind, this);
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_showDesc = new GameObjectBinderWrapBool("show_desc", bind);
		m_rectDesc = bind.GetComponent<RectTransform>("rect_desc");
	}

	public override void UnBindComponent()
	{
		m_top.Dispose();
		m_bottom.Dispose();
		base.UnBindComponent();
	}

	public override void Created()
	{
		base.Created();
		m_mapStore = StoreManager.GetStore<MapStore>();
	}

	public override void InitModule()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshExploreNodeTrace, OnTraceInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshExploreNodeTrace, OnTraceInfoChanged);
		RefreshView();
	}

	public override void OnClose()
	{
		CancelTraceEvents();
		base.OnClose();
	}

	public override void Destroy()
	{
		CancelTraceEvents();
		base.Destroy();
	}

	private void RefreshView()
	{
		m_top.Value.SetData(new MapCommonFrameTopData
		{
			IconPath = Node.iconPath,
			Name = Node.name,
			Site = Node.mapAreaName
		});
		bool flag = !string.IsNullOrEmpty(Node.desc);
		m_showDesc.Value = flag;
		m_desc.Value = Node.desc;
		if (flag)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectDesc);
		}
		RefreshBottom();
	}

	private void RefreshBottom()
	{
		mapSievingType type = (mapSievingType)Node.type;
		bool flag = type == mapSievingType.transfer || type == mapSievingType.dungeon || type == mapSievingType.subTransfer || (!IsExploreNode && type == mapSievingType.kiboDuelPvp);
		Dictionary<mapSievingType, int> canTelePortNodeEnum = AzurWorld.MapMgr.GetCanTelePortNodeEnum();
		if (canTelePortNodeEnum != null && canTelePortNodeEnum.TryGetValue(type, out var value) && value == 1)
		{
			flag = Node.isUnlock;
		}
		if (flag)
		{
			ShowTeleportButton();
		}
		else
		{
			ShowTraceButton();
		}
	}

	private void ShowTeleportButton()
	{
		m_bottom.Value.SetData(new MapCommonFrameBottomData
		{
			Layout = MapCommonFrameBottomLayout.Single,
			PrimaryText = TDWordsTable.GetValue("ui_moduleMapDungeonInfo_02"),
			SecondaryText = string.Empty,
			OnClickPrimary = OnClickTeleport,
			OnClickSecondary = null
		});
	}

	private void ShowTraceButton()
	{
		m_bottom.Value.SetData(new MapCommonFrameBottomData
		{
			Layout = MapCommonFrameBottomLayout.Single,
			PrimaryText = (IsCurrentTraceNode() ? TDWordsTable.GetValue("ui_moduleMapCollectionInfo_05") : TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04")),
			SecondaryText = string.Empty,
			OnClickPrimary = OnClickTrace,
			OnClickSecondary = null
		});
	}

	private NodeTargetInfo GetCurrentTraceInfo()
	{
		NodeTargetInfo nodeTargetInfo = m_mapStore.FindExploreNodeTargetTracing(Node.type, Node.id);
		if (nodeTargetInfo != null && nodeTargetInfo.isTracing)
		{
			return nodeTargetInfo;
		}
		if (IsItemTraceNode)
		{
			return null;
		}
		return m_mapStore.GetCurNodeTargetTracing();
	}

	private bool IsMatchingTrace(NodeTargetInfo traceInfo)
	{
		if (traceInfo != null && traceInfo.id > 0 && traceInfo.nodeType == Node.type)
		{
			return traceInfo.id == Node.id;
		}
		return false;
	}

	private bool IsCurrentTraceNode()
	{
		return IsMatchingTrace(GetCurrentTraceInfo());
	}

	private void OnClickTrace()
	{
		if (!IsCurrentTraceNode())
		{
			pageBigMap.ExecuteNodeFunction();
		}
		else if (m_mapStore.IsExploreNodeTargetTracing(Node.type, Node.id))
		{
			m_mapStore.CancelExploreNodeTargetTracing(Node.type, Node.id);
		}
		else
		{
			m_mapStore.DisposeNodeTarget();
		}
	}

	private void OnClickTeleport()
	{
		pageBigMap.ExecuteNodeFunction();
	}

	private void OnTraceInfoChanged(EMapStoreEvent id, VarList args)
	{
		RefreshBottom();
	}

	private void CancelTraceEvents()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshExploreNodeTrace, OnTraceInfoChanged);
	}
}
