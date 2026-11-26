using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("恢复Entity的AOI重建位置", 0)]
[Category("世界/通用/entity")]
[Description("移动前记录Entity的AOI重建位置，再通过On Disable连接恢复位置。恢复时关闭位置跟踪，只修改AOI位置，不移动Entity。")]
public class ResetEntityAOIPosition : WorldFlowNode
{
	private EntityInput<EntityHandle> m_Entity;

	private FlowOutput m_Recorded;

	private FlowOutput m_Restored;

	private FlowOutput m_Failed;

	private WorldAOIMgr m_AOIManager;

	private int m_AOISId;

	private Vector3 m_RecreatePosition;

	protected override void RegisterPorts()
	{
		m_Entity = AddEntityInput<EntityHandle>("Entity");
		AddFlowInput("记录重建位置", OnRecordPosition);
		AddFlowInput("恢复位置", OnRestorePosition);
		m_Recorded = AddFlowOutput("记录完成");
		m_Restored = AddFlowOutput("恢复完成");
		m_Failed = AddFlowOutput("失败");
	}

	protected override void OnStart()
	{
		ClearCachedPosition();
	}

	protected override void OnPostStop()
	{
		ClearCachedPosition();
	}

	private void OnRecordPosition(Flow flow)
	{
		ClearCachedPosition();
		EntityHandle value = m_Entity.value;
		if (value == null || !value.IsValid())
		{
			m_Failed.Call(flow);
			return;
		}
		WorldAOIMgr aOI = AzurWorld.AOI;
		int sIDByEntity = aOI.GetSIDByEntity(value.entity);
		if (!aOI.GetCreateItemDict().TryGetValue(sIDByEntity, out var value2))
		{
			m_Failed.Call(flow);
			return;
		}
		m_AOIManager = aOI;
		m_AOISId = sIDByEntity;
		m_RecreatePosition = value2.GetUserData().pos;
		value2.RefreshPos();
		m_Recorded.Call(flow);
	}

	private void OnRestorePosition(Flow flow)
	{
		if (m_AOISId <= 0)
		{
			m_Restored.Call(flow);
			return;
		}
		m_AOIManager.SetNeedRefreshPos(m_AOISId, needRefreshPos: false);
		m_AOIManager.SetPos(m_AOISId, m_RecreatePosition);
		ClearCachedPosition();
		m_Restored.Call(flow);
	}

	private void ClearCachedPosition()
	{
		m_AOIManager = null;
		m_AOISId = 0;
		m_RecreatePosition = default;
	}
}
