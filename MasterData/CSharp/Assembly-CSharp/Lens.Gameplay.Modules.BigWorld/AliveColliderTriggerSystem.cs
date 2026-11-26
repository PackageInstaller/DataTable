using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Runtime.Collision;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveColliderTriggerSystem : ISystem, IClass, ITransmit, IUpdate
{
	private EntityHandle m_entityHandle;

	private ICollider m_modelCollider;

	private List<ColliderTriggerAction> m_triggerActionList;

	private Dictionary<long, TriggerCallbackCollisionField> m_paramTriggerList;

	private Dictionary<long, List<ColliderTriggerAction>> m_paramTriggerActionList;

	private Dictionary<long, List<VirtualTriggerParam>> m_paramTriggerParamList;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; }

	public bool isUpdateFrameAble { get; }

	public bool staticBeforeUpdateCondition { get; }

	public bool staticLateUpdateCondition { get; }

	public void OnReset()
	{
		foreach (ColliderTriggerAction triggerAction in m_triggerActionList)
		{
			RemoveColliderTrigger(triggerAction);
		}
		m_triggerActionList.Clear();
		foreach (KeyValuePair<long, List<ColliderTriggerAction>> paramTriggerAction in m_paramTriggerActionList)
		{
			long key = paramTriggerAction.Key;
			if (!m_paramTriggerList.ContainsKey(key))
			{
				continue;
			}
			foreach (ColliderTriggerAction item in paramTriggerAction.Value)
			{
				RemoveColliderTriggerWithParam(key, item, removeFromList: false);
			}
		}
		m_paramTriggerActionList.Clear();
		m_paramTriggerParamList.Clear();
		foreach (TriggerCallbackCollisionField value in m_paramTriggerList.Values)
		{
			ClassManager.Free(value);
		}
		m_paramTriggerList.Clear();
		m_entityHandle = null;
		m_modelCollider = null;
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entityHandle = entity;
		m_modelCollider = entity.GetEntity<AliveEntity>()?.model as ICollider;
		_ = m_modelCollider;
		m_triggerActionList = new List<ColliderTriggerAction>();
		m_paramTriggerList = new Dictionary<long, TriggerCallbackCollisionField>();
		m_paramTriggerActionList = new Dictionary<long, List<ColliderTriggerAction>>();
		m_paramTriggerParamList = new Dictionary<long, List<VirtualTriggerParam>>();
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if ((type != ETransmitType.AddColliderTrigger && type != ETransmitType.RemoveColliderTrigger) || !(args is AddColliderTriggerArgs { param: var param } addColliderTriggerArgs))
		{
			return;
		}
		if (type == ETransmitType.AddColliderTrigger)
		{
			if (param.colliderType == EColliderType.None)
			{
				AddColliderTrigger(addColliderTriggerArgs.data);
			}
			else
			{
				AddColliderTriggerWithParam(addColliderTriggerArgs.param, addColliderTriggerArgs.data);
			}
		}
		else if (param.colliderType == EColliderType.None)
		{
			RemoveColliderTrigger(addColliderTriggerArgs.data);
		}
		else
		{
			RemoveColliderTriggerWithParam(addColliderTriggerArgs.param.GetHashCode(), addColliderTriggerArgs.data);
		}
	}

	private void AddColliderTrigger(ColliderTriggerAction data)
	{
		switch (data.triggerType)
		{
		case EColliderTriggerType.Enter:
			AddTriggerEnterHandler(data.action, data.collisionMask);
			break;
		case EColliderTriggerType.Stay:
			AddTriggerStayHandler(data.action, data.collisionMask);
			break;
		case EColliderTriggerType.Exit:
			AddTriggerExitHandler(data.action, data.collisionMask);
			break;
		}
		m_triggerActionList.Add(data);
	}

	private void AddColliderTriggerWithParam(VirtualTriggerParam param, ColliderTriggerAction data)
	{
		long num = param.GetHashCode();
		TriggerCallbackCollisionField orCreateField = GetOrCreateField(num, param, data.collisionMask);
		if (orCreateField != null)
		{
			switch (data.triggerType)
			{
			case EColliderTriggerType.Enter:
				orCreateField.AddEnterCallback(data.action);
				break;
			case EColliderTriggerType.Stay:
				orCreateField.AddStayCallback(data.action);
				break;
			case EColliderTriggerType.Exit:
				orCreateField.AddExitCallback(data.action);
				break;
			}
			if (!m_paramTriggerActionList.ContainsKey(num))
			{
				m_paramTriggerActionList.Add(num, new List<ColliderTriggerAction>());
			}
			if (!m_paramTriggerParamList.ContainsKey(num))
			{
				m_paramTriggerParamList.Add(num, new List<VirtualTriggerParam>());
			}
			m_paramTriggerActionList.get_Item(num).Add(data);
			m_paramTriggerParamList.get_Item(num).Add(param);
		}
	}

	private void RemoveColliderTrigger(ColliderTriggerAction data)
	{
		switch (data.triggerType)
		{
		case EColliderTriggerType.Enter:
			RemoveTriggerEnterHandler(data.action, data.collisionMask);
			break;
		case EColliderTriggerType.Stay:
			RemoveTriggerStayHandler(data.action, data.collisionMask);
			break;
		case EColliderTriggerType.Exit:
			RemoveTriggerExitHandler(data.action, data.collisionMask);
			break;
		}
		m_triggerActionList.Remove(data);
	}

	private void RemoveColliderTriggerWithParam(long hashCode, ColliderTriggerAction data, bool removeFromList = true)
	{
		if (!m_paramTriggerList.TryGetValue(hashCode, out var value))
		{
			return;
		}
		switch (data.triggerType)
		{
		case EColliderTriggerType.Enter:
			value.RemoveEnterCallback(data.action);
			break;
		case EColliderTriggerType.Stay:
			value.RemoveStayCallback(data.action);
			break;
		case EColliderTriggerType.Exit:
			value.RemoveExitCallback(data.action);
			break;
		}
		if (removeFromList)
		{
			m_paramTriggerActionList.get_Item(hashCode).Remove(data);
			if (!value.HasCallbacks)
			{
				ClassManager.Free(value);
				m_paramTriggerList.Remove(hashCode);
			}
		}
	}

	private void AddTriggerEnterHandler(Action<ICollisionProbe> action, ECollisionMask collisionMask)
	{
		m_modelCollider.AddCollisionProbeEnterHandler(null, isTrigger: true, collisionMask, action);
	}

	private void RemoveTriggerEnterHandler(Action<ICollisionProbe> action, ECollisionMask collisionMask)
	{
		m_modelCollider.RemoveCollisionProbeEnterHandler(null, collisionMask, action);
	}

	private void AddTriggerStayHandler(Action<ICollisionProbe> action, ECollisionMask collisionMask)
	{
		m_modelCollider.AddCollisionProbeStayHandler(null, isTrigger: true, collisionMask, action);
	}

	private void RemoveTriggerStayHandler(Action<ICollisionProbe> action, ECollisionMask collisionMask)
	{
		m_modelCollider.RemoveCollisionProbeStayHandler(null, collisionMask, action);
	}

	private void AddTriggerExitHandler(Action<ICollisionProbe> action, ECollisionMask collisionMask)
	{
		m_modelCollider.AddCollisionProbeExitHandler(null, isTrigger: true, collisionMask, action);
	}

	private void RemoveTriggerExitHandler(Action<ICollisionProbe> action, ECollisionMask collisionMask)
	{
		m_modelCollider.RemoveCollisionProbeExitHandler(null, collisionMask, action);
	}

	private TriggerCallbackCollisionField GetOrCreateField(long hashCode, VirtualTriggerParam param, ECollisionMask collisionMask)
	{
		if (m_paramTriggerList.TryGetValue(hashCode, out var value))
		{
			return value;
		}
		Transform transform = m_entityHandle?.entity?.transform?.GetRawTransform();
		if (transform == null)
		{
			return null;
		}
		value = ClassManager.Get<TriggerCallbackCollisionField>();
		value.Init(collisionMask, transform, param);
		m_paramTriggerList.set_Item(hashCode, value);
		return value;
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnUpdate()
	{
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
		if (!Macro.DRAW_COLLIDER_TRIGGER)
		{
			return;
		}
		Vector3 position = m_entityHandle.entity.transform.position;
		foreach (KeyValuePair<long, List<VirtualTriggerParam>> paramTriggerParam in m_paramTriggerParamList)
		{
			foreach (VirtualTriggerParam item in paramTriggerParam.Value)
			{
				switch (item.colliderType)
				{
				case EColliderType.Capsule:
					VisualizeDebugManager.DrawCapsule(item.center + position, item.height / 2f, item.radius, m_entityHandle.entity.transform.rotation, Color.green);
					break;
				case EColliderType.Rectangle:
					VisualizeDebugManager.DrawBox(item.center + position, m_entityHandle.entity.transform.rotation, new Vector3(item.size.x, item.height, item.size.y), Color.green);
					break;
				case EColliderType.Circle:
					VisualizeDebugManager.DrawSphere(item.center + position, item.radius, 24, Color.green);
					break;
				}
			}
		}
	}

	public void OnLateUpdate()
	{
	}
}
