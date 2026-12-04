using System;
using CSnap.Core;
using CSnap.Execution;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Client;

public class MonsterSpawnEffectLogicSocket : EntityActorLogicSocket
{
	private TaskOperationHandle<uint> loadTaskOperationHandle;

	private PriorityTaskExecutor exccutor;

	private uint entityId;

	private Action<TaskOperationHandle<uint>> _spawnVfxAction;

	public MonsterSpawnEffectLogicSocket()
	{
		_spawnVfxAction = AttackSpawnVfx;
	}

	protected override void OnInit()
	{
		if (Entity != null && PawnUtil.IsAlive(Entity))
		{
			entityId = Entity.ID;
			ExecutorService service = World.GetService<ExecutorService>("ExecutorService");
			exccutor = service.GetExecutor() as PriorityTaskExecutor;
			if (exccutor != null)
			{
				loadTaskOperationHandle = service.GetExecutor().StartNextFrameSpawnTaskOperation(0);
				loadTaskOperationHandle.Completed += _spawnVfxAction;
			}
		}
	}

	protected void AttackSpawnVfx(TaskOperationHandle<uint> handle)
	{
		if (Entity != null)
		{
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.VFXTypeId = 0u;
			oneObject.SpawnerEntityId = Entity.ID;
			oneObject.VFXIndexId = 100035;
			oneObject.Position = Entity.GetComponent<TransformPositionComponent>().LogicPosition;
			oneObject.Rotation = quaternion.Euler(Entity.GetComponent<TransformRotationComponent>().LogicRotation);
			oneObject.Scale = new float3(1f, 1f, 1f);
			VFXUtils.SpawnAsyncVFX(World, oneObject);
		}
	}

	protected override void OnShutDown()
	{
		if (exccutor != null)
		{
			exccutor.ReleaseSpawnTaskOperation(loadTaskOperationHandle);
		}
	}
}
