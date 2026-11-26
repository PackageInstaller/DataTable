using System;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Runtime.Collision;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("玩家远离时重置Entity", 0)]
[Color("00EAFF")]
[Category("世界/通用/entity")]
[Description("玩家离开指定距离后，按WorldMap配置重新创建Entity并重置蓝图数据")]
public class EntityResetOnPlayerLeaveRange : WorldFlowNode
{
	private FlowOutput m_Out;

	private FlowOutput m_BeforeReset;

	private ValueInput<float> m_DistanceInput;

	private EntityInput<EntityHandle> m_EntityInput;

	private ICollider m_RegisteredCollider;

	private GameObject m_DetectorObject;

	private string m_DetectorName;

	private int m_WorldMapId;

	private int m_DetectorVersion;

	private bool m_HasRegistered;

	private float m_DetectorRange;

	protected override void RegisterPorts()
	{
		AddFlowInput("添加检测", OnAddDetection);
		AddFlowInput("移除检测", OnRemoveDetection);
		m_DistanceInput = AddValueInput<float>("距离限制");
		m_EntityInput = AddEntityInput<EntityHandle>("Entity");
		m_Out = AddFlowOutput("Out");
		m_BeforeReset = AddFlowOutput("触发重置前");
	}

	protected override void OnStop()
	{
		UnregisterDetection();
	}

	protected override void OnNodeReset()
	{
		UnregisterDetection();
	}

	private void OnAddDetection(Flow flow)
	{
		UnregisterDetection();
		TryRegisterDetection();
		m_Out.Call(flow);
	}

	private void OnRemoveDetection(Flow flow)
	{
		UnregisterDetection();
		m_Out.Call(flow);
	}

	private bool TryRegisterDetection()
	{
		EntityHandle value = m_EntityInput.value;
		if (value == null)
		{
			value = entity;
		}
		if (value == null || !value.IsValid())
		{
			return false;
		}
		WorldEntity worldEntity = value.GetEntity<WorldEntity>();
		if (worldEntity == null)
		{
			return false;
		}
		float value2 = m_DistanceInput.value;
		if (value2 <= 0f)
		{
			return false;
		}
		if (!(worldEntity.model is ICollider collider) || worldEntity.avatarBehaviour == null)
		{
			return false;
		}
		int worldMapId = worldEntity.worldData.worldMapId;
		if (worldMapId <= 0)
		{
			return false;
		}
		m_DetectorName = StringTool.Format("__EntityResetRangeDetector_{0}_{1}", ID, ++m_DetectorVersion);
		m_DetectorObject = new GameObject(m_DetectorName);
		Transform transform = m_DetectorObject.transform;
		transform.SetParent(worldEntity.avatarBehaviour.transform, worldPositionStays: false);
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
		Vector3 lossyScale = transform.lossyScale;
		float num = Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.y), Mathf.Abs(lossyScale.z));
		if (num <= Mathf.Epsilon)
		{
			ExternalManager.Destroy(m_DetectorObject);
			m_DetectorObject = null;
			m_DetectorName = null;
			return false;
		}
		SphereCollider sphereCollider = collider.AddCollider<SphereCollider>(m_DetectorName, isTrigger: true);
		if (sphereCollider == null)
		{
			ExternalManager.Destroy(m_DetectorObject);
			m_DetectorObject = null;
			m_DetectorName = null;
			return false;
		}
		sphereCollider.center = Vector3.zero;
		sphereCollider.radius = value2 / num;
		m_RegisteredCollider = collider;
		m_WorldMapId = worldMapId;
		m_DetectorRange = value2;
		m_HasRegistered = true;
		collider.AddCollisionProbeExitHandler(m_DetectorName, isTrigger: true, ECollisionMask.Hero, OnPlayerExitRange);
		return true;
	}

	private void UnregisterDetection()
	{
		if (m_RegisteredCollider != null)
		{
			m_RegisteredCollider.RemoveCollisionProbeExitHandler(m_DetectorName, ECollisionMask.Hero, OnPlayerExitRange);
			m_RegisteredCollider.RemoveCollider(m_DetectorName);
		}
		if (m_DetectorObject != null)
		{
			ExternalManager.Destroy(m_DetectorObject);
		}
		m_RegisteredCollider = null;
		m_DetectorObject = null;
		m_DetectorName = null;
		m_WorldMapId = 0;
		m_DetectorRange = 0f;
		m_HasRegistered = false;
	}

	private void OnPlayerExitRange(ICollisionProbe probe)
	{
		if (m_HasRegistered && !IsControllingHeroInRange())
		{
			int worldMapId = m_WorldMapId;
			UnregisterDetection();
			m_BeforeReset.Call(default);
			AzurWorld.service.map.MarkObjectActiveState(worldMapId, isActive: false, immediately: true);
			AzurWorld.service.map.MarkObjectActiveState(worldMapId, isActive: true, immediately: true);
		}
	}

	private bool IsControllingHeroInRange()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !controllingHeroEntity.IsValid())
		{
			return false;
		}
		if (m_DetectorObject == null)
		{
			return false;
		}
		return (controllingHeroEntity.entity.transform.position - m_DetectorObject.transform.position).sqrMagnitude <= m_DetectorRange * m_DetectorRange;
	}
}
