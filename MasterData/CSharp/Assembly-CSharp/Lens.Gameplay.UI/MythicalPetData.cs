using UnityEngine;

namespace Lens.Gameplay.UI;

public class MythicalPetData
{
	public uint id;

	public int entityId;

	public Vector3 pos;

	public int sceneId;

	public MythicalPetData(uint _id, int _entityId, int _sceneId, Vector3 _pos)
	{
		id = _id;
		entityId = _entityId;
		sceneId = _sceneId;
		pos = _pos;
	}
}
