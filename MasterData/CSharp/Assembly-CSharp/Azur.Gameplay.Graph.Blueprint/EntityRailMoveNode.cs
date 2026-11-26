using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Gameplay.Tools.RailEditor;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("【物体轨道移动】", 0)]
[Category("世界/通用/entity")]
[Description("让物体沿轨道曲线移动，填写轨道组ID和需要移动的Entity")]
public class EntityRailMoveNode : WorldFlowNode
{
	[Name("轨道组ID", 0)]
	public BBParameter<int> railGroupId;

	[Name("轨道索引", 0)]
	public BBParameter<int> railIndex = new BBParameter<int>
	{
		value = 0
	};

	[Name("同步朝向", 0)]
	public BBParameter<bool> syncRotation = new BBParameter<bool>
	{
		value = true
	};

	[Name("更新AOI位置", 0)]
	public BBParameter<bool> updateAOIPosition = new BBParameter<bool>
	{
		value = false
	};

	private ValueInput<EntityHandle> m_Entity;

	private FlowOutput m_OutFinish;

	private FlowOutput m_OutControlPointArrived;

	private Flow m_CachedFlow;

	private RailConfig m_RailConfig;

	private AssetOperation m_RailConfigLoadOperation;

	private RuntimeRail m_RuntimeRail;

	private EntityHandle m_TargetEntity;

	private bool m_IsMoving;

	private int m_RunningUpdateTimerId;

	private int m_CurrentControlPointId = -1;

	private bool m_RailCompleted;

	protected override void RegisterPorts()
	{
		m_Entity = AddValueInput<EntityHandle>("物体Entity");
		AddFlowInput("开始移动", OnStartMove);
		AddFlowInput("停止移动", OnStopMove);
		AddFlowInput("从上次停止的位置开始移动", OnResumeMove);
		m_OutFinish = AddFlowOutput("移动完成");
		m_OutControlPointArrived = AddFlowOutput("控制点到达");
		AddValueOutput("控制点ID", () => m_CurrentControlPointId);
	}

	private void OnLateUpdate(float deltaTime)
	{
		if (!m_IsMoving || m_RuntimeRail == null || m_TargetEntity == null)
		{
			return;
		}
		Entity entity = m_TargetEntity.entity;
		if (entity == null || entity.transform == null)
		{
			DoStop();
			return;
		}
		m_RuntimeRail.UpdateTime(deltaTime, Vector3.zero, 1f);
		entity.transform.position = m_RuntimeRail.GetCurrentPosition();
		if (syncRotation.value)
		{
			Transform rawTransform = entity.transform.GetRawTransform();
			if (rawTransform != null)
			{
				rawTransform.rotation = m_RuntimeRail.GetCurrentRotation();
			}
		}
		if (m_RailCompleted)
		{
			RuntimeRail runtimeRail = m_RuntimeRail;
			Rail config = runtimeRail.config;
			if (!config.isClosed)
			{
				OnControlPointArrived(config.ID, config.controlPoints.get_Item(config.controlPoints.Count - 1).ID);
			}
			if (m_RuntimeRail == runtimeRail)
			{
				m_RailCompleted = false;
				m_OutFinish.Call(m_CachedFlow);
			}
		}
	}

	protected override void OnStop()
	{
		CleanUp();
	}

	private void OnStartMove(Flow flow)
	{
		m_TargetEntity = m_Entity.value;
		if (m_TargetEntity == null)
		{
			m_TargetEntity = entity;
		}
		if (m_TargetEntity == null || m_TargetEntity.entity == null)
		{
			MJLog.LogError("[EntityRailMoveNode] 目标Entity为空, graph:{0}", graph?.name, ELogModule.Playable);
			return;
		}
		if (railGroupId == null)
		{
			MJLog.LogError("[EntityRailMoveNode] railGroupId为空, 检查蓝图节点配置, graph:{0}", graph?.name, ELogModule.Playable);
			return;
		}
		m_CachedFlow = flow;
		if (updateAOIPosition.value)
		{
			AzurWorld.AOI.SetNeedRefreshPos(m_TargetEntity.entity, needRefreshPos: true);
		}
		string railConfigAssetPath = RailRuntimeUtil.GetRailConfigAssetPath(railGroupId.value);
		LoadRailConfig(railConfigAssetPath);
	}

