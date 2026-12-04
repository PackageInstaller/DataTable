#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using RootMotion.Custom;
using RootMotion.Dynamics;
using UnityEngine;
using UnityEngine.Serialization;

namespace CSnap.Client;

public class PuppetMasterDataSocket : EntityActorLogicSocket
{
	public static bool IsPuppetMasterCfgOpen = false;

	public Transform entityRoot;

	public PuppetMaster MPuppetMaster;

	public Action<bool> OnPuppetMasterStateChanged;

	public bool IsPlayingRagDoll;

	private bool inited;

	public bool IsDebugMode;

	[Header("布娃娃工作模式")]
	public PuppetMaster.ERagMode RagMode;

	[Header("布娃娃超时时间")]
	public float ragdollFreezeTimeout = 2f;

	[Header("穿墙时禁用muscle")]
	public bool StopMuscleWhenCollisionStay;

	[Header("无伤害来源方向时的死亡布娃娃速度配置")]
	public float NonDirDeathForceValue = 1f;

	[SerializeField]
	[Header("无伤害来源方向时的死亡布娃娃命中部位")]
	public EHitGroup NonDirDeathHitGroup = EHitGroup.Head;

	[Header("布娃娃延迟触发时间，blending模式下才生效")]
	public float RagdollDelayTime;

	[SerializeField]
	[Header("伤害数值力度分档，key是区间，value是对应力度")]
	public SerializableDictionary<Vector2, float> DamageTierToForceDictionary = new SerializableDictionary<Vector2, float>();

	[Header("默认的普通情况距离-布娃娃延迟时长曲线")]
	public AnimationCurve defaultNormalHitDistanceToRagDollDelayCurve = new AnimationCurve();

	[Header("默认的爆头情况距离-布娃娃延迟时长曲线")]
	public AnimationCurve defaultWeaknessHitDistanceToRagDollDelayCurve = new AnimationCurve();

	[Header("普通情况特定方向的距离-布娃娃延迟时长曲线")]
	public SerializableDictionary<float3, AnimationCurve> normalDirToHitDistanceRagDollDelayCurveDict = new SerializableDictionary<float3, AnimationCurve>();

	[Header("爆头情况特定方向的距离-布娃娃延迟时长曲线")]
	public SerializableDictionary<float3, AnimationCurve> weaknessDirToHitDistanceRagDollDelayCurveDict = new SerializableDictionary<float3, AnimationCurve>();

	[Header("从动画衔接时，力度缩放比例,x是时长")]
	public AnimationCurve AnimToRagDollForceRate = new AnimationCurve();

	[Header("从动画衔接时，重力的基础值(会作用全身，不会区分部位)")]
	public Vector3 RagDollGravity = new Vector3(0f, -9.8f, 0f);

	[Header("从动画衔接时，重力的缩放比例,x是时长")]
	public AnimationCurve AnimToRagDollGravityRate = new AnimationCurve();

	[Header("全身受击力度比例")]
	public float FullBodyForceValueRate;

	[Header("命中部位受击力度比例")]
	public float HitMuscleForceValueRate = 1f;

	public float deadTimer = -1f;

	[Header("死亡动画障碍检测最大高度")]
	public float rayMaxHeight = 1.6f;

	[Header("死亡动画障碍检测最低高度")]
	public float rayMinHeight = 0.3f;

	[FormerlySerializedAs("rayMaxDistance")]
	[Header("射线检测长度")]
	public float rayMaxLength = 3f;

	[Header("射线检测数量，越多越精确")]
	public int checkRayCount = 3;

	public static readonly Dictionary<EFireColliderHardness, EHitGroup> PartDict = new Dictionary<EFireColliderHardness, EHitGroup>
	{
		{
			EFireColliderHardness.LeftArm,
			EHitGroup.Left_Hand
		},
		{
			EFireColliderHardness.RightArm,
			EHitGroup.Left_Hand
		},
		{
			EFireColliderHardness.LeftLeg,
			EHitGroup.Left_Foot
		},
		{
			EFireColliderHardness.RightLeg,
			EHitGroup.Right_Foot
		},
		{
			EFireColliderHardness.Head,
			EHitGroup.Head
		},
		{
			EFireColliderHardness.NormalPart,
			EHitGroup.Body
		}
	};

	public bool IsSetupRagDoll
	{
		get
		{
			if (MPuppetMaster == null)
			{
				return false;
			}
			return MPuppetMaster.isActive;
		}
	}

