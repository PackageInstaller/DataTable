using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Runtime.Collision;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Enitity收到部分事件集合", 0)]
[Category("世界/通用/entity")]
[Description("当目标Entity收到以下广播事件时可以触发\n 进入Trigger范围 \n 离开Trigger范围 \n 接收到对应事件")]
[HasRefreshButton]
public class OnEntityListenerEvent : WorldEventNode
{
	private FlowOutput m_eventOut;

	private EntityHandle triggeredEntity;

	private List<FlowOutput> m_enterOuts = new List<FlowOutput>();

	private List<FlowOutput> m_exitOuts = new List<FlowOutput>();

	private List<FlowOutput> m_stayOuts = new List<FlowOutput>();

	private EntityHandle enterEntity;

	private EntityHandle exitEntity;

	private EntityHandle stayEntity;

	private List<FlowOutput> m_battleEntity = new List<FlowOutput>();

	private FlowOutput m_ControllingChangeOutput;

	[Name("事件类型", 0)]
	public EBoardCastEventType eventType;

	[Name("事件自定义值", 0)]
	public int eventValue;

	[Name("世界相关触发类型", 0)]
	public List<EWorldEvent> worldEventType = new List<EWorldEvent>();

	[Name("进入区域触发类型", 0)]
	public List<EEntityType> enterEntityType = new List<EEntityType>();

	[Name("离开区域触发类型", 0)]
	public List<EEntityType> exitEntityType = new List<EEntityType>();

	[Name("存在区域触发类型", 0)]
	public List<EEntityType> stayEntityType = new List<EEntityType>();

	private ECollisionMask m_EnterDetectorType;

	private ECollisionMask m_ExitDetectorType;

	private ECollisionMask m_StayDetectorType;

	private HashSet<EEntityType> m_enterEntityTypeSet = new HashSet<EEntityType>();

	private ValueInput<string> m_TriggerName;

	protected override void RegisterPorts()
	{
		m_eventOut = AddFlowOutput("广播消息发送");
		m_enterOuts.Clear();
		for (int i = 0; i < enterEntityType.Count; i++)
		{
			m_enterOuts.Add(AddFlowOutput($"产生Entity进入事件类型为{enterEntityType.get_Item(i).ToString()}"));
		}
		m_exitOuts.Clear();
		for (int j = 0; j < exitEntityType.Count; j++)
		{
			m_exitOuts.Add(AddFlowOutput($"产生Entity离开事件类型为{exitEntityType.get_Item(j).ToString()}"));
		}
		m_stayOuts.Clear();
		for (int k = 0; k < stayEntityType.Count; k++)
		{
			m_stayOuts.Add(AddFlowOutput($"产生Entity存在事件类型为{stayEntityType.get_Item(k).ToString()}"));
		}
		m_battleEntity.Clear();
		for (int l = 0; l < worldEventType.Count; l++)
		{
			m_battleEntity.Add(AddFlowOutput($"产生了世界事件{worldEventType.get_Item(l).ToString()}"));
		}
		m_ControllingChangeOutput = AddFlowOutput("主控变更事件");
		AddValueOutput("自定义值", () => eventValue);
		AddValueOutput("物件自身Entity", () => triggeredEntity);
		AddValueOutput("进入触发区域的Entity", () => enterEntity);
		AddValueOutput("离开触发区域的Entity", () => exitEntity);
		AddValueOutput("存在触发区域的Entity", () => stayEntity);
		m_TriggerName = AddValueInput<string>("TriggerName");
	}

	private void eventReviece(EBoardCastEventType type, int value)
	{
		if (type == eventType && value == eventValue)
		{
			m_eventOut.Call(default);
		}
	}

