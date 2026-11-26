using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class AirWallRepatriateComponent : AzurUnitComponent
{
	private const int DEFAULT_STORY_ID = 111001;

	private const float DEFAULT_CHECK_DISTANCE = 2f;

	private const float DEFAULT_RETURN_DISTANCE = 5f;

	private const float DEFAULT_COUNTDOWN_TIME = 5f;

	private const float TARGET_FAR_SQR_THRESHOLD = 1f;

	private const float TRANSFER_TIME = 3f;

	private const float GROUND_RAY_HEIGHT = 4f;

	private const float EPS = 0.001f;

	private int m_StoryId = 111001;

	private float m_ReturnDistance = 5f;

	private float m_CountdownTime = 5f;

	private bool m_IsRepatriating;

	private bool m_IsTransferring;

	private Vector3 m_TargetPos;

	private Vector3 m_MoveDirection;

	private float m_CurrentCountdown;

	private int m_RepatriateEntityId;

	internal float m_CheckDistance { get; private set; } = 2f;

	internal CollisionAirWall m_WorldUnit { get; private set; }

	protected override void OnCreate()
	{
		m_WorldUnit = m_Target as CollisionAirWall;
		if (m_WorldUnit == null)
		{
			Debug.LogError("AirWallRepatriateComponent: m_WorldUnit is null");
			return;
		}
		InitParams();
		AzurWorld.AirWallRepatriateMgr?.Register(this);
	}

	protected override void OnDispose()
	{
		AzurWorld.AirWallRepatriateMgr?.Unregister(this);
		m_WorldUnit = null;
		StopRepatriate();
	}

	private void InitParams()
	{
		if (m_WorldUnit == null)
		{
			return;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_WorldUnit.SpawnerId);
		if (!(data == null))
		{
			string expandParam = data.GetExpandParam("storyId");
			if (!string.IsNullOrEmpty(expandParam) && int.TryParse(expandParam, out var result))
			{
				m_StoryId = result;
			}
			string expandParam2 = data.GetExpandParam("checkDistance");
			if (!string.IsNullOrEmpty(expandParam2) && float.TryParse(expandParam2, out var result2))
			{
				m_CheckDistance = result2;
			}
			string expandParam3 = data.GetExpandParam("returnDistance");
			if (!string.IsNullOrEmpty(expandParam3) && float.TryParse(expandParam3, out var result3))
			{
				m_ReturnDistance = result3;
			}
			string expandParam4 = data.GetExpandParam("countdownTime");
			if (!string.IsNullOrEmpty(expandParam4) && float.TryParse(expandParam4, out var result4))
			{
				m_CountdownTime = result4;
			}
			if (m_ReturnDistance < m_CheckDistance + 0.5f)
			{
				m_ReturnDistance = m_CheckDistance + 0.5f;
			}
		}
	}

	internal bool StartRepatriate(Vector3 collisionNormal, Vector3 hitPoint)
	{
		if (m_WorldUnit == null)
		{
			return false;
		}
		if (!(EntityManager.ControllingEntity?.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		if (aliveEntity.characterMovement == null)
		{
			return false;
		}
		if (!IsAliveEntity(aliveEntity))
		{
			return false;
		}
		m_RepatriateEntityId = aliveEntity.data.entityId;
		m_MoveDirection = collisionNormal;
		m_TargetPos = hitPoint + m_MoveDirection * m_ReturnDistance;
		m_TargetPos.y = aliveEntity.transform.position.y;
		AirWallRepatriateArgs airWallRepatriateArgs = ClassManager.Get<AirWallRepatriateArgs>();
		airWallRepatriateArgs.targetDir = collisionNormal;
		airWallRepatriateArgs.duration = m_CountdownTime;
		airWallRepatriateArgs.callback = null;
		airWallRepatriateArgs.failCallback = null;
		aliveEntity.Transmit(ETransmitType.AirWallRepatriate, airWallRepatriateArgs);
		ClassManager.Free(airWallRepatriateArgs);
		m_IsRepatriating = true;
		m_CurrentCountdown = m_CountdownTime;
		SetInput(isActive: false);
		AzurWorld.StoryMgr.PlayStory(m_StoryId);
		return true;
	}

	internal void UpdateRepatriate(float deltaTime)
	{
		AliveEntity repatriateEntity = GetRepatriateEntity();
		if (repatriateEntity != null && !IsAliveEntity(repatriateEntity))
		{
			StopRepatriate();
			return;
		}
		m_CurrentCountdown -= deltaTime;
		if (repatriateEntity != null && repatriateEntity.transform != null)
		{
			Vector3 position = repatriateEntity.transform.position;
			if (Vector3.Dot(m_TargetPos - position, m_MoveDirection) <= 0f || (m_IsTransferring && !FarFromTargetPos(position)))
			{
				StopRepatriate();
				return;
			}
		}
		if (!(m_CurrentCountdown > 0f))
		{
			if (m_IsTransferring)
			{
				StopRepatriate();
			}
			else if (repatriateEntity != null && repatriateEntity.transform != null && FarFromTargetPos(repatriateEntity.transform.position))
			{
				TryBlackTransfer();
			}
			else
			{
				StopRepatriate();
			}
		}
	}

	private void TryBlackTransfer()
	{
		AliveEntity repatriateEntity = GetRepatriateEntity();
		if (!IsAliveEntity(repatriateEntity))
		{
			StopRepatriate();
			return;
		}
		Vector3 origin = m_TargetPos + Vector3.up * 4f;
		Vector3 vector = m_TargetPos;
		int layerMask = 4609;
		if (Physics.Raycast(origin, Vector3.down, out var hitInfo, 8f, layerMask))
		{
			vector = hitInfo.point;
		}
		if ((repatriateEntity == null || repatriateEntity.transform == null || !Physics.CheckSphere(repatriateEntity.transform.position, m_CheckDistance, 1024)) && Physics.CheckSphere(vector, 0.1f, 1024))
		{
			StopRepatriate();
			return;
		}
		Vector3 rot = ((m_MoveDirection.sqrMagnitude > 0.001f) ? Quaternion.LookRotation(m_MoveDirection).eulerAngles : Vector3.zero);
		m_IsTransferring = true;
		m_CurrentCountdown = 3f;
		AzurWorld.proxyCenter.ClientTransferPlayer(vector, rot, ETranslateLoadingType.UIBlack);
	}

	internal void StopRepatriate()
	{
		if (m_IsRepatriating)
		{
			GetRepatriateEntity()?.Transmit(ETransmitType.StopAirWallRepatriate, null);
			m_RepatriateEntityId = 0;
			m_IsRepatriating = false;
			m_IsTransferring = false;
			m_CurrentCountdown = 0f;
			SetInput(isActive: true);
			AzurWorld.AirWallRepatriateMgr?.OnRepatriateFinished(this);
		}
	}

	private AliveEntity GetRepatriateEntity()
	{
		if (m_RepatriateEntityId == 0)
		{
			return null;
		}
		EntityHandle entity = EntityManager.GetEntity(m_RepatriateEntityId);
		if (entity == null || !entity.IsValid())
		{
			return null;
		}
		return entity.GetEntity<AliveEntity>();
	}

	private static bool IsAliveEntity(AliveEntity entity)
	{
		if (entity != null && entity.isAlive)
		{
			return entity.data.aliveProperty.hp > 0f;
		}
		return false;
	}

	private bool FarFromTargetPos(Vector3 curPos)
	{
		return (m_TargetPos - curPos).sqrMagnitude > 1f;
	}

	private void SetInput(bool isActive)
	{
		if (!isActive)
		{
			InputManager.OnUITriggerAxis(InputManager.EInputAxisType.EMainMoveMent, Vector2.zero);
			PlayerEntity entity = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
			if (entity != null && entity.IsValid())
			{
				entity.Transmit(ETransmitType.ResetMountAutoMove, null);
			}
		}
		InputManager.ForbidInput(!isActive, InputManager.EForbidInputReason.AirWall);
		JoystickManager.IsBanJoystick(!isActive);
	}
}
