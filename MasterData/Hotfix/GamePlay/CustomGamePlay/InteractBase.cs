using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class InteractBase
{
	public string eventName;

	public World world;

	public uint OwnerEntityId;

	public bool bIsLock;

	public bool bIsActive;

	public bool bIsTrigger;

	public float3 NowScale;

	public int InteractID;

	public InteractSpawnDataBase InteractSpawnData;

	public virtual void Init(bool lockState, bool activeState, World _world)
	{
		bIsLock = lockState;
		bIsActive = activeState;
		world = _world;
	}
}
