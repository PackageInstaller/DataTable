using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using Entitas;
using UnityEngine;
using cfg.GamePlay;
using cfg.common;

namespace CustomGamePlay;

public class PlayerAimAssistSystem_V2 : ExecuteSystemBase<Game>, IMonoUpdateSystem, ISystem, IInitializeSystem
{
	public class RaycastHitDistanceComparer : IComparer<RaycastHit>
	{
		public int Compare(RaycastHit hit1, RaycastHit hit2)
		{
			if (hit1.collider == null)
			{
				if (hit2.collider == null)
				{
					return 0;
				}
				return 1;
			}
			if (hit2.collider == null)
			{
				return -1;
			}
			if (hit1.distance < hit2.distance)
			{
				return -1;
			}
			if (hit1.distance > hit2.distance)
			{
				return 1;
			}
			return 0;
		}
	}

	private int _aimAssistLayer;

	private int _traceFlag1st;

	private int _traceFlag2nd;

	private int _traceFlagCheckCapsule;

	private int _aimAssistLayerMask1st;

	private int _aimAssistLayerMask2nd;

	private int _aimAssistLayerMaskCheckCapsule;

	private float ReachTargetAngle = 0.2f;

	private float cacheLosingTime;

	private float cacheInCapsuleAngle;

	private Dictionary<uint, AimHelperConfig> AimHelperConfigs = new Dictionary<uint, AimHelperConfig>();

	private AimHelperConfig _curAimHelperConfig;

	private PlayerAimAssistDataComponent _aimAssistDataComp;

	private Entity _role;

	private ETeam _eTeam;

	private uint _currentWeaponId;

	private FireMode _currentFireMode;

	private EWeaponMainStateType _currentWeaponBaseStateType;

	private EWeaponUpperAdditiveStateType _currentWeaponAdditiveStateType;

	private const int maxCheckCount = 10;

	private RaycastHit[] _hitResults = new RaycastHit[10];

	private RaycastHit[] _checkCapsuleHitResults = new RaycastHit[10];

	private float[] _anglesListAimAssistBoxes = new float[10];

	private int[] _indexListAimAssistBoxes = new int[10];

	private int _countAimAssistBoxes;

	private float _monoElapsedTime;

	private float _lerpSpeed1 = 10f;

	private float _lerpSpeed2 = 15f;

	private float _slerpSpeed = 10f;

	private float waitingForDelayDeactiveStartTime;

	private bool waitingForDelayDeactive;

	public PlayerAimAssistSystem_V2()
		: base((IMatcher)Matcher.AllOfTags(1002))
	{
	}

	public void Initialize()
	{
		_monoElapsedTime = 0f;
		_traceFlag1st = PhysicsLayerDefine.GetAimAssistCheckFlag_1st_V2();
		_traceFlag2nd = PhysicsLayerDefine.GetAimAssistCheckFlag_2nd(_eTeam);
		_traceFlagCheckCapsule = PhysicsLayerDefine.GetCapsuleAimAssistCheckFlag_1st_V3();
		_aimAssistLayerMask1st = UnityLayersUtil.GetLayerMask(_traceFlag1st);
		_aimAssistLayerMask2nd = UnityLayersUtil.GetLayerMask(_traceFlag2nd);
		_aimAssistLayerMaskCheckCapsule = UnityLayersUtil.GetLayerMask(_traceFlagCheckCapsule);
		InitializeAimAssistDataFromDefaultConfig();
	}

	private void InitializeAimAssistDataFromDefaultConfig()
	{
		AimAssistConfig aimAssistConfig = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAimAssistConfig.Get(0);
		_lerpSpeed1 = aimAssistConfig.LerpSpeed1;
		_lerpSpeed2 = aimAssistConfig.LerpSpeed2;
		_slerpSpeed = aimAssistConfig.SlerpSpeed;
	}