	private float GetDamageTierToForceValue(float damageValue)
	{
		foreach (KeyValuePair<Vector2, float> item in DamageTierToForceDictionary)
		{
			if (item.Key.x <= damageValue && damageValue <= item.Key.y)
			{
				return item.Value;
			}
		}
		return 0f;
	}

	protected override void OnInit()
	{
		if (entityRoot == null)
		{
			entityRoot = CachedTransform;
		}
		MPuppetMaster = null;
		RolePawnAvatarLoaderLogicSocket rolePawnAvatarLoaderLogicSocket = EntityActor.FindLogicSocket<RolePawnAvatarLoaderLogicSocket>();
		if (rolePawnAvatarLoaderLogicSocket != null && !rolePawnAvatarLoaderLogicSocket.LoadComplete)
		{
			rolePawnAvatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(rolePawnAvatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(OnLoadComplete));
		}
		else
		{
			TryInit();
		}
		deadTimer = -1f;
		RagdollDelayTime = -1f;
	}

	public override void BeforeEntityActorShutDown()
	{
		deadTimer = -1f;
		RagdollDelayTime = -1f;
		if (MPuppetMaster != null)
		{
			Muscle[] muscles = MPuppetMaster.muscles;
			foreach (Muscle muscle in muscles)
			{
				if (muscle.broadcaster != null)
				{
					MuscleCollisionBroadcaster broadcaster = muscle.broadcaster;
					broadcaster.PuppetOnCollisionEnter = (Action<MuscleCollisionBroadcaster, Collision>)Delegate.Remove(broadcaster.PuppetOnCollisionEnter, new Action<MuscleCollisionBroadcaster, Collision>(OnMuscleCollisionEnter));
				}
			}
		}
		if (GetIsOpenRagDoll() && MPuppetMaster != null)
		{
			MPuppetMaster.ShutDownPawnRagDoll();
			MPuppetMaster.ResetInit();
			MPuppetMaster.isReturnPool = true;
			MPuppetMaster.isOpen = false;
			MPuppetMaster.gameObject.SetActive(value: false);
		}
		IsPlayingRagDoll = false;
		MPuppetMaster = null;
	}

	protected override void OnShutDown()
	{
	}

	protected override void OnMonoUpdate(float dt)
	{
		if (Entity != null && PawnUtil.IsAlive(Entity) && MPuppetMaster != null && MPuppetMaster.initiated && MPuppetMaster.gameObject.activeInHierarchy)
		{
			MPuppetMaster.ClosePawnRagDollImmediately();
			return;
		}
		base.OnMonoUpdate(dt);
		if (deadTimer >= 0f)
		{
			deadTimer -= dt;
			if (deadTimer <= 0f)
			{
				SetUpRagNormal();
			}
		}
	}

	public void OnKilled()
	{
		_ = MPuppetMaster != null;
		if (IsPlayingRagDoll)
		{
			return;
		}
		if (PawnUtil.IsAlive(Entity))
		{
			OnRespawn();
		}
		else
		{
			if (!GetIsOpenRagDoll())
			{
				return;
			}
			IsPlayingRagDoll = true;
			if (RagMode == PuppetMaster.ERagMode.RagOnly)
			{
				SetUpRagNormal();
			}
			else if (RagMode == PuppetMaster.ERagMode.RagBlending)
			{
				RefreshRagDollDelayTime();
				if (RagdollDelayTime >= 0f)
				{
					deadTimer = RagdollDelayTime;
				}
			}
		}
	}

	private bool GetIsOpenRagDoll()
	{
		if (IsDebugMode)
		{
			return true;
		}
		if (Entity == null || !inited)
		{
			return false;
		}
		if (IsPlayingRagDoll)
		{
			return true;
		}
		return Entity.GetComponent<AnimationDataComponent, Game>().openRagDoll;
	}

	public void OnRespawn()
	{
		if (deadTimer >= 0f)
		{
			deadTimer = -1f;
		}
		_ = MPuppetMaster != null;
		if (GetIsOpenRagDoll())
		{
			IsPlayingRagDoll = false;
			CloseAndClearRagDoll();
		}
	}

	private void OnLoadComplete(AssetLogicLoader meshLoader)
	{
		if (!(EntityActor == null))
		{
			RolePawnAvatarLoaderLogicSocket rolePawnAvatarLoaderLogicSocket = EntityActor.FindLogicSocket<RolePawnAvatarLoaderLogicSocket>();
			if (rolePawnAvatarLoaderLogicSocket != null)
			{
				rolePawnAvatarLoaderLogicSocket.MeshLoadCompleteCallBack = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Remove(rolePawnAvatarLoaderLogicSocket.MeshLoadCompleteCallBack, new BaseMeshLoader.MeshLoadCompleteCallback(OnLoadComplete));
				TryInit();
			}
		}
	}

