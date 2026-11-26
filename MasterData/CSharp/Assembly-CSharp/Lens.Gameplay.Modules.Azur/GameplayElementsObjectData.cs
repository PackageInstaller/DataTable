using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public abstract class GameplayElementsObjectData
{
	public int spawnerId;

	public Vector3 bornPos;

	public Vector3 bornScale = Vector3.one;

	public Quaternion bornRot = Quaternion.identity;

	public int overrideBlueprintId;

	public int overrideAIId;
}
