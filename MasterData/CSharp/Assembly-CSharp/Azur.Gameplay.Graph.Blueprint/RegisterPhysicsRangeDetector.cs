using Azur.Gameplay.PhysicsSimulation;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Runtime.Collision;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("注册物理范围检测者", 0)]
[Category("世界/通用")]
[Description("按照给定entity的EntityType注册模拟物理范围检测的检测者,目前目标entity必须是aliveEntity")]
public class RegisterPhysicsRangeDetector : WorldFlowNode
{
	private ValueInput<EntityHandle> m_TargetEntity;

	[Name("特定检测者类型", 0)]
	public EDetectorType specificDetectorType;

	[Name("特定碰撞层", 0)]
	public ECollisionMask collisionMask;

	[Name("检测半径", 0)]
	public BBParameter<float> checkRadius;

	private FlowOutput m_Out;

	private EntityHandle m_RegisteredEntityHandle;

	private bool m_ProbeRegistered;

	protected override void RegisterPorts()
	{
		AddFlowInput("Register", OnFlowIn);
		AddFlowInput("Unregister", OnUnregisterIn);
		m_TargetEntity = AddValueInput<EntityHandle>("目标entity");
		m_Out = AddFlowOutput("Out");
		AddValueOutput("Success", () => m_ProbeRegistered);
	}

	private void OnFlowIn(Flow flow)
	{
		if (m_ProbeRegistered)
		{
			return;
		}
		EntityHandle entityHandle = m_TargetEntity?.value;
		if (entityHandle == null || !entityHandle.IsValid() || !(entityHandle.entity is AliveEntity))
		{
			entityHandle = graph.entity;
		}
		if (entityHandle == null || !entityHandle.IsValid() || !(entityHandle.entity is AliveEntity))
		{
			entityHandle = (graphTarget as PlayableObject)?.entityHandle;
		}
		if (entityHandle == null || !entityHandle.IsValid() || !(entityHandle.entity is AliveEntity))
		{
			flow.Call(m_Out);
			return;
		}
		ECollisionMask collisionLayerFromEntityType = collisionMask;
		if (collisionLayerFromEntityType == ECollisionMask.None)
		{
			collisionLayerFromEntityType = EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(entityHandle.entity.data.entityType, logErrorWhenCantGet: true);
		}
		if (collisionLayerFromEntityType == ECollisionMask.None)
		{
			flow.Call(m_Out);
			return;
		}
		using RegisterCollisionProbeArgs registerCollisionProbeArgs = ClassManager.Get<RegisterCollisionProbeArgs>();
		registerCollisionProbeArgs.mask = collisionLayerFromEntityType;
		registerCollisionProbeArgs.radius = checkRadius?.value ?? 0f;
		entityHandle.entity.Transmit(ETransmitType.RegisterCollisionProbe, registerCollisionProbeArgs);
		m_RegisteredEntityHandle = entityHandle;
		m_ProbeRegistered = true;
		flow.Call(m_Out);
	}

	private void OnUnregisterIn(Flow flow)
	{
		UnregisterDetector();
	}

	protected override void OnStop()
	{
		UnregisterDetector();
		base.OnStop();
	}

	private void UnregisterDetector()
	{
		if (m_ProbeRegistered)
		{
			m_ProbeRegistered = false;
			if (m_RegisteredEntityHandle != null && m_RegisteredEntityHandle.IsValid())
			{
				m_RegisteredEntityHandle.entity.Transmit(ETransmitType.UnRegisterCollisionProbe, null);
			}
			m_RegisteredEntityHandle = null;
		}
	}
}
