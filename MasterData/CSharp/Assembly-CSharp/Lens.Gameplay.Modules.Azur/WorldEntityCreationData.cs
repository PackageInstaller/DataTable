using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public struct WorldEntityCreationData
{
	public int guid;

	public int sceneId;

	public int spawnerId;

	public int overrideBlueprint;

	public int overrideAI;

	public int overrideFSM;

	public bool dynamic;

	public EEntityType entityType;

	public int entityId;

	public EWorldObjectType worldType;

	public int elementType;

	public Vector3 position;

	public Vector3 scale;

	public Quaternion rotation;

	public PreloadComponent preloadComponent;

	public Action<EntityHandle> callback;
}
