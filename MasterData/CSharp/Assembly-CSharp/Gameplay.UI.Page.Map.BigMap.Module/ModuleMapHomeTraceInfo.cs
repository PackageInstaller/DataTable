using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Module;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class ModuleMapHomeTraceInfo : ModuleMapInfoBase
{
	private const string DESC = "desc";

	private const string SHOW_DESC = "show_desc";

	private const string TOP = "top";

	private const string BOTTOM = "bottom";

	private LTextMeshProUGUIBinderWrap<string> m_desc;

	private GameObjectBinderWrapBool m_showDesc;

	private UIBindingBinderWrap<CellMapCommonFrameTop> m_top;

	private UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	private const string RECT_BG = "rect_bg";

	private RectTransform m_rectBg;

	private MapStore m_mapStore;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectBg = bind.GetComponent<RectTransform>("rect_bg");
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_showDesc = new GameObjectBinderWrapBool("show_desc", bind);
		m_top = new UIBindingBinderWrap<CellMapCommonFrameTop>("top", bind, this);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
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
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		RefreshView();
	}

	public override void OnClose()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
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
			bool value = !string.IsNullOrEmpty(Node.desc);
			m_showDesc.Value = value;
			m_desc.Value = Node.desc;
			m_top.Value.SetData(new MapCommonFrameTopData
			{
				IconPath = (Node.iconPath ?? string.Empty),
				Name = (Node.name ?? string.Empty),
				Site = (Node.mapAreaName ?? string.Empty)
			});
			if (m_rectBg != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectBg);
			}
			RefreshButtonState();
		}
	}

	private void RefreshButtonState()
	{
		NodeTargetInfo traceInfo = m_mapStore?.GetCurNodeTargetTracing();
		m_bottom.Value.SetData(new MapCommonFrameBottomData
		{
			Layout = MapCommonFrameBottomLayout.Double,
			PrimaryText = TDWordsTable.GetValue("ui_shortcut_text_goto"),
			SecondaryText = (IsCurrentTraceNode(traceInfo) ? TDWordsTable.GetValue("ui_moduleMapCollectionInfo_05") : TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04")),
			OnClickPrimary = OnClickGoto,
			OnClickSecondary = OnClickTrace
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
			return;
		}
		m_mapStore?.DisposeNodeTarget();
		pageBigMap?.ActiveDetailPanel(show: false);
	}

	private void OnClickGoto()
	{
		pageBigMap?.TeleportNodeLogic();
	}

	private void OnTraceInfoChanged(EMapStoreEvent id, VarList args)
	{
		RefreshButtonState();
	}
}
