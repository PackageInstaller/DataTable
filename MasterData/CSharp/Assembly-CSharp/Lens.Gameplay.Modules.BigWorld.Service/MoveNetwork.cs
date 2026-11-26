using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Gameplay.Modules.BigWorld.Core.Synchronizing;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public class MoveNetwork : BaseNetwork, INetworkUpdate, INetwork
{
	private Vector3 m_lastPos = Vector3.zero;

	private Vector3 m_lastAngle = Vector3.zero;

	private Vector3 m_lastVelocity = Vector3.zero;

	private double m_lastTimestamp;

	private Vector3 m_lastMoveDir = Vector3.zero;

	private Vector2 m_lastMoveAxis = Vector2.zero;

	private bool m_lastIsOnGround;

	private const int TIME_THRESHOLD = 2000;

	private const float POS_THRESHOLD = 0.0009f;

	private const float VEL_THRESHOLD = 0.0004f;

	private const float ROT_THRESHOLD = 1f;

	private const float MOVE_AXIS_THRESHOLD = 0.0001f;

	private BufferLerp m_smoothLerp;

	private bool m_lastIsPredicting;

	private Vector3 m_hitStartPosition;

	internal static bool smoothPredicting = true;

	internal static bool maxDisplacementBlending = true;

	private Vector3 _lastCallbackPos;

	private float _lastCallbackTime;

	public bool isDirty { get; private set; }

	public ulong UUID => m_entity.data.UUID;

	public override void InitNetwork(EntityHandle entityHandle)
	{
		base.InitNetwork(entityHandle);
		if (!m_entity.data.isMainControl)
		{
			m_entity.data.characterControlProperty.EnableMovement(enable: false);
		}
		else
		{
			TryRegisterControlled();
		}
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnOnlineModeChange, OnOnlineModeChange);
	}

	public override void Dispose()
	{
		if (m_smoothLerp != null)
		{
			m_smoothLerp.onMoveParamChanged = null;
			m_smoothLerp.Reset();
			m_smoothLerp = null;
		}
		ServiceProxy.Instance.Get<MoveService>().UnregisterControlled(this);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnOnlineModeChange, OnOnlineModeChange);
		TryRemoveDebugGizmos();
		base.Dispose();
	}

	public void OnUpdate()
	{
		if (!m_entity.data.isMainControl)
		{
			UpdateMove();
		}
	}

	public void ClearPauseData()
	{
	}

	public void ForceSyncMove()
	{
	}

	public void MarkDirty()
	{
		if (m_entity.data.isMainControl)
		{
			isDirty = true;
		}
	}

	private void TryAddDebugGizmos()
	{
	}

	private void TryRemoveDebugGizmos()
	{
	}

	public void OnMoveNtf(MoveItem moveItem)
	{
		Vector3 position = moveItem.info.pos.ToClientPos();
		if (!m_entity.data.isMainControl)
		{
			if (m_smoothLerp == null)
			{
				m_smoothLerp = new BufferLerp();
				m_smoothLerp.onMoveParamChanged = OnMoveParamChanged;
				TryAddDebugGizmos();
			}
			Quaternion rotation = Quaternion.Euler(Converter.ToFloat((int)moveItem.info.pitch, 1f), Converter.ToFloat((int)moveItem.info.angle, 1f), 0f);
			Vector3 velocity = moveItem.info.velocity.ToClientPos();
			Vector3 item = new Vector3(Converter.ToFloat(moveItem.info.dirX), Converter.ToFloat(moveItem.info.dirY), Converter.ToFloat(moveItem.info.dirZ));
			Vector2 item2 = new Vector2(Converter.ToFloat(moveItem.info.axisX), Converter.ToFloat(moveItem.info.axisY));
			m_smoothLerp.Sync(m_entity.transform.GetRawTransform(), in position, in rotation, in velocity, moveItem.info.timestamp, (item, item2, moveItem.info.isGround == 1));
		}
		else if (!(Vector3.SqrMagnitude(position - _lastCallbackPos) < 0.25f) && (!AzurWorld.Instance.IsMulitPlayerOnlineMode || !(TimeManager.globalTime - _lastCallbackTime < 1f)))
		{
			_lastCallbackPos = position;
			_lastCallbackTime = TimeManager.globalTime;
			AzurWorld.playerMgr.myPlayerUnit.TriggerEvent(EPlayerInternalEvent.SyncPlayerMove, VarList.Get() < moveItem.uuid < position < Converter.ToFloat((int)moveItem.info.angle, 1f));
		}
	}

	public bool TryMarkDirty()
	{
		if (isDirty)
		{
			return true;
		}
		if (!m_entity.data.isMainControl)
		{
			return false;
		}
		if (m_entity.data.controlProperty.blockMoveSync)
		{
			return false;
		}
		bool flag = m_entity.data.skillSyncInfo.skillState == ESkillStateType.InSkill;
		if (m_entity.data.controlProperty.background && !flag)
		{
			return false;
		}
		if (!m_entity.data.controlProperty.show && !flag)
		{
			return false;
		}
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode && TimeUtility.NowMillisecond - m_lastTimestamp > 2000.0)
		{
			isDirty = true;
			return true;
		}
		Vector3 zero = Vector3.zero;
		if (m_entity.characterMovement != null)
		{
			bool isGrounded = m_entity.characterMovement.isGrounded;
			zero = m_entity.characterMovement.velocity;
			if (isGrounded != m_lastIsOnGround)
			{
				isDirty = true;
				return true;
			}
			if ((zero - m_lastVelocity).sqrMagnitude > 0.0004f)
			{
				isDirty = true;
				return true;
			}
		}
		Transform rawTransform = m_entity.transform.GetRawTransform();
		Vector3 position = rawTransform.position;
		Vector3 eulerAngles = rawTransform.eulerAngles;
		if ((position - m_lastPos).sqrMagnitude > 0.0009f)
		{
			isDirty = true;
			return true;
		}
		if (Mathf.Abs(eulerAngles.y - m_lastAngle.y) > 1f || Mathf.Abs(eulerAngles.x - m_lastAngle.x) > 1f)
		{
			isDirty = true;
			return true;
		}
		if (m_entity.data.entityType == EEntityType.Hero || m_entity.data.entityType == EEntityType.Mount)
		{
			if ((m_entity.state.globalData.movementDirection - m_lastMoveDir).sqrMagnitude > 0.0001f)
			{
				isDirty = true;
				return true;
			}
			EntityHandle player = m_entity.GetPlayer();
			if (player != null && ((Vector2)player.GetEntity<PlayerEntity>().data.playerMoveAxis - m_lastMoveAxis).sqrMagnitude > 0.0001f)
			{
				isDirty = true;
				return true;
			}
		}
		return isDirty;
	}

	public void FillMoveInfo(MoveInfo info)
	{
		Transform rawTransform = m_entity.transform.GetRawTransform();
		Vector3 position = rawTransform.position;
		Vector3 eulerAngles = rawTransform.eulerAngles;
		bool flag = false;
		Vector3 vector = Vector3.zero;
		if (m_entity.characterMovement != null)
		{
			vector = m_entity.characterMovement.velocity;
			if (vector.sqrMagnitude >= 0.0001f)
			{
				info.velocity = vector.ToServerPos();
			}
			flag = m_entity.characterMovement.isGrounded;
			info.SetIsGround(flag ? 1u : 0u);
		}
		Vector3 lastMoveDir = Vector3.zero;
		Vector2 lastMoveAxis = Vector2.zero;
		if (m_entity.data.entityType == EEntityType.Hero || m_entity.data.entityType == EEntityType.Mount)
		{
			lastMoveDir = m_entity.state.globalData.movementDirection;
			info.SetDirX(Converter.ToInt(lastMoveDir.x));
			info.SetDirY(Converter.ToInt(lastMoveDir.y));
			info.SetDirZ(Converter.ToInt(lastMoveDir.z));
			EntityHandle player = m_entity.GetPlayer();
			if (player != null)
			{
				lastMoveAxis = player.GetEntity<PlayerEntity>().data.playerMoveAxis;
				info.SetAxisX(Converter.ToInt(lastMoveAxis.x));
				info.SetAxisY(Converter.ToInt(lastMoveAxis.y));
			}
		}
		ulong num = (info.timestamp = (ulong)TimeUtility.NowMillisecond);
		info.pos = position.ToServerPos();
		if (eulerAngles.y > 0f)
		{
			info.angle = (uint)Converter.ToInt(eulerAngles.y, 1f);
		}
		if (eulerAngles.x > 0f)
		{
			info.pitch = (uint)Converter.ToInt(eulerAngles.x, 1f);
		}
		int subAreaId = AzurWorld.areaManager.GetSubAreaId();
		if (subAreaId > 0)
		{
			info.areaId = (uint)subAreaId;
		}
		m_lastPos = position;
		m_lastAngle = eulerAngles;
		m_lastVelocity = vector;
		m_lastTimestamp = num;
		m_lastMoveDir = lastMoveDir;
		m_lastMoveAxis = lastMoveAxis;
		m_lastIsOnGround = flag;
		isDirty = false;
	}

	private void UpdateMove()
	{
		if (m_smoothLerp == null)
		{
			return;
		}
		if (m_entity.state != null)
		{
			if (m_entity.state.currentFsmStateType == EFsmStateType.Ride)
			{
				return;
			}
			bool preRemoteEnableMovement = m_entity.data.characterControlProperty.preRemoteEnableMovement;
			if (preRemoteEnableMovement && !m_lastIsPredicting)
			{
				m_hitStartPosition = m_entity.transform.position;
			}
			if (smoothPredicting && m_lastIsPredicting && !preRemoteEnableMovement)
			{
				m_smoothLerp.StartReconciliation(m_entity.transform.position);
			}
			m_lastIsPredicting = preRemoteEnableMovement;
			if (preRemoteEnableMovement)
			{
				if (maxDisplacementBlending)
				{
					m_smoothLerp.UpdatePredict(m_entity, m_hitStartPosition);
				}
				return;
			}
		}
		m_smoothLerp.Update(m_entity);
	}

	private void OnMoveParamChanged(Vector3 moveDir, Vector2 moveAxis, bool isGround)
	{
		if (m_entity.data.entityType == EEntityType.Hero || m_entity.data.entityType == EEntityType.Mount)
		{
			m_entity.handler.refreshPlayerMoveAxis?.Invoke(moveDir, moveAxis);
		}
		if (m_entity.data.entityType == EEntityType.Hero || m_entity.data.entityType == EEntityType.Monster || m_entity.data.entityType == EEntityType.Mount || m_entity.data.entityType == EEntityType.Pet)
		{
			m_entity.data.characterControlProperty.isRealGroundedFromServer = isGround;
		}
	}

	public override void ChangePlayerNetworkState()
	{
		base.ChangePlayerNetworkState();
		ServiceProxy.Instance.Get<MoveService>().UnregisterControlled(this);
		AliveEntity entity = m_entity;
		if (entity != null && entity.data.isMainControl)
		{
			m_smoothLerp?.Reset();
			entity.data.characterControlProperty.EnableMovement(enable: true);
			TryRegisterControlled();
		}
	}

	private void TryRegisterControlled()
	{
		bool flag = false;
		if (AzurWorld.Instance.OnlineMode == SceneMode.SceneModeKiboArenaPve)
		{
			flag = true;
		}
		else if (!AzurWorld.Instance.IsMulitPlayerOnlineMode || AzurWorld.Instance.OnlineMode == SceneMode.SceneModeMultiWorld)
		{
			flag = m_entity.data.entityType == EEntityType.Hero || m_entity.data.entityType == EEntityType.Pet || m_entity.data.entityType == EEntityType.Mount || m_entity.data.entityType == EEntityType.ControllableEntity;
		}
		else if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			flag = true;
		}
		if (flag)
		{
			ServiceProxy.Instance.Get<MoveService>().RegisterControlled(this);
		}
	}

	private void OnOnlineModeChange(EWorldEvent eventType, VarList varList)
	{
		ChangePlayerNetworkState();
	}

	public void ClearRemoteMoveCache()
	{
		if (!m_entity.data.isMainControl)
		{
			m_smoothLerp?.Reset();
		}
	}
}
