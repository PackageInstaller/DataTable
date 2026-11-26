using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Journey;
using Azur.Gameplay.Table;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Module;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class ModuleMapJourneyInfo : ModuleMapInfoBase
{
	private const string DESC = "desc";

	private const string REWARD_GROUP_LIST = "rewardGroupList";

	private const string TASK_TARGET = "taskTarget";

	private const string TASK_INFO_LIST = "taskInfoList";

	private const string SHOW_DESC = "show_desc";

	private const string TOP = "top";

	private const string BOTTOM = "bottom";

	private LTextMeshProUGUIBinderWrap<string> m_desc;

	private LTableViewBinderWrapTable m_rewardGroupList;

	private LTextMeshProUGUIBinderWrap<string> m_taskTarget;

	private LListBinderModuleWrap<CellMapTaskInfo> m_taskInfoList;

	private GameObjectBinderWrapBool m_showDesc;

	private UIBindingBinderWrap<CellMapCommonFrameTop> m_top;

	private UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	private const string RECT_DESC = "rect_desc";

	private const string INFO_TRANS = "infoTrans";

	private const string TASK_LIST_TRANS = "taskListTrans";

	private RectTransform m_rectDesc;

	private RectTransform m_infoTrans;

	private RectTransform m_taskListTrans;

	private readonly List<CellTaskTargetInfoData> m_journeyTargetInfos = new List<CellTaskTargetInfoData>();

	private JourneyStore m_journeyStore;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectDesc = bind.GetComponent<RectTransform>("rect_desc");
		m_infoTrans = bind.GetComponent<RectTransform>("infoTrans");
		m_taskListTrans = bind.GetComponent<RectTransform>("taskListTrans");
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_rewardGroupList = new LTableViewBinderWrapTable("rewardGroupList", bind);
		m_taskTarget = new LTextMeshProUGUIBinderWrap<string>("taskTarget", bind);
		m_taskInfoList = new LListBinderModuleWrap<CellMapTaskInfo>("taskInfoList", bind, this);
		m_showDesc = new GameObjectBinderWrapBool("show_desc", bind);
		m_top = new UIBindingBinderWrap<CellMapCommonFrameTop>("top", bind, this);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_taskInfoList.Dispose();
		m_rewardGroupList.Dispose();
		m_top.Dispose();
		m_bottom.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_journeyStore = StoreManager.GetStore<JourneyStore>();
		m_taskInfoList.SetOnAddAction(OnAddJourneyTargetItem);
	}

	public override void InitModule()
	{
		AzurWorld.JourneyMgr?.UnregisterEvent(EJourneyEvent.UpdateJourneyTraceTask, OnRefreshTraceState);
		AzurWorld.JourneyMgr?.RegisterEvent(EJourneyEvent.UpdateJourneyTraceTask, OnRefreshTraceState);
		RefreshView();
	}

	public override void OnClose()
	{
		AzurWorld.JourneyMgr?.UnregisterEvent(EJourneyEvent.UpdateJourneyTraceTask, OnRefreshTraceState);
		m_journeyTargetInfos.Clear();
		base.OnClose();
	}

	public override void Destroy()
	{
		AzurWorld.JourneyMgr?.UnregisterEvent(EJourneyEvent.UpdateJourneyTraceTask, OnRefreshTraceState);
		base.Destroy();
	}

	private void RefreshView()
	{
		if (Node is MapJourneyNode { TraceInfo: { } traceInfo } mapJourneyNode)
		{
			m_desc.Value = mapJourneyNode.desc;
			m_showDesc.Value = !string.IsNullOrEmpty(mapJourneyNode.desc);
			m_taskTarget.Value = string.Empty;
			m_rewardGroupList.Count = 0;
			m_top.Value.SetData(new MapCommonFrameTopData
			{
				IconPath = (mapJourneyNode.iconPath ?? string.Empty),
				Name = (mapJourneyNode.name ?? string.Empty),
				Site = (mapJourneyNode.mapAreaName ?? string.Empty)
			});
			m_top.Value.SetIconBg(mapJourneyNode.iconBg ?? string.Empty);
			RefreshButtonState(traceInfo.journeyTargetId);
			RefreshJourneyTarget(traceInfo);
			RebuildLayout();
		}
	}

	private void RefreshButtonState(int journeyTargetId)
	{
		bool flag = AzurWorld.JourneyMgr != null && AzurWorld.JourneyMgr.IsTracing(journeyTargetId);
		m_bottom.Value.SetData(new MapCommonFrameBottomData
		{
			Layout = MapCommonFrameBottomLayout.Single,
			PrimaryText = (flag ? TDWordsTable.GetValue("ui_moduleMapCollectionInfo_05") : TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04")),
			SecondaryText = string.Empty,
			OnClickPrimary = OnClickLongGoto,
			OnClickSecondary = null
		});
	}

	private void OnClickLongGoto()
	{
		if (!(Node is MapJourneyNode { TraceInfo: not null } mapJourneyNode))
		{
			return;
		}
		int journeyTargetId = mapJourneyNode.TraceInfo.journeyTargetId;
		if (AzurWorld.JourneyMgr != null)
		{
			if (AzurWorld.JourneyMgr.IsTracing(journeyTargetId))
			{
				m_journeyStore?.CancelTraceJourneyTask();
			}
			else
			{
				m_journeyStore?.SetTraceJourneyTask(journeyTargetId);
			}
		}
	}

	private void OnRefreshTraceState(EJourneyEvent evt, VarList args)
	{
		if (Node is MapJourneyNode { TraceInfo: not null } mapJourneyNode)
		{
			RefreshButtonState(mapJourneyNode.TraceInfo.journeyTargetId);
		}
	}

	private void RefreshJourneyTarget(JourneyTraceInfo traceInfo)
	{
		m_journeyTargetInfos.Clear();
		ColorUtility.TryParseHtmlString("#fdd275", out var color);
		ColorUtility.TryParseHtmlString("#ffa200", out var color2);
		string text = traceInfo.desc ?? string.Empty;
		bool flag = traceInfo.needCount > 0 && traceInfo.currentCount >= traceInfo.needCount;
		m_journeyTargetInfos.Add(new CellTaskTargetInfoData
		{
			desc = (flag ? ("<s>" + text + "</s>") : text),
			currCount = traceInfo.currentCount,
			needCount = traceInfo.needCount,
			colorUndone = color,
			colorDone = color2,
			goUndone = !flag,
			goDone = flag
		});
		m_taskInfoList.Count = m_journeyTargetInfos.Count;
	}

	private void OnAddJourneyTargetItem(GameObject go, int index, bool isAnim, CellMapTaskInfo cell)
	{
		if (cell != null && index >= 0 && index < m_journeyTargetInfos.Count)
		{
			cell.SetDataContent(m_journeyTargetInfos.get_Item(index), index);
		}
	}

	private void RebuildLayout()
	{
		if (m_showDesc.Value && m_rectDesc != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectDesc);
		}
		if (m_taskListTrans != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_taskListTrans);
		}
		if (m_infoTrans != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_infoTrans);
		}
	}
}
