using CSnap.Client.Extension.V2;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using GamePlay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LaserEntityActorForClient : TPSBaseEntityActorClient
{
	private readonly struct VFXLaserHolder(VFXBase vfx)
	{
		private readonly VFXLaserExtension _target = vfx.GetVFXExtension<VFXLaserExtension>();

		public void SetStartPointAndEndPoint(Vector3 start, Vector3 end)
		{
			_target.SetStartPointAndEndPoint(start, end);
		}
	}

	private VFXLaserHolder _holder;

	protected override void OnInit(World world, Entity ownerEntity)
	{
		base.OnInit(world, ownerEntity);
		SpawnLaserEffect();
		SetupBoundingSphere();
	}

	public override void MonoUpdate(float deltaTime)
	{
		base.MonoUpdate(deltaTime);
		EntityIdentity entityIdentity = OwnerEntity.ID;
		if (entityIdentity.Usage == EEntityUsage.Replicated)
		{
			LaserNetDataComponent component = OwnerEntity.GetComponent<LaserNetDataComponent, Game>();
			if (component != null)
			{
				transform.position = component.EndPosition.ToVector3();
				transform.localScale = component.Width.ToVector3();
				_holder.SetStartPointAndEndPoint(component.StartPosition.ToVector3(), component.EndPosition.ToVector3());
			}
		}
		else if (entityIdentity.Usage == EEntityUsage.ClientOnly)
		{
			LaserDataComponent component2 = OwnerEntity.GetComponent<LaserDataComponent, Game>();
			if (component2 != null)
			{
				transform.position = component2.EndPosition.ToVector3();
				transform.localScale = component2.Width.ToVector3();
				_holder.SetStartPointAndEndPoint(component2.StartPosition.ToVector3(), component2.EndPosition.ToVector3());
			}
		}
	}

	private void SpawnLaserEffect()
	{
		LaserNetDataComponent component = OwnerEntity.GetComponent<LaserNetDataComponent, Game>();
		LaserConfig laserConfig = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbLaserConfig.Get(component.LaserId);
		VFXLaserEffectSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXLaserEffectSpawnParam>();
		oneObject.VFXTypeId = 6u;
		oneObject.VFXIndexId = laserConfig.EffectIndex;
		oneObject.Position = float3.zero;
		oneObject.Rotation = quaternion.identity;
		oneObject.ReceiverEntityId = OwnerEntity.ID;
		oneObject.SpawnerEntityId = OwnerEntity.ID;
		oneObject.Scale = new float3(1f, 1f, 1f);
		long vfxIndex = VFXUtils.SpawnVFX(World, oneObject);
		if (VFXUtils.GetVFX(World, vfxIndex) is VFXBase vfx)
		{
			_holder = new VFXLaserHolder(vfx);
			_holder.SetStartPointAndEndPoint(component.StartPosition.ToVector3(), component.EndPosition.ToVector3());
		}
	}
}
