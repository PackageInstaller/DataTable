using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置FollowTargetObject跟随", 0)]
[Category("世界/通用/entity")]
[Description("给源Entity挂上或重置FollowTargetObject，用于让物体跟随指定Entity")]
public class FollowTargetObjectNode : WorldFlowNode
{
	private FlowOutput m_Success;

	private FlowOutput m_Failure;

	private EntityInput<EntityHandle> m_SourceEntity;

	private ValueInput<int> m_SourceEntityId;

	private EntityInput<EntityHandle> m_TargetEntity;

	private ValueInput<int> m_TargetEntityId;

	private ValueInput<bool> m_UseControllingEntityWhenTargetEmpty;

	private ValueInput<string> m_AnimationName;

	private ValueInput<bool> m_UseDoTweenFloat;

	private ValueInput<Vector3> m_PositionOffset;

	private ValueInput<Vector3> m_RotationOffset;

	private ValueInput<float> m_MaxFollowSpeed;

	protected override void RegisterPorts()
	{
		AddFlowInput("Attach", AttachFollowTarget);
		AddFlowInput("Detach", DetachFollowTarget);
		m_SourceEntity = AddEntityInput<EntityHandle>("源Entity", "sourceEntity");
		m_SourceEntityId = AddValueInput<int>("源EntityId", "sourceEntityId");
		m_TargetEntity = AddEntityInput<EntityHandle>("目标Entity", "targetEntity");
		m_TargetEntityId = AddValueInput<int>("目标EntityId", "targetEntityId");
		m_UseControllingEntityWhenTargetEmpty = AddValueInput<bool>("目标为空时使用当前控制Entity").SetDefaultAndSerializedValue(v: true);
		m_AnimationName = AddValueInput<string>("动画名").SetDefaultAndSerializedValue(string.Empty);
		m_UseDoTweenFloat = AddValueInput<bool>("使用DoTween浮动").SetDefaultAndSerializedValue(v: true);
		m_PositionOffset = AddValueInput<Vector3>("位置偏移").SetDefaultAndSerializedValue(Vector3.zero);
		m_RotationOffset = AddValueInput<Vector3>("旋转偏移").SetDefaultAndSerializedValue(Vector3.zero);
		m_MaxFollowSpeed = AddValueInput<float>("最大跟随速度").SetDefaultAndSerializedValue(0f);
		m_Success = AddFlowOutput("Success");
		m_Failure = AddFlowOutput("Failure");
	}

	private void AttachFollowTarget(Flow flow)
	{
		if (!TryGetSourceEntity(out var entityHandle))
		{
			m_Failure.Call(flow);
			return;
		}
		if (!TryGetTargetEntity(out var entityHandle2))
		{
			m_Failure.Call(flow);
			return;
		}
		GameObject gameObject = entityHandle.entity?.data?.transform?.gameObject;
		GameObject gameObject2 = entityHandle2.entity?.data?.transform?.gameObject;
		if (gameObject == null || gameObject2 == null)
		{
			m_Failure.Call(flow);
			return;
		}
		gameObject.GetOrAddComponent<FollowTargetObject>().InitFollowTargetObject(entityHandle2, m_AnimationName.value, m_UseDoTweenFloat.value, m_PositionOffset.value, m_RotationOffset.value, m_MaxFollowSpeed.value, m_UseControllingEntityWhenTargetEmpty.value);
		m_Success.Call(flow);
	}

	private void DetachFollowTarget(Flow flow)
	{
		if (!TryGetSourceEntity(out var entityHandle))
		{
			m_Failure.Call(flow);
			return;
		}
		GameObject gameObject = entityHandle.entity?.data?.transform?.gameObject;
		if (gameObject == null)
		{
			m_Failure.Call(flow);
			return;
		}
		gameObject.GetOrAddComponent<FollowTargetObject>().Reset();
		m_Success.Call(flow);
	}

	private bool TryGetSourceEntity(out EntityHandle entityHandle)
	{
		entityHandle = GetEntityHandle(m_SourceEntity, m_SourceEntityId);
		if (entityHandle != null)
		{
			return entityHandle.IsValid();
		}
		return false;
	}

	private bool TryGetTargetEntity(out EntityHandle entityHandle)
	{
		entityHandle = GetEntityHandle(m_TargetEntity, m_TargetEntityId);
		if (entityHandle != null && entityHandle.IsValid())
		{
			return true;
		}
		if (m_UseControllingEntityWhenTargetEmpty.value)
		{
			entityHandle = EntityManager.ControllingEntity;
			if (entityHandle != null)
			{
				return entityHandle.IsValid();
			}
			return false;
		}
		entityHandle = null;
		return false;
	}

	private EntityHandle GetEntityHandle(EntityInput<EntityHandle> entityInput, ValueInput<int> entityIdInput)
	{
		if (entityInput != null && entityInput.value != null && entityInput.value.IsValid())
		{
			return entityInput.value;
		}
		if (entityIdInput != null && entityIdInput.value > 0)
		{
			EntityHandle entityHandle = EntityManager.GetEntity(entityIdInput.value);
			if (entityHandle != null && entityHandle.IsValid())
			{
				return entityHandle;
			}
		}
		return null;
	}
}
