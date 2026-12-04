using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public interface ILockOnBase
{
	void OnExecute(World world, Entity entity, LockOnData lockOnData);

	void OnRemove(World world, Entity entity, LockOnData lockOnData);

	void OnOwnerDead(World world, Entity entity, LockOnData lockOnData);

	void OnOwnerRespawn(World world, Entity entity, LockOnData lockOnData);

	LockOnContext GetLockOnContext();
}
