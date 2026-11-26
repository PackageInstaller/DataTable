using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Story.OnLookTimeline;

public static class DynamicTargetResolver
{
	public const string PlayerTypeValue = "Player";

	public const string WorldMapTypeValue = "WorldMap";

	public const string PlayableTypeValue = "Playable";

	public static ResolvedTarget ResolveTarget(string typeName, long arg0, long arg1)
	{
		return typeName switch
		{
			"Player" => ResolvePlayer(), 
			"WorldMap" => ResolveWorldMap(arg0, arg1), 
			"Playable" => ResolvePlayable(arg0, arg1), 
			_ => null, 
		};
	}

	private static ResolvedTarget ResolvePlayer()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity.IsValid() && controllingHeroEntity.entity != null)
		{
			AliveEntity entity = controllingHeroEntity.GetEntity<AliveEntity>();
			BiologyAvatar biologyAvatar = entity.model.Get<BiologyAvatar>();
			GameObject gameObject = null;
			gameObject = ((!(biologyAvatar != null)) ? entity.transform.gameObject : biologyAvatar.gameObject);
			return new ResolvedTarget
			{
				Type = BindingTargetType.Player,
				Entity = controllingHeroEntity,
				Go = gameObject
			};
		}
		return null;
	}

	private static ResolvedTarget ResolveWorldMap(long arg0, long arg1)
	{
		if (arg0 != AzurWorld.Instance.CurWorldId)
		{
			return null;
		}
		EntityHandle entityHandle = AzurWorld.WorldMapMgr.TryGetEntity((int)arg1);
		if (entityHandle == null || !entityHandle.IsValid() || entityHandle.entity == null || entityHandle.entity.transform == null)
		{
			return null;
		}
		return new ResolvedTarget
		{
			Type = BindingTargetType.WorldMap,
			Entity = entityHandle,
			Go = entityHandle.entity.transform.gameObject
		};
	}

	private static ResolvedTarget ResolvePlayable(long arg0, long arg1)
	{
		PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit((int)arg0);
		if (unit == null)
		{
			return null;
		}
		EntityHandle entityHandle = null;
		if (unit.useNewPlayableFramework)
		{
			if (!unit.TryGetPlayableObject((int)arg1, out var target) || target == null)
			{
				return null;
			}
			if (!(target is PlayableObjectSpawner playableObjectSpawner))
			{
				return null;
			}
			if (!(playableObjectSpawner.sealedUnit is WorldUnit worldUnit))
			{
				return null;
			}
			WorldUnitInstanceComponent component = worldUnit.GetComponent<WorldUnitInstanceComponent>();
			if (component == null)
			{
				return null;
			}
			entityHandle = component.entityHandle;
		}
		else
		{
			entityHandle = unit.FindPlayableObject((int)arg1).entityHandle;
		}
		if (entityHandle == null || !entityHandle.IsValid() || entityHandle.entity == null || entityHandle.entity.transform == null)
		{
			return null;
		}
		return new ResolvedTarget
		{
			Type = BindingTargetType.Playable,
			Entity = entityHandle,
			Go = entityHandle.entity.transform.gameObject
		};
	}
}
