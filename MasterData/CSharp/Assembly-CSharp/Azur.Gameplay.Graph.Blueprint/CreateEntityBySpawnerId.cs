using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通过spawnerId动态创建Entity", 0)]
[Category("世界/通用/entity")]
[Description("输入spawnerId，动态创建实体对象，动态实体需要手动管理删除，否则会有泄漏")]
public class CreateEntityBySpawnerId : WorldFlowNode
{
	private ValueInput<int> m_ValueSpawnerId;

	private ValueInput<EEntityType> m_ValueEntityType;

	private ValueInput<EWorldObjectType> m_ValueWorldType;

	private ValueInput<int> m_ValueBlueprintId;

	private ValueInput<int> m_ValueAiId;

	private ValueInput<Vector3> m_ValuePositionId;

	private ValueInput<Vector3> m_ValueRotationId;

	private ValueInput<Vector3> m_ValueScaleId;

	private ValueInput<bool> m_IsMultipleCreate;

	private ValueInput<bool> m_ValueAutoDispose;

	private FlowOutput m_Success;

	private FlowOutput m_Failure;

	private ValueInput<bool> m_IsWorldGoItem;

	private PuzzleSpawnerObject m_SpawnerObject;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_ValueSpawnerId = AddValueInput<int>("SpawnerId");
		m_IsWorldGoItem = AddValueInput<bool>("不创建entity，只实例化GO");
		m_IsWorldGoItem.SetDefaultAndSerializedValue(v: false);
		m_ValueEntityType = AddValueInput<EEntityType>("EntityType").SetDefaultAndSerializedValue(EEntityType.WorldItem);
		m_ValueWorldType = AddValueInput<EWorldObjectType>("WorldType").SetDefaultAndSerializedValue(EWorldObjectType.Item);
		m_ValueBlueprintId = AddValueInput<int>("OverrideBlueprintId");
		m_ValueAiId = AddValueInput<int>("OverrideAiId");
		m_ValuePositionId = AddValueInput<Vector3>("Position");
		m_ValueRotationId = AddValueInput<Vector3>("Rotation");
		m_ValueScaleId = AddValueInput<Vector3>("Scale").SetDefaultAndSerializedValue(Vector3.one);
		m_IsMultipleCreate = AddValueInput<bool>("是否支持创建多个Spawner对象");
		m_ValueAutoDispose = AddValueInput<bool>("自动删除").SetDefaultAndSerializedValue(v: true);
		AddValueOutput("动态Spawner对象", () => m_SpawnerObject);
		AddValueOutput("WorldInstance", () => m_SpawnerObject.GetWorldInstance());
		AddValueOutput("Entity", () => m_SpawnerObject.entity);
		AddValueOutput("EntityId", () => m_SpawnerObject.entityId);
		m_Success = AddFlowOutput("Success");
		m_Failure = AddFlowOutput("Failure");
	}

	private void OnFlowInput(Flow flow)
	{
		if (m_SpawnerObject != null && !m_IsMultipleCreate.value)
		{
			m_Success.Call(flow);
			return;
		}
		int containerId = 0;
		if (graphTarget != null && graphTarget is IDynamicContent dynamicContent)
		{
			containerId = dynamicContent.ContainerObjId;
		}
		else if (entity != null && aliveEntity is WorldEntity worldEntity)
		{
			containerId = worldEntity.worldData.worldMapId;
		}
		WorldInstanceCreationData creationData = default;
		if (m_ValueBlueprintId.value > 0)
		{
			creationData.blueprintId = m_ValueBlueprintId.value;
		}
		if (m_ValueAiId.value > 0)
		{
			creationData.aiId = m_ValueAiId.value;
		}
		creationData.spawnerId = m_ValueSpawnerId.value;
		creationData.pos = m_ValuePositionId.value;
		creationData.rot = Quaternion.Euler(m_ValueRotationId.value);
		creationData.scale = m_ValueScaleId.value;
		creationData.dynamic = true;
		m_SpawnerObject = ClassManager.Get<PuzzleSpawnerObject>();
		m_SpawnerObject.isWorldGoItem = m_IsWorldGoItem.value;
		m_SpawnerObject.Create(m_ValueSpawnerId.value, containerId, creationData, (entity != null) ? aliveEntity.transform.parent : graphAgent.transform, (PuzzleSpawnerObject _) =>
		{
			m_Success.Call(flow);
		});
		if (m_SpawnerObject.entityId == 0 && !m_IsWorldGoItem.value)
		{
			ClassManager.Free(m_SpawnerObject);
			m_SpawnerObject = null;
			m_Failure.Call(flow);
		}
	}

	protected override void OnStop()
	{
		if (m_SpawnerObject != null && m_ValueAutoDispose.value)
		{
			ClassManager.Free(m_SpawnerObject);
			m_SpawnerObject = null;
		}
	}
}
