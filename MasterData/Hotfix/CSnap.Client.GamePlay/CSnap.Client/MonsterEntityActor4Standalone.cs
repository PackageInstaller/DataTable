using System;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.Server;
using CustomGamePlay;
using Entitas;
using KinematicCharacterController;
using UnityEngine;
using UnityEngine.AI;

namespace CSnap.Client;

public class MonsterEntityActor4Standalone : MonsterEntityActor4Client, IBrainGetter, INavigationAgent, INavigation, IOffMeshLink, IKccAgent
{
	public static PawnMoveConfigs StaticPawnMoveConfigs;

	private TransformRotationComponent m_RotComp;

	private MonsterRotationDataComponent m_RotData;

	private Transform m_ControlledCharacter;

	private FocusItem m_FocusItem;

	public Transform Model;

	public MonsterEntityActor4Common MonsterCommonBrain;

	[SerializeField]
	protected ENavigationType NavigationType;

	private INavigationAgent m_AgentImpl;

	[SerializeField]
	private CapsuleCollider m_CapsuleCollider;

	[SerializeField]
	protected KinematicCharacterMotor m_KinematicCharacterMotor;

	[SerializeField]
	private NavMeshAgent m_NavMeshAgent;

	[SerializeField]
	private NavMeshCharacterKCC m_NavMeshCharacterKCC;

	public INavigationAgent AgentImpl => m_AgentImpl;

	public KinematicCharacterMotor KCCMotor
	{
		get
		{
			if (AgentImpl is MonsterNavCharacterKCC monsterNavCharacterKCC)
			{
				return monsterNavCharacterKCC.KCCMotor;
			}
			return null;
		}
	}

	public CapsuleCollider CapsuleCollider
	{
		get
		{
			if (m_CapsuleCollider == null)
			{
				m_CapsuleCollider = gameObject.AddComponent<CapsuleCollider>();
			}
			return m_CapsuleCollider;
		}
	}

	public KinematicCharacterMotor KinematicCharacterMotor => m_KinematicCharacterMotor;

	public NavMeshAgent NavMeshAgent
	{
		get
		{
			if (m_NavMeshAgent == null)
			{
				m_NavMeshAgent = gameObject.AddComponent<NavMeshAgent>();
			}
			return m_NavMeshAgent;
		}
	}

	public NavMeshCharacterKCC NavMeshCharacterKCC
	{
		get
		{
			if (m_NavMeshCharacterKCC == null)
			{
				m_NavMeshCharacterKCC = gameObject.AddComponent<NavMeshCharacterKCC>();
			}
			return m_NavMeshCharacterKCC;
		}
	}

	public string GetName => gameObject.name;

