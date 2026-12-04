using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[DisallowMultipleComponent]
[AddComponentMenu("VFX/Extensions/VFXSceneScanExtension")]
public class VFXSceneScanExtension : VFXExtensionBase
{
	public float speed = 6.5f;

	public bool IsGlobal;

	private Vector3 localPosition = new Vector3(0f, 0f, 0.5f);

	private Quaternion localRotation = Quaternion.Euler(-90f, 0f, 0f);

	private Vector3 localScale = new Vector3(0.2f, 1f, 0.15f);

	public bool isSpecialScan;

	public Color SpecialScanColor = new Color(0.2f, 1.9f, 1.97f, 1f);

	public float SpecialScanSpeed = 6.5f;

	public float SpecialScanWidth = 5f;

	public float SpecialScanHeight = 5f;

	public float SpecialScanDist = 25f;

	public float SpecialScanPosOffset = 0.1f;

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		base.OnInit(owner, spawnParam);
		Vector3 vector = spawnParam.Position.ToVector3();
		spawnParam.BiasPosition = localPosition.ToFloat3();
		spawnParam.BiasRotation = localRotation.ToQuaternion();
		spawnParam.Scale = localScale.ToFloat3();
		VFXSpawnerTeamFlag vFXSpawnerTeamFlag = VFXHelper.GetVFXSpawnerTeamFlag(owner.SpawnWorld, spawnParam);
		Transform transform = ((spawnParam.Parent != null) ? spawnParam.Parent : GetSocketTransform(owner.SpawnWorld, spawnParam));
		Vector3 vector2 = ((transform == null) ? vector : transform.position);
		Entity entity = owner.SpawnWorld?.GetEntity(spawnParam.SpawnerEntityId);
		if (isSpecialScan)
		{
			BaseCombatActorComponent component = entity.GetComponent<BaseCombatActorComponent>();
			Vector3 vector3 = Vector3.forward;
			if (component != null)
			{
				vector3 = math.normalize(component.BaseCombatActor.GetLogicForwardVector()).ToVector3();
			}
			MonoSingleton<SceneScanEffectManager>.Instance.StartSpecialScanEffect(vector2 + vector3 * SpecialScanPosOffset, vector3, SpecialScanColor, SpecialScanSpeed, SpecialScanWidth, SpecialScanHeight, SpecialScanDist);
		}
		else if (entity.HasTag(1002))
		{
			MonoSingleton<SceneScanEffectManager>.Instance.StartEffect(vector2, speed, (!IsGlobal) ? ((vFXSpawnerTeamFlag == VFXSpawnerTeamFlag.Enemy) ? SceneScanEffectManager.ColorType.GridRed : SceneScanEffectManager.ColorType.GridBlue) : SceneScanEffectManager.ColorType.Blue);
		}
	}

	private static Transform GetSocketTransform(World world, VFXBaseSpawnParam spawnParam)
	{
		Entity entity = world?.GetEntity(spawnParam.ReceiverEntityId);
		EntityActor entityActor = ((entity != null) ? entity.GetEntityActor<IEntityActor>() : null) as EntityActor;
		if (entityActor != null)
		{
			if (entityActor.OwnerEntity.HasTag(1003))
			{
				return entityActor.FindLogicSocket<MonsterAvatarLoaderLogicSocket>()?.FindTransformFromAvatarMesh(spawnParam.SocketName, 1);
			}
			if (entityActor.OwnerEntity.HasTag(1001))
			{
				return entityActor.FindLogicSocket<RolePawnAvatarLoaderLogicSocket>()?.FindTransformFromAvatarMesh(spawnParam.SocketName);
			}
		}
		return null;
	}

	public override void OnDispose()
	{
	}
}
