using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.Task;

public struct TaskTargetInfo
{
	public EnemyGroupUnit group;

	public WorldUnit unit;

	public Vector3? targetPos;
}
