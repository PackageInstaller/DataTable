using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldObjectData : IClass
{
	public int worldGuid;

	public int worldId;

	public int spawnerId;

	public bool keepOnComplete;

	public int overrideAI;

	public int expandId;

	public int initState;

	public EWorldObjectType objectType;

	public EWorldBasicType basicType;

	public Vector3 bornPos;

	public Quaternion bornRot;

	public Vector3 bornScale;

	public bool createdByTime;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		spawnerId = 0;
		worldGuid = 0;
		worldId = 0;
		objectType = EWorldObjectType.None;
		bornPos = Vector3.zero;
		bornRot = Quaternion.identity;
		bornScale = Vector3.one;
		basicType = EWorldBasicType.None;
	}
}
