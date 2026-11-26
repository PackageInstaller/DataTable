using UnityEngine;

namespace Lens.Gameplay.World.Tools;

public abstract class BattleMonoBehaviour : MonoBehaviour
{
	public T GetSerData<T>() where T : BattleSerializable
	{
		return (T)GetSerData();
	}

	public abstract BattleSerializable GetSerData();
}