	protected override void OnStop()
	{
		if (graph.entity != null)
		{
			string value = m_TriggerName.GetValue();
			if (graph.entity.GetEntity<AliveEntity>().model is ICollider collider)
			{
				collider.RemoveTriggerEnterHandler(value, OnTriggerEnterCollider);
				collider.RemoveTriggerExitHandler(value, OnTriggerExitCollider);
				collider.RemoveTriggerStayHandler(value, OnTriggerStayCollider);
				if (m_EnterDetectorType != ECollisionMask.None)
				{
					collider.RemoveCollisionProbeEnterHandler(value, m_EnterDetectorType, OnCollisionProbeEnter);
				}
				if (m_ExitDetectorType != ECollisionMask.None)
				{
					collider.RemoveCollisionProbeExitHandler(value, m_ExitDetectorType, OnCollisionProbeExit);
				}
				if (m_StayDetectorType != ECollisionMask.None)
				{
					collider.RemoveCollisionProbeStayHandler(value, m_StayDetectorType, OnCollisionProbeStay);
				}
			}
			graph.entity.GetEntity<AliveEntity>().handler?.boardCastEventHandler.Remove(eventReviece);
		}
		for (int i = 0; i < worldEventType.Count; i++)
		{
			EventAdapter<EWorldEvent>.instance.Cancel(worldEventType.get_Item(i), WorldEventCallBack);
		}
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer != null && mainPlayer.entity != null)
		{
			(mainPlayer.entity as PlayerEntity)?.handler.onControllingEntitySwitch.Remove(OnControllingEntitySwitch);
		}
		m_EnterDetectorType = ECollisionMask.None;
		m_ExitDetectorType = ECollisionMask.None;
		m_StayDetectorType = ECollisionMask.None;
	}

	protected override void OnStart()
	{
		if (graph.entity != null)
		{
			graph.entity.GetEntity<AliveEntity>().handler?.boardCastEventHandler.Add(eventReviece);
			triggeredEntity = graph.entity;
			string value = m_TriggerName.GetValue();
			if (graph.entity.GetEntity<AliveEntity>().model is ICollider collider)
			{
				collider.AddTriggerEnterHandler(value, OnTriggerEnterCollider);
				collider.AddTriggerExitHandler(value, OnTriggerExitCollider);
				collider.AddTriggerStayHandler(value, OnTriggerStayCollider);
				m_EnterDetectorType = ECollisionMask.None;
				foreach (EEntityType item in enterEntityType)
				{
					m_EnterDetectorType |= EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(item, logErrorWhenCantGet: true);
				}
				if (m_EnterDetectorType != ECollisionMask.None)
				{
					collider.AddCollisionProbeEnterHandler(value, isTrigger: true, m_EnterDetectorType, OnCollisionProbeEnter);
				}
				m_ExitDetectorType = ECollisionMask.None;
				foreach (EEntityType item2 in exitEntityType)
				{
					m_ExitDetectorType |= EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(item2, logErrorWhenCantGet: true);
				}
				if (m_ExitDetectorType != ECollisionMask.None)
				{
					collider.AddCollisionProbeExitHandler(value, isTrigger: true, m_ExitDetectorType, OnCollisionProbeExit);
				}
				m_StayDetectorType = ECollisionMask.None;
				foreach (EEntityType item3 in stayEntityType)
				{
					m_StayDetectorType |= EntityCollisionDispatcherHelper.GetCollisionLayerFromEntityType(item3, logErrorWhenCantGet: true);
				}
				if (m_StayDetectorType != ECollisionMask.None)
				{
					collider.AddCollisionProbeStayHandler(value, isTrigger: true, m_StayDetectorType, OnCollisionProbeStay);
				}
			}
		}
		for (int i = 0; i < worldEventType.Count; i++)
		{
			EventAdapter<EWorldEvent>.instance.Listen(worldEventType.get_Item(i), WorldEventCallBack);
		}
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer != null && mainPlayer.entity != null)
		{
			PlayerEntity obj = mainPlayer.entity as PlayerEntity;
			obj?.handler.onControllingEntitySwitch.Remove(OnControllingEntitySwitch);
			obj?.handler.onControllingEntitySwitch.Add(OnControllingEntitySwitch);
		}
	}

	private void OnTriggerStayCollider(Collider collider)
	{
		OnTriggerStayCollider(CollisionManager.GetEntityFromCollider(collider).entityHandle);
	}

	private void OnCollisionProbeStay(ICollisionProbe probe)
	{
		if (probe is IEntityCollisionProbe entityCollisionProbe)
		{
			OnTriggerStayCollider(entityCollisionProbe.entityHandle);
		}
	}

	private void OnTriggerStayCollider(EntityHandle tarEntity)
	{
		if (tarEntity != null && tarEntity.entity.data != null)
		{
			EEntityType entityType = tarEntity.entity.data.entityType;
			if (!m_enterEntityTypeSet.Contains(entityType))
			{
				OnTriggerCollider(tarEntity, isEnter: true);
			}
			if (stayEntityType.Contains(entityType))
			{
				int index = stayEntityType.IndexOf(entityType);
				stayEntity = tarEntity;
				m_stayOuts.get_Item(index).Call(default);
			}
		}
	}

	private void OnTriggerEnterCollider(Collider collider)
	{
		OnTriggerCollider(collider, isEnter: true);
	}

	private void OnTriggerExitCollider(Collider collider)
	{
		OnTriggerCollider(collider, isEnter: false);
	}

	private void OnCollisionProbeEnter(ICollisionProbe probe)
	{
		OnTriggerCollisionProbe(probe, isEnter: true);
	}

	private void OnCollisionProbeExit(ICollisionProbe probe)
	{
		OnTriggerCollisionProbe(probe, isEnter: false);
	}

	private void OnTriggerCollisionProbe(ICollisionProbe probe, bool isEnter)
	{
		if (probe is IEntityCollisionProbe entityCollisionProbe)
		{
			OnTriggerCollider(entityCollisionProbe.entityHandle, isEnter);
		}
	}

	private void OnTriggerCollider(Collider collider, bool isEnter)
	{
		OnTriggerCollider(CollisionManager.GetEntityFromCollider(collider).entityHandle, isEnter);
	}

	private void OnTriggerCollider(EntityHandle tarEntity, bool isEnter)
	{
		if (tarEntity == null || tarEntity.entity.data == null)
		{
			return;
		}
		EEntityType entityType = tarEntity.entity.data.entityType;
		if (isEnter)
		{
			m_enterEntityTypeSet.Add(entityType);
			if (enterEntityType.Contains(entityType))
			{
				int index = enterEntityType.IndexOf(entityType);
				enterEntity = tarEntity;
				m_enterOuts.get_Item(index).Call(default);
			}
		}
		else
		{
			m_enterEntityTypeSet.Remove(entityType);
			if (exitEntityType.Contains(entityType))
			{
				int index2 = exitEntityType.IndexOf(entityType);
				exitEntity = tarEntity;
				m_exitOuts.get_Item(index2).Call(default);
			}
		}
	}

	private void WorldEventCallBack(EWorldEvent id, VarList args)
	{
		int num = worldEventType.IndexOf(id);
		if (num >= 0)
		{
			m_battleEntity.get_Item(num).Call(default);
		}
	}

	private void OnControllingEntitySwitch(EntityHandle lastEntity, EntityHandle nextEntity)
	{
		m_ControllingChangeOutput.Call(default);
	}
}
