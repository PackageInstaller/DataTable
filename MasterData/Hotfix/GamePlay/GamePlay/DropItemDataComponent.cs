using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using cfg.common;

namespace GamePlay;

[Game]
[DontSerialize]
public class DropItemDataComponent : BaseComponent
{
	public int DropItemId;

	public EDropItemTypeEnum DropItemType;

	public List<int> TypeParamA = CollectionPool<List<int>, int>.Get();

	public List<int> TypeParamB = CollectionPool<List<int>, int>.Get();

	public List<int> TypeParamC = CollectionPool<List<int>, int>.Get();

	public float PickUpCD;

	public float AdsorbAnimTime;

	public EDropItemWayEnum DropItemWay;

	public List<int> WayParamA = CollectionPool<List<int>, int>.Get();

	public List<int> WayParamB = CollectionPool<List<int>, int>.Get();

	public float LifeTime;

	public List<int> CanPickType = CollectionPool<List<int>, int>.Get();

	public float3 Position;

	public quaternion Rotation;

	public uint CasterEntityId;

	public uint OwnerEntityId;

	public float Radius;

	public float ExistTime;

	public float? PickUpTime;

	public bool bCanPickUp;

	public bool bTakeEffect;

	public bool bIsNeedRemove;

	public DropItemPickUp? DropItemPickUp;

	public DropItemWay? DropWayFunc;

	public override void OnReset()
	{
		DropItemId = 0;
		DropItemType = EDropItemTypeEnum.None;
		DropItemWay = EDropItemWayEnum.None;
		Position = float3.zero;
		Rotation = quaternion.identity;
		CasterEntityId = 0u;
		Radius = 0f;
		ExistTime = 0f;
		LifeTime = 0f;
		bIsNeedRemove = false;
		DropWayFunc = null;
		DropItemPickUp = null;
		PickUpTime = null;
		bCanPickUp = false;
		bTakeEffect = false;
		TypeParamA.Clear();
		TypeParamB.Clear();
		TypeParamC.Clear();
		WayParamA.Clear();
		WayParamB.Clear();
		CanPickType.Clear();
	}
}
