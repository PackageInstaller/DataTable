using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.Units.World;

public struct WorldInstanceCreationData
{
	public int guid;

	public ulong worldUnitId;

	public int spawnerId;

	public Vector3 pos;

	public Quaternion rot;

	public Vector3 scale;

	public int aiId;

	public int blueprintId;

	public int fsmId;

	public bool dynamic;

	public bool onceGameObject;

	public EWorldBasicType basicType;

	public EWorldObjectType objectType;

	public string initAction;

	public bool disableGraphAutoStart;

	public IWorldInstanceCreatedCallback callback;

	public int aoiId;

	public ulong entityUUID;

	public bool serverConfirmedEntity;

	public bool noFadeIn;

	public LoadPriority loadPriority;

	public bool forceSyncLoad;

	public IDynamicLoadPriorityProvider dynamicLoadPriorityProvider;

	public IWorldInstanceAOICallbacks aoiCallbacks;

	public bool isTaskCreate;

	public bool isTaskCreateAndFadeIn;
}