	private void TryInit()
	{
		if (EntityActor == null)
		{
			return;
		}
		RolePawnAvatarLoaderLogicSocket rolePawnAvatarLoaderLogicSocket = EntityActor.FindLogicSocket<RolePawnAvatarLoaderLogicSocket>();
		if (rolePawnAvatarLoaderLogicSocket == null)
		{
			return;
		}
		Transform transform = rolePawnAvatarLoaderLogicSocket.AvatarMesh.transform;
		if (!(transform != null) || transform.childCount <= 0 || !(MPuppetMaster == null))
		{
			return;
		}
		PuppetMaster[] componentsInChildren = transform.GetComponentsInChildren<PuppetMaster>(includeInactive: true);
		if (componentsInChildren == null || componentsInChildren.Length == 0 || componentsInChildren[0] == null)
		{
			return;
		}
		if (componentsInChildren.Length > 1)
		{
			_ = Entity.GetComponent<RoleAndWeaponSkinComponent, Game>()?.RoleSkin;
			return;
		}
		if (componentsInChildren[0].transform == transform)
		{
			_ = Entity.GetComponent<RoleAndWeaponSkinComponent, Game>()?.RoleSkin;
			return;
		}
		MPuppetMaster = componentsInChildren[0];
		PuppetStuckFixer puppetStuckFixer = MPuppetMaster.transform.GetComponent<PuppetStuckFixer>();
		if (StopMuscleWhenCollisionStay)
		{
			if (puppetStuckFixer == null)
			{
				puppetStuckFixer = MPuppetMaster.gameObject.AddComponent<PuppetStuckFixer>();
			}
			puppetStuckFixer.Initialize(MPuppetMaster);
		}
		else if (puppetStuckFixer != null)
		{
			puppetStuckFixer.enabled = false;
		}
		Muscle[] muscles = MPuppetMaster.muscles;
		foreach (Muscle muscle in muscles)
		{
			if (muscle.broadcaster != null)
			{
				MuscleCollisionBroadcaster broadcaster = muscle.broadcaster;
				broadcaster.PuppetOnCollisionEnter = (Action<MuscleCollisionBroadcaster, Collision>)Delegate.Combine(broadcaster.PuppetOnCollisionEnter, new Action<MuscleCollisionBroadcaster, Collision>(OnMuscleCollisionEnter));
			}
		}
		inited = true;
		OnPuppetMasterStateChanged?.Invoke(obj: true);
	}

	private void OnMuscleCollisionEnter(MuscleCollisionBroadcaster broadcaster, Collision collision)
	{
		if (!(broadcaster == null) && !(MPuppetMaster == null))
		{
			Muscle muscle = MPuppetMaster.muscles[broadcaster.muscleIndex];
			if (muscle != null && muscle.props.group != Muscle.Group.Foot && !(MPuppetMaster.freezeTimeout >= 0f) && (UnityLayersUtil.GetLayerMask(PhysicsLayerDefine.GetObstacleFlag()) & (1 << collision.gameObject.layer)) != 0)
			{
				MPuppetMaster.freezeTimeout = ragdollFreezeTimeout;
			}
		}
	}

	private void CheckDamageInfo(out DeathInfos deathInfo)
	{
		DeathAnimInfo deathAnimInfo = AnimCommonUtil.GetDeathAnimInfo(Entity);
		deathInfo = default;
		deathInfo.HasHitFromDir = deathAnimInfo.hasHitFromDir;
		deathInfo.TakedDamage = deathAnimInfo.DamageValue;
		deathInfo.HitGroup = deathAnimInfo.HitGroup;
		deathInfo.RayDirNormalize = deathAnimInfo.HitFromDir;
		switch (RagMode)
		{
		case PuppetMaster.ERagMode.RagOnly:
			deathInfo.m_DeadAnim = DeathInfos.DeadAnim.Rag;
			break;
		case PuppetMaster.ERagMode.RagBlending:
			deathInfo.m_DeadAnim = DeathInfos.DeadAnim.AnimToRag;
			break;
		}
	}

	private void SetUpRagNormal()
	{
		RagdollDelayTime = (deadTimer = -1f);
		CheckDamageInfo(out var deathInfo);
		RealSetupRagNormal(deathInfo);
	}

