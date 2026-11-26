using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("接收扫描事件", 0)]
[Category("世界/通用/entity")]
[Description("当前单位被扫描波命中时触发，仅接收当前单位的扫描事件")]
[HasRefreshButton]
public class OnGhostScannedEvent : WorldEventNode
{
	private FlowOutput m_Out;

	private ScanEventComponent m_ScanEventComponent;

	[Name("事件列表", 0)]
	public List<EEventType> eventTypes = new List<EEventType>();

	[Name("最大触发距离(<=0不限制)", 0)]
	public BBParameter<float> maxTriggerDistance;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("被扫描后");
	}

	protected override void OnStart()
	{
		base.OnStart();
		m_ScanEventComponent = GetOrAddScanEventComponent();
		if (m_ScanEventComponent != null)
		{
			m_ScanEventComponent.Scanned -= OnScanned;
			m_ScanEventComponent.Scanned += OnScanned;
			if (m_ScanEventComponent.IsScanned)
			{
				m_Out.Call(default);
			}
		}
	}

	protected override void OnStop()
	{
		if (m_ScanEventComponent != null)
		{
			m_ScanEventComponent.Scanned -= OnScanned;
			m_ScanEventComponent = null;
		}
		base.OnStop();
	}

	private void OnScanned(int scannedEntityId)
	{
		if (entity?.entity != null && scannedEntityId == entity.entity.data.entityId && CheckDistance())
		{
			m_Out.Call(default);
		}
	}

	private ScanEventComponent GetOrAddScanEventComponent()
	{
		EntityHandle entityHandle = graph.entity;
		if (entityHandle?.entity == null)
		{
			return null;
		}
		WorldEntity worldEntity = entityHandle.GetEntity<WorldEntity>();
		if (worldEntity == null)
		{
			return null;
		}
		return AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId)?.GetOrAddComponent<ScanEventComponent>();
	}

	private bool CheckDistance()
	{
		if (maxTriggerDistance == null || maxTriggerDistance.value <= 0f)
		{
			return true;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity?.entity == null)
		{
			return false;
		}
		EntityHandle entityHandle = graph.entity;
		if (entityHandle?.entity == null)
		{
			return false;
		}
		Vector3 vector = controllingEntity.entity.transform.position;
		Vector3 vector2 = entityHandle.entity.transform.position;
		float value = maxTriggerDistance.value;
		return (vector - vector2).sqrMagnitude <= value * value;
	}
}
