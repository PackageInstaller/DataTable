using System;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.Hero;
using Lens.Gameplay.Modules.BigWorld.ItemBehaviour;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ElfItem : ItemEntity
{
	private readonly Vector3 _offset = new Vector3(1.2f, 1f, 0.5f);

	private const float _stopDistanceSqr = 0.04f;

	private const float _maxFollowDistanceSqr = 400f;

	private const float _maxSpeedXZ = 15f;

	private const float _maxSpeedAngle = 180f;

	private const float _maxSpeedY = 25f;

	private const float _rotationSpeed = 10f;

	private const float _maxJumpHoverTime = 0.5f;

	private const float _smoothTimeRadius = 0.25f;

	private const float _smoothTimeAngle = 0.2f;

	private const float _smoothTimeYUp = 0.3f;

	private const float _smoothTimeYDown = 0.3f;

	private float _currentOffsetXSign = 1f;

	private const float _stayRightHysteresis = 90f;

	private const float _stayLeftHysteresis = 30f;

	private const float _skill1CD = 1.1f;

	private const float _skill2DurationTime = 1f;

	private const float _skill3DurationTime = 2.75f;

	private const float _skill4DurationTime = 0.2f;

	private static readonly int _runningHash = Animator.StringToHash("Running");

	private static readonly int _skill1Hash = Animator.StringToHash("Skill1");

	private static readonly int _skill2Hash = Animator.StringToHash("Skill2");

	private static readonly int _skill3Hash = Animator.StringToHash("Skill3");

	private static readonly int _skill4Hash = Animator.StringToHash("EngageB");

	private float _jumpDelay;

	private AliveEntity _owner;

	private float _currentVelocityY;

	private float _currentVelocityRadius;

	private float _currentVelocityAngle;

	private Vector2 _currentVelocityXZ;

	private bool _dead;

	private bool _isJump;

	private bool _hasLockTarget;

	private bool _blockLockSyncUntilClear;

	private float _normalSkillTimer;

	private bool _castingSkill;

	private bool _castingUltraSkill;

	private float _skillTimer;

	private bool _delayBorn;

	private bool _isHide;

	private bool _isPersonal;

	private Vector3 OwnerPosition
	{
		get
		{
			if (_owner == null)
			{
				return Vector3.zero;
			}
			return _owner.data.transform.position;
		}
	}

	private Quaternion OwnerRotation
	{
		get
		{
			if (_owner == null)
			{
				return Quaternion.identity;
			}
			return _owner.data.transform.worldRotation;
		}
	}

	private Quaternion CameraRotation
	{
		get
		{
			if (!(CameraManager.mainCamera != null))
			{
				return Quaternion.identity;
			}
			return CameraManager.mainCamera.transform.rotation;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		if (data.isMainControl)
		{
			handler.boardCastEventHandler.Remove(OnBoaradCastEvent);
			_delayBorn = false;
			_owner = null;
			_isHide = false;
			m_animator = null;
			_dead = false;
			_isJump = false;
			_hasLockTarget = false;
			_blockLockSyncUntilClear = false;
			_castingSkill = false;
			_castingUltraSkill = false;
			_normalSkillTimer = 0f;
			_skillTimer = 0f;
			_isPersonal = false;
			_currentVelocityY = 0f;
			_currentVelocityRadius = 0f;
			_currentVelocityAngle = 0f;
			_currentVelocityXZ = Vector2.zero;
			_jumpDelay = 0f;
			_currentOffsetXSign = 1f;
		}
	}

	public override void OnBorn()
	{
		base.OnBorn();
		if (data.isMainControl && data.owner != null)
		{
			m_animator = model.Get<Animator>();
			_bindHandle.entity.data.SetCorpseTime(1f);
			handler.boardCastEventHandler.Add(OnBoaradCastEvent);
			_normalSkillTimer = 1.1f;
			_owner = data.owner.GetEntity<AliveEntity>();
			if (BattleManager.IsInBattle(data.owner))
			{
				_delayBorn = true;
				SetModelHide(hide: true);
			}
			else
			{
				CastSkill(4);
			}
		}
	}

	protected override void LoadConfig()
	{
		base.LoadConfig();
		if (data.isMainControl && _owner != null)
		{
			int value = ((data.itemConfig.skillList.Count > 0) ? 1 : 0);
			data.behaviourData.SetValue("skillSlot", value);
			data.behaviourData.SetValue("skillCastPos", _bindHandle.entity.transform.position);
		}
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (!m_hasLoadedConfig || !data.isMainControl || _dead || _owner == null || AzurWorld.KiboDuelArenaMgr.IsInKiBoDuel())
		{
			return;
		}
		if (_delayBorn)
		{
			int curSkillSlot = _owner.data.skillSyncInfo.curSkillSlot;
			if (curSkillSlot == -1 || curSkillSlot == 203)
			{
				return;
			}
			_delayBorn = false;
			SetModelHide(hide: false);
			TeleportToFollowPoint();
			CastSkill(4);
		}
		UpdatePersonalState();
		SyncLockTarget();
		UpdateSkills();
		if (!_castingUltraSkill)
		{
			UpdateMovement();
			UpdateAnimation();
		}
	}

	public override void StartDie(CommonSummonAgent.ESummonDieType summonDieType)
	{
		base.StartDie(summonDieType);
		if (data.isMainControl && _owner != null)
		{
			_dead = true;
			if (!_isHide)
			{
				MediaPackUtility.MediaPackPlay("11_107001_109", _bindHandle, 2f);
			}
			SetModelHide(hide: true);
		}
	}

	private void UpdateSkills()
	{
		_normalSkillTimer += deltaTime;
		if (_castingSkill || _castingUltraSkill)
		{
			_skillTimer -= deltaTime;
			if (_skillTimer <= 0f)
			{
				_castingSkill = false;
				if (_castingUltraSkill)
				{
					TeleportToFollowPoint();
					CastSkill(4);
				}
				_castingUltraSkill = false;
			}
		}
		else if (_normalSkillTimer >= 1.1f)
		{
			_normalSkillTimer = 0f;
			CastSkill(1);
		}
	}

	private void UpdatePersonalState()
	{
		if (_owner == null || !_owner.IsValid())
		{
			return;
		}
		if (_isPersonal)
		{
			if (!(_owner.state?.currentState is PersonalState) && _owner.data.controlProperty.show)
			{
				_isPersonal = false;
				SetModelHide(hide: false);
				CastSkill(4);
			}
		}
		else if (_owner.state?.currentState is PersonalState || !_owner.data.controlProperty.show)
		{
			_isPersonal = true;
			SetModelHide(hide: true);
			Vector3 pos = data.transform.position - _owner.data.transform.position;
			MediaPackUtility.MediaPackPlay("11_107001_109", _owner.BindHandle, 2f, EEffectBindType.World, "", pos);
		}
	}

	private void SyncLockTarget()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (!_isPersonal && controllingEntity != null && controllingEntity.entity.data.lockTarget != null)
		{
			if (!_hasLockTarget)
			{
				if (controllingEntity.GetData<AliveData>().skillSyncInfo.curSkillSlot == 209)
				{
					_blockLockSyncUntilClear = true;
				}
				else if (!IsSkillNotRefreshTarget() && _blockLockSyncUntilClear)
				{
					_blockLockSyncUntilClear = false;
				}
			}
			if (!_blockLockSyncUntilClear)
			{
				if (_bindHandle.entity.data.lockTarget != controllingEntity.entity.data.lockTarget)
				{
					_bindHandle.entity.data.SetLockTarget(controllingEntity.entity.data.lockTarget);
				}
				_hasLockTarget = true;
			}
		}
		else
		{
			_hasLockTarget = false;
			_blockLockSyncUntilClear = false;
		}
	}

	private void UpdateMovement()
	{
		if (deltaTime <= 0f)
		{
			return;
		}
		Vector3 ownerPosition = OwnerPosition;
		Vector3 position = data.transform.position;
		Quaternion cameraRotation = CameraRotation;
		Vector2 vector = new Vector2(position.x - ownerPosition.x, position.z - ownerPosition.z);
		if (vector.sqrMagnitude > 0.25f)
		{
			Vector3 vector2 = cameraRotation * new Vector3(Mathf.Abs(_offset.x), 0f, _offset.z);
			Vector3 vector3 = cameraRotation * new Vector3(0f - Mathf.Abs(_offset.x), 0f, _offset.z);
			float target = Mathf.Atan2(vector2.z, vector2.x) * 57.29578f;
			float target2 = Mathf.Atan2(vector3.z, vector3.x) * 57.29578f;
			float current = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
			float num = Mathf.Abs(Mathf.DeltaAngle(current, target));
			float num2 = Mathf.Abs(Mathf.DeltaAngle(current, target2));
			if (_currentOffsetXSign > 0f)
			{
				if (num2 < num - 90f)
				{
					_currentOffsetXSign = -1f;
				}
			}
			else if (num < num2 - 30f)
			{
				_currentOffsetXSign = 1f;
			}
		}
		if (!_isJump)
		{
			if (IsOwnerJumping())
			{
				_jumpDelay = 0f;
				_isJump = true;
			}
		}
		else
		{
			_jumpDelay += deltaTime;
			if (!IsOwnerJumping())
			{
				_jumpDelay = 0f;
				_isJump = false;
			}
		}
		Vector3 targetFollowPosition = GetTargetFollowPosition(ownerPosition, cameraRotation);
		float num3 = Vector3.SqrMagnitude(targetFollowPosition - position);
		Quaternion b = OwnerRotation;
		if (num3 <= 0.04f)
		{
			_currentVelocityXZ = Vector2.zero;
			_currentVelocityY = 0f;
			_currentVelocityRadius = 0f;
			_currentVelocityAngle = 0f;
		}
		else if (num3 >= 400f)
		{
			_bindHandle.GetEntity<AliveEntity>()?.SetPosition(targetFollowPosition);
		}
		else
		{
			Vector2 vector4 = new Vector2(targetFollowPosition.x - ownerPosition.x, targetFollowPosition.z - ownerPosition.z);
			float magnitude = vector.magnitude;
			float magnitude2 = vector4.magnitude;
			float current2 = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
			float target3 = Mathf.Atan2(vector4.y, vector4.x) * 57.29578f;
			float num4 = Mathf.SmoothDamp(magnitude, magnitude2, ref _currentVelocityRadius, 0.25f, 15f, deltaTime);
			float f = Mathf.SmoothDampAngle(current2, target3, ref _currentVelocityAngle, 0.2f, 180f, deltaTime) * (MathF.PI / 180f);
			float num5 = ownerPosition.x + Mathf.Cos(f) * num4;
			float num6 = ownerPosition.z + Mathf.Sin(f) * num4;
			if (_isJump && _jumpDelay < 0.5f)
			{
				targetFollowPosition.y = position.y;
			}
			float smoothTime = ((targetFollowPosition.y > position.y) ? 0.3f : 0.3f);
			float y = Mathf.SmoothDamp(position.y, targetFollowPosition.y, ref _currentVelocityY, smoothTime, 25f, deltaTime);
			Vector3 pos = new Vector3(num5, y, num6);
			_bindHandle.GetEntity<AliveEntity>()?.SetPosition(pos);
			if (deltaTime > 0.0001f)
			{
				_currentVelocityXZ = new Vector2((num5 - position.x) / deltaTime, (num6 - position.z) / deltaTime);
			}
			Vector3 forward = new Vector3(num5 - position.x, 0f, num6 - position.z);
			if (forward.sqrMagnitude > 0.0001f)
			{
				b = Quaternion.LookRotation(forward);
			}
		}
		if (_hasLockTarget)
		{
			RelativeTransform relativeTransform = _bindHandle.entity.data.lockTarget?.entity?.transform;
			if (relativeTransform != null)
			{
				Vector3 forward2 = relativeTransform.position - position;
				forward2.y = 0f;
				if (forward2.sqrMagnitude > 0.0001f)
				{
					b = Quaternion.LookRotation(forward2);
				}
			}
			else
			{
				_hasLockTarget = false;
			}
		}
		if (Quaternion.Angle(transform.rotation, b) > 0.1f)
		{
			Quaternion rotation = Quaternion.Slerp(transform.rotation, b, 10f * deltaTime);
			_bindHandle.GetEntity<AliveEntity>()?.SetRotation(rotation);
		}
	}

	private void UpdateAnimation()
	{
		if (m_animator != null)
		{
			bool flag = m_animator.GetBool(_runningHash);
			bool flag2 = _currentVelocityXZ.magnitude > 0.1f && !_hasLockTarget;
			if (flag && !flag2)
			{
				m_animator.SetBool(_runningHash, value: false);
			}
			else if (!flag & flag2)
			{
				m_animator.SetBool(_runningHash, value: true);
			}
		}
	}

	private void OnBoaradCastEvent(EBoardCastEventType boardCastEventType, int value)
	{
		if (boardCastEventType == EBoardCastEventType.PetSkillFire)
		{
			if (value == 2 && !_castingUltraSkill)
			{
				CastSkill(2);
			}
			if (value == 3)
			{
				CastSkill(3);
			}
		}
	}

	private Vector3 GetTargetFollowPosition(Vector3 ownerPos, Quaternion cameraRot)
	{
		float x = _currentOffsetXSign * Mathf.Abs(_offset.x);
		Vector3 vector = new Vector3(x, _offset.y, _offset.z);
		bool flag;
		if (AzurWorld.playerMgr.myPlayerData.isMountMainControl)
		{
			ControlProperty.EMoveType? eMoveType = (EntityManager.ControllingEntity?.GetEntity<MountEntity>())?.data.controlProperty.currentMoveType;
			if (eMoveType.HasValue)
			{
				ControlProperty.EMoveType valueOrDefault = eMoveType.GetValueOrDefault();
				if ((uint)(valueOrDefault - 5) <= 1u)
				{
					flag = true;
					goto IL_009c;
				}
			}
			flag = false;
			goto IL_009c;
		}
		goto IL_00ba;
		IL_00ba:
		return ownerPos + cameraRot * vector;
		IL_009c:
		if (flag)
		{
			vector.y = -0.5f;
		}
		else
		{
			vector.y = 0.3f;
		}
		goto IL_00ba;
	}

	private void TeleportToFollowPoint()
	{
		Vector3 targetFollowPosition = GetTargetFollowPosition(OwnerPosition, CameraRotation);
		_bindHandle.GetEntity<AliveEntity>()?.SetPosition(targetFollowPosition);
		_currentVelocityXZ = Vector2.zero;
		_currentVelocityY = 0f;
		_currentVelocityRadius = 0f;
		_currentVelocityAngle = 0f;
	}

	private bool IsOwnerJumping()
	{
		if (_owner?.state == null)
		{
			return false;
		}
		IFsmState currentState = _owner.state.currentState;
		return currentState is JumpLoop || currentState is CurveJumpState || currentState is CurveDoubleJumpState || currentState is CurveStandJumpState || currentState is FastJumpState;
	}

	private void CastSkill(int skillSlot)
	{
		if (!_hasLockTarget && skillSlot != 4)
		{
			return;
		}
		if (m_animator != null)
		{
			switch (skillSlot)
			{
			case 1:
				m_animator.CrossFade(_skill1Hash, 0.1f, 0, 0f);
				break;
			case 2:
				m_animator.CrossFade(_skill2Hash, 0.1f, 0);
				_castingSkill = true;
				_skillTimer = 1f;
				break;
			case 3:
				m_animator.CrossFade(_skill3Hash, 0.1f, 0);
				_castingUltraSkill = true;
				_skillTimer = 2.75f;
				break;
			case 4:
				m_animator.CrossFade(_skill4Hash, 0.1f, 0);
				_castingSkill = true;
				_skillTimer = 0.2f;
				break;
			default:
				m_animator.CrossFade(_skill1Hash, 0.1f, 0, 0f);
				break;
			}
		}
		data.behaviourData.SetValue("skillSlot", skillSlot);
		ItemBehaviourUtil.CastSkill(this);
	}

	private void SetModelHide(bool hide)
	{
		if (_isHide != hide)
		{
			_isHide = hide;
			_bindHandle.GetEntity<AliveEntity>().SetObjActive(!hide, EntityVisibleData.EEntityVisibleSourceType.BattlePerformance);
		}
	}

	private bool IsSkillNotRefreshTarget()
	{
		int curSkillSlot = EntityManager.ControllingEntity.GetData<AliveData>().skillSyncInfo.curSkillSlot;
		if (curSkillSlot != 101 && curSkillSlot != 102)
		{
			return curSkillSlot == -1;
		}
		return true;
	}
}