	private void RealSetupRagNormal(DeathInfos deathInfo)
	{
		if (OpenPawnRagDoll(deathInfo, islocalOrWatched: true, PuppetMaster.ERagMode.RagOnly))
		{
			FreezePuppetMaster();
		}
		else
		{
			CloseAndClearRagDoll(6u);
		}
	}

	private bool OpenPawnRagDoll(DeathInfos infos, bool islocalOrWatched, PuppetMaster.ERagMode ragMode)
	{
		if (MPuppetMaster == null)
		{
			Log.Error("OpenPawnRagDoll Error");
			return false;
		}
		if (!MPuppetMaster.initiated)
		{
			ForceReinitPuppetMuster();
		}
		MPuppetMaster.freezeTimeout = -1f;
		if (islocalOrWatched)
		{
			if (MPuppetMaster.isReturnPool)
			{
				MPuppetMaster.isReturnPool = false;
			}
			MPuppetMaster.UndoSetDisActivePuppetMasterGO();
		}
		MPuppetMaster.ResetBeforeOpen();
		return OpenPawnRagDollImpl(infos, ragMode);
	}

	private bool OpenPawnRagDollImpl(DeathInfos infos, PuppetMaster.ERagMode ragMode)
	{
		bool flag = MPuppetMaster.state == PuppetMaster.State.Alive;
		bool flag2 = MPuppetMaster.mode == PuppetMaster.Mode.Kinematic;
		if (!flag || !flag2)
		{
			ForceReinitPuppetMuster();
			bool flag3 = MPuppetMaster.state == PuppetMaster.State.Alive;
			flag2 = MPuppetMaster.mode == PuppetMaster.Mode.Kinematic;
			if (!flag3 || !flag2)
			{
				return false;
			}
		}
		MPuppetMaster.ClearAllVelocities();
		if (ragMode == PuppetMaster.ERagMode.RagOnly)
		{
			SetVelocityByDamage(infos);
		}
		EnablePuppetMasterCustom();
		MPuppetMaster.SwitchToActiveMode();
		return true;
	}

	private void SetVelocityByDamage(DeathInfos infos)
	{
		EHitGroup hitGroup = infos.HitGroup;
		float takedDamage = infos.TakedDamage;
		Vector3 vector = (-1f * infos.RayDirNormalize).ToVector3();
		Muscle muscle = MPuppetMaster.GetMuscle((EHitPart)hitGroup);
		Muscle[] muscles = MPuppetMaster.GetMuscles();
		float num = 1f;
		float num2 = GetDamageTierToForceValue(takedDamage * num);
		if (infos.m_DeadAnim == DeathInfos.DeadAnim.AnimToRag)
		{
			num2 *= AnimToRagDollForceRate.Evaluate(RagdollDelayTime);
		}
		if (!infos.HasHitFromDir)
		{
			num2 = NonDirDeathForceValue;
			vector = new Vector3(0f, -1f, 0f);
			muscle = MPuppetMaster.GetMuscle((EHitPart)NonDirDeathHitGroup);
		}
		Vector3 vector2 = RagDollGravity * AnimToRagDollGravityRate.Evaluate(RagdollDelayTime);
		Vector3 vector3 = vector * num2;
		Vector3 vector4 = vector3;
		if (muscles == null)
		{
			return;
		}
		for (int i = 0; i < muscles.Length; i++)
		{
			bool flag = muscles[i] == muscle;
			float num3 = (flag ? HitMuscleForceValueRate : FullBodyForceValueRate);
			if (muscles[i] != null)
			{
				InitMuscleVelocity(muscles[i], flag, vector3 * num3 + vector2, vector4 * 0f);
			}
		}
	}

	private void ForceReinitPuppetMuster()
	{
		if (!MPuppetMaster.gameObject.activeInHierarchy)
		{
			EnablePuppetMasterCustom();
		}
		MPuppetMaster.TryInitiate(MPuppetMaster.isReturnPool);
	}

	public void EnablePuppetMasterCustom()
	{
		MPuppetMaster.isOpen = true;
		MPuppetMaster.gameObject.SetActive(value: true);
	}

	public void FreezePuppetMaster()
	{
		MPuppetMaster?.Freeze();
	}

	private void CloseAndClearRagDoll(uint source = 0u)
	{
		bool flag = ClosePawnRagDoll();
		ClosePawnRagDollBlendAnimBake();
		if (flag)
		{
			ClearPreBKillAnimState();
		}
	}

