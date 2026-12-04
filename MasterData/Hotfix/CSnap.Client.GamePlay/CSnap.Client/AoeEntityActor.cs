using System.Collections.Generic;
using CSnap.Client.Extension.V2;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class AoeEntityActor : TPSBaseEntityActorClient, IAudioHandler
{
	private struct VFXLaserHolder
	{
		private List<VFXLaserExtension> _target;

		private VFXBase _vfx;

		public VFXLaserHolder(VFXBase vfx)
		{
			_vfx = vfx;
			_target = CollectionPool<List<VFXLaserExtension>, VFXLaserExtension>.Get();
			_vfx.GetVFXExtensionList(_target);
		}

		public void SetActive(bool value)
		{
			_vfx.gameObject.SetActive(value);
		}

		public void SetStartPointAndEndPoint(Vector3 start, Vector3 end)
		{
			if (_target == null)
			{
				return;
			}
			foreach (VFXLaserExtension item in _target)
			{
				item.SetStartPointAndEndPoint(start, end);
			}
		}

		public void OnShutdown()
		{
			_target.Clear();
			CollectionPool<List<VFXLaserExtension>, VFXLaserExtension>.Release(_target);
			_target = null;
		}
	}

	private AoeNetDataComponent aoeDataComp;

	private Aoe aoeInfo;

	private bool bIsLockAxisX;

	private bool bIsLockAxisY;

	private bool bIsLockAxisZ;

	private VFXBase AoeEffect;

	private Vector3 LastFrameScale;

	public AkGameObj akGameObj;

	private List<VFXLaserHolder> atmosphereHolders = new List<VFXLaserHolder>();

	private float3 SpawnScale = new float3(1f, 1f, 1f);

	private float3 atmosphereEffectOffsetStart = float3.zero;

	private float3 atmosphereEffectOffsetEnd = float3.zero;

	protected override void OnInit(World world, Entity ownerEntity)
	{
		base.OnInit(world, OwnerEntity);
		OwnerEntity = ownerEntity;
		aoeDataComp = OwnerEntity.GetComponent<AoeNetDataComponent>();
		if (World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAoe.DataMap.TryGetValue(aoeDataComp.AoeId, out aoeInfo))
		{
			AoeTransformLerpComponent component = OwnerEntity.GetComponent<AoeTransformLerpComponent>();
			component.CurrentPosition = OwnerEntity.GetComponent<AoeNetDataComponent>().Position;
			component.CurrentLogicPosition = OwnerEntity.GetComponent<AoeNetDataComponent>().Position;
			component.ExecuteCurrentPosition = OwnerEntity.GetComponent<AoeNetDataComponent>().Position;
			component.LastLogicPosition = OwnerEntity.GetComponent<AoeNetDataComponent>().Position;
			atmosphereEffectOffsetStart = new float3((float)BDUtils.GetByIndex(aoeInfo.AtmosphereEffectOffset, 0, 0) * 0.001f, (float)BDUtils.GetByIndex(aoeInfo.AtmosphereEffectOffset, 1, 0) * 0.001f, (float)BDUtils.GetByIndex(aoeInfo.AtmosphereEffectOffset, 2, 0) * 0.001f);
			atmosphereEffectOffsetEnd = new float3((float)BDUtils.GetByIndex(aoeInfo.AtmosphereEffectOffset, 3, 0) * 0.001f, (float)BDUtils.GetByIndex(aoeInfo.AtmosphereEffectOffset, 4, 0) * 0.001f, (float)BDUtils.GetByIndex(aoeInfo.AtmosphereEffectOffset, 5, 0) * 0.001f);
			InitTransform();
			InitAoeEffect();
			SetupBoundingSphere();
			PlayCameraEffect();
			InitAtmosphereEffect();
		}
	}

	protected override void OnShutdown()
	{
		PlayAoeRemoveEffect();
		LastFrameScale = Vector3.zero;
		bIsLockAxisX = false;
		bIsLockAxisY = false;
		bIsLockAxisZ = false;
		for (int i = 0; i < atmosphereHolders.Count; i++)
		{
			atmosphereHolders.get_Item(i).SetActive(value: false);
			atmosphereHolders.get_Item(i).OnShutdown();
		}
		atmosphereHolders.Clear();
		AoeEffect = null;
		aoeInfo = null;
		atmosphereEffectOffsetStart = float3.zero;
		atmosphereEffectOffsetEnd = float3.zero;
		base.OnShutdown();
	}

	public override void MonoUpdate(float deltaTime)
	{
		base.MonoUpdate(deltaTime);
		if (((EntityIdentity)OwnerEntity.ID).Usage == EEntityUsage.Replicated)
		{
			UpdateServerAoeEffect();
			UpdateAtmosphereEffect();
		}
	}

	private EEffectTeamType GetEffectTeamType(Aoe aoeInfo)
	{
		EEffectTeamType result = EEffectTeamType.Default;
		if (aoeInfo.UseTeamColor == 1)
		{
			uint ownerTeamId = (uint)OwnerEntity.GetComponent<BulletDataComponent>().OwnerTeamId;
			result = (TeamUtils.IsLocalTeamMate(World, ownerTeamId) ? EEffectTeamType.Friend : EEffectTeamType.Enemy);
		}
		return result;
	}

	private void InitTransform()
	{
		transform.position = aoeDataComp.Position.ToVector3();
		transform.rotation = aoeDataComp.Rotation.ToQuaternion();
	}

	private void InitAoeEffect()
	{
		float3 position = aoeDataComp.Position;
		EEffectTeamType effectTeamType = GetEffectTeamType(aoeInfo);
		if (aoeInfo.EffectBindMode != null && aoeInfo.EffectBindMode.Count >= 3)
		{
			bIsLockAxisX = aoeInfo.EffectBindMode.get_Item(0) == 1;
			bIsLockAxisY = aoeInfo.EffectBindMode.get_Item(1) == 1;
			bIsLockAxisZ = aoeInfo.EffectBindMode.get_Item(2) == 1;
		}
		if (aoeInfo.AoeEffectIndex != 0)
		{
			Vector3 v = new Vector3(aoeDataComp.Radius * 2f, aoeDataComp.Radius * 2f, aoeDataComp.Radius * 2f);
			if (bIsLockAxisX)
			{
				v.x = 1f;
			}
			if (bIsLockAxisY)
			{
				v.y = 1f;
			}
			if (bIsLockAxisZ)
			{
				v.z = 1f;
			}
			SpawnScale = v.ToFloat3();
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.Position = new float3(position.x, position.y, position.z);
			oneObject.Rotation = aoeDataComp.Rotation;
			oneObject.ReceiverEntityId = OwnerEntity.ID;
			oneObject.Scale = v.ToFloat3();
			oneObject.SpawnerEntityId = OwnerEntity.ID;
			oneObject.VFXIndexId = aoeInfo.AoeEffectIndex;
			oneObject.EffectTeamType = effectTeamType;
			oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.AOE,
				HintID = aoeInfo.Id
			};
			oneObject.CompletedAction += AfterSpawnAoeEffect;
			RoleEntityActor4Client entityActor = World.GetEntityActor<RoleEntityActor4Client>(World.GetEntity(aoeDataComp.FollowEntityId));
			if (entityActor != null)
			{
				oneObject.SocketName = "Foot";
				oneObject.BiasPosition = aoeDataComp.FollowBias;
				entityActor.AttachEffectTo(oneObject);
			}
			else
			{
				VFXUtils.SpawnAsyncVFX(World, oneObject);
			}
		}
	}

	private void AfterSpawnAoeEffect(IVFX vfxObj)
	{
		if (ActorEnabled && vfxObj is VFXBase aoeEffect)
		{
			AoeEffect = aoeEffect;
			AoeEffect.LocalScale = SpawnScale.ToVector3();
			LastFrameScale = AoeEffect.LocalScale;
			AddSoundEffectFadein();
		}
	}

	private void PlayCameraEffect()
	{
		string createCameraShake = aoeInfo.CreateCameraShake;
		Entity entity = PawnUtil.LocalRoleEntity(World);
		if (((entity != null) ? entity.GetComponent<BaseCombatActorComponent>() : null) != null)
		{
			float3 logicPos = entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor.GetLogicPos();
			if (!string.IsNullOrEmpty(createCameraShake))
			{
				float num = math.distance(logicPos, aoeDataComp.Position) * ((float)aoeInfo.ShakeScale / 1000f);
				num = Mathf.Clamp(1f - num, 0f, 1f);
				CameraUtil.AddCameraEffect(entity, aoeInfo.CreateCameraShake, num);
			}
		}
	}

	private void InitAtmosphereEffect()
	{
		UpdateAtmosphereEffect();
	}

	private void InitInRangeEntityEffect()
	{
	}

	private void UpdateServerAoeEffect()
	{
		if (aoeDataComp != null)
		{
			Vector3 position = OwnerEntity.GetComponent<AoeTransformLerpComponent, Game>().CurrentPosition.ToVector3();
			if (aoeDataComp.FollowEntityId == 0)
			{
				base.transform.position = position;
			}
			else
			{
				RoleEntityActor4Client entityActor = World.GetEntityActor<RoleEntityActor4Client>(World.GetEntity(aoeDataComp.FollowEntityId));
				if (entityActor != null)
				{
					Transform transform = entityActor.FindLogicSocket<RolePawnAvatarLoaderLogicSocket>().FindTransformFromAvatarMesh("Foot");
					if (transform != null)
					{
						base.transform.parent = transform;
					}
				}
				else
				{
					base.transform.position = position;
				}
			}
			if ((object)AoeEffect != null)
			{
				if (aoeDataComp.FollowEntityId == 0)
				{
					AoeEffect.transform.position = position;
				}
				else
				{
					RoleEntityActor4Client entityActor2 = World.GetEntityActor<RoleEntityActor4Client>(World.GetEntity(aoeDataComp.FollowEntityId));
					if (entityActor2 != null)
					{
						Transform transform2 = entityActor2.FindLogicSocket<RolePawnAvatarLoaderLogicSocket>().FindTransformFromAvatarMesh("Foot");
						if (transform2 != null)
						{
							Transform transform3 = AoeEffect.transform;
							transform3.parent = transform2;
							transform3.localPosition = aoeDataComp.FollowBias.ToVector3();
						}
					}
					else
					{
						AoeEffect.transform.position = position;
					}
				}
				Vector3 b = new Vector3(aoeDataComp.Radius * 2f, aoeDataComp.Radius * 2f, aoeDataComp.Radius * 2f);
				if (bIsLockAxisX)
				{
					b.x = 1f;
				}
				if (bIsLockAxisY)
				{
					b.y = 1f;
				}
				if (bIsLockAxisZ)
				{
					b.z = 1f;
				}
				float num = 3f;
				float num2 = Vector3.Distance(LastFrameScale, b);
				float num3 = 5f + num * num2;
				Vector3 localScale = Vector3.Lerp(AoeEffect.transform.localScale, b, Time.deltaTime * num3);
				AoeEffect.transform.localScale = localScale;
			}
		}
		if (AoeEffect != null)
		{
			LastFrameScale = AoeEffect.transform.localScale;
		}
	}

	private List<uint> GetAtmosphereEffectEntityIdList()
	{
		if (aoeInfo.AtmosphereEffectEntityChooseType == 1)
		{
			return aoeDataComp.CreateRangeEntityId;
		}
		return aoeDataComp.InRangeEntityId;
	}

	private void UpdateAtmosphereEffect()
	{
		if (aoeInfo.AtmosphereEffectIndex != 0)
		{
			SpawnAtmosphereEffect();
			int num = 0;
			if (aoeInfo.AtmosphereEffectShowType == 0)
			{
				num = UpdateAtmosphereEffectPosition_Point2Point();
			}
			else if (aoeInfo.AtmosphereEffectShowType == 1)
			{
				num = UpdateAtmosphereEffectPosition_Socket2Socket();
			}
			for (int i = num; i < atmosphereHolders.Count; i++)
			{
				atmosphereHolders.get_Item(i).SetActive(value: false);
			}
		}
	}

	private void SpawnAtmosphereEffect()
	{
		if (aoeInfo.AtmosphereEffectIndex == 0)
		{
			return;
		}
		int count = GetAtmosphereEffectEntityIdList().Count;
		int count2 = atmosphereHolders.Count;
		int num = count - count2;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				VFXLaserEffectSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXLaserEffectSpawnParam>();
				oneObject.VFXTypeId = 6u;
				oneObject.VFXIndexId = aoeInfo.AtmosphereEffectIndex;
				oneObject.Position = float3.zero;
				oneObject.Rotation = quaternion.identity;
				oneObject.ReceiverEntityId = OwnerEntity.ID;
				oneObject.SpawnerEntityId = OwnerEntity.ID;
				oneObject.Scale = new float3(1f);
				oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
				{
					Source = EVFXSpawnSource.AOE,
					HintID = aoeInfo.Id
				};
				((VFXBaseSpawnParam)oneObject).CompletedAction += AfterSpawnLaserHolder;
				VFXUtils.SpawnVFX(World, oneObject);
			}
		}
	}

	private void AfterSpawnLaserHolder(IVFX vfxObj)
	{
		if (ActorEnabled && vfxObj is VFXBase vfx)
		{
			VFXLaserHolder item = new VFXLaserHolder(vfx);
			atmosphereHolders.Add(item);
		}
	}

	private int UpdateAtmosphereEffectPosition_Point2Point()
	{
		int num = 0;
		List<uint> atmosphereEffectEntityIdList = GetAtmosphereEffectEntityIdList();
		for (int i = 0; i < atmosphereEffectEntityIdList.Count; i++)
		{
			Entity entity = World.GetEntity(atmosphereEffectEntityIdList.get_Item(i));
			if (entity != null && entity.GetComponent<BaseCombatActorComponent, Game>() != null && PawnUtil.IsAlive(entity))
			{
				float3 currentPosition = OwnerEntity.GetComponent<AoeTransformLerpComponent, Game>().CurrentPosition;
				if (!atmosphereEffectOffsetStart.Equals(float3.zero))
				{
					currentPosition += math.mul(aoeDataComp.Rotation, atmosphereEffectOffsetStart);
				}
				GameObject gameObject = World.GetEntityActor<TPSBaseEntityActor>(entity).gameObject;
				float3 entityPosition = MoveUtil.GetEntityPosition(World, entity, isRenderFrame: true);
				float3 zero = float3.zero;
				zero = ((!entityPosition.Equals(float3.zero)) ? (new float3(0f, CustomGamePlay.MonoUtility.GetCenterHeight(gameObject), 0f) + entityPosition) : CustomGamePlay.MonoUtility.GetCenter(gameObject).ToFloat3());
				zero += atmosphereEffectOffsetEnd;
				if (atmosphereHolders.Count <= i)
				{
					return num;
				}
				VFXLaserHolder vFXLaserHolder = atmosphereHolders.get_Item(i);
				vFXLaserHolder.SetActive(value: true);
				vFXLaserHolder.SetStartPointAndEndPoint(currentPosition.ToVector3(), zero.ToVector3());
				num++;
			}
		}
		return num;
	}

	private int UpdateAtmosphereEffectPosition_Socket2Socket()
	{
		Entity entity = World.GetEntity(aoeDataComp.OwnerEntityId);
		if (entity == null)
		{
			return 0;
		}
		EntityActor entityActor = World.GetEntityActor<IEntityActor>(entity) as EntityActor;
		if (entityActor == null)
		{
			return 0;
		}
		Transform transform = entityActor.FindLogicSocketWithInheritor<BaseMeshLoaderLogicSocket>()?.FindTransformFromAvatarMesh(aoeInfo.AtmosphereEffectOwnerSocket);
		if (transform == null)
		{
			return 0;
		}
		Vector3 zero = Vector3.zero;
		zero = (atmosphereEffectOffsetStart.Equals(float3.zero) ? transform.position : transform.TransformPoint(atmosphereEffectOffsetStart.ToVector3()));
		List<uint> atmosphereEffectEntityIdList = GetAtmosphereEffectEntityIdList();
		int num = 0;
		for (int i = 0; i < atmosphereEffectEntityIdList.Count; i++)
		{
			if (atmosphereHolders.Count <= i)
			{
				return num;
			}
			Entity entity2 = World.GetEntity(atmosphereEffectEntityIdList.get_Item(i));
			if (entity2 == null || PawnUtil.IsDead(entity2))
			{
				continue;
			}
			EntityActor entityActor2 = World.GetEntityActor<IEntityActor>(entity2) as EntityActor;
			if (!(entityActor2 == null))
			{
				Transform transform2 = entityActor2.FindLogicSocketWithInheritor<BaseMeshLoaderLogicSocket>()?.FindTransformFromAvatarMesh("Root");
				if (!(transform2 == null))
				{
					Vector3 zero2 = Vector3.zero;
					zero2 = (atmosphereEffectOffsetEnd.Equals(float3.zero) ? transform2.position : transform2.TransformPoint(atmosphereEffectOffsetEnd.ToVector3()));
					VFXLaserHolder vFXLaserHolder = atmosphereHolders.get_Item(i);
					vFXLaserHolder.SetActive(value: true);
					vFXLaserHolder.SetStartPointAndEndPoint(zero, zero2);
					num++;
				}
			}
		}
		return num;
	}

	private void PlayAoeRemoveEffect()
	{
		int aoeRemoveEffect = aoeInfo.AoeRemoveEffect;
		Vector3 v = new Vector3(aoeDataComp.Radius * 2f, aoeDataComp.Radius * 2f, aoeDataComp.Radius * 2f);
		if (aoeInfo.AoeRemoveEffectBindingType.Count >= 3 && aoeInfo.AoeRemoveEffectBindingType.get_Item(0) == 1)
		{
			v.x = 1f;
		}
		if (aoeInfo.AoeRemoveEffectBindingType.Count >= 3 && aoeInfo.AoeRemoveEffectBindingType.get_Item(1) == 1)
		{
			v.y = 1f;
		}
		if (aoeInfo.AoeRemoveEffectBindingType.Count >= 3 && aoeInfo.AoeRemoveEffectBindingType.get_Item(2) == 1)
		{
			v.z = 1f;
		}
		if (aoeRemoveEffect != 0)
		{
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.Position = aoeDataComp.Position;
			oneObject.Rotation = quaternion.identity;
			oneObject.ReceiverEntityId = OwnerEntity.ID;
			oneObject.Scale = v.ToFloat3();
			oneObject.SpawnerEntityId = OwnerEntity.ID;
			oneObject.VFXTypeId = 0u;
			oneObject.VFXIndexId = aoeRemoveEffect;
			oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.AOE,
				HintID = aoeInfo.Id
			};
			VFXUtils.SpawnAsyncVFX(World, oneObject);
		}
		CloseAllSoundEffects();
		AddSoundEffectFadeout();
	}

	private void AddSoundEffectFadein()
	{
		if (!string.IsNullOrEmpty(aoeInfo.SoundEffectFadein))
		{
			AudioUtil.PostEvent(World, OwnerEntity.ID, aoeInfo.SoundEffectFadein);
		}
	}

	private void AddSoundEffectFadeout()
	{
		if (!string.IsNullOrEmpty(aoeInfo.SoundEffectFadeout))
		{
			AudioUtil.PostEvent(World, aoeInfo.SoundEffectFadeout, aoeDataComp.Position);
		}
	}

	private void CloseAllSoundEffects()
	{
		AudioManager.Instance.StopAllSoundOnEmitter(GetAkGameObj());
	}

	private void AddSoundEffectHit()
	{
		if (!string.IsNullOrEmpty(aoeInfo.SoundEffectHit))
		{
			AudioUtil.PostEvent(World, OwnerEntity.ID, aoeInfo.SoundEffectHit);
		}
	}

	public GameObject GetAkGameObj()
	{
		return akGameObj.gameObject;
	}
}