	public NavMeshAgent GetNavMeshAgent
	{
		get
		{
			return NavMeshAgent;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public KinematicCharacterMotor GetKinematicCharacterMotor
	{
		get
		{
			return KinematicCharacterMotor;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public NavMeshCharacterKCC GetNavMeshCharacterKCC
	{
		get
		{
			return NavMeshCharacterKCC;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public CapsuleCollider GetCapsuleCollider
	{
		get
		{
			return CapsuleCollider;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	protected override void OnInit(World world, Entity ownerEntity)
	{
		Model = transform.GetChild(0);
		InitKinematicCharacterMotor();
		InitController();
		InitAgent();
		InitBrain();
		base.OnInit(world, ownerEntity);
		IsExecute = true;
	}

	public override void OnMeshLoadComplete()
	{
		base.OnMeshLoadComplete();
		IgnoreCollisionForKcc();
		MonsterCommonBrain.StartAction();
	}

	private void IgnoreCollisionForKcc()
	{
		foreach (ColliderActorBinder actorCollider in m_ColliderDetail.actorColliders)
		{
			if ((bool)actorCollider.mCollider)
			{
				Physics.IgnoreCollision(CapsuleCollider, actorCollider.mCollider);
			}
		}
	}

	protected new void InitController()
	{
		m_FocusItem = default;
		m_FocusItem.Reset();
		m_RotComp = OwnerEntity.GetComponent<TransformRotationComponent>();
		m_RotData = OwnerEntity.GetComponent<MonsterRotationDataComponent>();
		if (m_ControlledCharacter == null)
		{
			m_ControlledCharacter = transform;
		}
		SetControlRotation(m_RotComp.LogicRotation.ToQuaternion());
		EnableController(enable: true);
	}

	public virtual void SetControlRotation(Quaternion newRotation, bool smooth = false, float deltaTime = 0f)
	{
	}

	public PawnMoveConfigs GetStaticMonsterPawnMoveConfig()
	{
		if (StaticPawnMoveConfigs == null)
		{
			StaticPawnMoveConfigs = AssetFacade4Battle.LoadAsset<PawnMoveConfigs>("AIDefaultPawnMoveConfigs");
		}
		return StaticPawnMoveConfigs;
	}

	protected override void OnSkillFinish(bool success, string skillName)
	{
		GetIBrain().SendEvent(skillName, success, null);
	}

	protected override void OnShutdown()
	{
		foreach (ColliderActorBinder actorCollider in m_ColliderDetail.actorColliders)
		{
			if ((bool)actorCollider.mCollider)
			{
				Physics.IgnoreCollision(CapsuleCollider, actorCollider.mCollider, ignore: false);
			}
		}
		OnShutDown_Brain();
		ClearKinematicCharacterMotor();
		base.OnShutdown();
	}

	public override void OnKilled(BattleKillNotifyKeyMsg msg)
	{
		base.OnKilled(msg);
		CapsuleCollider.enabled = false;
	}

	public override void ShutdownBeAttackAble()
	{
		base.ShutdownBeAttackAble();
		CapsuleCollider.enabled = true;
	}

	protected override void OnAbilityFinish(bool success, int abilityID)
	{
		base.OnAbilityFinish(success, abilityID);
		MonsterCommonBrain.SendEvent(BTAT_Ability_CheckData.BTAT_Ability_CheckDataKey, new BTAT_Ability_CheckData
		{
			AbilityID = abilityID,
			Result = success
		}, null);
	}

	private void InitBrain()
	{
		MonsterCommonBrain = new MonsterEntityActor4Common();
		MonsterCommonBrain.Init(World, OwnerEntity, gameObject, EnableController, ResetController, InitMonsterFormStateData);
	}

	private void OnShutDown_Brain()
	{
		MonsterCommonBrain.OnShutDown();
		MonsterCommonBrain = null;
	}

	public IBrain GetIBrain()
	{
		return MonsterCommonBrain;
	}

	private void InitAgent()
	{
		MonsterInfoComponent component = OwnerEntity.GetComponent<MonsterInfoComponent, Game>();
		if (component != null && component.HasInitialized)
		{
			NavigationType = (ENavigationType)component.TypeInfo.AgentTypeId;
		}
		switch (NavigationType)
		{
		case ENavigationType.KCC:
		{
			MonsterNavCharacterKCC monsterNavCharacterKCC2 = new MonsterNavCharacterKCC(World, OwnerEntity, this);
			monsterNavCharacterKCC2.SetKccTickable(tickable: true);
			m_AgentImpl = monsterNavCharacterKCC2;
			break;
		}
		default:
		{
			MonsterNavCharacterKCC monsterNavCharacterKCC = new MonsterNavCharacterKCC(World, OwnerEntity, this);
			monsterNavCharacterKCC.SetKccTickable(tickable: true);
			m_AgentImpl = monsterNavCharacterKCC;
			break;
		}
		case ENavigationType.FlyAgent:
			break;
		}
		TransformPositionComponent component2 = OwnerEntity.GetComponent<TransformPositionComponent>();
		if (m_AgentImpl.SamplePosition(component2.LogicPosition, out var samplePosition))
		{
			MonsterSpawnInfo spawnInfo = component.SpawnInfo;
			spawnInfo.SpawnPos = samplePosition;
			component.SpawnInfo = spawnInfo;
			m_AgentImpl.Warp(samplePosition);
		}
	}

	public void Teleport2BirthPoint()
	{
		MonsterInfoComponent component = OwnerEntity.GetComponent<MonsterInfoComponent, Game>();
		Teleport(component.SpawnInfo.SpawnPos);
	}

	public void Teleport(float3 newPosition)
	{
		Warp(newPosition);
	}

	public void ExecuteAgent()
	{
		m_AgentImpl.ExecuteAgent();
	}

	public void MonoUpdateAgent(float deltaTime)
	{
		m_AgentImpl.MonoUpdateAgent(deltaTime);
	}

	public float GetRemainingDistance()
	{
		return m_AgentImpl.GetRemainingDistance();
	}

	public float3 GetNextPosition()
	{
		return m_AgentImpl.GetNextPosition();
	}

	public void SetAgentRadius(float radius)
	{
		m_AgentImpl.SetAgentRadius(radius);
	}

	public void ResetAgentRadius()
	{
		m_AgentImpl.ResetAgentRadius();
	}

	public bool MoveToDestination(float3 destination, int status = 0)
	{
		return m_AgentImpl.MoveToDestination(destination, status);
	}

	public bool PauseMovement()
	{
		return m_AgentImpl.PauseMovement();
	}

	public bool ResumeMovement()
	{
		return m_AgentImpl.ResumeMovement();
	}

	public bool StopMovement()
	{
		return m_AgentImpl.StopMovement();
	}

	public bool HasArrived()
	{
		return m_AgentImpl.HasArrived();
	}

	public bool SamplePosition(float3 originPosition, out float3 samplePosition)
	{
		return m_AgentImpl.SamplePosition(originPosition, out samplePosition);
	}

	public float3 GetMovementDirection()
	{
		return m_AgentImpl.GetMovementDirection();
	}

	public bool SetMovementDirection(float3 movementDirection)
	{
		return m_AgentImpl.SetMovementDirection(movementDirection);
	}

	public void ShutDown()
	{
		m_AgentImpl.ShutDown();
	}

	public float3 GetDesiredVelocity()
	{
		return m_AgentImpl.GetDesiredVelocity();
	}

	public float3 GetVelocity()
	{
		return m_AgentImpl.GetVelocity();
	}

	public void SetVelocity(float3 velocity)
	{
	}

	public float GetAcceleration()
	{
		return m_AgentImpl.GetAcceleration();
	}

	public float3 GetDesiredAcceleration()
	{
		return m_AgentImpl.GetDesiredAcceleration();
	}

	public float GetMaxSpeed()
	{
		return m_AgentImpl.GetMaxSpeed();
	}

	public float GetRotationSpeed()
	{
		return m_AgentImpl.GetRotationSpeed();
	}

	public void SetRotationSpeed(float newRotationSpeed)
	{
		m_AgentImpl.SetRotationSpeed(newRotationSpeed);
	}

	public void SetSpeed(float newSpeed)
	{
		m_AgentImpl.SetSpeed(newSpeed);
	}

	public bool IsOrientToMovement()
	{
		return m_AgentImpl.IsOrientToMovement();
	}

	public void SetOrientToMovement(bool enable)
	{
		m_AgentImpl.SetOrientToMovement(enable);
	}

	public bool IsPathFollowing()
	{
		return m_AgentImpl.IsPathFollowing();
	}

	public float GetStoppingDistance()
	{
		return m_AgentImpl.GetStoppingDistance();
	}

	public void SetStoppingDistance(float newValue)
	{
		m_AgentImpl.SetStoppingDistance(newValue);
	}

	public AIGait GetGait()
	{
		return m_AgentImpl.GetGait();
	}

	public bool SetGait(AIGait newGait)
	{
		return m_AgentImpl.SetGait(newGait);
	}

	public float GetSpeedByGait(AIGait gait)
	{
		return m_AgentImpl.GetSpeedByGait(gait);
	}

	public void OnMoveFinish(bool success)
	{
		m_AgentImpl.OnMoveFinish(success);
	}

	public bool Warp(float3 newPosition)
	{
		SetPosition(newPosition);
		OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition = newPosition;
		OwnerEntity.ModifyComponent<TransformPositionComponent, Game>(1);
		return m_AgentImpl.Warp(newPosition);
	}

	public bool WarpHorizontal(float3 newPosition)
	{
		float3 position = GetPosition();
		position.x = newPosition.x;
		position.z = newPosition.z;
		bool result = m_AgentImpl.Warp(newPosition);
		SetPosition(position);
		OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition = position;
		OwnerEntity.ModifyComponent<TransformPositionComponent, Game>(1);
		return result;
	}

	public bool GetPathDistance(float3 from, float3 dest, out float distance, bool sample = true)
	{
		return m_AgentImpl.GetPathDistance(from, dest, out distance, sample);
	}

	public bool IsOnGround()
	{
		return m_AgentImpl.IsOnGround();
	}

	public float2 GetSimulatedInput()
	{
		return m_AgentImpl.GetSimulatedInput();
	}

	public FNavigationAgentSetting GetSetting()
	{
		return m_AgentImpl.GetSetting();
	}

	public bool IsPathPending()
	{
		return m_AgentImpl.IsPathPending();
	}

	public float3 GetStartPos()
	{
		throw new NotImplementedException();
	}

	public float3 GetEndPos()
	{
		throw new NotImplementedException();
	}

	public bool GetIsOnOffMeshLink()
	{
		return NavMeshAgent.isOnOffMeshLink;
	}

	public void CompleteOffMeshLink()
	{
		NavMeshAgent.CompleteOffMeshLink();
		ResumeMonsterCommonBrain();
	}

	public void OnOffMeshLinkStart()
	{
		PauseMonsterCommonBrain();
	}

	public float GetGravity()
	{
		return m_AgentImpl.GetGravity();
	}

	protected void InitKinematicCharacterMotor()
	{
		_ = m_KinematicCharacterMotor != null;
		m_KinematicCharacterMotor = gameObject.GetComponentInChildren<KinematicCharacterMotor>();
		_ = m_KinematicCharacterMotor == null;
	}

	protected void ClearKinematicCharacterMotor()
	{
		if (!(m_KinematicCharacterMotor == null))
		{
			m_KinematicCharacterMotor = null;
		}
	}

	public void EnableController(bool enable)
	{
	}

	private void InitMonsterFormStateData()
	{
	}

	public void SetAgentRotation(quaternion rotation)
	{
		SetRotation(rotation);
	}

	public quaternion GetAgentRotation()
	{
		return GetRotation();
	}

	public void PauseMonsterCommonBrain()
	{
		MonsterCommonBrain.Pause();
	}

	public void ResumeMonsterCommonBrain()
	{
		MonsterCommonBrain.Resume();
	}

	public void SetAgentPosition(float3 pos)
	{
		SetPosition(pos);
	}

	public float3 GetAgentPosition()
	{
		return GetPosition();
	}
}
