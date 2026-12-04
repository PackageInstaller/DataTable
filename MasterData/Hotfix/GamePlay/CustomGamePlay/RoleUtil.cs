using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class RoleUtil
{
	public static bool IsRoleShowVisual(Entity roleEntity)
	{
		if (roleEntity == null)
		{
			return false;
		}
		if (roleEntity.HasTag(1001))
		{
			return roleEntity.HasTag(46);
		}
		return false;
	}

	public static bool IsRoleShowBackground(Entity roleEntity)
	{
		if (roleEntity == null)
		{
			return false;
		}
		if (roleEntity.HasTag(1001))
		{
			return !roleEntity.HasTag(46);
		}
		return false;
	}

	public static void RecordRoleSpawn(Entity roleEntity, float3 spawnPosition, float3 spawnRotation)
	{
		SpawnRecordComponent spawnRecordComponent = roleEntity.GetComponent<SpawnRecordComponent, Game>();
		if (spawnRecordComponent == null)
		{
			spawnRecordComponent = roleEntity.AddComponent<SpawnRecordComponent, Game>(1);
		}
		spawnRecordComponent.Position = spawnPosition;
		spawnRecordComponent.Rotation = spawnRotation;
	}

	public static bool IsRoleInSpawnAround(Entity roleEntity, float radius)
	{
		SpawnRecordComponent component = roleEntity.GetComponent<SpawnRecordComponent, Game>();
		if (component == null)
		{
			return true;
		}
		float3 logicPosition = roleEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		return math.sqrMagnitude(component.Position - logicPosition) < radius * radius;
	}

	public static float3 GetRoleSpawnPoint(Entity roleEntity)
	{
		return roleEntity.GetComponent<SpawnRecordComponent, Game>()?.Position ?? float3.zero;
	}

	public static float3 GetRoleSpawnRotation(Entity roleEntity)
	{
		return roleEntity.GetComponent<SpawnRecordComponent, Game>()?.Rotation ?? float3.zero;
	}

	public static string ClientDisplayUserName(string serverName)
	{
		if (serverName == null)
		{
			return null;
		}
		int num = serverName.IndexOf('#');
		if (num < 0)
		{
			return serverName;
		}
		return serverName.Substring(0, num);
	}
}
