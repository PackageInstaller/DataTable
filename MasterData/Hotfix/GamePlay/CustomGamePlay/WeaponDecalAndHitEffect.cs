#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.GamePlay;
using cfg.XGameplay;

namespace CustomGamePlay;

internal class WeaponDecalAndHitEffect
{
	public void ProcessWeaponFireDecalAndHitEffect(World world, uint weaponId, uint shooterEntityId, ImpactInfo impactInfo, LRWeaponType lrWeaponType)
	{
		SpawnImpactDecal(world, weaponId, shooterEntityId, impactInfo, lrWeaponType);
		SpawnImpactHitEffect(world, weaponId, shooterEntityId, impactInfo, lrWeaponType);
		AudioUtil.PostBulletHitEvent(world, impactInfo);
	}

	protected void SpawnImpactDecal(World world, uint weaponId, uint shooterEntityId, ImpactInfo inImpactInfo, LRWeaponType lrWeaponType)
	{
		if (!ImpactDecalUtil.CanSpawnDecalEffect(world, inImpactInfo.HitLocation))
		{
			return;
		}
		Entity entity = world.GetEntity(inImpactInfo.HitEntityId);
		if ((entity != null && entity.HasTag(1009)) || (entity != null && entity.HasTag(1023)) || inImpactInfo.HitPawnEntityId != 0)
		{
			return;
		}
		WeaponDecalAndHitData weaponDecalAndHitData = null;
		string decalAndHitConfigFileName = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponId).DecalAndHitConfigFileName;
		weaponDecalAndHitData = WeaponConfigManager.Manager.FindWeaponDecalAndHitConfig(world, decalAndHitConfigFileName, weaponId, lrWeaponType);
		if (weaponDecalAndHitData == null)
		{
			Log.Error($"[vfx] weaponId={weaponId} decalAndHitConfigFileName={decalAndHitConfigFileName} weaponDecalAndHitData is null");
			return;
		}
		int decalEffectId = GetDecalEffectId(world, weaponDecalAndHitData, inImpactInfo);
		if (decalEffectId != 0)
		{
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.VFXTypeId = 1u;
			oneObject.VFXIndexId = decalEffectId;
			oneObject.Position = inImpactInfo.HitLocation;
			Entity entity2 = world.GetEntity(inImpactInfo.HitEntityId);
			if (entity2 != null)
			{
				oneObject.ReceiverEntityId = entity2.ID;
			}
			oneObject.SpawnerEntityId = shooterEntityId;
			float3 hitNormal = inImpactInfo.HitNormal;
			if ((double)math.abs(inImpactInfo.HitNormal.x) < 0.001 && (double)math.abs(inImpactInfo.HitNormal.z) < 0.001 && inImpactInfo.HitNormal.y != 0f)
			{
				hitNormal.x = 0.0001f;
			}
			quaternion rotation = quaternion.LookRotationSafe(hitNormal, float3.up);
			oneObject.Rotation = rotation;
			oneObject.Scale = RandomUtil.worldRandomFloat(0.8f, 1.01f);
			oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.Weapon,
				HintID = (int)weaponId
			};
			VFXUtils.SpawnAsyncVFX(world, oneObject);
		}
	}

	private void SpawnImpactHitEffect(World world, uint weaponId, uint shooterEntityId, ImpactInfo inImpactInfo, LRWeaponType lrWeaponType)
	{
		if (!ImpactDecalUtil.CanSpawnHitEffect(world, inImpactInfo.HitLocation))
		{
			return;
		}
		bool flag = inImpactInfo.HitPawnEntityId != 0;
		string decalAndHitConfigFileName = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponId).DecalAndHitConfigFileName;
		WeaponDecalAndHitData weaponDecalAndHitData = WeaponConfigManager.Manager.FindWeaponDecalAndHitConfig(world, decalAndHitConfigFileName, weaponId, lrWeaponType);
		if (weaponDecalAndHitData == null)
		{
			Log.Error($"[vfx] weaponId={weaponId} decalAndHitConfigFileName={decalAndHitConfigFileName} weaponDecalAndHitData is null");
		}
		else
		{
			if (flag && !weaponDecalAndHitData.PlayHitEffectWhenHitRole)
			{
				return;
			}
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.VFXTypeId = 3u;
			bool bHitWeakness = HitTypeMask.HitMaskHasEnum(inImpactInfo.HitTypeMask, EFireColliderHardness.Weak);
			int hitEffectVFX = GetHitEffectVFX(world, weaponDecalAndHitData, flag, bHitWeakness, inImpactInfo);
			if (hitEffectVFX != 0)
			{
				oneObject.VFXIndexId = hitEffectVFX;
				oneObject.Position = inImpactInfo.HitLocation + inImpactInfo.HitNormal * ConstantVariables.DecalPosiOffset;
				float3 hitNormal = inImpactInfo.HitNormal;
				if ((double)math.abs(inImpactInfo.HitNormal.x) < 0.001 && (double)math.abs(inImpactInfo.HitNormal.z) < 0.001 && inImpactInfo.HitNormal.y != 0f)
				{
					hitNormal.x = 0.0001f;
				}
				oneObject.Rotation = quaternion.LookRotationSafe(hitNormal, float3.up);
				oneObject.SpawnerEntityId = shooterEntityId;
				oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
				{
					Source = EVFXSpawnSource.Weapon,
					HintID = (int)weaponId
				};
				VFXUtils.SpawnAsyncVFX(world, oneObject);
			}
		}
	}

	private int GetHitEffectVFX(World world, WeaponDecalAndHitData weaponDecalAndHitData, bool bHitRole, bool bHitWeakness, ImpactInfo inImpactInfo)
	{
		if (weaponDecalAndHitData == null)
		{
			return 0;
		}
		if (bHitRole)
		{
			if (bHitWeakness)
			{
				return weaponDecalAndHitData.HitPawnWeaknessEffect;
			}
			return weaponDecalAndHitData.HitPawnEffect;
		}
		PhysicMaterialConfig physicsMaterial = PhysicsUtil.GetPhysicsMaterial(world, inImpactInfo.materialId);
		if (physicsMaterial != null)
		{
			return ((MaterialTag)physicsMaterial.Id) switch
			{
				MaterialTag.Earth => weaponDecalAndHitData.HitEarthEffect, 
				MaterialTag.Cement => weaponDecalAndHitData.HitCementEffect, 
				MaterialTag.Fabric => weaponDecalAndHitData.HitFabricEffect, 
				MaterialTag.Glass => weaponDecalAndHitData.HitGlassEffect, 
				MaterialTag.Metal => weaponDecalAndHitData.HitMetalEffect, 
				MaterialTag.Wood => weaponDecalAndHitData.HitWoodEffect, 
				MaterialTag.Plastic => weaponDecalAndHitData.HitPlasticEffect, 
				MaterialTag.Sand => weaponDecalAndHitData.HitSandEffect, 
				MaterialTag.Concrete => weaponDecalAndHitData.HitConcreteEffect, 
				MaterialTag.Grass => weaponDecalAndHitData.HitGrassEffect, 
				MaterialTag.Water => weaponDecalAndHitData.HitWaterEffect, 
				MaterialTag.Gravel => weaponDecalAndHitData.HitGravelEffect, 
				MaterialTag.Paper => weaponDecalAndHitData.HitPaperEffect, 
				MaterialTag.PenetrableShield => weaponDecalAndHitData.DefaultHitEffect, 
				_ => weaponDecalAndHitData.DefaultHitEffect, 
			};
		}
		return weaponDecalAndHitData.DefaultHitEffect;
	}

	private int GetDecalEffectId(World world, WeaponDecalAndHitData weaponDecalAndHitData, ImpactInfo inImpactInfo)
	{
		if (weaponDecalAndHitData == null)
		{
			return 0;
		}
		PhysicMaterialConfig physicsMaterial = PhysicsUtil.GetPhysicsMaterial(world, inImpactInfo.materialId);
		if (physicsMaterial != null)
		{
			switch ((MaterialTag)physicsMaterial.Id)
			{
			case MaterialTag.Earth:
				if (weaponDecalAndHitData.EarthDecal.Count > 0)
				{
					int index10 = RandomUtil.worldRandomInt(0, weaponDecalAndHitData.EarthDecal.Count - 1);
					return weaponDecalAndHitData.EarthDecal[index10];
				}
				break;
			case MaterialTag.Cement:
				if (weaponDecalAndHitData.CementDecal.Count > 0)
				{
					int index2 = RandomUtil.worldRandomInt(0, weaponDecalAndHitData.CementDecal.Count - 1);
					return weaponDecalAndHitData.CementDecal[index2];
				}
				break;
			case MaterialTag.Fabric:
				if (weaponDecalAndHitData.FabricDecal.Count > 0)
				{
					int index6 = RandomUtil.worldRandomInt(0, weaponDecalAndHitData.FabricDecal.Count - 1);
					return weaponDecalAndHitData.FabricDecal[index6];
				}
				break;
			case MaterialTag.Glass:
				if (weaponDecalAndHitData.GlassDecal.Count > 0)
				{
					int index12 = RandomUtil.worldRandomInt(0, weaponDecalAndHitData.GlassDecal.Count - 1);
					return weaponDecalAndHitData.GlassDecal[index12];
				}
				break;
			case MaterialTag.Metal:
				if (weaponDecalAndHitData.MetalDecal.Count > 0)
				{
					int index8 = RandomUtil.worldRandomInt(0, weaponDecalAndHitData.MetalDecal.Count - 1);
					return weaponDecalAndHitData.MetalDecal[index8];
				}
				break;
			case MaterialTag.Wood:
				if (weaponDecalAndHitData.WoodDecal.Count > 0)
				{
					int index4 = RandomUtil.worldRandomInt(0, weaponDecalAndHitData.WoodDecal.Count - 1);
					return weaponDecalAndHitData.WoodDecal[index4];
				}
				break;
			case MaterialTag.Plastic:
				if (weaponDecalAndHitData.PlasticDecal.Count > 0)
				{
					int index13 = RandomUtil.worldRandomInt(0, weaponDecalAndHitData.PlasticDecal.Count - 1);
					return weaponDecalAndHitData.PlasticDecal[index13];
				}
				break;
			case MaterialTag.Sand:
				if (weaponDecalAndHitData.SandDecal.Count > 0)
				{
					int index11 = RandomUtil.worldRandomInt(0, weaponDecalAndHitData.SandDecal.Count - 1);
					return weaponDecalAndHitData.SandDecal[index11];
				}
				break;
			case MaterialTag.Concrete:
				if (weaponDecalAndHitData.ConcreteDecal.Count > 0)
				{
					int index9 = RandomUtil.worldRandomInt(0, weaponDecalAndHitData.ConcreteDecal.Count - 1);
					return weaponDecalAndHitData.ConcreteDecal[index9];
				}
				break;
			case MaterialTag.Grass:
				if (weaponDecalAndHitData.GrassDecal.Count > 0)
				{
					int index7 = RandomUtil.worldRandomInt(0, weaponDecalAndHitData.GrassDecal.Count - 1);
					return weaponDecalAndHitData.GrassDecal[index7];
				}
				break;
			case MaterialTag.Water:
				if (weaponDecalAndHitData.WaterDecal.Count > 0)
				{
					int index5 = RandomUtil.worldRandomInt(0, weaponDecalAndHitData.WaterDecal.Count - 1);
					return weaponDecalAndHitData.WaterDecal[index5];
				}
				break;
			case MaterialTag.Gravel:
				if (weaponDecalAndHitData.GravelDecal.Count > 0)
				{
					int index3 = RandomUtil.worldRandomInt(0, weaponDecalAndHitData.GravelDecal.Count - 1);
					return weaponDecalAndHitData.GravelDecal[index3];
				}
				break;
			case MaterialTag.Paper:
				if (weaponDecalAndHitData.PaperDecal.Count > 0)
				{
					int index = RandomUtil.worldRandomInt(0, weaponDecalAndHitData.PaperDecal.Count - 1);
					return weaponDecalAndHitData.PaperDecal[index];
				}
				break;
			case MaterialTag.PenetrableShield:
				return weaponDecalAndHitData.DefaultDecal;
			default:
				return weaponDecalAndHitData.DefaultDecal;
			}
		}
		return weaponDecalAndHitData.DefaultDecal;
	}
}
