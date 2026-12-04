using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class FiringRangeSwitchRoleData : IResetable
{
	public RoleInfo CachedRoleInfo;

	public void Reset()
	{
		CachedRoleInfo = null;
	}
}
