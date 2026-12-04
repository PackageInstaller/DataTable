using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class CrosshairSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	private Entity weaponEntity;

	private Entity ownerEntity;

	protected List<ImpactInfo> m_ImpactList = new List<ImpactInfo>(32);

	private List<uint> _cachedIgnoreEntityIds = new List<uint>(1);

	public CrosshairSystem()
		: base((IMatcher)Matcher.AnyOfTags(5))
	{
	}

	public void Initialize()
	{
	}

	protected override void Execute(Entity entity)
	{
		World world = GetWorld();
		AimHelperDataComponent singletonComponent = world.GetSingletonComponent<AimHelperDataComponent>();
		if (singletonComponent != null)
		{
			singletonComponent.CrosshairHitEntityId = 0u;
		}
		Entity entity2 = GetWorld().GetEntity(entity.GetComponent<PlayerCurrentRoleComponent, Game>().CurrentRoleEntityId);
		uint currentWeaponEntityId = entity2.GetComponent<PlayerCurrentWeaponComponent, Game>().CurrentWeaponEntityId;
		weaponEntity = world.GetEntity(currentWeaponEntityId);
		BaseFireLogicComponent weaponCurrentFireLogic = WeaponFireUtil.GetWeaponCurrentFireLogic(weaponEntity);
		if (weaponCurrentFireLogic == null)
		{
			return;
		}
		if (weaponEntity == null)
		{
			weaponCurrentFireLogic.m_CrosshairHitEnemyEtc = false;
			return;
		}
		if (!CheckTickCondition())
		{
			weaponCurrentFireLogic.m_CrosshairHitEnemyEtc = false;
			return;
		}
		ownerEntity = entity2;
		if (_cachedIgnoreEntityIds.Count > 1)
		{
			_cachedIgnoreEntityIds.Clear();
		}
		if (_cachedIgnoreEntityIds.Count == 0)
		{
			_cachedIgnoreEntityIds.Add(ownerEntity.ID);
		}
		else
		{
			_cachedIgnoreEntityIds[0] = ownerEntity.ID;
		}
		weaponCurrentFireLogic.m_CrosshairHitEnemyEtc = CrosshairLineTrace(out var hitEntityId, ref singletonComponent.CrosshairHitImpactInfo);
		if (singletonComponent != null)
		{
			singletonComponent.CrosshairHitEntityId = hitEntityId;
		}
	}

	private bool CheckTickCondition()
	{
		return true;
	}

	private bool CrosshairLineTrace(out uint hitEntityId, ref ImpactInfo hitImpactInfo)
	{
		hitEntityId = 0u;
		World world = GetWorld();
		bool result = false;
		float3 worldCameraPosition = CameraUtil.GetWorldCameraPosition(world);
		float3 worldCameraForward = CameraUtil.GetWorldCameraForward(world);
		if (WeaponFireUtil.StartCalcWeaponFire_LineTrace(world, weaponEntity, ownerEntity, worldCameraPosition, worldCameraForward, ref m_ImpactList, withDetailPenetration: false, withDamage: false, _cachedIgnoreEntityIds))
		{
			hitImpactInfo = m_ImpactList[0];
			hitEntityId = m_ImpactList[0].HitEntityId;
			result = hitEntityId != 0 && TeamUtils.IsHostile(world, ownerEntity.ID, hitEntityId);
		}
		else
		{
			hitImpactInfo = new ImpactInfo();
		}
		m_ImpactList.Clear();
		return result;
	}
}
