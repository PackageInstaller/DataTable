using System;
using UnityEngine;

namespace Lens.Gameplay.Home;

public struct HomeRanchDropCommonData : IHomeObjectData
{
	public uint DropGuid;

	public Vector3 Pos;

	public float RecycleDuration;

	public Action<uint, HomeRanchDropCommonObject> RecycleCallback;

	public EHomeObjectType HomeObjectType => EHomeObjectType.RanchDrop;
}
