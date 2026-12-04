#define LOG_PUBLISH
#define LOG_WARNING
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class CombatRoleSpawnParameters : BaseSceneEntitySpawnParameters
{
	public RoleInfo roleData;

	public uint PlayerEntityId;

	public uint PlayerGroupId;

	public uint PlayerId;

	public float3 aimFloat3;

	public CombatRoleSpawnParameters()
	{
		roleData = new RoleInfo();
		Log.Publish($"[SpawnParameters]:ctor CombatRoleSpawnParameters . create new roleInfo Ref {roleData.GetHashCode()}  ");
	}

	public void Init()
	{
		if (roleData == null)
		{
			roleData = new RoleInfo();
			Log.Publish($"[SpawnParameters]:Init CombatRoleSpawnParameters  create new roleInfo Ref {roleData.GetHashCode()}  ");
		}
		else
		{
			Log.Warning($"[SpawnParameters]:Init CombatRoleSpawnParameters  create new roleInfo Ref {roleData.GetHashCode()} again ,return ");
		}
	}

	public override string ToString()
	{
		return $"[SpawnParameters]:Role,PlayerEntityId:{PlayerEntityId},PlayerGroupId:{PlayerGroupId},PlayerId:{PlayerId},aimFloat3:{aimFloat3},roleData:{roleData?.ToString()}";
	}

	protected override void OnReset()
	{
		base.OnReset();
		_ = roleData;
		roleData = null;
		PlayerEntityId = 0u;
		PlayerGroupId = 0u;
		PlayerId = 0u;
		aimFloat3 = float3.zero;
	}
}
