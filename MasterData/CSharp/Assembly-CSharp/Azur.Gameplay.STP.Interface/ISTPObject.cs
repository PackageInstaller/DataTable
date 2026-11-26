using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.STP.Interface;

public interface ISTPObject
{
	bool CanTrigger(int entityId);

	bool HasTag(GameplayTag tag);

	bool Trigger(int entityId);

	Vector3 GetPosition();
}