	public void ClearPreBKillAnimState()
	{
		if (MPuppetMaster != null)
		{
			MPuppetMaster.ClearPreBKillAnimState();
		}
	}

	public void ClosePawnRagDollBlendAnimBake()
	{
		if (MPuppetMaster != null)
		{
			CustomDeathBaker component = MPuppetMaster.GetComponent<CustomDeathBaker>();
			if (!(component == null))
			{
				component.Clear();
			}
		}
	}

	private bool ClosePawnRagDoll(uint pawnCurWeaponEntityId = 0u, string logName = "")
	{
		if (MPuppetMaster != null)
		{
			CustomDeathBaker component = MPuppetMaster.GetComponent<CustomDeathBaker>();
			if (component != null)
			{
				component.PlayOnRespawn();
			}
			MPuppetMaster.ClosePawnRagDoll();
			return true;
		}
		return false;
	}

	private void InitMuscleVelocity(Muscle muscleHit, bool isHitedMuscle, Vector3 velocity, Vector3 angularVelocity)
	{
		if (muscleHit != null && muscleHit.rigidbody != null)
		{
			float num = math.clamp(muscleHit.rigidbody.mass / MPuppetMaster.m_defaultTotalMass, 0f, 1f);
			num = 1f;
			muscleHit.mMappedAdditional.mappedVelocityAdditional = velocity * num;
			muscleHit.mMappedAdditional.mappedAngularVelocityAdditional = angularVelocity;
			muscleHit.mMappedAdditional.mappedRigidBodyMassAdditional = 1f;
			if (muscleHit.joint.connectedBody == null)
			{
				MPuppetMaster.mRootMuscle = muscleHit;
			}
			if (isHitedMuscle)
			{
				MPuppetMaster.mHitedMuscle = muscleHit;
			}
		}
	}

	public void RefreshRagDollDelayTime()
	{
		DeathAnimInfo deathAnimInfo = AnimCommonUtil.GetDeathAnimInfo(Entity);
		if (deathAnimInfo.hasHitFromDir)
		{
			float3 logicPosition = Entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
			float hitDistance = CalcHitDistance(logicPosition, deathAnimInfo.HitFromDir);
			float ragDollDelayTime = GetRagDollDelayTime(hitDistance, deathAnimInfo.DeathAnimDir, deathAnimInfo.HitGroup == EHitGroup.Head);
			RagdollDelayTime = ragDollDelayTime;
		}
		else
		{
			RagdollDelayTime = 0f;
		}
	}

	public float CalcHitDistance(float3 curLogicPos, float3 hitFromDir)
	{
		float3 float5 = (hitFromDir.Equals(float3.zero) ? float3.forward : hitFromDir);
		if (checkRayCount <= 0)
		{
			return rayMaxLength;
		}
		IPhysicsService service = World.GetService<IPhysicsService>(EServiceType.PhysicsService);
		ImpactInfo impactInfo = new ImpactInfo();
		float3 direction = math.normalize(-1f * float5);
		float num = (rayMaxHeight - rayMinHeight) / (float)(checkRayCount - 1);
		float num2 = rayMaxLength;
		for (int num3 = checkRayCount; num3 > 0; num3--)
		{
			float num4 = num * (float)(num3 - 1) + rayMinHeight;
			if (service.SingleLineCheck(startTrace: new float3(curLogicPos.x, curLogicPos.y + num4, curLogicPos.z), world: World, direction: direction, distance: rayMaxLength, traceFlag: PhysicsLayerDefine.GetBulletCheckAllFlagBasic(), impactInfo: ref impactInfo, bDrawLine: true, color: DebugColor.kColorGreen, duration: 15f))
			{
				num2 = math.min(num2, impactInfo.Distance);
			}
		}
		return num2;
	}

	public float GetRagDollDelayTime(float hitDistance, float3 animDir, bool isWeaknessDeath)
	{
		float num = 0f;
		AnimationCurve animationCurve = (isWeaknessDeath ? defaultWeaknessHitDistanceToRagDollDelayCurve : defaultNormalHitDistanceToRagDollDelayCurve);
		SerializableDictionary<float3, AnimationCurve> serializableDictionary = (isWeaknessDeath ? weaknessDirToHitDistanceRagDollDelayCurveDict : normalDirToHitDistanceRagDollDelayCurveDict);
		if (animDir.Equals(float3.zero) || !serializableDictionary.TryGetValue(animDir, out var value))
		{
			return animationCurve.Evaluate(hitDistance);
		}
		return value.Evaluate(hitDistance);
	}
}
