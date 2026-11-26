using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Collision;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class MoveVehicleComponent : AzurUnitComponent, IEntityCollisionProbe, ICollisionProbeTrigger, ICollisionTrigger, ICollisionProbe, ICollisionComponent, IWorldUnitInstanceLifeCycle, IUnitComponentUpdate, IUnitBaseUpdate<IUnitComponentUpdate>, IWorldUnitUpdateOwner
{
	private bool m_SystemAdded;

	private bool m_IsCollisionProbeRegistered;

	private CommonActionExecutor m_Executor;

	private EntityHandle m_EntityHandle;

	private int m_LastTriggerSTPId;

	private int m_NextTargetStpId;

	public WorldUnit TargetUnit { get; private set; }

	public bool m_Triggered { get; set; }

	public HashSet<ICollisionComponent> m_TriggerComparision { get; set; }

	public ECollisionMask kMask => ECollisionMask.MoveVehicle;

	public HashSet<ICollisionField> m_TriggeredFields { get; set; }

	public EntityHandle entityHandle
	{
		get
		{
			if (m_EntityHandle != null && !m_EntityHandle.IsValid())
			{
				m_EntityHandle = null;
			}
			return m_EntityHandle;
		}
	}

	private CommonActionExecutor GetActionExecutor
	{
		get
		{
			if (m_Executor == null)
			{
				m_Executor = new CommonActionExecutor();
			}
			return m_Executor;
		}
	}

	private AliveEntity GetAliveEntity
	{
		get
		{
			EntityHandle entityHandle = this.entityHandle;
			if (entityHandle == null || !entityHandle.IsValid())
			{
				return null;
			}
			return entityHandle.GetEntity<AliveEntity>();
		}
	}

	bool IUnitComponentUpdate.FollowOwnerUpdateLod => true;

	protected override void OnCreate()
	{
		TargetUnit = m_Target as WorldUnit;
		m_LastTriggerSTPId = 0;
	}

	protected override void OnDispose()
	{
		UnregisterCollisionProbe();
		m_Executor?.Dispose();
		m_Executor = null;
		TargetUnit = null;
		m_SystemAdded = false;
		m_EntityHandle = null;
		m_NextTargetStpId = 0;
		m_LastTriggerSTPId = 0;
	}

	public void OnInstanceCreated(IWorldInstance instance)
	{
		if (instance is WorldEntity worldEntity && worldEntity.IsValid())
		{
			m_EntityHandle = worldEntity.BindHandle;
		}
		else
		{
			m_EntityHandle = null;
		}
		m_NextTargetStpId = 0;
		m_LastTriggerSTPId = 0;
		if (TargetUnit.DefaultAOIContainerId != 0)
		{
			AzurWorld.AOI.SetNeedRefreshPos(TargetUnit.DefaultAOIContainerId, needRefreshPos: true);
		}
		TryAddMoveVehicleSystem();
	}

	public void OnInstanceDestroy()
	{
		UnregisterCollisionProbe();
		m_SystemAdded = false;
		m_EntityHandle = null;
		m_NextTargetStpId = 0;
		m_LastTriggerSTPId = 0;
	}

	public float4 GetProbe()
	{
		Vector3 vector = entityHandle?.GetData<AliveData>()?.GetPosition() ?? Vector3.zero;
		return new float4(vector.x, vector.y, vector.z, 10f);
	}

	private void TryAddMoveVehicleSystem()
	{
		if (m_SystemAdded || TargetUnit == null)
		{
			return;
		}
		EntityHandle entityHandle = this.entityHandle;
		if (entityHandle != null)
		{
			AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
			if (entity != null)
			{
				m_SystemAdded = true;
				entity.AddSystem(ClassManager.Get<MoveVehicleSystem>());
				this.Register();
				m_IsCollisionProbeRegistered = true;
			}
		}
	}

	private void UnregisterCollisionProbe()
	{
		if (m_IsCollisionProbeRegistered)
		{
			this.UnRegister();
			m_IsCollisionProbeRegistered = false;
		}
	}

	public void SetNextTargetStpId(int stpId)
	{
		m_NextTargetStpId = stpId;
	}

	public void SetActionList(int stpId, List<CommonActionDataBase> actionList)
	{
		if ((m_LastTriggerSTPId == 0 || m_NextTargetStpId <= 0 || stpId == m_NextTargetStpId) && m_LastTriggerSTPId != stpId)
		{
			m_LastTriggerSTPId = stpId;
			GetActionExecutor.Stop();
			GetActionExecutor.Init(actionList);
			GetActionExecutor.SetBlackBoard("EntityParentID", GetAliveEntity.data.entityId);
			GetActionExecutor.Start();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		GetActionExecutor.Update(deltaTime);
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitComponentUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateEveryFrame(shouldCheckDirty: false, accumulateDeltaTimeWhenLodSkipped: true);
	}

	void IUnitBaseUpdate<IUnitComponentUpdate>.Update(in UpdateContext context)
	{
		OnUpdate(context.deltaTime);
	}
}