	public void InitializeAimHelperConfig(uint curwepaonID, BaseFireLogicConfigData fireLogicConfigData)
	{
		if (AimHelperConfigs.TryGetValue(curwepaonID, out var value))
		{
			_curAimHelperConfig = value;
		}
		else if (fireLogicConfigData is WeaponFireLogicInstantConfigData { AimHelperConfig: var aimHelperConfig } && !string.IsNullOrEmpty(aimHelperConfig))
		{
			AimHelperConfig aimHelperConfig2 = AssetFacade4Battle.LoadAsset<AimHelperConfig>(aimHelperConfig);
			if (aimHelperConfig2 != null)
			{
				_curAimHelperConfig = aimHelperConfig2;
				AimHelperConfigs.Add(curwepaonID, aimHelperConfig2);
			}
		}
	}

	public void MonoUpdate(float deltaTime)
	{
		_monoElapsedTime += deltaTime;
		World world = GetWorld();
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		TickFirstAimCDTime(deltaTime);
		foreach (Entity entity in entities)
		{
			if (!entity.IsLocalRoleEntity())
			{
				continue;
			}
			uint currentWeaponEntityId = entity.GetComponent<PlayerCurrentWeaponComponent, Game>().CurrentWeaponEntityId;
			Entity entity2 = world.GetEntity(currentWeaponEntityId);
			if (entity2 == null)
			{
				break;
			}
			uint weaponId = entity2.GetComponent<WeaponTagComponent, Game>().WeaponId;
			FireMode currentFireMode = entity2.GetComponent<WeaponFireStateComponent, Game>().m_CurrentFireMode;
			if (weaponId != _currentWeaponId)
			{
				BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, weaponId, currentFireMode);
				InitializeAimHelperConfig(weaponId, weaponFireLogicValue);
				if (_curAimHelperConfig == null)
				{
					return;
				}
				_currentWeaponId = weaponId;
				_currentFireMode = currentFireMode;
			}
			_currentWeaponBaseStateType = PawnUtil.GetCurrentPlayerWeaponBaseStateType(world);
			_currentWeaponAdditiveStateType = PawnUtil.GetCurrentPlayerWeaponAdditiveStateType(world);
			_aimAssistDataComp = entity.GetComponent<PlayerAimAssistDataComponent>();
			_role = entity;
			ETeam teamGroupId = (ETeam)TeamUtils.GetTeamGroupId(GetWorld(), _role);
			if (_eTeam != teamGroupId)
			{
				_eTeam = teamGroupId;
				_traceFlag2nd = PhysicsLayerDefine.GetAimAssistCheckFlag_2nd(teamGroupId);
				_aimAssistLayerMask2nd = UnityLayersUtil.GetLayerMask(_traceFlag2nd);
			}
			break;
		}
		if (_role == null || _aimAssistDataComp == null)
		{
			return;
		}
		if (!world.GetSingletonComponent<AimHelperDataComponent>().GetAimAssistActiveFinal())
		{
			_aimAssistDataComp.bIsActiveAimAssist = false;
			return;
		}
		if (!TickCheckCanActive_V2())
		{
			_aimAssistDataComp.bIsActiveAimAssist = false;
			return;
		}
		TickIgnoreAimTime(deltaTime);
		TickAfterEscapeDontLockResidueTime(deltaTime);
		_aimAssistDataComp.bIsActiveAimAssist = TickCheckAimAssistBox();
		if (TickCheckInterruptTerminal(deltaTime))
		{
			_aimAssistDataComp.bIsActiveAimAssist = false;
		}
		else if (_aimAssistDataComp.bIsActiveAimAssist)
		{
			TickSwitchAimStateLogic(deltaTime);
			TickCalcDeltaRotation_v3(deltaTime);
			TickLockResidueTime(deltaTime);
		}
	}

	private bool TickCheckAimAssistBox()
	{
		_aimAssistDataComp.bLastFoundPotentialLockTarget = _aimAssistDataComp.bFoundPotentialLockTarget;
		_aimAssistDataComp.LastCheckPotentialLockTargetMonoTime = _aimAssistDataComp.CheckPotentialTargetMonoTime;
		float3 worldCameraForward = CameraUtil.GetWorldCameraForward(GetWorld());
		float3 worldCameraPosition = CameraUtil.GetWorldCameraPosition(GetWorld());
		Vector3 vector = worldCameraPosition.ToVector3();
		Vector3 direction = worldCameraForward.ToVector3();
		float maxWorkDistance = _curAimHelperConfig.MaxWorkDistance;
		bool flag = false;
		AimHelperDataComponent singletonComponent = GetWorld().GetSingletonComponent<AimHelperDataComponent>();
		EPvpAimHelperTargetStrategyType ePvpAimHelperTargetStrategyType = ((!GameModeUtils.IsPVPMode(LevelUtils.GetGameMode(GetWorld()))) ? EPvpAimHelperTargetStrategyType.Distance : singletonComponent.GetPvpAimAssistTargetStrategyTypeFinal());
		List<FAimAssistTargetContext> targetEntityList = _aimAssistDataComp.TargetEntityList;
		targetEntityList.Clear();
		int num = Physics.RaycastNonAlloc(vector, direction, _hitResults, maxWorkDistance, _aimAssistLayerMask1st);
		int num2 = Physics.RaycastNonAlloc(vector, direction, _checkCapsuleHitResults, maxWorkDistance, _aimAssistLayerMaskCheckCapsule);
		for (int i = num; i < 10; i++)
		{
			_hitResults[i] = default;
		}
		Array.Sort(_hitResults, new RaycastHitDistanceComparer());
		_countAimAssistBoxes = 0;
		_aimAssistDataComp.bFoundPotentialLockTarget = false;
		for (int j = 0; j < num && !(_hitResults[j].collider == null) && !(_hitResults[j].collider.gameObject == null); j++)
		{
			ColliderActorBinder colliderActorBinder = null;
			Entity entity = null;
			colliderActorBinder = _hitResults[j].collider.GetComponent<ColliderActorBinder>();
			if (colliderActorBinder != null)
			{
				entity = colliderActorBinder.OwnerEntityActor?.OwnerEntity;
				if ((entity != null && !PawnUtil.IsAlive(entity)) || (entity != null && entity.HasTag(1018)))
				{
					continue;
				}
			}
			if (!singletonComponent.AssistAimNonPlayer_Internal && ((entity != null && !PawnUtil.IsEntityRole(entity.ID)) || !TeamUtils.IsHostile(GetWorld(), entity, _role)))
			{
				continue;
			}
			bool flag2 = false;
			if (_aimAssistDataComp.bIsInterrupted && _hitResults[j].collider == _aimAssistDataComp.LastAimAssistBox)
			{
				flag2 = true;
			}
			if (_aimAssistDataComp.LastAimAssistBox != null && _hitResults[j].collider != _aimAssistDataComp.LastAimAssistBox && _aimAssistDataComp.LockResidueTime > 0f)
			{
				flag2 = true;
			}
			float3 float5 = default;
			colliderActorBinder = _hitResults[j].collider.GetComponent<ColliderActorBinder>();
			if (!(colliderActorBinder != null))
			{
				continue;
			}
			entity = colliderActorBinder.OwnerEntityActor?.OwnerEntity;
			if (entity != null)
			{
				float5 = GetCenter(entity);
			}
			if (entity == null || (_aimAssistDataComp.IgnorebackAimTargetTime > 0f && CheckIsIgnoreBackAim(float5)) || Physics.Linecast(vector, float5.ToVector3(), _aimAssistLayerMask2nd))
			{
				continue;
			}
			float3 float6 = float5 - worldCameraPosition;
			if (!(math.dot(worldCameraForward, float6) < 0f) && CheckAngleLimit(worldCameraForward.ToVector3(), float6.ToVector3()))
			{
				if (flag2)
				{
					_aimAssistDataComp.bFoundPotentialLockTarget = true;
					continue;
				}
				float3 worldCameraForward2 = CameraUtil.GetWorldCameraForward(GetWorld());
				float num3 = (float)math.AngleBetween(float6, worldCameraForward2);
				_anglesListAimAssistBoxes[_countAimAssistBoxes] = num3;
				_indexListAimAssistBoxes[_countAimAssistBoxes] = j;
				_countAimAssistBoxes++;
				targetEntityList.Add(new FAimAssistTargetContext(entity.ID, num3, j));
			}
		}
		bool bIsHitSceneCapsuleCollider = _aimAssistDataComp.bIsHitSceneCapsuleCollider;
		bool flag3 = _aimAssistDataComp.bIsHitSceneCapsuleCollider;
		if (_countAimAssistBoxes > 0)
		{
			int num4 = 0;
			if (ePvpAimHelperTargetStrategyType == EPvpAimHelperTargetStrategyType.PrioritizePlayer)
			{
				targetEntityList.Sort(PrioritizePlayerAndDistanceCompareFunc);
				num4 = targetEntityList.get_Item(0).IndexInHitResults;
			}
			else
			{
				float num5 = float.MaxValue;
				for (int k = 0; k < _countAimAssistBoxes; k++)
				{
					if (_anglesListAimAssistBoxes[k] < num5)
					{
						num5 = _anglesListAimAssistBoxes[k];
						num4 = _indexListAimAssistBoxes[k];
					}
				}
			}
			flag = true;
			_aimAssistDataComp.bFoundValidLockTarget = true;
			_aimAssistDataComp.bFoundPotentialLockTarget = true;
			_aimAssistDataComp.bIsHitAimAssistBox = true;
			_aimAssistDataComp.CurrentAimAssistBox = _hitResults[num4].collider;
			ColliderActorBinder component = _aimAssistDataComp.CurrentAimAssistBox.GetComponent<ColliderActorBinder>();
			if (component != null)
			{
				_aimAssistDataComp.CurrentTargetEntity = component.OwnerEntityActor.OwnerEntity;
			}
			_aimAssistDataComp.bIsHitSceneCapsuleCollider = false;
			Collider sceneCapsuleCollider = GetSceneCapsuleCollider(_aimAssistDataComp.CurrentTargetEntity);
			for (int l = 0; l < num2; l++)
			{
				if (_checkCapsuleHitResults[l].collider == sceneCapsuleCollider)
				{
					_aimAssistDataComp.bIsHitSceneCapsuleCollider = true;
					flag3 = true;
					break;
				}
			}
			_aimAssistDataComp.LockResidueTime = _curAimHelperConfig.LockTargetTime;
		}
		else
		{
			flag3 = false;
		}
		if (bIsHitSceneCapsuleCollider && !flag3)
		{
			SetLeaveCapsuleTime();
		}
		if (!flag)
		{
			_aimAssistDataComp.bFoundValidLockTarget = false;
			_aimAssistDataComp.bIsHitAimAssistBox = false;
			_aimAssistDataComp.CurrentAimAssistBox = null;
			_aimAssistDataComp.CurrentTargetEntity = null;
			_aimAssistDataComp.bIsHitSceneCapsuleCollider = false;
		}
		_aimAssistDataComp.CheckPotentialTargetMonoTime = _monoElapsedTime;
		return _aimAssistDataComp.bFoundValidLockTarget;
	}

	private bool CheckAngleLimit(Vector3 vectorA, Vector3 vectorB)
	{
		if (_curAimHelperConfig == null)
		{
			return true;
		}
		return Mathf.Acos(Mathf.Clamp(Vector3.Dot(vectorA.normalized, vectorB.normalized), -1f, 1f)) * 57.29578f <= _curAimHelperConfig.LockAngleLimit;
	}

	private bool CheckIsIgnoreBackAim(float3 targetPos)
	{
		Vector2 lhs = _aimAssistDataComp.CurrentAngleForward.ToVector2();
		Entity cameraEntity = CameraUtil.GetCameraEntity(GetWorld());
		if (cameraEntity != null && cameraEntity.GetEntityActor<CameraEntityActor4Client>()?.Camera != null)
		{
			Camera camera = cameraEntity.GetEntityActor<CameraEntityActor4Client>()?.Camera;
			if ((object)camera != null)
			{
				Vector3 vector = camera.WorldToScreenPoint(targetPos.ToVector3());
				Vector3 vector2 = new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f);
				Vector2 rhs = new Vector2(vector.x - vector2.x, vector.y - vector2.y);
				if (Vector2.Dot(lhs, rhs) < 0f)
				{
					return true;
				}
			}
		}
		return false;
	}

	private int PrioritizePlayerAndDistanceCompareFunc(FAimAssistTargetContext a, FAimAssistTargetContext b)
	{
		World world = GetWorld();
		bool flag = a.GetEntity(world) != null && PawnUtil.IsEntityRole(a.EntityId);
		bool flag2 = b.GetEntity(world) != null && PawnUtil.IsEntityRole(b.EntityId);
		if (flag ^ flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		return a.Angle.CompareTo(b.Angle);
	}

	private bool TickCheckCanActive_V1()
	{
		bool flag = false;
		bool flag2 = _currentWeaponBaseStateType == EWeaponMainStateType.WS_Fire;
		bool flag3 = _currentWeaponAdditiveStateType == EWeaponUpperAdditiveStateType.Aim;
		bool flag4 = _currentWeaponBaseStateType == EWeaponMainStateType.WS_EnterHipFire;
		if (flag3)
		{
			if (_curAimHelperConfig.AimAimAssistCondition == EAimAimAssistCondition.Always)
			{
				flag = true;
			}
			else if (_curAimHelperConfig.AimAimAssistCondition == EAimAimAssistCondition.Fire)
			{
				flag = flag2;
			}
		}
		else if (_curAimHelperConfig.NotAimAimAssistCondition == ENotAimAimAssistCondition.Always)
		{
			flag = true;
		}
		else if (_curAimHelperConfig.NotAimAimAssistCondition == ENotAimAimAssistCondition.Never)
		{
			flag = false;
		}
		else if (_curAimHelperConfig.NotAimAimAssistCondition == ENotAimAimAssistCondition.Fire)
		{
			flag = flag2 | flag4;
		}
		_aimAssistDataComp.bCanActive = flag;
		return flag;
	}

	private bool TickCheckCanActive_V2()
	{
		if (HudConfig.InputGameHandle != null)
		{
			if (_role != null)
			{
				PlayerAutoFireDataComponent component = _role.GetComponent<PlayerAutoFireDataComponent, Game>();
				if (component != null && component.bAutoFiring)
				{
					HudConfig.InputGameHandle.HibernationOffLogic();
				}
			}
			if (HudConfig.InputGameHandle.GetHibernationTime() > _curAimHelperConfig.PauseHelpTime)
			{
				_aimAssistDataComp.bCanActive = false;
				return _aimAssistDataComp.bCanActive;
			}
		}
		_aimAssistDataComp.bCanActive = true;
		return _aimAssistDataComp.bCanActive;
	}

	private float3 GetCenter(Entity entity)
	{
		return AimHelperSystemUtil.ClientGetAimHelperCenter(entity);
	}

	private void TickCalcDeltaRotationByConfig_v3(float deltaTime, AimHelperStateConfig curStateConfig)
	{
		if (curStateConfig == null || _role == null || !_aimAssistDataComp.bIsHitAimAssistBox)
		{
			return;
		}
		Entity currentTargetEntity = _aimAssistDataComp.CurrentTargetEntity;
		if (currentTargetEntity == null)
		{
			return;
		}
		Vector3 vector = CameraUtil.GetWorldCameraPosition(GetWorld()).ToVector3();
		Vector3 vector2 = GetCenter(currentTargetEntity).ToVector3() - vector;
		Vector3 normalized = vector2.normalized;
		float num = Vector3.Magnitude(vector2);
		Quaternion quaternion2 = CameraUtil.GetPlayerLogicAimRotationQua(_role).ToQuaternion();
		Quaternion b = Quaternion.LookRotation(normalized);
		float num2 = Quaternion.Angle(quaternion2, b);
		bool num3 = _aimAssistDataComp.bIsHitSceneCapsuleCollider && IsInCapsulePauseState();
		float baseAngleSpeed = curStateConfig.BaseAngleSpeed;
		bool flag = false;
		if (num3)
		{
			if (_aimAssistDataComp.CurrentAngleSpeed <= 0f && cacheInCapsuleAngle + 0.1f < num2)
			{
				flag = true;
			}
			else
			{
				cacheInCapsuleAngle = num2;
			}
		}
		else
		{
			cacheInCapsuleAngle = float.PositiveInfinity;
		}
		if (flag)
		{
			cacheLosingTime = 0.03f;
		}
		float num4 = ((num3 && cacheLosingTime <= 0f) ? 0f : 1f);
		cacheLosingTime -= deltaTime;
		float num5 = curStateConfig.RotSpWithAngle.Evaluate(math.clamp(num2 / curStateConfig.RotSpWithAngleMax, 0f, 1f));
		float num6 = curStateConfig.RotSpWithDistance.Evaluate(math.clamp(num / curStateConfig.RotSpWithDistanceMax, 0f, 1f));
		num4 = num4 * num5 * num6;
		float a = baseAngleSpeed * deltaTime * num4;
		a = Mathf.Min(a, num2);
		Quaternion q = Quaternion.Slerp(quaternion2, b, a);
		_aimAssistDataComp.CurrentFrameExtraRotation = MathExtendUtils.SubtractRotation(q, quaternion2);
		float rotateYPercent = curStateConfig.RotateYPercent;
		Vector3 forward = _aimAssistDataComp.CurrentFrameExtraRotation * Vector3.forward;
		float x = Mathf.Sqrt(forward.z * forward.z + forward.x * forward.x);
		float num7 = Mathf.Atan2(forward.y, x);
		float y = Mathf.Tan(num7 * rotateYPercent) / Mathf.Tan(num7) * forward.y;
		forward.y = y;
		_aimAssistDataComp.CurrentFrameExtraRotation = Quaternion.LookRotation(forward);
	}

	private void TickCalcDeltaRotation_v3(float deltaTime)
	{
		if (!(_curAimHelperConfig == null))
		{
			TickCalcDeltaRotationByConfig_v3(deltaTime, GetCurrentConfig());
		}
	}

	private bool IsInCapsulePauseState()
	{
		return GetCurrentConfig()?.StopOnCapsule ?? false;
	}

	private void TickSwitchAimStateLogic(float deltaTime)
	{
		switch (_aimAssistDataComp.StateInfo.curState)
		{
		case AimState.None:
			if (!_aimAssistDataComp.bIsHitAimAssistBox)
			{
				break;
			}
			if (_currentWeaponBaseStateType == EWeaponMainStateType.WS_Fire)
			{
				if (_currentWeaponBaseStateType == EWeaponMainStateType.WS_Fire)
				{
					if (CheckAndResetInFirstAimCD())
					{
						SetState(AimState.LockAim);
						break;
					}
					SetState(AimState.ShootingFastAim);
					SetFirstAimCD();
				}
			}
			else
			{
				SetState(AimState.PreAim);
			}
			break;
		case AimState.PreAim:
			if (_aimAssistDataComp.bIsHitAimAssistBox)
			{
				if (_aimAssistDataComp.CurrentTargetEntity == null)
				{
					SetState(AimState.None);
				}
				else if (_currentWeaponBaseStateType == EWeaponMainStateType.WS_Fire)
				{
					if (CheckAndResetInFirstAimCD())
					{
						SetState(AimState.LockAim);
						break;
					}
					SetState(AimState.ShootingFastAim);
					SetFirstAimCD();
				}
			}
			else
			{
				SetState(AimState.None);
			}
			break;
		case AimState.ShootingFastAim:
			if (_aimAssistDataComp.bIsHitAimAssistBox)
			{
				Entity currentTargetEntity = _aimAssistDataComp.CurrentTargetEntity;
				if (currentTargetEntity == null)
				{
					SetState(AimState.None);
					break;
				}
				Vector3 vector = CameraUtil.GetWorldCameraPosition(GetWorld()).ToVector3();
				Vector3 normalized = (GetCenter(currentTargetEntity).ToVector3() - vector).normalized;
				Quaternion a = CameraUtil.GetPlayerLogicAimRotationQua(_role).ToQuaternion();
				Quaternion b = Quaternion.LookRotation(normalized);
				if (Quaternion.Angle(a, b) <= ReachTargetAngle)
				{
					SetState(AimState.LockAim);
				}
			}
			else
			{
				SetState(AimState.None);
			}
			break;
		case AimState.LockAim:
			if (!_aimAssistDataComp.bIsHitAimAssistBox)
			{
				SetState(AimState.None);
			}
			break;
		}
	}

	private bool CheckAndResetInFirstAimCD()
	{
		foreach (PlayerAimAssistDataComponent.AimFirstTimeCD firstAimCD in _aimAssistDataComp.FirstAimCDs)
		{
			if (firstAimCD.targetID == _aimAssistDataComp.CurrentTargetEntity.ID)
			{
				firstAimCD.FirstAimCD = _curAimHelperConfig.FirstAimCD;
				return true;
			}
		}
		return false;
	}

	private void SetFirstAimCD()
	{
		PlayerAimAssistDataComponent.AimFirstTimeCD oneObject = CommonObjectPool.Instance().GetOneObject<PlayerAimAssistDataComponent.AimFirstTimeCD>();
		oneObject.FirstAimCD = _curAimHelperConfig.FirstAimCD;
		oneObject.targetID = _aimAssistDataComp.CurrentTargetEntity.ID;
		_aimAssistDataComp.FirstAimCDs.Add(oneObject);
	}

	private void SetState(AimState newstate)
	{
		if (_aimAssistDataComp.StateInfo.curState != newstate)
		{
			_aimAssistDataComp.StateInfo.curState = newstate;
		}
	}

	private void TickLockResidueTime(float deltaTime)
	{
		_aimAssistDataComp.LockResidueTime -= deltaTime;
	}

	private void TickFirstAimCDTime(float deltaTime)
	{
		if (_aimAssistDataComp == null || _aimAssistDataComp.FirstAimCDs.Count <= 0)
		{
			return;
		}
		foreach (PlayerAimAssistDataComponent.AimFirstTimeCD firstAimCD in _aimAssistDataComp.FirstAimCDs)
		{
			firstAimCD.FirstAimCD -= deltaTime;
		}
		for (int num = _aimAssistDataComp.FirstAimCDs.Count - 1; num >= 0; num--)
		{
			PlayerAimAssistDataComponent.AimFirstTimeCD obj = _aimAssistDataComp.FirstAimCDs.get_Item(num);
			if (obj.FirstAimCD <= 0f)
			{
				_aimAssistDataComp.FirstAimCDs.RemoveAt(num);
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
		}
	}

	private void TickAfterEscapeDontLockResidueTime(float deltaTime)
	{
		if (_aimAssistDataComp.AfterEscapeDontLockResidueTime > 0f)
		{
			_aimAssistDataComp.AfterEscapeDontLockResidueTime -= deltaTime;
		}
	}

	private void TickIgnoreAimTime(float deltaTime)
	{
		if (_aimAssistDataComp.IgnorebackAimTargetTime > 0f)
		{
			_aimAssistDataComp.IgnorebackAimTargetTime -= deltaTime;
		}
		if (_curAimHelperConfig != null && _aimAssistDataComp.CurrentAngleSpeed > _curAimHelperConfig.GetRotateInputSpeedThreshold(_currentWeaponAdditiveStateType))
		{
			_aimAssistDataComp.IgnorebackAimTargetTime = _curAimHelperConfig.IgnoreAimTime;
		}
	}

	private bool TickCheckInterruptTerminal(float deltaTime)
	{
		if (_aimAssistDataComp.CurrentAngleSpeed > _curAimHelperConfig.GetRotateInputSpeedThreshold(_currentWeaponAdditiveStateType))
		{
			TerminalByInterrupt();
		}
		else if (CaculateEscape())
		{
			TerminalByInterrupt();
		}
		else
		{
			NotInterrupted();
		}
		return _aimAssistDataComp.bIsInterrupted;
	}

	private void SetLeaveCapsuleTime()
	{
		_aimAssistDataComp.LeaveCapsuleFrame = GetWorld().CommandFrame;
	}

	private void ClearLeaveCapsuleTime()
	{
		_aimAssistDataComp.LeaveCapsuleFrame = 0u;
	}

	private bool CaculateEscape()
	{
		if (_curAimHelperConfig == null)
		{
			return false;
		}
		Entity currentTargetEntity = _aimAssistDataComp.CurrentTargetEntity;
		if (currentTargetEntity == null)
		{
			return false;
		}
		AimHelperStateConfig currentConfig = GetCurrentConfig();
		if (currentConfig == null)
		{
			return false;
		}
		Vector3 vector = CameraUtil.GetWorldCameraPosition(GetWorld()).ToVector3();
		Vector3 normalized = (GetCenter(currentTargetEntity).ToVector3() - vector).normalized;
		Quaternion a = CameraUtil.GetPlayerLogicAimRotationQua(_role).ToQuaternion();
		Quaternion b = Quaternion.LookRotation(normalized);
		float num = Quaternion.Angle(a, b);
		float num2 = 0f;
		if (_aimAssistDataComp.LeaveCapsuleFrame != 0)
		{
			num2 = GetWorld().ConstantCommandFrameInterval * (float)(GetWorld().CommandFrame - _aimAssistDataComp.LeaveCapsuleFrame);
		}
		float swipeSpeedFactor = currentConfig.SwipeSpeedFactor;
		float swipeSpeedThreshold = currentConfig.SwipeSpeedThreshold;
		float deviationAngleFactor = currentConfig.DeviationAngleFactor;
		float deviationAngleThreshold = currentConfig.DeviationAngleThreshold;
		float exitCapsuleTimeFactor = currentConfig.ExitCapsuleTimeFactor;
		float exitCapsuleTimeThreshold = currentConfig.ExitCapsuleTimeThreshold;
		float currentAngleSpeed = _aimAssistDataComp.CurrentAngleSpeed;
		float num3 = num;
		float num4 = num2;
		return swipeSpeedFactor * currentAngleSpeed / swipeSpeedThreshold + deviationAngleFactor * num3 / deviationAngleThreshold + exitCapsuleTimeFactor * num4 / exitCapsuleTimeThreshold >= 1f;
	}

	private AimHelperStateConfig GetCurrentConfig()
	{
		return _aimAssistDataComp.StateInfo.curState switch
		{
			AimState.None => null, 
			AimState.PreAim => _curAimHelperConfig.PreAim_StateConfigs, 
			AimState.ShootingFastAim => _curAimHelperConfig.Fire_StateConfigs, 
			AimState.LockAim => _curAimHelperConfig.AfterFire_StateConfigs, 
			_ => null, 
		};
	}

	private void TerminalByInterrupt()
	{
		if (_aimAssistDataComp.bLastFoundPotentialLockTarget)
		{
			_ = _aimAssistDataComp.bFoundPotentialLockTarget;
		}
		_aimAssistDataComp.bIsInterrupted = true;
		_aimAssistDataComp.LastAimAssistBox = _aimAssistDataComp.CurrentAimAssistBox;
		_aimAssistDataComp.CurrentFrameAimAssistStrength = 0f;
		ClearLeaveCapsuleTime();
		SetState(AimState.None);
	}

	private void NotInterrupted()
	{
		_aimAssistDataComp.bIsInterrupted = false;
		_aimAssistDataComp.LastAimAssistBox = null;
		_aimAssistDataComp.LockResidueTime = -1f;
	}

	private Collider GetSceneCapsuleCollider(Entity entity)
	{
		IEntityActor entityActor = GetWorld().GetEntityActor<IEntityActor>(entity);
		if (entityActor is MonsterEntityActor4Client monsterEntityActor4Client)
		{
			return monsterEntityActor4Client.FindLogicSocket<MonsterAvatarLoaderLogicSocket>()?.SceneCapsuleCollider;
		}
		if (entityActor is RoleEntityActor4Client roleEntityActor4Client)
		{
			return roleEntityActor4Client.kinematicCharacterMotor.Capsule;
		}
		return null;
	}
}
