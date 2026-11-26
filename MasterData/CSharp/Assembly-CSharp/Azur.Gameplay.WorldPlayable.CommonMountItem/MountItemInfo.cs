using System;
using Azur.Gameplay.Units.World;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.CommonMountItem;

public class MountItemInfo : IWorldInstanceCreatedCallback
{
	internal CommonMountItemManager owner;

	public int mountId;

	public int spawnerId;

	public int sourceWorldGuid;

	public int instanceId;

	public GameObject sourceGo;

	public GameObject cloneGo;

	public Vector3 sourcePosition;

	public Quaternion sourceRotation;

	public Vector3 mountOffset;

	public EMountItemState state;

	public float flyDuration;

	public float scale;

	public Action onMounted;

	public string mountedTimeline;

	public string submitArrivedTimeline;

	void IWorldInstanceCreatedCallback.OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		owner?.OnInstanceCreated(mountId, worldInstance);
	}
}
