using UnityEngine;

namespace Azur.Gameplay.Units.World;

public interface IWorldCollectBuildPet
{
	void GetWorkPetPos(out Vector3 outPos, out Vector3 outRot);
}
