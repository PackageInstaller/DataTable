using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Module;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class ModuleMapManyKiboInfo : ModuleMapInfoBase
{
	protected const string ICON = "icon";

	protected const string ICON_BG = "iconBg";

	protected const string NAME = "name";

	protected const string MAP_AREA_NAME = "mapAreaName";

	protected const string DESC = "desc";

	protected const string SHOW_DESC = "show_desc";

	protected const string SHOW_TRACE = "show_trace";

	protected const string SHOW_TELEPORT = "show_teleport";

	protected const string TXT_TRACE = "txt_trace";

	protected const string ON_CLICK_TRACE = "onClick_trace";

	protected const string ON_CLICK_TELEPORT = "onClick_teleport";

	protected LImageBinderWrap<string> m_icon;

	protected LImageBinderWrap<string> m_iconBg;

	protected LTextMeshProUGUIBinderWrap<string> m_name;

	protected LTextMeshProUGUIBinderWrap<string> m_mapAreaName;

	protected LTextMeshProUGUIBinderWrap<string> m_desc;

	protected GameObjectBinderWrapBool m_showDesc;

	protected GameObjectBinderWrapBool m_showTrace;

	protected GameObjectBinderWrapBool m_showTeleport;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTrace;

	protected LButtonBinderWrap<UnityAction> m_onClickTrace;

	protected LButtonBinderWrap<UnityAction> m_onClickTeleport;

	protected const string RECT_DESC = "rect_desc";

	protected RectTransform m_rectDesc;

	private MapStore m_mapStore;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectDesc = bind.GetComponent<RectTransform>("rect_desc");
		m_icon = new LImageBinderWrap<string>("icon", bind);
		m_iconBg = new LImageBinderWrap<string>("iconBg", bind);
		m_name = new LTextMeshProUGUIBinderWrap<string>("name", bind);
		m_mapAreaName = new LTextMeshProUGUIBinderWrap<string>("mapAreaName", bind);
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_showDesc = new GameObjectBinderWrapBool("show_desc", bind);
		m_showTrace = new GameObjectBinderWrapBool("show_trace", bind);
		m_showTeleport = new GameObjectBinderWrapBool("show_teleport", bind);
		m_txtTrace = new LTextMeshProUGUIBinderWrap<string>("txt_trace", bind);
		m_onClickTrace = new LButtonBinderWrap<UnityAction>("onClick_trace", bind);
		m_onClickTeleport = new LButtonBinderWrap<UnityAction>("onClick_teleport", bind);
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
		m_onClickTrace.Remove = OnClickTrace;
		m_onClickTrace.Add = OnClickTrace;
		RefreshView();
	}

	public override void OnClose()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		m_onClickTrace.Remove = OnClickTrace;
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
			TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(9705);
			m_icon.Value = Node.iconPath;
			m_name.Value = data.name.value;
			m_mapAreaName.Value = Node.mapAreaName;
			m_desc.Value = data.des.value;
			m_showDesc.Value = !string.IsNullOrEmpty(data.des.value);
			m_showTrace.Value = true;
			m_showTeleport.Value = false;
			if (m_showDesc.Value && m_rectDesc != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectDesc);
			}
			RefreshButtonState();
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
}
