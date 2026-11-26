using System.Collections.Generic;
using AK.Wwise;
using Azur.Core.MMap;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletData : AliveData, IBulletMoveData
{
	private Dictionary<int, ConfigBulletActionObject> m_actionConfigs = new Dictionary<int, ConfigBulletActionObject>(24);

	private Dictionary<int, float> m_customVariable = new Dictionary<int, float>(4);

	private EntityHandle m_mediaPackSoundOwner;

	private float m_curSpeed;

	private float m_curAngularSpeed;

	public int moveFrame { get; private set; }

	public int logicFrame { get; private set; }

	public ConfigBulletConfig bulletConfig { get; private set; }

	public AudioSourceWrap mediaPackWrap { get; private set; }

	public IEffect bulletModelEffect { get; private set; }

	public EffectPool.EffectHandleRef bulletModelEffectHandle { get; private set; }

	public bool closeColliderCompensation { get; private set; }

	public float netTimer { get; private set; }

	public int catchItemType { get; private set; }

	public bool hitTrackTarget { get; private set; }

	public uint catchKey { get; private set; }

	public Vector3 trackHitPos { get; private set; }

	public override EntityHandle lockTarget
	{
		get
		{
			if (catchItemType > 0)
			{
				return EntityManager.GetEntity(m_lockTarget);
			}
			if (tauntTarget != null && tauntTarget.entity is AliveEntity aliveEntity && aliveEntity.data.controlProperty.show)
			{
				return tauntTarget;
			}
			EntityHandle entity = EntityManager.GetEntity(m_lockTarget);
			if (entity?.entity is AliveEntity aliveEntity2)
			{
				if (aliveEntity2 is HeroEntity heroEntity)
				{
					return heroEntity.GetPlayer()?.GetEntity<PlayerEntity>().data.controllingEntity;
				}
				return entity;
			}
			return null;
		}
		protected set
		{
			int num = -1;
			if (value != null && value.entity != null)
			{
				num = value.entity.data.entityId;
			}
			m_lockTarget = num;
			setLockTargetHandle?.Invoke(m_lockTarget);
		}
	}

	public ulong ownerUid
	{
		get
		{
			AliveEntity entity = owner.GetEntity<AliveEntity>();
			if (entity != null && entity.IsValid())
			{
				return entity.data.UUID;
			}
			return 0uL;
		}
	}

	public int ownerEntityId
	{
		get
		{
			AliveEntity entity = owner.GetEntity<AliveEntity>();
			if (entity != null && entity.IsValid())
			{
				return entity.data.entityId;
			}
			return 0;
		}
	}

	public EBulletTargetType curBulletTargetType { get; private set; }

	public BulletTargetCustomInfo curCustomInfo { get; private set; }

	public EBulletState curBulletState { get; private set; }

	public bool followMainControl { get; private set; }

	public string effectMediaPackName { get; private set; }

	public string effectAudioPackName { get; private set; }

	public string deathEffectMediaPackName { get; private set; }

	public string deathEffectAudioPackName { get; private set; }

	public EBulletMoveState curBulletMoveState { get; private set; }

	public EntityHandle shotOwner { get; private set; }

	public EntityHandle detectTarget { get; private set; }

	public CustomBattleVerifyInfo verifyInfo { get; private set; }

	public Matrix4x4 shootMatrix4x4 { get; private set; }

	public Matrix4x4 shootOwnerMatrix4x4 { get; private set; }

	public float curMoveDistance { get; private set; }

	public int damageEffectId { get; private set; }

	public float lifeTime { get; private set; }

	public float curMoveLifeTime { get; private set; }

	public BulletAdGroundParameter.EAdhereGroundType adhereGroundType { get; private set; }

	public bool freezeEffectRotX { get; private set; }

	public bool freezeEffectRotY { get; private set; }

	public bool freezeEffectRotZ { get; private set; }

	public int effectDuration => bulletConfig.effectDuration;

	public float allowGroundHeightDifference { get; private set; }

	public float adhereToTheGroundVecSpeed { get; private set; }

	public bool forceAdGroundIgnoreRot { get; private set; }

	public float surroundRadius { get; private set; }

	public Vector3 surroundOffset { get; private set; }

	public string surroundBoneName { get; private set; }

	public bool bornToSurroundDir { get; private set; }

	public BulletConfig.ESurroundRotationType surroundRotationType { get; private set; }

	public BulletConfig.ESurroundRotationDir surroundRotationDir { get; private set; }

	public BulletConfig.ESurroundCenterType surroundCenterType { get; private set; }

	public BulletConfig.ESurroundTargetType surroundTargetType { get; private set; }

	public Vector3 curRotationAxis { get; private set; }

	public float curG { get; private set; }

	public EBulletMoveType curBulletMoveType { get; private set; }

	public float curStartRotateSpeed { get; private set; }

	public float curRotateAcceleratedSpeed { get; private set; }

	public float curCaptureDistance { get; private set; }

	public bool keepHorizontal { get; private set; }

	public Vector3 bornDir { get; private set; }

	public Quaternion bornRotation { get; private set; }

	public Vector3 bornPosition { get; private set; }

	public float groundHeightUpRange { get; private set; }

	public float groundHeightDownRange { get; private set; }

	public float groundHeight { get; private set; }

	public Vector3 targetOffset { get; private set; }

	public Vector3 targetEur { get; private set; }

	public float surroundEnterTrackSpeed { get; private set; }

	public Vector3 shooterOffset { get; private set; }

	public Vector3 skillTargetPosition { get; private set; }

	public Vector3 bulletTargetPosition { get; private set; }

	public Vector3 customTargetPosition { get; private set; }

	public Quaternion skillTargetRotation { get; private set; } = Quaternion.identity;

	public float maxTransferdistance { get; private set; }

	public float decoyTargetDistance { get; private set; }

	public bool baseShooter { get; private set; }

	public bool forceToDecoyTarget { get; private set; }

	public BulletConfig.EBulletTransformTargetType bulletTransformTargetType { get; private set; }

	public BulletConfig.EBulletRotateTargetType bulletRotateTargetType { get; private set; }

	public float lockRange
	{
		get
		{
			if (!owner.IsValid())
			{
				return 0f;
			}
			return TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(ownSkillId).lockRange;
		}
	}

	public float parabolaHeight { get; private set; }

	public float minParabolaHeight { get; private set; }

	public EBulletSpeedType curBulletSpeedType { get; private set; }

	public AnimationCurve curSpeedCurve { get; private set; }

	public EBulletSpeedType curAngularSpeedType { get; private set; }

	public AnimationCurve curAngularSpeedCurve { get; private set; }

	public bool disableDeadEffect { get; private set; }

	public Vector3 curDir { get; private set; }

	public Vector3 curPos { get; private set; }

	public bool isLogicVisualDivide { get; private set; }

	public string visualBornBoneName { get; private set; }

	public Vector3 visualBornPosition { get; private set; }

	public float visualLerpTime { get; private set; }

	public EBulletFilterType bulletFilterType { get; private set; }

	public int linkGroupId { get; private set; }

	public int shotIndex { get; private set; }

	public Quaternion initMoveRotation { get; private set; }

	public Quaternion curRotation { get; private set; }

	public Vector3 followOffset { get; private set; }

	public Vector3 followRotation { get; private set; }

	public bool canBeRebound { get; private set; }

	public int reboundSkillId { get; private set; }

	public int reboundSubSkillId { get; private set; }

	public bool replaceReboundEffect { get; private set; }

	public bool isSendCatch { get; private set; }

	public int delayDestroyTime { get; private set; }

	public BulletConditionHitInfo bulletConditionInfo { get; private set; }

	public int collisionLayer { get; private set; }

	public void SetNetTimer(float netTimer)
	{
		this.netTimer = netTimer;
	}

	public void SetCloseColliderCompensation(bool closeColliderCompensation)
	{
		this.closeColliderCompensation = closeColliderCompensation;
	}

	public void SetCatchKey(uint catchKey)
	{
		this.catchKey = catchKey;
	}

	public void SetTrackPos(Vector3 pos)
	{
		trackHitPos = pos;
		hitTrackTarget = true;
	}

	public void UseHitTrackTarget()
	{
		hitTrackTarget = false;
		trackHitPos = Vector3.zero;
	}

	public void SetMoveFrame(int moveFrame)
	{
		this.moveFrame = moveFrame;
	}

	public float GetCustomVariable(int _key)
	{
		if (m_customVariable.TryGetValue(_key, out var value))
		{
			return value;
		}
		return 0f;
	}

	public void SetCustomVariable(int _key, float value)
	{
		m_customVariable.set_Item(_key, value);
	}

	public void SetLogicFrame(int logicFrame)
	{
		this.logicFrame = logicFrame;
	}

	public void SetShotOwner(EntityHandle _shootOwner, EntityHandle _detectTarget)
	{
		shotOwner = _shootOwner;
		detectTarget = _detectTarget;
	}

	public void SetVerifyInfo(CustomBattleVerifyInfo verifyInfo)
	{
		this.verifyInfo = verifyInfo;
	}

	public void SetAllowGroundHeightDifference(float _allowGroundHeightDifference)
	{
		allowGroundHeightDifference = _allowGroundHeightDifference;
		if (IsBulletKiBoNestCoopScale())
		{
			allowGroundHeightDifference = _allowGroundHeightDifference * GetBulletKiBoNestCoopScale();
		}
	}

	public void SetAdhereToTheGroundVecSpeed(float _adhereToTheGroundVecSpeed)
	{
		adhereToTheGroundVecSpeed = _adhereToTheGroundVecSpeed;
	}

	public void SetForceAdGroundIgnoreRot(bool _forceAdGroundIgnoreRot)
	{
		forceAdGroundIgnoreRot = _forceAdGroundIgnoreRot;
	}

	public void SetFreezeEffectRotX(bool _freezeEffectRotX)
	{
		freezeEffectRotX = _freezeEffectRotX;
	}

	public void SetDeathEffectMediaPackName(string deathEffectMediaPackName, string deathEffectAudioPackName)
	{
		this.deathEffectMediaPackName = deathEffectMediaPackName;
		this.deathEffectAudioPackName = deathEffectAudioPackName;
	}

	public void SetEffectMediaPackName(string effectMediaPackName, string effectAudioPackName)
	{
		this.effectMediaPackName = effectMediaPackName;
		this.effectAudioPackName = effectAudioPackName;
	}

	public void SetFreezeEffectRotY(bool _freezeEffectRotY)
	{
		freezeEffectRotY = _freezeEffectRotY;
	}

	public void SetFreezeEffectRotZ(bool _freezeEffectRotZ)
	{
		freezeEffectRotZ = _freezeEffectRotZ;
	}

	public void SetLifetime(float _t)
	{
		lifeTime = _t;
	}

	public void SetCurMoveLifeTime(float _t)
	{
		curMoveLifeTime = _t;
	}

	public void SetAdhereGroundType(BulletAdGroundParameter.EAdhereGroundType _adhereGroundType)
	{
		adhereGroundType = _adhereGroundType;
	}

	public float curSpeed(float _time)
	{
		if (curBulletSpeedType == EBulletSpeedType.Normal)
		{
			return m_curSpeed;
		}
		if (curBulletSpeedType == EBulletSpeedType.Curve)
		{
			m_curSpeed = curSpeedCurve.Evaluate(_time);
		}
		return m_curSpeed;
	}

	public float curAngularSpeed(float _time)
	{
		if (curAngularSpeedType == EBulletSpeedType.Normal)
		{
			return m_curAngularSpeed;
		}
		if (curAngularSpeedType == EBulletSpeedType.Curve)
		{
			m_curAngularSpeed = curAngularSpeedCurve.Evaluate(_time);
		}
		return m_curAngularSpeed;
	}

	public void SetBornToSurroundDir(bool _bornToSurroundDir)
	{
		bornToSurroundDir = _bornToSurroundDir;
	}

	public void SetSurroundRotationDir(BulletConfig.ESurroundRotationDir _surroundRotationDir)
	{
		surroundRotationDir = _surroundRotationDir;
	}

	public void SetSurroundCenterType(BulletConfig.ESurroundCenterType _surroundCenterType)
	{
		surroundCenterType = _surroundCenterType;
	}

	public void SetBulletTransformTargetType(BulletConfig.EBulletTransformTargetType _bulletTransformTargetType)
	{
		bulletTransformTargetType = _bulletTransformTargetType;
	}

	public void SetSurroundEnterTrackSpeed(float _surroundEnterTrackSpeed)
	{
		surroundEnterTrackSpeed = _surroundEnterTrackSpeed;
	}

	public void SetBulletRotateTargetType(BulletConfig.EBulletRotateTargetType _bulletRotateTargetType)
	{
		bulletRotateTargetType = _bulletRotateTargetType;
	}

	public void SetCurRotationAxis(Vector3 axis)
	{
		curRotationAxis = axis;
	}

	public void SetMaxTransferdistance(float _maxTransferdistance)
	{
		maxTransferdistance = _maxTransferdistance;
	}

	public void SetParabolaHeight(float _parabolaHeight)
	{
		parabolaHeight = _parabolaHeight;
	}

	public void SetMinParabolaHeight(float _minParabolaHeight)
	{
		minParabolaHeight = _minParabolaHeight;
	}

	public void SetDecoyTargetDistance(float _decoyTargetDistance)
	{
		decoyTargetDistance = _decoyTargetDistance;
	}

	public void SetBulletFilterType(EBulletFilterType bulletFilterType)
	{
		this.bulletFilterType = bulletFilterType;
	}

	public void SetLinkGroupId(int linkGroupId)
	{
		this.linkGroupId = linkGroupId;
	}

	public void SetShotIndex(int shotIndex)
	{
		this.shotIndex = shotIndex;
	}

	public void SetCurAngularSpeedType(EBulletSpeedType bulletSpeedType)
	{
		curAngularSpeedType = bulletSpeedType;
	}

	public void SetCurAngularSpeedCurve(AnimationCurve animationCurve)
	{
		curAngularSpeedCurve = animationCurve;
	}

	public void SetSurroundRadius(float _surroundRadius)
	{
		surroundRadius = _surroundRadius;
	}

	public void SetSurroundOffset(Vector3 _surroundOffset)
	{
		surroundOffset = _surroundOffset;
	}

	public void SetDisableDeadEffect(bool _disableDeadEffect)
	{
		disableDeadEffect = _disableDeadEffect;
	}

	public void SetLogicVisualDivide(bool _logicVisualDivide = false, float _visualLerpTime = 0f)
	{
		isLogicVisualDivide = _logicVisualDivide;
		if (_logicVisualDivide)
		{
			visualLerpTime = _visualLerpTime;
		}
	}

	public void SetVisualPosition(Vector3 _visualPosition)
	{
		visualBornPosition = _visualPosition;
	}

	public void SetSurroundBoneName(string _surroundBoneName)
	{
		surroundBoneName = _surroundBoneName;
	}

	public void SetSurroundRotationType(BulletConfig.ESurroundRotationType _surroundRotationType)
	{
		surroundRotationType = _surroundRotationType;
	}

	public void SetSurroundTargetType(BulletConfig.ESurroundTargetType _surroundTargetType)
	{
		surroundTargetType = _surroundTargetType;
	}

	public void SetCurAngularSpeed(float angularSpeed)
	{
		m_curAngularSpeed = angularSpeed;
	}

	public void StopRunning()
	{
		if (IsRunning())
		{
			bulletConditionInfo?.ClearCollision();
			SetBulletState(EBulletState.BulletStopRun);
			EntityManager.OnEntityDead(entityId);
		}
	}

	public void SetCurDir(Vector3 dir)
	{
		curDir = dir;
	}

	public void SetCurPos(Vector3 pos)
	{
		curPos = pos;
	}

	public void SetCurRot(Quaternion rot)
	{
		curRotation = rot;
	}

	public void SetGroundHeightUpRange(float _groundHeightUpRange)
	{
		groundHeightUpRange = _groundHeightUpRange;
	}

	public void SetShootMatrix4x4(Matrix4x4 _shootMatrix4x4)
	{
		shootMatrix4x4 = _shootMatrix4x4;
	}

	public void SetShootOwnerMatrix4x4(Matrix4x4 _shootOwnerMatrix4x4)
	{
		shootOwnerMatrix4x4 = _shootOwnerMatrix4x4;
	}

	public void SetGroundHeight(float _groundHeight)
	{
		groundHeight = _groundHeight;
	}

	public void SetTargetEur(Vector3 _targetEur)
	{
		targetEur = _targetEur;
	}

	public bool GetOwnerBonePos(string boneName, out Matrix4x4 localToWorld)
	{
		localToWorld = Matrix4x4.identity;
		AliveEntity entity = owner.GetEntity<AliveEntity>();
		if (entity != null && entity.IsValid())
		{
			IModel model = entity.model;
			if (model != null)
			{
				if (string.IsNullOrEmpty(boneName))
				{
					localToWorld = entity.transform.localToWorldMatrix;
					return true;
				}
				Transform transform = model.GetTransform(boneName);
				if (transform != null)
				{
					localToWorld = transform.localToWorldMatrix;
				}
				else
				{
					localToWorld = entity.transform.localToWorldMatrix;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	public bool GetShootOwnerBonePos(string boneName, out Matrix4x4 localToWorld)
	{
		localToWorld = Matrix4x4.identity;
		if (shotOwner.IsValid())
		{
			IModel model = shotOwner.GetEntity<AliveEntity>().model;
			if (model != null)
			{
				if (string.IsNullOrEmpty(boneName))
				{
					localToWorld = shotOwner.GetEntity<AliveEntity>().transform.localToWorldMatrix;
					return true;
				}
				Transform transform = model.GetTransform(boneName);
				if (transform != null)
				{
					localToWorld = transform.localToWorldMatrix;
				}
				else
				{
					localToWorld = shotOwner.GetEntity<AliveEntity>().transform.localToWorldMatrix;
				}
				return true;
			}
			localToWorld = shotOwner.GetEntity<AliveEntity>().transform.localToWorldMatrix;
			return true;
		}
		return false;
	}

	public void SetFollowOffset(Vector3 _offset)
	{
		followOffset = _offset;
	}

	public EntityHandle GetLockTarget()
	{
		EntityHandle entity = EntityManager.GetEntity(m_lockTarget);
		AliveEntity aliveEntity = entity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return null;
		}
		if (aliveEntity is HeroEntity heroEntity)
		{
			return heroEntity.GetPlayer()?.GetEntity<PlayerEntity>().data.controllingEntity;
		}
		return entity;
	}

	public void SetFollowRotation(Vector3 _followRotation)
	{
		followRotation = _followRotation;
	}

	public void SetFollowMainControl(bool followMainControl)
	{
		this.followMainControl = followMainControl;
	}

	public void SetTargetOffset(Vector3 _targetOffset)
	{
		targetOffset = _targetOffset;
	}

	public void SetSkillTargetPosition(Vector3 _skillTargetPosition)
	{
		skillTargetPosition = _skillTargetPosition;
	}

	public void SetBulletTargetPosition(Vector3 _skillTargetPosition)
	{
		bulletTargetPosition = _skillTargetPosition;
	}

	public void SetCustomTargetPosition(Vector3 _skillTargetPosition)
	{
		customTargetPosition = _skillTargetPosition;
	}

	public void SetSkillTargetRotation(Quaternion _skillTargetRotation)
	{
		skillTargetRotation = _skillTargetRotation;
	}

	public void SetGroundHeightDownRange(float _groundHeightDownRange)
	{
		groundHeightDownRange = _groundHeightDownRange;
	}

	public bool IsRunning()
	{
		return curBulletState == EBulletState.BulletRunning;
	}

	public bool IsMoving()
	{
		if (curBulletMoveState == EBulletMoveState.Move)
		{
			return IsRunning();
		}
		return false;
	}

	public bool IsDead()
	{
		if (curBulletState != EBulletState.Dead)
		{
			return curBulletState == EBulletState.DelayDead;
		}
		return true;
	}

	public void SetCanBeRebound(bool isRebound)
	{
		canBeRebound = isRebound;
	}

	public void SetReboundSkillId(int reboundSkillId)
	{
		this.reboundSkillId = reboundSkillId;
	}

	public void SetReboundSubSkillId(int reboundSubSkillId)
	{
		this.reboundSubSkillId = reboundSubSkillId;
	}

	public void SetReplaceReboundEffect(bool replaceReboundEffect)
	{
		this.replaceReboundEffect = replaceReboundEffect;
	}

	public override void OnReset()
	{
		base.OnReset();
		catchKey = 0u;
		keepHorizontal = false;
		isSendCatch = false;
		adhereGroundType = BulletAdGroundParameter.EAdhereGroundType.None;
		bulletFilterType = EBulletFilterType.SkillTargetType;
		moveFrame = 0;
		logicFrame = 0;
		curMoveDistance = 0f;
		shotIndex = 0;
		hitTrackTarget = false;
		trackHitPos = Vector3.zero;
		netTimer = 0f;
		closeColliderCompensation = false;
		if (mediaPackWrap.IsValid() && !mediaPackWrap.IsAutoRelease)
		{
			AudioManager.FreeSource(mediaPackWrap);
		}
		EntitySoundUtility.Unregister(m_mediaPackSoundOwner, mediaPackWrap);
		mediaPackWrap = default;
		m_mediaPackSoundOwner = null;
		EffectManager.FreeEffectHandleRef(bulletModelEffectHandle, -1);
		if (bulletModelEffect != null)
		{
			if (!bulletModelEffect.gameObject.activeSelf)
			{
				bulletModelEffect.gameObject.SetActive(value: true);
			}
			if (bulletModelEffect is EffectControl effectControl)
			{
				if (effectControl.bulletHeadNodes != null)
				{
					foreach (GameObject bulletHeadNode in effectControl.bulletHeadNodes)
					{
						if (!bulletHeadNode.IsNull())
						{
							bulletHeadNode.gameObject.layer = 6;
							Light component = bulletHeadNode.GetComponent<Light>();
							if ((bool)component)
							{
								component.enabled = true;
							}
						}
					}
				}
				if (effectControl.particleSystemArr != null)
				{
					foreach (ParticleSystem item in effectControl.particleSystemArr)
					{
						if (!item.IsNull())
						{
							ParticleSystem.EmissionModule emission = item.emission;
							emission.enabled = true;
						}
					}
				}
			}
			bulletModelEffect = null;
		}
		bulletModelEffectHandle = EffectPool.EffectHandleRef.s_null;
		if (bulletConditionInfo != null)
		{
			ClassManager.Free(bulletConditionInfo);
			bulletConditionInfo = null;
		}
		m_actionConfigs.Clear();
		curMoveLifeTime = 0f;
		lifeTime = 0f;
		skillTargetPosition = Vector3.zero;
		bulletTargetPosition = Vector3.zero;
		customTargetPosition = Vector3.zero;
		skillTargetRotation = Quaternion.identity;
		m_customVariable.Clear();
		detectTarget = null;
		catchItemType = 0;
		deathEffectMediaPackName = null;
		effectMediaPackName = null;
		visualBornBoneName = null;
		visualLerpTime = 0f;
		isLogicVisualDivide = false;
		curBulletTargetType = EBulletTargetType.None;
		curBulletState = EBulletState.None;
		curBulletMoveState = EBulletMoveState.None;
		curBulletMoveType = EBulletMoveType.Line;
		followMainControl = false;
		shotOwner = null;
		verifyInfo = default;
		shootMatrix4x4 = Matrix4x4.identity;
		shootOwnerMatrix4x4 = Matrix4x4.identity;
		damageEffectId = 0;
		curG = 0f;
		m_curSpeed = 0f;
		m_curAngularSpeed = 0f;
		curStartRotateSpeed = 0f;
		curRotateAcceleratedSpeed = 0f;
		curCaptureDistance = 0f;
		bornDir = Vector3.zero;
		bornRotation = Quaternion.identity;
		bornPosition = Vector3.zero;
		groundHeightUpRange = 0f;
		groundHeightDownRange = 0f;
		groundHeight = 0f;
		targetOffset = Vector3.zero;
		targetEur = Vector3.zero;
		surroundRadius = 0f;
		surroundOffset = Vector3.zero;
		surroundBoneName = null;
		bornToSurroundDir = false;
		surroundRotationType = BulletConfig.ESurroundRotationType.Local;
		surroundRotationDir = BulletConfig.ESurroundRotationDir.Clockwise;
		surroundCenterType = BulletConfig.ESurroundCenterType.SkillOwner;
		surroundTargetType = BulletConfig.ESurroundTargetType.StaticPoint;
		curRotationAxis = Vector3.zero;
		surroundEnterTrackSpeed = 0f;
		shooterOffset = Vector3.zero;
		maxTransferdistance = 0f;
		decoyTargetDistance = 0f;
		baseShooter = false;
		forceToDecoyTarget = false;
		bulletTransformTargetType = BulletConfig.EBulletTransformTargetType.SkillTarget;
		bulletRotateTargetType = BulletConfig.EBulletRotateTargetType.SkillTarget;
		parabolaHeight = 0f;
		minParabolaHeight = 0f;
		curBulletSpeedType = EBulletSpeedType.Normal;
		curSpeedCurve = null;
		curAngularSpeedType = EBulletSpeedType.Normal;
		curAngularSpeedCurve = null;
		disableDeadEffect = false;
		curDir = Vector3.zero;
		curPos = Vector3.zero;
		curRotation = Quaternion.identity;
		followOffset = Vector3.zero;
		followRotation = Vector3.zero;
		initMoveRotation = Quaternion.identity;
		canBeRebound = false;
		reboundSkillId = 0;
		reboundSubSkillId = 0;
		replaceReboundEffect = false;
		delayDestroyTime = 0;
		collisionLayer = 0;
		bulletConfig = default;
		freezeEffectRotX = false;
		freezeEffectRotY = false;
		freezeEffectRotZ = false;
		allowGroundHeightDifference = 0f;
		adhereToTheGroundVecSpeed = 0f;
		forceAdGroundIgnoreRot = false;
		deathEffectAudioPackName = null;
		effectAudioPackName = null;
		visualBornPosition = Vector3.zero;
		linkGroupId = 0;
	}

	public void SetDelayDestroyTime(int _delay)
	{
		delayDestroyTime = _delay;
	}

	public void SetBulletState(EBulletState _bulletState)
	{
		curBulletState = _bulletState;
	}

	public void SetBulletMoveState(EBulletMoveState _bulletMoveState)
	{
		curBulletMoveState = _bulletMoveState;
	}

	public void SetInitMoveRotation(Quaternion _quaternion)
	{
		initMoveRotation = _quaternion;
	}

	public void SetBornDir(Vector3 _bornDir)
	{
		bornDir = _bornDir;
	}

	public void SetBornPosition(Vector3 _bornPosition)
	{
		bornPosition = _bornPosition;
	}

	public void SetBornRotation(Quaternion _rotation)
	{
		bornRotation = _rotation;
	}

	public void SetBulletTargetType(EBulletTargetType _bulletTargetType)
	{
		curBulletTargetType = _bulletTargetType;
	}

	public void SetBulletTargetCustom(ConfigBulletTargetCustomInfo _bulletTargetCustomInfo)
	{
		if (curCustomInfo == null)
		{
			curCustomInfo = new BulletTargetCustomInfo();
		}
		curCustomInfo.bulletTargetLocateType = _bulletTargetCustomInfo.bulletTargetLocateType;
		curCustomInfo.bulletTargetRotateType = _bulletTargetCustomInfo.bulletTargetRotateType;
		curCustomInfo.bulletTargetPosition = _bulletTargetCustomInfo.bulletTargetPosition;
		curCustomInfo.bulletTargetLocationID = _bulletTargetCustomInfo.bulletTargetLocationID;
	}

	public void SetBulletConfig(ConfigBulletConfig _bulletConfig)
	{
		bulletConfig = _bulletConfig;
		InitActionMaps();
		CollectCollisionLayer();
	}

	public void SetSpeed(float _speed)
	{
		m_curSpeed = _speed;
	}

	public void SetDamageEffectId(int _damageEffectId)
	{
		damageEffectId = _damageEffectId;
	}

	public void SetG(float _g)
	{
		curG = _g;
	}

	public void SetIsCatch(bool value)
	{
		isSendCatch = value;
	}

	public void SetBulletMoveType(EBulletMoveType _bulletMove)
	{
		curBulletMoveType = _bulletMove;
	}

	public void SetCurSpeedType(EBulletSpeedType speedType)
	{
		curBulletSpeedType = speedType;
	}

	public void SetCurSpeedCurve(AnimationCurve curve)
	{
		curSpeedCurve = curve;
	}

	public void SetStartRotateSpeed(float _startRotateSpeed)
	{
		curStartRotateSpeed = _startRotateSpeed;
	}

	public void SetRotateAcceleratedSpeed(float _rotateAcceleratedSpeed)
	{
		curRotateAcceleratedSpeed = _rotateAcceleratedSpeed;
	}

	public void SetCaptureDistance(float _captureDistance)
	{
		curCaptureDistance = _captureDistance;
	}

	public void SetHorizontal(bool _horizontal)
	{
		keepHorizontal = _horizontal;
	}

	public void SetMediaPackWrap(Transform transform, EntityHandle soundOwner)
	{
		m_mediaPackSoundOwner = soundOwner;
		mediaPackWrap = ((!string.IsNullOrEmpty(effectAudioPackName)) ? MediaPackUtility.MediaPackPlayAudioByAudioPack(transform.gameObject, effectAudioPackName, transform, EntityUtility.IsPlayerCampMainControl(this), soundOwner) : MediaPackUtility.MediaPackPlayAudioByMediaPack(transform.gameObject, effectMediaPackName, transform, EntityUtility.IsPlayerCampMainControl(this), soundOwner));
	}

	public void SetBulletModelEffect(IEffect modelEffect, AliveEntity bullet)
	{
		bulletModelEffect = modelEffect;
		modelEffect.isSkillSourceEffect = true;
		modelEffect.EffectOwnerType = EffectUtil.GetEffectOwnerType(bullet, isModel: true);
	}

	public void SetEffectHandle(EffectPool.EffectHandleRef effectHandle)
	{
		bulletModelEffectHandle = effectHandle;
	}

	public string GetModelPath()
	{
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(effectMediaPackName);
		if (mediaPack == null)
		{
			return null;
		}
		return mediaPack.GetVfxPrefab(0);
	}

	public void StopMediaPackWrap()
	{
		if (mediaPackWrap.IsValid() && !mediaPackWrap.IsAutoRelease)
		{
			AudioManager.FreeSource(mediaPackWrap);
		}
		EntitySoundUtility.Unregister(m_mediaPackSoundOwner, mediaPackWrap);
		mediaPackWrap = default;
	}

	public void SetMoveDistance(float distance)
	{
		curMoveDistance = distance;
	}

	public void SetShooterOffset(Vector3 _shooterOffset)
	{
		shooterOffset = _shooterOffset;
	}

	public void SetBaseShooter(bool _baseShooter)
	{
		baseShooter = _baseShooter;
	}

	public void SetForceToDecoyTarget(bool _forceToDecoyTarget)
	{
		forceToDecoyTarget = _forceToDecoyTarget;
	}

	private void InitActionMaps()
	{
		int num = 1;
		for (int i = 0; i < bulletConfig.bulletLogicObjects.Count; i++)
		{
			ConfigBulletLogicObject configBulletLogicObject = bulletConfig.bulletLogicObjects[i];
			for (int j = 0; j < configBulletLogicObject.actionObjects.Count; j++)
			{
				ConfigBulletActionObject value = configBulletLogicObject.actionObjects[j];
				m_actionConfigs.Add(num, value);
				value.SetTriggerActionIndex(num);
				num++;
			}
		}
	}

	public ConfigBulletActionObject GetActionObj(int id)
	{
		return m_actionConfigs.GetValueOrDefault(id);
	}

	public bool IsBulletKiBoNestCoopScale()
	{
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.NestCoop)
		{
			if (owner == null || owner.GetEntity<KiBoBossEntity>() == null)
			{
				return false;
			}
			return TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(ownSkillId).kiboNestCoopScale > 0f;
		}
		return false;
	}

	public float GetBulletKiBoNestCoopScale()
	{
		return TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(ownSkillId).kiboNestCoopScale;
	}

	public void SetBulletConditionInfo(BulletConditionHitInfo _bulletConditionInfo)
	{
		bulletConditionInfo = _bulletConditionInfo;
	}

	public void SetCatchItemId(int _catchItemId)
	{
		catchItemType = _catchItemId;
	}

	private void CollectCollisionLayer()
	{
		collisionLayer = -2080374144;
		for (int i = 0; i < bulletConfig.bulletLogicObjects.Count; i++)
		{
			ConfigBulletLogicObject configBulletLogicObject = bulletConfig.bulletLogicObjects[i];
			for (int j = 0; j < configBulletLogicObject.conditionObjects.Count; j++)
			{
				ConfigBulletConditionObject configBulletConditionObject = configBulletLogicObject.conditionObjects[j];
				if ((configBulletConditionObject.conditionType == EBulletConditionType.RayCastTarget || configBulletConditionObject.conditionType == EBulletConditionType.MoveToTargetEntityType || configBulletConditionObject.conditionType == EBulletConditionType.MoveToTargetEntityTypeCount) && ((configBulletConditionObject.eCollisionLayer & 1) != 0 || (configBulletConditionObject.eCollisionLayer & 0x200) != 0 || (configBulletConditionObject.eCollisionLayer & 0x1000) != 0 || (configBulletConditionObject.eCollisionLayer & 0x400000) != 0 || (configBulletConditionObject.eCollisionLayer & 0x100000) != 0 || (configBulletConditionObject.eCollisionLayer & 0x100) != 0 || (configBulletConditionObject.collisionEntityType & 8) != 0 || (configBulletConditionObject.collisionEntityType & 0x10) != 0 || (configBulletConditionObject.collisionEntityType & 0x20) != 0 || (configBulletConditionObject.collisionEntityType & 0x80) != 0))
				{
					collisionLayer |= 5137;
				}
			}
		}
	}
}