	private void OnStopMove(Flow flow)
	{
		DoStop();
	}

	private void OnResumeMove(Flow flow)
	{
		if (!m_IsMoving)
		{
			if (m_RuntimeRail == null)
			{
				OnStartMove(flow);
			}
			else if (m_RuntimeRail.Resume())
			{
				m_CachedFlow = flow;
				StartRailUpdate();
			}
		}
	}

	private void LoadRailConfig(string assetPath)
	{
		if (m_RailConfig != null)
		{
			StartRailMove();
		}
		else
		{
			m_RailConfigLoadOperation = AssetManager.Instance.LoadAssetAsync<RailConfig>(assetPath, EAssetOperationModule.World, OnRailConfigLoaded, LoadPriority.High);
		}
	}

	private void OnRailConfigLoaded(AssetOperation operation)
	{
		if (operation.Success)
		{
			RailConfig asset = operation.GetAsset<RailConfig>();
			if ((object)asset != null)
			{
				m_RailConfig = asset;
				StartRailMove();
				return;
			}
		}
		MJLog.LogError("[EntityRailMoveNode] 加载轨道配置失败, 轨道组ID:{0}, graph:{1}", railGroupId?.value, graph?.name, ELogModule.Playable);
	}

	private void StartRailMove()
	{
		if (!(m_RailConfig == null) && m_RunningUpdateTimerId == 0)
		{
			List<Rail> rails = m_RailConfig.railGroups.rails;
			int index = Mathf.Clamp(railIndex?.value ?? 0, 0, rails.Count - 1);
			m_RuntimeRail = new RuntimeRail();
			m_RuntimeRail.SetConfig(rails.get_Item(index), m_RailConfig.railGroups.position, m_RailConfig.railGroups.rotation);
			m_RailCompleted = false;
			m_RuntimeRail.onCompleted.Add(OnRailCompleted);
			m_RuntimeRail.onChangeControl.Add(OnControlPointArrived);
			m_RuntimeRail.Start();
			Entity entity = m_TargetEntity?.entity;
			if (entity != null && entity.transform != null)
			{
				entity.transform.position = m_RuntimeRail.GetCurrentPosition();
			}
			StartRailUpdate();
		}
	}

	private void StartRailUpdate()
	{
		m_IsMoving = true;
		m_RunningUpdateTimerId = AzurWorld.Instance.worldTimer.Repeat(OnLateUpdate, 0f);
	}

	private void OnRailCompleted(int railId)
	{
		m_RailCompleted = true;
		DoStop();
	}

	private void OnControlPointArrived(int railId, int controlPointId)
	{
		Rail config = m_RuntimeRail.config;
		if (config.isClosed || m_RailCompleted || controlPointId != config.controlPoints.get_Item(config.controlPoints.Count - 1).ID)
		{
			m_CurrentControlPointId = controlPointId;
			m_OutControlPointArrived.Call(m_CachedFlow);
		}
	}

	private void DoStop()
	{
		if (m_IsMoving)
		{
			AzurWorld.Instance.worldTimer.Stop(m_RunningUpdateTimerId);
			m_RunningUpdateTimerId = 0;
			m_IsMoving = false;
			m_RuntimeRail?.Stop();
		}
	}

	private void CleanUp()
	{
		DoStop();
		if (m_RuntimeRail != null)
		{
			m_RuntimeRail.onCompleted.Clear();
			m_RuntimeRail.onChangeControl.Clear();
			m_RuntimeRail.ClearData();
			m_RuntimeRail = null;
		}
		if (m_RailConfigLoadOperation.IsValid)
		{
			m_RailConfigLoadOperation.Dispose();
		}
		m_RailConfigLoadOperation = default;
		m_RailConfig = null;
		m_TargetEntity = null;
		m_RailCompleted = false;
	}
}
